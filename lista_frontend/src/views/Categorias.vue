<script setup>
import { ref } from 'vue';

const props = defineProps({
  categorias: Array,
  tarefas: Array
})

const emit = defineEmits(['adicionar-categoria', 'deletar-categoria', 'atualizar-categoria'])

const novoNomeCategoria = ref('')
const categoriaEmEdicaoId = ref(null)
const nomeEmEdicao = ref('')

function categoriaEmUso(categoriaId) {
  return props.tarefas.some(tarefa => tarefa.categoria_Id === categoriaId);
}

function salvarNovaCategoria() {
  if (!novoNomeCategoria.value.trim()) return;
  emit('adicionar-categoria', novoNomeCategoria.value.trim());
  novoNomeCategoria.value = '';
}

function iniciarEdicao(categoria) {
    categoriaEmEdicaoId.value = categoria.id;
    nomeEmEdicao.value = categoria.nome;
}

function salvarEdicao() {
    if (!nomeEmEdicao.value.trim()) return;
    emit('atualizar-categoria', { id: categoriaEmEdicaoId.value, nome: nomeEmEdicao.value });
    cancelarEdicao();
}

function cancelarEdicao() {
    categoriaEmEdicaoId.value = null;
    nomeEmEdicao.value = '';
}
</script>

<template>
  <div class="view-container">
    <form @submit.prevent="salvarNovaCategoria" class="add-form">
      <input 
        type="text" 
        v-model="novoNomeCategoria"
        placeholder="Digite o nome da nova categoria..."
      />
      <button type="submit">Adicionar Categoria</button>
    </form>

    <div class="category-list">
      <div v-if="categorias.length === 0" class="empty-state">
        Nenhuma categoria cadastrada.
      </div>
      <div v-else v-for="categoria in categorias" :key="categoria.id" class="category-item">
        <template v-if="categoriaEmEdicaoId === categoria.id">
            <input type="text" v-model="nomeEmEdicao" @keyup.enter="salvarEdicao" @keyup.esc="cancelarEdicao" class="edit-input" />
        </template>
        <template v-else>
            <span class="category-name">{{ categoria.nome }}</span>
        </template>
        
        <div class="actions">
            <template v-if="categoriaEmEdicaoId === categoria.id">
                <button @click="salvarEdicao" class="btn-save">Salvar</button>
                <button @click="cancelarEdicao" class="btn-cancel">Cancelar</button>
            </template>
            <template v-else>
                <button @click="iniciarEdicao(categoria)" class="btn-edit">Editar</button>
                <button 
                  @click="$emit('deletar-categoria', categoria.id)" 
                  class="btn-delete"
                  :disabled="categoriaEmUso(categoria.id)"
                  :title="categoriaEmUso(categoria.id) ? 'Categoria em uso por tarefas' : 'Excluir categoria'">
                  Excluir
                </button>
            </template>
        </div>
      </div>
    </div>
  </div>
</template>