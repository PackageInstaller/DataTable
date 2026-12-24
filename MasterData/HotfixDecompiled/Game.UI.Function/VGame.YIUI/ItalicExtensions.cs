namespace VGame.YIUI
{
	public static class ItalicExtensions
	{
		public static PooledStringBuilder AddItalicText(this PooledStringBuilder sb, string text)
		{
			return ((PooledStringBuilder)(sb)).Append((string)(ZString.Format((string)("<i>{0}</i>"), (string)(text))));
		}

		public static PooledStringBuilder PrependItalicText(this PooledStringBuilder sb, string text)
		{
			return ((PooledStringBuilder)(sb)).Insert((ExprUtility.Multiply((-1691519837), (0))), (string)(ZString.Format((string)("<i>{0}</i>"), (string)(text))));
		}

		public static PooledStringBuilder AddItalicNumber(this PooledStringBuilder sb, int number)
		{
			return ((PooledStringBuilder)(sb)).AddItalicText((string)(number.ToString()));
		}

		public static PooledStringBuilder PrependItalicNumber(this PooledStringBuilder sb, int number)
		{
			return ((PooledStringBuilder)(sb)).PrependItalicText((string)(number.ToString()));
		}

		public static PooledStringBuilder ApplyGlobalItalic(this PooledStringBuilder sb)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((PooledStringBuilder)(sb)).Length == 0)
					{
						return sb;
					}
					break;
				case 0:
					return ((PooledStringBuilder)(((PooledStringBuilder)(sb)).Insert((0), (string)("<i>")))).Append((string)("</i>"));
				}
				num = 0;
			}
		}
	}
}
