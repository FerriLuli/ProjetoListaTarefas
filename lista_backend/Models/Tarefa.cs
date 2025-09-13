using System.ComponentModel.DataAnnotations;

namespace lista_backend.Models
{
    public class Tarefa
    {
        [Key] //PK da tabela Tarefa
        public int Id { get; set; }
        [Required(ErrorMessage = "É obrigatória uma descrição para a tarefa!")]
        public string Descricao { get; set; }
        public DateTime Criacao { get; set; } = DateTime.Now; //Sempre coloca a data do momento da criação
        public DateTime? Conclusao { get; set; }
        public bool Ativo { get; set; }
        [Required(ErrorMessage = "É obrigatória a selecção de uma categoria!")]
        public int? CategoriaId { get; set; }
        public virtual Categoria? Categoria { get; set; }
    }
}