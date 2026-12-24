namespace VGame.UniScript.Impl
{
	public class SwitchSpChapterIDHandler : AFlowNodeHandler<SwitchSpChapterID>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public SwitchSpChapterID node;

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
				goto IL_008c;
				IL_008c:
				num = 5;
				goto IL_000c;
				IL_000c:
				BattleScriptComponent battleScriptComponent = default;
				Scene scene = default;
				int num2 = default;
				int num3 = default;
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
						goto IL_019c;
					case 7:
						num2 += 1;
						goto IL_01a8;
					case 6:
						num = ((node.comparisonOutputs[num2] == num3) ? 1 : 7);
						continue;
					case 2:
						num = ((num2 >= node.comparisonOutputs.Count) ? 9 : 6);
						continue;
					case 8:
						num2 = 0;
						goto IL_01a8;
					case 9:
						((FlowOutput)(DefaultCase)).Call((f));
						return;
					case 0:
						num3 = ((BattleScriptComponent)(battleScriptComponent)).GetCurSpChapterID();
						num = ((num3 == -1) ? 11 : 8);
						continue;
					case 5:
						scene = ((Node)(node)).Domain();
						if (scene != null)
						{
							num = 3;
							continue;
						}
						goto IL_019c;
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
						IL_019c:
						num = 10;
						continue;
						IL_01a8:
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((2063642354 ^ 0x63ED80BB));
				goto IL_008c;
			}
		}

		public override void RegisterPorts(SwitchSpChapterID node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_010a;
			IL_010a:
			num = 0;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass0_0 obj = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					obj = new <>c__DisplayClass0_0();
					obj.node = node;
					obj.NanCase = ((FlowNode)(obj.node)).AddFlowOutput((string)("Nan"), (string)(""));
					obj.cases = new FlowOutput[obj.node.comparisonOutputs.Count];
					num2 = 0;
					goto IL_0089;
				case 1:
					num = ((num2 >= obj.cases.Length) ? 4 : 2);
					continue;
				case 2:
					obj.cases[num2] = ((FlowNode)(obj.node)).AddFlowOutput((string)(obj.node.comparisonOutputs[num2].ToString()), (string)(""));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0089;
				case 4:
					{
						obj.DefaultCase = ((FlowNode)(obj.node)).AddFlowOutput((string)("Default"), (string)(""));
						((FlowNode)(obj.node)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_0089:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((191307116));
			goto IL_010a;
		}
	}
}
