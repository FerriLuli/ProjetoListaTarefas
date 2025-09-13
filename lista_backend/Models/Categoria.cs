using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace lista_backend.Models
{
    public class Categoria
    {
        [Key] //PK da tabela Categoria
        public int Id { get; set; }
        [Required(ErrorMessage = "É obrigatório um nome para a categoria!")]
        public string Nome { get; set; }

        [JsonIgnore] //Ignora na chamada de api
        public ICollection<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
    }
}