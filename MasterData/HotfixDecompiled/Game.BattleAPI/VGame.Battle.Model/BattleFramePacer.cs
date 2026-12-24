namespace VGame.Battle.Model
{
	public sealed class BattleFramePacer
	{
		public const int MaxSpeed = 4;

		public const int CapFrames = 4;

		private long credit;

		private long stamp;

		public void Reset()
		{
			credit = ExprUtility.Multiply((-1691519837), (0));
			stamp = 0;
		}

		public void Hold(long now)
		{
			credit = ExprUtility.Multiply((-1691519837), (0));
			stamp = now;
		}

		public void Accrue(long now, long interval)
		{
			int num = 0;
			long num2 = default;
			long num3 = default;
			long num4 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					stamp = now;
					credit = num2;
					return;
				case 6:
					if (credit > num2 - num3)
					{
						goto IL_0075;
					}
					num = 2;
					break;
				default:
					num2 = interval * ExprUtility.Add((2018297415), (-2018297411));
					if (num2 < interval)
					{
						num2 = interval;
					}
					num = 5;
					break;
				case 5:
					num = ((stamp == 0L) ? 7 : 8);
					break;
				case 8:
					num4 = ExprUtility.Subtract((now), (stamp));
					stamp = now;
					if (num4 <= 0)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					num3 = num4 * (4);
					if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						break;
					}
					goto IL_0075;
				case 2:
					credit += num3;
					if (credit > num2)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					credit = num2;
					return;
				case 3:
					{
						credit = num2;
						return;
					}
					IL_0075:
					num = 3;
					break;
				}
			}
		}

		public bool TryTakeOne(long interval)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					num = ((credit >= interval) ? 2 : 0);
					break;
				case 2:
					credit -= interval;
					return (byte)(1) != 0;
				}
			}
		}

		public void Refund(long interval)
		{
			int num = 0;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					credit = num2;
					return;
				}
				num2 = ExprUtility.Multiply((interval), (ExprUtility.Add((2018297415), (-2018297411))));
				credit += interval;
				if (credit > num2)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public int Take(int room, long interval)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = (int)ExprUtility.Divide((credit), (interval));
					if (num2 > room)
					{
						num2 = room;
					}
					num = 0;
					continue;
				case 4:
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0043;
				case 3:
					if (num2 > 0)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					credit = ExprUtility.Subtract((credit), (num2 * interval));
					break;
				case 0:
					{
						if (num2 > 4)
						{
							num = 4;
							continue;
						}
						goto IL_0043;
					}
					IL_0043:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		public long WaitForOne(long interval)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					long num2 = ExprUtility.Divide((ExprUtility.Subtract((interval), (credit))), (ExprUtility.Add((2018297415), (-2018297411))));
					if (num2 >= (1))
					{
						return num2;
					}
					break;
				}
				case 0:
					return 1;
				}
				num = 0;
			}
		}
	}
}
