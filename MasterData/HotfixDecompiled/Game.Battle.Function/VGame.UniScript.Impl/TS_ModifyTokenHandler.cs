namespace VGame.UniScript.Impl
{
	public class TS_ModifyTokenHandler : AFlowNodeHandler<TS_ModifyToken>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CToken, ETokenType> <>9__0_4;

			internal ETokenType <RegisterPorts>b__0_4(CToken t)
			{
				return ((CToken)(t)).Type;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_ModifyToken flowNode;

			internal int <RegisterPorts>b__0()
			{
				return flowNode.finalModifyNum;
			}

			internal unsafe void <RegisterPorts>b__1(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 5;
					goto IL_000c;
				}
				goto IL_0394;
				IL_0394:
				num = 17;
				goto IL_000c;
				IL_000c:
				TS_ModifyToken tS_ModifyToken3 = default;
				TS_ModifyToken tS_ModifyToken7 = default;
				int num10 = default;
				<>c__DisplayClass0_1 obj = default;
				Func<CToken, bool> func3 = default;
				IEnumerable<CToken> enumerable2 = default;
				List<CToken> list2 = default;
				int num3 = default;
				PassiveSkillInstance ownerSkill = default;
				int num8 = default;
				int num7 = default;
				VGame.Battle.Model.BuffGraph buffGraph = default;
				int num5 = default;
				TS_ModifyToken tS_ModifyToken4 = default;
				List<CToken> list = default;
				Func<CToken, ETokenType> func = default;
				object obj2 = default;
				TS_ModifyToken tS_ModifyToken2 = default;
				int num4 = default;
				TS_ModifyToken tS_ModifyToken9 = default;
				int num12 = default;
				while (true)
				{
					object obj3;
					IEnumerable<CToken> enumerable;
					Func<CToken, bool> func2;
					TS_ModifyToken tS_ModifyToken6;
					int num9;
					TS_ModifyToken tS_ModifyToken5;
					int num6;
					List<CToken> list4;
					Func<CToken, ETokenType> func4;
					switch (num)
					{
					case 7:
						obj3 = ((Node)(tS_ModifyToken3)).rootGraph;
						goto IL_0400;
					case 17:
						tS_ModifyToken3 = ((Flow*)((nint)(&f)))->node as TS_ModifyToken;
						if (tS_ModifyToken3 != null)
						{
							num = 7;
							continue;
						}
						obj3 = null;
						goto IL_0400;
					case 4:
						tS_ModifyToken7.finalModifyNum = num10;
						enumerable = ((ETokenFlag)((int)((ValueInput<ETokenFlag>)(tS_ModifyToken3.flag)).value)).GetTokenList();
						func2 = obj.<>9__3;
						if (func2 == null)
						{
							func3 = func2;
							enumerable2 = enumerable;
							num = 10;
							continue;
						}
						goto IL_045e;
					case 16:
					{
						List<CToken> list3 = list2;
						TSRandom tSRandom = ((EngineRuntime)(((Graph)(((Node)(tS_ModifyToken3)).rootGraph)).engine)).random;
						int count = list2.Count;
						TraceRt.Rand((140252405));
						ETokenType eTokenType = ((CToken)(list3[((TSRandom)(tSRandom)).Choose((count))])).Type;
						tS_ModifyToken6 = flowNode;
						num9 = tS_ModifyToken6.finalModifyNum + ((BuffViewComponent)(obj.bvCopm)).ModifyToken((ETokenType)((int)eTokenType), (num3), (PassiveSkillInstance)(ownerSkill));
						if (TraceRt.On)
						{
							num10 = num9;
							tS_ModifyToken7 = tS_ModifyToken6;
							num = 1;
							continue;
						}
						goto IL_043e;
					}
					case 6:
						num8 = ((ValueInput<int>)(flowNode.randNum)).value;
						num7 = 0;
						goto IL_02a1;
					case 14:
					{
						obj = new <>c__DisplayClass0_1();
						ownerSkill = buffGraph.buff.ownerSkill;
						Unit unit = ((ATargetScriptBase)(tS_ModifyToken3)).Owner<Unit>();
						obj.bvCopm = ((Entity)(unit)).GetComponent<BuffViewComponent>();
						num3 = ((ValueInput<int>)(tS_ModifyToken3.tokenNum)).value;
						tS_ModifyToken5 = flowNode;
						num6 = 0;
						if (TraceRt.On)
						{
							num5 = num6;
							tS_ModifyToken4 = tS_ModifyToken5;
							num = 9;
							continue;
						}
						goto IL_041e;
					}
					case 1:
						tS_ModifyToken6 = tS_ModifyToken7;
						num9 = TraceRt.WI((num10), (ExprUtility.Xor((1634319563), (1907530531))));
						goto IL_043e;
					case 9:
						tS_ModifyToken5 = tS_ModifyToken4;
						num6 = TraceRt.WI((num5), (ExprUtility.Xor((1731605727), (1979457635))));
						goto IL_041e;
					case 8:
						list4 = list;
						func4 = (<>c.<>9__0_4 = (CToken t) => ((CToken)(t)).Type);
						goto IL_047e;
					case 11:
						list4 = list2;
						func4 = <>c.<>9__0_4;
						if (func4 == null)
						{
							func = func4;
							list = list4;
							num = 8;
							continue;
						}
						goto IL_047e;
					case 18:
						if (list2.Count <= ExprUtility.Multiply((-1691519837), (0)))
						{
							goto IL_05e8;
						}
						num = 16;
						continue;
					case 13:
						tS_ModifyToken4.finalModifyNum = num5;
						if (flowNode.bMulti)
						{
							num = 2;
							continue;
						}
						num = 2;
						goto IL_057a;
					case 0:
						list2 = ((IEnumerable<CToken>)(((IEnumerable<CToken>)(enumerable2)).Where((Func<CToken, bool>)(func3)))).ToList();
						num7 = ExprUtility.Add((num7), (1));
						goto IL_02a1;
					case 2:
						list2 = ((IEnumerable<CToken>)(((IEnumerable<CToken>)(((ETokenFlag)((int)((ValueInput<ETokenFlag>)(tS_ModifyToken3.flag)).value)).GetTokenList())).Where((Func<CToken, bool>)(new Func<CToken, bool>(obj.<RegisterPorts>b__2))))).ToList();
						num = (flowNode.bRand ? 6 : 11);
						continue;
					case 15:
						if (num7 < num8)
						{
							num = 18;
							continue;
						}
						goto IL_05e8;
					case 3:
						buffGraph = obj2 as VGame.Battle.Model.BuffGraph;
						if (buffGraph != null)
						{
							num = 14;
							continue;
						}
						num = 4;
						goto IL_057a;
					case 10:
						enumerable = enumerable2;
						func2 = (obj.<>9__3 = obj.<RegisterPorts>b__3);
						goto IL_045e;
					case 12:
						{
							using (IEnumerator<ETokenType> enumerator = ((IEnumerable<CToken>)(list)).Select((Func<CToken, ETokenType>)(func)).GetEnumerator())
							{
								while (true)
								{
									IL_0532:
									num = 1;
									while (true)
									{
										TS_ModifyToken tS_ModifyToken;
										int num2;
										switch (num)
										{
										case 0:
											tS_ModifyToken = tS_ModifyToken2;
											num2 = TraceRt.WI((num4), (406332461));
											break;
										case 1:
											if (!enumerator.MoveNext())
											{
												goto end_IL_04ac;
											}
											num = 2;
											continue;
										case 3:
											goto IL_04e5;
										default:
										{
											ETokenType current = enumerator.Current;
											tS_ModifyToken = flowNode;
											num2 = tS_ModifyToken.finalModifyNum + ((BuffViewComponent)(obj.bvCopm)).ModifyToken((ETokenType)((int)current), (num3), (PassiveSkillInstance)(ownerSkill));
											if (TraceRt.On)
											{
												num4 = num2;
												tS_ModifyToken2 = tS_ModifyToken;
												num = 0;
												continue;
											}
											break;
										}
										}
										num4 = num2;
										tS_ModifyToken2 = tS_ModifyToken;
										num = 3;
										continue;
										IL_04e5:
										tS_ModifyToken2.finalModifyNum = num4;
										goto IL_0532;
										continue;
										end_IL_04ac:
										break;
									}
									break;
								}
							}
							goto IL_05e8;
						}
						IL_041e:
						num5 = num6;
						tS_ModifyToken4 = tS_ModifyToken5;
						num = 13;
						continue;
						IL_02a1:
						num = 15;
						continue;
						IL_043e:
						num10 = num9;
						tS_ModifyToken7 = tS_ModifyToken6;
						num = 4;
						continue;
						IL_05e8:
						if (tS_ModifyToken3 != null)
						{
							num = 1;
							goto IL_057a;
						}
						return;
						IL_0400:
						obj2 = obj3;
						num = 3;
						continue;
						IL_057a:
						while (true)
						{
							TS_ModifyToken tS_ModifyToken8;
							int num11;
							switch (num)
							{
							case 0:
								tS_ModifyToken8 = tS_ModifyToken9;
								num11 = TraceRt.WI((num12), (156924139));
								goto IL_0658;
							case 1:
								((FlowOutput)(tS_ModifyToken3.Out)).Call((f));
								return;
							case 3:
								tS_ModifyToken9.finalModifyNum = num12;
								break;
							case 4:
								Log.Error((string)("buff graph is null"));
								break;
							default:
								{
									tS_ModifyToken8 = flowNode;
									num11 = tS_ModifyToken8.finalModifyNum + ((BuffViewComponent)(obj.bvCopm)).ModifyToken((ETokenType)((int)((ValueInput<ETokenType>)(flowNode.type)).value), (num3), (PassiveSkillInstance)(ownerSkill));
									if (TraceRt.On)
									{
										num12 = num11;
										tS_ModifyToken9 = tS_ModifyToken8;
										num = 0;
										continue;
									}
									goto IL_0658;
								}
								IL_0658:
								num12 = num11;
								tS_ModifyToken9 = tS_ModifyToken8;
								num = 3;
								continue;
							}
							break;
						}
						goto IL_05e8;
						IL_045e:
						func3 = func2;
						enumerable2 = enumerable;
						num = 0;
						continue;
						IL_047e:
						func = func4;
						list = list4;
						num = 12;
						continue;
					}
					break;
				}
				TraceRt.E0((60775737));
				goto IL_0394;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_1
		{
			public BuffViewComponent bvCopm;

			public Func<CToken, bool> <>9__3;

			internal bool <RegisterPorts>b__2(CToken x)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ((BuffViewComponent)(bvCopm)).GetTokenNum((ETokenType)((int)((CToken)(x)).Type), (ETokenPartType)(ExprUtility.Multiply((-1691519837), (0)))) > 0;
				}
				TraceRt.E0((385725044));
				goto IL_0020;
			}

			internal bool <RegisterPorts>b__3(CToken x)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0049;
				IL_0049:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((BuffViewComponent)(bvCopm)).GetTokenNum((ETokenType)((int)((CToken)(x)).Type), (ETokenPartType)(0)) > 0;
				}
				TraceRt.E0((ExprUtility.Multiply((-406142033), (1530928331))));
				goto IL_0049;
			}
		}

		public override void RegisterPorts(TS_ModifyToken flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 17;
				goto IL_000b;
			}
			goto IL_024a;
			IL_024a:
			num = 11;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass0_0 obj = default;
			ValueInput<int> valueInput = default;
			TS_ModifyToken tS_ModifyToken2 = default;
			TS_ModifyToken tS_ModifyToken4 = default;
			ValueOutput<int> valueOutput2 = default;
			FlowOutput flowOutput = default;
			TS_ModifyToken tS_ModifyToken = default;
			TS_ModifyToken tS_ModifyToken8 = default;
			ValueInput<int> valueInput5 = default;
			TS_ModifyToken tS_ModifyToken7 = default;
			ValueInput<ETokenFlag> valueInput4 = default;
			TS_ModifyToken tS_ModifyToken11 = default;
			ValueInput<ETokenType> valueInput7 = default;
			while (true)
			{
				TS_ModifyToken tS_ModifyToken5;
				ValueInput<int> valueInput2;
				TS_ModifyToken tS_ModifyToken9;
				FlowOutput flowOutput2;
				TS_ModifyToken tS_ModifyToken3;
				ValueOutput<int> valueOutput;
				TS_ModifyToken tS_ModifyToken12;
				ValueInput<int> valueInput8;
				TS_ModifyToken tS_ModifyToken10;
				ValueInput<ETokenType> valueInput6;
				TS_ModifyToken tS_ModifyToken6;
				ValueInput<ETokenFlag> valueInput3;
				switch (num)
				{
				case 14:
					tS_ModifyToken5 = obj.flowNode;
					valueInput2 = ((ValueInput<int>)(((FlowNode)(obj.flowNode)).AddValueInput<int>((string)("Token修改数量"), (string)("")))).SetDefaultAndSerializedValue((1));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						tS_ModifyToken2 = tS_ModifyToken5;
						num = 7;
						continue;
					}
					goto IL_0391;
				case 1:
					tS_ModifyToken4.finalModify = valueOutput2;
					tS_ModifyToken9 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_ModifyToken = tS_ModifyToken9;
						num = 15;
						continue;
					}
					goto IL_03cd;
				case 5:
					tS_ModifyToken8.randNum = valueInput5;
					goto IL_020e;
				case 2:
					tS_ModifyToken7.flag = valueInput4;
					if (obj.flowNode.bRand)
					{
						num = 12;
						continue;
					}
					goto IL_020e;
				case 6:
					tS_ModifyToken11.type = valueInput7;
					goto IL_020e;
				case 0:
					tS_ModifyToken3 = tS_ModifyToken4;
					valueOutput = valueOutput2;
					TraceRt.WO((valueOutput), (352722126));
					goto IL_03af;
				case 3:
					tS_ModifyToken12 = tS_ModifyToken8;
					valueInput8 = valueInput5;
					TraceRt.WO((valueInput8), (330135813));
					goto IL_0355;
				case 4:
					tS_ModifyToken10 = tS_ModifyToken11;
					valueInput6 = valueInput7;
					TraceRt.WO((valueInput6), (308706934));
					goto IL_0373;
				case 8:
					tS_ModifyToken6 = tS_ModifyToken7;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (257016308));
					goto IL_0339;
				case 12:
					tS_ModifyToken12 = obj.flowNode;
					valueInput8 = ((ValueInput<int>)(((FlowNode)(obj.flowNode)).AddValueInput<int>((string)("随机选择数量"), (string)("")))).SetDefaultAndSerializedValue((1));
					if (TraceRt.On)
					{
						valueInput5 = valueInput8;
						tS_ModifyToken8 = tS_ModifyToken12;
						num = 3;
						continue;
					}
					goto IL_0355;
				case 9:
					tS_ModifyToken10 = obj.flowNode;
					valueInput6 = ((FlowNode)(obj.flowNode)).AddValueInput<ETokenType>((string)("Token类型"), (string)(""));
					if (TraceRt.On)
					{
						valueInput7 = valueInput6;
						tS_ModifyToken11 = tS_ModifyToken10;
						num = 4;
						continue;
					}
					goto IL_0373;
				case 11:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					num = ((!obj.flowNode.bMulti) ? 9 : 10);
					continue;
				case 7:
					tS_ModifyToken5 = tS_ModifyToken2;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (138848228));
					goto IL_0391;
				case 15:
					tS_ModifyToken9 = tS_ModifyToken;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (235546307));
					goto IL_03cd;
				case 10:
					tS_ModifyToken6 = obj.flowNode;
					valueInput3 = ((ValueInput<ETokenFlag>)(((FlowNode)(obj.flowNode)).AddValueInput<ETokenFlag>((string)("Token类型"), (string)("")))).SetDefaultAndSerializedValue((ETokenFlag)(ExprUtility.Add((2018297415), (-2018297411))));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						tS_ModifyToken7 = tS_ModifyToken6;
						num = 8;
						continue;
					}
					goto IL_0339;
				case 13:
					tS_ModifyToken2.tokenNum = valueInput;
					tS_ModifyToken3 = obj.flowNode;
					valueOutput = ((FlowNode)(obj.flowNode)).AddValueOutput((string)("最终修改数量"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__0)), (string)(""));
					if (TraceRt.On)
					{
						valueOutput2 = valueOutput;
						tS_ModifyToken4 = tS_ModifyToken3;
						num = 0;
						continue;
					}
					goto IL_03af;
				case 16:
					{
						tS_ModifyToken.Out = flowOutput;
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
						return;
					}
					IL_020e:
					num = 14;
					continue;
					IL_0391:
					valueInput = valueInput2;
					tS_ModifyToken2 = tS_ModifyToken5;
					num = 13;
					continue;
					IL_03cd:
					flowOutput = flowOutput2;
					tS_ModifyToken = tS_ModifyToken9;
					num = 16;
					continue;
					IL_0339:
					valueInput4 = valueInput3;
					tS_ModifyToken7 = tS_ModifyToken6;
					num = 2;
					continue;
					IL_0373:
					valueInput7 = valueInput6;
					tS_ModifyToken11 = tS_ModifyToken10;
					num = 6;
					continue;
					IL_0355:
					valueInput5 = valueInput8;
					tS_ModifyToken8 = tS_ModifyToken12;
					num = 5;
					continue;
					IL_03af:
					valueOutput2 = valueOutput;
					tS_ModifyToken4 = tS_ModifyToken3;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((77044786));
			goto IL_024a;
		}
	}
}
