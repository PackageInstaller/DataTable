namespace VGame.YIUI
{
	public static class SizeExtensions
	{
		public static PooledStringBuilder AddSizedText(this PooledStringBuilder sb, string text, int size)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (size <= 0)
					{
						return sb;
					}
					break;
				case 0:
					return ((PooledStringBuilder)(sb)).Append((string)(ZString.Format((string)("<size={0}>{1}</size>"), (size), (string)(text))));
				}
				num = 0;
			}
		}

		public static PooledStringBuilder PrependSizedText(this PooledStringBuilder sb, string text, int size)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (size <= 0)
					{
						return sb;
					}
					break;
				case 1:
					return ((PooledStringBuilder)(sb)).Insert((0), (string)(ZString.Format((string)("<size={0}>{1}</size>"), (size), (string)(text))));
				}
				num = 1;
			}
		}

		public static PooledStringBuilder AddSizedNumber(this PooledStringBuilder sb, int number, int size)
		{
			return ((PooledStringBuilder)(sb)).AddSizedText((string)(number.ToString()), (size));
		}

		public static PooledStringBuilder PrependSizedNumber(this PooledStringBuilder sb, int number, int size)
		{
			return ((PooledStringBuilder)(sb)).PrependSizedText((string)(number.ToString()), (size));
		}

		public static PooledStringBuilder ApplyGlobalSize(this PooledStringBuilder sb, int size)
		{
						goto __obf_state_26_default;
			__obf_state_26_0:
				if (size <= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto IL_002a;
				}
				goto __obf_state_26_2;
			__obf_state_26_default:
				if (((PooledStringBuilder)(sb)).Length != 0)
				{
					goto __obf_state_26_0;
				}
				goto IL_002a;
			__obf_state_26_2:
				{
					return ((PooledStringBuilder)(((PooledStringBuilder)(sb)).Insert((0), (string)(ZString.Format((string)("<size={0}>"), (size)))))).Append((string)("</size>"));
				}
			IL_002a:
				return sb;


		}
	}
}
