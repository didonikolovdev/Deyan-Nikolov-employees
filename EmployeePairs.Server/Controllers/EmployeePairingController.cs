using EmployeePairs.Server.Extensions;
using EmployeePairs.Server.Models;
using Microsoft.AspNetCore.Mvc;
namespace EmployeePairs.Server.Controllers
{
	[ApiController]
	[Route( "[controller]" )]
	public class EmployeePairingController : ControllerBase
	{
		private readonly ILogger<EmployeePairingController> _logger;

		public EmployeePairingController( ILogger<EmployeePairingController> logger )
		{
			_logger = logger;
		}

		[HttpPost]
		[Route( "upload" )]
		public async Task<IActionResult> Upload( IFormFile file )
		{
			if ( file == null || file.Length == 0 )
				return BadRequest( "No valid file uploaded." );

			List<EmployeeProject> employeeProjects = new List<EmployeeProject>();

			// Read the file and parse it
			using ( var reader = new StreamReader(file.OpenReadStream()) )
			{
				string? line;
				while ( (line = await reader.ReadLineAsync()) != null)
				{
					var employeeFields = line.Split( ',' );

					// Check for invalid lines
					if ( employeeFields.Length != 4 )
						continue;

					// Parse dates and skip record if invalid date
					DateTime? dateFrom = employeeFields[2].ParseDate();
					DateTime? dateTo = employeeFields[3].ParseDate();
					if (dateFrom == null || dateTo == null)
						continue;

					employeeProjects.Add( new EmployeeProject
					{
						EmployeeID = int.Parse( employeeFields[0] ),
						ProjectID = int.Parse( employeeFields[1] ),
						DateFrom = dateFrom.Value,
						DateTo = dateTo.Value
					} );
				}
			}


			List<EmployeePair> employeePairs = EmployeePairsCalculator.CalculateLongestEmployeePair( employeeProjects );

			return Ok( employeePairs );
		}
	}
}
