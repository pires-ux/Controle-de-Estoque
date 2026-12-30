import * as Api from "./Api.js";


let produtos = [];

let mensagemVazia = "Carregando produtos...";

const productRows = document.querySelector("#productRows");
const searchInput = document.querySelector("#searchInput");
const categoryFilter = document.querySelector("#categoryFilter");
const modal = document.querySelector("#productModal");
const productForm = document.querySelector("#productForm");

const money = value => Number(value || 0).toLocaleString("pt-BR", {
    style: "currency",
    currency: "BRL"
});

// NORMALIZAR OS DADOS RECEBIDOS DA API
function normalizarProduto(produto) {
    return {
        id: Number(produto.id ?? produto.Id),
        nome: produto.nomeProduto ?? produto.NomeProduto ?? produto.produtoNome ?? produto.ProdutoNome ?? produto.nome ?? produto.Nome ?? "",
        descricao: produto.descricao ?? produto.Descricao ?? "",
        preco: Number(produto.preco ?? produto.Preco ?? 0),
        quantidade: Number(produto.quantidade ?? produto.Quantidade ?? produto.estoque ?? produto.Estoque ?? 0)
    };
}

// LISTAR PRODUTOS
async function listarProdutos() {
    try {
        const resultado = await Api.Mostrar();
        if (!resultado) return;
        if (!Array.isArray(resultado)) throw new Error("A API não retornou uma lista de produtos.");
        produtos = resultado.map(normalizarProduto);
        renderizarProdutos();
    } catch (error) {
        console.error(error);
        mensagemVazia = "Não foi possível carregar os produtos.";
        produtos = [];
        renderizarProdutos();
        alert("Erro ao carregar os produtos.");
    }
}

// RENDERIZAR TABELA
function renderizarProdutos() {
    const pesquisa = searchInput.value.trim().toLowerCase();
    const categoria = categoryFilter.value;
    const filtrados = produtos.filter(produto =>
        produto.nome.toLowerCase().includes(pesquisa) &&
        (!categoria || produto.descricao === categoria)
    );

    productRows.innerHTML = "";

    if (filtrados.length === 0) {
        const linha = document.createElement("tr");
        const celula = document.createElement("td");
        celula.colSpan = 6;
        celula.textContent = produtos.length ? "Nenhum produto encontrado." : mensagemVazia;
        linha.appendChild(celula);
        productRows.appendChild(linha);
    }

    filtrados.forEach(produto => {
        const linha = document.createElement("tr");
        linha.dataset.id = produto.id;

        const valores = [
            produto.nome,
            produto.descricao,
            money(produto.preco),
            String(produto.quantidade),
            money(produto.preco * produto.quantidade)
        ];

        valores.forEach(valor => {
            const celula = document.createElement("td");
            celula.textContent = valor;
            linha.appendChild(celula);
        });

        const acoes = document.createElement("td");
        const grupo = document.createElement("div");
        grupo.className = "actions";

        const editar = document.createElement("button");
        editar.type = "button";
        editar.className = "action-button edit-button";
        editar.dataset.action = "edit";
        editar.dataset.id = produto.id;
        editar.textContent = "Editar";

        const excluir = document.createElement("button");
        excluir.type = "button";
        excluir.className = "action-button delete-button";
        excluir.dataset.action = "delete";
        excluir.dataset.id = produto.id;
        excluir.textContent = "Excluir";

        grupo.append(editar, excluir);
        acoes.appendChild(grupo);
        linha.appendChild(acoes);
        productRows.appendChild(linha);
    });

    atualizarResumo(filtrados.length);
}

// ATUALIZAR RESUMO
function atualizarResumo(totalFiltrado) {
    document.querySelector("#totalProducts").textContent = produtos.length;
    const quantidade = produtos.reduce((total, produto) => total + produto.quantidade, 0);
    const valor = produtos.reduce((total, produto) => total + produto.preco * produto.quantidade, 0);
    document.querySelector("#totalStock").textContent = quantidade;
    document.querySelector("#totalValue").textContent = money(valor);
    document.querySelector("#recordCount").textContent = `Mostrando ${totalFiltrado} de ${produtos.length} registros`;
}

// ABRIR MODAL
function abrirModal(produto = null) {
    productForm.reset();
    document.querySelector("#productId").value = produto?.id ?? "";
    document.querySelector("#productName").value = produto?.nome ?? "";
    document.querySelector("#productCategory").value = produto?.descricao ?? "";
    document.querySelector("#productPrice").value = produto?.preco ?? "";
    document.querySelector("#productQuantity").value = produto?.quantidade ?? "";
    document.querySelector("#modalTitle").textContent = produto ? "Editar produto" : "Adicionar produto";
    modal.hidden = false;
    document.querySelector("#productName").focus();
}

function fecharModal() {
    modal.hidden = true;
}

// SALVAR PRODUTO
productForm.addEventListener("submit", async event => {
    event.preventDefault();
    const id = document.querySelector("#productId").value;
    const nome = document.querySelector("#productName").value.trim();
    const descricao = document.querySelector("#productCategory").value.trim();
    const preco = Number(document.querySelector("#productPrice").value);
    const quantidade = Number(document.querySelector("#productQuantity").value);
    const botao = productForm.querySelector('button[type="submit"]');

    if (!nome || !descricao || !Number.isFinite(preco) || preco < 0 || !Number.isInteger(quantidade) || quantidade < 0) {
        alert("Confira os dados informados.");
        return;
    }

    const novoProduto = id
        ? { nomeProduto: nome, descricao, preco, quantidade, totalValor: preco * quantidade }
        : { nomeProduto: nome, descricao, preco, estoque: quantidade, totalValor: preco * quantidade };

    botao.disabled = true;
    try {
        const sucesso = id
            ? await Api.Editar(Number(id), novoProduto)
            : await Api.Adicionar(novoProduto);

        if (!sucesso) {
            alert("A operação não foi concluída. Verifique os dados e tente novamente.");
            return;
        }

        fecharModal();
        await listarProdutos();
    } catch (error) {
        console.error(error);
        alert("Não foi possível salvar o produto.");
    } finally {
        botao.disabled = false;
    }
});

// EDITAR E EXCLUIR
productRows.addEventListener("click", async event => {
    const botao = event.target.closest("button[data-action]");
    if (!botao) return;

    const id = Number(botao.dataset.id);
    const produto = produtos.find(item => item.id === id);
    if (!produto) return;

    if (botao.dataset.action === "edit") {
        abrirModal(produto);
        return;
    }

    if (botao.dataset.action === "delete") {
        if (!confirm(`Deseja excluir ${produto.nome}?`)) return;

        botao.disabled = true;
        try {
            const sucesso = await Api.Excluir(id);
            if (!sucesso) {
                alert("Não foi possível excluir o produto.");
                return;
            }
            await listarProdutos();
        } catch (error) {
            console.error(error);
            alert("Não foi possível excluir o produto.");
        } finally {
            botao.disabled = false;
        }
    }
});

searchInput.addEventListener("input", renderizarProdutos);
categoryFilter.addEventListener("change", renderizarProdutos);
document.querySelector("#addButton").addEventListener("click", () => abrirModal());
document.querySelector("#closeModal").addEventListener("click", fecharModal);
document.querySelector("#cancelModal").addEventListener("click", fecharModal);
modal.addEventListener("click", event => {
    if (event.target === modal) fecharModal();
});
document.addEventListener("keydown", event => {
    if (event.key === "Escape" && !modal.hidden) fecharModal();
});

listarProdutos();