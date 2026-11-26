namespace Lens.Gameplay.Tools;

public class BadStreamException : CsvException
{
	public BadStreamException()
		: base("Stream provided to Read is either null, or does not support Seek.")
	{
	}
}
