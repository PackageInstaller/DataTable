namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class SetPSkillToBackEvent : AEvent<Evt_SetTacticToBack>
	{
		protected override void Run(Scene scene, Evt_SetTacticToBack evt)
		{
			int num = 0;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num3 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				default:
				{
					TraceRt.ViewEnter((60080907));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					num = ((battleWorldSnapshot == null) ? 2 : 1);
					break;
				}
				case 2:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_008c;
				case 1:
					num5 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TacticChangeIndex;
					goto IL_008c;
				case 3:
					{
						int num2 = num3;
						int num4 = 104;
						int[] array = new int[3];
						array[ExprUtility.Multiply((-1691519837), (0))] = evt.slotType;
						array[ExprUtility.Xor((-2097817526), (-2097817525))] = evt.srcIdx;
						array[2] = num2;
						TraceRt.ViewEnter((ExprUtility.Multiply((1942149273), (-1287113258))));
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
