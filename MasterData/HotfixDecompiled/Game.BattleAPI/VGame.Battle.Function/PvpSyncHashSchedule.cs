namespace VGame.Battle.Function
{
	internal sealed class PvpSyncHashSchedule
	{
		private int lastFrame;

		public bool TryCollect(BattlePlayerComponent player, bool ended, out bool send, out ulong hash)
		{
			int num = 0;
			int num2 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				bool flag;
				switch (num)
				{
				case 4:
					if (ExprUtility.Rem((num2), (10)) == 0)
					{
						num = 3;
						break;
					}
					goto IL_0073;
				case 1:
					if (num4 != 0)
					{
						num = 6;
						break;
					}
					goto IL_0136;
				case 6:
					hash = ((BattleLogicWriteDigest)(((BattlePlayerComponent)(player)).LogicWriteDigest)).CompletedValue;
					send = (byte)(1) != 0;
					goto IL_0136;
				case 5:
					num = ((num3 >= 0) ? 2 : 8);
					break;
				default:
					num2 = ((BattlePlayerComponent)(player)).FrameIndex;
					hash = (ulong)(0);
					send = (byte)(0) != 0;
					if (num2 > lastFrame)
					{
						num = 4;
						break;
					}
					goto IL_0073;
				case 2:
					flag = num2 == num3;
					goto IL_0166;
				case 7:
					return (byte)(0) != 0;
				case 8:
					flag = (ended ? 1 : 0) == 0;
					goto IL_0166;
				case 3:
					lastFrame = num2;
					num3 = ((BattlePlayerComponent)(player)).RecordedEndFrame;
					if (((BattlePlayerComponent)(player)).LogicWriteDigest != null)
					{
						num = 5;
						break;
					}
					goto IL_0136;
				case 9:
					{
						return (byte)(1) != 0;
					}
					IL_0166:
					num4 = (flag ? 1 : 0);
					num = 1;
					break;
					IL_0073:
					num = 7;
					break;
					IL_0136:
					num = 9;
					break;
				}
			}
		}

		public void Note(int frame)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					lastFrame = frame;
					return;
				}
				if (frame > lastFrame)
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
