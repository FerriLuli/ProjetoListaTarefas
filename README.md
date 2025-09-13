# Projeto Lista de Tarefas

Esse repositório contém o versionamento de um projeto simples de uma lista de tarefas criado usando **.NET Web API** no backend, **Vue** JS no frontend e **MySQL** como banco de dados.

## 📦 Dependências
- **.Net SDK v9.0.305:** [Download .Net SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0) | [Documentação .Net SDK](https://learn.microsoft.com/dotnet/core/install/)

- **MySQL v8.0.43.0:** [Dowload MySQL](https://dev.mysql.com/downloads/mysql/) | [Documentação MySQL](https://dev.mysql.com/doc/)

- **Node JS v22.19.0:** [Download Node](https://nodejs.org/en/download/) | [Documentação Node.js](https://nodejs.org/en/docs/)

- **Vue Js v3.5.21** [Documentação Vue 3](https://vuejs.org/)

- **Axios v1.12.1** [Documentação Axios](https://axios-http.com/)

## ⚙️ Funcionalidades

- ### Criar tarefas e atribuí-las categorias:

![alt text](<img/Criação Tarefas.png>)

- ### Editar, concluir ou deletar tarefas abertas:

![alt text](<img/Interação Tarefas.png>)

- ### Visualizar tarefas abertas e concluídas ordenadas por categoria:

![alt text](<img/Conclusão Tarefas.png>)

- ### Criar, editar e excluir categorias:

![alt text](<img/Criação e Interação Categorias.png>)

## 🗂️ Estrutura do projeto

```
ListaTarefas/
├── lista_backend/ # API em .NET
│   ├── Controllers/ # Controladores da API
│   ├── Models/ # Modelos de dados das tabelas
│   ├── Migrations/ # Migrações para o MySQL
│   └── Program.cs
│
└── lista_frontend/ # Fontend em Vue.js
    ├── src/
    │   ├── assets # Estilos CSS
    │   ├── services # Configuração do endpoint
    │   └── views/ # Páginas   
    └── App.vue
```

## ▶️ Como rodar o projeto

- Comece fazendo o clone

- Navegue até a pasta criada e abra um terminal na pasta

- #### Para rodar o backend use os seguintes comandos:

    ```bash
    cd lista_backend        #Entra na pasta do backend
    dotnet restore          #Compila os pacotes
    dotnet database update  #Cria as tabelas baseadas nas migrations
    dotnet run              #Roda o projeto
    ```

- #### Para rodar o frontend use os seguintes comandos:

    ```bash
    cd ..                   #Volta para a pasta raiz
    cd lista_frontend       #Entra na pasta do frontend
    npm install             #Instala as dependências do app
    npm run dev             #Sobe o frontend
    ```
## ℹ️ Observações

- Todas as configurações estão setadas no padrão de fábrica
    - User e Senha do MySQl => **root**
    - Porta do banco MySQL => **3306**
    - Porta da Web API => **5172**
    - Porta do frontend Vue => **5173**

- Tanto frontend quanto backend estão setados para usar localhost