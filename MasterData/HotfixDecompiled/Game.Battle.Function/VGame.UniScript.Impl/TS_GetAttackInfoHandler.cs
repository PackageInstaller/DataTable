namespace VGame.UniScript.Impl
{
	public class TS_GetAttackInfoHandler : AFlowNodeHandler<TS_GetAttackInfo>
	{
		public override void RegisterPorts(TS_GetAttackInfo flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowNode)(flowNode)).AddValueOutput((string)("是否背击"), (string)("ibh"), (ValueHandler<bool>)((ValueHandler<bool>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_0008;
					}
					goto IL_0021;
					IL_0021:
					num2 = 1;
					goto IL_0008;
					IL_0008:
					switch (num2)
					{
					case 1:
						return ((HurtComponent)(((Entity)(((ATargetScriptBase)(flowNode)).Owner<Unit>())).GetComponent<HurtComponent>())).AttackInfo.IsBackHit;
					}
					TraceRt.E0((214461881));
					goto IL_0021;
				})));
				return;
			}
			TraceRt.E0((324412982));
			goto IL_0021;
		}
	}
}
