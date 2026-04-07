using System.ComponentModel.DataAnnotations;

namespace FacturacionWeb.Models.ViewModels
{
    public class ClienteViewModel
    {
        [Required]
        [Display(Name = "Nombre")]
        public string Nombre {  get; set; }

        [Required]
        [Display(Name = "Domicilio")]
        public string Domicilio { get; set; }

        [Required]
        [Display(Name = "Correo Electronico")]
        public string Email { get; set; }
    }
}
