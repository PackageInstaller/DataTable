namespace VGame.UniScript.Impl
{
	public class GS_SkillRandRemoveCommonTokenHandler : AFlowNodeHandler<GS_SkillRandRemoveCommonToken>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public GS_SkillRandRemoveCommonTokenHandler <>4__this;

			public GS_SkillRandRemoveCommonToken flowNode;

			internal FP <RegisterPorts>b__0()
			{
				return (<>4__this.finalModifyNum) * ((-1));
			}

			internal void <RegisterPorts>b__1(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 9;
					goto IL_000c;
				}
				goto IL_02fd;
				IL_02fd:
				num = 15;
				goto IL_000c;
				IL_000c:
				<>c__DisplayClass1_1 obj2 = default;
				PassiveSkillInstance ownerSkill = default;
				VGame.Battle.Model.BuffGraph buffGraph = default;
				Unit unit = default;
				FP fP2 = default;
				GS_SkillRandRemoveCommonTokenHandler gS_SkillRandRemoveCommonTokenHandler2 = default;
				List<CToken> list = default;
				IEnumerable<CToken> enumerable2 = default;
				Func<CToken, bool> func2 = default;
				int num3 = default;
				GS_SkillRandRemoveCommonTokenHandler gS_SkillRandRemoveCommonTokenHandler = default;
				FP fP = default;
				int num2 = default;
				object obj = default;
				while (true)
				{
					GS_SkillRandRemoveCommonTokenHandler gS_SkillRandRemoveCommonTokenHandler3;
					FP fP3;
					GS_SkillRandRemoveCommonTokenHandler gS_SkillRandRemoveCommonTokenHandler4;
					FP fP4;
					IEnumerable<CToken> enumerable;
					Func<CToken, bool> func;
					switch (num)
					{
					case 16:
						obj2 = new <>c__DisplayClass1_1();
						ownerSkill = buffGraph.buff.ownerSkill;
						obj2.bvComp = ((Entity)(unit)).GetComponent<BuffViewComponent>();
						gS_SkillRandRemoveCommonTokenHandler3 = <>4__this;
						fP3 = (ExprUtility.Multiply((-1691519837), (0)));
						if (TraceRt.On)
						{
							fP2 = fP3;
							gS_SkillRandRemoveCommonTokenHandler2 = gS_SkillRandRemoveCommonTokenHandler3;
							num = 2;
							continue;
						}
						goto IL_041d;
					case 11:
						unit = ((Node)(flowNode)).GraphAgent<Unit>();
						goto IL_02a7;
					case 10:
						if (list.Count <= 0)
						{
							goto IL_01b4;
						}
						num = 4;
						continue;
					case 0:
						list = ((IEnumerable<CToken>)(((IEnumerable<CToken>)(enumerable2)).Where((Func<CToken, bool>)(func2)))).ToList();
						num3 += 1;
						goto IL_0278;
					case 6:
						gS_SkillRandRemoveCommonTokenHandler4 = gS_SkillRandRemoveCommonTokenHandler;
						fP4 = __TraceHelpers.W_FP((fP), (497230528));
						goto IL_043d;
					case 8:
						if (num3 < num2)
						{
							num = 10;
							continue;
						}
						goto IL_01b4;
					case 2:
						gS_SkillRandRemoveCommonTokenHandler3 = gS_SkillRandRemoveCommonTokenHandler2;
						fP3 = __TraceHelpers.W_FP((fP2), (157453873));
						goto IL_041d;
					case 4:
					{
						List<CToken> list2 = list;
						TSRandom tSRandom = ((EngineRuntime)(((Graph)(((Node)(flowNode)).rootGraph)).engine)).random;
						int count = list.Count;
						TraceRt.Rand((248170669));
						ETokenType eTokenType = ((CToken)(list2[((TSRandom)(tSRandom)).Choose((count))])).Type;
						gS_SkillRandRemoveCommonTokenHandler4 = <>4__this;
						fP4 = (<>4__this.finalModifyNum) + ((((BuffViewComponent)(obj2.bvComp)).ModifyToken((ETokenType)((int)eTokenType), (-1), (PassiveSkillInstance)(ownerSkill))));
						if (TraceRt.On)
						{
							fP = fP4;
							gS_SkillRandRemoveCommonTokenHandler = gS_SkillRandRemoveCommonTokenHandler4;
							num = 6;
							continue;
						}
						goto IL_043d;
					}
					case 1:
						Log.Error((string)("buff graph is null"));
						goto IL_01b4;
					case 3:
						((FlowOutput)(flowNode.outFlow)).Call((f));
						return;
					case 14:
						buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
						num = ((buffGraph == null) ? 1 : 16);
						continue;
					case 7:
						enumerable = enumerable2;
						func = (obj2.<>9__3 = obj2.<RegisterPorts>b__3);
						goto IL_045d;
					case 17:
						gS_SkillRandRemoveCommonTokenHandler2.finalModifyNum = fP2;
						num2 = (int)(long)(((ValueInput<FP>)(flowNode.removeCount)).value);
						list = ((IEnumerable<CToken>)(((IEnumerable<CToken>)(((ETokenFlag)(ExprUtility.Add((2018297415), (-2018297411)))).GetTokenList())).Where((Func<CToken, bool>)(new Func<CToken, bool>(obj2.<RegisterPorts>b__2))))).ToList();
						num3 = 0;
						goto IL_0278;
					case 13:
						gS_SkillRandRemoveCommonTokenHandler.finalModifyNum = fP;
						enumerable = ((ETokenFlag)(ExprUtility.Add((2018297415), (-2018297411)))).GetTokenList();
						func = obj2.<>9__3;
						if (func == null)
						{
							func2 = func;
							enumerable2 = enumerable;
							num = 7;
							continue;
						}
						goto IL_045d;
					case 15:
						obj = ((ValueInput<object>)(flowNode.removeTarget)).value;
						num = ((obj != null) ? 5 : 11);
						continue;
					case 5:
						unit = obj as Unit;
						goto IL_02a7;
					case 12:
						{
							((FlowOutput)(flowNode.outFlow)).Call((f));
							return;
						}
						IL_0278:
						num = 8;
						continue;
						IL_01b4:
						num = 12;
						continue;
						IL_045d:
						func2 = func;
						enumerable2 = enumerable;
						num = 0;
						continue;
						IL_041d:
						fP2 = fP3;
						gS_SkillRandRemoveCommonTokenHandler2 = gS_SkillRandRemoveCommonTokenHandler3;
						num = 17;
						continue;
						IL_02a7:
						num = ((unit != null) ? 14 : 3);
						continue;
						IL_043d:
						fP = fP4;
						gS_SkillRandRemoveCommonTokenHandler = gS_SkillRandRemoveCommonTokenHandler4;
						num = 13;
						continue;
					}
					break;
				}
				TraceRt.E0((278132880));
				goto IL_02fd;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_1
		{
			public BuffViewComponent bvComp;

			public Func<CToken, bool> <>9__3;

			internal bool <RegisterPorts>b__2(CToken x)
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
					return ((BuffViewComponent)(bvComp)).GetTokenNum((ETokenType)((int)((CToken)(x)).Type), (ETokenPartType)(0)) > ExprUtility.Multiply((-1691519837), (0));
				}
				TraceRt.E0((312448588));
				goto IL_0029;
			}

			internal bool <RegisterPorts>b__3(CToken x)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_002f;
				IL_002f:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ((BuffViewComponent)(bvComp)).GetTokenNum((ETokenType)((int)((CToken)(x)).Type), (ETokenPartType)(ExprUtility.Multiply((-1691519837), (0)))) > 0;
				}
				TraceRt.E0((353315738));
				goto IL_002f;
			}
		}

		private FP finalModifyNum;

		public override void RegisterPorts(GS_SkillRandRemoveCommonToken flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_008b;
			IL_008b:
			num = 0;
			goto IL_000b;
			IL_000b:
			GS_SkillRandRemoveCommonToken gS_SkillRandRemoveCommonToken4 = default;
			ValueInput<object> valueInput2 = default;
			<>c__DisplayClass1_0 obj = default;
			ValueInput<FP> valueInput3 = default;
			GS_SkillRandRemoveCommonToken gS_SkillRandRemoveCommonToken5 = default;
			GS_SkillRandRemoveCommonToken gS_SkillRandRemoveCommonToken7 = default;
			ValueOutput<FP> valueOutput2 = default;
			FlowOutput flowOutput = default;
			GS_SkillRandRemoveCommonToken gS_SkillRandRemoveCommonToken = default;
			while (true)
			{
				GS_SkillRandRemoveCommonToken gS_SkillRandRemoveCommonToken8;
				ValueInput<FP> valueInput4;
				GS_SkillRandRemoveCommonToken gS_SkillRandRemoveCommonToken3;
				ValueInput<object> valueInput;
				GS_SkillRandRemoveCommonToken gS_SkillRandRemoveCommonToken6;
				ValueOutput<FP> valueOutput;
				GS_SkillRandRemoveCommonToken gS_SkillRandRemoveCommonToken2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 8:
					gS_SkillRandRemoveCommonToken4.removeTarget = valueInput2;
					gS_SkillRandRemoveCommonToken8 = obj.flowNode;
					valueInput4 = ((FlowNode)(obj.flowNode)).AddValueInput<FP>((string)("移除数量"), (string)("移除数量"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput4;
						gS_SkillRandRemoveCommonToken5 = gS_SkillRandRemoveCommonToken8;
						num = 2;
						continue;
					}
					goto IL_0201;
				case 7:
					gS_SkillRandRemoveCommonToken3 = gS_SkillRandRemoveCommonToken4;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (290868055));
					goto IL_01e5;
				case 6:
					gS_SkillRandRemoveCommonToken6 = gS_SkillRandRemoveCommonToken7;
					valueOutput = valueOutput2;
					TraceRt.WO((valueOutput), (ExprUtility.Multiply((1423145171), (1863963795))));
					goto IL_021f;
				case 2:
					gS_SkillRandRemoveCommonToken8 = gS_SkillRandRemoveCommonToken5;
					valueInput4 = valueInput3;
					TraceRt.WO((valueInput4), (264608252));
					goto IL_0201;
				case 5:
					gS_SkillRandRemoveCommonToken7.finalModifyCount = valueOutput2;
					gS_SkillRandRemoveCommonToken2 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_SkillRandRemoveCommonToken = gS_SkillRandRemoveCommonToken2;
						num = 3;
						continue;
					}
					goto IL_023d;
				case 1:
					gS_SkillRandRemoveCommonToken5.removeCount = valueInput3;
					gS_SkillRandRemoveCommonToken6 = obj.flowNode;
					valueOutput = ((FlowNode)(obj.flowNode)).AddValueOutput((string)("最终修改数量"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__0)), (string)(""));
					if (TraceRt.On)
					{
						valueOutput2 = valueOutput;
						gS_SkillRandRemoveCommonToken7 = gS_SkillRandRemoveCommonToken6;
						num = 6;
						continue;
					}
					goto IL_021f;
				case 0:
					obj = new <>c__DisplayClass1_0();
					obj.<>4__this = this;
					obj.flowNode = flowNode;
					gS_SkillRandRemoveCommonToken3 = obj.flowNode;
					valueInput = ((FlowNode)(obj.flowNode)).AddValueInput<object>((string)("移除目标"), (string)("移除目标"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_SkillRandRemoveCommonToken4 = gS_SkillRandRemoveCommonToken3;
						num = 7;
						continue;
					}
					goto IL_01e5;
				case 3:
					gS_SkillRandRemoveCommonToken2 = gS_SkillRandRemoveCommonToken;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (256098049));
					goto IL_023d;
				case 9:
					{
						gS_SkillRandRemoveCommonToken.outFlow = flowOutput;
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
						return;
					}
					IL_01e5:
					valueInput2 = valueInput;
					gS_SkillRandRemoveCommonToken4 = gS_SkillRandRemoveCommonToken3;
					num = 8;
					continue;
					IL_0201:
					valueInput3 = valueInput4;
					gS_SkillRandRemoveCommonToken5 = gS_SkillRandRemoveCommonToken8;
					num = 1;
					continue;
					IL_023d:
					flowOutput = flowOutput2;
					gS_SkillRandRemoveCommonToken = gS_SkillRandRemoveCommonToken2;
					num = 9;
					continue;
					IL_021f:
					valueOutput2 = valueOutput;
					gS_SkillRandRemoveCommonToken7 = gS_SkillRandRemoveCommonToken6;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((135010572));
			goto IL_008b;
		}
	}
}
