namespace VGame.Battle.API
{
	public static class BattleAPI
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass154_0
		{
			public BattleWorldChannel channel;

			public bool enemy;

			internal void <RequestBonusScenes>b__0()
			{
				((BattleWorldChannel)(channel)).RequestBonusScenes(((enemy ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public Scene scene;

			public int unitId;

			public int teamId;

			public string res;

			public int soundId;

			internal void <PlayHurtEffect>b__0()
			{
				BattleAPI.PlayHurtEffect((Scene)(scene), (unitId), (teamId), (string)(res), (soundId));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterPreBattle>d__113 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene battleScene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 8 : 6);
					Scene scene2 = default;
					ETTask eTTask = default;
					BattleScriptComponent battleScriptComponent = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						BattleExternalLogic battleExternalLogic;
						switch (num2)
						{
						case 0:
							Log.Error((string)("非法调用战斗接口"));
							break;
						case 9:
						{
							Scene scene3 = battleScene;
							if (scene3 == null)
							{
								scene2 = scene3;
								num2 = 7;
							}
							else
							{
								scene2 = scene3;
								num2 = 3;
							}
							continue;
						}
						case 3:
							obj = ((Entity)(scene2)).GetComponent<BattleScriptComponent>();
							goto IL_01fc;
						case 1:
						{
							Scene scene4 = battleScene;
							battleExternalLogic = new BattleExternalLogic
							{
								Kind = (EBattleExternalLogicKind)23
							};
							BattleAPI.Post((Scene)(scene4), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
							eTTask = ((ETTask)(((BattleScriptComponent)(battleScriptComponent)).TriggerAIAsync((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0076;
						}
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0076;
						case 5:
							battleScriptComponent = (BattleScriptComponent)obj2;
							if (battleScriptComponent == null)
							{
								break;
							}
							num2 = 1;
							continue;
						default:
							num2 = ((!BattleAPI.IsEnableBattleAPI((BattleWorldSnapshot)(BattleWorldView.Read((Scene)(battleScene))))) ? 0 : 9);
							continue;
						case 7:
							obj = null;
							goto IL_01fc;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(BattleAPI.<EnterPreBattle>d__113*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								Scene scene = battleScene;
								battleExternalLogic = new BattleExternalLogic
								{
									Kind = (EBattleExternalLogicKind)(24)
								};
								BattleAPI.Post((Scene)(scene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
								break;
							}
							IL_01fc:
							obj2 = obj;
							num2 = 5;
							continue;
							IL_0076:
							num2 = 4;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitPvpLoadingBarrier>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Scene battleScene;

			public BattleStateComponent battleState;

			public int localRoleIndex;

			private BattlePlayerComponent <battlePlayerComp>5__2;

			private int <i>5__3;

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
					int num2 = ((num != 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ad;
						case 4:
							eTTask = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitAsync((1000), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_01ad;
						default:
							<battlePlayerComp>5__2 = ((Entity)(battleScene)).GetComponent<BattlePlayerComponent>();
							<i>5__3 = 0;
							goto IL_01d1;
						case 2:
							if (!((BattlePlayerComponent)(<battlePlayerComp>5__2)).LoadingFinish)
							{
								num2 = 8;
								continue;
							}
							goto IL_011f;
						case 3:
							((BattlePlayerComponent)(<battlePlayerComp>5__2)).LoadingFinish = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 8:
							if (((BattleStateComponent)(battleState)).IsFrameSyncRemoteBarrierComplete((HashSet<int>)(((BattlePlayerComponent)(<battlePlayerComp>5__2)).LoadingPlayerSet), (localRoleIndex)))
							{
								goto IL_011f;
							}
							num2 = 4;
							continue;
						case 9:
							num2 = ((<i>5__3 < ExprUtility.Xor((597055633), (597055631))) ? 2 : 7);
							continue;
						case 6:
						{
							((ETTask)(eTTask)).GetResult();
							int num3 = <i>5__3;
							<i>5__3 = num3 + (1);
							goto IL_01d1;
						}
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(BattleAPI.<WaitPvpLoadingBarrier>d__16*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 7:
							{
								flag = ((BattlePlayerComponent)(<battlePlayerComp>5__2)).LoadingFinish;
								break;
							}
							IL_01d1:
							num2 = 9;
							continue;
							IL_01ad:
							num2 = 6;
							continue;
							IL_011f:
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
					<battlePlayerComp>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<battlePlayerComp>5__2 = null;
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

		[StaticField]
		[ThreadStatic]
		private static int bbUnitId;

		[StaticField]
		[ThreadStatic]
		private static string bbKey;

		[StaticField]
		[ThreadStatic]
		private static bool bbPositive;

		[StaticField]
		private static readonly System.Action readBlackboardAction = ReadBlackboard;

		public static void PlayHurtEffect(int unitId, int teamId, string res, int soundId)
		{
			int num = 5;
			<>c__DisplayClass4_0 obj3 = default;
			object scene = default;
			<>c__DisplayClass4_0 obj = default;
			<>c__DisplayClass4_0 obj5 = default;
			BattleExecutionContext battleExecutionContext = default;
			IBattleWorldOutput battleWorldOutput = default;
			<>c__DisplayClass4_0 obj6 = default;
			while (true)
			{
				<>c__DisplayClass4_0 obj4;
				object obj2;
				switch (num)
				{
				case 3:
					obj3.scene = (Scene)scene;
					if (obj.scene != null)
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					obj4 = obj5;
					obj2 = null;
					goto IL_0151;
				case 7:
				{
					<>c__DisplayClass4_0 obj7 = obj5;
					IBattleWorldOutput battleWorldOutput2 = ((BattleExecutionContext)(battleExecutionContext)).World;
					if (battleWorldOutput2 == null)
					{
						battleWorldOutput = battleWorldOutput2;
						obj6 = obj7;
						num = 6;
					}
					else
					{
						battleWorldOutput = battleWorldOutput2;
						obj6 = obj7;
						num = 4;
					}
					continue;
				}
				case 4:
					obj4 = obj6;
					obj2 = ((IBattleWorldOutput)(battleWorldOutput)).Scene;
					goto IL_0151;
				case 6:
					obj4 = obj6;
					obj2 = null;
					goto IL_0151;
				case 0:
					((IBattleWorkerBridge)(BattleThreadHostGate.Bridge)).PostDebugAction((BattleExecutionContext)(battleExecutionContext), (System.Action)(new System.Action(obj.<PlayHurtEffect>b__0)), (((byte)(0))) != 0);
					return;
				case 1:
					{
						if (!string.IsNullOrEmpty(obj.res))
						{
							num = 0;
							continue;
						}
						return;
					}
					IL_0151:
					scene = obj2;
					obj3 = obj4;
					num = 3;
					continue;
				}
				obj = new <>c__DisplayClass4_0();
				obj.unitId = unitId;
				obj.teamId = teamId;
				obj.res = res;
				obj.soundId = soundId;
				battleExecutionContext = BattleExecutionContext.Current;
				<>c__DisplayClass4_0 obj8 = obj;
				if (battleExecutionContext == null)
				{
					obj5 = obj8;
					num = 2;
				}
				else
				{
					obj5 = obj8;
					num = 7;
				}
			}
		}

		private unsafe static void PlayHurtEffect(Scene scene, int unitId, int teamId, string res, int soundId)
		{
			object obj;
			int num;
			if (unitId == 0)
			{
				if (teamId == 0)
				{
					obj = null;
					goto IL_00d6;
				}
				num = 1;
			}
			else
			{
				num = 2;
			}
			goto IL_0008;
			IL_00d6:
			object obj2 = obj;
			num = 4;
			goto IL_0008;
			IL_0008:
			TeamComponent teamComponent2 = default;
			Scene scene2 = default;
			Evt_HurtHitEffect evt_HurtHitEffect = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					obj = ((TeamComponent)(teamComponent2)).GetTeamByTeamID((teamId));
					break;
				case 4:
					if (BattlePresentationTaskInputs.TryReadHurtEffect((Entity)(obj2), (string)(res), out *(Scene*)((UIntPtr)(&scene2)), out *(Evt_HurtHitEffect*)((UIntPtr)(&evt_HurtHitEffect))))
					{
						num = 5;
						continue;
					}
					return;
				case 2:
					obj = BattleDebugAPI.GetUnit((Entity)(scene), (unitId));
					break;
				case 0:
					obj = null;
					break;
				default:
				{
					TeamComponent teamComponent = ((Entity)(scene)).GetComponent<TeamComponent>();
					if (teamComponent == null)
					{
						teamComponent2 = teamComponent;
						num = 0;
					}
					else
					{
						teamComponent2 = teamComponent;
						num = 3;
					}
					continue;
				}
				case 5:
					evt_HurtHitEffect.EffectSoundId = soundId;
					((EventSystem)(Singleton<EventSystem>.Instance)).PublishPresentation((Scene)(scene2), in *(Evt_HurtHitEffect*)((UIntPtr)(&evt_HurtHitEffect)));
					return;
				}
				break;
			}
			goto IL_00d6;
		}

		public static bool BlackboardPositive(int unitId, string key)
		{
			int num = 3;
			object obj2 = default;
			IBattleWorldOutput battleWorldOutput = default;
			BattleExecutionContext battleExecutionContext = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 2:
					num = ((obj2 == null) ? 5 : 1);
					break;
				case 6:
					obj = ((IBattleWorldOutput)(battleWorldOutput)).Scene;
					goto IL_00ac;
				case 4:
				{
					IBattleWorldOutput battleWorldOutput2 = ((BattleExecutionContext)(battleExecutionContext)).World;
					if (battleWorldOutput2 == null)
					{
						battleWorldOutput = battleWorldOutput2;
						num = 0;
					}
					else
					{
						battleWorldOutput = battleWorldOutput2;
						num = 6;
					}
					break;
				}
				default:
					battleExecutionContext = BattleExecutionContext.Current;
					if (battleExecutionContext == null)
					{
						obj = null;
						goto IL_00ac;
					}
					num = 4;
					break;
				case 0:
					obj = null;
					goto IL_00ac;
				case 1:
					{
						bbUnitId = unitId;
						bbKey = key;
						bbPositive = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						try
						{
							switch (0)
							{
							default:
								BattleDebugAPI.RunDirect((BattleExecutionContext)(battleExecutionContext), (string)("BlackboardPositive"), (System.Action)(readBlackboardAction), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								return bbPositive;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								bbUnitId = 0;
								bbKey = null;
								break;
							}
						}
					}
					IL_00ac:
					obj2 = obj;
					num = 2;
					break;
				}
			}
		}

		private static void ReadBlackboard()
		{
			int num = 6;
			BattleExecutionContext battleExecutionContext = default;
			IBattleWorldOutput battleWorldOutput2 = default;
			Unit unit = default;
			Unit unit2 = default;
			object obj2 = default;
			int num3 = default;
			BlackboardComponent blackboardComponent = default;
			string text = default;
			object obj4 = default;
			int num2 = default;
			while (true)
			{
				object obj3;
				int num4;
				object obj;
				switch (num)
				{
				case 9:
				{
					IBattleWorldOutput battleWorldOutput = ((BattleExecutionContext)(battleExecutionContext)).World;
					if (battleWorldOutput == null)
					{
						battleWorldOutput2 = battleWorldOutput;
						num = 13;
					}
					else
					{
						battleWorldOutput2 = battleWorldOutput;
						num = 12;
					}
					continue;
				}
				case 2:
				{
					Unit obj5 = ((Entity)(unit)).GetRelativeEntity((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as Unit;
					if (obj5 == null)
					{
						unit2 = obj5;
						num = 11;
					}
					else
					{
						unit2 = obj5;
						num = 4;
					}
					continue;
				}
				case 8:
					unit = BattleDebugAPI.GetUnit((Entity)(obj2), (num3));
					num = ((unit != null) ? 2 : 3);
					continue;
				case 7:
					obj3 = null;
					goto IL_01e9;
				case 0:
					num4 = 0;
					goto IL_0221;
				case 12:
					obj3 = ((IBattleWorldOutput)(battleWorldOutput2)).Scene;
					goto IL_01e9;
				case 4:
					obj = ((Entity)(unit2)).GetComponent<BlackboardComponent>();
					goto IL_0213;
				case 13:
					obj3 = null;
					goto IL_01e9;
				case 3:
					bbPositive = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				case 10:
					num4 = ((((BlackboardComponent)(blackboardComponent)).GetFP((string)(text))) > ((FP)(0)) ? 1 : 0);
					goto IL_0221;
				case 1:
					blackboardComponent = (BlackboardComponent)obj4;
					num = ((blackboardComponent != null) ? 10 : 0);
					continue;
				case 11:
					obj = null;
					goto IL_0213;
				case 5:
					{
						bbPositive = (byte)num2 != 0;
						return;
					}
					IL_01e9:
					obj2 = obj3;
					num = 8;
					continue;
					IL_0213:
					obj4 = obj;
					num = 1;
					continue;
					IL_0221:
					num2 = num4;
					num = 5;
					continue;
				}
				num3 = bbUnitId;
				text = bbKey;
				BattleExecutionContext battleExecutionContext2 = BattleExecutionContext.Current;
				if (battleExecutionContext2 == null)
				{
					battleExecutionContext = battleExecutionContext2;
					num = 7;
				}
				else
				{
					battleExecutionContext = battleExecutionContext2;
					num = 9;
				}
			}
		}

		public static void BootPvpCore(Scene battleScene, EngineRuntime engine)
		{
			((Entity)(battleScene)).AddComponent<PassiveSkillMgrComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Entity)(battleScene)).AddComponent<WorldComponent>((((byte)(0))) != 0);
			((Entity)(battleScene)).GetOrAddComponent<TeamComponent>();
			((Entity)(battleScene)).AddComponent<BattleComponent, EngineRuntime>((EngineRuntime)(engine), (((byte)(0))) != 0);
		}

		public static void BootPvpScript(Scene battleScene, EngineRuntime engine)
		{
			((Entity)(battleScene)).AddComponent<BattleScriptComponent, EngineRuntime>((EngineRuntime)(engine), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		public static void BootPvpTail(Scene battleScene, int frameInterval)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.Error((string)("Battle PVP worker configuration failed."));
					return;
				}
				((Entity)(battleScene)).AddComponent<BattleStatisticComponent>((((byte)(0))) != 0);
				BattleAPI.SetPreBattleType((Scene)(battleScene), (EPreBattleType)(1));
				if (!((BattlePlayerComponent)(((Entity)(battleScene)).AddComponent<BattlePlayerComponent, int>((frameInterval), (((byte)(0))) != 0))).TryConfigurePvpWorkerIfEnabled())
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static void BootPvpPlayer(Scene battleScene, int frameInterval)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((BattlePlayerComponent)(((Entity)(battleScene)).AddComponent<BattlePlayerComponent, int>((frameInterval), (((byte)(0))) != 0))).TryConfigurePvpWorkerIfEnabled())
					{
						break;
					}
					return;
				case 1:
					Log.Error((string)("Battle PVP worker configuration failed."));
					return;
				}
				num = 1;
			}
		}

		public static void BootPveCore(Scene battleScene, EngineRuntime engine)
		{
			((Entity)(battleScene)).AddComponent<WorldComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Entity)(battleScene)).AddComponent<PassiveSkillMgrComponent>((((byte)(0))) != 0);
			((Entity)(battleScene)).GetOrAddComponent<TeamComponent>();
			((Entity)(battleScene)).AddComponent<BattleComponent, EngineRuntime>((EngineRuntime)(engine), (((byte)(0))) != 0);
			((Entity)(battleScene)).AddComponent<BattleScriptComponent, EngineRuntime>((EngineRuntime)(engine), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		public static void BootPvePlayer(Scene battleScene, int frameInterval)
		{
			int num = 1;
			BattlePlayerComponent battlePlayerComponent2 = default;
			BattleStateComponent battleStateComponent = default;
			BattlePlayerComponent battlePlayerComponent3 = default;
			int num3 = default;
			while (true)
			{
				BattlePlayerComponent battlePlayerComponent;
				int num2;
				switch (num)
				{
				case 4:
					battlePlayerComponent = battlePlayerComponent2;
					num2 = ((BattleStateComponent)(battleStateComponent)).Seed;
					goto IL_00c8;
				case 2:
					if (!((BattlePlayerComponent)(battlePlayerComponent3)).TryConfigureLivePveWorkerIfEnabled((num3)))
					{
						num = 0;
						continue;
					}
					goto IL_005f;
				case 0:
					Log.Error((string)("Battle live PVE worker configuration failed."));
					goto IL_005f;
				case 5:
					battlePlayerComponent = battlePlayerComponent2;
					num2 = 0;
					goto IL_00c8;
				case 3:
					{
						((Entity)(battleScene)).AddComponent<LocalBattleComponent>((((byte)(0))) != 0);
						((Entity)(battleScene)).AddComponent<BattleStatisticComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_005f:
					num = 3;
					continue;
					IL_00c8:
					num3 = num2;
					battlePlayerComponent3 = battlePlayerComponent;
					num = 2;
					continue;
				}
				BattlePlayerComponent battlePlayerComponent4 = ((Entity)(battleScene)).AddComponent<BattlePlayerComponent, int>((frameInterval), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				battleStateComponent = ((BattlePlayerComponent)(battlePlayerComponent4)).BattleStateComp;
				if (battleStateComponent == null)
				{
					battlePlayerComponent2 = battlePlayerComponent4;
					num = 5;
				}
				else
				{
					battlePlayerComponent2 = battlePlayerComponent4;
					num = 4;
				}
			}
		}

		public static void BootLocalBattle(Scene battleScene)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Entity)(battleScene)).AddComponent<LocalBattleComponent>((((byte)(0))) != 0);
					return;
				}
				if (((Entity)(battleScene)).GetComponent<LocalBattleComponent>() == null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public unsafe static string JoinedLoadingRoles(Scene battleScene)
		{
			object obj;
			if (battleScene == null)
			{
				obj = null;
				goto IL_0099;
			}
			int num = 0;
			goto IL_000c;
			IL_000c:
			object obj5 = default;
			object obj6 = default;
			HashSet<int> hashSet = default;
			object obj2 = default;
			int num2 = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 1:
				{
					object obj4 = obj5;
					if (obj4 == null)
					{
						obj6 = obj4;
						num = 6;
					}
					else
					{
						obj6 = obj4;
						num = 5;
					}
					continue;
				}
				case 5:
					obj3 = ((BattlePlayerComponent)(obj6)).LoadingPlayerSet;
					goto IL_00c3;
				case 4:
					if (((HashSet<int>)(hashSet)).Count != 0)
					{
						num = 2;
						continue;
					}
					goto IL_003a;
				case 6:
					obj3 = null;
					goto IL_00c3;
				case 3:
					hashSet = (HashSet<int>)obj2;
					if (hashSet != null)
					{
						num = 4;
						continue;
					}
					goto IL_003a;
				case 2:
					{
						Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
						try
						{
							switch (0)
							{
							default:
							{
								bool flag = (byte)(1) != 0;
								HashSet<int>.Enumerator enumerator = hashSet.GetEnumerator();
								try
								{
									while (true)
									{
										IL_016e:
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 1:
												((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(44))));
												goto IL_0177;
											default:
												num2 = ((HashSet<int>.Enumerator*)((nint)(&enumerator)))->Current;
												if (!flag)
												{
													num = 1;
													continue;
												}
												goto IL_0177;
											case 2:
												break;
											case 0:
												{
													if (((HashSet<int>.Enumerator*)((nint)(&enumerator)))->MoveNext())
													{
														num = 3;
														continue;
													}
													goto end_IL_0115;
												}
												IL_0177:
												num = 2;
												continue;
											}
											flag = (byte)(0) != 0;
											((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((num2));
											goto IL_016e;
											continue;
											end_IL_0115:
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
								return 0 switch
								{
									_ => utf16ValueStringBuilder.ToString(), 
								};
							}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_00c3:
					obj2 = obj3;
					num = 3;
					continue;
					IL_003a:
					return "";
				}
				break;
			}
			obj = ((Entity)(battleScene)).GetComponent<BattlePlayerComponent>();
			goto IL_0099;
			IL_0099:
			obj5 = obj;
			num = 1;
			goto IL_000c;
		}

		[AsyncStateMachine(typeof(<WaitPvpLoadingBarrier>d__16))]
		public unsafe static ETTask<bool> WaitPvpLoadingBarrier(Scene battleScene, BattleStateComponent battleState, int localRoleIndex)
		{
			<WaitPvpLoadingBarrier>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.battleScene = battleScene;
			obj.battleState = battleState;
			obj.localRoleIndex = localRoleIndex;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleAPI.<WaitPvpLoadingBarrier>d__16*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static ETTask WaitCatchUpFrames(Scene battleScene)
		{
			return ((LocalBattleComponent)(((Entity)(battleScene)).GetComponent<LocalBattleComponent>())).WaitCatchUpFrames();
		}

		public static BattleExecutionContext ExecutionContext(Scene battleScene)
		{
			if (battleScene == null)
			{
				return null;
			}
			int num = 1;
			BattlePlayerComponent battlePlayerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return null;
				case 0:
					return ((BattlePlayerComponent)(battlePlayerComponent)).Context;
				}
				BattlePlayerComponent battlePlayerComponent2 = ((Entity)(battleScene)).GetComponent<BattlePlayerComponent>();
				if (battlePlayerComponent2 == null)
				{
					battlePlayerComponent = battlePlayerComponent2;
					num = 2;
				}
				else
				{
					battlePlayerComponent = battlePlayerComponent2;
					num = 0;
				}
			}
		}

		public static bool InTimeScale(Scene battleScene)
		{
			int num = ((battleScene == null) ? 2 : 6);
			TimeScaleComponent timeScaleComponent = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((TimeScaleComponent)(timeScaleComponent)).IsInTimeScale();
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					battleWorldSnapshot = BattleWorldView.Read((Scene)(battleScene));
					num = ((battleWorldSnapshot != null) ? 7 : 0);
					break;
				case 3:
					if (!((Entity)(timeScaleComponent)).IsDisposed)
					{
						num = 1;
						break;
					}
					goto IL_0101;
				case 4:
					timeScaleComponent = ((Entity)(battleScene)).GetComponent<TimeScaleComponent>();
					if (timeScaleComponent != null)
					{
						num = 3;
						break;
					}
					goto IL_0101;
				case 6:
					num = ((((Entity)(battleScene)).GetComponent<BattlePlayerComponent>() == null) ? 4 : 5);
					break;
				case 7:
					return ((BattleWorldSnapshot)(battleWorldSnapshot)).InTimeScale;
				case 8:
					{
						return (byte)(0) != 0;
					}
					IL_0101:
					num = 8;
					break;
				}
			}
		}

		public static bool HasWorldComponent(Scene battleScene)
		{
			return ((battleScene != null) ? 1 : 0) switch
			{
				0 => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				_ => ((Entity)(battleScene)).GetComponent<WorldComponent>() != null, 
			};
		}

		public static bool HasBattlePlayer(Scene battleScene)
		{
			return ((Entity)(battleScene)).GetComponent<BattlePlayerComponent>() != null;
		}

		public unsafe static bool IsInSimulate(Scene battleScene)
		{
			switch (0)
			{
			default:
			{
				BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
				try
				{
					object obj;
					if (battleScene == null)
					{
						obj = null;
						goto IL_0106;
					}
					int num = 2;
					goto IL_003f;
					IL_003f:
					BattleStateComponent battleStateComponent = default;
					object obj2 = default;
					bool flag = default;
					bool result = default;
					int num2 = default;
					while (true)
					{
						int num3;
						switch (num)
						{
						case 3:
							battleStateComponent = (BattleStateComponent)obj2;
							if (battleStateComponent != null)
							{
								num = 1;
								continue;
							}
							goto IL_007e;
						case 1:
							if (((BattleStateComponent)(battleStateComponent)).IsSimulateMode())
							{
								num = 0;
								continue;
							}
							goto IL_007e;
						case 6:
							num3 = (((flag ? 1 : 0) == 0) ? 1 : 0);
							goto IL_0114;
						case 5:
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0114;
						case 0:
							if (((IBattleSessionHost)(BattleThreadHostGate.Session)).TryGetSimulate((Scene)(battleScene), out *(bool*)((UIntPtr)(&result)), out *(bool*)((UIntPtr)(&flag))))
							{
								num = 6;
								continue;
							}
							goto IL_007e;
						case 4:
							{
								result = (byte)num2 != 0;
								return result;
							}
							IL_0114:
							num2 = num3;
							num = 4;
							continue;
							IL_007e:
							num = 5;
							continue;
						}
						break;
					}
					obj = ((Entity)(battleScene)).GetComponent<BattleStateComponent>();
					goto IL_0106;
					IL_0106:
					obj2 = obj;
					num = 3;
					goto IL_003f;
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public static bool IsLocalSimulating(Scene battleScene)
		{
			int num = ((battleScene == null) ? 4 : 0);
			LocalBattleComponent localBattleComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return BattleWorldView.CatchingUp((BattleExecutionContext)(((Entity)(battleScene)).BattleContext()));
				case 0:
					localBattleComponent = ((Entity)(battleScene)).GetComponent<LocalBattleComponent>();
					num = ((localBattleComponent != null) ? 3 : 5);
					break;
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!((LocalBattleComponent)(localBattleComponent)).Simulating) ? 2 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				}
			}
		}

		public static void AddStoryBlackboard(IUniAgent story)
		{
			int num = 0;
			Entity entity = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((Entity)(entity)).AddComponent<BlackboardComponent>((((byte)(0))) != 0);
					return;
				}
				Entity obj = story as Entity;
				if (obj == null)
				{
					entity = obj;
					num = 2;
				}
				else
				{
					entity = obj;
					num = 1;
				}
			}
		}

		public static void BindStorySelf(IUniAgent story, IBlackboard blackboard)
		{
			int num = 3;
			Unit unit = default;
			Entity entity2 = default;
			object obj2 = default;
			Entity entity3 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					((IBlackboard)(blackboard)).AddVariable((string)("self"), (Unit)(unit));
					return;
				default:
				{
					Entity obj3 = story as Entity;
					if (obj3 == null)
					{
						entity2 = obj3;
						num = 2;
					}
					else
					{
						entity2 = obj3;
						num = 4;
					}
					break;
				}
				case 6:
					obj = null;
					goto IL_00dd;
				case 2:
					obj = null;
					goto IL_00dd;
				case 1:
					unit = obj2 as Unit;
					num = ((((IBlackboard)(blackboard)).GetVariable<Unit>((string)("self")) != null) ? 0 : 5);
					break;
				case 7:
					obj = ((Entity)(entity3)).Parent;
					goto IL_00dd;
				case 4:
				{
					Entity entity = ((Entity)(entity2)).Parent;
					if (entity == null)
					{
						entity3 = entity;
						num = 6;
					}
					else
					{
						entity3 = entity;
						num = 7;
					}
					break;
				}
				case 0:
					{
						((IBlackboard)(blackboard)).SetVariableValue((string)("self"), (unit));
						return;
					}
					IL_00dd:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		public static BattleStateComponent GetCurrentBattleState(Scene clientScene)
		{
			int num = 0;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return null;
				case 1:
					return ((Entity)(scene)).GetComponent<BattleStateComponent>();
				}
				Scene scene2 = ((Scene)(clientScene)).CurrentScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 2;
				}
				else
				{
					scene = scene2;
					num = 1;
				}
			}
		}

		public static (EAttackResult atk, ENumericId nid, FP value) GetHighestValue(in BattleWorldUnit unit)
		{
			return BattleComponentSystem.GetHighestValue((unit.FocusVal), (unit.CrushVal), (unit.DodgeVal), (unit.BlockVal));
		}

		public static bool TryRequestEnemyTeamChange(Scene battleScene)
		{
			BattleWorldSnapshot battleWorldSnapshot = default;
						goto __obf_state_102_default;
			__obf_state_102_0:
				if (!((BattleWorldSnapshot)(battleWorldSnapshot)).EnemyTeamChangePending)
				{
					goto IL_005b;
				}
				goto __obf_state_102_3;
			__obf_state_102_default:
				battleWorldSnapshot = BattleWorldView.Read((Scene)(battleScene));
				if (battleWorldSnapshot != null)
				{
					goto __obf_state_102_0;
				}
				goto IL_005b;
			__obf_state_102_1:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_102_3:
				{
					BattleAPI.PostPlayerVKey((Scene)(battleScene), (ExprUtility.Multiply((-1654755643), (-442117393))), (null));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_005b:
				goto __obf_state_102_1;


		}

		public unsafe static int GetBattleAdvantage(BattleWorldSnapshot snapshot, int teamId)
		{
			int num = ((snapshot != null) ? 13 : 3);
			int num2 = default;
			int num3 = default;
			int num4 = default;
			FP fP2 = default;
			FP fP = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 9;
						break;
					}
					goto IL_0117;
				case 5:
					return 0;
				case 13:
					num2 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
					num3 = -1;
					num4 = 0;
					goto IL_00ce;
				case 7:
					if (num4 != num2)
					{
						num = 10;
						break;
					}
					goto IL_008a;
				case 4:
					num3 = num4;
					goto IL_010b;
				case 6:
					if (num4 >= ((BattleWorldSnapshot)(snapshot)).TeamCount)
					{
						goto IL_010b;
					}
					num = 7;
					break;
				default:
					return 0;
				case 9:
					if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						break;
					}
					goto IL_0117;
				case 12:
					return 1;
				case 10:
					if (((BattleWorldSnapshot)(snapshot)).TeamAt((num4)).TeamId != 0)
					{
						num = 4;
						break;
					}
					goto IL_008a;
				case 2:
					if (!((fP2) - (fP)) > ((FP)(-397615711)))
					{
						num = 11;
						break;
					}
					return -1;
				case 1:
					num4 += 1;
					goto IL_00ce;
				case 0:
					fP = BattleAPI.HpRate(in *(BattleWorldTeam*)((UIntPtr)Unsafe.AsPointer(ref ((BattleWorldSnapshot)(snapshot)).TeamAt((num2)))));
					fP2 = BattleAPI.HpRate(in *(BattleWorldTeam*)((UIntPtr)Unsafe.AsPointer(ref ((BattleWorldSnapshot)(snapshot)).TeamAt((num3)))));
					num = ((!((fP) - (fP2)) > ((FP)(-397615711))) ? 2 : 12);
					break;
				case 11:
					{
						return 0;
					}
					IL_0117:
					num = 5;
					break;
					IL_008a:
					num = 1;
					break;
					IL_00ce:
					num = 6;
					break;
					IL_010b:
					num = 8;
					break;
				}
			}
		}

		private static FP HpRate(in BattleWorldTeam team)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(team.HpMax) != (FP.Zero))
					{
						return FP.Zero;
					}
					break;
				case 0:
					return (team.Hp) / (team.HpMax);
				}
				num = 0;
			}
		}

		public static bool IsNewbieOutRound(BattleWorldSnapshot snapshot)
		{
			int num;
			if (snapshot != null)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_009d;
			IL_009d:
			num = 1;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((((BattleWorldSnapshot)(snapshot)).CurRound < ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAP0ForceStopRound) ? 1 : 0) == 0;
				case 1:
					return (byte)(0) != 0;
				}
				if (((BattleWorldSnapshot)(snapshot)).BattleId != ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAP0DungeonID)
				{
					break;
				}
				num = 0;
			}
			goto IL_009d;
		}

		public static bool TryGetCurRound(Scene battleScene, out int curRound)
		{
			int num = 3;
			ref int reference3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			ref int reference = default;
			int num2 = default;
			while (true)
			{
				ref int reference2;
				int num3;
				switch (num)
				{
				case 2:
					reference2 = ref reference3;
					num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).CurRound;
					goto IL_0066;
				case 1:
					reference2 = ref reference3;
					num3 = 0;
					goto IL_0066;
				case 0:
					{
						reference = num2;
						return battleWorldSnapshot != null;
					}
					IL_0066:
					num2 = num3;
					reference = ref reference2;
					num = 0;
					continue;
				}
				battleWorldSnapshot = BattleWorldView.Read((Scene)(battleScene));
				if (battleWorldSnapshot == null)
				{
					reference3 = ref curRound;
					num = 1;
				}
				else
				{
					reference3 = ref curRound;
					num = 2;
				}
			}
		}

		public static string Name(in BattleWorldUnit unit)
		{
			CCharacter cCharacter = default;
						goto __obf_state_103_default;
			__obf_state_103_0:
				cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((unit.ConfigId));
				if (cCharacter != null)
				{
					goto __obf_state_103_1;
				}
				goto IL_0032;
			__obf_state_103_1:
				return ((CUnit)(cCharacter)).Name;
			__obf_state_103_4:
				if (unit.Type == (EEntityType)(1))
				{
					goto __obf_state_103_0;
				}
				goto IL_0032;
			__obf_state_103_default:
				if (unit.Type != (EEntityType)ExprUtility.Add((2018297415), (-2018297411)))
				{
					goto __obf_state_103_4;
				}
				return "导演";
			__obf_state_103_2:
				{
					int configId = unit.ConfigId;
					return configId.ToString();
				}
			IL_0032:
				goto __obf_state_103_2;


		}

		public unsafe static void 意志发挥度(FP basePercent, FP willPower, out FP percent, out FP finalPercent)
		{
			switch (0)
			{
			}
			BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
			try
			{
				switch (0)
				{
				}
				Formula.意志发挥度((basePercent), (willPower), out *(FP*)((UIntPtr)Unsafe.AsPointer(ref percent)), out *(FP*)((UIntPtr)Unsafe.AsPointer(ref finalPercent)));
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
		}

		public static TeamAttrBuildReult GetAttrData(TeamPresetComponent self, TeamSaveData saveData, TeamExtraBuildData extraData)
		{
			switch (0)
			{
			default:
			{
				BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				try
				{
					return 0 switch
					{
						_ => ((TeamPresetComponent)(self)).GetAttrData((TeamSaveData)(saveData), (TeamExtraBuildData)(extraData)), 
					};
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public static TeamAttrBuildReult GetAttrData(TeamPresetComponent self, BattleBuildConf BattleConf)
		{
			switch (0)
			{
			default:
			{
				BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				try
				{
					return 0 switch
					{
						_ => ((TeamPresetComponent)(self)).GetAttrData((BattleBuildConf)(BattleConf)), 
					};
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public static void GetTeamAttrData(TeamPresetComponent self, int fans, int teamHpBonus, Dictionary<ENumericId, FP> ret)
		{
			switch (0)
			{
			}
			BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
			try
			{
				switch (0)
				{
				}
				((TeamPresetComponent)(self)).GetTeamAttrData((fans), (teamHpBonus), (Dictionary<ENumericId, FP>)(ret));
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
		}

		public static void GetOnlyCharacterAttrData(TeamPresetComponent self, int vtypeID, int logic, Dictionary<ENumericId, FP> ret)
		{
			switch (0)
			{
			}
			BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
			try
			{
				switch (0)
				{
				}
				((TeamPresetComponent)(self)).GetOnlyCharacterAttrData((vtypeID), (logic), (Dictionary<ENumericId, FP>)(ret));
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
		}

		public unsafe static void FillArenaCharacterAttr(TeamPresetComponent self, IEnumerable<KeyValuePair<int, long>> numericMap, IList<(EChessNumericType type, long rawValue)> extraList, Dictionary<ENumericId, FP> ret, out int score)
		{
			switch (0)
			{
			default:
			{
				ret.Clear();
				BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
				try
				{
					int num = 2;
					NumericComponent numericComponent = default;
					NumericInfoArray.Enumerator enumerator = default;
					NumericInfo numericInfo = default;
					while (true)
					{
						switch (num)
						{
						default:
							numericComponent = ((Entity)(self)).GetOrAddComponent<NumericComponent>();
							((NumericComponent)(numericComponent)).InitArenaCharacterAttr((IEnumerable<KeyValuePair<int, long>>)(numericMap), (IList<(EChessNumericType type, long rawValue)>)(extraList));
							enumerator = ((NumericComponent)(numericComponent)).NumericInfos.GetEnumerator();
							goto IL_0066;
						case 3:
							num = ((!((NumericInfoArray.Enumerator*)((nint)(&enumerator)))->MoveNext()) ? 1 : 0);
							break;
						case 0:
							numericInfo = ((NumericInfoArray.Enumerator*)((nint)(&enumerator)))->Current;
							if (numericInfo != null)
							{
								num = 4;
								break;
							}
							goto IL_0066;
						case 4:
							ret[(ENumericId)numericInfo.nid] = ((NumericInfo)(numericInfo)).Final;
							goto IL_0066;
						case 1:
							{
								FP fP = ((NumericComponent)(numericComponent)).综合能力();
								score = ((FP*)((nint)(&fP)))->AsInt();
								return;
							}
							IL_0066:
							num = 3;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public static void GetUnlockedNumericSkills(TeamPresetComponent self, int vTypeID, int styleID, int willpower, List<CNumericSkill> ret)
		{
			switch (0)
			{
			}
			BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
			try
			{
				switch (0)
				{
				}
				((TeamPresetComponent)(self)).GetUnlockedNumericSkills((vTypeID), (styleID), (willpower), (List<CNumericSkill>)(ret));
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
		}

		public static string GetConditionStr(CFeature self)
		{
			switch (0)
			{
			default:
			{
				BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				try
				{
					return 0 switch
					{
						_ => ((CFeature)(self)).GetConditionStr(), 
					};
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public static string GetNumericFinalValueStr(ENumericId nid, FP value)
		{
			return BattleAPI.GetNumericValueStr((ENumericId)((int)nid), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), (value));
		}

		public unsafe static string GetNumericValueStr(ENumericId nid, ENumericPart part, FP value)
		{
			int num = 12;
			Numeric numeric = default;
			ENumericShowType eNumericShowType = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					numeric = ((TbNumeric)(((Tables)(CfgManager.tables)).TbNumeric)).GetOrDefault((ENumericId)((int)nid));
					num = ((numeric == null) ? 7 : 4);
					break;
				case 5:
					if (eNumericShowType != (ENumericShowType)(1))
					{
						num = 9;
						break;
					}
					goto IL_00a1;
				case 0:
					if (part != (ENumericPart)3)
					{
						num = 11;
						break;
					}
					goto IL_0144;
				case 7:
					num3 = 0;
					goto IL_0249;
				case 11:
					if (part == (ENumericPart)5)
					{
						goto IL_0144;
					}
					goto IL_0178;
				case 4:
					num3 = (int)((Numeric)(numeric)).ShowType;
					goto IL_0249;
				case 1:
					if (part != (ENumericPart)5)
					{
						num = 5;
						break;
					}
					goto IL_00a1;
				case 10:
					value = (value) * ((FP)(100));
					goto IL_0178;
				case 8:
					eNumericShowType = (ENumericShowType)num2;
					if (eNumericShowType != (ENumericShowType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 6;
						break;
					}
					goto IL_0144;
				case 2:
					if (part != (ENumericPart)3)
					{
						num = 1;
						break;
					}
					goto IL_00a1;
				case 3:
				{
					FP fP2 = (TSMath.Floor(((TSMath.Round(((value) * ((FP)(100))))) / ((FP)(10))))) / ((FP)(ExprUtility.Add((-201418147), (201418157))));
					return ZString.Format((string)("{0}%"), (string)(((FP*)((nint)(&fP2)))->AsFloat().ToString("F1")));
				}
				case 6:
					if (eNumericShowType != (ENumericShowType)2)
					{
						num = 0;
						break;
					}
					goto IL_0144;
				case 9:
					{
						FP fP = TSMath.Round((value));
						return ((FP*)((nint)(&fP)))->AsInt().ToString();
					}
					IL_0144:
					num = 10;
					break;
					IL_00a1:
					num = 3;
					break;
					IL_0178:
					num = 2;
					break;
					IL_0249:
					num2 = num3;
					num = 8;
					break;
				}
			}
		}

		public static List<int> GetVKeyByTypes(EVKeyType[] types)
		{
			int num = 0;
			List<int> list = default;
			EInputKey eInputKey = default;
			CVKey cVKey = default;
			EVKeyType[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = new List<int>();
					if (types == null)
					{
						return list;
					}
					break;
				case 1:
				{
					IEnumerator enumerator = Enum.GetValues(typeof(EInputKey)).GetEnumerator();
					try
					{
						while (true)
						{
							num = 6;
							while (true)
							{
								switch (num)
								{
								case 7:
									list.Add((int)eInputKey);
									break;
								case 5:
									if ((int)eInputKey <= ((IntMinMax)(((CVKey)(cVKey)).Range)).Max)
									{
										num = 7;
										continue;
									}
									goto IL_00ba;
								case 2:
								{
									EVKeyType type = array[num2];
									cVKey = ((TbVKey)(((Tables)(CfgManager.tables)).TbVKey)).DataList.Find((CVKey x) => ((CVKey)(x)).Id == type);
									if (cVKey != null)
									{
										num = 1;
										continue;
									}
									goto IL_00ba;
								}
								case 4:
									num2 += 1;
									goto IL_017b;
								case 6:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return list;
								default:
									eInputKey = (EInputKey)enumerator.Current;
									array = types;
									num2 = 0;
									goto IL_017b;
								case 1:
									if ((int)eInputKey >= ((IntMinMax)(((CVKey)(cVKey)).Range)).Min)
									{
										num = 5;
										continue;
									}
									goto IL_00ba;
								case 3:
									{
										if (num2 < array.Length)
										{
											num = 2;
											continue;
										}
										break;
									}
									IL_00ba:
									num = 4;
									continue;
									IL_017b:
									num = 3;
									continue;
								}
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							if (enumerator is IDisposable disposable)
							{
								disposable.Dispose();
							}
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		public static List<CChangeAtk> GetChangeSkillList(int ownerConfigId)
		{
			switch (0)
			{
			default:
			{
				List<CChangeAtk> list = new List<CChangeAtk>();
				List<CChangeAtk>.Enumerator enumerator = ((TbChangeAtk)(((Tables)(CfgManager.tables)).TbChangeAtk)).DataList.GetEnumerator();
				try
				{
					CChangeAtk current = default;
					while (true)
					{
						int num = 5;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (((CChangeSkill)(current)).OwnerID != ownerConfigId)
								{
									num = 4;
									continue;
								}
								goto IL_00d7;
							case 1:
								if (((TbChangeAtk)(((Tables)(CfgManager.tables)).TbChangeAtk)).Get((ownerConfigId), (((CChangeSkill)(current)).Id)) != null)
								{
									break;
								}
								goto IL_00f8;
							case 0:
								if (((CChangeSkill)(current)).OwnerID == 0)
								{
									num = 1;
									continue;
								}
								goto IL_00f8;
							case 5:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return list;
							case 4:
								if (((CChangeSkill)(current)).OwnerID != 0)
								{
									break;
								}
								goto IL_00d7;
							case 3:
								{
									list.Add(current);
									break;
								}
								IL_00f8:
								num = 3;
								continue;
								IL_00d7:
								num = 0;
								continue;
							}
							break;
						}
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
			}
			}
		}

		public static void InputGM(Scene currentScene, int vkey)
		{
			BattleAPI.InputGM((Scene)(currentScene), (vkey), (null));
		}

		public static void InputGM(Scene currentScene, int vkey, int arg0)
		{
			int[] array = ((VKeyArgPool)(VKeyArgPool.Instance)).GetArgs((1));
			array[ExprUtility.Multiply((-1691519837), (0))] = arg0;
			BattleAPI.InputGM((Scene)(currentScene), (vkey), (array));
			((VKeyArgPool)(VKeyArgPool.Instance)).ReturnArgs((array));
		}

		public static void InputGM(Scene currentScene, int vkey, int arg0, int arg1)
		{
			int[] array = ((VKeyArgPool)(VKeyArgPool.Instance)).GetArgs((2));
			array[0] = arg0;
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = arg1;
			BattleAPI.InputGM((Scene)(currentScene), (vkey), (array));
			((VKeyArgPool)(VKeyArgPool.Instance)).ReturnArgs((array));
		}

		public static void InputGM(Scene currentScene, int vkey, int arg0, int arg1, int arg2)
		{
			int[] array = ((VKeyArgPool)(VKeyArgPool.Instance)).GetArgs((3));
			array[ExprUtility.Multiply((-1691519837), (0))] = arg0;
			array[1] = arg1;
			array[2] = arg2;
			BattleAPI.InputGM((Scene)(currentScene), (vkey), (array));
			((VKeyArgPool)(VKeyArgPool.Instance)).ReturnArgs((array));
		}

		public static void InputGM(Scene currentScene, int vkey, int arg0, int arg1, int arg2, int arg3)
		{
			int[] array = ((VKeyArgPool)(VKeyArgPool.Instance)).GetArgs((4));
			array[0] = arg0;
			array[1] = arg1;
			array[2] = arg2;
			array[3] = arg3;
			BattleAPI.InputGM((Scene)(currentScene), (vkey), (array));
			((VKeyArgPool)(VKeyArgPool.Instance)).ReturnArgs((array));
		}

		private static void InputGM(Scene currentScene, int vkey, int[] args)
		{
			((EventDispatcherComponent)(((Entity)(currentScene)).RootDispatcher())).FireEvent((new Evt_InputVKey
			{
				key = (EInputKey)vkey,
				args = args
			}));
		}

		public static void BootLockstep(Scene battleScene, IBattleLockstepConnection connection)
		{
			((Entity)(battleScene)).AddComponent<LockStepComponent, IBattleLockstepConnection>((IBattleLockstepConnection)(connection), (((byte)(0))) != 0);
		}

		public static bool HasLockstep(Scene battleScene)
		{
			return BattleAPI.Lockstep((Scene)(battleScene)) != null;
		}

		public static void StartLockstep(Scene battleScene)
		{
			int num = 1;
			LockStepComponent lockStepComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((LockStepComponent)(lockStepComponent)).Start();
					return;
				}
				LockStepComponent lockStepComponent2 = BattleAPI.Lockstep((Scene)(battleScene));
				if (lockStepComponent2 == null)
				{
					lockStepComponent = lockStepComponent2;
					num = 2;
				}
				else
				{
					lockStepComponent = lockStepComponent2;
					num = 0;
				}
			}
		}

		public static bool BindLockstepDriver(Scene battleScene)
		{
			int num = 1;
			LockStepComponent lockStepComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					lockStepComponent = BattleAPI.Lockstep((Scene)(battleScene));
					num = ((lockStepComponent != null) ? 0 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					((LockStepComponent)(lockStepComponent)).BindDriver();
					return (byte)(1) != 0;
				}
			}
		}

		public static bool IsLockstepRunning(Scene battleScene)
		{
			int num = 2;
			LockStepComponent lockStepComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((LockStepComponent)(lockStepComponent)).Running;
				case 1:
					return (byte)(0) != 0;
				}
				lockStepComponent = BattleAPI.Lockstep((Scene)(battleScene));
				num = ((lockStepComponent != null) ? 0 : 1);
			}
		}

		public static void FinishLockstepLoading(Scene battleScene)
		{
			((LockStepComponent)(BattleAPI.Lockstep((Scene)(battleScene)))).AttachAfterLoading();
		}

		public static bool IsLockstepOver(Scene battleScene)
		{
			int num = 0;
			LockStepComponent lockStepComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((LockStepComponent)(lockStepComponent)).IsOver;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				lockStepComponent = BattleAPI.Lockstep((Scene)(battleScene));
				num = ((lockStepComponent != null) ? 1 : 2);
			}
		}

		public static bool IsLockstepLocalFallback(Scene battleScene)
		{
			int num = 1;
			LockStepComponent lockStepComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((LockStepComponent)(lockStepComponent)).IsLocalFallback();
				case 0:
					return (byte)(0) != 0;
				}
				lockStepComponent = BattleAPI.Lockstep((Scene)(battleScene));
				num = ((lockStepComponent != null) ? 2 : 0);
			}
		}

		public static void LockstepFallbackOrAbort(Scene battleScene, string reason)
		{
			int num = 0;
			LockStepComponent lockStepComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((LockStepComponent)(lockStepComponent)).FallbackOrAbort((string)(reason));
					return;
				}
				LockStepComponent lockStepComponent2 = BattleAPI.Lockstep((Scene)(battleScene));
				if (lockStepComponent2 == null)
				{
					lockStepComponent = lockStepComponent2;
					num = 1;
				}
				else
				{
					lockStepComponent = lockStepComponent2;
					num = 2;
				}
			}
		}

		public static void EndLockstepGame(Scene battleScene)
		{
			int num = 0;
			LockStepComponent lockStepComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((LockStepComponent)(lockStepComponent)).OnGameEnd();
					return;
				}
				LockStepComponent lockStepComponent2 = BattleAPI.Lockstep((Scene)(battleScene));
				if (lockStepComponent2 == null)
				{
					lockStepComponent = lockStepComponent2;
					num = 1;
				}
				else
				{
					lockStepComponent = lockStepComponent2;
					num = 2;
				}
			}
		}

		private static LockStepComponent Lockstep(Scene battleScene)
		{
			if (battleScene == null)
			{
				return null;
			}
			return 0 switch
			{
				_ => ((Entity)(battleScene)).GetComponent<LockStepComponent>(), 
			};
		}

		public static IDisposable HoldPresentation(Scene battleScene, int timeoutMilliseconds = 3000)
		{
			object obj;
			if (battleScene == null)
			{
				obj = null;
				goto IL_0080;
			}
			int num = 1;
			goto IL_0008;
			IL_0008:
			BattlePlayerComponent battlePlayerComponent2 = default;
			object obj2 = default;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					obj = ((BattlePlayerComponent)(battlePlayerComponent2)).Context;
					break;
				default:
				{
					BattlePlayerComponent battlePlayerComponent = ((Entity)(battleScene)).GetComponent<BattlePlayerComponent>();
					if (battlePlayerComponent == null)
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 3;
					}
					else
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 2;
					}
					continue;
				}
				case 3:
					obj = null;
					break;
				case 4:
					return null;
				case 5:
				{
					BattleWorldChannel battleWorldChannel2 = BattleWorldChannel.Find((BattleExecutionContext)(obj2));
					if (battleWorldChannel2 == null)
					{
						battleWorldChannel = battleWorldChannel2;
						num = 4;
					}
					else
					{
						battleWorldChannel = battleWorldChannel2;
						num = 0;
					}
					continue;
				}
				case 0:
					return ((BattleWorldChannel)(battleWorldChannel)).HoldPresentation((timeoutMilliseconds));
				}
				break;
			}
			goto IL_0080;
			IL_0080:
			obj2 = obj;
			num = 5;
			goto IL_0008;
		}

		public static void SetAheadReader(Scene battleScene, IBattleAheadReader reader)
		{
			int num;
			if (battleScene != null)
			{
				num = 4;
				goto IL_0008;
			}
			object obj = null;
			goto IL_007f;
			IL_0008:
			BattlePlayerComponent battlePlayerComponent2 = default;
			object obj2 = default;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					obj = ((BattlePlayerComponent)(battlePlayerComponent2)).Context;
					break;
				default:
				{
					BattlePlayerComponent battlePlayerComponent = ((Entity)(battleScene)).GetComponent<BattlePlayerComponent>();
					if (battlePlayerComponent == null)
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 0;
					}
					else
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 1;
					}
					continue;
				}
				case 3:
				{
					BattleWorldChannel battleWorldChannel2 = BattleWorldChannel.Find((BattleExecutionContext)(obj2));
					if (battleWorldChannel2 == null)
					{
						battleWorldChannel = battleWorldChannel2;
						num = 2;
					}
					else
					{
						battleWorldChannel = battleWorldChannel2;
						num = 5;
					}
					continue;
				}
				case 0:
					obj = null;
					break;
				case 5:
					((BattleWorldChannel)(battleWorldChannel)).SetAheadReader((IBattleAheadReader)(reader));
					return;
				}
				break;
			}
			goto IL_007f;
			IL_007f:
			obj2 = obj;
			num = 3;
			goto IL_0008;
		}

		public static bool IsPresentationLeading(Scene battleScene)
		{
			int num;
			if (battleScene != null)
			{
				num = 1;
				goto IL_0008;
			}
			object obj = null;
			goto IL_00ac;
			IL_0008:
			BattleWorldChannel battleWorldChannel = default;
			BattlePlayerComponent battlePlayerComponent2 = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((BattleWorldChannel)(battleWorldChannel)).DelayTicks > 0;
				case 3:
					obj = null;
					break;
				case 5:
					obj = ((BattlePlayerComponent)(battlePlayerComponent2)).Context;
					break;
				case 0:
					battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(obj2));
					num = ((battleWorldChannel == null) ? 4 : 2);
					continue;
				default:
				{
					BattlePlayerComponent battlePlayerComponent = ((Entity)(battleScene)).GetComponent<BattlePlayerComponent>();
					if (battlePlayerComponent == null)
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 3;
					}
					else
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 5;
					}
					continue;
				}
				case 4:
					return (byte)(0) != 0;
				}
				break;
			}
			goto IL_00ac;
			IL_00ac:
			obj2 = obj;
			num = 0;
			goto IL_0008;
		}

		public unsafe static bool ReadPresentationLead(Scene battleScene, out PresentationLeadInfo info)
		{
			object obj;
			if (battleScene == null)
			{
				obj = null;
				goto IL_00a6;
			}
			int num = 3;
			goto IL_0008;
			IL_0008:
			BattlePlayerComponent battlePlayerComponent2 = default;
			BattleWorldChannel battleWorldChannel = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					obj = ((BattlePlayerComponent)(battlePlayerComponent2)).Context;
					break;
				case 5:
					obj = null;
					break;
				case 0:
					battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(obj2));
					num = ((battleWorldChannel != null) ? 4 : 2);
					continue;
				default:
				{
					BattlePlayerComponent battlePlayerComponent = ((Entity)(battleScene)).GetComponent<BattlePlayerComponent>();
					if (battlePlayerComponent == null)
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 5;
					}
					else
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 1;
					}
					continue;
				}
				case 2:
					info = default;
					return (byte)(0) != 0;
				case 4:
					((BattleWorldChannel)(battleWorldChannel)).ReadLead(out *(PresentationLeadInfo*)((UIntPtr)Unsafe.AsPointer(ref info)));
					return (byte)(1) != 0;
				}
				break;
			}
			goto IL_00a6;
			IL_00a6:
			obj2 = obj;
			num = 0;
			goto IL_0008;
		}

		public static int CopyClosedResWaits(Scene battleScene, PresentationResWaitClose[] dest)
		{
			object obj;
			if (battleScene == null)
			{
				obj = null;
				goto IL_009f;
			}
			int num = 3;
			goto IL_0008;
			IL_0008:
			BattleWorldChannel battleWorldChannel = default;
			object obj2 = default;
			BattlePlayerComponent battlePlayerComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(obj2));
					num = ((battleWorldChannel == null) ? 0 : 5);
					continue;
				case 4:
					obj = ((BattlePlayerComponent)(battlePlayerComponent2)).Context;
					break;
				default:
				{
					BattlePlayerComponent battlePlayerComponent = ((Entity)(battleScene)).GetComponent<BattlePlayerComponent>();
					if (battlePlayerComponent == null)
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 1;
					}
					else
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 4;
					}
					continue;
				}
				case 1:
					obj = null;
					break;
				case 0:
					return 0;
				case 5:
					return ((BattleWorldChannel)(battleWorldChannel)).CopyClosedResWaits((dest));
				}
				break;
			}
			goto IL_009f;
			IL_009f:
			obj2 = obj;
			num = 2;
			goto IL_0008;
		}

		private static bool RejectFormal(Scene battleScene)
		{
			int num = ((battleScene == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					Log.Error((string)("预览接口不能用于正式战斗"));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(1) != 0;
				case 0:
					num = ((((Entity)(battleScene)).GetComponent<BattlePlayerComponent>() == null) ? 1 : 3);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public static bool PreviewEnsureSimulation(Scene battleScene, int seed)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = (BattleAPI.RejectFormal((Scene)(battleScene)) ? 4 : 1);
					break;
				case 1:
					num = ((((Entity)(battleScene)).GetComponent<BattleComponent>() == null) ? 2 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 2:
					((Entity)(battleScene)).GetOrAddComponent<PassiveSkillMgrComponent>();
					((Entity)(battleScene)).GetOrAddComponent<WorldComponent>();
					((Entity)(battleScene)).AddComponent<BattleComponent, EngineRuntime>((EngineRuntime)(new EngineRuntime(seed)), (((byte)(0))) != 0);
					return (byte)(1) != 0;
				}
			}
		}

		public static void PreviewEnsureWorld(Scene battleScene)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (BattleAPI.RejectFormal((Scene)(battleScene)))
					{
						return;
					}
					break;
				case 1:
					((Entity)(battleScene)).GetOrAddComponent<PassiveSkillMgrComponent>();
					((Entity)(battleScene)).GetOrAddComponent<WorldComponent>();
					return;
				}
				num = 1;
			}
		}

		public static void PreviewRemoveSimulation(Scene battleScene)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (BattleAPI.RejectFormal((Scene)(battleScene)))
					{
						return;
					}
					break;
				case 0:
					((Entity)(battleScene)).RemoveComponent<BattleComponent>();
					((Entity)(battleScene)).RemoveComponent<WorldComponent>();
					((Entity)(battleScene)).RemoveComponent<PassiveSkillMgrComponent>();
					return;
				}
				num = 0;
			}
		}

		public static void PreviewResetUnitAndTeam(Scene battleScene)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (BattleAPI.RejectFormal((Scene)(battleScene)))
					{
						return;
					}
					break;
				case 0:
					BattleAPI.ResetComponent((Scene)(battleScene), (Type)(typeof(UnitComponent)));
					BattleAPI.ResetComponent((Scene)(battleScene), (Type)(typeof(TeamComponent)));
					return;
				}
				num = 0;
			}
		}

		private static void ResetComponent(Scene scene, Type type)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Entity)(scene)).RemoveComponent((Type)(type));
					((Entity)(scene)).AddComponent((Type)(type), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				if (((Entity)(scene)).GetComponent((Type)(type)) != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static int PreviewCreateTeam(Scene battleScene, bool human, bool enemy, int entityType, int teamId, TeamSaveData saveData, TeamExtraBuildData extraData, int fans, CChallengeTeamConf challengeConf, IPCharacterEnum filterIp, int spacing)
		{
			int num = 1;
			TeamEntity teamEntity = default;
			TeamComponent teamComponent = default;
			BattleBuildConf battleBuildConf = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return ((TeamEntity)(teamEntity)).TeamId;
				case 10:
					teamComponent = ((Entity)(battleScene)).GetComponent<TeamComponent>();
					num = ((teamComponent == null) ? 4 : 2);
					break;
				case 6:
					((TeamEntity)(teamEntity)).SetChallengeTeamConf((CChallengeTeamConf)(challengeConf));
					goto IL_0050;
				case 12:
					((BattleBuildConf)(battleBuildConf)).FliterCharacter((IPCharacterEnum)((int)filterIp));
					goto IL_00df;
				case 8:
					Log.Error((string)(ZString.Format((string)("非法空队伍 isEnemy:{0} CharacterCnt{1} BackUpCnt{2}"), ((enemy ? ((byte)1) : ((byte)0))) != 0, (battleBuildConf.CharacterConfs.Count), (battleBuildConf.BackUpCharacterConfs.Count))));
					goto IL_00eb;
				default:
					num = ((!BattleAPI.RejectFormal((Scene)(battleScene))) ? 10 : 9);
					break;
				case 2:
					teamEntity = ((TeamComponent)(teamComponent)).CreateNewTeam((teamId));
					num = ((!human) ? 6 : 7);
					break;
				case 9:
					return 0;
				case 7:
					((TeamEntity)(teamEntity)).SetHumanTeam();
					goto IL_0050;
				case 4:
					Log.Error((string)("预览建队没有 TeamComponent"));
					return ExprUtility.Multiply((-1691519837), (0));
				case 3:
					((TeamEntity)(teamEntity)).SetDataSource((TeamSaveData)(saveData), (TeamExtraBuildData)(extraData), (null));
					battleBuildConf = ((TeamEntity)(teamEntity)).GetBattleConf();
					if (battleBuildConf == null)
					{
						num = 5;
						break;
					}
					if (filterIp != IPCharacterEnum.None)
					{
						num = 12;
						break;
					}
					goto IL_00df;
				case 11:
					BattleAPI.SpawnMembers((Scene)(battleScene), (TeamComponent)(teamComponent), (teamId), (List<BattleCharacterConf>)(battleBuildConf.CharacterConfs), ((enemy ? ((byte)1) : ((byte)0))) != 0, (entityType), (fans), (spacing), (((byte)(0))) != 0);
					BattleAPI.SpawnMembers((Scene)(battleScene), (TeamComponent)(teamComponent), (teamId), (List<BattleCharacterConf>)(battleBuildConf.BackUpCharacterConfs), ((enemy ? ((byte)1) : ((byte)0))) != 0, (entityType), (fans), (spacing), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (((TeamEntity)(teamEntity)).TeamMember.Count == 0)
					{
						num = 8;
						break;
					}
					goto IL_00eb;
				case 0:
					{
						((TeamEntity)(teamEntity)).ResetAttr();
						return ((TeamEntity)(teamEntity)).TeamId;
					}
					IL_00eb:
					num = 0;
					break;
					IL_00df:
					num = 11;
					break;
					IL_0050:
					num = 3;
					break;
				}
			}
		}

		public static int PreviewEnsureHumanTeam(Scene battleScene, int teamId)
		{
			int num = 2;
			TeamEntity teamEntity = default;
			TeamComponent teamComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					teamEntity = BattleLocalTeams.Mine((TeamComponent)(teamComponent));
					if (teamEntity == null)
					{
						num = 6;
						break;
					}
					goto IL_0043;
				default:
					num = (BattleAPI.RejectFormal((Scene)(battleScene)) ? 5 : 1);
					break;
				case 0:
					Log.Error((string)("预览建队没有 TeamComponent"));
					return ExprUtility.Multiply((-1691519837), (0));
				case 5:
					return 0;
				case 6:
					teamEntity = ((TeamComponent)(teamComponent)).CreateNewTeam((teamId));
					((TeamEntity)(teamEntity)).SetHumanTeam();
					goto IL_0043;
				case 1:
					teamComponent = ((Entity)(battleScene)).GetComponent<TeamComponent>();
					num = ((teamComponent == null) ? 0 : 3);
					break;
				case 4:
					{
						return ((TeamEntity)(teamEntity)).TeamId;
					}
					IL_0043:
					num = 4;
					break;
				}
			}
		}

		public static void PreviewSetDataSource(Scene battleScene, int teamId, TeamSaveData saveData, TeamExtraBuildData extraData)
		{
			int num = 6;
			TeamComponent teamComponent2 = default;
			TeamEntity teamEntity = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					Log.Error((string)("预览写存档没有队伍"));
					return;
				case 3:
				{
					TeamComponent teamComponent = ((Entity)(battleScene)).GetComponent<TeamComponent>();
					if (teamComponent == null)
					{
						teamComponent2 = teamComponent;
						num = 1;
					}
					else
					{
						teamComponent2 = teamComponent;
						num = 4;
					}
					break;
				}
				case 4:
					obj2 = ((TeamComponent)(teamComponent2)).GetTeamByTeamID((teamId));
					goto IL_00b3;
				case 1:
					obj2 = null;
					goto IL_00b3;
				default:
					if (BattleAPI.RejectFormal((Scene)(battleScene)))
					{
						return;
					}
					num = 3;
					break;
				case 2:
					teamEntity = (TeamEntity)obj;
					num = ((teamEntity != null) ? 5 : 0);
					break;
				case 5:
					{
						((TeamEntity)(teamEntity)).SetDataSource((TeamSaveData)(saveData), (TeamExtraBuildData)(extraData), (null));
						return;
					}
					IL_00b3:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		public unsafe static int PreviewSpawnSelectBackup(Scene battleScene, int teamId, int configId, int teamCode, int styleId, int spacing)
		{
			int num = 5;
			TSVector tSVector2 = default;
			TSVector tSVector = default;
			TeamComponent teamComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (BattleAPI.RejectFormal((Scene)(battleScene)) ? 6 : 0);
					break;
				case 6:
					return 0;
				case 4:
					tSVector2 = new TSVector(1, 0, ExprUtility.Multiply((-1691519837), (0)));
					tSVector = ((tSVector2) * ((FP)(spacing))) / ((FP)(2));
					if ((tSVector.x) != ((FP)(0)))
					{
						num = 3;
						break;
					}
					goto IL_010b;
				case 3:
				{
					TSVector tSVector3 = tSVector;
					tSVector3.x = (tSVector3.x) * ((FP)(-1));
					tSVector2 = (tSVector3) - (tSVector);
					((TSVector*)((nint)(&tSVector2)))->Normalize();
					goto IL_010b;
				}
				case 2:
					Log.Error((string)("预览建队没有 TeamComponent"));
					return 0;
				case 0:
					teamComponent = ((Entity)(battleScene)).GetComponent<TeamComponent>();
					num = ((teamComponent != null) ? 4 : 2);
					break;
				case 1:
					{
						UnitInfo unitInfo = new UnitInfo();
						((UnitInfo)(unitInfo)).Type = (ExprUtility.Xor((-2097817526), (-2097817525)));
						((UnitInfo)(unitInfo)).ConfigId = (configId);
						unitInfo.Pos = tSVector;
						unitInfo.Forward = tSVector2;
						unitInfo.Group = teamId;
						unitInfo.TeamCode = teamCode;
						unitInfo.Style = styleId;
						UnitInfo unitInfo2 = unitInfo;
						Unit unit = UnitFactory.Create((Scene)(battleScene), (UnitInfo)(unitInfo2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((TeamComponent)(teamComponent)).RegisterNewUnit((Unit)(unit), (teamId), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return ((Unit)(unit)).LogicId;
					}
					IL_010b:
					num = 1;
					break;
				}
			}
		}

		public static void PreviewBindEnterFrame(Scene battleScene, Scene dispatcherScene)
		{
			BattleAPI.BindWorldTick((Scene)(battleScene), (Scene)(dispatcherScene), (((byte)(0))) != 0);
		}

		public static void PreviewUnbindEnterFrame(Scene battleScene, Scene dispatcherScene)
		{
			BattleAPI.UnbindWorldTick((Scene)(battleScene), (Scene)(dispatcherScene), (((byte)(0))) != 0);
		}

		public static void PreviewBindEnterFrameShowcase(Scene battleScene, Scene dispatcherScene)
		{
			BattleAPI.BindWorldTick((Scene)(battleScene), (Scene)(dispatcherScene), (((byte)(1))) != 0);
		}

		public static void PreviewUnbindEnterFrameShowcase(Scene battleScene, Scene dispatcherScene)
		{
			BattleAPI.UnbindWorldTick((Scene)(battleScene), (Scene)(dispatcherScene), (((byte)(1))) != 0);
		}

		private static void BindWorldTick(Scene battleScene, Scene dispatcherScene, bool showcase)
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			WorldComponent worldComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					if (BattleAPI.RejectFormal((Scene)(battleScene)))
					{
						return;
					}
					num = 4;
					break;
				case 6:
					Log.Error((string)("预览帧驱动没有 World"));
					return;
				case 3:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent<Evt_FixedUpdate>((System.Action)(new System.Action(worldComponent.EnterFrameShowcase)), (((byte)(0))) != 0);
					return;
				case 0:
					obj = ((Entity)(dispatcherScene)).RootDispatcher();
					goto IL_00e4;
				case 2:
					eventDispatcherComponent = (EventDispatcherComponent)obj2;
					if (worldComponent == null || eventDispatcherComponent == null)
					{
						num = 6;
					}
					else
					{
						num = (showcase ? 3 : 5);
					}
					break;
				case 4:
					worldComponent = ((Entity)(battleScene)).GetComponent<WorldComponent>();
					if (dispatcherScene == null)
					{
						obj = null;
						goto IL_00e4;
					}
					num = 0;
					break;
				case 5:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent<Evt_FixedUpdate>((System.Action)(new System.Action(worldComponent.EnterFrame)), (((byte)(0))) != 0);
						return;
					}
					IL_00e4:
					obj2 = obj;
					num = 2;
					break;
				}
			}
		}

		private static void UnbindWorldTick(Scene battleScene, Scene dispatcherScene, bool showcase)
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			WorldComponent worldComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					if (BattleAPI.RejectFormal((Scene)(battleScene)))
					{
						return;
					}
					num = 3;
					break;
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent<Evt_FixedUpdate>((System.Action)(new System.Action(worldComponent.EnterFrameShowcase)));
					return;
				case 2:
					obj = ((Entity)(dispatcherScene)).RootDispatcher();
					goto IL_00af;
				case 0:
					eventDispatcherComponent = (EventDispatcherComponent)obj2;
					if (worldComponent == null || eventDispatcherComponent == null)
					{
						return;
					}
					num = (showcase ? 4 : 5);
					break;
				case 3:
					worldComponent = ((Entity)(battleScene)).GetComponent<WorldComponent>();
					if (dispatcherScene != null)
					{
						num = 2;
						break;
					}
					obj = null;
					goto IL_00af;
				case 5:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent<Evt_FixedUpdate>((System.Action)(new System.Action(worldComponent.EnterFrame)));
						return;
					}
					IL_00af:
					obj2 = obj;
					num = 0;
					break;
				}
			}
		}

		private unsafe static void SpawnMembers(Scene battleScene, TeamComponent teams, int teamId, List<BattleCharacterConf> confs, bool enemy, int entityType, int fans, int spacing, bool backup)
		{
			TSVector tSVector = default;
			BattleCharacterConf battleCharacterConf = default;
			int num2 = default;
			TSVector tSVector2 = default;
						goto __obf_state_104_default;
			__obf_state_104_0:
				if ((tSVector.x) != ((FP)(0)))
				{
					goto __obf_state_104_8;
				}
				goto IL_007c;
			__obf_state_104_4:
				battleCharacterConf = confs[num2];
				if (battleCharacterConf != null)
				{
					goto __obf_state_104_3;
				}
				goto IL_0063;
			__obf_state_104_2:
				num2 += 1;
				goto IL_00d5;
			__obf_state_104_1:
				tSVector.x = (tSVector.x) * ((FP)(-1));
				goto IL_0095;
			__obf_state_104_5:
				if (num2 < confs.Count)
				{
					goto __obf_state_104_4;
				}
				return;
			__obf_state_104_8:
				{
					TSVector tSVector3 = tSVector;
					tSVector3.x = (tSVector3.x) * ((FP)(-1));
					tSVector2 = (tSVector3) - (tSVector);
					((TSVector*)((nint)(&tSVector2)))->Normalize();
					goto IL_007c;
				}
			__obf_state_104_3:
				tSVector2 = new TSVector(1, 0, 0);
				tSVector = ((tSVector2) * ((FP)(spacing))) / ((FP)(2));
				if (enemy)
				{
					goto __obf_state_104_1;
				}
				goto IL_0095;
			__obf_state_104_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00d5;
			__obf_state_104_6:
				{
					UnitInfo unitInfo = new UnitInfo();
					((UnitInfo)(unitInfo)).Type = (entityType);
					((UnitInfo)(unitInfo)).ConfigId = (((BattleCharacterConf)(battleCharacterConf)).ID);
					unitInfo.Pos = tSVector;
					unitInfo.Forward = tSVector2;
					unitInfo.Group = teamId;
					unitInfo.TeamCode = battleCharacterConf.TeamCode;
					unitInfo.Style = battleCharacterConf.Info.StyleID;
					UnitInfo unitInfo2 = unitInfo;
					Unit unit = UnitFactory.Create((Scene)(battleScene), (UnitInfo)(unitInfo2), (((byte)(0))) != 0);
					((NumericComponent)(((Entity)(unit)).GetComponent<NumericComponent>())).Set((ENumericId)(92), ((FP)(fans)));
					((TeamComponent)(teams)).RegisterNewUnit((Unit)(unit), (teamId), ((backup ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0063;
				}
			IL_0063:
				goto __obf_state_104_2;
			IL_0095:
				goto __obf_state_104_0;
			IL_00d5:
				goto __obf_state_104_5;
			IL_007c:
				goto __obf_state_104_6;


		}

		public static bool IsEnableBattleAPI(BattleWorldSnapshot snapshot)
		{
			int num;
			if (snapshot != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0047;
			IL_0047:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((BattleWorldSnapshot)(snapshot)).BattleEnd;
				case 0:
					return (byte)(1) != 0;
				}
				if (!((BattleWorldSnapshot)(snapshot)).InBattle)
				{
					break;
				}
				num = 1;
			}
			goto IL_0047;
		}

		private unsafe static void Post(Scene battleScene, in BattleExternalLogic request)
		{
			BattleExternalLogicSystem.Post((Entity)(battleScene), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request)));
		}

		public unsafe static void RebuildTeam(Scene battleScene, int teamId, bool ignoreEffect = false)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(0),
				TeamId = teamId,
				Flag = ignoreEffect
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void RebuildTeamTemporary(Scene battleScene, int teamId, bool ignoreEffect = false)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(1),
				TeamId = teamId,
				Flag = ignoreEffect
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void ApplyTeamData(Scene battleScene, int teamId, TeamSaveData data, EBattleTeamApply flags)
		{
			int num = 1;
			Scene scene4 = default;
			ref BattleExternalLogic reference3 = default;
			Scene scene2 = default;
			ref BattleExternalLogic reference = default;
			object saveData = default;
			BattleExternalLogic battleExternalLogic = default;
			while (true)
			{
				Scene scene3;
				ref BattleExternalLogic reference2;
				object obj;
				switch (num)
				{
				case 3:
					scene3 = scene4;
					reference2 = ref reference3;
					obj = null;
					goto IL_0072;
				case 0:
					scene3 = scene4;
					reference2 = ref reference3;
					obj = ((TeamSaveData)(data)).Clone();
					goto IL_0072;
				case 2:
					{
						Scene scene = scene2;
						reference.SaveData = (TeamSaveData)saveData;
						battleExternalLogic.Arg = (int)flags;
						BattleAPI.Post((Scene)(scene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
						return;
					}
					IL_0072:
					saveData = obj;
					reference = ref reference2;
					scene2 = scene3;
					num = 2;
					continue;
				}
				battleExternalLogic = new BattleExternalLogic
				{
					Kind = (EBattleExternalLogicKind)2,
					TeamId = teamId
				};
				if (data == null)
				{
					reference3 = ref battleExternalLogic;
					scene4 = battleScene;
					num = 3;
				}
				else
				{
					reference3 = ref battleExternalLogic;
					scene4 = battleScene;
					num = 0;
				}
			}
		}

		public unsafe static void SetViewForce(Scene battleScene, int teamId, int idx)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)3,
				TeamId = teamId,
				Arg = idx
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void ExitPreBattle(Scene battleScene)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(4)
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void InstallCharacterData(Scene battleScene, BattleCharacterInstall install)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(53),
				Payload = install
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void ForceExitBattle(Scene battleScene)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)5
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void RecordOperate(Scene battleScene, int teamId)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)6,
				TeamId = teamId
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void SetInBattleSettle(Scene battleScene, bool value)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)7,
				Flag = value
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void SetExtraUnlockShown(Scene battleScene, int round)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)9,
				Arg = round
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public static void PostMidfieldTacticOrder(Scene battleScene, BattleWorldSnapshot snapshot, BattleWorldTeam team, List<int> order)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (team.TeamId != ((BattleWorldSnapshot)(snapshot)).MyTeamId)
					{
						return;
					}
					break;
				case 0:
				{
					int num2 = Math.Min(order.Count, team.TacticCount);
					int[] array = new int[num2 + (1)];
					array[0] = ((BattleWorldSnapshot)(snapshot)).TacticChangeIndex;
					order.CopyTo(0, array, 1, num2);
					BattleAPI.PostPlayerVKey((Scene)(battleScene), (107), (array));
					return;
				}
				}
				num = 0;
			}
		}

		public unsafe static void SetTactic(Scene battleScene, int teamId, bool backUp, int index, TacticInfo tactic, bool refresh)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)ExprUtility.Add((-201418147), (201418157)),
				TeamId = teamId,
				Flag = backUp,
				Arg = index,
				Tactic = tactic,
				Flag2 = refresh
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void AddBuff(Scene battleScene, int teamId, int unitLogicId, int confID, int level = 1)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)ExprUtility.Multiply((-1698596379), (-1555418321)),
				TeamId = teamId,
				UnitId = unitLogicId,
				Id = confID,
				Arg = level
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void RemoveBuff(Scene battleScene, int teamId, int unitLogicId, int buffConfigId)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(12),
				TeamId = teamId,
				UnitId = unitLogicId,
				Id = buffConfigId
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void SetNumericBase(Scene battleScene, int teamId, int unitLogicId, ENumericId nid, FP value, bool clearOthers)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)13,
				TeamId = teamId,
				UnitId = unitLogicId,
				Id = (int)nid,
				Value = value,
				Flag = clearOthers
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void ClearAP(Scene battleScene, bool team0, bool team1)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(14),
				Flag = team0,
				Flag2 = team1
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void TryManualCondition(Scene battleScene, int teamId, EInputKey key)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)ExprUtility.Xor((2145438344), (2145438343)),
				TeamId = teamId,
				Id = (int)key
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void EnterPreBattleView(Scene battleScene)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)16
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void ApplyShowcaseFormation(Scene battleScene)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)17
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void AlignShowcase(Scene battleScene, int myTeamId, int opponentTeamId, int requestId)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)18,
				TeamId = myTeamId,
				Arg = opponentTeamId,
				Id = requestId
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void CompleteShowcaseOpening(Scene battleScene)
		{
			int num = 5;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleExecutionContext battleExecutionContext = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (!((BattleWorldSnapshot)(battleWorldSnapshot)).RealStartBattle)
					{
						num = 1;
						continue;
					}
					return;
				case 7:
					if (!((Entity)(battleScene)).IsDisposed && battleExecutionContext != null && battleWorldSnapshot != null)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).SkipOpening)
					{
						num = 3;
						continue;
					}
					return;
				case 4:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).PreBattleType != (EPreBattleType)3)
					{
						return;
					}
					num = 2;
					continue;
				case 0:
					if (!((BattleWorldSnapshot)(battleWorldSnapshot)).InPreBattle)
					{
						num = 6;
						continue;
					}
					return;
				case 3:
					if (!((BattleWorldSnapshot)(battleWorldSnapshot)).InBattle)
					{
						return;
					}
					num = 0;
					continue;
				case 1:
				{
					BattleExternalLogic battleExternalLogic = new BattleExternalLogic
					{
						Kind = (EBattleExternalLogicKind)ExprUtility.Xor((331571430), (331571419)),
						Payload = battleExecutionContext
					};
					BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
					return;
				}
				}
				battleWorldSnapshot = BattleWorldView.Read((Scene)(battleScene));
				battleExecutionContext = BattleAPI.ExecutionContext((Scene)(battleScene));
				if (battleScene == null)
				{
					return;
				}
				num = 7;
			}
		}

		public unsafe static void SetShowcasePositions(Scene battleScene, ShowcaseUnitPosition[] positions, int requestId, int moveFrames = 0)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)60,
				Payload = positions,
				Id = requestId,
				Arg = moveFrames
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public static void SetInputValue(Scene battleScene, int teamId, EInputKey key, bool b, bool tap = false)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = (BattleAPI.IsEnableBattleAPI((BattleWorldSnapshot)(BattleWorldView.Read((Scene)(battleScene)))) ? 1 : 0);
					break;
				case 0:
					Log.Error((string)("非法调用战斗接口"));
					return;
				case 1:
					BattleDirectInputSystem.PostTeamKey((Scene)(battleScene), (teamId), (EInputKey)((int)key), ((b ? ((byte)1) : ((byte)0))) != 0, ((tap ? ((byte)1) : ((byte)0))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		public static void PostInput(Scene battleScene, int teamId, EInputKey key, bool b, bool tap = false, int extraInfo = 0, bool forceToMain = false)
		{
			BattleDirectInputSystem.PostTeamKey((Scene)(battleScene), (teamId), (EInputKey)((int)key), ((b ? ((byte)1) : ((byte)0))) != 0, ((tap ? ((byte)1) : ((byte)0))) != 0, (extraInfo), ((forceToMain ? ((byte)1) : ((byte)0))) != 0);
		}

		public static void PostClearInput(Scene battleScene, int logicId)
		{
			BattleDirectInputSystem.PostUnitClear((Scene)(battleScene), (logicId));
		}

		public static void PostUnitInput(Scene battleScene, int logicId, EInputKey key, bool b, bool tap = false)
		{
			BattleDirectInputSystem.PostUnitKey((Scene)(battleScene), (logicId), (EInputKey)((int)key), ((b ? ((byte)1) : ((byte)0))) != 0, ((tap ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<EnterPreBattle>d__113))]
		public unsafe static ETTask EnterPreBattle(Scene battleScene)
		{
			<EnterPreBattle>d__113 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.battleScene = battleScene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleAPI.<EnterPreBattle>d__113*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void TriggerAI(Scene battleScene)
		{
			int num = 0;
			ETTask eTTask = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(eTTask)).Coroutine();
					return;
				}
				eTTask = BattleAPI.TriggerAIAsync((Scene)(battleScene));
				if (!((ETTask)(eTTask)).IsCompleted)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static ETTask TriggerAIAsync(Scene battleScene)
		{
			int num = 2;
			BattleScriptComponent battleScriptComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					Log.Error((string)("非法调用战斗接口"));
					return ETTask.CompletedTask;
				case 0:
					return ((BattleScriptComponent)(battleScriptComponent)).TriggerAIAsync((((byte)(0))) != 0);
				default:
					if (BattleAPI.IsEnableBattleAPI((BattleWorldSnapshot)(BattleWorldView.Read((Scene)(battleScene)))))
					{
						if (battleScene != null)
						{
							num = 3;
							break;
						}
						obj = null;
						goto IL_00c0;
					}
					num = 4;
					break;
				case 1:
					battleScriptComponent = (BattleScriptComponent)obj2;
					num = ((battleScriptComponent == null) ? 5 : 0);
					break;
				case 3:
					obj = ((Entity)(battleScene)).GetComponent<BattleScriptComponent>();
					goto IL_00c0;
				case 5:
					{
						return ETTask.CompletedTask;
					}
					IL_00c0:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		public static void ToggleAI(Scene battleScene)
		{
			int num;
			if (battleScene != null)
			{
				num = 3;
				goto IL_0008;
			}
			object obj = null;
			goto IL_0088;
			IL_0008:
			ETTask eTTask = default;
			BattleScriptComponent battleScriptComponent = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					eTTask = ((BattleScriptComponent)(battleScriptComponent)).TriggerAIAsync((((byte)(0))) != 0);
					if (!((ETTask)(eTTask)).IsCompleted)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					battleScriptComponent = (BattleScriptComponent)obj2;
					if (battleScriptComponent == null)
					{
						return;
					}
					num = 2;
					continue;
				case 0:
					((ETTask)(eTTask)).Coroutine();
					return;
				}
				break;
			}
			obj = ((Entity)(battleScene)).GetComponent<BattleScriptComponent>();
			goto IL_0088;
			IL_0088:
			obj2 = obj;
			num = 1;
			goto IL_0008;
		}

		public static ETTask CloseAIAsync(Scene battleScene)
		{
			int num;
			if (battleScene != null)
			{
				num = 3;
				goto IL_0008;
			}
			object obj = null;
			goto IL_006b;
			IL_0008:
			BattleScriptComponent battleScriptComponent = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					battleScriptComponent = (BattleScriptComponent)obj2;
					num = ((battleScriptComponent == null) ? 1 : 2);
					continue;
				case 2:
					return ((BattleScriptComponent)(battleScriptComponent)).TriggerAIAsync((((byte)(1))) != 0);
				case 1:
					return ETTask.CompletedTask;
				}
				break;
			}
			obj = ((Entity)(battleScene)).GetComponent<BattleScriptComponent>();
			goto IL_006b;
			IL_006b:
			obj2 = obj;
			num = 0;
			goto IL_0008;
		}

		public static ETTask WaitTriggerAIIdle(Scene battleScene)
		{
			object obj;
			if (battleScene == null)
			{
				obj = null;
				goto IL_0060;
			}
			int num = 2;
			goto IL_0008;
			IL_0008:
			BattleScriptComponent battleScriptComponent = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					battleScriptComponent = (BattleScriptComponent)obj2;
					num = ((battleScriptComponent == null) ? 3 : 0);
					continue;
				case 0:
					return ((BattleScriptComponent)(battleScriptComponent)).WaitTriggerAIIdle();
				case 3:
					return ETTask.CompletedTask;
				}
				break;
			}
			obj = ((Entity)(battleScene)).GetComponent<BattleScriptComponent>();
			goto IL_0060;
			IL_0060:
			obj2 = obj;
			num = 1;
			goto IL_0008;
		}

		public unsafe static void SetPreBattleType(Scene battleScene, EPreBattleType type)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)ExprUtility.Add((-603827156), (603827175)),
				Arg = (int)type
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void SetTeamState(Scene battleScene, int teamId, ETeamState state)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(20),
				TeamId = teamId,
				Arg = (int)state
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void ClearPassiveSkill(Scene battleScene, int teamId)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(21),
				TeamId = teamId
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void ResetTeamPositionAndFSM(Scene battleScene, int teamId)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(22),
				TeamId = teamId
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void SetScriptType(Scene battleScene, VGame.Battle.Model.EScriptType type)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(25),
				Arg = (int)type
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void SetAutoReplay(Scene battleScene, bool on)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(26),
				Flag = on
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void SetSeed(Scene battleScene, int seed)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(0x663CB294 ^ 1715253903),
				Arg = seed
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void SetResetRandSeed(Scene battleScene, bool on)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)28,
				Flag = on
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void SetReplayPauseFrame(Scene battleScene, int frame)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(29),
				Arg = frame
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void SetDebugPerformResult(Scene battleScene, bool on)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(0x23965891 ^ 597055631),
				Flag = on
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void SetDebugPerform(Scene battleScene, bool on)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(31),
				Flag = on
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void SetDebugStartDis(Scene battleScene, FP dis)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)32,
				Value = dis
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void SetCurRoundScore(Scene battleScene, int team0Score, int team1Score)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(33),
				Id = team0Score,
				Arg = team1Score
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void ResetTeamAndPosition(Scene battleScene, bool resetTeam = true)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)34,
				Flag = resetTeam
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void StartDirectorSkill(Scene battleScene, int attackerTeamId, int skillId)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(35),
				TeamId = attackerTeamId,
				Id = skillId
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void SetBattleEnd(Scene battleScene, bool end)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)36,
				Flag = end
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void RoundTableSetResult(Scene battleScene, EBattleRoundTableDebugCamp camp, EAttackResult result)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)37,
				Arg = (int)camp,
				Id = (int)result
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void RoundTableSetSuppressed(Scene battleScene, EBattleRoundTableDebugCamp camp, EAttackResult result, bool suppressed)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)38,
				Arg = (int)camp,
				Id = (int)result,
				Flag = suppressed
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void RoundTableClear(Scene battleScene, EBattleRoundTableDebugCamp camp)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(39),
				Arg = (int)camp
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void RoundTableClearSuppressed(Scene battleScene, EBattleRoundTableDebugCamp camp)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(40),
				Arg = (int)camp
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void RoundTableClearAll(Scene battleScene)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)ExprUtility.Add((589979090), (-589979049))
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void SetNumericModifier(Scene battleScene, int teamId, int unitLogicId, ENumericId nid, ENumericPart part, FP value)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(42),
				TeamId = teamId,
				UnitId = unitLogicId,
				Id = (int)nid,
				Arg = (int)part,
				Value = value
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void ModifyNumeric(Scene battleScene, int teamId, int unitLogicId, ENumericId nid, FP delta)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(43),
				TeamId = teamId,
				UnitId = unitLogicId,
				Id = (int)nid,
				Value = delta
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void SetToken(Scene battleScene, int teamId, int unitLogicId, ETokenType type, int num)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(44),
				TeamId = teamId,
				UnitId = unitLogicId,
				Id = (int)type,
				Arg = num
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void SetStateTag(Scene battleScene, int unitLogicId, EStateTag tag, bool on)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(45),
				UnitId = unitLogicId,
				Id = (int)tag,
				Flag = on
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void SetManualInput(Scene battleScene, bool on)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)ExprUtility.Xor((-1358065151), (-1358065105)),
				Flag = on
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void SetManualChange(Scene battleScene, int value, int unitId, bool enemy)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(52),
				Id = value,
				Arg = unitId,
				Flag = enemy
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public static void PostPlayerVKey(Scene battleScene, int vkey, int[] args = null)
		{
			BattleSessionHost.SubmitPlayerInput((Scene)(battleScene), (vkey), (args));
		}

		public unsafe static void SetFakeTurnEarly(Scene battleScene, int turnIndex)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)47,
				Arg = turnIndex
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void EndBattle(Scene battleScene)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(2107430259 ^ 0x7D9CD543)
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void ReBattle(Scene battleScene, string recordName, BattleRecord record)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(49),
				Text = recordName,
				Payload = record
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public static void ReBattleFromFile(Scene battleScene, string recordName)
		{
			byte[] array = default;
			string path = default;
						goto __obf_state_105_default;
			__obf_state_105_3:
				if (array.Length == 0)
				{
					return;
				}
				goto __obf_state_105_2;
			__obf_state_105_default:
				path = ZString.Concat((string)("SaveBattleRecord/"), (string)(recordName), (string)(".bytes"));
				if (!File.Exists(path))
				{
					return;
				}
				goto __obf_state_105_1;
			__obf_state_105_1:
				array = File.ReadAllBytes(path);
				if (array != null)
				{
					goto __obf_state_105_3;
				}
				return;
			__obf_state_105_2:
				BattleAPI.ReBattle((Scene)(battleScene), (string)(recordName), (BattleRecord)(MemoryPackSerializeHelper.DeserializeFromBytes<BattleRecord>((array), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)));
				return;


		}

		public static void RequestFullNumerics(Scene battleScene, bool on)
		{
			object obj;
			if (battleScene == null)
			{
				obj = null;
				goto IL_007f;
			}
			int num = 5;
			goto IL_0008;
			IL_0008:
			BattlePlayerComponent battlePlayerComponent2 = default;
			object obj2 = default;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return;
				case 2:
					obj = null;
					break;
				case 4:
					obj = ((BattlePlayerComponent)(battlePlayerComponent2)).Context;
					break;
				case 1:
				{
					BattleWorldChannel battleWorldChannel2 = BattleWorldChannel.Find((BattleExecutionContext)(obj2));
					if (battleWorldChannel2 == null)
					{
						battleWorldChannel = battleWorldChannel2;
						num = 3;
					}
					else
					{
						battleWorldChannel = battleWorldChannel2;
						num = 0;
					}
					continue;
				}
				default:
				{
					BattlePlayerComponent battlePlayerComponent = ((Entity)(battleScene)).GetComponent<BattlePlayerComponent>();
					if (battlePlayerComponent == null)
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 2;
					}
					else
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 4;
					}
					continue;
				}
				case 0:
					((BattleWorldChannel)(battleWorldChannel)).RequestFullNumerics(((on ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				break;
			}
			goto IL_007f;
			IL_007f:
			obj2 = obj;
			num = 1;
			goto IL_0008;
		}

		public unsafe static void StartInitFakeSpt(Scene battleScene)
		{
			BattleExternalLogic battleExternalLogic = new BattleExternalLogic
			{
				Kind = (EBattleExternalLogicKind)(62)
			};
			BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
		}

		public unsafe static void SetFakeSptName(Scene battleScene, string name)
		{
			if (name != null)
			{
				switch (0)
				{
				}
				BattleExternalLogic battleExternalLogic = new BattleExternalLogic
				{
					Kind = (EBattleExternalLogicKind)(63),
					Text = name
				};
				BattleAPI.Post((Scene)(battleScene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
			}
		}

		public static void RequestBonusScenes(Scene battleScene, bool enemy)
		{
			int num = 0;
			<>c__DisplayClass154_0 obj2 = default;
			BattleExecutionContext battleExecutionContext = default;
			object obj3 = default;
			BattlePlayerComponent battlePlayerComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					obj2 = new <>c__DisplayClass154_0();
					obj2.enemy = enemy;
					if (battleScene != null)
					{
						num = 2;
						break;
					}
					obj = null;
					goto IL_00d9;
				case 1:
					battleExecutionContext = (BattleExecutionContext)obj3;
					obj2.channel = BattleWorldChannel.Find((BattleExecutionContext)(battleExecutionContext));
					if (obj2.channel != null)
					{
						num = 5;
						break;
					}
					return;
				case 3:
					obj = null;
					goto IL_00d9;
				case 2:
				{
					BattlePlayerComponent battlePlayerComponent2 = ((Entity)(battleScene)).GetComponent<BattlePlayerComponent>();
					if (battlePlayerComponent2 == null)
					{
						battlePlayerComponent = battlePlayerComponent2;
						num = 3;
					}
					else
					{
						battlePlayerComponent = battlePlayerComponent2;
						num = 4;
					}
					break;
				}
				case 5:
					BattleDebugAPI.Post((BattleExecutionContext)(battleExecutionContext), (System.Action)(new System.Action(obj2.<RequestBonusScenes>b__0)), (((byte)(1))) != 0);
					return;
				case 4:
					{
						obj = ((BattlePlayerComponent)(battlePlayerComponent)).Context;
						goto IL_00d9;
					}
					IL_00d9:
					obj3 = obj;
					num = 1;
					break;
				}
			}
		}

		public static void RequestTurnDebug(Scene battleScene, bool on)
		{
			object obj;
			if (battleScene == null)
			{
				obj = null;
				goto IL_007f;
			}
			int num = 1;
			goto IL_0008;
			IL_0008:
			BattlePlayerComponent battlePlayerComponent = default;
			object obj2 = default;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					obj = ((BattlePlayerComponent)(battlePlayerComponent)).Context;
					break;
				case 3:
					obj = null;
					break;
				default:
				{
					BattlePlayerComponent battlePlayerComponent2 = ((Entity)(battleScene)).GetComponent<BattlePlayerComponent>();
					if (battlePlayerComponent2 == null)
					{
						battlePlayerComponent = battlePlayerComponent2;
						num = 3;
					}
					else
					{
						battlePlayerComponent = battlePlayerComponent2;
						num = 0;
					}
					continue;
				}
				case 4:
					return;
				case 5:
				{
					BattleWorldChannel battleWorldChannel2 = BattleWorldChannel.Find((BattleExecutionContext)(obj2));
					if (battleWorldChannel2 == null)
					{
						battleWorldChannel = battleWorldChannel2;
						num = 4;
					}
					else
					{
						battleWorldChannel = battleWorldChannel2;
						num = 2;
					}
					continue;
				}
				case 2:
					((BattleWorldChannel)(battleWorldChannel)).RequestTurnDebug(((on ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				break;
			}
			goto IL_007f;
			IL_007f:
			obj2 = obj;
			num = 5;
			goto IL_0008;
		}

		public static BattleTurnDebugSample ReadTurnDebug(Scene battleScene)
		{
			int num = 0;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 2:
					return ((BattleWorldSnapshot)(battleWorldSnapshot)).TurnDebug;
				}
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(battleScene));
				if (battleWorldSnapshot2 == null)
				{
					battleWorldSnapshot = battleWorldSnapshot2;
					num = 1;
				}
				else
				{
					battleWorldSnapshot = battleWorldSnapshot2;
					num = 2;
				}
			}
		}

		public static void Pause(Scene battleScene, bool pauseCamera = false, bool pauseSnapshotUpdates = false)
		{
			switch (0)
			{
			}
			BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
			try
			{
				if (battleScene == null)
				{
					return;
				}
				int num = 0;
				EventDispatcherComponent eventDispatcherComponent = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					case 1:
						((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_RealBattleNeedPause
						{
							PauseCamera = pauseCamera,
							PauseSnapshotUpdates = pauseSnapshotUpdates
						}));
						return;
					}
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(battleScene)).RootDispatcher();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 2;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
		}

		public static void Resume(Scene battleScene)
		{
			switch (0)
			{
			}
			BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
			try
			{
				if (battleScene == null)
				{
					return;
				}
				int num = 0;
				EventDispatcherComponent eventDispatcherComponent = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return;
					case 2:
						((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
						return;
					}
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(battleScene)).RootDispatcher();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 2;
					}
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
		}

		public static bool IsGmBattlePaused(Scene currentScene)
		{
			int num;
			if (currentScene != null)
			{
				num = 3;
				goto IL_0008;
			}
			object obj = null;
			goto IL_009c;
			IL_0008:
			LocalBattleComponent localBattleComponent = default;
			object obj3 = default;
			BattleRecordComponent battleRecordComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj4;
				switch (num)
				{
				case 1:
					localBattleComponent = (LocalBattleComponent)obj3;
					if (localBattleComponent == null)
					{
						if (currentScene == null)
						{
							obj4 = null;
							goto IL_00a8;
						}
						num = 2;
						continue;
					}
					num = 4;
					continue;
				case 2:
					obj4 = ((Entity)(currentScene)).GetComponent<BattleRecordComponent>();
					goto IL_00a8;
				case 4:
					return ((LocalBattleComponent)(localBattleComponent)).ExternalPaused;
				case 0:
					return ((BattleRecordComponent)(battleRecordComponent)).ExternalPaused;
				case 5:
					{
						battleRecordComponent = (BattleRecordComponent)obj2;
						if (battleRecordComponent != null)
						{
							num = 0;
							continue;
						}
						return EngineRuntime.Pause;
					}
					IL_00a8:
					obj2 = obj4;
					num = 5;
					continue;
				}
				break;
			}
			obj = ((Entity)(currentScene)).GetComponent<LocalBattleComponent>();
			goto IL_009c;
			IL_009c:
			obj3 = obj;
			num = 1;
			goto IL_0008;
		}

		public static bool IsBattleViewPaused(Scene currentScene)
		{
			object obj;
			if (currentScene == null)
			{
				obj = null;
				goto IL_00a4;
			}
			int num = 3;
			goto IL_000b;
			IL_000b:
			BattleRecordComponent battleRecordComponent = default;
			LocalBattleComponent localBattleComponent = default;
			object obj4 = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 6:
					return battleRecordComponent.ExternalPauseNotified;
				case 1:
					localBattleComponent = (LocalBattleComponent)obj4;
					if (localBattleComponent == null)
					{
						if (currentScene != null)
						{
							num = 2;
							continue;
						}
						obj3 = null;
						goto IL_00b0;
					}
					num = 4;
					continue;
				case 2:
					obj3 = ((Entity)(currentScene)).GetComponent<BattleRecordComponent>();
					goto IL_00b0;
				case 0:
					battleRecordComponent = (BattleRecordComponent)obj2;
					num = ((battleRecordComponent == null) ? 5 : 6);
					continue;
				case 4:
					return localBattleComponent.ExternalPauseNotified;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_00b0:
					obj2 = obj3;
					num = 0;
					continue;
				}
				break;
			}
			obj = ((Entity)(currentScene)).GetComponent<LocalBattleComponent>();
			goto IL_00a4;
			IL_00a4:
			obj4 = obj;
			num = 1;
			goto IL_000b;
		}

		public static void RequestGmBattlePause(Scene clientScene, bool paused)
		{
			object obj;
			if (clientScene == null)
			{
				obj = null;
				goto IL_0070;
			}
			int num = 1;
			goto IL_0008;
			IL_0008:
			EventDispatcherComponent eventDispatcherComponent = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					eventDispatcherComponent = (EventDispatcherComponent)obj2;
					if (eventDispatcherComponent == null)
					{
						return;
					}
					num = ((!paused) ? 3 : 2);
					continue;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
					return;
				case 3:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
					return;
				}
				break;
			}
			obj = ((Entity)(clientScene)).GetComponent<EventDispatcherComponent>();
			goto IL_0070;
			IL_0070:
			obj2 = obj;
			num = 0;
			goto IL_0008;
		}

		public static void Build(TeamPresetComponent self, BattleBuildConf BattleConf, TeamSaveData saveData, BoardData boardData = null, TeamExtraBuildData extraData = null)
		{
			switch (0)
			{
			}
			BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
			try
			{
				switch (0)
				{
				}
				((TeamPresetComponent)(self)).Build((BattleBuildConf)(BattleConf), (TeamSaveData)(saveData), (BoardData)(boardData), (TeamExtraBuildData)(extraData), (List<ChessBuildResult>)(null));
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
		}

		public static void BuildBoardData(TeamPresetComponent self, BattleBuildConf BattleConf, BoardData data, TeamExtraBuildData extraData, List<ChessBuildResult> chessResults)
		{
			switch (0)
			{
			}
			BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
			try
			{
				switch (0)
				{
				}
				((TeamPresetComponent)(self)).BuildBoardData((BattleBuildConf)(BattleConf), (BoardData)(data), (TeamExtraBuildData)(extraData), (List<ChessBuildResult>)(chessResults));
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
		}

		public static (ulong applied, ulong matched, int? value) GetPlacementPreview(DetailBoard board, Vector2_Int pos, EAttributeType? attribute, EChessCheckRange range)
		{
			switch (0)
			{
			default:
			{
				BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
				try
				{
					int num = 0;
					DetailChess detailChess = default;
					int? num2 = default;
					int current = default;
					while (true)
					{
						int? num4;
						switch (num)
						{
						case 3:
							num4 = null;
							goto IL_00a7;
						default:
							detailChess = ((DetailBoard)(board)).GetChessOnPos((pos));
							num = (attribute.HasValue ? 1 : 3);
							break;
						case 1:
							num4 = ((DetailChess)(detailChess)).GetMaxCharacterAttr((EAttributeType)((int)attribute.Value), (EChessCheckRange)((int)range));
							goto IL_00a7;
						case 2:
							{
								int? item = num2;
								ulong num3 = (ulong)(0);
								List<int>.Enumerator enumerator = detailChess.buffCheckedList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_013e:
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 2:
												if (!enumerator.MoveNext())
												{
													goto end_IL_00d8;
												}
												num = 0;
												continue;
											case 1:
												num3 = (ulong)ExprUtility.Or(((long)num3), ((long)ExprUtility.Xor((-2097817526), (-2097817525)) << (current & (63))));
												break;
											default:
												current = enumerator.Current;
												if ((uint)current < (uint)64)
												{
													num = 1;
													continue;
												}
												break;
											}
											goto IL_013e;
											continue;
											end_IL_00d8:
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
								return 0 switch
								{
									_ => (applied: detailChess.appliedPlacementEffects, matched: num3, value: item), 
								};
							}
							IL_00a7:
							num2 = num4;
							num = 2;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public static void GetCellBuffInRange(DetailBoard self, List<ECellBuff> ret, Vector2_Int pos, Vector2_Int size)
		{
			switch (0)
			{
			}
			BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
			try
			{
				switch (0)
				{
				}
				((DetailBoard)(self)).GetCellBuffInRange((List<ECellBuff>)(ret), (pos), (size));
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
		}
	}
}
