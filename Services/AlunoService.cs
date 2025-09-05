using EscolaApp2.Models;

namespace EscolaApp2.Services
{
    public class AlunoService
    {
        private readonly List<Aluno> _alunos;
        private int _proximoId = 1;

        public AlunoService()
        {
            _alunos = new List<Aluno>
            {
                new Aluno { Id = _proximoId++, Nome = "Sandra Alves", Matricula = "123456", DataNascimento = new DateTime(2007, 12, 19) },
                new Aluno { Id = _proximoId++, Nome = "Samuel ", Matricula = "123654", DataNascimento = new DateTime(2008, 11, 10) },
                
            };
        }

        // 🔹 Obter todos os alunos
        public async Task<List<Aluno>> ObterTodosAlunos()
        {
            await Task.Delay(10); // Simula operação assíncrona
            return _alunos.ToList();
        }

        // 🔹 Obter aluno por Id
        public async Task<Aluno?> ObterAlunoPorId(int id)
        {
            await Task.Delay(10); // Simula operação assíncrona
            return _alunos.FirstOrDefault(a => a.Id == id);
        }

        public async Task<Aluno> AdicionaAluno(Aluno aluno)
        {
            await Task.Delay(10); // Simula operação assíncrona
            aluno.Id = _proximoId++;

            // Atribuir IDs às turmas
            int Turmaid = 1;
            foreach (var turmas in aluno.turmas)
            {
                turmas.Id = Turmaid++;
            }

            _alunos.Add(aluno);
            return aluno;
        }

        public async Task<Aluno> AtualizarAluno(Aluno aluno)
        {
            await Task.Delay(10); // Simula operação assíncrona
            var alunoExistente = _alunos.FirstOrDefault(p => p.Id == aluno.Id);
            if (alunoExistente != null)
            {
                var index = _alunos.IndexOf(alunoExistente);
                _alunos[index] = aluno;

                // Atribuir IDs aos novos itens do pedido
                int maxTurmaId = aluno.turmas.Any() ? aluno.turmas.Max(i => i.Id) : 0;
                foreach (var turma in aluno.turmas.Where(i => i.Id == 0))
                {
                    turma.Id = ++maxTurmaId;
                }
            }
            return aluno;
        }

        public async Task<bool> RemoverPedido(int id)
        {
            await Task.Delay(10); // Simula operação assíncrona
            var aluno = _alunos.FirstOrDefault(p => p.Id == id);
            if (aluno != null)
            {
                _alunos.Remove(aluno);
                return true;
            }
            return false;
        }
    }
}
