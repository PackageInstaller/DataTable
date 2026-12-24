namespace VGame.UniScript.Impl
{
	public class SwitchBonusSceneIdHandler : AFlowNodeHandler<SwitchBonusSceneId>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public SwitchBonusSceneId node;

			public FlowOutput[] cases;

			public FlowOutput DefaultCase;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 5;
					goto IL_000c;
				}
				goto IL_0101;
				IL_0101:
				num = 7;
				goto IL_000c;
				IL_000c:
				Unit unit = default;
				Scene scene = default;
				int num3 = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						((FlowOutput)(DefaultCase)).Call((f));
						return;
					case 7:
						unit = ((Node)(node)).GraphAgent<Unit>();
						scene = ((Node)(node)).Domain();
						if (scene != null)
						{
							num = 1;
							continue;
						}
						return;
					case 3:
						((FlowOutput)(cases[num3])).Call((f));
						return;
					case 6:
						num3 += 1;
						goto IL_00c8;
					case 2:
						num = ((num3 < node.comparisonOutputs.Count) ? 4 : 0);
						continue;
					case 4:
						num = ((node.comparisonOutputs[num3] == num2) ? 3 : 6);
						continue;
					case 1:
						{
							num2 = ((TeamEntity)(((TeamComponent)(((Entity)(scene)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit)))).BonusSceneId;
							num3 = 0;
							goto IL_00c8;
						}
						IL_00c8:
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((396094464));
				goto IL_0101;
			}
		}

		public override void RegisterPorts(SwitchBonusSceneId node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0024;
			IL_0024:
			num = 3;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass0_0 obj = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					obj.cases[num2] = ((FlowNode)(obj.node)).AddFlowOutput((string)(obj.node.comparisonOutputs[num2].ToString()), (string)(""));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_005d;
				case 3:
					obj = new <>c__DisplayClass0_0();
					obj.node = node;
					obj.cases = new FlowOutput[obj.node.comparisonOutputs.Count];
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_005d;
				case 1:
					num = ((num2 >= obj.cases.Length) ? 0 : 4);
					continue;
				case 0:
					{
						obj.DefaultCase = ((FlowNode)(obj.node)).AddFlowOutput((string)("Default"), (string)(""));
						((FlowNode)(obj.node)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_005d:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1949254269), (840910322))));
			goto IL_0024;
		}
	}
}
