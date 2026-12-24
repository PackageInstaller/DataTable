namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class LogicUpdateEvent : AEvent<Evt_UnityUpdate>
	{
		protected unsafe override void Run(Scene scene, Evt_UnityUpdate evt)
		{
			int num = 2;
			Scene scene2 = default;
			BattleViewWorldComponent battleViewWorldComponent = default;
			VGameAudioManager vGameAudioManager2 = default;
			FP fP2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((NetworkComponent)(((Entity)(scene)).GetComponent<NetworkComponent>())).Update();
					BattleWorkerPump.Update((Scene)(scene2));
					battleViewWorldComponent = UnitViewRegistry.Current;
					if (battleViewWorldComponent != null)
					{
						num = 3;
						break;
					}
					goto IL_00aa;
				case 8:
				{
					VGameAudioManager vGameAudioManager = VGameAudioManager.Instance;
					if (vGameAudioManager == null)
					{
						vGameAudioManager2 = vGameAudioManager;
						num = 0;
					}
					else
					{
						vGameAudioManager2 = vGameAudioManager;
						num = 4;
					}
					break;
				}
				case 5:
					if (!BattleWorldView.IsExternallyPaused((BattleExecutionContext)(BattleAPI.ExecutionContext((Scene)(scene2)))))
					{
						num = 7;
						break;
					}
					goto IL_00aa;
				case 0:
					num = 6;
					break;
				case 4:
					((VGameAudioManager)(vGameAudioManager2)).Update();
					goto case 0;
				case 7:
				{
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.ReadFrame((Scene)(scene2));
					FP fP = LogicUpdateEvent.PresentationDeltaTime((Scene)(scene2), (BattleWorldSnapshot)(battleWorldSnapshot), out *(FP*)((UIntPtr)(&fP2)));
					((BattleViewWorldComponent)(battleViewWorldComponent)).UpdateTime((BattleWorldSnapshot)(battleWorldSnapshot), (fP), (fP2));
					goto IL_00aa;
				}
				case 3:
					if (!((Entity)(battleViewWorldComponent)).IsDisposed)
					{
						num = 5;
						break;
					}
					goto IL_00aa;
				default:
					scene2 = ((Scene)(scene)).CurrentScene();
					if (scene2 == null)
					{
						return;
					}
					num = 1;
					break;
				case 6:
					{
						BattleTurnResComponentSystem.Tick((Scene)(scene2));
						BattleCutsceneStreaming.Tick((Scene)(scene2));
						return;
					}
					IL_00aa:
					num = 8;
					break;
				}
			}
		}

		internal unsafe static FP PresentationDeltaTime(Scene currentScene)
		{
			TraceRt.ViewEnter((342712130));
			BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(currentScene));
			TraceRt.ViewExit();
			FP fP = default;
			return LogicUpdateEvent.PresentationDeltaTime((Scene)(currentScene), (BattleWorldSnapshot)(battleWorldSnapshot), out *(FP*)((UIntPtr)(&fP)));
		}

		private unsafe static FP PresentationDeltaTime(Scene currentScene, BattleWorldSnapshot snapshot, out FP interpolationWindow)
		{
			int num = 0;
			long num2 = default;
			long num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					interpolationWindow = EngineTime.fixedDeltaTime;
					return EngineTime.deltaTime;
				default:
					num = (LogicUpdateEvent.TryPresentationStep((Scene)(currentScene), (BattleWorldSnapshot)(snapshot), out *(long*)((UIntPtr)(&num2)), out *(long*)((UIntPtr)(&num3))) ? 1 : 2);
					break;
				case 1:
				{
					FP fP = FP.FromRaw((num2));
					FP fP2 = FP.FromRaw((num3));
					interpolationWindow = TSMath.Max((fP2), (fP));
					return (((ET.Game.deltaTime)) * (fP)) / (fP2);
				}
				}
			}
		}

		internal unsafe static FP PresentationTimeScale(Scene currentScene)
		{
			int num = 0;
			long num2 = default;
			long num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return EngineTime.timeScale;
				case 2:
					return (FP.FromRaw((num2))) / (FP.FromRaw((num3)));
				}
				TraceRt.ViewEnter((791281));
				BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(currentScene));
				TraceRt.ViewExit();
				num = ((!LogicUpdateEvent.TryPresentationStep((Scene)(currentScene), (BattleWorldSnapshot)(battleWorldSnapshot), out *(long*)((UIntPtr)(&num2)), out *(long*)((UIntPtr)(&num3)))) ? 1 : 2);
			}
		}

		internal static FP PresentationFixedDeltaTime(Scene currentScene)
		{
			int num;
			if (currentScene != null)
			{
				num = 1;
				goto IL_0008;
			}
			object obj = null;
			goto IL_00de;
			IL_0008:
			BattleWorldSnapshot battleWorldSnapshot = default;
			object obj2 = default;
			BattleExecutionContext battleExecutionContext = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					battleWorldSnapshot = (BattleWorldSnapshot)obj2;
					if (battleWorldSnapshot != null)
					{
						num = 2;
						continue;
					}
					goto IL_0067;
				case 0:
					return FP.FromRaw((((BattleWorldSnapshot)(battleWorldSnapshot)).FixedDeltaRaw));
				case 5:
					return EngineTime.fixedDeltaTime;
				case 6:
					battleExecutionContext = BattleAPI.ExecutionContext((Scene)(currentScene));
					num = ((battleExecutionContext != null) ? 3 : 5);
					continue;
				case 2:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).OriginalFixedDeltaRaw != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_0067;
				case 3:
					{
						return FP.FromRaw((((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(battleExecutionContext)).Clock)).Logic)).CurrentFixedDeltaRaw));
					}
					IL_0067:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.ViewEnter((331699621));
			obj = BattleWorldView.Read((Scene)(currentScene));
			TraceRt.ViewExit();
			goto IL_00de;
			IL_00de:
			obj2 = obj;
			num = 4;
			goto IL_0008;
		}

		private static bool TryPresentationStep(Scene currentScene, BattleWorldSnapshot snapshot, out long stepRaw, out long originalRaw)
		{
			int num = 5;
			ref long reference3 = default;
			long num3 = default;
			BattleExecutionContext battleExecutionContext = default;
			ref long reference2 = default;
			while (true)
			{
				ref long reference;
				long num2;
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 4:
					if (((BattleWorldSnapshot)(snapshot)).OriginalFixedDeltaRaw != 0L)
					{
						num = 3;
						break;
					}
					goto IL_0062;
				case 2:
					if (originalRaw == 0L)
					{
						goto IL_00a1;
					}
					num = 8;
					break;
				case 3:
					stepRaw = ((BattleWorldSnapshot)(snapshot)).FixedDeltaRaw;
					originalRaw = ((BattleWorldSnapshot)(snapshot)).OriginalFixedDeltaRaw;
					return (byte)(1) != 0;
				case 9:
					reference3 = num3;
					if (battleExecutionContext != null)
					{
						num = 2;
						break;
					}
					goto IL_00a1;
				case 1:
					reference = ref reference2;
					num2 = 0;
					goto IL_015b;
				case 0:
					battleExecutionContext = BattleAPI.ExecutionContext((Scene)(currentScene));
					if (battleExecutionContext == null)
					{
						reference2 = ref originalRaw;
						num = 1;
					}
					else
					{
						reference2 = ref originalRaw;
						num = 7;
					}
					break;
				default:
					stepRaw = 0;
					originalRaw = ExprUtility.Multiply((-1691519837), (0));
					if (snapshot != null)
					{
						num = 4;
						break;
					}
					goto IL_0062;
				case 7:
					reference = ref reference2;
					num2 = ((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(battleExecutionContext)).Clock)).Logic)).OriginalFixedDeltaRaw;
					goto IL_015b;
				case 8:
					{
						stepRaw = ((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(battleExecutionContext)).Clock)).Logic)).CurrentFixedDeltaRaw;
						return (byte)(1) != 0;
					}
					IL_00a1:
					num = 6;
					break;
					IL_0062:
					num = 0;
					break;
					IL_015b:
					num3 = num2;
					reference3 = ref reference;
					num = 9;
					break;
				}
			}
		}
	}
}
