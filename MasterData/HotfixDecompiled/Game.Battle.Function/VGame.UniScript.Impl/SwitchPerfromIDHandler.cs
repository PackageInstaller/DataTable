namespace VGame.UniScript.Impl
{
	public class SwitchPerfromIDHandler : AFlowNodeHandler<SwitchPerfromID>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public SwitchPerfromID node;

			public FlowOutput NanCase;

			public FlowOutput[] cases;

			public FlowOutput DefaultCase;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 4;
					goto IL_000c;
				}
				goto IL_008e;
				IL_008e:
				num = 5;
				goto IL_000c;
				IL_000c:
				BattleScriptComponent battleScriptComponent = default;
				Scene scene = default;
				int num2 = default;
				int num3 = default;
				Unit unit = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						battleScriptComponent = ((Entity)(scene)).GetComponent<BattleScriptComponent>();
						if (battleScriptComponent != null)
						{
							num = 0;
							continue;
						}
						goto IL_01b4;
					case 7:
						num2 += 1;
						goto IL_01c0;
					case 6:
						num = ((node.comparisonOutputs[num2] == num3) ? 1 : 7);
						continue;
					case 2:
						num = ((num2 >= node.comparisonOutputs.Count) ? 9 : 6);
						continue;
					case 8:
						num2 = 0;
						goto IL_01c0;
					case 9:
						((FlowOutput)(DefaultCase)).Call((f));
						return;
					case 0:
						num3 = ((BattleScriptComponent)(battleScriptComponent)).GetCurPerformID((Unit)(unit));
						num = ((num3 == -1) ? 11 : 8);
						continue;
					case 5:
						unit = ((Node)(node)).GraphAgent<Unit>();
						scene = ((Node)(node)).Domain();
						if (scene != null)
						{
							num = 3;
							continue;
						}
						goto IL_01b4;
					case 1:
						((FlowOutput)(cases[num2])).Call((f));
						return;
					case 11:
						((FlowOutput)(NanCase)).Call((f));
						return;
					case 10:
						{
							((FlowOutput)(NanCase)).Call((f));
							return;
						}
						IL_01b4:
						num = 10;
						continue;
						IL_01c0:
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((186635810));
				goto IL_008e;
			}
		}

		public override void RegisterPorts(SwitchPerfromID node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0027;
			IL_0027:
			num = 4;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass0_0 obj = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					obj.cases[num2] = ((FlowNode)(obj.node)).AddFlowOutput((string)(obj.node.comparisonOutputs[num2].ToString()), (string)(""));
					num2 += 1;
					goto IL_011a;
				case 4:
					obj = new <>c__DisplayClass0_0();
					obj.node = node;
					obj.NanCase = ((FlowNode)(obj.node)).AddFlowOutput((string)("Nan"), (string)(""));
					obj.cases = new FlowOutput[obj.node.comparisonOutputs.Count];
					num2 = 0;
					goto IL_011a;
				case 1:
					num = ((num2 < obj.cases.Length) ? 0 : 2);
					continue;
				case 2:
					{
						obj.DefaultCase = ((FlowNode)(obj.node)).AddFlowOutput((string)("Default"), (string)(""));
						((FlowNode)(obj.node)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_011a:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((36426442));
			goto IL_0027;
		}
	}
}
