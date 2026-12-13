# Guia para execução do Teste_1

## 1. PostreSQL

O script para criação do banco de dados está disponibilizado logo acima, ao baixa-lo copie ou execute o script dentro da query tool no aplicativo do PostreSQL.

A conexão do banco de dados com a aplicação é feita através da seguinte string:

-`string connString = "Host=localhost;Username=postgres;Password=3875;Database=postgres";`

Então faça questão de seu banco de dados possuir os mesmos dados de entrada ou modifique os dados de entrada da aplicação.

## 2. Aplicação

A aplicação está disponível dentro da pasta "Teste1". O que está disponível é o projeto em si, não somente o executável.

Para abrir a aplicação no visual studio é necessário somente abrir a pasta "Teste1" e executar o arquivo Teste1.slnx. Caso ocorra algum problema ao executar o arquivo slnx, na mesma pasta do slnx há a pasta "Teste1" ela contém todos os forms, objetos e afins usados na elaboração da aplicação.

## 3. Testes unitários

Foi inserido quatro marcas de carro: Chevrolet, Fiat, Ferrari e Mercedes. Para testar a aplicação a marca Ferraria foi apagada e a Mercedes teve seu nome alterado duas vezes. Tudo dentro da própria aplicação.

Após isso foi inserido dois carros com as seguintes informações de modelo, placa, ano e marca:

1. Prisma, MMF857G, 2015, Chevrolet.
2. Uno, EEW840F, 1980, Fiat.

Com isso foi tentado deletar o carro 1, e foi alterado o modelo e ano do carro 2.
