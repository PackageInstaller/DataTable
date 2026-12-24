namespace VGame.YIUI
{
	public static class StringBuilderPool
	{
		private static readonly Stack<StringBuilder> _pool = new Stack<StringBuilder>();

		private const int MaxPoolSize = 50;

		private const int DefaultCapacity = 256;

		public static PooledStringBuilder Get(int initialCapacity = 256)
		{
			int num = 0;
			StringBuilder result = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					result.Capacity = initialCapacity;
					goto IL_002b;
				case 2:
					if (result.Capacity < initialCapacity)
					{
						num = 4;
						break;
					}
					goto IL_002b;
				case 1:
					result.Clear();
					return new PooledStringBuilder(result);
				default:
					num = ((!_pool.TryPop(out result)) ? 3 : 2);
					break;
				case 3:
					{
						return new PooledStringBuilder(new StringBuilder(initialCapacity));
					}
					IL_002b:
					num = 1;
					break;
				}
			}
		}

		internal static void Return(StringBuilder sb)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_pool.Count < ExprUtility.Multiply((204414885), (71198922)))
					{
						break;
					}
					return;
				case 1:
					sb.Clear();
					_pool.Push(sb);
					return;
				}
				num = 1;
			}
		}
	}
}
