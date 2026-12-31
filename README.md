<h1 align="center" style="font-weight: bold;">Curso de C#: Exercício de Fixação: Conta Bancária 🏧</h1>

<p align="center">
 <a href="#technologies">Tecnologias</a> • 
 <a href="#started">Como utilizar</a> • 
 <a href="#routes">Entradas e saídas</a> •
 <a href="#license">Licença</a> 
</p>

<p align="center">
    <b>Esse repositório é o exercício de fixação do capítulo de construtores, palavra-chave this, sobrecarga e encapsulamento do curso que estou fazendo de C#. Os projects, a solution, e outros nomes próprios estão em inglês por que eu estive treinando meu inglês </b>
</p>

<h2 id="technologies">💻 Tecnologias</h2>

- Linguagem C#
- .NET SDK 10 (Suporte a longo prazo)
- Microsoft Visual Studio 18

<h2 id="started">🚀 Como utilizar</h2>

<h3>Pré requisitos</h3>

- Baixar o [.NET SDK 10](https://dotnet.microsoft.com/en-us/download)
- Baixar e descompactar o arquivo ZIP do repositório no botão verde Code na página do repositório
<img width="950" height="685" alt="image" src="https://github.com/user-attachments/assets/ba489a76-cf19-4f06-b8df-def2bb796116" />



- Salve a pasta do projeto em um local de preferência que saiba onde encontrar outra hora

<h3>Execução</h3>

- Entre na pasta do repositório que você salvou, em seguida entre na pasta "Bank Account"

- Para encontrar o caminho do projeto sem o próprio arquivo entre na pasta e clique no caminho dela no topo do Explorador de Arquivos e copie com Ctrl + C (o exemplo usa o caminho do projeto de outro repositório do meu github):
<img width="1794" height="992" alt="image" src="https://github.com/user-attachments/assets/d7ce1802-a37d-478c-9630-2fc38649c19b" />


- Abra o seu Prompt de Comando (CMD)
- No canto superior direito do bloco abaixo há um botão para copiar o comando, mas recomendo que digite ele letra por letra mas substituindo o "Caminho da pasta do projeto\PastaProjeto" pelo caminho correto que você copiou anteriormente
- As aspas no caminho do arquivo são necessárias apenas se o caminho conter espaços

```cmd
cd /d "Caminho da pasta do projeto\BankAccount"
dotnet run --project BankAccount.csproj
```
<h2 id="routes">⌨ Entradas, saídas e funcionamentos</h2>

- O programa lê o número da conta e o nome do titular e pergunta se deve ou não fazer um depósito inicial
- Se a resposta para o depósito inicial for "s", o programa pede o valor com casas decimais, com ponto no lugar da vírgula (Cultura invariante)
- Se a resposta for "n", o programa pula o depósito inicial. Se a resposta for qualquer outra coisa, inclusive "S" ou "N", o programa pergunta de novo até ser válido
- O número da conta não pode ser trocado, o nome do titular pode contanto que o tamanho do novo nome seja 3 caracteres ou mais, essa opção não está no código por padrão
- O saldo só pode ser alterado com a função de depósito e de saque. O saque cobra 5 dinheiros além do próprio saque. O programa já pede um valor pra depósito e saque após o cadastro
- O saldo pode ser negativado se o saque mais a taxa for maior que o saldo

EXEMPLOS (do próprio exercício):
```
Entre com o número da conta: 8532
Nome do titular da conta: Alex Green
Haverá depósito inicial (s/n)? x

Resposta inválida
Haverá depósito inicial (s/n)? s

Entre com o valor do depósito inicial: $ 500

Dados da conta:
Conta: 8532, Titular: Alex Green, Saldo: $ 500.00

Entre com um valor para depósito: $ 200

Dados da conta atualizados:
Conta: 8532, Titular: Alex Green, Saldo: $ 700.00

Entre com um valor para saque: $ 300

Dados da conta atualizados:
Conta: 8532, Titular: Alex Green, Saldo: $ 395.00
```

```
Entre com o número da conta: 7801
Nome do titular da conta: Maria Brown
Haverá depósito inicial (s/n)? y

Resposta inválida
Haverá depósito inicial (s/n)? n

Dados da conta:
Conta: 7801, Titular: Maria Brown, Saldo: $ 0.00

Entre com um valor para depósito: $ 200

Dados da conta atualizados:
Conta: 7801, Titular: Maria Brown, Saldo: $ 200.00

Entre com um valor para saque: $ 198

Dados da conta atualizados:
Conta: 7801, Titular: Maria Brown, Saldo: $ -3.00
```

<h2 id="license">📄 Licença</h2>
<h4>Licença MIT. <a href="LICENSE.txt">Clique para saber mais</a></h4>
