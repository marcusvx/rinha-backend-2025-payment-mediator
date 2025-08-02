# Rinha de Backend 2025 - Gateway de Pagamento

Este é um projeto de exemplo de um gateway de pagamento desenvolvido em .NET para a [Rinha de Backend 2025](https://github.com/zanfranceschi/rinha-de-backend-2025).

## Como executar

### Usando Docker

Para iniciar a aplicação com o Docker, execute o seguinte comando:

```bash
docker-compose up -d
```

### Localmente

Para executar a aplicação localmente, você precisa ter o SDK do .NET 8 instalado.

```bash
dotnet run --project PaymentMediator/PaymentMediator.csproj
```

A API estará disponível em `http://localhost:5000`.

## Depuração (Debugging) com VS Code e Docker

Para depurar a aplicação rodando dentro de um contêiner Docker a partir do VS Code, siga os passos abaixo:

1.  **Instale a Extensão C# Dev Kit:** Certifique-se de que a extensão `ms-dotnettools.csdevkit` está instalada no seu VS Code.

2.  **Inicie o Ambiente de Depuração:**
    Abra um terminal na raiz do projeto e execute o comando `make debug`. Este comando irá:
    -   Construir a imagem de depuração usando `Dockerfile.debug`.
    -   Iniciar o contêiner de serviço usando `docker-compose.debug.yml`.
    -   Executar a aplicação .NET dentro do contêiner.

3.  **Anexe o Depurador (Attach):**
    -   Vá para a visão "Run and Debug" no VS Code (ícone de play com um bug).
    -   No menu suspenso, selecione a configuração **".NET Core Docker Attach"**.
    -   Pressione F5 ou o botão de play verde.
    -   Um seletor de processos aparecerá no topo. Escolha o processo que corresponde a `dotnet /app/build/PaymentMediator.dll`.

4.  **Comece a Depurar:**
    O depurador do VS Code será anexado ao processo. Agora você pode definir breakpoints no seu código, que serão acionados quando você fizer requisições para a API em `http://localhost:9999`.
