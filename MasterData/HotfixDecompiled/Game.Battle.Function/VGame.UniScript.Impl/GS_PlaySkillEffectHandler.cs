namespace VGame.UniScript.Impl
{
	public class GS_PlaySkillEffectHandler : AsyncNodeHandler<GS_PlaySkillEffect>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Invoke>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GS_PlaySkillEffect self;

			public AsyncNode.Flag cancel;

			public Flow f;

			private VGame.Battle.Model.BuffGraph <buff>5__2;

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
					int num2 = ((num != 0) ? 26 : 10);
					EventSystem eventSystem8 = default;
					object obj6 = default;
					Evt_MacroShowEffect evt_MacroShowEffect = default;
					Unit unit = default;
					ref Evt_MacroShowEffect reference5 = default;
					object obj7 = default;
					EventSystem eventSystem9 = default;
					EventSystem eventSystem14 = default;
					ETTask<bool> eTTask = default;
					EventSystem eventSystem6 = default;
					int num8 = default;
					EventSystem eventSystem12 = default;
					object obj10 = default;
					ref Evt_MacroShowEffect reference6 = default;
					int unitId2 = default;
					EventSystem eventSystem3 = default;
					object obj3 = default;
					ref Evt_MacroShowEffect reference3 = default;
					int unitId = default;
					VGame.Battle.Model.BuffGraph buffGraph = default;
					GS_PlaySkillEffect gS_PlaySkillEffect2 = default;
					int num13 = default;
					IUniAgent uniAgent2 = default;
					bool flag2 = default;
					EventSystem eventSystem2 = default;
					object obj2 = default;
					ref Evt_MacroShowEffect reference2 = default;
					EventSystem eventSystem11 = default;
					object obj9 = default;
					int num11 = default;
					int num4 = default;
					IUniAgent uniAgent = default;
					while (true)
					{
						int num7;
						EventSystem eventSystem4;
						object obj4;
						ref Evt_MacroShowEffect reference4;
						int num6;
						EventSystem eventSystem13;
						object obj11;
						int num9;
						IUniAgent uniAgent3;
						EventSystem eventSystem15;
						object obj12;
						GS_PlaySkillEffect gS_PlaySkillEffect;
						int num12;
						EventSystem eventSystem;
						object obj;
						ref Evt_MacroShowEffect reference;
						int num5;
						switch (num2)
						{
						case 29:
							num7 = 0;
							goto IL_081e;
						case 2:
							if (((AsyncNode.Flag)(cancel)).Cancel)
							{
								goto IL_0440;
							}
							num2 = 0;
							continue;
						case 22:
						{
							EventSystem eventSystem7 = eventSystem8;
							object obj5 = obj6;
							evt_MacroShowEffect = new Evt_MacroShowEffect
							{
								unit = unit
							};
							if (unit == null)
							{
								reference5 = ref evt_MacroShowEffect;
								obj7 = obj5;
								eventSystem9 = eventSystem7;
								num2 = 11;
							}
							else
							{
								reference5 = ref evt_MacroShowEffect;
								obj7 = obj5;
								eventSystem9 = eventSystem7;
								num2 = 19;
							}
							continue;
						}
						case 19:
							eventSystem4 = eventSystem9;
							obj4 = obj7;
							reference4 = ref reference5;
							num6 = ((Unit)(unit)).LogicId;
							goto IL_078a;
						default:
							num2 = ((num != (1)) ? 35 : 4);
							continue;
						case 24:
							eventSystem13 = eventSystem14;
							obj11 = ((Entity)(unit)).DomainScene();
							goto IL_07ba;
						case 14:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 7;
								continue;
							}
							goto IL_044c;
						case 9:
						{
							EventSystem eventSystem5 = Singleton<EventSystem>.Instance;
							if (unit == null)
							{
								eventSystem6 = eventSystem5;
								num2 = 21;
							}
							else
							{
								eventSystem6 = eventSystem5;
								num2 = 1;
							}
							continue;
						}
						case 33:
							num9 = num8;
							uniAgent3 = ((Node)(self)).GraphAgent<IUniAgent>();
							goto IL_070a;
						case 7:
							if (((AsyncNode.Flag)(cancel)).Cancel)
							{
								goto IL_044c;
							}
							num2 = 38;
							continue;
						case 21:
							eventSystem15 = eventSystem6;
							obj12 = null;
							goto IL_0756;
						case 23:
							flag = (byte)(0) != 0;
							break;
						case 20:
							num2 = ((!self.doOnceDone) ? 31 : 36);
							continue;
						case 11:
							eventSystem4 = eventSystem9;
							obj4 = obj7;
							reference4 = ref reference5;
							num6 = 0;
							goto IL_078a;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(GS_PlaySkillEffectHandler.<Invoke>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 13:
						{
							EventSystem eventSystem18 = eventSystem12;
							object obj14 = obj10;
							reference6.UnitId = unitId2;
							evt_MacroShowEffect.res = "Effects/Eff_common_inbattle_glow_03.prefab";
							evt_MacroShowEffect.mode = 3;
							evt_MacroShowEffect.pointID = 6;
							evt_MacroShowEffect.follow = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							((EventSystem)(eventSystem18)).PublishPresentation((Scene)(obj14), in *(Evt_MacroShowEffect*)((UIntPtr)(&evt_MacroShowEffect)));
							goto IL_0230;
						}
						case 25:
						{
							EventSystem eventSystem16 = eventSystem3;
							object obj13 = obj3;
							reference3.UnitId = unitId;
							evt_MacroShowEffect.res = "Effects/Eff_common_inbattle_glow_01.prefab";
							evt_MacroShowEffect.mode = 1;
							evt_MacroShowEffect.pointID = 3;
							evt_MacroShowEffect.follow = (byte)(1) != 0;
							((EventSystem)(eventSystem16)).PublishPresentation((Scene)(obj13), in *(Evt_MacroShowEffect*)((UIntPtr)(&evt_MacroShowEffect)));
							EventSystem eventSystem17 = Singleton<EventSystem>.Instance;
							if (unit == null)
							{
								eventSystem14 = eventSystem17;
								num2 = 27;
							}
							else
							{
								eventSystem14 = eventSystem17;
								num2 = 24;
							}
							continue;
						}
						case 37:
							flag = (byte)(0) != 0;
							break;
						case 0:
						{
							VGame.Battle.Model.BuffGraph buffGraph2 = <buff>5__2;
							if (buffGraph2 == null)
							{
								buffGraph = buffGraph2;
								num2 = 29;
							}
							else
							{
								buffGraph = buffGraph2;
								num2 = 6;
							}
							continue;
						}
						case 12:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(GS_PlaySkillEffectHandler.<Invoke>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 8:
							gS_PlaySkillEffect = gS_PlaySkillEffect2;
							num12 = TraceRt.WI((num13), (275093583));
							goto IL_072a;
						case 17:
							gS_PlaySkillEffect2.doOnceDone = (byte)num13 != 0;
							goto IL_069c;
						case 31:
							gS_PlaySkillEffect = self;
							num12 = 1;
							if (TraceRt.On)
							{
								num13 = num12;
								gS_PlaySkillEffect2 = gS_PlaySkillEffect;
								num2 = 8;
								continue;
							}
							goto IL_072a;
						case 15:
							num9 = num8;
							uniAgent3 = uniAgent2;
							goto IL_070a;
						case 1:
							eventSystem15 = eventSystem6;
							obj12 = ((Entity)(unit)).DomainScene();
							goto IL_0756;
						case 27:
							eventSystem13 = eventSystem14;
							obj11 = null;
							goto IL_07ba;
						case 36:
							flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto IL_069c;
						case 3:
							eventSystem = eventSystem2;
							obj = obj2;
							reference = ref reference2;
							num5 = 0;
							goto IL_07ee;
						case 32:
						{
							EventSystem eventSystem10 = eventSystem11;
							object obj8 = obj9;
							evt_MacroShowEffect = new Evt_MacroShowEffect
							{
								unit = unit
							};
							if (unit == null)
							{
								reference2 = ref evt_MacroShowEffect;
								obj2 = obj8;
								eventSystem2 = eventSystem10;
								num2 = 3;
							}
							else
							{
								reference2 = ref evt_MacroShowEffect;
								obj2 = obj8;
								eventSystem2 = eventSystem10;
								num2 = 34;
							}
							continue;
						}
						case 18:
							eTTask = ((ETTask<bool>)(((IBattleTimerService)(((Node)(self)).BattleTimer())).WaitAsync((FP.FromRaw((ExprUtility.Add((-2020520381), (-1844950179))))), (ETCancellationToken)(((AsyncNode.Flag)(cancel)).GraphCancellationToken)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0400;
						case 16:
						{
							int num10 = num11;
							((Node)(self)).LogInfo((BattleLogTag)(ExprUtility.Add((-603827156), (603827175))), (string)("技能触发"), (num10));
							eTTask = ((ETTask<bool>)(((IBattleTimerService)(((Node)(self)).BattleTimer())).WaitAsync((FP.FromRaw((0))), (ETCancellationToken)(((AsyncNode.Flag)(cancel)).GraphCancellationToken)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_02f7;
						}
						case 35:
						{
							<buff>5__2 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
							BattleSkillType battleSkillType = ((ValueInput<BattleSkillType>)(self.skillType)).value;
							uniAgent2 = ((ValueInput<IUniAgent>)(self.owner)).value;
							if (uniAgent2 == null)
							{
								num8 = (int)battleSkillType;
								num2 = 33;
							}
							else
							{
								num8 = (int)battleSkillType;
								num2 = 15;
							}
							continue;
						}
						case 10:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0400;
						case 6:
							num7 = buffGraph.buff.buffConfigId;
							goto IL_081e;
						case 30:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 2;
								continue;
							}
							goto IL_0440;
						case 34:
							eventSystem = eventSystem2;
							obj = obj2;
							reference = ref reference2;
							num5 = ((Unit)(unit)).LogicId;
							goto IL_07ee;
						case 28:
						{
							int num3 = num4;
							unit = uniAgent as Unit;
							flag2 = (byte)(1) != 0;
							if (num3 == 3)
							{
								num2 = 20;
								continue;
							}
							goto IL_069c;
						}
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02f7;
						case 38:
							{
								((FlowOutput)(self.output)).Call((f));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_078a:
							unitId = num6;
							reference3 = ref reference4;
							obj3 = obj4;
							eventSystem3 = eventSystem4;
							num2 = 25;
							continue;
							IL_070a:
							uniAgent = uniAgent3;
							num4 = num9;
							num2 = 28;
							continue;
							IL_02f7:
							num2 = 14;
							continue;
							IL_0400:
							num2 = 30;
							continue;
							IL_081e:
							num11 = num7;
							num2 = 16;
							continue;
							IL_07ee:
							unitId2 = num5;
							reference6 = ref reference;
							obj10 = obj;
							eventSystem12 = eventSystem;
							num2 = 13;
							continue;
							IL_069c:
							if (flag2)
							{
								num2 = 9;
								continue;
							}
							goto IL_0230;
							IL_044c:
							num2 = 23;
							continue;
							IL_072a:
							num13 = num12;
							gS_PlaySkillEffect2 = gS_PlaySkillEffect;
							num2 = 17;
							continue;
							IL_07ba:
							obj9 = obj11;
							eventSystem11 = eventSystem13;
							num2 = 32;
							continue;
							IL_0230:
							num2 = 18;
							continue;
							IL_0440:
							num2 = 37;
							continue;
							IL_0756:
							obj6 = obj12;
							eventSystem8 = eventSystem15;
							num2 = 22;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<buff>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<buff>5__2 = null;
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

		public override void RegisterPorts(GS_PlaySkillEffect self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00d2;
			IL_00d2:
			num = 5;
			goto IL_000b;
			IL_000b:
			GS_PlaySkillEffect gS_PlaySkillEffect4 = default;
			ValueInput<BattleSkillType> valueInput3 = default;
			ValueInput<int> valueInput6 = default;
			GS_PlaySkillEffect gS_PlaySkillEffect7 = default;
			GS_PlaySkillEffect gS_PlaySkillEffect3 = default;
			ValueInput<IUniAgent> valueInput2 = default;
			GS_PlaySkillEffect gS_PlaySkillEffect = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				GS_PlaySkillEffect gS_PlaySkillEffect6;
				ValueInput<int> valueInput5;
				GS_PlaySkillEffect gS_PlaySkillEffect5;
				ValueInput<BattleSkillType> valueInput4;
				GS_PlaySkillEffect gS_PlaySkillEffect2;
				ValueInput<IUniAgent> valueInput;
				GS_PlaySkillEffect gS_PlaySkillEffect8;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 1:
					gS_PlaySkillEffect4.skillType = valueInput3;
					gS_PlaySkillEffect6 = self;
					valueInput5 = ((FlowNode)(self)).AddValueInput<int>((string)("LevelOffset"), (string)("LevelOffset"));
					if (TraceRt.On)
					{
						valueInput6 = valueInput5;
						gS_PlaySkillEffect7 = gS_PlaySkillEffect6;
						num = 9;
						continue;
					}
					goto IL_01e2;
				case 8:
					gS_PlaySkillEffect3.owner = valueInput2;
					gS_PlaySkillEffect5 = self;
					valueInput4 = ((FlowNode)(self)).AddValueInput<BattleSkillType>((string)("BattleSkillType"), (string)("BattleSkillType"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput4;
						gS_PlaySkillEffect4 = gS_PlaySkillEffect5;
						num = 3;
						continue;
					}
					goto IL_01c5;
				case 3:
					gS_PlaySkillEffect5 = gS_PlaySkillEffect4;
					valueInput4 = valueInput3;
					TraceRt.WO((valueInput4), (450871422));
					goto IL_01c5;
				case 4:
					gS_PlaySkillEffect2 = gS_PlaySkillEffect3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (48415837));
					goto IL_01aa;
				case 2:
					gS_PlaySkillEffect8 = gS_PlaySkillEffect;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (ExprUtility.Multiply((1777097153), (-553489849))));
					goto IL_0200;
				case 7:
					gS_PlaySkillEffect7.levelOffset = valueInput6;
					gS_PlaySkillEffect8 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_PlaySkillEffect = gS_PlaySkillEffect8;
						num = 2;
						continue;
					}
					goto IL_0200;
				case 9:
					gS_PlaySkillEffect6 = gS_PlaySkillEffect7;
					valueInput5 = valueInput6;
					TraceRt.WO((valueInput5), (218420572));
					goto IL_01e2;
				case 5:
					gS_PlaySkillEffect2 = self;
					valueInput = ((FlowNode)(self)).AddValueInput<IUniAgent>((string)("Owner"), (string)("Owner"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_PlaySkillEffect3 = gS_PlaySkillEffect2;
						num = 4;
						continue;
					}
					goto IL_01aa;
				case 0:
					{
						gS_PlaySkillEffect.output = flowOutput;
						((AsyncNodeHandler<GS_PlaySkillEffect>)(this)).RegisterPorts((GS_PlaySkillEffect)(self));
						return;
					}
					IL_01c5:
					valueInput3 = valueInput4;
					gS_PlaySkillEffect4 = gS_PlaySkillEffect5;
					num = 1;
					continue;
					IL_0200:
					flowOutput = flowOutput2;
					gS_PlaySkillEffect = gS_PlaySkillEffect8;
					num = 0;
					continue;
					IL_01aa:
					valueInput2 = valueInput;
					gS_PlaySkillEffect3 = gS_PlaySkillEffect2;
					num = 8;
					continue;
					IL_01e2:
					valueInput6 = valueInput5;
					gS_PlaySkillEffect7 = gS_PlaySkillEffect6;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-656381447), (1009369933))));
			goto IL_00d2;
		}

		[AsyncStateMachine(typeof(<Invoke>d__1))]
		protected unsafe override ETTask<bool> Invoke(GS_PlaySkillEffect self, Flow f, AsyncNode.Flag cancel)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				<Invoke>d__1 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
				obj.self = self;
				obj.f = f;
				obj.cancel = cancel;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GS_PlaySkillEffectHandler.<Invoke>d__1*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((162496571));
			goto IL_0029;
		}
	}
}
