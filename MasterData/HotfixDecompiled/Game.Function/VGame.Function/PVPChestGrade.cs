namespace VGame.Function
{
	public static class PVPChestGrade
	{
		public const int MaxGrade = 5;

		public static int Resolve(int winCount)
		{
			int num = 8;
			int num3 = default;
			List<CRoundAward> list = default;
			object obj = default;
			int num2 = default;
			Tables tables2 = default;
			TbRoundAward tbRoundAward = default;
			CRoundAward cRoundAward = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0069;
				case 5:
					obj2 = null;
					goto IL_01a7;
				case 2:
					list = (List<CRoundAward>)obj;
					num2 = 0;
					if (list != null)
					{
						num = 4;
						break;
					}
					goto IL_0072;
				case 6:
					if (num3 >= list.Count)
					{
						goto IL_0072;
					}
					num = 7;
					break;
				case 9:
					obj2 = null;
					goto IL_01a7;
				case 10:
				{
					TbRoundAward tbRoundAward2 = ((Tables)(tables2)).TbRoundAward;
					if (tbRoundAward2 == null)
					{
						tbRoundAward = tbRoundAward2;
						num = 9;
					}
					else
					{
						tbRoundAward = tbRoundAward2;
						num = 3;
					}
					break;
				}
				case 12:
					num2 += 1;
					goto IL_0090;
				case 7:
					cRoundAward = list[num3];
					if (cRoundAward != null)
					{
						num = 11;
						break;
					}
					goto IL_0090;
				case 11:
					if (((CRoundAward)(cRoundAward)).WinRound <= winCount)
					{
						num = 12;
						break;
					}
					goto IL_0090;
				case 4:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0069;
				case 3:
					obj2 = ((TbRoundAward)(tbRoundAward)).DataList;
					goto IL_01a7;
				default:
				{
					Tables tables = CfgManager.tables;
					if (tables == null)
					{
						tables2 = tables;
						num = 5;
					}
					else
					{
						tables2 = tables;
						num = 10;
					}
					break;
				}
				case 1:
					{
						return Mathf.Clamp((num2), (ExprUtility.Xor((-2097817526), (-2097817525))), (5));
					}
					IL_0069:
					num = 6;
					break;
					IL_0072:
					num = 1;
					break;
					IL_0090:
					num = 0;
					break;
					IL_01a7:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}
	}
}
