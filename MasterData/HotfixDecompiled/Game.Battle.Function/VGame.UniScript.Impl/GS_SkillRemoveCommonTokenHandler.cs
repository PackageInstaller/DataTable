namespace VGame.UniScript.Impl
{
	public class GS_SkillRemoveCommonTokenHandler : AFlowNodeHandler<GS_SkillRemoveCommonToken>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CToken, ETokenType> <>9__1_3;

			internal ETokenType <RegisterPorts>b__1_3(CToken t)
			{
				return ((CToken)(t)).Type;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public GS_SkillRemoveCommonTokenHandler <>4__this;

			public GS_SkillRemoveCommonToken flowNode;

			internal FP <RegisterPorts>b__0()
			{
				return (<>4__this.finalModifyNum) * ((-1));
			}

			internal void <RegisterPorts>b__1(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 5;
					goto IL_000c;
				}
				goto IL_01fb;
				IL_01fb:
				num = 7;
				goto IL_000c;
				IL_000c:
				GS_SkillRemoveCommonTokenHandler gS_SkillRemoveCommonTokenHandler4 = default;
				FP fP4 = default;
				<>c__DisplayClass1_1 obj = default;
				Func<CToken, ETokenType> func = default;
				List<CToken> list = default;
				Unit unit = default;
				object obj2 = default;
				VGame.Battle.Model.BuffGraph buffGraph = default;
				PassiveSkillInstance ownerSkill = default;
				FP fP2 = default;
				GS_SkillRemoveCommonTokenHandler gS_SkillRemoveCommonTokenHandler2 = default;
				while (true)
				{
					List<CToken> list2;
					Func<CToken, ETokenType> func2;
					GS_SkillRemoveCommonTokenHandler gS_SkillRemoveCommonTokenHandler3;
					FP fP3;
					switch (num)
					{
					case 8:
						gS_SkillRemoveCommonTokenHandler4.finalModifyNum = fP4;
						list2 = ((IEnumerable<CToken>)(((IEnumerable<CToken>)(((ETokenFlag)(8)).GetTokenList())).Where((Func<CToken, bool>)(new Func<CToken, bool>(obj.<RegisterPorts>b__2))))).ToList();
						func2 = <>c.<>9__1_3;
						if (func2 == null)
						{
							func = func2;
							list = list2;
							num = 1;
							continue;
						}
						goto IL_0237;
					case 6:
						unit = obj2 as Unit;
						goto IL_01ae;
					case 4:
						((FlowOutput)(flowNode.outFlow)).Call((f));
						return;
					case 7:
						obj2 = ((ValueInput<object>)(flowNode.removeTarget)).value;
						num = ((obj2 == null) ? 10 : 6);
						continue;
					case 9:
						gS_SkillRemoveCommonTokenHandler3 = gS_SkillRemoveCommonTokenHandler4;
						fP3 = __TraceHelpers.W_FP((fP4), (230736886));
						goto IL_0217;
					case 3:
						buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
						if (buffGraph != null)
						{
							num = 0;
							continue;
						}
						num = 1;
						goto IL_034c;
					case 0:
						obj = new <>c__DisplayClass1_1();
						ownerSkill = buffGraph.buff.ownerSkill;
						obj.bvComp = ((Entity)(unit)).GetComponent<BuffViewComponent>();
						gS_SkillRemoveCommonTokenHandler3 = <>4__this;
						fP3 = (0);
						if (TraceRt.On)
						{
							fP4 = fP3;
							gS_SkillRemoveCommonTokenHandler4 = gS_SkillRemoveCommonTokenHandler3;
							num = 9;
							continue;
						}
						goto IL_0217;
					case 10:
						unit = ((Node)(flowNode)).GraphAgent<Unit>();
						goto IL_01ae;
					case 1:
						list2 = list;
						func2 = (<>c.<>9__1_3 = (CToken t) => ((CToken)(t)).Type);
						goto IL_0237;
					case 2:
						{
							using (IEnumerator<ETokenType> enumerator = ((IEnumerable<CToken>)(list)).Select((Func<CToken, ETokenType>)(func)).GetEnumerator())
							{
								while (true)
								{
									IL_0307:
									num = 1;
									while (true)
									{
										GS_SkillRemoveCommonTokenHandler gS_SkillRemoveCommonTokenHandler;
										FP fP;
										switch (num)
										{
										case 3:
											goto IL_027e;
										case 1:
											if (enumerator.MoveNext())
											{
												num = 2;
												continue;
											}
											goto end_IL_0265;
										default:
										{
											ETokenType current = enumerator.Current;
											gS_SkillRemoveCommonTokenHandler = <>4__this;
											fP = (<>4__this.finalModifyNum) + ((((BuffViewComponent)(obj.bvComp)).ModifyToken((ETokenType)((int)current), (-9999), (PassiveSkillInstance)(ownerSkill))));
											if (TraceRt.On)
											{
												fP2 = fP;
												gS_SkillRemoveCommonTokenHandler2 = gS_SkillRemoveCommonTokenHandler;
												num = 0;
												continue;
											}
											break;
										}
										case 0:
											gS_SkillRemoveCommonTokenHandler = gS_SkillRemoveCommonTokenHandler2;
											fP = __TraceHelpers.W_FP((fP2), (485285657));
											break;
										}
										fP2 = fP;
										gS_SkillRemoveCommonTokenHandler2 = gS_SkillRemoveCommonTokenHandler;
										num = 3;
										continue;
										IL_027e:
										gS_SkillRemoveCommonTokenHandler2.finalModifyNum = fP2;
										goto IL_0307;
										continue;
										end_IL_0265:
										break;
									}
									break;
								}
							}
							goto IL_0377;
						}
						IL_0237:
						func = func2;
						list = list2;
						num = 2;
						continue;
						IL_034c:
						switch (num)
						{
						case 0:
							((FlowOutput)(flowNode.outFlow)).Call((f));
							return;
						}
						Log.Error((string)("buff graph is null"));
						goto IL_0377;
						IL_01ae:
						num = ((unit != null) ? 3 : 4);
						continue;
						IL_0377:
						num = 0;
						goto IL_034c;
						IL_0217:
						fP4 = fP3;
						gS_SkillRemoveCommonTokenHandler4 = gS_SkillRemoveCommonTokenHandler3;
						num = 8;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Add((645643719), (-556158275))));
				goto IL_01fb;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_1
		{
			public BuffViewComponent bvComp;

			internal bool <RegisterPorts>b__2(CToken x)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_002f;
				IL_002f:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((BuffViewComponent)(bvComp)).GetTokenNum((ETokenType)((int)((CToken)(x)).Type), (ETokenPartType)(ExprUtility.Multiply((-1691519837), (0)))) > ExprUtility.Multiply((-1691519837), (0));
				}
				TraceRt.E0((534516358));
				goto IL_002f;
			}
		}

		private FP finalModifyNum;

		public override void RegisterPorts(GS_SkillRemoveCommonToken flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0063;
			IL_0063:
			num = 2;
			goto IL_000b;
			IL_000b:
			GS_SkillRemoveCommonToken gS_SkillRemoveCommonToken2 = default;
			ValueOutput<FP> valueOutput = default;
			<>c__DisplayClass1_0 obj = default;
			ValueInput<object> valueInput = default;
			GS_SkillRemoveCommonToken gS_SkillRemoveCommonToken4 = default;
			GS_SkillRemoveCommonToken gS_SkillRemoveCommonToken = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				GS_SkillRemoveCommonToken gS_SkillRemoveCommonToken6;
				ValueOutput<FP> valueOutput2;
				GS_SkillRemoveCommonToken gS_SkillRemoveCommonToken5;
				ValueInput<object> valueInput2;
				GS_SkillRemoveCommonToken gS_SkillRemoveCommonToken3;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 0:
					gS_SkillRemoveCommonToken6 = gS_SkillRemoveCommonToken2;
					valueOutput2 = valueOutput;
					TraceRt.WO((valueOutput2), (172695414));
					goto IL_01a8;
				case 2:
					obj = new <>c__DisplayClass1_0();
					obj.<>4__this = this;
					obj.flowNode = flowNode;
					gS_SkillRemoveCommonToken5 = obj.flowNode;
					valueInput2 = ((FlowNode)(obj.flowNode)).AddValueInput<object>((string)("移除目标"), (string)("移除目标"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_SkillRemoveCommonToken4 = gS_SkillRemoveCommonToken5;
						num = 5;
						continue;
					}
					goto IL_018c;
				case 5:
					gS_SkillRemoveCommonToken5 = gS_SkillRemoveCommonToken4;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (442814033));
					goto IL_018c;
				case 3:
					gS_SkillRemoveCommonToken4.removeTarget = valueInput;
					gS_SkillRemoveCommonToken6 = obj.flowNode;
					valueOutput2 = ((FlowNode)(obj.flowNode)).AddValueOutput((string)("总共移除数量"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__0)), (string)(""));
					if (TraceRt.On)
					{
						valueOutput = valueOutput2;
						gS_SkillRemoveCommonToken2 = gS_SkillRemoveCommonToken6;
						num = 0;
						continue;
					}
					goto IL_01a8;
				case 1:
					gS_SkillRemoveCommonToken3 = gS_SkillRemoveCommonToken;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (ExprUtility.Xor((679170735), (605782915))));
					goto IL_01c6;
				case 6:
					gS_SkillRemoveCommonToken2.totalRemovedCount = valueOutput;
					gS_SkillRemoveCommonToken3 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_SkillRemoveCommonToken = gS_SkillRemoveCommonToken3;
						num = 1;
						continue;
					}
					goto IL_01c6;
				case 7:
					{
						gS_SkillRemoveCommonToken.outFlow = flowOutput;
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
						return;
					}
					IL_018c:
					valueInput = valueInput2;
					gS_SkillRemoveCommonToken4 = gS_SkillRemoveCommonToken5;
					num = 3;
					continue;
					IL_01c6:
					flowOutput = flowOutput2;
					gS_SkillRemoveCommonToken = gS_SkillRemoveCommonToken3;
					num = 7;
					continue;
					IL_01a8:
					valueOutput = valueOutput2;
					gS_SkillRemoveCommonToken2 = gS_SkillRemoveCommonToken6;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((273676234));
			goto IL_0063;
		}
	}
}
