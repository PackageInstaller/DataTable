namespace VGame.UniScript.Impl
{
	public class TS_GetPreviousFSMStateTagHandler : AFlowNodeHandler<TS_GetPreviousFSMStateTag>
	{
		public override void RegisterPorts(TS_GetPreviousFSMStateTag flowNode)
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
				((FlowNode)(flowNode)).AddValueOutput((string)("上一次状态"), (ValueHandler<cfg.action.EActionType>)((ValueHandler<cfg.action.EActionType>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 2;
						goto IL_0008;
					}
					goto IL_0037;
					IL_0037:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					Unit unit = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
							num2 = ((unit == null) ? 3 : 1);
							continue;
						case 3:
							return (cfg.action.EActionType)(0);
						case 1:
							return ((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).PreviousLeafStateTag();
						}
						break;
					}
					TraceRt.E0((ExprUtility.Multiply((1958213603), (1434167232))));
					goto IL_0037;
				})), (string)(""));
				return;
			}
			TraceRt.E0((338328598));
			goto IL_0020;
		}
	}
}
