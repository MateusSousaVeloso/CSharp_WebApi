using Mateus_WebApi.DataContext;
using Mateus_WebApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Mateus_WebApi.Service
{
    public class AlunoService : IAlunoInterface
    {    
        private readonly ApplicationDbContext _context;
        public AlunoService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<ServiceResponse<List<AlunoModel>>> GetAlunos()
        {
            ServiceResponse<List<AlunoModel>> serviceResponse = new ServiceResponse<List<AlunoModel>>();

            try
            {
                serviceResponse.Dados = _context.Alunos.ToList();
                if (serviceResponse.Dados.Count == 0)
                {
                    serviceResponse.Mensagem = "Nenhum Dado Encontrado!";
                }
            }
            catch (Exception ex)
            {
                serviceResponse.Success = false;
                serviceResponse.Mensagem = ex.Message;
            }
            return serviceResponse;
        }

        public async Task<ServiceResponse<AlunoModel>> GetAlunoById(int id)
        {
            ServiceResponse<AlunoModel> serviceResponse = new ServiceResponse<AlunoModel>();

            try
            {
                AlunoModel? aluno = _context.Alunos.FirstOrDefault(x => x.Id == id); 
                if (aluno == null)
                {
                    serviceResponse.Dados = null;
                    serviceResponse.Mensagem = "Nenhum Aluno Encontrado!";
                    serviceResponse.Success = false;
                }
                else
                {
                    serviceResponse.Dados = aluno;
                }
            }
            catch (Exception ex)
            {
                serviceResponse.Success = false;
                serviceResponse.Mensagem = ex.Message;
            }
            return serviceResponse;
        }

        public async Task<ServiceResponse<List<AlunoModel>>> CreateAluno(AlunoModel novoAluno)
        {
            ServiceResponse<List<AlunoModel>> serviceResponse = new ServiceResponse<List<AlunoModel>>();

            try
            {
                if (novoAluno == null)
                {
                    serviceResponse.Dados = null;
                    serviceResponse.Mensagem = "Favor informar dados!";
                    serviceResponse.Success = false;
                    return serviceResponse; 
                }

                _context.Alunos.Add(novoAluno);
                await _context.SaveChangesAsync();
                serviceResponse.Dados = _context.Alunos.ToList();
            }
            catch (Exception ex)
            {
                serviceResponse.Success = false;
                serviceResponse.Mensagem = ex.Message;
            }
            return serviceResponse;
        }

        public async Task<ServiceResponse<List<AlunoModel>>> UpdateAluno(AlunoModel editadoAluno)
        {
            ServiceResponse<List<AlunoModel>> serviceResponse = new ServiceResponse<List<AlunoModel>>();

            try
            {
                AlunoModel? aluno = _context.Alunos.AsNoTracking().FirstOrDefault(x => x.Id == editadoAluno.Id);
                if (aluno == null)
                {
                    serviceResponse.Dados = null;
                    serviceResponse.Mensagem = "Nenhum Aluno Encontrado!";
                    serviceResponse.Success = false;
                    return serviceResponse;
                }

                aluno.AtualizadoEm = DateTime.Now.ToLocalTime();
                _context.Alunos.Update(editadoAluno);
                await _context.SaveChangesAsync();

                serviceResponse.Dados = _context.Alunos.ToList();
            }
            catch (Exception ex)
            {
                serviceResponse.Success = false;
                serviceResponse.Mensagem = ex.Message;
            }
            return serviceResponse;
        }        
        public async Task<ServiceResponse<List<AlunoModel>>> DeleteAluno(int id)
        {
            ServiceResponse<List<AlunoModel>> serviceResponse = new ServiceResponse<List<AlunoModel>>();

            try
            {
                AlunoModel? aluno = _context.Alunos.AsNoTracking().FirstOrDefault(x => x.Id == id);
                if (aluno == null)
                {
                    serviceResponse.Dados = null;
                    serviceResponse.Mensagem = "Nenhum Aluno Encontrado!";
                    serviceResponse.Success = false;
                    return serviceResponse;
                }

                _context.Alunos.Remove(aluno);
                await _context.SaveChangesAsync();

                serviceResponse.Dados = _context.Alunos.ToList();
            }
            catch (Exception ex)
            {
                serviceResponse.Success = false;
                serviceResponse.Mensagem = ex.Message;
            }
            return serviceResponse;
        }

        public async Task<ServiceResponse<List<AlunoModel>>> InativaAluno(int id)
        {
            ServiceResponse<List<AlunoModel>> serviceResponse = new ServiceResponse<List<AlunoModel>>();

            try
            {
                AlunoModel? aluno = _context.Alunos.FirstOrDefault(x => x.Id == id);
                if (aluno == null)
                {
                    serviceResponse.Dados = null;
                    serviceResponse.Mensagem = "Nenhum Aluno Encontrado!";
                    serviceResponse.Success = false;
                    return serviceResponse;
                }

                aluno.Ativo = !aluno.Ativo;
                aluno.AtualizadoEm = DateTime.Now.ToLocalTime();

                _context.Alunos.Update(aluno);
                await _context.SaveChangesAsync();

                serviceResponse.Dados = _context.Alunos.ToList();
            }
            catch (Exception ex)
            {
                serviceResponse.Success = false;
                serviceResponse.Mensagem = ex.Message;
            }
            return serviceResponse;
        }
    }
}
