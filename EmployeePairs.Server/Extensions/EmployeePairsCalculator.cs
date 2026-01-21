using EmployeePairs.Server.Models;

namespace EmployeePairs.Server.Extensions
{
	internal class EmployeePairsCalculator
	{
		internal static List<EmployeePair> CalculateLongestEmployeePair( List<EmployeeProject> employeeProjects )
		{

			var workedTogether = ( from eprj1 in employeeProjects
								   from eprj2 in employeeProjects
								   where eprj1.EmployeeID != eprj2.EmployeeID && eprj1.ProjectID == eprj2.ProjectID
								   let startDate = eprj1.DateFrom > eprj2.DateFrom ? eprj1.DateFrom : eprj2.DateFrom
								   let endDate = eprj1.DateTo <= eprj2.DateTo ? eprj1.DateTo : eprj2.DateTo
								   where startDate <= endDate
								   let daysWorked = ( endDate - startDate ).Days + 1

								   select new EmployeePair
								   {
									   EmployeeID1 = eprj1.EmployeeID,
									   EmployeeID2 = eprj2.EmployeeID,
									   ProjectID = eprj1.ProjectID,
									   DaysWorked = daysWorked
								   }
								 )
								 .DistinctBy(x => x.DaysWorked)
								 .ToList();

			// Identify & mark the longest working pair
			var longest = workedTogether.MaxBy( x => x.DaysWorked );
			longest!.LongestTogether = true;

			// Final result - all projects for the longest pair
			return workedTogether.Where(x => x.EmployeeID1 == longest.EmployeeID1 || x.EmployeeID1 == longest.EmployeeID2).ToList();

		}
	}
}