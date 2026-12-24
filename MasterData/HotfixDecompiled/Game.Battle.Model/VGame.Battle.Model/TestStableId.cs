namespace VGame.Battle.Model
{
	public static class TestStableId
	{
		public static string NewId(IEnumerable<string> existing = null, string prefix = "")
		{
			int num;
			if (existing != null)
			{
				num = 3;
				goto IL_0008;
			}
			object obj = null;
			goto IL_00b2;
			IL_00b2:
			object obj2 = obj;
			num = 1;
			goto IL_0008;
			IL_0008:
			HashSet<string> hashSet = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((HashSet<string>)(hashSet)).Contains((string)(text)))
					{
						goto IL_0025;
					}
					goto IL_00bf;
				case 1:
					hashSet = (HashSet<string>)obj2;
					goto IL_0025;
				case 2:
					{
						text = ZString.Concat((string)(prefix), (string)(Guid.NewGuid().ToString("N").Substring(ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Xor((-2121671537), (-2121671549)))));
						if (hashSet != null)
						{
							num = 0;
							continue;
						}
						goto IL_00bf;
					}
					IL_0025:
					num = 2;
					continue;
					IL_00bf:
					return text;
				}
				break;
			}
			obj = new HashSet<string>(existing, StringComparer.Ordinal);
			goto IL_00b2;
		}

		public static bool IsValid(string value)
		{
			int num = 10;
			char c = default;
			int num2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					if (c != ExprUtility.Multiply((961009273), (-355420265)))
					{
						num = 3;
						break;
					}
					goto IL_0066;
				case 9:
					if (c != 45)
					{
						num = 2;
						break;
					}
					goto IL_0066;
				default:
					num = (string.IsNullOrWhiteSpace(value) ? 0 : 6);
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00d9;
				case 7:
					return (byte)(0) != 0;
				case 5:
					c = text[num2];
					if (!char.IsLetterOrDigit(c))
					{
						num = 9;
						break;
					}
					goto IL_0066;
				case 6:
					text = value;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d9;
				case 3:
					if (c != (46))
					{
						num = 7;
						break;
					}
					goto IL_0066;
				case 8:
					num = ((num2 < text.Length) ? 5 : 1);
					break;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_0066:
					num = 4;
					break;
					IL_00d9:
					num = 8;
					break;
				}
			}
		}
	}
}
