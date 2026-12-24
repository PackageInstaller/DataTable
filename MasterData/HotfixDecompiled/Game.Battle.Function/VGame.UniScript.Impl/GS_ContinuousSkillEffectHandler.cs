namespace VGame.UniScript.Impl
{
	public class GS_ContinuousSkillEffectHandler : AFlowNodeHandler<GS_ContinuousSkillEffect>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_ContinuousSkillEffectHandler <>4__this;

			public GS_ContinuousSkillEffect self;

			internal void <RegisterPorts>b__0(Flow f)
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
					((GS_ContinuousSkillEffectHandler)(<>4__this)).OnStart((GS_ContinuousSkillEffect)(self), (f));
					return;
				}
				TraceRt.E0((266798665));
				goto IL_0029;
			}

			internal void <RegisterPorts>b__1(Flow f)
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
					((GS_ContinuousSkillEffectHandler)(<>4__this)).OnTrigger((GS_ContinuousSkillEffect)(self), (f));
					return;
				}
				TraceRt.E0((38392312));
				goto IL_002f;
			}

			internal void <RegisterPorts>b__2(Flow f)
			{
				((GS_ContinuousSkillEffectHandler)(<>4__this)).OnEnd((GS_ContinuousSkillEffect)(self), (f));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DoStartAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public VGame.Battle.Model.BuffGraph buff;

			public GS_ContinuousSkillEffect self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 1);
					VGame.Battle.Model.BuffGraph buffGraph = default;
					ETTask<bool> eTTask = default;
					int num4 = default;
					while (true)
					{
						int num5;
						switch (num2)
						{
						case 5:
							num5 = 0;
							goto IL_019b;
						case 3:
							num5 = buffGraph.buff.buffConfigId;
							goto IL_019b;
						default:
						{
							VGame.Battle.Model.BuffGraph buffGraph2 = buff;
							if (buffGraph2 == null)
							{
								buffGraph = buffGraph2;
								num2 = 5;
							}
							else
							{
								buffGraph = buffGraph2;
								num2 = 3;
							}
							continue;
						}
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0077;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(GS_ContinuousSkillEffectHandler.<DoStartAsync>d__2*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 6:
						{
							int num3 = num4;
							((Node)(self)).LogInfo((BattleLogTag)(19), (string)("技能触发"), (num3));
							eTTask = ((ETTask<bool>)(((IBattleTimerService)(((Node)(self)).BattleTimer())).WaitAsync((FP.FromRaw(((uint)-2147483648))), (ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0077;
						}
						case 4:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0077:
							num2 = 4;
							continue;
							IL_019b:
							num4 = num5;
							num2 = 6;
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
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public override void RegisterPorts(GS_ContinuousSkillEffect self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_004d;
			IL_004d:
			num = 0;
			goto IL_0008;
			IL_0008:
			GS_ContinuousSkillEffect gS_ContinuousSkillEffect = default;
			FlowOutput flowOutput = default;
			GS_ContinuousSkillEffect gS_ContinuousSkillEffect3 = default;
			ValueInput<BattleSkillType> valueInput2 = default;
			<>c__DisplayClass0_0 obj = default;
			while (true)
			{
				GS_ContinuousSkillEffect gS_ContinuousSkillEffect4;
				FlowOutput flowOutput2;
				GS_ContinuousSkillEffect gS_ContinuousSkillEffect2;
				ValueInput<BattleSkillType> valueInput;
				switch (num)
				{
				case 2:
					gS_ContinuousSkillEffect4 = gS_ContinuousSkillEffect;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (192959833));
					goto IL_0134;
				case 4:
					gS_ContinuousSkillEffect2 = gS_ContinuousSkillEffect3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (506447402));
					goto IL_0118;
				case 5:
					gS_ContinuousSkillEffect3.skillType = valueInput2;
					gS_ContinuousSkillEffect4 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_ContinuousSkillEffect = gS_ContinuousSkillEffect4;
						num = 2;
						continue;
					}
					goto IL_0134;
				case 0:
					obj = new <>c__DisplayClass0_0();
					obj.<>4__this = this;
					obj.self = self;
					gS_ContinuousSkillEffect2 = obj.self;
					valueInput = ((FlowNode)(obj.self)).AddValueInput<BattleSkillType>((string)("BattleSkillType"), (string)("BattleSkillType"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_ContinuousSkillEffect3 = gS_ContinuousSkillEffect2;
						num = 4;
						continue;
					}
					goto IL_0118;
				case 3:
					{
						gS_ContinuousSkillEffect.output = flowOutput;
						((FlowNode)(obj.self)).AddFlowInput((string)("Start"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.self)).AddFlowInput((string)("Trigger"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
						((FlowNode)(obj.self)).AddFlowInput((string)("End"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__2)), (string)(""));
						return;
					}
					IL_0134:
					flowOutput = flowOutput2;
					gS_ContinuousSkillEffect = gS_ContinuousSkillEffect4;
					num = 3;
					continue;
					IL_0118:
					valueInput2 = valueInput;
					gS_ContinuousSkillEffect3 = gS_ContinuousSkillEffect2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-2109088051), (-718571134))));
			goto IL_004d;
		}

		private unsafe void OnStart(GS_ContinuousSkillEffect self, Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0009;
			}
			goto IL_0082;
			IL_0082:
			num = 1;
			goto IL_0009;
			IL_0009:
			EventSystem eventSystem8 = default;
			object obj6 = default;
			Evt_MacroShowEffect evt_MacroShowEffect = default;
			Unit unit = default;
			ref Evt_MacroShowEffect reference4 = default;
			object obj9 = default;
			EventSystem eventSystem11 = default;
			EventSystem eventSystem15 = default;
			EventSystem eventSystem6 = default;
			object obj4 = default;
			ref Evt_MacroShowEffect reference2 = default;
			object obj5 = default;
			EventSystem eventSystem7 = default;
			EventSystem eventSystem4 = default;
			EventSystem eventSystem13 = default;
			object obj11 = default;
			ref Evt_MacroShowEffect reference5 = default;
			int unitId2 = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			BattleSkillType battleSkillType = default;
			EventSystem eventSystem2 = default;
			object obj2 = default;
			ref Evt_MacroShowEffect reference = default;
			int unitId = default;
			while (true)
			{
				EventSystem eventSystem9;
				object obj7;
				EventSystem eventSystem18;
				object obj14;
				ref Evt_MacroShowEffect reference6;
				int num3;
				EventSystem eventSystem17;
				object obj13;
				EventSystem eventSystem10;
				object obj8;
				ref Evt_MacroShowEffect reference3;
				int num2;
				switch (num)
				{
				case 0:
				{
					EventSystem eventSystem16 = eventSystem8;
					object obj12 = obj6;
					evt_MacroShowEffect = new Evt_MacroShowEffect
					{
						unit = unit
					};
					if (unit == null)
					{
						reference4 = ref evt_MacroShowEffect;
						obj9 = obj12;
						eventSystem11 = eventSystem16;
						num = 4;
					}
					else
					{
						reference4 = ref evt_MacroShowEffect;
						obj9 = obj12;
						eventSystem11 = eventSystem16;
						num = 10;
					}
					continue;
				}
				case 3:
					eventSystem9 = eventSystem15;
					obj7 = null;
					goto IL_0293;
				case 2:
				{
					EventSystem eventSystem5 = eventSystem6;
					object obj3 = obj4;
					evt_MacroShowEffect = new Evt_MacroShowEffect
					{
						unit = unit
					};
					if (unit == null)
					{
						reference2 = ref evt_MacroShowEffect;
						obj5 = obj3;
						eventSystem7 = eventSystem5;
						num = 7;
					}
					else
					{
						reference2 = ref evt_MacroShowEffect;
						obj5 = obj3;
						eventSystem7 = eventSystem5;
						num = 12;
					}
					continue;
				}
				case 12:
					eventSystem18 = eventSystem7;
					obj14 = obj5;
					reference6 = ref reference2;
					num3 = ((Unit)(unit)).LogicId;
					goto IL_0263;
				case 13:
					eventSystem9 = eventSystem15;
					obj7 = ((Entity)(unit)).DomainScene();
					goto IL_0293;
				case 7:
					eventSystem18 = eventSystem7;
					obj14 = obj5;
					reference6 = ref reference2;
					num3 = 0;
					goto IL_0263;
				case 11:
					eventSystem17 = eventSystem4;
					obj13 = null;
					goto IL_022f;
				case 4:
					eventSystem10 = eventSystem11;
					obj8 = obj9;
					reference3 = ref reference4;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02c7;
				case 9:
					eventSystem17 = eventSystem4;
					obj13 = ((Entity)(unit)).DomainScene();
					goto IL_022f;
				case 8:
				{
					EventSystem eventSystem12 = eventSystem13;
					object obj10 = obj11;
					reference5.UnitId = unitId2;
					evt_MacroShowEffect.res = "Effects/Eff_common_inbattle_glow_01.prefab";
					evt_MacroShowEffect.mode = 1;
					evt_MacroShowEffect.pointID = 3;
					evt_MacroShowEffect.follow = (byte)(1) != 0;
					((EventSystem)(eventSystem12)).PublishPresentation((Scene)(obj10), in *(Evt_MacroShowEffect*)((UIntPtr)(&evt_MacroShowEffect)));
					EventSystem eventSystem14 = Singleton<EventSystem>.Instance;
					if (unit == null)
					{
						eventSystem15 = eventSystem14;
						num = 3;
					}
					else
					{
						eventSystem15 = eventSystem14;
						num = 13;
					}
					continue;
				}
				case 10:
					eventSystem10 = eventSystem11;
					obj8 = obj9;
					reference3 = ref reference4;
					num2 = ((Unit)(unit)).LogicId;
					goto IL_02c7;
				case 1:
				{
					buffGraph = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					battleSkillType = ((ValueInput<BattleSkillType>)(self.skillType)).value;
					unit = ((Node)(self)).GraphAgent<Unit>();
					EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
					if (unit == null)
					{
						eventSystem4 = eventSystem3;
						num = 11;
					}
					else
					{
						eventSystem4 = eventSystem3;
						num = 9;
					}
					continue;
				}
				case 6:
					{
						EventSystem eventSystem = eventSystem2;
						object obj = obj2;
						reference.UnitId = unitId;
						evt_MacroShowEffect.res = "Effects/Eff_common_inbattle_glow_03.prefab";
						evt_MacroShowEffect.mode = 3;
						evt_MacroShowEffect.pointID = 6;
						evt_MacroShowEffect.follow = (byte)(1) != 0;
						((EventSystem)(eventSystem)).PublishPresentation((Scene)(obj), in *(Evt_MacroShowEffect*)((UIntPtr)(&evt_MacroShowEffect)));
						((ETTask)(((GS_ContinuousSkillEffectHandler)(this)).DoStartAsync((GS_ContinuousSkillEffect)(self), (VGame.Battle.Model.BuffGraph)(buffGraph), (Unit)(unit), (BattleSkillType)((int)battleSkillType)))).Coroutine();
						((FlowOutput)(self.output)).Call((f));
						return;
					}
					IL_0293:
					obj6 = obj7;
					eventSystem8 = eventSystem9;
					num = 0;
					continue;
					IL_02c7:
					unitId = num2;
					reference = ref reference3;
					obj2 = obj8;
					eventSystem2 = eventSystem10;
					num = 6;
					continue;
					IL_022f:
					obj4 = obj13;
					eventSystem6 = eventSystem17;
					num = 2;
					continue;
					IL_0263:
					unitId2 = num3;
					reference5 = ref reference6;
					obj11 = obj14;
					eventSystem13 = eventSystem18;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((267141487), (-235927683))));
			goto IL_0082;
		}

		[AsyncStateMachine(typeof(<DoStartAsync>d__2))]
		private unsafe ETTask DoStartAsync(GS_ContinuousSkillEffect self, VGame.Battle.Model.BuffGraph buff, Unit unit, BattleSkillType skillType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				<DoStartAsync>d__2 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.self = self;
				obj.buff = buff;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GS_ContinuousSkillEffectHandler.<DoStartAsync>d__2*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((242947286));
			goto IL_003a;
		}

		private unsafe void OnTrigger(GS_ContinuousSkillEffect self, Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_00a1;
			IL_00a1:
			num = 5;
			goto IL_0008;
			IL_0008:
			EventSystem eventSystem4 = default;
			object obj4 = default;
			ref Evt_MacroShowEffect reference3 = default;
			EventSystem eventSystem15 = default;
			object obj13 = default;
			Evt_MacroShowEffect evt_MacroShowEffect = default;
			Unit unit = default;
			ref Evt_MacroShowEffect reference5 = default;
			object obj7 = default;
			EventSystem eventSystem8 = default;
			EventSystem eventSystem13 = default;
			object obj11 = default;
			ref Evt_MacroShowEffect reference6 = default;
			int unitId2 = default;
			string res = default;
			EventSystem eventSystem6 = default;
			EventSystem eventSystem10 = default;
			object obj8 = default;
			EventSystem eventSystem12 = default;
			object obj10 = default;
			EventSystem eventSystem2 = default;
			object obj2 = default;
			ref Evt_MacroShowEffect reference = default;
			int unitId = default;
			while (true)
			{
				EventSystem eventSystem3;
				object obj3;
				ref Evt_MacroShowEffect reference2;
				int num2;
				EventSystem eventSystem11;
				object obj9;
				EventSystem eventSystem7;
				object obj6;
				ref Evt_MacroShowEffect reference4;
				int num3;
				EventSystem eventSystem5;
				object obj5;
				switch (num)
				{
				case 9:
					eventSystem3 = eventSystem4;
					obj3 = obj4;
					reference2 = ref reference3;
					num2 = 0;
					goto IL_02c7;
				case 13:
				{
					EventSystem eventSystem18 = eventSystem15;
					object obj15 = obj13;
					evt_MacroShowEffect = new Evt_MacroShowEffect
					{
						unit = unit
					};
					if (unit == null)
					{
						reference5 = ref evt_MacroShowEffect;
						obj7 = obj15;
						eventSystem8 = eventSystem18;
						num = 12;
					}
					else
					{
						reference5 = ref evt_MacroShowEffect;
						obj7 = obj15;
						eventSystem8 = eventSystem18;
						num = 6;
					}
					continue;
				}
				case 1:
				{
					EventSystem eventSystem16 = eventSystem13;
					object obj14 = obj11;
					reference6.UnitId = unitId2;
					evt_MacroShowEffect.res = res;
					evt_MacroShowEffect.mode = 1;
					evt_MacroShowEffect.pointID = 3;
					evt_MacroShowEffect.follow = (byte)(1) != 0;
					((EventSystem)(eventSystem16)).PublishPresentation((Scene)(obj14), in *(Evt_MacroShowEffect*)((UIntPtr)(&evt_MacroShowEffect)));
					EventSystem eventSystem17 = Singleton<EventSystem>.Instance;
					if (unit == null)
					{
						eventSystem6 = eventSystem17;
						num = 14;
					}
					else
					{
						eventSystem6 = eventSystem17;
						num = 3;
					}
					continue;
				}
				case 0:
					eventSystem11 = eventSystem10;
					obj9 = null;
					goto IL_0238;
				case 5:
				{
					BattleSkillType battleSkillType = ((ValueInput<BattleSkillType>)(self.skillType)).value;
					unit = ((Node)(self)).GraphAgent<Unit>();
					obj8 = ((battleSkillType != (BattleSkillType)ExprUtility.Add((2018297415), (-2018297411))) ? "Effects/Eff_common_inbattle_glow_02.prefab" : "Effects/Eff_common_inbattle_glow_01.prefab");
					num = 8;
					continue;
				}
				case 2:
				{
					EventSystem eventSystem14 = eventSystem12;
					object obj12 = obj10;
					evt_MacroShowEffect = new Evt_MacroShowEffect
					{
						unit = unit
					};
					if (unit == null)
					{
						reference3 = ref evt_MacroShowEffect;
						obj4 = obj12;
						eventSystem4 = eventSystem14;
						num = 9;
					}
					else
					{
						reference3 = ref evt_MacroShowEffect;
						obj4 = obj12;
						eventSystem4 = eventSystem14;
						num = 10;
					}
					continue;
				}
				case 6:
					eventSystem7 = eventSystem8;
					obj6 = obj7;
					reference4 = ref reference5;
					num3 = ((Unit)(unit)).LogicId;
					goto IL_0269;
				case 7:
					eventSystem11 = eventSystem10;
					obj9 = ((Entity)(unit)).DomainScene();
					goto IL_0238;
				case 3:
					eventSystem5 = eventSystem6;
					obj5 = ((Entity)(unit)).DomainScene();
					goto IL_0296;
				case 8:
				{
					res = (string)obj8;
					EventSystem eventSystem9 = Singleton<EventSystem>.Instance;
					if (unit == null)
					{
						eventSystem10 = eventSystem9;
						num = 0;
					}
					else
					{
						eventSystem10 = eventSystem9;
						num = 7;
					}
					continue;
				}
				case 12:
					eventSystem7 = eventSystem8;
					obj6 = obj7;
					reference4 = ref reference5;
					num3 = 0;
					goto IL_0269;
				case 14:
					eventSystem5 = eventSystem6;
					obj5 = null;
					goto IL_0296;
				case 10:
					eventSystem3 = eventSystem4;
					obj3 = obj4;
					reference2 = ref reference3;
					num2 = ((Unit)(unit)).LogicId;
					goto IL_02c7;
				case 11:
					{
						EventSystem eventSystem = eventSystem2;
						object obj = obj2;
						reference.UnitId = unitId;
						evt_MacroShowEffect.res = "Effects/Eff_common_inbattle_glow_03.prefab";
						evt_MacroShowEffect.mode = 3;
						evt_MacroShowEffect.pointID = 6;
						evt_MacroShowEffect.follow = (byte)(1) != 0;
						((EventSystem)(eventSystem)).PublishPresentation((Scene)(obj), in *(Evt_MacroShowEffect*)((UIntPtr)(&evt_MacroShowEffect)));
						return;
					}
					IL_0296:
					obj10 = obj5;
					eventSystem12 = eventSystem5;
					num = 2;
					continue;
					IL_0269:
					unitId2 = num3;
					reference6 = ref reference4;
					obj11 = obj6;
					eventSystem13 = eventSystem7;
					num = 1;
					continue;
					IL_0238:
					obj13 = obj9;
					eventSystem15 = eventSystem11;
					num = 13;
					continue;
					IL_02c7:
					unitId = num2;
					reference = ref reference2;
					obj2 = obj3;
					eventSystem2 = eventSystem3;
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((285737236));
			goto IL_00a1;
		}

		private void OnEnd(GS_ContinuousSkillEffect self, Flow f)
		{
		}
	}
}
