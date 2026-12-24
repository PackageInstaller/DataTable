namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class RoundPauseEvent : AEvent<Evt_CallRoundPause>
	{
		protected override void Run(Scene scene, Evt_CallRoundPause evt)
		{
			int num = 2;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num3 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 1:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_008c;
				default:
				{
					TraceRt.ViewEnter((0x2D6593C ^ 427020479));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					num = ((battleWorldSnapshot == null) ? 1 : 0);
					break;
				}
				case 0:
					num5 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TacticChangeIndex;
					goto IL_008c;
				case 3:
					{
						int num2 = num3;
						int num4 = 105;
						int[] array = new int[2];
						array[0] = evt.teamId;
						array[1] = num2;
						TraceRt.ViewEnter((13022158));
						BattleAPI.PostPlayerVKey((Scene)(scene), (num4), (array));
						TraceRt.ViewExit();
						return;
					}
					IL_008c:
					num3 = num5;
					num = 3;
					break;
				}
			}
		}
	}
}
