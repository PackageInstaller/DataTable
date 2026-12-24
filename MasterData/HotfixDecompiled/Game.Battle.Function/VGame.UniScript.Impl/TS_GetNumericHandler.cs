namespace VGame.UniScript.Impl
{
	public class TS_GetNumericHandler : AFlowNodeHandler<TS_GetNumeric>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_GetNumeric flowNode;

			internal FP <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003a;
				IL_003a:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((NumericComponent)(((Entity)(((Entity)(((ATargetScriptBase)(flowNode)).Owner<Unit>())).GetRelativeEntity(((((ValueInput<bool>)(flowNode.isTeam)).value ? ((byte)1) : ((byte)0))) != 0, ((((ValueInput<bool>)(flowNode.isEnemy)).value ? ((byte)1) : ((byte)0))) != 0))).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)((int)((ValueInput<ENumericId>)(flowNode.numeric)).value));
				}
				TraceRt.E0((355657764));
				goto IL_003a;
			}
		}

		public override void RegisterPorts(TS_GetNumeric flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00d5;
			IL_00d5:
			num = 4;
			goto IL_000b;
			IL_000b:
			TS_GetNumeric tS_GetNumeric = default;
			ValueInput<bool> valueInput = default;
			TS_GetNumeric tS_GetNumeric6 = default;
			ValueInput<ENumericId> valueInput6 = default;
			<>c__DisplayClass0_0 obj = default;
			ValueInput<bool> valueInput2 = default;
			TS_GetNumeric tS_GetNumeric2 = default;
			while (true)
			{
				TS_GetNumeric tS_GetNumeric3;
				ValueInput<bool> valueInput3;
				TS_GetNumeric tS_GetNumeric4;
				ValueInput<bool> valueInput4;
				TS_GetNumeric tS_GetNumeric5;
				ValueInput<ENumericId> valueInput5;
				switch (num)
				{
				case 5:
					tS_GetNumeric3 = tS_GetNumeric;
					valueInput3 = valueInput;
					TraceRt.WO((valueInput3), (109998271));
					goto IL_01b0;
				case 7:
					tS_GetNumeric6.numeric = valueInput6;
					tS_GetNumeric4 = obj.flowNode;
					valueInput4 = ((FlowNode)(obj.flowNode)).AddValueInput<bool>((string)("isTeam"), (string)("isTeam"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput4;
						tS_GetNumeric2 = tS_GetNumeric4;
						num = 6;
						continue;
					}
					goto IL_0192;
				case 6:
					tS_GetNumeric4 = tS_GetNumeric2;
					valueInput4 = valueInput2;
					TraceRt.WO((valueInput4), (ExprUtility.Add((-1266543286), (1674409399))));
					goto IL_0192;
				case 0:
					tS_GetNumeric5 = tS_GetNumeric6;
					valueInput5 = valueInput6;
					TraceRt.WO((valueInput5), (277188466));
					goto IL_0176;
				case 4:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					tS_GetNumeric5 = obj.flowNode;
					valueInput5 = ((FlowNode)(obj.flowNode)).AddValueInput<ENumericId>((string)("numeric"), (string)("numeric"));
					if (TraceRt.On)
					{
						valueInput6 = valueInput5;
						tS_GetNumeric6 = tS_GetNumeric5;
						num = 0;
						continue;
					}
					goto IL_0176;
				case 1:
					tS_GetNumeric2.isTeam = valueInput2;
					tS_GetNumeric3 = obj.flowNode;
					valueInput3 = ((FlowNode)(obj.flowNode)).AddValueInput<bool>((string)("isEnemy"), (string)("isEnemy"));
					if (TraceRt.On)
					{
						valueInput = valueInput3;
						tS_GetNumeric = tS_GetNumeric3;
						num = 5;
						continue;
					}
					goto IL_01b0;
				case 3:
					{
						tS_GetNumeric.isEnemy = valueInput;
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("value"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_0192:
					valueInput2 = valueInput4;
					tS_GetNumeric2 = tS_GetNumeric4;
					num = 1;
					continue;
					IL_0176:
					valueInput6 = valueInput5;
					tS_GetNumeric6 = tS_GetNumeric5;
					num = 7;
					continue;
					IL_01b0:
					valueInput = valueInput3;
					tS_GetNumeric = tS_GetNumeric3;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((284077856));
			goto IL_00d5;
		}
	}
}
