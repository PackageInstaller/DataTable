namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class ChangeTacticEventEnd : AEvent<Evt_ChangeTacticEnd>
	{
		protected override void Run(Scene scene, Evt_ChangeTacticEnd evt)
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
					TraceRt.ViewEnter((313043229));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					num = ((battleWorldSnapshot != null) ? 2 : 1);
					break;
				}
				case 1:
					num5 = 0;
					goto IL_007a;
				case 2:
					num5 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TacticChangeIndex;
					goto IL_007a;
				case 3:
					{
						int num2 = num3;
						int num4 = 101;
						int[] array = new int[2];
						array[0] = evt.ChangeType;
						array[1] = num2;
						TraceRt.ViewEnter((ExprUtility.Add((814088727), (-638991843))));
						BattleAPI.PostPlayerVKey((Scene)(scene), (num4), (array));
						TraceRt.ViewExit();
						return;
					}
					IL_007a:
					num3 = num5;
					num = 3;
					break;
				}
			}
		}
	}
}
