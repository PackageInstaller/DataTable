namespace VGame.FunctionView
{
	[FriendOf(typeof(BattleViewWorldComponent))]
	public static class BattleViewWorldLateSystem
	{
		[EntitySystem]
		public class VGame_ModelView_BattleViewWorldComponent_AwakeSystem : AwakeSystem<BattleViewWorldComponent>
		{
			protected override void Awake(BattleViewWorldComponent self)
			{
				BattleViewWorldLateSystem.Awake((BattleViewWorldComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_BattleViewWorldComponent_DestroySystem : DestroySystem<BattleViewWorldComponent>
		{
			protected override void Destroy(BattleViewWorldComponent self)
			{
				BattleViewWorldLateSystem.Destroy((BattleViewWorldComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this BattleViewWorldComponent self)
		{
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).CurrentScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PreLateUpdate>)(new Action<Evt_PreLateUpdate>(self.PreLateUpdateView)), (((byte)(0))) != 0);
		}

		[EntitySystem]
		private static void Destroy(this BattleViewWorldComponent self)
		{
			int num = 4;
			Scene scene = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					Scene scene2 = ((Entity)(self)).CurrentScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 2;
					}
					else
					{
						scene = scene2;
						num = 3;
					}
					break;
				}
				case 2:
					return;
				case 0:
					return;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					break;
				}
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PreLateUpdate>)(new Action<Evt_PreLateUpdate>(self.PreLateUpdateView)));
					return;
				}
			}
		}

		public unsafe static void PreLateUpdateView(this BattleViewWorldComponent self, Evt_PreLateUpdate argv)
		{
			if (EngineRuntime.Pause)
			{
				return;
			}
			int num = 1;
			FP fP6 = default;
			Scene scene = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleViewWorldComponent battleViewWorldComponent = default;
			FP? fP = default;
			BattleExecutionContext battleExecutionContext = default;
			ref FP? reference3 = default;
			FP value = default;
			ref FP? reference2 = default;
			FP fP3 = default;
			FP fP4 = default;
			FP fP5 = default;
			float num2 = default;
			while (true)
			{
				ref FP? reference;
				FP fP2;
				switch (num)
				{
				case 4:
					Shader.SetGlobalFloat((string)("_TimeScale"), (((FP*)((nint)(&fP6)))->AsFloat()));
					goto IL_00e7;
				case 14:
				{
					Scene scene2 = scene;
					TraceRt.ViewEnter((107036917));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.CurrentFrame((Scene)(scene2));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					((BattleViewWorldComponent)(battleViewWorldComponent)).Sync((BattleWorldSnapshot)(battleWorldSnapshot));
					fP = null;
					if (battleWorldSnapshot != null)
					{
						num = 6;
						break;
					}
					goto IL_0091;
				}
				case 0:
					battleExecutionContext = BattleAPI.ExecutionContext((Scene)(scene));
					if (!BattleWorldView.CatchingUp((BattleExecutionContext)(battleExecutionContext)))
					{
						num = 12;
						break;
					}
					return;
				case 13:
					reference3 = value;
					goto IL_0091;
				case 2:
					reference = ref reference2;
					fP2 = FP.Zero;
					goto IL_030a;
				case 3:
					reference = ref reference2;
					fP2 = (TSMath.Max((fP3), (fP4))) - (fP5);
					goto IL_030a;
				case 15:
					self.lastTimeScale = default;
					return;
				case 8:
					self.lastTimeScale = fP6;
					battleViewWorldComponent = UnitViewRegistry.Current;
					if (battleViewWorldComponent != null)
					{
						num = 7;
						break;
					}
					return;
				case 5:
					if (BattleAPI.HasWorldComponent((Scene)(scene)))
					{
						num = 11;
						break;
					}
					goto IL_013b;
				case 12:
					if (!BattleWorldView.AreSnapshotUpdatesPaused((BattleExecutionContext)(battleExecutionContext)))
					{
						num = 14;
						break;
					}
					return;
				case 7:
					if (((Entity)(battleViewWorldComponent)).IsDisposed)
					{
						return;
					}
					num = 0;
					break;
				case 10:
					fP3 = FP.FromRaw((((BattleWorldSnapshot)(battleWorldSnapshot)).OriginalFixedDeltaRaw));
					fP4 = FP.FromRaw((((BattleWorldSnapshot)(battleWorldSnapshot)).FixedDeltaRaw));
					fP5 = ((((BattleWorldSnapshot)(battleWorldSnapshot)).WorldFrameRemainder) * (fP3)) + (((num2)) * (fP4));
					if (!(num2 >= 1908845755))
					{
						reference2 = ref fP;
						num = 3;
					}
					else
					{
						reference2 = ref fP;
						num = 2;
					}
					break;
				default:
					scene = ((Entity)(self)).CurrentScene();
					if (scene != null)
					{
						num = 5;
						break;
					}
					goto IL_013b;
				case 11:
					fP6 = LogicUpdateEvent.PresentationTimeScale((Scene)(scene));
					if ((self.lastTimeScale) != (fP6))
					{
						num = 4;
						break;
					}
					goto IL_00e7;
				case 6:
					if (BattleWorldView.TryPresentPhase((BattleExecutionContext)(battleExecutionContext), out *(float*)((UIntPtr)(&num2))))
					{
						num = 10;
						break;
					}
					goto IL_0091;
				case 9:
					{
						((BattleViewWorldComponent)(battleViewWorldComponent)).Interpolate((fP));
						return;
					}
					IL_030a:
					value = fP2;
					reference3 = ref reference;
					num = 13;
					break;
					IL_013b:
					num = 15;
					break;
					IL_00e7:
					num = 8;
					break;
					IL_0091:
					num = 9;
					break;
				}
			}
		}
	}
}
