using System.Globalization;

namespace EmployeePairs.Server.Extensions
{
	public static class DateParser
	{
		static string[] allowedFormats = { "yyyy-MM-dd", "dd/MM/yyyy", "MM/dd/yyyy", "MMM dd, yyyy", "yyyy.MM.dd" };

		public static DateTime? ParseDate( this string dateString )
		{
			string trimmedDate = dateString.Trim();
			if ( string.IsNullOrWhiteSpace( dateString ) || trimmedDate.ToLower() == "null" )
			{
				return DateTime.Now;
			}
			else if ( DateTime.TryParseExact( trimmedDate, allowedFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate ) )
			{
				return parsedDate;
			}

			return null;
		}
	}
}
