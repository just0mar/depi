
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace task_for_depi_windows_forms_CRUD.Data
{
    public class employee
    {
		
		public Guid Id { get; set; } = Guid.NewGuid();
		public required string Name { get; set; }
		public decimal Salary { get; set; }
		public string imageURL { get; set; }
        public string Job { get; set; }
	}
}
