namespace VGame.UniScript.Impl
{
	public class TS_GetRoundSourceHandler : AFlowNodeHandler<TS_GetRoundSource>
	{
		public override void RegisterPorts(TS_GetRoundSource flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowNode)(flowNode)).AddValueOutput((string)("当前分数"), (ValueHandler<int>)((ValueHandler<int>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 2;
						goto IL_0008;
					}
					goto IL_004e;
					IL_004e:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					TeamEntity teamEntity = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							return ((BattleScriptComponent)(((Entity)(((Entity)(teamEntity)).Domain)).GetComponent<BattleScriptComponent>())).GetCurRoundSource((TeamEntity)(teamEntity)).x;
						case 0:
							teamEntity = ((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0) as TeamEntity;
							num2 = ((teamEntity != null) ? 3 : 1);
							continue;
						case 1:
							return 0;
						}
						break;
					}
					TraceRt.E0((0x1D131D77 ^ 525405155));
					goto IL_004e;
				})), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("敌方分数"), (ValueHandler<int>)((ValueHandler<int>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 2;
						goto IL_000b;
					}
					goto IL_0089;
					IL_0089:
					num2 = 3;
					goto IL_000b;
					IL_000b:
					TeamEntity teamEntity = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							teamEntity = ((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as TeamEntity;
							num2 = ((teamEntity == null) ? 1 : 0);
							continue;
						case 0:
							return ((BattleScriptComponent)(((Entity)(((Entity)(teamEntity)).Domain)).GetComponent<BattleScriptComponent>())).GetCurRoundSource((TeamEntity)(teamEntity)).y;
						case 1:
							return ExprUtility.Multiply((-1691519837), (0));
						}
						break;
					}
					TraceRt.E0((264334110));
					goto IL_0089;
				})), (string)(""));
				return;
			}
			TraceRt.E0((344197804));
			goto IL_0040;
		}
	}
}
