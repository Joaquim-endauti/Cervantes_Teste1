CREATE TABLE marca (
	codigo serial PRIMARY KEY,
	nome varchar(50) UNIQUE
);

CREATE TABLE veiculo (
	codigo serial PRIMARY KEY,
	modelo varchar(50) NOT NULL,
	placa varchar(7) UNIQUE NOT NULL,
	ano integer,
	marca varchar (50) REFERENCES marca(nome) NOT NULL,
	CHECK (ano > 1950),
	CHECK (ano < 2027)
);

CREATE TABLE logTransacao (
    id BIGSERIAL PRIMARY KEY,
    table_name TEXT NOT NULL,
    action TEXT NOT NULL,
    dataMudanca TIMESTAMPTZ NOT NULL DEFAULT now(),
    valAntigo JSONB,
    valNovo JSONB
);

CREATE OR REPLACE FUNCTION log_changes()
RETURNS TRIGGER AS $$
BEGIN
    IF (TG_OP = 'INSERT') THEN
        INSERT INTO logTransacao (table_name, action, valNovo)
        VALUES (TG_TABLE_NAME, TG_OP, to_jsonb(NEW));
        RETURN NEW;
    ELSIF (TG_OP = 'UPDATE') THEN
        INSERT INTO logTransacao (table_name, action, valAntigo, valNovo)
        VALUES (TG_TABLE_NAME, TG_OP, to_jsonb(OLD), to_jsonb(NEW));
        RETURN NEW;
    ELSIF (TG_OP = 'DELETE') THEN
        INSERT INTO logTransacao (table_name, action, valAntigo)
        VALUES (TG_TABLE_NAME, TG_OP, to_jsonb(OLD));
        RETURN OLD;
    END IF;
    RETURN NULL;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trigger_logTransacao
AFTER INSERT OR UPDATE OR DELETE ON veiculo
FOR EACH ROW
EXECUTE FUNCTION log_changes();