namespace VGame.YIUI
{
	public static class TextExtensions
	{
		public static PooledStringBuilder AddText(this PooledStringBuilder sb, string text)
		{
			return ((PooledStringBuilder)(sb)).Append((string)(text));
		}

		public static PooledStringBuilder PrependText(this PooledStringBuilder sb, string text)
		{
			return ((PooledStringBuilder)(sb)).Insert((0), (string)(text));
		}

		public static PooledStringBuilder AddNumber(this PooledStringBuilder sb, int number)
		{
			return ((PooledStringBuilder)(sb)).Append((string)(number.ToString()));
		}

		public static PooledStringBuilder PrependNumber(this PooledStringBuilder sb, int number)
		{
			return ((PooledStringBuilder)(sb)).Insert((0), (string)(number.ToString()));
		}
	}
}
