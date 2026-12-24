namespace VGame.Battle.Function
{
	[Event(SceneType.Current)]
	public class ResumeUnitLogicEvent : AEvent<Evt_ResumeUnitLogic>
	{
		protected override void Run(Scene scene, Evt_ResumeUnitLogic argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0078;
			IL_0078:
			num = 0;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Unit)(unit)).SetBattlePause((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EPauseFlag)(0));
					return;
				case 0:
					unit = argv.unit;
					if (((Unit)(unit)).BattlePause)
					{
						goto IL_0051;
					}
					return;
				}
				break;
				IL_0051:
				num = 1;
			}
			TraceRt.E0((153555969));
			goto IL_0078;
		}
	}
}
