<script setup>
import { ref, computed } from 'vue';

const props = defineProps({
  tarefas: Array,
  categorias: Array
});

const emit = defineEmits(['adicionar-tarefa', 'concluir-tarefa', 'deletar-tarefa', 'atualizar-tarefa']);

const tarefasOrdenadas = computed(() => {
    return [...props.tarefas].sort((a, b) => {
        if (a.ativo !== b.ativo) {
            return a.ativo ? -1 : 1; // Se está ativa, ele vem antes
        }

        const nomeCategoriaA = a.categoria?.nome || ''; // Pega o nome ou string vazia se for nulo
        const nomeCategoriaB = b.categoria?.nome || '';

        return nomeCategoriaA.localeCompare(nomeCategoriaB); // Ordena pelo nome da categoria
    });
});

const novaDescricaoTarefa = ref(''); // Armazena a descrição da nova tarefa
const categoriaSelecionada = ref(null); // Armazena a categoria selecionada para a nova tarefa

const tarefaEmEdicaoId = ref(null); // ID da tarefa que está sendo editada
const descricaoEmEdicao = ref(''); // Descrição temporária para edição

function formatarData(dataString) {
  if (!dataString) return '';
  return new Date(dataString).toLocaleString('pt-BR');
}

function salvarNovaTarefa() {
  if (!novaDescricaoTarefa.value.trim() || !categoriaSelecionada.value) {
    alert('Por favor, preencha a descrição e selecione uma categoria.');
    return;
  }
  emit('adicionar-tarefa', {
    descricao: novaDescricaoTarefa.value,
    categoriaId: categoriaSelecionada.value
  });
  novaDescricaoTarefa.value = '';
  categoriaSelecionada.value = null;
}

function iniciarEdicao(tarefa) {
  tarefaEmEdicaoId.value = tarefa.id;
  descricaoEmEdicao.value = tarefa.descricao;
}

function salvarEdicao(tarefaOriginal) {
  if (!descricaoEmEdicao.value.trim()) {
    alert("A descrição não pode ficar em branco.");
    return;
  }
  // Cria um novo objeto com a descrição atualizada para enviar ao App.vue
  const tarefaAtualizada = {
    ...tarefaOriginal,
    descricao: descricaoEmEdicao.value
  };
  emit('atualizar-tarefa', tarefaAtualizada);
  cancelarEdicao(); // Fecha o modo de edição
}

function cancelarEdicao() {
  tarefaEmEdicaoId.value = null;
  descricaoEmEdicao.value = '';
}
</script>

<template>
  <div class="view-container">
    <form @submit.prevent="salvarNovaTarefa" class="add-form">
      <input 
        type="text" 
        v-model="novaDescricaoTarefa"
        placeholder="Digite a descrição da nova tarefa..."
      />
      <select v-model.number="categoriaSelecionada">
        <option :value="null" disabled>Selecione uma categoria</option>
        <option v-for="categoria in categorias" :key="categoria.id" :value="categoria.id">
          {{ categoria.nome }}
        </option>
      </select>
      <button type="submit">Adicionar</button>
    </form>

    <div class="task-list">
      <div v-if="tarefas.length === 0" class="empty-state">
        Nenhuma tarefa cadastrada.
      </div>
      <div v-else v-for="tarefa in tarefasOrdenadas" :key="tarefa.id" class="task-item" :class="{ concluida: !tarefa.ativo }">
        
        <div class="task-content">
          <template v-if="tarefaEmEdicaoId === tarefa.id">
            <input 
              type="text" 
              v-model="descricaoEmEdicao"
              class="edit-input"
              @keyup.enter="salvarEdicao(tarefa)"
              @keyup.esc="cancelarEdicao"
            />
          </template>
          <template v-else>
            <div class="task-header">
              <span class="task-description">{{ tarefa.descricao }}</span>
              <span class="task-category">{{ tarefa.categoria?.nome || 'Sem Categoria' }}</span>
            </div>
            <div class="task-meta">
              <span><strong>Criada em:</strong> {{ formatarData(tarefa.criacao) }}</span>
              <span v-if="!tarefa.ativo" class="meta-conclusao">
                <strong>Concluída em:</strong> {{ formatarData(tarefa.conclusao) }}
              </span>
            </div>
          </template>
        </div>
        
        <div class="task-actions">
           <div v-if="tarefaEmEdicaoId !== tarefa.id" class="status-badge" :class="tarefa.ativo ? 'status-aberta' : 'status-concluida'">
             {{ tarefa.ativo ? 'Aberta' : 'Concluída' }}
           </div>

          <template v-if="tarefaEmEdicaoId === tarefa.id">
            <button @click="salvarEdicao(tarefa)" class="btn-save" title="Salvar">💾</button>
            <button @click="cancelarEdicao" class="btn-cancel" title="Cancelar">❌</button>
          </template>
          <template v-else>
            <button v-if="tarefa.ativo" @click="iniciarEdicao(tarefa)" class="btn-edit" title="Editar Tarefa">✏️</button>
            <button v-if="tarefa.ativo" @click="$emit('concluir-tarefa', tarefa)" class="btn-conclude" title="Concluir Tarefa">✔️</button>
            <button @click="$emit('deletar-tarefa', tarefa.id)" class="btn-delete" title="Excluir Tarefa">🗑️</button>
          </template>
        </div>
      </div>
    </div>
  </div>
</template>