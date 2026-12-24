namespace cfg
{
	public class ExcelCellLengthAttribute : System.Attribute
	{
		public int Length;

		public ExcelCellLengthAttribute(int length = 1)
		{
			Length = length;
		}
	}
}
