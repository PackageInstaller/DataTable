namespace VGame.UniScript.Impl
{
	public class GS_GetGameTimeHandler : AFlowNodeHandler<GS_GetGameTime>
	{
		public override void RegisterPorts(GS_GetGameTime flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((FlowNode)(flowNode)).AddValueOutput((string)("Value"), (ValueHandler<FP>)((ValueHandler<FP>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_000b;
					}
					goto IL_012f;
					IL_012f:
					num2 = 2;
					goto IL_000b;
					IL_000b:
					while (true)
					{
						switch (num2)
						{
						case 4:
							return ((Node)(flowNode)).BattleMainFixedTime();
						case 7:
							if (flowNode.Debug)
							{
								num2 = 5;
								continue;
							}
							goto IL_003a;
						case 2:
							num2 = ((flowNode.TimeType == GS_GetGameTime.ETimeType.FixedTime) ? 8 : 1);
							continue;
						case 5:
							Log.Info((string)(ET.Game.deltaTime.ToString()));
							goto IL_003a;
						case 8:
							if (flowNode.Debug)
							{
								num2 = 3;
								continue;
							}
							goto IL_00c0;
						case 1:
							if (flowNode.TimeType == (GS_GetGameTime.ETimeType)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 7;
								continue;
							}
							throw new Exception();
						case 3:
							Log.Info((string)(((Node)(flowNode)).BattleMainFixedTime().ToString()));
							goto IL_00c0;
						case 6:
							{
								return (FP)(ET.Game.deltaTime);
							}
							IL_003a:
							num2 = 6;
							continue;
							IL_00c0:
							num2 = 4;
							continue;
						}
						break;
					}
					TraceRt.E0((84154565));
					goto IL_012f;
				})), (string)(""));
				return;
			}
			TraceRt.E0((359530966));
			goto IL_0020;
		}
	}
}
