namespace VGame.FunctionView
{
	internal static class PreviewSceneQuery
	{
		public static bool TryMyTeamId(Scene battleScene, out int teamId)
		{
			int num = 3;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId)) >= 0) ? 1 : 0);
					continue;
				case 0:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 1:
					teamId = ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId;
					return (byte)(1) != 0;
				}
				teamId = 0;
				TraceRt.ViewEnter((299425988));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(battleScene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				num = ((battleWorldSnapshot == null) ? 4 : 2);
			}
		}

		public static int OnFieldCount(Scene battleScene, int teamId)
		{
			int num = 4;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 0:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((teamId));
					num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 3 : 2);
					continue;
				case 2:
					return ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2)).MemberCount;
				case 3:
					return ExprUtility.Multiply((-1691519837), (0));
				}
				TraceRt.ViewEnter((37894590));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(battleScene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				num = ((battleWorldSnapshot == null) ? 1 : 0);
			}
		}
	}
}
