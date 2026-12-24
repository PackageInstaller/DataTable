namespace VGame.UniScript.Impl
{
	public class SwitchPoseDirectionHandler : AFlowNodeHandler<SwitchPoseDirection>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public SwitchPoseDirection node;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 6;
					goto IL_000b;
				}
				goto IL_00a3;
				IL_00a3:
				num = 1;
				goto IL_000b;
				IL_000b:
				int num2 = default;
				SkillComponent skillComponent = default;
				Unit unit = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (num2 < node.outputs.Count)
						{
							num = 2;
							continue;
						}
						return;
					case 2:
						((FlowOutput)(node.outputs[num2])).Call((f));
						return;
					case 0:
						skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
						if (skillComponent != null)
						{
							num = 5;
							continue;
						}
						goto IL_0098;
					case 1:
						unit = ((Node)(node)).GraphAgent<Unit>();
						if (unit != null)
						{
							num = 0;
							continue;
						}
						goto IL_0098;
					case 5:
						num2 = (int)((SkillComponent)(skillComponent)).PoseDirection;
						if (num2 >= 0)
						{
							num = 3;
							continue;
						}
						return;
					case 4:
						{
							((FlowOutput)(node.outputs[0])).Call((f));
							return;
						}
						IL_0098:
						num = 4;
						continue;
					}
					break;
				}
				TraceRt.E0((192131900));
				goto IL_00a3;
			}
		}

		public override void RegisterPorts(SwitchPoseDirection node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0056;
			IL_0056:
			num = 0;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass0_0 obj = default;
			List<FlowOutput> list2 = default;
			EPoseDirection ePoseDirection = default;
			List<FlowOutput> list4 = default;
			FlowOutput flowOutput2 = default;
			while (true)
			{
				List<FlowOutput> list;
				List<FlowOutput> list3;
				FlowOutput flowOutput;
				switch (num)
				{
				case 0:
					obj = new <>c__DisplayClass0_0();
					obj.node = node;
					list = obj.node.outputs;
					if (TraceRt.On)
					{
						list2 = list;
						num = 5;
						continue;
					}
					goto IL_0161;
				case 6:
					list2.Clear();
					ePoseDirection = (EPoseDirection)(0);
					goto IL_00bf;
				case 7:
					list4.Add(flowOutput2);
					ePoseDirection += 1;
					goto IL_00bf;
				case 4:
					num = (((int)ePoseDirection >= 6) ? 3 : 8);
					continue;
				case 8:
				{
					FlowOutput flowOutput3 = ((FlowNode)(obj.node)).AddFlowOutput((string)(ePoseDirection.ToString()), (string)(""));
					list3 = obj.node.outputs;
					flowOutput = flowOutput3;
					if (TraceRt.On)
					{
						flowOutput2 = flowOutput;
						list4 = list3;
						num = 2;
						continue;
					}
					goto IL_017d;
				}
				case 2:
					list3 = list4;
					flowOutput = flowOutput2;
					TraceRt.WS((206989120));
					goto IL_017d;
				case 5:
					list = list2;
					TraceRt.WS((51337674));
					goto IL_0161;
				case 3:
					{
						((FlowNode)(obj.node)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_00bf:
					num = 4;
					continue;
					IL_017d:
					flowOutput2 = flowOutput;
					list4 = list3;
					num = 7;
					continue;
					IL_0161:
					list2 = list;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((160615258));
			goto IL_0056;
		}
	}
}
