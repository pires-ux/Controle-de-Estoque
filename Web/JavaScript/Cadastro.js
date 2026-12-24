
const API_URL = "https://controle-de-estoque-nb40.onrender.com/api/Usuario/cadastro";

const form = document.querySelector(".cadastro");

form.addEventListener("submit", async (event) => {
    event.preventDefault();

    const usuario = {
        nome: document.querySelector("#nome").value,
        email: document.querySelector("#email").value,
        senha: document.querySelector("#senha").value
    };

    try {
        const response = await fetch(API_URL, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(usuario)
        });

        if (!response.ok) {
            throw new Error(`Erro HTTP: ${response.status}`);
        }

        console.log("Usuário cadastrado com sucesso!")
        var resultado = await response.json()
        localStorage.setItem("token", resultado.token)
        
        window.location.href = "../Html/Tela_Principal.html"

        form.reset();
        

    } catch (error) {
        console.error("Erro:", error);
        alert("erro ao cadastrar usuario");
    }
});
