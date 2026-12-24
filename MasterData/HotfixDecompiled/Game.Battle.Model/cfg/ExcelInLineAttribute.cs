namespace cfg
{
	public class ExcelInLineAttribute : System.Attribute
	{
		public string Split;

		public ExcelInLineAttribute(string split = ";")
		{
			Split = split;
		}
	}
}
