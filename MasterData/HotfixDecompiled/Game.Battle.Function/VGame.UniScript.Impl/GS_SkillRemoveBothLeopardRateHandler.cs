namespace VGame.UniScript.Impl
{
	public class GS_SkillRemoveBothLeopardRateHandler : AFlowNodeHandler<GS_SkillRemoveBothLeopardRate>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static ValueHandler<FP> <>9__0_0;

			internal FP <RegisterPorts>b__0_0()
			{
				return FP.Zero;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_SkillRemoveBothLeopardRate flowNode;

			internal void <RegisterPorts>b__1(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					((FlowOutput)(flowNode.outFlow)).Call((f));
					return;
				}
				TraceRt.E0((365617815));
				goto IL_0029;
			}
		}

		public override void RegisterPorts(GS_SkillRemoveBothLeopardRate flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_012c;
			IL_012c:
			num = 5;
			goto IL_000b;
			IL_000b:
			GS_SkillRemoveBothLeopardRate gS_SkillRemoveBothLeopardRate5 = default;
			GS_SkillRemoveBothLeopardRate gS_SkillRemoveBothLeopardRate4 = default;
			object obj3 = default;
			GS_SkillRemoveBothLeopardRate gS_SkillRemoveBothLeopardRate = default;
			FlowOutput flowOutput = default;
			GS_SkillRemoveBothLeopardRate gS_SkillRemoveBothLeopardRate8 = default;
			ValueOutput<FP> valueOutput2 = default;
			<>c__DisplayClass0_0 obj = default;
			ValueHandler<FP> valueHandler2 = default;
			while (true)
			{
				GS_SkillRemoveBothLeopardRate gS_SkillRemoveBothLeopardRate2;
				GS_SkillRemoveBothLeopardRate gS_SkillRemoveBothLeopardRate3;
				object obj2;
				ValueHandler<FP> valueHandler;
				GS_SkillRemoveBothLeopardRate gS_SkillRemoveBothLeopardRate6;
				FlowOutput flowOutput2;
				GS_SkillRemoveBothLeopardRate gS_SkillRemoveBothLeopardRate7;
				ValueOutput<FP> valueOutput;
				switch (num)
				{
				case 6:
					gS_SkillRemoveBothLeopardRate2 = gS_SkillRemoveBothLeopardRate5;
					gS_SkillRemoveBothLeopardRate3 = gS_SkillRemoveBothLeopardRate4;
					obj2 = obj3;
					valueHandler = (<>c.<>9__0_0 = () => FP.Zero);
					goto IL_015c;
				case 7:
					gS_SkillRemoveBothLeopardRate6 = gS_SkillRemoveBothLeopardRate;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (ExprUtility.Xor((1766769918), (1965652875))));
					goto IL_019a;
				case 2:
					gS_SkillRemoveBothLeopardRate7 = gS_SkillRemoveBothLeopardRate8;
					valueOutput = valueOutput2;
					TraceRt.WO((valueOutput), (179262692));
					goto IL_017c;
				case 4:
					gS_SkillRemoveBothLeopardRate8.totalRemovedRate = valueOutput2;
					gS_SkillRemoveBothLeopardRate6 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("Flow Input"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_SkillRemoveBothLeopardRate = gS_SkillRemoveBothLeopardRate6;
						num = 7;
						continue;
					}
					goto IL_019a;
				case 0:
					gS_SkillRemoveBothLeopardRate7 = gS_SkillRemoveBothLeopardRate5;
					valueOutput = ((FlowNode)(gS_SkillRemoveBothLeopardRate4)).AddValueOutput((string)(obj3), (ValueHandler<FP>)(valueHandler2), (string)(""));
					if (TraceRt.On)
					{
						valueOutput2 = valueOutput;
						gS_SkillRemoveBothLeopardRate8 = gS_SkillRemoveBothLeopardRate7;
						num = 2;
						continue;
					}
					goto IL_017c;
				case 5:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					gS_SkillRemoveBothLeopardRate2 = obj.flowNode;
					gS_SkillRemoveBothLeopardRate3 = obj.flowNode;
					obj2 = "总共移除双方豹击率";
					valueHandler = <>c.<>9__0_0;
					if (valueHandler == null)
					{
						valueHandler2 = valueHandler;
						obj3 = obj2;
						gS_SkillRemoveBothLeopardRate4 = gS_SkillRemoveBothLeopardRate3;
						gS_SkillRemoveBothLeopardRate5 = gS_SkillRemoveBothLeopardRate2;
						num = 6;
						continue;
					}
					goto IL_015c;
				case 3:
					{
						gS_SkillRemoveBothLeopardRate.outFlow = flowOutput;
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("Flow Input"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
						return;
					}
					IL_019a:
					flowOutput = flowOutput2;
					gS_SkillRemoveBothLeopardRate = gS_SkillRemoveBothLeopardRate6;
					num = 3;
					continue;
					IL_015c:
					valueHandler2 = valueHandler;
					obj3 = obj2;
					gS_SkillRemoveBothLeopardRate4 = gS_SkillRemoveBothLeopardRate3;
					gS_SkillRemoveBothLeopardRate5 = gS_SkillRemoveBothLeopardRate2;
					num = 0;
					continue;
					IL_017c:
					valueOutput2 = valueOutput;
					gS_SkillRemoveBothLeopardRate8 = gS_SkillRemoveBothLeopardRate7;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((477862450));
			goto IL_012c;
		}
	}
}
