namespace VGame.UniScript.Impl
{
	[FriendOf(typeof(PassiveSkillInstance))]
	public class GS_ShowStrategySkillTipsHandler : AsyncNodeHandler<GS_ShowStrategySkillTips>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Invoke>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GS_ShowStrategySkillTips self;

			public AsyncNode.Flag cancel;

			private Unit <ownerUnit>5__2;

			private Evt_MacroBattleSkillUISwitch <evt>5__3;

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
					if (num != 0)
					{
						int num2 = 1;
						ref <Invoke>d__1 reference7 = default;
						ref Evt_MacroBattleSkillUISwitch reference9 = default;
						SimpleBuff simpleBuff = default;
						PassiveSkillInstance passiveSkillInstance = default;
						ref Evt_MacroBattleSkillUISwitch reference22 = default;
						ref <Invoke>d__1 reference23 = default;
						ref <Invoke>d__1 reference11 = default;
						ref Evt_MacroBattleSkillUISwitch reference10 = default;
						Unit unit2 = default;
						object obj = default;
						Evt_MacroBattleSkillUISwitch evt_MacroBattleSkillUISwitch = default;
						ref <Invoke>d__1 reference32 = default;
						ref Evt_MacroBattleSkillUISwitch reference33 = default;
						int unitId = default;
						ref Evt_MacroBattleSkillUISwitch reference15 = default;
						ref <Invoke>d__1 reference13 = default;
						EventSystem eventSystem2 = default;
						Unit unit4 = default;
						ref <Invoke>d__1 reference5 = default;
						ref Evt_MacroBattleSkillUISwitch reference4 = default;
						VGame.Battle.Model.BuffGraph buffGraph = default;
						ref <Invoke>d__1 reference27 = default;
						ref Evt_MacroBattleSkillUISwitch reference28 = default;
						int skillLv = default;
						ref <Invoke>d__1 reference17 = default;
						ref Evt_MacroBattleSkillUISwitch reference19 = default;
						int? num6 = default;
						ref <Invoke>d__1 reference2 = default;
						ref Evt_MacroBattleSkillUISwitch reference3 = default;
						int skillId = default;
						object obj5 = default;
						EventSystem eventSystem4 = default;
						while (true)
						{
							ref <Invoke>d__1 reference6;
							ref Evt_MacroBattleSkillUISwitch reference8;
							int? num3;
							ref <Invoke>d__1 reference29;
							ref Evt_MacroBattleSkillUISwitch reference30;
							int num8;
							object obj2;
							EventSystem eventSystem3;
							object obj3;
							ref <Invoke>d__1 reference24;
							ref Evt_MacroBattleSkillUISwitch reference25;
							int num7;
							ref <Invoke>d__1 reference12;
							ref Evt_MacroBattleSkillUISwitch reference14;
							int num4;
							switch (num2)
							{
							case 7:
							{
								ref <Invoke>d__1 reference20 = ref reference7;
								ref Evt_MacroBattleSkillUISwitch reference21 = ref reference9;
								PassiveSkillInstance ownerSkill = simpleBuff.ownerSkill;
								if (ownerSkill == null)
								{
									passiveSkillInstance = ownerSkill;
									reference22 = ref reference21;
									reference23 = ref reference20;
									num2 = 16;
								}
								else
								{
									passiveSkillInstance = ownerSkill;
									reference22 = ref reference21;
									reference23 = ref reference20;
									num2 = 13;
								}
								continue;
							}
							case 17:
								reference6 = ref reference7;
								reference8 = ref reference9;
								num3 = null;
								goto IL_03e8;
							case 9:
								reference29 = ref reference11;
								reference30 = ref reference10;
								num8 = 0;
								goto IL_032e;
							case 18:
								reference29 = ref reference11;
								reference30 = ref reference10;
								num8 = ((Unit)(unit2)).LogicId;
								goto IL_032e;
							case 8:
								obj2 = null;
								goto IL_02fc;
							case 6:
							{
								simpleBuff = (SimpleBuff)obj;
								<ownerUnit>5__2 = ((Node)(self)).GraphAgent<IUniAgent>() as Unit;
								evt_MacroBattleSkillUISwitch = new Evt_MacroBattleSkillUISwitch
								{
									unit = <ownerUnit>5__2
								};
								Unit unit = <ownerUnit>5__2;
								if (unit == null)
								{
									unit2 = unit;
									reference10 = ref evt_MacroBattleSkillUISwitch;
									reference11 = ref this;
									num2 = 9;
								}
								else
								{
									unit2 = unit;
									reference10 = ref evt_MacroBattleSkillUISwitch;
									reference11 = ref this;
									num2 = 18;
								}
								continue;
							}
							case 14:
							{
								ref <Invoke>d__1 reference31 = ref reference32;
								reference33.UnitId = unitId;
								if (simpleBuff == null)
								{
									reference15 = ref evt_MacroBattleSkillUISwitch;
									reference13 = ref reference31;
									num2 = 11;
								}
								else
								{
									reference15 = ref evt_MacroBattleSkillUISwitch;
									reference13 = ref reference31;
									num2 = 20;
								}
								continue;
							}
							case 3:
								eventSystem3 = eventSystem2;
								obj3 = ((Entity)(unit4)).DomainScene();
								goto IL_041a;
							case 5:
								reference24 = ref reference5;
								reference25 = ref reference4;
								num7 = simpleBuff.level;
								goto IL_0392;
							default:
							{
								VGame.Battle.Model.BuffGraph obj4 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
								if (obj4 == null)
								{
									buffGraph = obj4;
									num2 = 8;
								}
								else
								{
									buffGraph = obj4;
									num2 = 2;
								}
								continue;
							}
							case 10:
								break;
							case 20:
								reference12 = ref reference13;
								reference14 = ref reference15;
								num4 = simpleBuff.buffConfigId;
								goto IL_0360;
							case 4:
								eventSystem3 = eventSystem2;
								obj3 = null;
								goto IL_041a;
							case 2:
								obj2 = buffGraph.buff;
								goto IL_02fc;
							case 15:
							{
								ref <Invoke>d__1 reference26 = ref reference27;
								reference28.skillLv = skillLv;
								evt_MacroBattleSkillUISwitch.skillType = (BattleSkillType)(1);
								evt_MacroBattleSkillUISwitch.show = (byte)(1) != 0;
								if (simpleBuff == null)
								{
									reference9 = ref evt_MacroBattleSkillUISwitch;
									reference7 = ref reference26;
									num2 = 17;
								}
								else
								{
									reference9 = ref evt_MacroBattleSkillUISwitch;
									reference7 = ref reference26;
									num2 = 7;
								}
								continue;
							}
							case 12:
								reference24 = ref reference5;
								reference25 = ref reference4;
								num7 = ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0392;
							case 13:
								reference6 = ref reference23;
								reference8 = ref reference22;
								num3 = ((PassiveSkillInstance)(passiveSkillInstance)).showState;
								goto IL_03e8;
							case 16:
								reference6 = ref reference23;
								reference8 = ref reference22;
								num3 = null;
								goto IL_03e8;
							case 0:
							{
								ref <Invoke>d__1 reference16 = ref reference17;
								ref Evt_MacroBattleSkillUISwitch reference18 = ref reference19;
								int? num5 = num6;
								reference18.showState = num5.GetValueOrDefault();
								evt_MacroBattleSkillUISwitch.isStrategyTips = (byte)(1) != 0;
								reference16.<evt>5__3 = evt_MacroBattleSkillUISwitch;
								EventSystem eventSystem = Singleton<EventSystem>.Instance;
								Unit unit3 = <ownerUnit>5__2;
								if (unit3 == null)
								{
									unit4 = unit3;
									eventSystem2 = eventSystem;
									num2 = 4;
								}
								else
								{
									unit4 = unit3;
									eventSystem2 = eventSystem;
									num2 = 3;
								}
								continue;
							}
							case 11:
								reference12 = ref reference13;
								reference14 = ref reference15;
								num4 = 0;
								goto IL_0360;
							case 19:
								{
									ref <Invoke>d__1 reference = ref reference2;
									reference3.skillId = skillId;
									if (simpleBuff == null)
									{
										reference4 = ref evt_MacroBattleSkillUISwitch;
										reference5 = ref reference;
										num2 = 12;
									}
									else
									{
										reference4 = ref evt_MacroBattleSkillUISwitch;
										reference5 = ref reference;
										num2 = 5;
									}
									continue;
								}
								IL_03e8:
								num6 = num3;
								reference19 = ref reference8;
								reference17 = ref reference6;
								num2 = 0;
								continue;
								IL_02fc:
								obj = obj2;
								num2 = 6;
								continue;
								IL_0360:
								skillId = num4;
								reference3 = ref reference14;
								reference2 = ref reference12;
								num2 = 19;
								continue;
								IL_0392:
								skillLv = num7;
								reference28 = ref reference25;
								reference27 = ref reference24;
								num2 = 15;
								continue;
								IL_041a:
								obj5 = obj3;
								eventSystem4 = eventSystem3;
								num2 = 10;
								continue;
								IL_032e:
								unitId = num8;
								reference33 = ref reference30;
								reference32 = ref reference29;
								num2 = 14;
								continue;
							}
							break;
						}
						((EventSystem)(eventSystem4)).PublishPresentation((Scene)(obj5), in *(Evt_MacroBattleSkillUISwitch*)((UIntPtr)Unsafe.AsPointer(ref <evt>5__3)));
					}
					try
					{
						int num2 = ((num != 0) ? 5 : 2);
						ETTask<bool> eTTask = default;
						int num9 = default;
						while (true)
						{
							int num10;
							switch (num2)
							{
							case 3:
								num10 = (((((AsyncNode.Flag)(cancel)).Cancel ? 1 : 0) == 0) ? 1 : 0);
								goto IL_059f;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(GS_ShowStrategySkillTipsHandler.<Invoke>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
								return;
							case 2:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0499;
							default:
								eTTask = ((ETTask<bool>)(((IBattleTimerService)(((Node)(self)).BattleTimer())).WaitAsync((((ValueInput<FP>)(self.closeTime)).value), (ETCancellationToken)(((AsyncNode.Flag)(cancel)).GraphCancellationToken)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0499;
							case 4:
								num10 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_059f;
							case 1:
								num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 3 : 4);
								continue;
							case 6:
								{
									flag = (byte)num9 != 0;
									break;
								}
								IL_059f:
								num9 = num10;
								num2 = 6;
								continue;
								IL_0499:
								num2 = 1;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 5;
						EventSystem eventSystem6 = default;
						Unit unit6 = default;
						EventSystem eventSystem8 = default;
						object obj7 = default;
						while (true)
						{
							EventSystem eventSystem5;
							object obj6;
							switch (num2)
							{
							case 4:
								eventSystem5 = eventSystem6;
								obj6 = ((Entity)(unit6)).DomainScene();
								break;
							case 1:
								((EventSystem)(eventSystem8)).PublishPresentation((Scene)(obj7), in *(Evt_MacroBattleSkillUISwitch*)((UIntPtr)Unsafe.AsPointer(ref <evt>5__3)));
								goto end_IL_05bc;
							case 0:
								if (!((AsyncNode.Flag)(cancel)).Cancel)
								{
									num2 = 2;
									continue;
								}
								goto end_IL_05bc;
							case 2:
							{
								<evt>5__3.show = (byte)(0) != 0;
								EventSystem eventSystem7 = Singleton<EventSystem>.Instance;
								Unit unit5 = <ownerUnit>5__2;
								if (unit5 == null)
								{
									unit6 = unit5;
									eventSystem6 = eventSystem7;
									num2 = 3;
								}
								else
								{
									unit6 = unit5;
									eventSystem6 = eventSystem7;
									num2 = 4;
								}
								continue;
							}
							case 3:
								eventSystem5 = eventSystem6;
								obj6 = null;
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 0;
									continue;
								}
								goto end_IL_05bc;
							}
							obj7 = obj6;
							eventSystem8 = eventSystem5;
							num2 = 1;
							continue;
							end_IL_05bc:
							break;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<ownerUnit>5__2 = null;
					<evt>5__3 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<ownerUnit>5__2 = null;
				<evt>5__3 = default;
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

		public override void RegisterPorts(GS_ShowStrategySkillTips self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 2;
			goto IL_0008;
			IL_0008:
			ValueInput<FP> valueInput = default;
			GS_ShowStrategySkillTips gS_ShowStrategySkillTips = default;
			while (true)
			{
				GS_ShowStrategySkillTips gS_ShowStrategySkillTips2;
				ValueInput<FP> valueInput2;
				switch (num)
				{
				case 2:
					gS_ShowStrategySkillTips2 = self;
					valueInput2 = ((FlowNode)(self)).AddValueInput<FP>((string)("CloseTime"), (string)("CloseTime"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_ShowStrategySkillTips = gS_ShowStrategySkillTips2;
						num = 3;
						continue;
					}
					goto IL_0091;
				case 3:
					gS_ShowStrategySkillTips2 = gS_ShowStrategySkillTips;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (403260820));
					goto IL_0091;
				case 0:
					{
						gS_ShowStrategySkillTips.closeTime = valueInput;
						((AsyncNodeHandler<GS_ShowStrategySkillTips>)(this)).RegisterPorts((GS_ShowStrategySkillTips)(self));
						return;
					}
					IL_0091:
					valueInput = valueInput2;
					gS_ShowStrategySkillTips = gS_ShowStrategySkillTips2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((203014390));
			goto IL_003a;
		}

		[AsyncStateMachine(typeof(<Invoke>d__1))]
		protected unsafe override ETTask<bool> Invoke(GS_ShowStrategySkillTips self, Flow f, AsyncNode.Flag cancel)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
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
				obj.cancel = cancel;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GS_ShowStrategySkillTipsHandler.<Invoke>d__1*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((155119033));
			goto IL_0032;
		}
	}
}
