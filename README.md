# EscolaApp2 – CRUD em Blazor

Este projeto é um **CRUD em Blazor** desenvolvido como prática de programação orientada a componentes.  
O sistema simula o gerenciamento de **alunos e turmas**, utilizando componentes personalizados, serviços e modais.

## 🚀 Funcionalidades
- Listar alunos e turmas
- Adicionar novos registros
- Editar dados existentes
- Remover registros com modal de confirmação
- Componentes reutilizáveis (`Card`, `Modal`, `Notification`)

## 📂 Estrutura do projeto
```
EscolaApp2/
│── Components/ # Componentes auxiliares
│── Layout/ # Layouts da aplicação
│── Models/ # Modelos de dados (Aluno, Turma, etc.)
│── Pages/ # Páginas do Blazor
│── Services/ # Serviços (AlunoService, TurmaService, etc.)
│── Shared/ # Componentes compartilhados (Cards, Modais, Notificações)
│── wwwroot/ # Arquivos estáticos (CSS, JS)
│── App.razor # Configuração inicial
│── Program.cs # Startup da aplicação
```

## 🛠️ Tecnologias usadas
- **.NET 6/7+**  
- **Blazor Server**  
- **C#**  
- **Bootstrap** (para estilização)  

## ⚙️ Como executar
1. Clone o repositório:
   ```bash
   git clone https://github.com/seu-usuario/escolaapp2.git
   cd escolaapp2

2.  Restaure os pacotes e rode o projeto:
```
  dotnet restore
  dotnet run
```
3. Acesse no navegador:
   ```
   https://localhost:5001

   ```
📌 Observações

Os dados são armazenados em memória (listas em AlunoService e TurmaService).

O projeto pode ser expandido para persistência em banco de dados usando Entity Framework Core.
