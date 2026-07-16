using System.ComponentModel.DataAnnotations;

namespace CibertecDemo.Models
{
    public class Producto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El título es obligatorio.")]
        public string Titulo { get; set; }
        [Required(ErrorMessage = "La descripción es obligatoria.")]
        public string Descripcion {  get; set; }
        [Required(ErrorMessage = "El precio es obligatorio.")]
        public decimal Precio { get; set; }
        [Required(ErrorMessage = "La categoría es obligatoria.")]
        public string Categoria { get; set; }
    }
}
