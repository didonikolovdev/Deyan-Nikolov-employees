namespace EmployeePairs.Server.Models
{
	public record EmployeeProject
	{
		public int EmployeeID { get; init; }
		public int ProjectID { get; init; }
		public DateTime DateFrom { get; init; }
		public DateTime DateTo { get; init; }
	}
}
