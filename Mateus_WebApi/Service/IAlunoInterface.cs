using Mateus_WebApi.Models;

namespace Mateus_WebApi.Service
{
    public interface IAlunoInterface
    {
        Task<ServiceResponse<List<AlunoModel>>> GetAlunos();
        Task<ServiceResponse<AlunoModel>> GetAlunoById(int id);
        Task<ServiceResponse<List<AlunoModel>>> CreateAluno(AlunoModel novoAluno);
        Task<ServiceResponse<List<AlunoModel>>> UpdateAluno(AlunoModel editadoAluno);
        Task<ServiceResponse<List<AlunoModel>>> DeleteAluno(int id);
        Task<ServiceResponse<List<AlunoModel>>> InativaAluno(int id);
    }
}
