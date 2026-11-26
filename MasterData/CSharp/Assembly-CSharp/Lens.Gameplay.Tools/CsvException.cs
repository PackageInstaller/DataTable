using System;

namespace Lens.Gameplay.Tools;

public class CsvException : Exception
{
	public CsvException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public CsvException(string message)
		: base(message)
	{
	}

	public static string FileNameMessage(string fileName)
	{
		if (fileName != null)
		{
			return " Reading file \"" + fileName + "\".";
		}
		return "";
	}
}
