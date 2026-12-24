namespace VGame.YIUI
{
	public static class ColorExtensions
	{
		public static PooledStringBuilder AddColoredText(this PooledStringBuilder sb, string text, string color)
		{
						goto __obf_state_23_default;
			__obf_state_23_1:
				if (string.IsNullOrEmpty(color))
				{
					goto IL_0024;
				}
				goto __obf_state_23_2;
			__obf_state_23_default:
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_23_1;
				}
				goto IL_0024;
			__obf_state_23_2:
				{
					return ((PooledStringBuilder)(sb)).Append((string)(ZString.Format((string)("<color={0}>{1}</color>"), (string)(color), (string)(text))));
				}
			IL_0024:
				return sb;


		}

		public static PooledStringBuilder PrependColoredText(this PooledStringBuilder sb, string text, string color)
		{
						goto __obf_state_24_default;
			__obf_state_24_default:
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_24_0;
				}
				goto IL_001a;
			__obf_state_24_0:
				if (!string.IsNullOrEmpty(color))
				{
					goto __obf_state_24_1;
				}
				goto IL_001a;
			__obf_state_24_1:
				{
					return ((PooledStringBuilder)(sb)).Insert((0), (string)(ZString.Format((string)("<color={0}>{1}</color>"), (string)(color), (string)(text))));
				}
			IL_001a:
				return sb;


		}

		public static PooledStringBuilder AddColoredNumber(this PooledStringBuilder sb, int number, string color)
		{
			return ((PooledStringBuilder)(sb)).AddColoredText((string)(number.ToString()), (string)(color));
		}

		public static PooledStringBuilder PrependColoredNumber(this PooledStringBuilder sb, int number, string color)
		{
			return ((PooledStringBuilder)(sb)).PrependColoredText((string)(number.ToString()), (string)(color));
		}

		public static PooledStringBuilder ApplyGlobalColor(this PooledStringBuilder sb, string color)
		{
						goto __obf_state_25_default;
			__obf_state_25_2:
				if (!string.IsNullOrEmpty(color))
				{
					goto __obf_state_25_1;
				}
				goto IL_002c;
			__obf_state_25_default:
				if (((PooledStringBuilder)(sb)).Length != 0)
				{
					goto __obf_state_25_2;
				}
				goto IL_002c;
			__obf_state_25_1:
				{
					return ((PooledStringBuilder)(((PooledStringBuilder)(sb)).Insert((0), (string)(ZString.Format((string)("<color={0}>"), (string)(color)))))).Append((string)("</color>"));
				}
			IL_002c:
				return sb;


		}
	}
}
