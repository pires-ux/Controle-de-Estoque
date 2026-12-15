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

        nome: produto.nomeProduto
            ?? produto.NomeProduto
            ?? produto.produtoNome
            ?? produto.ProdutoNome
            ?? produto.nome
            ?? produto.Nome
            ?? "",

        descricao: produto.descricao
            ?? produto.Descricao
            ?? "",

        preco: Number(produto.preco ?? produto.Preco ?? 0),

        quantidade: Number(
            produto.quantidade
            ?? produto.Quantidade
            ?? produto.estoque
            ?? produto.Estoque
            ?? 0
        )
    };
}

// LISTAR PRODUTOS
async function listarProdutos() {
    try {
        const resultado = await Api.Mostrar();

        if (!resultado) return;

        if (!Array.isArray(resultado)) {
            throw new Error("A API não retornou uma lista de produtos.");
        }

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

    const filtrados = produtos.filter(produto => {
        const correspondeNome = produto.nome.toLowerCase().includes(pesquisa);

        const correspondeCategoria =
            !categoria || produto.descricao === categoria;

        return correspondeNome && correspondeCategoria;
    });

    productRows.innerHTML = "";

    if (filtrados.length === 0) {
        const linha = document.createElement("tr");

        linha.innerHTML = `
            <td colspan="7">
                ${produtos.length ? "Nenhum produto encontrado." : mensagemVazia}
            </td>
        `;

        productRows.appendChild(linha);
    }

    filtrados.forEach(produto => {
        const linha = document.createElement("tr");

        linha.dataset.id ="${produto.id}"
        linha.innerHTML = `
            <td>${produto.nome}</td>
            <td>${produto.descricao}</td>
            <td>${money(produto.preco)}</td>
            <td>${produto.quantidade}</td>
            <td>${money(produto.preco * produto.quantidade)}</td>

            <td>
                <div class="actions">

                    <button
                        class="action-button edit-button"
                        data-action="edit"
                        data-id="${produto.id}">
                        ✎
                    </button>

                    <button
                        class="action-button delete-button"
                        data-action="delete"
                        data-id="${produto.id}">
                        ▤
                    </button>

                </div>
            </td>
        `;

        productRows.appendChild(linha);
    });

    atualizarResumo(filtrados.length);
}

// ATUALIZAR CARDS
function atualizarResumo(totalFiltrado) {
    document.querySelector("#totalProducts").textContent =
        produtos.length;

    const quantidade = produtos.reduce(
        (total, produto) => total + produto.quantidade, 0
    );

    const valor = produtos.reduce(
        (total, produto) =>
            total + produto.preco * produto.quantidade, 0
    );

    document.querySelector("#totalStock").textContent = quantidade;

    document.querySelector("#totalValue").textContent =
        money(valor);

    document.querySelector("#recordCount").textContent =
        `Mostrando ${totalFiltrado} de ${produtos.length} registros`;
}

// ABRIR MODAL
function abrirModal(produto = null) {
    productForm.reset();

    document.querySelector("#productId").value =
        produto?.id ?? "";

    document.querySelector("#productName").value =
        produto?.nome ?? "";

    document.querySelector("#productCategory").value =
        produto?.descricao ?? "";

    document.querySelector("#productPrice").value =
        produto?.preco ?? "";

    document.querySelector("#productQuantity").value =
        produto?.quantidade ?? "";

    document.querySelector("#modalTitle").textContent =
        produto ? "Editar produto" : "Adicionar produto";

    modal.hidden = false;
}

// FECHAR MODAL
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

    const quantidade = Number(
        document.querySelector("#productQuantity").value
    );

    const botao = productForm.querySelector('button[type="submit"]');

    // OBJETO ENVIADO PARA A API
    const novoProduto = id
        ? {
            nomeProduto: nome,
            descricao: descricao,
            preco: preco,
            quantidade: quantidade,
            totalValor: Math.round(preco * quantidade)
        }
        : {
            nomeProduto: nome,
            descricao: descricao,
            preco: preco,
            estoque: quantidade,
            totalValor: preco * quantidade
        };

    botao.disabled = true;

    try {
        let sucesso;

        if (id) {
            sucesso = await Api.Editar(Number(id), novoProduto);
        } else {
            sucesso = await Api.Adicionar(novoProduto);
        }

        console.log("Resultado da operação:", sucesso);

        if (!sucesso) return;

        fecharModal();

        await listarProdutos();

        console.log(id
            ? "Produto atualizado com sucesso!"
            : "Produto adicionado com sucesso!");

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

    // EDITAR
    if (botao.dataset.action === "edit") {
        abrirModal(produto);
        return;
    }

    // EXCLUIR
    if (botao.dataset.action === "delete") {

        if (!confirm(`Deseja excluir ${produto.nome}?`)) {
            return;
        }

        botao.disabled = true;

        try {
            const sucesso = await Api.Excluir(id);

            if (!sucesso) return;

            await listarProdutos();

            alert("Produto excluído com sucesso!");

        } catch (error) {
            console.error(error);
            alert("Não foi possível excluir o produto.");

        } finally {
            botao.disabled = false;
        }
    }
});

// PESQUISA
searchInput.addEventListener("input", renderizarProdutos);

// FILTRO
categoryFilter.addEventListener("change", renderizarProdutos);

// BOTÃO ADICIONAR
document.querySelector("#addButton").addEventListener("click", () => {
    abrirModal();
});

// FECHAR MODAL
document.querySelector("#closeModal").addEventListener("click", fecharModal);

document.querySelector("#cancelModal").addEventListener("click", fecharModal);

modal.addEventListener("click", event => {
    if (event.target === modal) {
        fecharModal();
    }
});

// MENU RESPONSIVO
document.querySelector("#menuToggle").addEventListener("click", () => {
    document.querySelector("#sidebar").classList.toggle("open");
});

// SAIR
document.querySelector("#logoutButton").addEventListener("click", () => {
    localStorage.removeItem("token");

    window.location.href = "../Html/Login.html";
});

// NAVEGAÇÃO
document.querySelectorAll(".nav-link").forEach(link => {
    link.addEventListener("click", () => {

        document.querySelectorAll(".nav-link").forEach(item => {
            item.classList.remove("active");
        });

        link.classList.add("active");

        if (window.innerWidth <= 760) {
            document.querySelector("#sidebar").classList.remove("open");
        }
    });
});

// INICIAR PAINEL
listarProdutos();