namespace VGame.UniScript.Impl
{
	public static class GS_TurnCDSystem
	{
		public static void OnFireEvent(this GS_TurnCD flowNode, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_00f1;
			IL_00f1:
			num = 5;
			goto IL_0008;
			IL_0008:
			CBattlePoint cBattlePoint = default;
			GS_TurnCD gS_TurnCD = default;
			int num2 = default;
			while (true)
			{
				GS_TurnCD gS_TurnCD2;
				int num3;
				switch (num)
				{
				case 5:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint != null)
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					gS_TurnCD.turnCnt = num2;
					return;
				case 3:
					gS_TurnCD2 = flowNode;
					num3 = gS_TurnCD2.turnCnt + (1);
					if (TraceRt.On)
					{
						num2 = num3;
						gS_TurnCD = gS_TurnCD2;
						num = 1;
						continue;
					}
					goto IL_0109;
				case 1:
					gS_TurnCD2 = gS_TurnCD;
					num3 = TraceRt.WI((num2), (489251474));
					goto IL_0109;
				case 0:
					{
						if (((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)(29)))
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_0109:
					num2 = num3;
					gS_TurnCD = gS_TurnCD2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((82836877));
			goto IL_00f1;
		}
	}
}
