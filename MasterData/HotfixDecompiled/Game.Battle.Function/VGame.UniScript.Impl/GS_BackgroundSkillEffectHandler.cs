namespace VGame.UniScript.Impl
{
	public class GS_BackgroundSkillEffectHandler : AsyncNodeHandler<GS_BackgroundSkillEffect>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Invoke>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GS_BackgroundSkillEffect self;

			public AsyncNode.Flag cancel;

			public Flow f;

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
					int num2 = ((num != 0) ? 11 : 18);
					string text = default;
					ETTask<bool> eTTask = default;
					string res = default;
					Unit unit = default;
					while (true)
					{
						switch (num2)
						{
						case 15:
							text = "Effects/fx_common_inbattle_glow_02.prefab";
							goto IL_02ca;
						case 19:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(GS_BackgroundSkillEffectHandler.<Invoke>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(GS_BackgroundSkillEffectHandler.<Invoke>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 8:
							text = "Effects/fx_common_inbattle_glow_01.prefab";
							goto IL_02ca;
						case 10:
							if (!((AsyncNode.Flag)(cancel)).Cancel)
							{
								num2 = 13;
								continue;
							}
							goto IL_04b0;
						case 20:
							eTTask = ((ETTask<bool>)(((IBattleTimerService)(((Node)(self)).BattleTimer())).WaitAsync(((FP)(1657413863)), (ETCancellationToken)(((AsyncNode.Flag)(cancel)).GraphCancellationToken)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_02d6;
						case 5:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 18:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02d6;
						case 17:
							res = text;
							unit = ((Node)(self)).GraphAgent<Unit>();
							if (unit != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0498;
						case 16:
						{
							BattleSkillType battleSkillType = ((ValueInput<BattleSkillType>)(self.battleSkillType)).value;
							switch (ExprUtility.Subtract(((int)battleSkillType), (1)))
							{
							case 1:
								num2 = 8;
								continue;
							case 0:
								num2 = 15;
								continue;
							case 2:
								num2 = 7;
								continue;
							case 3:
								num2 = 9;
								continue;
							}
							text = "Effects/fx_common_inbattle_glow_01.prefab";
							goto IL_02ca;
						}
						case 7:
							text = "Effects/fx_common_inbattle_glow_01.prefab";
							goto IL_02ca;
						case 3:
							flag = (byte)(0) != 0;
							break;
						case 1:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 10;
								continue;
							}
							goto IL_04b0;
						case 4:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(unit)).DomainScene();
							Evt_MacroShowEffect evt_MacroShowEffect = new Evt_MacroShowEffect
							{
								unit = unit,
								UnitId = ((Unit)(unit)).LogicId,
								res = res,
								mode = (1),
								pointID = 3,
								follow = ((byte)(1) != 0)
							};
							((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_MacroShowEffect*)((UIntPtr)(&evt_MacroShowEffect)));
							goto IL_0498;
						}
						default:
							num2 = ((num != (1)) ? 16 : 12);
							continue;
						case 0:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 14;
								continue;
							}
							goto IL_0122;
						case 9:
							text = "Effects/fx_common_inbattle_glow_03.prefab";
							goto IL_02ca;
						case 12:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0146;
						case 14:
							if (!((AsyncNode.Flag)(cancel)).Cancel)
							{
								num2 = 2;
								continue;
							}
							goto IL_0122;
						case 2:
							eTTask = ((ETTask<bool>)(((IBattleTimerService)(((Node)(self)).BattleTimer())).WaitAsync(((FP)(-1719887780)), (ETCancellationToken)(((AsyncNode.Flag)(cancel)).GraphCancellationToken)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_0146;
						case 13:
							{
								((FlowOutput)(self.output)).Call((f));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_02d6:
							num2 = 0;
							continue;
							IL_0146:
							num2 = 1;
							continue;
							IL_0122:
							num2 = 3;
							continue;
							IL_04b0:
							num2 = 5;
							continue;
							IL_02ca:
							num2 = 17;
							continue;
							IL_0498:
							num2 = 20;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		public override void RegisterPorts(GS_BackgroundSkillEffect self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0052;
			IL_0052:
			num = 4;
			goto IL_0008;
			IL_0008:
			GS_BackgroundSkillEffect gS_BackgroundSkillEffect = default;
			FlowOutput flowOutput = default;
			GS_BackgroundSkillEffect gS_BackgroundSkillEffect3 = default;
			ValueInput<BattleSkillType> valueInput2 = default;
			while (true)
			{
				GS_BackgroundSkillEffect gS_BackgroundSkillEffect4;
				FlowOutput flowOutput2;
				GS_BackgroundSkillEffect gS_BackgroundSkillEffect2;
				ValueInput<BattleSkillType> valueInput;
				switch (num)
				{
				case 2:
					gS_BackgroundSkillEffect4 = gS_BackgroundSkillEffect;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (388179532));
					goto IL_0107;
				case 3:
					gS_BackgroundSkillEffect3.battleSkillType = valueInput2;
					gS_BackgroundSkillEffect4 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_BackgroundSkillEffect = gS_BackgroundSkillEffect4;
						num = 2;
						continue;
					}
					goto IL_0107;
				case 0:
					gS_BackgroundSkillEffect2 = gS_BackgroundSkillEffect3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (146371415));
					goto IL_00ec;
				case 4:
					gS_BackgroundSkillEffect2 = self;
					valueInput = ((FlowNode)(self)).AddValueInput<BattleSkillType>((string)("BattleSkillType"), (string)("BattleSkillType"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_BackgroundSkillEffect3 = gS_BackgroundSkillEffect2;
						num = 0;
						continue;
					}
					goto IL_00ec;
				case 5:
					{
						gS_BackgroundSkillEffect.output = flowOutput;
						((AsyncNodeHandler<GS_BackgroundSkillEffect>)(this)).RegisterPorts((GS_BackgroundSkillEffect)(self));
						return;
					}
					IL_00ec:
					valueInput2 = valueInput;
					gS_BackgroundSkillEffect3 = gS_BackgroundSkillEffect2;
					num = 3;
					continue;
					IL_0107:
					flowOutput = flowOutput2;
					gS_BackgroundSkillEffect = gS_BackgroundSkillEffect4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((79418938));
			goto IL_0052;
		}

		[AsyncStateMachine(typeof(<Invoke>d__1))]
		protected unsafe override ETTask<bool> Invoke(GS_BackgroundSkillEffect self, Flow f, AsyncNode.Flag cancel)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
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
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GS_BackgroundSkillEffectHandler.<Invoke>d__1*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((440950895));
			goto IL_0021;
		}
	}
}
