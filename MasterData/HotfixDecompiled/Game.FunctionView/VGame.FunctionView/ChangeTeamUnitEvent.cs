namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class ChangeTeamUnitEvent : AEvent<Evt_ChangeTeamUnit>
	{
		protected override void Run(Scene scene, Evt_ChangeTeamUnit evt)
		{
			int num = 0;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			int num3 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 1:
					num5 = ((BattleWorldSnapshot)(battleWorldSnapshot2)).TacticChangeIndex;
					goto IL_0083;
				case 2:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0083;
				default:
				{
					TraceRt.ViewEnter((237118264));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot2 = battleWorldSnapshot;
					num = ((battleWorldSnapshot2 == null) ? 2 : 1);
					break;
				}
				case 3:
					{
						int num2 = num3;
						int num4 = 102;
						int[] array = new int[4];
						array[0] = evt.curIdx;
						array[1] = evt.targetIdx;
						array[2] = evt.teamCode;
						array[3] = num2;
						TraceRt.ViewEnter((489214338));
						BattleAPI.PostPlayerVKey((Scene)(scene), (num4), (array));
						TraceRt.ViewExit();
						return;
					}
					IL_0083:
					num3 = num5;
					num = 3;
					break;
				}
			}
		}
	}
}
