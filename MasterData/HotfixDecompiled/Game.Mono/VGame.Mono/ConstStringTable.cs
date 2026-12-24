namespace VGame.Mono
{
	public static class ConstStringTable
	{
		private static string[] secDict;

		private static string[] tenDict;

		static ConstStringTable()
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					tenDict[num2] = string.Intern(num2.ToString());
					num2 += 1;
					break;
				case 5:
					num = ((num3 < ExprUtility.Add((-2060908889), (2060908989))) ? 3 : 1);
					continue;
				case 3:
					secDict[num3] = string.Intern(num3.ToString("00"));
					num3 += 1;
					goto IL_0029;
				case 1:
					num2 = 0;
					break;
				default:
					secDict = new string[100];
					tenDict = new string[10];
					num3 = 0;
					goto IL_0029;
				case 4:
					{
						if (num2 < ExprUtility.Add((-201418147), (201418157)))
						{
							num = 0;
							continue;
						}
						return;
					}
					IL_0029:
					num = 5;
					continue;
				}
				num = 4;
			}
		}

		public static string GetTimeIntern(int time)
		{
						goto __obf_state_90_default;
			__obf_state_90_3:
				if (time <= 99)
				{
					goto __obf_state_90_0;
				}
				goto IL_002e;
			__obf_state_90_0:
				return secDict[time];
			__obf_state_90_default:
				if (time >= 0)
				{
					goto __obf_state_90_3;
				}
				goto IL_002e;
			__obf_state_90_2:
				{
					return time.ToString();
				}
			IL_002e:
				goto __obf_state_90_2;


		}

		public static string GetNumIntern(int num)
		{
			int num2 = 1;
			while (true)
			{
				switch (num2)
				{
				default:
					if (num >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num2 = 0;
						break;
					}
					goto IL_0068;
				case 0:
					if (num > ExprUtility.Multiply((-1637440739), (-1612686977)))
					{
						goto IL_0068;
					}
					num2 = 4;
					break;
				case 5:
					return tenDict[num];
				case 3:
					return num.ToString();
				case 4:
					num2 = ((num >= 10) ? 2 : 5);
					break;
				case 2:
					{
						return secDict[num];
					}
					IL_0068:
					num2 = 3;
					break;
				}
			}
		}
	}
}
