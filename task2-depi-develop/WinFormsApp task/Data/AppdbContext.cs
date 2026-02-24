using Microsoft.EntityFrameworkCore;

namespace task_for_depi_windows_forms_CRUD.Data
{
    public class AppdbContext : DbContext
	{

		public DbSet<employee> Employees { get; set; }


		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			if (!optionsBuilder.IsConfigured)
			{
				optionsBuilder.UseSqlServer(@"Server=MAHMOUD;Database=EmployeeDB;Trusted_Connection=True;TrustServerCertificate=True;");
			}
		}
	}
}
