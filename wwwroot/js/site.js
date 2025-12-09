function abrirDetalhes(idCartao) {
    fetch(`/Home/DetalhesCartao?id=${idCartao}`)
        .then(response => response.text())
        .then(html => {
            document.getElementById('modal-container').innerHTML = html;
        })
        .catch(error => console.error('Erro ao carregar detalhes:', error));
}

function fecharModal() {
    document.getElementById('modal-container').innerHTML = '';
}

function atualizarPosicoes() {
    const listaId = document.getElementById('selectLista').value;
    const selectPosicao = document.getElementById('selectPosicao');
    
    // Fazer uma requisição para obter o número de cards na lista selecionada
    fetch(`/Home/ObterPosicoesLista?listaId=${listaId}`)
        .then(response => response.json())
        .then(data => {
            selectPosicao.innerHTML = '';
            
            for (let i = 1; i <= data.totalPosicoes; i++) {
                const option = document.createElement('option');
                option.value = i;
                option.text = `Posição ${i}`;
                selectPosicao.appendChild(option);
            }
            
            // Adicionar opção "Última posição"
            const optionUltima = document.createElement('option');
            optionUltima.value = data.totalPosicoes + 1;
            optionUltima.text = `Posição ${data.totalPosicoes + 1} (Última)`;
            selectPosicao.appendChild(optionUltima);
        })
        .catch(error => console.error('Erro ao atualizar posições:', error));
}