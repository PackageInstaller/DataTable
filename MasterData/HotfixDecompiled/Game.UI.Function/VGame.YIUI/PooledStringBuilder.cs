namespace VGame.YIUI
{
	public class PooledStringBuilder : IDisposable
	{
		private bool _isDisposed;

		public StringBuilder Sb { get; }

		public int Length => ((PooledStringBuilder)(this)).Sb.Length;

		internal PooledStringBuilder(StringBuilder sb)
		{
			int num = 2;
			PooledStringBuilder pooledStringBuilder = default;
			StringBuilder stringBuilder = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					throw new System.ArgumentNullException("sb");
				case 1:
					pooledStringBuilder.Sb = stringBuilder;
					_isDisposed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
				base..ctor();
				if (sb == null)
				{
					stringBuilder = sb;
					pooledStringBuilder = this;
					num = 0;
				}
				else
				{
					stringBuilder = sb;
					pooledStringBuilder = this;
					num = 1;
				}
			}
		}

		public PooledStringBuilder Append(string str)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(str))
					{
						goto IL_0016;
					}
					break;
				case 1:
					((PooledStringBuilder)(this)).Sb.Append(str);
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return this;
		}

		public PooledStringBuilder Insert(int idx, string str)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(str))
					{
						goto IL_001e;
					}
					break;
				case 1:
					((PooledStringBuilder)(this)).Sb.Insert(idx, str);
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return this;
		}

		public void Dispose()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					VGame.YIUI.StringBuilderPool.Return((StringBuilder)(((PooledStringBuilder)(this)).Sb));
					_isDisposed = (byte)(1) != 0;
					return;
				}
				if (!_isDisposed)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static implicit operator StringBuilder(PooledStringBuilder wrapper)
		{
			return ((PooledStringBuilder)(wrapper)).Sb;
		}

		public static implicit operator string(PooledStringBuilder wrapper)
		{
			return ((PooledStringBuilder)(wrapper)).Sb.ToString();
		}
	}
}
