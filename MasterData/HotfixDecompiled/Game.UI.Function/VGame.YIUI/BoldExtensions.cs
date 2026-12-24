namespace VGame.YIUI
{
	public static class BoldExtensions
	{
		public static PooledStringBuilder AddBoldText(this PooledStringBuilder sb, string text)
		{
			return ((PooledStringBuilder)(sb)).Append((string)(ZString.Format((string)("<b>{0}</b>"), (string)(text))));
		}

		public static PooledStringBuilder PrependBoldText(this PooledStringBuilder sb, string text)
		{
			return ((PooledStringBuilder)(sb)).Insert((0), (string)(ZString.Format((string)("<b>{0}</b>"), (string)(text))));
		}

		public static PooledStringBuilder AddBoldNumber(this PooledStringBuilder sb, int number)
		{
			return ((PooledStringBuilder)(sb)).AddBoldText((string)(number.ToString()));
		}

		public static PooledStringBuilder PrependBoldNumber(this PooledStringBuilder sb, int number)
		{
			return ((PooledStringBuilder)(sb)).PrependBoldText((string)(number.ToString()));
		}

		public static PooledStringBuilder ApplyGlobalBold(this PooledStringBuilder sb)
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
					return ((PooledStringBuilder)(((PooledStringBuilder)(sb)).Insert((0), (string)("<b>")))).Append((string)("</b>"));
				}
				num = 0;
			}
		}
	}
}
