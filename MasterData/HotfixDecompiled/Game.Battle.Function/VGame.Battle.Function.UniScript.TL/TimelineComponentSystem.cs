namespace VGame.Battle.Function.UniScript.TL
{
	[FriendOf(typeof(TimelineComponent))]
	public static class TimelineComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_UniScript_TL_TimelineComponent_ResetSystem : ResetSystem<TimelineComponent>
		{
			protected override void Reset(TimelineComponent self)
			{
				TimelineComponentSystem.Reset((TimelineComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayTimeline>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TimelineComponent self;

			public string overrideEffectJsonPath;

			public Timeline newTimeline;

			public Graph graph;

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
					int num2 = ((num != 0) ? 1 : 5);
					ETTask eTTask = default;
					int num4 = default;
					Timeline timeline3 = default;
					Timeline timeline2 = default;
					Unit unit = default;
					int num7 = default;
					Timeline timeline6 = default;
					Timeline timeline = default;
					int num3 = default;
					while (true)
					{
						Timeline timeline4;
						int num5;
						Timeline timeline7;
						int num8;
						Timeline timeline5;
						int num6;
						switch (num2)
						{
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cd;
						case 14:
							timeline4 = newTimeline;
							num5 = ExprUtility.Xor((-2097817526), (-2097817525));
							if (TraceRt.On)
							{
								num4 = num5;
								timeline3 = timeline4;
								num2 = 10;
								continue;
							}
							goto IL_0400;
						case 8:
							if (((Timeline)(timeline2)).isActive)
							{
								num2 = 6;
								continue;
							}
							goto IL_02ec;
						case 9:
						{
							Timeline timeline8 = newTimeline;
							SerializableUnit serializableUnit = new SerializableUnit();
							((SerializableUnit)(serializableUnit)).Unit = (Unit)(unit);
							((Timeline)(timeline8)).SetContext((IActor)(serializableUnit), (((byte)(1))) != 0);
							((Timeline)(newTimeline)).SetGraph((Graph)(graph));
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(unit)).DomainScene();
							Evt_TimelinePreInitialize evt_TimelinePreInitialize = new Evt_TimelinePreInitialize
							{
								UnitId = ((Unit)(unit)).LogicId
							};
							((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_TimelinePreInitialize*)((UIntPtr)(&evt_TimelinePreInitialize)));
							((Timeline)(newTimeline)).PreInitializeForPlayback((((byte)(1))) != 0);
							timeline7 = newTimeline;
							num8 = 0;
							if (TraceRt.On)
							{
								num7 = num8;
								timeline6 = timeline7;
								num2 = 12;
								continue;
							}
							goto IL_0420;
						}
						case 12:
							timeline7 = timeline6;
							num8 = TraceRt.WI((num7), (78944202));
							goto IL_0420;
						case 3:
							timeline6.Fail = (byte)num7 != 0;
							((TimelineComponent)(self)).ActiveTimeline = (Timeline)(newTimeline);
							eTTask = ((ETTask)(((Timeline)(((TimelineComponent)(self)).ActiveTimeline)).PlayAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00cd;
						case 7:
							if (((Timeline)(newTimeline)).isActive)
							{
								num2 = 14;
								continue;
							}
							goto IL_00f7;
						case 2:
							timeline5 = timeline;
							num6 = TraceRt.WI((num3), (ExprUtility.Add((-368611370), (511676599))));
							goto IL_03e0;
						case 6:
							timeline5 = timeline2;
							num6 = ExprUtility.Xor((-2097817526), (-2097817525));
							if (TraceRt.On)
							{
								num3 = num6;
								timeline = timeline5;
								num2 = 2;
								continue;
							}
							goto IL_03e0;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(TimelineComponentSystem.<PlayTimeline>d__5*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 10:
							timeline4 = timeline3;
							num5 = TraceRt.WI((num4), (214309375));
							goto IL_0400;
						case 0:
							timeline3.Fail = (byte)num4 != 0;
							((Timeline)(newTimeline)).Stop((Timeline.StopMode)(ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_00f7;
						default:
							unit = ((Entity)(self)).GetParent<Unit>();
							((TimelineComponent)(self)).OverrideEffectJsonPath = (string)(overrideEffectJsonPath);
							timeline2 = ((TimelineComponent)(self)).ActiveTimeline;
							if (timeline2 != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_02ec;
						case 13:
							timeline.Fail = (byte)num3 != 0;
							((Timeline)(timeline2)).Stop((Timeline.StopMode)(ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_02ec;
						case 11:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (newTimeline.Fail ? 1 : 0) == 0;
								break;
							}
							IL_02ec:
							num2 = 7;
							continue;
							IL_03e0:
							num3 = num6;
							timeline = timeline5;
							num2 = 13;
							continue;
							IL_00f7:
							num2 = 9;
							continue;
							IL_00cd:
							num2 = 11;
							continue;
							IL_0400:
							num4 = num5;
							timeline3 = timeline4;
							num2 = 0;
							continue;
							IL_0420:
							num7 = num8;
							timeline6 = timeline7;
							num2 = 3;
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

		[EntitySystem]
		private static void Reset(this TimelineComponent self)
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
				((TimelineComponent)(self)).ActiveTimeline = (Timeline)(null);
				((TimelineComponent)(self)).OverrideEffectJsonPath = (string)(null);
				return;
			}
			TraceRt.E0((31515212));
			goto IL_002f;
		}

		[LogTrackIgnore]
		public static void TriggerExitActions(this TimelineComponent self)
		{
			switch (0)
			{
			}
			List<System.Action>.Enumerator enumerator = self.exitActions.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0056:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							goto end_IL_002e;
						}
						enumerator.Current();
						goto IL_0056;
						continue;
						end_IL_002e:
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
			switch (0)
			{
			}
			self.exitActions.Clear();
		}

		[LogTrackIgnore]
		public static void AddExitActions(this TimelineComponent self, System.Action action)
		{
			self.exitActions.Add(action);
		}

		[LogTrackIgnore]
		public static void PreEnterFrame(this TimelineComponent self, FP fixedDeltaTime)
		{
			int num = 6;
			Timeline timeline3 = default;
			Timeline timeline4 = default;
			Timeline timeline = default;
			FP fP = default;
			while (true)
			{
				Timeline timeline2;
				FP fP2;
				switch (num)
				{
				case 4:
					timeline2 = timeline3;
					fP2 = (0);
					goto IL_00e9;
				case 3:
					if (!((Timeline)(timeline4)).isWillActive)
					{
						num = 0;
						break;
					}
					goto IL_0080;
				case 2:
				{
					Timeline timeline5 = timeline4;
					if (!((Timeline)(timeline4)).isWillActive)
					{
						timeline3 = timeline5;
						num = 5;
					}
					else
					{
						timeline3 = timeline5;
						num = 4;
					}
					break;
				}
				case 1:
					if (((Timeline)(timeline4)).isPaused)
					{
						return;
					}
					num = 3;
					break;
				case 0:
					if (!((Timeline)(timeline4)).isActive)
					{
						return;
					}
					goto IL_0080;
				default:
					timeline4 = ((TimelineComponent)(self)).ActiveTimeline;
					if (timeline4 == null)
					{
						return;
					}
					num = 1;
					break;
				case 5:
					timeline2 = timeline3;
					fP2 = fixedDeltaTime;
					goto IL_00e9;
				case 7:
					{
						((Timeline)(timeline)).PreUpdateCutscene((fP));
						return;
					}
					IL_00e9:
					fP = fP2;
					timeline = timeline2;
					num = 7;
					break;
					IL_0080:
					num = 2;
					break;
				}
			}
		}

		[LogTrackIgnore]
		public unsafe static void EnterFrame(this TimelineComponent self, FP fixedDeltaTime)
		{
			int num = 6;
			Timeline timeline = default;
			Unit unit = default;
			BattleExecutionContext battleExecutionContext = default;
			Evt_TLTickFinish evt_TLTickFinish = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((Timeline)(timeline)).isPaused)
					{
						return;
					}
					num = 9;
					break;
				case 5:
				{
					FP fP = ((((Timeline)(timeline)).currentTime) + (fixedDeltaTime)) / (EngineTime.fixedDeltaTime_Orignal);
					bool flag = ((FP*)((nint)(&fP)))->AsInt() > ((Timeline)(timeline)).currentFrame;
					((Timeline)(timeline)).UpdateCutscene((fixedDeltaTime), ((flag ? ((byte)1) : ((byte)0))) != 0);
					TimelineComponentSystem.PublishTimelineTick((TimelineComponent)(self), (Unit)(unit), (Timeline)(timeline), ((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0295;
				}
				case 10:
					timeline = ((TimelineComponent)(self)).ActiveTimeline;
					if (timeline != null)
					{
						num = 4;
						break;
					}
					return;
				case 1:
					((BattleEventBus)(((BattleExecutionContext)(battleExecutionContext)).Events)).Publish((evt_TLTickFinish));
					return;
				case 0:
				{
					Evt_TimelineStart evt_TimelineStart = new Evt_TimelineStart
					{
						Unit = unit,
						Timeline = timeline
					};
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (evt_TimelineStart));
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(unit)).DomainScene();
					Evt_TimelineStartView evt_TimelineStartView = new Evt_TimelineStartView
					{
						UnitId = ((Unit)(unit)).LogicId
					};
					((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_TimelineStartView*)((UIntPtr)(&evt_TimelineStartView)));
					((Timeline)(timeline)).Play();
					TimelineComponentSystem.PublishTimelineTick((TimelineComponent)(self), (Unit)(unit), (Timeline)(timeline), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0295;
				}
				case 3:
					if (((Timeline)(timeline)).isWillActive)
					{
						num = 0;
						break;
					}
					goto IL_0295;
				case 8:
					((TimelineComponent)(self)).bInTick = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					evt_TLTickFinish = new Evt_TLTickFinish
					{
						unit = unit
					};
					if (battleExecutionContext != null)
					{
						num = 7;
						break;
					}
					goto IL_0054;
				case 9:
					((TimelineComponent)(self)).bInTick = (((byte)(1))) != 0;
					num = ((!((Timeline)(timeline)).isActive) ? 3 : 5);
					break;
				default:
					unit = ((Entity)(self)).GetParent<Unit>();
					battleExecutionContext = ((Entity)(unit)).BattleContext();
					if (!((Unit)(unit)).bHost)
					{
						num = 10;
						break;
					}
					return;
				case 7:
					if (((BattleEventBus)(((BattleExecutionContext)(battleExecutionContext)).Events)).HasListeners<Evt_TLTickFinish>())
					{
						num = 1;
						break;
					}
					goto IL_0054;
				case 2:
					{
						((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).FireEvent((evt_TLTickFinish));
						return;
					}
					IL_0054:
					num = 2;
					break;
					IL_0295:
					num = 8;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayTimeline>d__5))]
		public unsafe static ETTask<bool> PlayTimeline(this TimelineComponent self, Graph graph, Timeline newTimeline, string overrideEffectJsonPath = null)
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
			{
				<PlayTimeline>d__5 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
				obj.self = self;
				obj.graph = graph;
				obj.newTimeline = newTimeline;
				obj.overrideEffectJsonPath = overrideEffectJsonPath;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(TimelineComponentSystem.<PlayTimeline>d__5*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((456249758));
			goto IL_0029;
		}

		[LogTrackIgnore]
		private unsafe static void PublishTimelineTick(TimelineComponent self, Unit unit, Timeline timeline, bool changeFrame)
		{
			int num = 2;
			EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_TimelineTick reference3 = default;
			EventSystem eventSystem6 = default;
			Scene scene6 = default;
			ref Evt_TimelineTick reference5 = default;
			UnitTimeComponent unitTimeComponent = default;
			EventSystem eventSystem8 = default;
			Scene scene8 = default;
			ref Evt_TimelineTick reference6 = default;
			FP logicFixedTime = default;
			Evt_TimelineTick evt_TimelineTick = default;
			EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_TimelineTick reference = default;
			int cutBlend = default;
			while (true)
			{
				EventSystem eventSystem3;
				Scene scene3;
				ref Evt_TimelineTick reference2;
				int num2;
				EventSystem eventSystem5;
				Scene scene5;
				ref Evt_TimelineTick reference4;
				FP fP;
				EventSystem eventSystem7;
				Scene scene7;
				ref Evt_TimelineTick reference7;
				switch (num)
				{
				case 1:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference2 = ref reference3;
					num2 = 1;
					goto IL_01a6;
				case 3:
					eventSystem5 = eventSystem6;
					scene5 = scene6;
					reference4 = ref reference5;
					fP = ((UnitTimeComponent)(unitTimeComponent)).FixedTime;
					goto IL_0160;
				case 4:
					eventSystem7 = eventSystem4;
					scene7 = scene4;
					reference7 = ref reference3;
					if (!((Unit)(unit)).Freeze)
					{
						reference3 = ref reference7;
						scene4 = scene7;
						eventSystem4 = eventSystem7;
						num = 6;
						continue;
					}
					goto IL_0195;
				case 7:
					eventSystem7 = eventSystem8;
					scene7 = scene8;
					reference6.logicFixedTime = logicFixedTime;
					evt_TimelineTick.OverrideEffectJsonPath = ((TimelineComponent)(self)).OverrideEffectJsonPath;
					reference7 = ref evt_TimelineTick;
					if (!((Unit)(unit)).WillFreeze)
					{
						reference3 = ref reference7;
						scene4 = scene7;
						eventSystem4 = eventSystem7;
						num = 4;
						continue;
					}
					goto IL_0195;
				case 5:
					eventSystem5 = eventSystem6;
					scene5 = scene6;
					reference4 = ref reference5;
					fP = FP.Zero;
					goto IL_0160;
				case 6:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference2 = ref reference3;
					num2 = (((Unit)(unit)).InForceTick ? 1 : 0);
					goto IL_01a6;
				case 0:
					{
						EventSystem eventSystem = eventSystem2;
						Scene scene = scene2;
						reference.CutBlend = (byte)cutBlend != 0;
						((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_TimelineTick*)((UIntPtr)(&evt_TimelineTick)));
						return;
					}
					IL_01a6:
					cutBlend = num2;
					reference = ref reference2;
					scene2 = scene3;
					eventSystem2 = eventSystem3;
					num = 0;
					continue;
					IL_0195:
					reference3 = ref reference7;
					scene4 = scene7;
					eventSystem4 = eventSystem7;
					num = 1;
					continue;
					IL_0160:
					logicFixedTime = fP;
					reference6 = ref reference4;
					scene8 = scene5;
					eventSystem8 = eventSystem5;
					num = 7;
					continue;
				}
				EventSystem eventSystem9 = Singleton<EventSystem>.Instance;
				Scene scene9 = ((Entity)(self)).DomainScene();
				evt_TimelineTick = new Evt_TimelineTick
				{
					unit = unit,
					UnitId = ((Unit)(unit)).LogicId,
					timeline = timeline,
					changeFrame = changeFrame,
					presentationTime = ((Timeline)(timeline)).currentTime
				};
				UnitTimeComponent unitTimeComponent2 = ((Entity)(unit)).GetComponent<UnitTimeComponent>();
				if (unitTimeComponent2 == null)
				{
					unitTimeComponent = unitTimeComponent2;
					reference5 = ref evt_TimelineTick;
					scene6 = scene9;
					eventSystem6 = eventSystem9;
					num = 5;
				}
				else
				{
					unitTimeComponent = unitTimeComponent2;
					reference5 = ref evt_TimelineTick;
					scene6 = scene9;
					eventSystem6 = eventSystem9;
					num = 3;
				}
			}
		}

		public static bool IsTimelineActive(this TimelineComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((Timeline)(((TimelineComponent)(self)).ActiveTimeline)).isActive;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((((TimelineComponent)(self)).ActiveTimeline != null) ? 2 : 0);
			}
		}
	}
}
