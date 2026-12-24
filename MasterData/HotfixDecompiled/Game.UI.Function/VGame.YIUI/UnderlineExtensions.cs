namespace VGame.YIUI
{
	public static class UnderlineExtensions
	{
		public static PooledStringBuilder AddUnderlineText(this PooledStringBuilder sb, string text)
		{
			return ((PooledStringBuilder)(sb)).Append((string)(ZString.Format((string)("<u>{0}</u>"), (string)(text))));
		}

		public static PooledStringBuilder PrependUnderlineText(this PooledStringBuilder sb, string text)
		{
			return ((PooledStringBuilder)(sb)).Insert((0), (string)(ZString.Format((string)("<u>{0}</u>"), (string)(text))));
		}

		public static PooledStringBuilder AddUnderlineNumber(this PooledStringBuilder sb, int number)
		{
			return ((PooledStringBuilder)(sb)).AddUnderlineText((string)(number.ToString()));
		}

		public static PooledStringBuilder PrependUnderlineNumber(this PooledStringBuilder sb, int number)
		{
			return ((PooledStringBuilder)(sb)).PrependUnderlineText((string)(number.ToString()));
		}

		public static PooledStringBuilder ApplyGlobalUnderline(this PooledStringBuilder sb)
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
					return ((PooledStringBuilder)(((PooledStringBuilder)(sb)).Insert((0), (string)("<u>")))).Append((string)("</u>"));
				}
				num = 0;
			}
		}
	}
}
