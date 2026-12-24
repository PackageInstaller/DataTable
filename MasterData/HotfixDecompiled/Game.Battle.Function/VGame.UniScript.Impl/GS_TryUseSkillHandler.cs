namespace VGame.UniScript.Impl
{
	public class GS_TryUseSkillHandler : AsyncNodeHandler<GS_TryUseSkill>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Invoke>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GS_TryUseSkill self;

			public Flow f;

			public AsyncNode.Flag cancel;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2;
					if (num == 0)
					{
						num2 = 2;
						goto IL_02d8;
					}
					num2 = 8;
					int num3 = default;
					SkillGraph skillGraph2 = default;
					GS_TryUseSkill gS_TryUseSkill2 = default;
					while (true)
					{
						GS_TryUseSkill gS_TryUseSkill;
						SkillGraph skillGraph;
						switch (num2)
						{
						case 7:
						{
							Unit unit = ((Node)(self)).GraphAgent<Unit>();
							((FlowOutput)(self._successEnter)).Call((f));
							gS_TryUseSkill = self;
							skillGraph = ((SkillComponent)(((Entity)(unit)).GetComponent<SkillComponent>())).AddSkillInfo((num3));
							if (TraceRt.On)
							{
								skillGraph2 = skillGraph;
								gS_TryUseSkill2 = gS_TryUseSkill;
								num2 = 0;
								continue;
							}
							goto IL_01dd;
						}
						case 4:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto end_IL_0030;
						case 1:
							flag = (byte)(0) != 0;
							goto end_IL_0030;
						default:
							num3 = ((ValueInput<int>)(self.SkillId)).value;
							num2 = ((num3 == 0) ? 5 : 7);
							continue;
						case 0:
							gS_TryUseSkill = gS_TryUseSkill2;
							skillGraph = skillGraph2;
							TraceRt.WO((skillGraph), (1400566615 ^ 0x408F1223));
							goto IL_01dd;
						case 6:
							gS_TryUseSkill2.skill = skillGraph2;
							num2 = ((self.skill != null) ? 2 : 4);
							continue;
						case 5:
							Log.Error((string)("SkillID == 0 缺少技能配置"));
							flag = (byte)(0) != 0;
							goto end_IL_0030;
						case 2:
							num2 = (((AsyncNode.Flag)(cancel)).Cancel ? 1 : 3);
							continue;
						case 3:
							{
								Dictionary<string, ValueInput>.Enumerator enumerator = self.VariableInput.GetEnumerator();
								try
								{
									while (true)
									{
										IL_026e:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 0:
												if (enumerator.MoveNext())
												{
													num2 = 1;
													continue;
												}
												goto end_IL_0208;
											}
											KeyValuePair<string, ValueInput> current = enumerator.Current;
											((SkillGraph)(self.skill)).AddVariable((string)(current.Key), (Type)(((Port)(current.Value)).type), (((ValueInput)(current.Value)).value));
											goto IL_026e;
											continue;
											end_IL_0208:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										default:
											if (num < 0)
											{
												goto IL_02be;
											}
											break;
										case 1:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_02be:
										num2 = 1;
									}
								}
								num2 = 3;
								break;
							}
							IL_01dd:
							skillGraph2 = skillGraph;
							gS_TryUseSkill2 = gS_TryUseSkill;
							num2 = 6;
							continue;
						}
						goto IL_02d8;
						continue;
						end_IL_0030:
						break;
					}
					goto end_IL_0024;
					IL_02d8:
					ETTask<bool> eTTask = default;
					bool flag2 = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<bool>)(((SkillGraph)(self.skill)).Start())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0420;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(GS_TryUseSkillHandler.<Invoke>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 1:
							flag = (byte)(0) != 0;
							break;
						case 0:
							flag2 = ((ETTask<bool>)(eTTask)).GetResult();
							if (((Node)(self)).graph != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_03fc;
						case 4:
							if (((Graph)(((Node)(self)).graph)).isRunning)
							{
								num2 = 6;
								continue;
							}
							goto IL_03fc;
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0420;
						case 6:
							{
								flag = flag2;
								break;
							}
							IL_0420:
							num2 = 0;
							continue;
							IL_03fc:
							num2 = 1;
							continue;
						}
						break;
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public override void RegisterPorts(GS_TryUseSkill self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_007e;
			IL_007e:
			num = 3;
			goto IL_000b;
			IL_000b:
			ValueInput<int> valueInput = default;
			GS_TryUseSkill gS_TryUseSkill = default;
			ValueInput valueInput4 = default;
			KeyValuePair<string, GS_TryUseSkill.STypeValue> current = default;
			ValueInput valueInput2 = default;
			object obj = default;
			Dictionary<string, ValueInput> dictionary = default;
			GS_TryUseSkill gS_TryUseSkill7 = default;
			FlowOutput flowOutput6 = default;
			FlowOutput flowOutput = default;
			GS_TryUseSkill gS_TryUseSkill2 = default;
			GS_TryUseSkill gS_TryUseSkill4 = default;
			FlowOutput flowOutput3 = default;
			while (true)
			{
				GS_TryUseSkill gS_TryUseSkill8;
				ValueInput<int> valueInput5;
				switch (num)
				{
				case 3:
					((AsyncNodeHandler<GS_TryUseSkill>)(this)).RegisterPorts((GS_TryUseSkill)(self));
					gS_TryUseSkill8 = self;
					valueInput5 = ((FlowNode)(self)).AddValueInput<int>((string)("SkillId:技能ID"), (string)("skill"));
					if (TraceRt.On)
					{
						valueInput = valueInput5;
						gS_TryUseSkill = gS_TryUseSkill8;
						num = 2;
						continue;
					}
					goto IL_009e;
				case 2:
					gS_TryUseSkill8 = gS_TryUseSkill;
					valueInput5 = valueInput;
					TraceRt.WO((valueInput5), (208184966));
					goto IL_009e;
				case 1:
					{
						gS_TryUseSkill.SkillId = valueInput;
						Dictionary<string, GS_TryUseSkill.STypeValue>.Enumerator enumerator = self.VariableDic.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01ca:
								num = 3;
								while (true)
								{
									Dictionary<string, ValueInput> dictionary2;
									object obj2;
									ValueInput valueInput3;
									switch (num)
									{
									case 5:
										valueInput4 = ((FlowNode)(self)).AddValueInput((string)(current.Key), (Type)(current.Value.T), (string)(""));
										if (current.Value.Value != null)
										{
											num = 6;
											continue;
										}
										goto IL_00f1;
									case 0:
										dictionary2 = self.VariableInput;
										obj2 = current.Key;
										valueInput3 = valueInput4;
										if (TraceRt.On)
										{
											valueInput2 = valueInput3;
											obj = obj2;
											dictionary = dictionary2;
											num = 2;
											continue;
										}
										goto IL_01fc;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00ca;
									case 6:
										((ValueInput)(valueInput4)).SetDefaultAndSerializedValue((current.Value.Value));
										goto IL_00f1;
									case 4:
										dictionary[(string)obj] = valueInput2;
										break;
									case 2:
										dictionary2 = dictionary;
										obj2 = obj;
										valueInput3 = valueInput2;
										TraceRt.WS((285324703));
										goto IL_01fc;
									default:
										{
											current = enumerator.Current;
											if (current.Value.T != null)
											{
												num = 5;
												continue;
											}
											break;
										}
										IL_01fc:
										valueInput2 = valueInput3;
										obj = obj2;
										dictionary = dictionary2;
										num = 4;
										continue;
										IL_00f1:
										num = 0;
										continue;
									}
									goto IL_01ca;
									continue;
									end_IL_00ca:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 2;
						while (true)
						{
							GS_TryUseSkill gS_TryUseSkill6;
							FlowOutput flowOutput5;
							GS_TryUseSkill gS_TryUseSkill5;
							FlowOutput flowOutput4;
							GS_TryUseSkill gS_TryUseSkill3;
							FlowOutput flowOutput2;
							switch (num)
							{
							case 5:
								gS_TryUseSkill6 = gS_TryUseSkill7;
								flowOutput5 = flowOutput6;
								TraceRt.WO((flowOutput5), (146436873));
								goto IL_0362;
							case 0:
								gS_TryUseSkill7._successComplete = flowOutput6;
								gS_TryUseSkill5 = self;
								flowOutput4 = ((FlowNode)(self)).AddFlowOutput((string)("Failed：释放失败后执行"), (string)("f"));
								if (TraceRt.On)
								{
									flowOutput = flowOutput4;
									gS_TryUseSkill2 = gS_TryUseSkill5;
									num = 4;
									break;
								}
								goto IL_0380;
							case 4:
								gS_TryUseSkill5 = gS_TryUseSkill2;
								flowOutput4 = flowOutput;
								TraceRt.WO((flowOutput4), (379462909));
								goto IL_0380;
							case 3:
								gS_TryUseSkill3 = gS_TryUseSkill4;
								flowOutput2 = flowOutput3;
								TraceRt.WO((flowOutput2), (502469784));
								goto IL_0344;
							case 1:
								gS_TryUseSkill4._successEnter = flowOutput3;
								gS_TryUseSkill6 = self;
								flowOutput5 = ((FlowNode)(self)).AddFlowOutput((string)("SuccessComplete：成功释放完后执行"), (string)("sc"));
								if (TraceRt.On)
								{
									flowOutput6 = flowOutput5;
									gS_TryUseSkill7 = gS_TryUseSkill6;
									num = 5;
									break;
								}
								goto IL_0362;
							default:
								gS_TryUseSkill3 = self;
								flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("SuccessEnter：成功释放时立刻执行"), (string)("se"));
								if (TraceRt.On)
								{
									flowOutput3 = flowOutput2;
									gS_TryUseSkill4 = gS_TryUseSkill3;
									num = 3;
									break;
								}
								goto IL_0344;
							case 6:
								{
									gS_TryUseSkill2._failed = flowOutput;
									return;
								}
								IL_0380:
								flowOutput = flowOutput4;
								gS_TryUseSkill2 = gS_TryUseSkill5;
								num = 6;
								break;
								IL_0344:
								flowOutput3 = flowOutput2;
								gS_TryUseSkill4 = gS_TryUseSkill3;
								num = 1;
								break;
								IL_0362:
								flowOutput6 = flowOutput5;
								gS_TryUseSkill7 = gS_TryUseSkill6;
								num = 0;
								break;
							}
						}
					}
					IL_009e:
					valueInput = valueInput5;
					gS_TryUseSkill = gS_TryUseSkill8;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((472759134));
			goto IL_007e;
		}

		[AsyncStateMachine(typeof(<Invoke>d__1))]
		protected unsafe override ETTask<bool> Invoke(GS_TryUseSkill self, Flow f, AsyncNode.Flag cancel)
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
			{
				<Invoke>d__1 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
				obj.self = self;
				obj.f = f;
				obj.cancel = cancel;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GS_TryUseSkillHandler.<Invoke>d__1*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((ExprUtility.Xor((-1650732658), (-1998173397))));
			goto IL_0049;
		}

		protected override void OnCancel(GS_TryUseSkill flowNode, Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_009a;
			IL_009a:
			num = 7;
			goto IL_000b;
			IL_000b:
			Dictionary<string, GS_TryUseSkill.STypeValue> dictionary = default;
			GS_TryUseSkill gS_TryUseSkill = default;
			object obj = default;
			SkillGraph skillGraph = default;
			while (true)
			{
				Dictionary<string, GS_TryUseSkill.STypeValue> dictionary2;
				GS_TryUseSkill gS_TryUseSkill2;
				object obj2;
				switch (num)
				{
				case 7:
					dictionary2 = flowNode.TempVariableDic;
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						num = 2;
						continue;
					}
					goto IL_0120;
				case 5:
					gS_TryUseSkill2 = gS_TryUseSkill;
					obj2 = obj;
					TraceRt.WO((obj2), (220585706));
					goto IL_0152;
				case 2:
					dictionary2 = dictionary;
					TraceRt.WS((387485263));
					goto IL_0120;
				case 0:
					gS_TryUseSkill2 = flowNode;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						gS_TryUseSkill = gS_TryUseSkill2;
						num = 5;
						continue;
					}
					goto IL_0152;
				case 4:
				{
					dictionary.Clear();
					SkillGraph skill = flowNode.skill;
					if (skill == null)
					{
						skillGraph = skill;
						num = 6;
					}
					else
					{
						skillGraph = skill;
						num = 3;
					}
					continue;
				}
				case 6:
					num = 0;
					continue;
				case 3:
					((Graph)(skillGraph)).Stop((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 6;
				case 1:
					{
						gS_TryUseSkill.skill = (SkillGraph)obj;
						((FlowOutput)(flowNode._failed)).Call((f));
						((AsyncNodeHandler<GS_TryUseSkill>)(this)).OnCancel((GS_TryUseSkill)(flowNode), (f));
						return;
					}
					IL_0152:
					obj = obj2;
					gS_TryUseSkill = gS_TryUseSkill2;
					num = 1;
					continue;
					IL_0120:
					dictionary = dictionary2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((0x6F556CD1 ^ 1653628559));
			goto IL_009a;
		}

		protected override void OnEnd(GS_TryUseSkill flowNode, Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_004b;
			IL_004b:
			num = 0;
			goto IL_0008;
			IL_0008:
			Dictionary<string, GS_TryUseSkill.STypeValue> dictionary = default;
			while (true)
			{
				Dictionary<string, GS_TryUseSkill.STypeValue> dictionary2;
				switch (num)
				{
				case 0:
					dictionary2 = flowNode.TempVariableDic;
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						num = 1;
						continue;
					}
					goto IL_0075;
				case 1:
					dictionary2 = dictionary;
					TraceRt.WS((230983742));
					goto IL_0075;
				case 2:
					{
						dictionary.Clear();
						((FlowOutput)(flowNode._successComplete)).Call((f));
						((AsyncNodeHandler<GS_TryUseSkill>)(this)).OnEnd((GS_TryUseSkill)(flowNode), (f));
						return;
					}
					IL_0075:
					dictionary = dictionary2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((69472635));
			goto IL_004b;
		}

		public override void OnGraphStoped(GS_TryUseSkill flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00bb;
			IL_00bb:
			num = 1;
			goto IL_000b;
			IL_000b:
			Dictionary<string, GS_TryUseSkill.STypeValue> dictionary2 = default;
			SkillGraph skillGraph = default;
			GS_TryUseSkill gS_TryUseSkill = default;
			object obj = default;
			while (true)
			{
				GS_TryUseSkill gS_TryUseSkill2;
				object obj2;
				Dictionary<string, GS_TryUseSkill.STypeValue> dictionary;
				switch (num)
				{
				case 2:
				{
					dictionary2.Clear();
					SkillGraph skill = flowNode.skill;
					if (skill == null)
					{
						skillGraph = skill;
						num = 5;
					}
					else
					{
						skillGraph = skill;
						num = 4;
					}
					continue;
				}
				case 3:
					gS_TryUseSkill2 = gS_TryUseSkill;
					obj2 = obj;
					TraceRt.WO((obj2), (305116271));
					goto IL_0131;
				case 4:
					((Graph)(skillGraph)).Stop((((byte)(0))) != 0);
					goto case 5;
				case 8:
					gS_TryUseSkill2 = flowNode;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						gS_TryUseSkill = gS_TryUseSkill2;
						num = 3;
						continue;
					}
					goto IL_0131;
				case 5:
					num = 8;
					continue;
				case 1:
					dictionary = flowNode.TempVariableDic;
					if (TraceRt.On)
					{
						dictionary2 = dictionary;
						num = 6;
						continue;
					}
					goto IL_00ff;
				case 6:
					dictionary = dictionary2;
					TraceRt.WS((487087070));
					goto IL_00ff;
				case 7:
					{
						gS_TryUseSkill.skill = (SkillGraph)obj;
						((AFlowNodeHandler<GS_TryUseSkill>)(this)).OnGraphStoped((GS_TryUseSkill)(flowNode));
						return;
					}
					IL_0131:
					obj = obj2;
					gS_TryUseSkill = gS_TryUseSkill2;
					num = 7;
					continue;
					IL_00ff:
					dictionary2 = dictionary;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((139179897));
			goto IL_00bb;
		}
	}
}
