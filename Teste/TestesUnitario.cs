
using Api;
using Api.DTOs;
using Api.DTOs.UsuarioDTO;
using Api.Models;
using Api.Repositorys.Interface;
using Api.Services;
using Api.Services.Interface;
using Castle.Core.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using Moq;
using Xunit;

namespace Teste
{
    public class TestesUnitario
    {

        public Usuario usuario()
        {
            return new Usuario
            {
                Id = 1,
                Nome = "Adriano",
                Email = "adriano@gmail.com",
                Senha = "123456"
            };
        }

        [Fact]
        public async Task CriarUsuario()
        {
            var mock = new Mock<IUsuarioRepository>();
            var mockLogger = new Mock<ILogger<ServiceUsuario>>();
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "minha-chave-de-teste-com-mais-de-32-caracteres"
            })
                .Build();
            var tokenService = new TokenService(configuration);
            var criarUsuario = new CriarUsuarioDTO
            {
                Nome = "Adriano",
                Email = "adriano@gmail.com",
                Senha = "123456"
            };
            mock.Setup(r => r.CriarUsuario(criarUsuario)).ReturnsAsync(usuario());

            var service = new ServiceUsuario(mock.Object, mockLogger.Object, tokenService);

            var resultado = await service.CriarUsuario(criarUsuario);

            Assert.NotNull(resultado);
            Assert.NotNull(resultado?.usuario.Id);

            mock.Verify(r => r.CriarUsuario(criarUsuario), Times.Once);
        }


        [Fact]
        public async Task CriarUsuario_Email_Ou_Senha_Incorreta()
        {
            var mock = new Mock<IUsuarioRepository>();
            var mockLogger = new Mock<ILogger<ServiceUsuario>>();
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "minha-chave-de-teste-com-mais-de-32-caracteres"
            })
                .Build();
            var tokenService = new TokenService(configuration);
            var criarUsuario = new CriarUsuarioDTO
            {
                Nome = "Adriano",
                Email = "adriano@gmail.com",
                Senha = "123456"
            };
            mock.Setup(r => r.VerificarEmail(criarUsuario.Email)).ReturnsAsync(true);

            var service = new ServiceUsuario(mock.Object, mockLogger.Object, tokenService);

            var resultado = await service.CriarUsuario(criarUsuario);

            Assert.Null(resultado);

            mock.Verify(r => r.CriarUsuario(criarUsuario), Times.Never);

        }


        [Fact]
        public async Task CriarUsuario_excecao()
        {
            var mock = new Mock<IUsuarioRepository>();
            var mockLogger = new Mock<ILogger<ServiceUsuario>>();
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "minha-chave-de-teste-com-mais-de-32-caracteres"
            })
                .Build();
            var tokenService = new TokenService(configuration);
            var criarUsuario = new CriarUsuarioDTO
            {
                Nome = "Adriano",
                Email = "adriano@gmail.com",
                Senha = "123456"
            };
            mock.Setup(r => r.CriarUsuario(criarUsuario)).ThrowsAsync(new Exception("Erro ao criar conta"));

            var service = new ServiceUsuario(mock.Object, mockLogger.Object, tokenService);

            await Assert.ThrowsAsync<Exception>(() => service.CriarUsuario(criarUsuario));

            mock.Verify(r => r.CriarUsuario(criarUsuario), Times.Once);
        }


        [Fact]
        public async Task Login()
        {
            var mock = new Mock<IUsuarioRepository>();
            var mockLogger = new Mock<ILogger<ServiceUsuario>>();
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "minha-chave-de-teste-com-mais-de-32-caracteres"
            })
                .Build();
            var tokenService = new TokenService(configuration);
            var logar = new LoginDTO
            {
                Email = "adriano@gmail.com",
                Senha = "123456"
            };

            mock.Setup(r => r.BuscarEmail(logar.Email)).ReturnsAsync(usuario());

            var service = new ServiceUsuario(mock.Object, mockLogger.Object, tokenService);

            var resultado = service.LogarUsuario(logar);

            Assert.NotNull(resultado);

            mock.Verify(r => r.BuscarEmail(logar.Email), Times.Once);

        }


        [Fact]
        public async Task Login_EmailIncorreto()
        {
            var mock = new Mock<IUsuarioRepository>();
            var mockLogger = new Mock<ILogger<ServiceUsuario>>();
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "minha-chave-de-teste-com-mais-de-32-caracteres"
            })
                .Build();
            var tokenService = new TokenService(configuration);
            var logar = new LoginDTO
            {
                Email = "adriano@gmail.com",
                Senha = "12345"
            };

            mock.Setup(r => r.BuscarEmail(logar.Email)).ReturnsAsync((Usuario)null!);

            var service = new ServiceUsuario(mock.Object, mockLogger.Object, tokenService);

            var resultado = await service.LogarUsuario(logar);

            Assert.Null(resultado);

            mock.Verify(r => r.BuscarEmail(logar.Email), Times.Once);
        }



        [Fact]
        public async Task Login_Excecao()
        {
            var mock = new Mock<IUsuarioRepository>();
            var mockLogger = new Mock<ILogger<ServiceUsuario>>();
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "minha-chave-de-teste-com-mais-de-32-caracteres"
            })
                .Build();
            var tokenService = new TokenService(configuration);
            var logar = new LoginDTO
            {
                Email = "adriano@gmail.com",
                Senha = "12345"
            };

            mock.Setup(r => r.BuscarEmail(logar.Email)).ThrowsAsync(new Exception("erro ao fazer login"));

            var service = new ServiceUsuario(mock.Object, mockLogger.Object, tokenService);

            await Assert.ThrowsAsync<Exception>(() => service.LogarUsuario(logar));

            mock.Verify(r => r.BuscarEmail(logar.Email), Times.Once);
        }
    }
}
