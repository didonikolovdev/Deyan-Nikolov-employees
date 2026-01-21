namespace EmployeePairs.Server.Models
{
	public class EmployeePair
	{
		public int EmployeeID1 { get; set; }
		public int EmployeeID2 { get; set; }
		public int ProjectID { get; set; }
		public int DaysWorked { get; set; }
		public bool LongestTogether { get; set; }
	}
}
