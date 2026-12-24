namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class ChangeTacticEvent : AEvent<Evt_ChangeTactic>
	{
		protected override void Run(Scene scene, Evt_ChangeTactic evt)
		{
			int num = 4;
			Scene scene4 = default;
			int num12 = default;
			int[] array6 = default;
			int[] array5 = default;
			int num11 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num8 = default;
			Scene scene3 = default;
			int num3 = default;
			int[] array2 = default;
			int[] array3 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				Scene scene5;
				int num13;
				int[] array7;
				int[] array8;
				int num14;
				int num15;
				int num6;
				switch (num)
				{
				case 2:
					scene5 = scene4;
					num13 = num12;
					array7 = array6;
					array8 = array5;
					num14 = num11;
					num15 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a2;
				case 6:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_016c;
				default:
				{
					TraceRt.ViewEnter((237158511));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					num = ((battleWorldSnapshot != null) ? 3 : 6);
					break;
				}
				case 5:
					scene5 = scene4;
					num13 = num12;
					array7 = array6;
					array8 = array5;
					num14 = num11;
					num15 = 1;
					goto IL_01a2;
				case 0:
				{
					int num7 = num8;
					Log.Info((string)(ZString.Format((string)("[Tactic][Post] 发出调整开始 type={0} timeout={1} index={2} timeoutOnly={3}"), (evt.ChangeType), (evt.TimeoutMS), (num7), ((evt.TimeoutOnly ? ((byte)1) : ((byte)0))) != 0)));
					int num9 = 100;
					int[] array4 = new int[ExprUtility.Add((2018297415), (-2018297411))];
					array4[ExprUtility.Multiply((-1691519837), (0))] = evt.ChangeType;
					array4[1] = evt.TimeoutMS;
					array4[2] = num7;
					int num10 = 3;
					if (!evt.TimeoutOnly)
					{
						num11 = num10;
						array5 = array4;
						array6 = array4;
						num12 = num9;
						scene4 = scene;
						num = 2;
					}
					else
					{
						num11 = num10;
						array5 = array4;
						array6 = array4;
						num12 = num9;
						scene4 = scene;
						num = 5;
					}
					break;
				}
				case 3:
					num6 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TacticChangeIndex;
					goto IL_016c;
				case 1:
					{
						Scene scene2 = scene3;
						int num2 = num3;
						int[] array = array2;
						array3[num4] = num5;
						TraceRt.ViewEnter((474196136));
						BattleAPI.PostPlayerVKey((Scene)(scene2), (num2), (array));
						TraceRt.ViewExit();
						return;
					}
					IL_016c:
					num8 = num6;
					num = 0;
					break;
					IL_01a2:
					num5 = num15;
					num4 = num14;
					array3 = array8;
					array2 = array7;
					num3 = num13;
					scene3 = scene5;
					num = 1;
					break;
				}
			}
		}
	}
}
