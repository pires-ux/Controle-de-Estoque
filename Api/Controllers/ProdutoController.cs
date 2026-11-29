using Api.DTOs.ProdutoDTO;
using Api.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutoController : ControllerBase
    {

        private readonly IProdutoService _serv;
        private readonly ILogger<ProdutoController> _log;
        public ProdutoController(IProdutoService serv, ILogger<ProdutoController> log)
        {
            _serv = serv;
            _log = log;
        }


        [HttpPost("AddProduto")]
        [Authorize]
        public async Task<IActionResult> AdicionarProduto([FromBody] AdicionarProdutoDTO adicionar)
        {
            var usuarioId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int.TryParse(usuarioId, out int num);
            adicionar.UsuarioId = num;
            var adicionou = await _serv.Adicionar(adicionar);
            if (!adicionou) return BadRequest("erro ao adicionar produto");
            return Ok("Produto adicionado");
        }

        [HttpPut("EditarProduto/{id}")]
        [Authorize]
        public async Task<IActionResult> Editar(int id,[FromBody] EditProdutoDTO edit)
        {
            var usuarioId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int.TryParse(usuarioId, out int num);
            var produto = await _serv.Editar(edit, id, num);
            if (produto == null) return BadRequest("Não ouve mudança no produto");

            return Ok($"Mudança de produto feita");
        }

        [HttpGet("Mostrar")]
        [Authorize]
        public async Task<IActionResult> Mostrar()
        {
            var usuarioId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int.TryParse(usuarioId, out int num);
            var produtos = await _serv.Mostrar(num);
            if(produtos == null)return BadRequest("Nenhum produto encontrado");

            return Ok(produtos);
        }

        [HttpDelete("Excluir/{id}")]
        [Authorize]
        public async Task<IActionResult> Excluir(int id)
        {
            var usuarioId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int.TryParse(usuarioId, out int num);
            if (await _serv.Excluir(id, num)) {
                return Ok("Produto excluido");
            }           
            return BadRequest("produto não encontrado");
        }


    }
}
