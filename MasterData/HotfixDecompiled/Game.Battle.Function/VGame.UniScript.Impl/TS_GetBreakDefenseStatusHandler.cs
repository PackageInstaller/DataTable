namespace VGame.UniScript.Impl
{
	public class TS_GetBreakDefenseStatusHandler : AFlowNodeHandler<TS_GetBreakDefenseStatus>
	{
		public override void RegisterPorts(TS_GetBreakDefenseStatus flowNode)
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
				((FlowNode)(flowNode)).AddValueOutput((string)("状态"), (ValueHandler<EBreakDefenseStatus>)((ValueHandler<EBreakDefenseStatus>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_0028;
					IL_0028:
					num2 = 2;
					goto IL_0008;
					IL_0008:
					Unit unit = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							Log.Error((string)("角色不能为空"));
							return (EBreakDefenseStatus)(0);
						case 2:
							unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
							num2 = ((unit != null) ? 0 : 3);
							continue;
						case 0:
							return ((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).GetBreakDefenseStatus();
						}
						break;
					}
					TraceRt.E0((144399962));
					goto IL_0028;
				})), (string)("s"));
				return;
			}
			TraceRt.E0((60008194));
			goto IL_0040;
		}
	}
}
