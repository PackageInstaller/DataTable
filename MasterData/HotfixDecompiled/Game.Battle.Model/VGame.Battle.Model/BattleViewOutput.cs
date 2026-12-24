namespace VGame.Battle.Model
{
	[LogTrackIgnore]
	public static class BattleViewOutput
	{
		public static void PublishPresentation<T>(this EventSystem events, Scene scene, in T evt) where T : struct
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Xor((-383704317), (-6978205))));
			}
			BattleExecutionContext battleExecutionContext = BattleExecutionContext.Current;
			object obj;
			if (battleExecutionContext == null)
			{
				if (scene == null)
				{
					obj = null;
				}
				else
				{
					BattlePlayerComponent battlePlayerComponent = ((Entity)(scene)).GetComponent<BattlePlayerComponent>();
					if (battlePlayerComponent == null)
					{
						obj = null;
					}
					else
					{
						BattleExecutionContext battleExecutionContext2 = ((BattlePlayerComponent)(battlePlayerComponent)).Context;
						obj = ((battleExecutionContext2 != null) ? ((BattleExecutionContext)(battleExecutionContext2)).World : null);
					}
				}
			}
			else
			{
				obj = ((BattleExecutionContext)(battleExecutionContext)).World;
			}
			IBattleWorldOutput output = (IBattleWorldOutput)obj;
			BattlePresentationEvent.PublishPresentation(events, scene, output, in evt);
		}
	}
}
