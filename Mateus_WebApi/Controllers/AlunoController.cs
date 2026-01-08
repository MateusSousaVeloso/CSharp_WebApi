using System.Threading.Tasks;
using Mateus_WebApi.Models;
using Mateus_WebApi.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mateus_WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlunoController : ControllerBase
    {
        private readonly IAlunoInterface _alunoInterface;
        public AlunoController(IAlunoInterface alunoInterface)
        {
            _alunoInterface = alunoInterface;
        }

        [HttpGet]
        public async Task<ActionResult<ServiceResponse<List<AlunoModel>>>> GetAlunos()
        {
            return Ok(await _alunoInterface.GetAlunos());
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceResponse<AlunoModel>>> GetAlunoById(int id)
        {
            ServiceResponse<AlunoModel> serviceResponse = await _alunoInterface.GetAlunoById(id);
            return Ok(serviceResponse);
        }
        [HttpPost]
        public async Task<ActionResult<ServiceResponse<List<AlunoModel>>>> CreateAluno(AlunoModel novoAluno)
        {
            return Ok(await _alunoInterface.CreateAluno(novoAluno));
        }
        [HttpPut]
        public async Task<ActionResult<ServiceResponse<List<AlunoModel>>>> UpdateAluno(AlunoModel editadoAluno)
        {
            ServiceResponse<List<AlunoModel>> serviceResponse = await _alunoInterface.UpdateAluno(editadoAluno);
            return Ok(serviceResponse);
        }         
        [HttpDelete]
        public async Task<ActionResult<ServiceResponse<List<AlunoModel>>>> DeleteAluno(int id)
        {
            ServiceResponse<List<AlunoModel>> serviceResponse = await _alunoInterface.DeleteAluno(id);
            return Ok(serviceResponse);
        } 

        [HttpPut("inativaAluno")]
        public async Task<ActionResult<ServiceResponse<AlunoModel>>> InativaAluno(int id)
        {
            ServiceResponse<List<AlunoModel>> serviceResponse = await _alunoInterface.InativaAluno(id);
            return Ok(serviceResponse);
        }
    }
}
