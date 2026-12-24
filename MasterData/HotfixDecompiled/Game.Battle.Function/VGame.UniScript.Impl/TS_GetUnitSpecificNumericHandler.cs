namespace VGame.UniScript.Impl
{
	public class TS_GetUnitSpecificNumericHandler : AFlowNodeHandler<TS_GetUnitSpecificNumeric>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_GetUnitSpecificNumeric flowNode;

			internal FP <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_00a9;
				IL_00a9:
				num = 0;
				goto IL_0008;
				IL_0008:
				Unit unit = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((NumericComponent)(((Entity)(unit)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)((int)((ValueInput<ENumericId>)(flowNode.numeric)).value));
					case 0:
						unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
						num = ((unit != null) ? 1 : 2);
						continue;
					case 2:
						return (0);
					}
					break;
				}
				TraceRt.E0((ExprUtility.Add((1481380705), (-1187271379))));
				goto IL_00a9;
			}
		}

		public override void RegisterPorts(TS_GetUnitSpecificNumeric flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0071;
			IL_0071:
			num = 3;
			goto IL_0008;
			IL_0008:
			TS_GetUnitSpecificNumeric tS_GetUnitSpecificNumeric = default;
			ValueInput<ENumericId> valueInput = default;
			<>c__DisplayClass0_0 obj = default;
			while (true)
			{
				TS_GetUnitSpecificNumeric tS_GetUnitSpecificNumeric2;
				ValueInput<ENumericId> valueInput2;
				switch (num)
				{
				case 2:
					tS_GetUnitSpecificNumeric2 = tS_GetUnitSpecificNumeric;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (356195456));
					goto IL_00ab;
				case 3:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					tS_GetUnitSpecificNumeric2 = obj.flowNode;
					valueInput2 = ((FlowNode)(obj.flowNode)).AddValueInput<ENumericId>((string)("numeric"), (string)("numeric"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						tS_GetUnitSpecificNumeric = tS_GetUnitSpecificNumeric2;
						num = 2;
						continue;
					}
					goto IL_00ab;
				case 1:
					{
						tS_GetUnitSpecificNumeric.numeric = valueInput;
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("value"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_00ab:
					valueInput = valueInput2;
					tS_GetUnitSpecificNumeric = tS_GetUnitSpecificNumeric2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((280909580));
			goto IL_0071;
		}
	}
}
