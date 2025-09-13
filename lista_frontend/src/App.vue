<script setup>
import { ref, onMounted } from 'vue';
import api from './services/api';
import TarefasView from './views/Tarefas.vue';
import CategoriasView from './views/Categorias.vue';

// Controla qual aba está ativa ('tarefas' ou 'categorias')
const abaAtiva = ref('tarefas');

// Estado reativo para as listas de dados
const tarefas = ref([]);
const categorias = ref([]);

// Buscar dados da API
async function buscarTarefas() {
  try {
    const response = await api.get('/Tarefas');
    tarefas.value = response.data;
  } catch (error) {
    console.error("Erro ao buscar tarefas:", error);
    alert("Não foi possível carregar as tarefas.");
  }
}

async function buscarCategorias() {
  try {
    const response = await api.get('/Categorias');
    categorias.value = response.data;
  } catch (error) {
    console.error("Erro ao buscar categorias:", error);
    alert("Não foi possível carregar as categorias.");
  }
}

onMounted(() => {
  buscarTarefas();
  buscarCategorias();
});

async function adicionarTarefa(dadosTarefa) {
  try {
    console.log("Dados recebidos do evento para criar tarefa:", dadosTarefa)
    const novaTarefa = {
      descricao: dadosTarefa.descricao,
      CategoriaId: dadosTarefa.categoriaId,
      ativo: true
    };
    await api.post('/Tarefas', novaTarefa);
    await buscarTarefas(); // Atualiza a lista com a nova tarefa
  } catch (error) {
    console.error("Erro ao adicionar tarefa:", error);
    console.error("Detalhes do erro:", error.response?.data);
    alert("Falha ao adicionar a tarefa. Verifique o console para mais detalhes.");
  }
}

async function atualizarTarefa(tarefaParaAtualizar) {
  try {
    await api.put(`/Tarefas/${tarefaParaAtualizar.id}`, tarefaParaAtualizar);
    await buscarTarefas(); // Atualiza a lista com os dados modificados
  } catch (error)        {
    console.error("Erro ao atualizar tarefa:", error);
    alert("Falha ao atualizar a tarefa.");
  }
}

function getHorarioLocalISO() {
  const data = new Date();
  data.setMinutes(data.getMinutes() - data.getTimezoneOffset()); //Horário local
  return data.toISOString().slice(0, -1); // Horário iso sem o Z do timezone
}

async function concluirTarefa(tarefa) {
  try {
    const tarefaAtualizada = {
      ...tarefa,
      ativo: false,
      conclusao: getHorarioLocalISO(),
    };
    await api.put(`/Tarefas/${tarefa.id}`, tarefaAtualizada);
    await buscarTarefas();
  } catch (error) {
    console.error("Erro ao concluir tarefa:", error);
    alert("Falha ao concluir a tarefa.");
  }
}

async function deletarTarefa(tarefaId) {
  try {
    await api.delete(`/Tarefas/${tarefaId}`);
    await buscarTarefas(); // Atualiza a lista removendo a tarefa
  } catch (error) {
    console.error("Erro ao deletar tarefa:", error);
    alert("Falha ao deletar a tarefa.");
  }
}

async function adicionarCategoria(nomeCategoria) {
  try {
    await api.post('/Categorias', { nome: nomeCategoria });
    await buscarCategorias();
  } catch (error) {
    console.error("Erro ao adicionar categoria:", error);
    alert("Falha ao adicionar a categoria.");
  }
}

async function atualizarCategoria(categoria) {
  try {
    await api.put(`/Categorias/${categoria.id}`, { id: categoria.id, nome: categoria.nome });
    await buscarCategorias();
  } catch (error) {
    console.error("Erro ao atualizar categoria:", error);
    alert("Falha ao atualizar a categoria.");
  }
}

async function deletarCategoria(categoriaId) {
  // Verificação para impedir a exclusão de categorias em uso
  const isEmUso = tarefas.value.some(tarefa => tarefa.categoria_Id === categoriaId);

  if (isEmUso) {
    alert("Não é possível excluir esta categoria, pois ela está vinculada a uma ou mais tarefas.");
    return; // Impede a chamada à API
  }

  try {
    await api.delete(`/Categorias/${categoriaId}`);
    await buscarCategorias();
    await buscarTarefas(); 
  } catch (error) {
    console.error("Erro ao deletar categoria:", error);
    alert("Falha ao deletar a categoria. Verifique o console.");
  }
}
</script>

<template>
  <div id="app-container">
    <header>
      <h1>{{ abaAtiva === 'tarefas' ? 'Lista de Tarefas' : 'Categorias' }}</h1>
      <nav>
        <button :class="{ active: abaAtiva === 'tarefas' }" @click="abaAtiva = 'tarefas'">
          Tarefas
        </button>
        <button :class="{ active: abaAtiva === 'categorias' }" @click="abaAtiva = 'categorias'">
          Categorias
        </button>
      </nav>
    </header>

    <main>
      <TarefasView 
        v-if="abaAtiva === 'tarefas'" 
        :tarefas="tarefas" 
        :categorias="categorias"
        @adicionar-tarefa="adicionarTarefa"
        @atualizar-tarefa="atualizarTarefa"
        @concluir-tarefa="concluirTarefa"
        @deletar-tarefa="deletarTarefa"
      />
      <CategoriasView 
        v-if="abaAtiva === 'categorias'" 
        :categorias="categorias"
        :tarefas="tarefas"
        @adicionar-categoria="adicionarCategoria"
        @atualizar-categoria="atualizarCategoria"
        @deletar-categoria="deletarCategoria"
      />
    </main>
  </div>
</template>

<style>
@import './assets/main.css'; /* Estilos globais importados */
</style>