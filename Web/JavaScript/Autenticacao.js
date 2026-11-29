export function headersAutenticados(conteudoJson = false) {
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
