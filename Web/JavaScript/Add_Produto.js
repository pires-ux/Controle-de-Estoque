const apiAdicionar = "https://localhost:7140/api/Produto/AddProduto"

import { headersAutenticados } from "./Autenticacao.js";
//Tela Add_Produto 
//---------------------------------------------------------------------


const forms = document.querySelector("#adicionar")

forms.addEventListener("submit", async (event) => {
    event.preventDefault()

    var preco = Number(document.querySelector("#Addpreco").value)
    var estoque = Number(document.querySelector("#Addestoque").value)

    const produto = {
        nomeproduto: document.querySelector("#AddProduto").value,
        descricao: document.querySelector("#Adddescricao").value,
        preco: preco,
        estoque: estoque,
        totalValor: Multiplicar(estoque, preco)
    }

    try{
        const response = await fetch(apiAdicionar, {
            method: "POST",
            headers: headersAutenticados(true),
            body: JSON.stringify(produto)
        })

        if(!response.ok){
            alert("erro ao adicionar produto")
            throw new Error(response.status)
        }else{
            alert("produto adicionado")
            window.location.href = "../Html/Tela_Principal.html"
        }
    }
    catch(error){
        console.error("erro ao acessar api", error)

    }

})

function Multiplicar(estoque, valor){
    var result = estoque * valor;
    return result
}




