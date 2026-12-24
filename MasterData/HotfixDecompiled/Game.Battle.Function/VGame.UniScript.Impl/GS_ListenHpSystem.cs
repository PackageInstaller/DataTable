namespace VGame.UniScript.Impl
{
	public static class GS_ListenHpSystem
	{
		public static void OnBattleEvent(this GS_ListenHp self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_0025;
			IL_0025:
			num = 2;
			goto IL_000c;
			IL_000c:
			CBattlePoint cBattlePoint = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((FlowOutput)(self.output)).Call((default));
					return;
				case 1:
				{
					bool flag = ((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)23);
					bool flag2 = ((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)(24));
					bool flag3 = ((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)(26));
					if (flag | flag2 | flag3)
					{
						num = 0;
						continue;
					}
					return;
				}
				case 2:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint == null)
					{
						return;
					}
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((62261119));
			goto IL_0025;
		}
	}
}
