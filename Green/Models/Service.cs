using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Green.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название услуги")]
        [Display(Name = "Название услуги")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Описание")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Укажите стоимость")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 1000000, ErrorMessage = "Цена должна быть положительным числом")]
        [Display(Name = "Стоимость (руб)")]
        public decimal Price { get; set; }

        // Флаг выполнения конкретной услуги
        public bool IsCompleted { get; set; } = false;

        // Связь One-to-Many: один заказ → много услуг
        public int ServiceRequestId { get; set; }
        [ForeignKey("ServiceRequestId")]
        public ServiceRequest? ServiceRequest { get; set; }

        // Ссылка на оригинальную услугу из каталога (может быть удалена)
        public int ServiceCatalogId { get; set; }
        [ForeignKey("ServiceCatalogId")]
        public ServiceCatalog? ServiceCatalog { get; set; }
    }
}