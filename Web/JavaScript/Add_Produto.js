const apiAdicionar = "https://localhost:7140/api/Produto/AddProduto"

import { headersAutenticados } from "./Api.js";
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
  

})

function Multiplicar(estoque, valor){
    var result = estoque * valor;
    return result
}




