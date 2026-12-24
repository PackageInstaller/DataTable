namespace cfg
{
	public class ExcelCellOrderAttribute : System.Attribute
	{
		public int Order;

		public ExcelCellOrderAttribute(int order = 1)
		{
			Order = order;
		}
	}
}
