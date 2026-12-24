const apiMostrar = "https://controle-de-estoque-nb40.onrender.com/api/Produto/Mostrar";
const apiExcluir = "https://controle-de-estoque-nb40.onrender.com/api/Produto/Excluir";
const apiEditar = "https://controle-de-estoque-nb40.onrender.com/api/Produto/EditarProduto";
const apiAdicionar = "https://controle-de-estoque-nb40.onrender.com/api/Produto/AddProduto";

function headersAutenticados(conteudoJson = false) {
    const token = localStorage.getItem("token");
    const headers = {};

    if (token) {
        headers.Authorization = `Bearer ${token}`;
    }

    if (conteudoJson) {
        headers["Content-Type"] = "application/json";
    }

    return headers;
}

function tratarNaoAutorizado(response) {
    if (response.status === 401) {
        localStorage.removeItem("token");
        window.location.href = "../Html/Login.html";
        return true;
    }

    return false;
}


// --------------------------------------------------
// Função Adicionar
// --------------------------------------------------
export async function Adicionar(produto){
    try{
        const response = await fetch(apiAdicionar, {
            method: "POST",
            headers: headersAutenticados(true),
            body: JSON.stringify(produto)
        })

        if(!response.ok){
            console.error("erro ao adicionar produto")
            throw new Error(response.status)
        }else{
            console.log("produto adicionado")
            window.location.href = "../Html/Tela_Principal.html"
            return true
        }
    }
    catch(error){
        console.error("erro ao acessar api", error)

    }
}


// --------------------------------------------------
// Função Mostrar
// --------------------------------------------------
export async function Mostrar() {   

    const response = await fetch(apiMostrar,{
            method: "GET",
            headers: headersAutenticados()
        });

        if (tratarNaoAutorizado(response)) {
            console.log("Erro na autenticação");
            return;
        }

        const produtos = await response.json();
        return produtos
}



// --------------------------------------------------
// FUNÇÃO DELETE
// --------------------------------------------------
export async function Excluir(id) {

    const response = await fetch(`${apiExcluir}/${id}`, {
        method: "DELETE",
        headers: headersAutenticados()
    });

    if (tratarNaoAutorizado(response)) {
        return false;
    }

    if (response.ok) {

        console.log("Produto deletado");

        return true;

    } else {

        console.error("Erro ao excluir:", response.status);

        return false;
    }
}  


// --------------------------------------------------
//  FUNÇÃO PUT
// --------------------------------------------------

export async function Editar(id, novoProduto) {

    const response = await fetch(`${apiEditar}/${id}`, {
        method: "PUT",
        headers: headersAutenticados(true),
        body: JSON.stringify(novoProduto)
    });

    if (tratarNaoAutorizado(response)) {
        return;
    }

    if (response.ok) {

        console.log("Produto atualizado");
        return true

    } else {

          console.error("Erro ao editar:", response.status);
    }
}