using EscolaApp2.Models;

namespace EscolaApp2.Services
{
    public class TurmaService
    {
        private readonly List<Turma> _turmas;
        private int _proximoId = 1;

        public TurmaService()
        {
            _turmas = new List<Turma>
            {
                new Turma { Id = _proximoId++, Codigo = "WEB101", Disciplina = "Programação Web Avançada", AnoLetivo = 2025 },
                new Turma { Id = _proximoId++, Codigo = "BD202", Disciplina = "Banco de Dados II", AnoLetivo = 2025 },
                new Turma { Id = _proximoId++, Codigo = "RED305", Disciplina = "Redes de Computadores", AnoLetivo = 2025 }
            };
        }

        // 🔹 Obter todas as turmas
        public async Task<List<Turma>> ObterTodasTurmas()
        {
            await Task.Delay(10); // Simula operação assíncrona
            return _turmas.ToList();
        }

        // 🔹 Obter turma por Id
        public async Task<Turma?> ObterTurmaPorId(int id)
        {
            await Task.Delay(10);
            return _turmas.FirstOrDefault(t => t.Id == id);
        }

        // 🔹 Adicionar turma
        public async Task<Turma> AdicionarTurma(Turma turma)
        {
            await Task.Delay(10);
            turma.Id = _proximoId++;
            _turmas.Add(turma);
            return turma;
        }

        // 🔹 Atualizar turma
        public async Task<Turma> AtualizarTurma(Turma turma)
        {
            await Task.Delay(10);
            var existente = _turmas.FirstOrDefault(t => t.Id == turma.Id);
            if (existente != null)
            {
                var index = _turmas.IndexOf(existente);
                _turmas[index] = turma;
            }
            return turma;
        }

        // 🔹 Remover turma
        public async Task<bool> RemoverTurma(int id)
        {
            await Task.Delay(10);
            var turma = _turmas.FirstOrDefault(t => t.Id == id);
            if (turma != null)
            {
                _turmas.Remove(turma);
                return true;
            }
            return false;
        }
    }
}
