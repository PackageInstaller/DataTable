namespace VGame.Function
{
	public static class ActivitySortUtil
	{
		public static int Compare(ActivityData a, ActivityData b)
		{
			int num = 13;
			int num11 = default;
			int num12 = default;
			int num10 = default;
			int num4 = default;
			int num7 = default;
			int num5 = default;
			int num13 = default;
			int num9 = default;
			while (true)
			{
				int num6;
				int num8;
				int num3;
				int num2;
				switch (num)
				{
				case 16:
					num6 = 0;
					goto IL_01d4;
				case 6:
					num8 = 0;
					goto IL_01f0;
				case 9:
					num8 = ((CActConfig)(a.Cfg)).ShowOrder;
					goto IL_01f0;
				case 4:
					num11 = num12;
					num = ((num10 == num11) ? 14 : 2);
					break;
				case 2:
					return ExprUtility.Subtract((num10), (num11));
				case 0:
					num4 = num7;
					num = ((num5 != num4) ? 15 : 12);
					break;
				case 1:
					num3 = 0;
					goto IL_01fe;
				case 11:
					num10 = num13;
					num = (b.ServerCompleted ? 10 : 7);
					break;
				case 7:
					num2 = 0;
					goto IL_01e2;
				case 3:
					num5 = num9;
					num = ((b.Cfg == null) ? 1 : 5);
					break;
				case 14:
					num = ((a.Cfg != null) ? 9 : 6);
					break;
				default:
					num = (a.ServerCompleted ? 8 : 16);
					break;
				case 8:
					num6 = 1;
					goto IL_01d4;
				case 15:
					return num4 - num5;
				case 5:
					num3 = ((CActConfig)(b.Cfg)).ShowOrder;
					goto IL_01fe;
				case 10:
					num2 = 1;
					goto IL_01e2;
				case 12:
					{
						return a.ActId - b.ActId;
					}
					IL_01f0:
					num9 = num8;
					num = 3;
					break;
					IL_01e2:
					num12 = num2;
					num = 4;
					break;
					IL_01d4:
					num13 = num6;
					num = 11;
					break;
					IL_01fe:
					num7 = num3;
					num = 0;
					break;
				}
			}
		}

		public static void Sort(List<ActivityData> list)
		{
			if (list == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (list.Count < 2)
					{
						return;
					}
					break;
				case 0:
					list.Sort(Compare);
					return;
				}
				num = 0;
			}
		}
	}
}
