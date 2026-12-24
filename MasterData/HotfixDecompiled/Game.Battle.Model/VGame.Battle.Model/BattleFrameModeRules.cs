namespace VGame.Battle.Model
{
	public static class BattleFrameModeRules
	{
		public static bool Frozen(this BattleFrameMode mode, bool externalPaused, bool rulePaused)
		{
			int num = ((mode != BattleFrameMode.LivePve) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					if (mode == (BattleFrameMode)(1))
					{
						return externalPaused;
					}
					break;
				case 2:
					return (byte)ExprUtility.Or((externalPaused ? 1 : 0), (rulePaused ? 1 : 0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = 1;
			}
		}

		public static bool TicksWorld(this BattleFrameMode mode, bool rulePaused)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (rulePaused ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((mode != (BattleFrameMode)2) ? 2 : 1);
			}
		}
	}
}
