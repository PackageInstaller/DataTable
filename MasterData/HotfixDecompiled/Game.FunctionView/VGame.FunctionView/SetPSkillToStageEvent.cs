namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class SetPSkillToStageEvent : AEvent<Evt_SetTacticToStage>
	{
		protected override void Run(Scene scene, Evt_SetTacticToStage evt)
		{
			int num = 3;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num3 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				default:
				{
					TraceRt.ViewEnter((225193207));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					num = ((battleWorldSnapshot != null) ? 2 : 0);
					break;
				}
				case 0:
					num5 = 0;
					goto IL_0080;
				case 2:
					num5 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TacticChangeIndex;
					goto IL_0080;
				case 1:
					{
						int num2 = num3;
						int num4 = 103;
						int[] array = new int[ExprUtility.Add((2018297415), (-2018297411))];
						array[0] = evt.idx;
						array[1] = evt.slotType;
						array[2] = evt.targetIdx;
						array[3] = num2;
						TraceRt.ViewEnter((ExprUtility.Multiply((1996656569), (-2016574410))));
						BattleAPI.PostPlayerVKey((Scene)(scene), (num4), (array));
						TraceRt.ViewExit();
						return;
					}
					IL_0080:
					num3 = num5;
					num = 1;
					break;
				}
			}
		}
	}
}
