using Api;
using Api.DTOs.ProdutoDTO;
using Api.DTOs.UsuarioDTO;
using Api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web.TokenCacheProviders;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Teste
{
    public class TesteIntegrado: IClassFixture<ConfiguracaoDeBanco>
    {
        private readonly HttpClient _client;

        public TesteIntegrado(ConfiguracaoDeBanco factory)
        {
            factory.LimparBanco();
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Cadastro_Sucesso()
        {

            var criar = new CriarUsuarioDTO
            {
                Nome = "teste",
                Email = "teste@gmail.com",
                Senha = "0923242"
            };
            var json = JsonSerializer.Serialize(criar);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var result = await _client.PostAsync("api/Usuario/cadastro", content);

            Assert.True(
            result.IsSuccessStatusCode,
            $"Status: {result.StatusCode}. Resposta: {await result.Content.ReadAsStringAsync()}"
            );

            
        }


        [Fact]
        public async Task Cadastro_Email_Existente()
        {
            await Cadastro_Sucesso();
            var criar = new CriarUsuarioDTO
            {
                Nome = "teste",
                Email = "teste@gmail.com",
                Senha = "0923242"
            };
            var json = JsonSerializer.Serialize(criar);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var result = await _client.PostAsync("api/Usuario/cadastro", content);

            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
        }


        [Fact]
        public async Task Login()
        {
            await Cadastro_Sucesso();
            var login = new LoginDTO
            {
                Email = "teste@gmail.com",
                Senha = "0923242"
            };
            var json = JsonSerializer.Serialize(login);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var result = await _client.PostAsync("api/Usuario/login", content);
            


            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            
        }


        [Fact]
        public async Task login_nao_Existe()
        {
            var login = new LoginDTO
            {
                Email = "teste@gmail.com",
                Senha = "0923242"
            };
            var json = JsonSerializer.Serialize(login);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var result = await _client.PostAsync("api/Usuario/login", content);

            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
        }



        [Fact]
        public async Task Adicionar_Produto()
        {
            //Cadastro
            var criar = new CriarUsuarioDTO
            {
                Nome = "teste",
                Email = "teste@gmail.com",
                Senha = "0923242"
            };
            var json = JsonSerializer.Serialize(criar);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var result = await _client.PostAsync("api/Usuario/cadastro", content);

            Assert.True(
            result.IsSuccessStatusCode,
            $"Status: {result.StatusCode}. Resposta: {await result.Content.ReadAsStringAsync()}"
            );

            var resposta = await result.Content.ReadFromJsonAsync<ResponseUsuarioDTO>();
            Assert.NotNull(resposta?.token);
            

            var novoProduto = new AdicionarProdutoDTO
            {
                NomeProduto = "arroz 5kg",
                Descricao = "alimento",
                Preco = 24,
                Estoque = 51,
                UsuarioId = 1,
                TotalValor = 1224,
            };

            var jsonProduto = JsonSerializer.Serialize(novoProduto);
            var contentProduto = new StringContent(jsonProduto, Encoding.UTF8, "application/json");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", resposta?.token);
            var resultProduto = await _client.PostAsync("api/Produto/AddProduto", contentProduto);

            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        }



        [Fact]
        public async Task ProdutoEditar()
        {
            //Cadastro
            var criar = new CriarUsuarioDTO
            {
                Nome = "teste",
                Email = "teste@gmail.com",
                Senha = "0923242"
            };
            var json = JsonSerializer.Serialize(criar);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var result = await _client.PostAsync("api/Usuario/cadastro", content);

            Assert.True(
            result.IsSuccessStatusCode,
            $"Status: {result.StatusCode}. Resposta: {await result.Content.ReadAsStringAsync()}"
            );

            var resposta = await result.Content.ReadFromJsonAsync<ResponseUsuarioDTO>();
            Assert.NotNull(resposta?.token);

            //Adicionar Produto ------------------------------
            var novoProduto = new AdicionarProdutoDTO
            {
                NomeProduto = "arroz 5kg",
                Descricao = "alimento",
                Preco = 24,
                Estoque = 51,
                UsuarioId = 1,
                TotalValor = 1224,
            };

            var jsonProduto1 = JsonSerializer.Serialize(novoProduto);
            var contentProduto1 = new StringContent(jsonProduto1, Encoding.UTF8, "application/json");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", resposta?.token);
            var resultProduto1 = await _client.PostAsync("api/Produto/AddProduto", contentProduto1);

            Assert.Equal(HttpStatusCode.OK, result.StatusCode);



            //Mostrar ------------------------------------
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", resposta?.token);
            var resultato = await _client.GetAsync("api/Produto/Mostrar");

            Assert.Equal(HttpStatusCode.OK, resultato.StatusCode);

            var respos = await resultato.Content.ReadAsStringAsync();
            var produtos = await resultato.Content.ReadFromJsonAsync<List<Produto>>();
            var id = 0;
            foreach (var produto in produtos!)
            {
                id = produto.Id;
            }


            //Editar Produto -------------------------------
            var EditProduto = new EditProdutoDTO
            {
                NomeProduto = "Uva 500g",
                Descricao = "fruta",
                Preco = 15,
                TotalValor = 1224,
                Quantidade = 20
            };


            
            var jsonProduto = JsonSerializer.Serialize(EditProduto);
            var contentProduto = new StringContent(jsonProduto, Encoding.UTF8, "application/json");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", resposta?.token);
            var resultProduto = await _client.PutAsync($"api/Produto/EditarProduto/{id}", contentProduto);

            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        }


        [Fact]
        public async Task DeletarProduto()
        {


            //Cadastro
            var criar = new CriarUsuarioDTO
            {
                Nome = "teste",
                Email = "teste@gmail.com",
                Senha = "0923242"
            };
            var json = JsonSerializer.Serialize(criar);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var result = await _client.PostAsync("api/Usuario/cadastro", content);

            Assert.True(
            result.IsSuccessStatusCode,
            $"Status: {result.StatusCode}. Resposta: {await result.Content.ReadAsStringAsync()}"
            );

            var resposta = await result.Content.ReadFromJsonAsync<ResponseUsuarioDTO>();
            Assert.NotNull(resposta?.token);


            //Adicionar Produto----------------------------
            var novoProduto = new AdicionarProdutoDTO
            {
                NomeProduto = "arroz 5kg",
                Descricao = "alimento",
                Preco = 24,
                Estoque = 51,
                UsuarioId = 1,
                TotalValor = 1224,
            };

            var jsonProduto1 = JsonSerializer.Serialize(novoProduto);
            var contentProduto1 = new StringContent(jsonProduto1, Encoding.UTF8, "application/json");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", resposta?.token);
            var resultProduto1 = await _client.PostAsync("api/Produto/AddProduto", contentProduto1);

            //Mostrar ------------------------------------
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", resposta?.token);
            var resultato = await _client.GetAsync("api/Produto/Mostrar");

            Assert.Equal(HttpStatusCode.OK, resultato.StatusCode);

            var respos = await resultato.Content.ReadAsStringAsync();
            var produtos = await resultato.Content.ReadFromJsonAsync<List<Produto>>();
            var id = 0;
            foreach (var produto in produtos!)
            {
                id = produto.Id;
            }


            //Excluir ------------------------------------
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", resposta?.token);
            var resultProduto = await _client.DeleteAsync($"api/Produto/Excluir/{id}");

            Assert.Equal(HttpStatusCode.OK, resultProduto.StatusCode);
        }


        [Fact]
        public async Task Mostrar()
        {
            //Cadastro
            var criar = new CriarUsuarioDTO
            {
                Nome = "teste",
                Email = "teste@gmail.com",
                Senha = "0923242"
            };
            var json = JsonSerializer.Serialize(criar);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var result = await _client.PostAsync("api/Usuario/cadastro", content);

            Assert.True(
            result.IsSuccessStatusCode,
            $"Status: {result.StatusCode}. Resposta: {await result.Content.ReadAsStringAsync()}"
            );

            var resposta = await result.Content.ReadFromJsonAsync<ResponseUsuarioDTO>();
            Assert.NotNull(resposta?.token);

            var novoProduto = new AdicionarProdutoDTO
            {
                NomeProduto = "arroz 5kg",
                Descricao = "alimento",
                Preco = 24,
                Estoque = 51,
                UsuarioId = 1,
                TotalValor = 1224,
            };

            var jsonProduto1 = JsonSerializer.Serialize(novoProduto);
            var contentProduto1 = new StringContent(jsonProduto1, Encoding.UTF8, "application/json");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", resposta?.token);
            var resultProduto1 = await _client.PostAsync("api/Produto/AddProduto", contentProduto1);

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", resposta?.token);
            var resultato = await _client.GetAsync("api/Produto/Mostrar");

            Assert.Equal(HttpStatusCode.OK, resultato.StatusCode);

            var respos = await resultato.Content.ReadAsStringAsync();
            
            Console.WriteLine(respos.ToString() + "------------------------------------");
        }
    }
}
