namespace VGame.FunctionView
{
	[FriendOf(typeof(BattleBackupResComponent))]
	public static class BattleBackupResComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_BattleBackupResComponent_AwakeSystem : AwakeSystem<BattleBackupResComponent>
		{
			protected override void Awake(BattleBackupResComponent self)
			{
				BattleBackupResComponentSystem.Awake((BattleBackupResComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_BattleBackupResComponent_UpdateSystem : UpdateSystem<BattleBackupResComponent>
		{
			protected override void Update(BattleBackupResComponent self)
			{
				BattleBackupResComponentSystem.Update((BattleBackupResComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_BattleBackupResComponent_DestroySystem : DestroySystem<BattleBackupResComponent>
		{
			protected override void Destroy(BattleBackupResComponent self)
			{
				BattleBackupResComponentSystem.Destroy((BattleBackupResComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAsync>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleCharacterLoad load;

			public BattleBackupResComponent self;

			public PreBattleViewComponent preBattle;

			public int generation;

			private int <characterId>5__2;

			private bool <done>5__3;

			private ETTask <presentationLoad>5__4;

			private object <>u__1;

			private TaskAwaiter <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)2)
							{
								goto IL_0080;
							}
							break;
						case 0:
							<characterId>5__2 = load.CharacterId;
							BattleBackupResComponentSystem.HoldUiBlock((BattleBackupResComponent)(self), (<characterId>5__2));
							<done>5__3 = (byte)(0) != 0;
							break;
						}
						break;
						IL_0080:
						num2 = 0;
					}
					try
					{
						num2 = num switch
						{
							0 => 10, 
							2 => 0, 
							1 => 11, 
							_ => 8, 
						};
						TaskAwaiter taskAwaiter = default;
						ETTask eTTask = default;
						ref <LoadAsync>d__35 reference = default;
						PreBattleViewComponent preBattleViewComponent2 = default;
						ref <LoadAsync>d__35 reference2 = default;
						object obj = default;
						while (true)
						{
							ref <LoadAsync>d__35 reference3;
							object obj2;
							switch (num2)
							{
							case 2:
								taskAwaiter = DeserializeJobThread.WaitForComplete().GetAwaiter();
								if (!taskAwaiter.IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_01dc;
							case 3:
								taskAwaiter.GetResult();
								if (!BattleBackupResComponentSystem.Alive((BattleBackupResComponent)(self), (BattleCharacterLoad)(load), (generation)))
								{
									break;
								}
								num2 = 6;
								continue;
							case 13:
								((ETTask)(eTTask)).GetResult();
								if (<presentationLoad>5__4 != null)
								{
									num2 = 12;
									continue;
								}
								goto IL_0266;
							case 16:
								if (BattleBackupResComponentSystem.Alive((BattleBackupResComponent)(self), (BattleCharacterLoad)(load), (generation)))
								{
									num2 = 2;
									continue;
								}
								break;
							case 10:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00ef;
							case 9:
								((ETTask)(eTTask)).GetResult();
								goto IL_0266;
							case 0:
								taskAwaiter = <>u__2;
								<>u__2 = default;
								num = (<>1__state = -1);
								goto IL_01dc;
							case 4:
								num = (<>1__state = 2);
								<>u__2 = taskAwaiter;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter*)((UIntPtr)(&taskAwaiter)), ref this);
								return;
							case 11:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0389;
							case 12:
								eTTask = ((ETTask)(<presentationLoad>5__4)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 14;
									continue;
								}
								goto IL_0389;
							case 15:
								reference3 = ref reference;
								obj2 = ((PreBattleViewComponent)(preBattleViewComponent2)).LoadPresentationAssets();
								goto IL_040b;
							case 5:
								reference3 = ref reference;
								obj2 = null;
								goto IL_040b;
							case 1:
								reference2.<presentationLoad>5__4 = (ETTask)obj;
								eTTask = ((ETTask)(((ALoader)(load.Loader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 7;
									continue;
								}
								goto IL_00ef;
							default:
							{
								PreBattleViewComponent preBattleViewComponent = preBattle;
								if (preBattleViewComponent == null)
								{
									preBattleViewComponent2 = preBattleViewComponent;
									reference = ref this;
									num2 = 5;
								}
								else
								{
									preBattleViewComponent2 = preBattleViewComponent;
									reference = ref this;
									num2 = 15;
								}
								continue;
							}
							case 7:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 14:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 6:
								{
									load.Ready = (byte)(1) != 0;
									self.SpawnDirty = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									long num3 = BattleBackupResComponentSystem.NowMs() - load.StartMs;
									Log.Info((string)(ZString.Format((string)("[BackupRes] 角色 {0} 加载完，{1} 毫秒"), (<characterId>5__2), (num3))));
									BattleBackupResComponentSystem.ScanCombatRes((BattleBackupResComponent)(self));
									<done>5__3 = (byte)(1) != 0;
									<presentationLoad>5__4 = null;
									break;
								}
								IL_0266:
								num2 = 16;
								continue;
								IL_040b:
								obj = obj2;
								reference2 = ref reference3;
								num2 = 1;
								continue;
								IL_0389:
								num2 = 9;
								continue;
								IL_00ef:
								num2 = 13;
								continue;
								IL_01dc:
								num2 = 3;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 3;
						while (true)
						{
							switch (num2)
							{
							case 5:
								if (!((Entity)(self)).IsDisposed)
								{
									num2 = 7;
									continue;
								}
								break;
							case 8:
								BattleBackupResComponentSystem.SpawnLineup((BattleBackupResComponent)(self));
								BattleBackupResComponentSystem.CompleteHold((BattleBackupResComponent)(self));
								goto IL_052a;
							case 7:
							{
								BattleBackupResComponent battleBackupResComponent = self;
								battleBackupResComponent.Loading = ExprUtility.Subtract((battleBackupResComponent.Loading), (1));
								if (self.Loading < 0)
								{
									num2 = 4;
									continue;
								}
								goto IL_067d;
							}
							case 9:
								BattleBackupResComponentSystem.ReleaseUiBlock((BattleBackupResComponent)(self), (<characterId>5__2));
								BattleLineupGate.OnDataPosted((BattleBackupResComponent)(self));
								break;
							case 2:
								if (!BattleBackupResComponentSystem.LineupPending((BattleBackupResComponent)(self)))
								{
									num2 = 8;
									continue;
								}
								goto IL_052a;
							case 0:
								if (self != null)
								{
									num2 = 5;
									continue;
								}
								break;
							case 1:
								if (self.ResumeWhenReady)
								{
									num2 = 2;
									continue;
								}
								goto IL_052a;
							case 6:
								self.Ready = self.Loading == 0;
								if (<done>5__3)
								{
									num2 = 1;
									continue;
								}
								goto IL_052a;
							case 4:
								self.Loading = 0;
								goto IL_067d;
							default:
								{
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 0;
										continue;
									}
									break;
								}
								IL_067d:
								num2 = 6;
								continue;
								IL_052a:
								num2 = 9;
								continue;
							}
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const float WarnSeconds = 3f;

		private const long UiBlockTimeoutMs = 20000L;

		private const int UiBlockCode = 87000021;

		private static int SpawnOverrideId;

		public static long NowMs()
		{
			return (long)ExprUtility.Multiply((Time.realtimeSinceStartupAsDouble), (-1748121018));
		}

		public static int BackupCharacterCount()
		{
			int num = 4;
			int num2 = default;
			List<BattleCharacterLoad> loads = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 < loads.Count)
					{
						num = 5;
						continue;
					}
					return num3;
				case 5:
					if (loads[num2] != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				default:
					num3 = 0;
					loads = BattleCharacterLoads.Loads;
					num2 = 0;
					goto IL_0036;
				case 3:
					num2 += 1;
					goto IL_0036;
				case 2:
					{
						if (!loads[num2].FromStart)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0036:
					num = 0;
					continue;
				}
				num = 3;
			}
		}

		[EntitySystem]
		private static void Awake(this BattleBackupResComponent self)
		{
			int num = 3;
			BattleBackupResComponent battleBackupResComponent3 = default;
			Scene scene = default;
			BattleBackupResComponent battleBackupResComponent = default;
			long sceneId = default;
			while (true)
			{
				BattleBackupResComponent battleBackupResComponent2;
				long num2;
				switch (num)
				{
				case 2:
					battleBackupResComponent2 = battleBackupResComponent3;
					num2 = ((Entity)(scene)).InstanceId;
					goto IL_0073;
				case 1:
					battleBackupResComponent2 = battleBackupResComponent3;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0073;
				case 0:
					{
						battleBackupResComponent.SceneId = sceneId;
						return;
					}
					IL_0073:
					sceneId = num2;
					battleBackupResComponent = battleBackupResComponent2;
					num = 0;
					continue;
				}
				Scene scene2 = ((Entity)(self)).DomainScene();
				if (scene2 == null)
				{
					scene = scene2;
					battleBackupResComponent3 = self;
					num = 1;
				}
				else
				{
					scene = scene2;
					battleBackupResComponent3 = self;
					num = 2;
				}
			}
		}

		[EntitySystem]
		private static void Update(this BattleBackupResComponent self)
		{
			float num2 = default;
						goto __obf_state_50_default;
			__obf_state_50_default:
				BattleBackupResComponentSystem.TickUiBlock((BattleBackupResComponent)(self));
				BattleBackupResComponentSystem.TickSnapshot((BattleBackupResComponent)(self));
				BattleBackupResComponentSystem.SyncLineup((BattleBackupResComponent)(self));
				if (self.SpawnDirty)
				{
					goto __obf_state_50_3;
				}
				goto IL_006d;
			__obf_state_50_0:
				if (!self.ResumeWhenReady)
				{
					return;
				}
				goto __obf_state_50_1;
			__obf_state_50_3:
				BattleBackupResComponentSystem.SpawnOne((BattleBackupResComponent)(self));
				goto IL_006d;
			__obf_state_50_2:
				num2 = ExprUtility.Subtract((Time.realtimeSinceStartup), (self.WaitStart));
				if (num2 < -875652431)
				{
					return;
				}
				goto __obf_state_50_5;
			__obf_state_50_1:
				if (self.Warned)
				{
					return;
				}
				goto __obf_state_50_2;
			__obf_state_50_5:
				{
					self.Warned = (byte)(1) != 0;
					BattleBackupResComponentSystem.Warn((BattleBackupResComponent)(self), (num2));
					return;
				}
			IL_006d:
				goto __obf_state_50_0;


		}

		[EntitySystem]
		private static void Destroy(this BattleBackupResComponent self)
		{
			int num = 1;
			IDisposable disposable = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 4;
					break;
				case 2:
					if (self.SceneId == BattleCharacterLoads.OwnerSceneId)
					{
						BattleCharacterLoadsSystem.ReleaseAll();
					}
					goto IL_0095;
				case 0:
					disposable.Dispose();
					goto case 3;
				case 5:
				{
					self.WaitingLogicIds.Clear();
					BattleLineupGate.Clear((BattleBackupResComponent)(self));
					BattleBackupResComponentSystem.ClearUiBlock((BattleBackupResComponent)(self));
					self.ResumeWhenReady = (byte)(0) != 0;
					IDisposable lineupHold = self.LineupHold;
					if (lineupHold == null)
					{
						disposable = lineupHold;
						num = 3;
					}
					else
					{
						disposable = lineupHold;
						num = 0;
					}
					break;
				}
				default:
					if (self.SceneId != 0L)
					{
						num = 2;
						break;
					}
					goto IL_0095;
				case 4:
					{
						self.LineupHold = null;
						self.Loading = 0;
						self.Started = (byte)(0) != 0;
						self.Ready = (byte)(0) != 0;
						self.SpawnDirty = (byte)(0) != 0;
						self.Warned = (byte)(0) != 0;
						self.SeenRealStart = (byte)(0) != 0;
						self.OpeningLeaseId = 0;
						return;
					}
					IL_0095:
					num = 5;
					break;
				}
			}
		}

		public static bool ArmHold(Scene scene)
		{
			int num = 3;
			BattleBackupResComponent battleBackupResComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((!BattleBackupResComponentSystem.Enabled() || scene == null) ? 1 : 4);
					break;
				case 4:
					battleBackupResComponent = BattleBackupResComponentSystem.Find((Scene)(scene));
					num = ((battleBackupResComponent == null) ? 2 : 5);
					break;
				case 0:
					return (byte)(0) != 0;
				case 5:
					battleBackupResComponent.SeenSequence = ExprUtility.Multiply((-1691519837), (0));
					BattleBackupResComponentSystem.SyncLineup((BattleBackupResComponent)(battleBackupResComponent));
					num = ((!BattleBackupResComponentSystem.LineupPending((BattleBackupResComponent)(battleBackupResComponent))) ? 0 : 6);
					break;
				case 1:
					return (byte)(0) != 0;
				case 6:
					battleBackupResComponent.Warned = (byte)(0) != 0;
					battleBackupResComponent.WaitStart = Time.realtimeSinceStartup;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public static bool KeepHolding(Scene scene, IDisposable hold)
		{
			int num = 3;
			BattleBackupResComponent battleBackupResComponent = default;
			IDisposable disposable = default;
			while (true)
			{
				switch (num)
				{
				default:
					battleBackupResComponent = BattleBackupResComponentSystem.Find((Scene)(scene));
					if (battleBackupResComponent != null)
					{
						num = 6;
						break;
					}
					goto IL_0070;
				case 4:
					disposable.Dispose();
					goto case 1;
				case 5:
				{
					battleBackupResComponent.ResumeWhenReady = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					IDisposable lineupHold = battleBackupResComponent.LineupHold;
					if (lineupHold == null)
					{
						disposable = lineupHold;
						num = 1;
					}
					else
					{
						disposable = lineupHold;
						num = 4;
					}
					break;
				}
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = 2;
					break;
				case 6:
					if (BattleBackupResComponentSystem.LineupPending((BattleBackupResComponent)(battleBackupResComponent)))
					{
						num = 5;
						break;
					}
					goto IL_0070;
				case 2:
					{
						battleBackupResComponent.LineupHold = hold;
						return (byte)(1) != 0;
					}
					IL_0070:
					num = 0;
					break;
				}
			}
		}

		public static bool TryDeferPrefab(UnitView view, string prefabPath)
		{
			BattleBackupResComponent battleBackupResComponent = default;
			bool flag = default;
			BattleCharacterLoad battleCharacterLoad = default;
						goto __obf_state_51_default;
			__obf_state_51_0:
				battleBackupResComponent = BattleBackupResComponentSystem.Find((Scene)(((Entity)(view)).DomainScene()));
				flag = ((UnitView)(view)).LogicId == SpawnOverrideId;
				if (!flag)
				{
					goto __obf_state_51_5;
				}
				goto IL_00d2;
			__obf_state_51_default:
				if (BattleBackupResComponentSystem.Enabled() && view != null)
				{
					goto __obf_state_51_6;
				}
				goto IL_00c7;
			__obf_state_51_2:
				if (battleCharacterLoad.Ready)
				{
					goto __obf_state_51_8;
				}
				goto IL_0178;
			__obf_state_51_11:
				if (!BattleBackupResComponentSystem.IsDeferredUnit((UnitView)(view)))
				{
					goto __obf_state_51_1;
				}
				goto IL_00d2;
			__obf_state_51_6:
				if (string.IsNullOrEmpty(prefabPath))
				{
					goto IL_00c7;
				}
				goto __obf_state_51_0;
			__obf_state_51_1:
				return (byte)(0) != 0;
			__obf_state_51_5:
				if (!BattleBackupResComponentSystem.ContainsWaiting((BattleBackupResComponent)(battleBackupResComponent), (((UnitView)(view)).LogicId)))
				{
					goto __obf_state_51_11;
				}
				goto IL_00d2;
			__obf_state_51_4:
				battleCharacterLoad = BattleBackupResComponentSystem.LoadOf((UnitView)(view));
				if (battleCharacterLoad != null)
				{
					goto __obf_state_51_2;
				}
				goto IL_0178;
			__obf_state_51_8:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_51_7:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_51_10:
				if (!BattleBackupResComponentSystem.ShownByLineup((UnitView)(view)))
				{
					goto __obf_state_51_13;
				}
				goto IL_01fe;
			__obf_state_51_13:
				BattleBackupResComponentSystem.MarkWaiting((UnitView)(view));
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			__obf_state_51_12:
				if (BattleBackupResComponentSystem.IsDeferredUnit((UnitView)(view)))
				{
					goto __obf_state_51_10;
				}
				goto IL_01fe;
			__obf_state_51_3:
				{
					BattleBackupResComponentSystem.MarkWaiting((UnitView)(view));
					return (byte)(1) != 0;
				}
			IL_0178:
				goto __obf_state_51_3;
			IL_01fe:
				goto __obf_state_51_4;
			IL_00d2:
				if (!flag)
				{
					goto __obf_state_51_12;
				}
				goto IL_01fe;
			IL_00c7:
				goto __obf_state_51_7;


		}

		public static bool RequestResFor(UnitView view)
		{
			int num = 7;
			BattleCharacterLoad battleCharacterLoad = default;
			BattleBackupResComponent battleBackupResComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (battleCharacterLoad.Ready)
					{
						num = 4;
						break;
					}
					goto IL_00af;
				case 8:
					if (((Entity)(view)).IsDisposed)
					{
						goto IL_00f8;
					}
					num = 6;
					break;
				case 4:
					return (byte)(0) != 0;
				case 6:
					battleBackupResComponent = BattleBackupResComponentSystem.Find((Scene)(((Entity)(view)).DomainScene()));
					num = ((battleBackupResComponent == null) ? 1 : 5);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					if (BattleBackupResComponentSystem.Enabled() && view != null)
					{
						num = 8;
						break;
					}
					goto IL_00f8;
				case 3:
					return (byte)(0) != 0;
				case 5:
					battleCharacterLoad = BattleBackupResComponentSystem.LoadOf((UnitView)(view));
					if (battleCharacterLoad != null)
					{
						num = 2;
						break;
					}
					goto IL_00af;
				case 0:
					{
						BattleBackupResComponentSystem.MarkWaiting((UnitView)(view));
						SpawnOverrideId = ((UnitView)(view)).LogicId;
						try
						{
							switch (0)
							{
							default:
								BattleBackupResComponentSystem.RequestFor((BattleBackupResComponent)(battleBackupResComponent), (UnitView)(view));
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								SpawnOverrideId = 0;
								break;
							}
						}
						return 0 switch
						{
							_ => BattleBackupResComponentSystem.LoadOf((UnitView)(view)) != null, 
						};
					}
					IL_00f8:
					num = 3;
					break;
					IL_00af:
					num = 0;
					break;
				}
			}
		}

		public static void OnWantShow(Scene scene, int logicId)
		{
			object obj = default;
			UnitView unitView = default;
			BattleBackupResComponent battleBackupResComponent = default;
			GameObjectComponent gameObjectComponent = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 7:
					obj2 = null;
					goto IL_013c;
				case 4:
					if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					continue;
				case 6:
					if (!BattleBackupResComponentSystem.IsDeferredUnit((UnitView)(unitView)))
					{
						return;
					}
					break;
				case 3:
					battleBackupResComponent = BattleBackupResComponentSystem.Find((Scene)(scene));
					if (!BattleBackupResComponentSystem.ContainsWaiting((BattleBackupResComponent)(battleBackupResComponent), (logicId)))
					{
						num = 6;
						continue;
					}
					break;
				case 0:
				{
					GameObjectComponent gameObjectComponent2 = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent2 == null)
					{
						gameObjectComponent = gameObjectComponent2;
						num = 7;
					}
					else
					{
						gameObjectComponent = gameObjectComponent2;
						num = 5;
					}
					continue;
				}
				case 8:
					unitView = UnitViewRegistry.ViewOf((logicId));
					if (unitView != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					if (!((Entity)(unitView)).IsDisposed)
					{
						num = 0;
						continue;
					}
					return;
				case 5:
					obj2 = ((GameObjectComponent)(gameObjectComponent)).GameObject;
					goto IL_013c;
				default:
					{
						if (BattleBackupResComponentSystem.Enabled() && scene != null && logicId != 0)
						{
							num = 8;
							continue;
						}
						return;
					}
					IL_013c:
					obj = obj2;
					num = 4;
					continue;
				}
				break;
			}
			SpawnOverrideId = logicId;
			try
			{
				num = 2;
				BattleCharacterLoad battleCharacterLoad = default;
								goto __obf_state_52_default;
				__obf_state_52_3:
					if (battleCharacterLoad.Ready)
					{
						goto __obf_state_52_0;
					}
					goto IL_01a7;
				__obf_state_52_default:
					battleCharacterLoad = BattleBackupResComponentSystem.LoadOf((UnitView)(unitView));
					if (battleCharacterLoad != null)
					{
						goto __obf_state_52_3;
					}
					goto IL_01a7;
				__obf_state_52_0:
					BattleBackupResComponentSystem.TrySpawn((BattleBackupResComponent)(battleBackupResComponent), (UnitView)(unitView));
					return;
				__obf_state_52_1:
					{
						BattleBackupResComponentSystem.MarkWaiting((UnitView)(unitView));
						BattleBackupResComponentSystem.RequestFor((BattleBackupResComponent)(BattleBackupResComponentSystem.Ensure((Scene)(scene))), (UnitView)(unitView));
						return;
					}
				IL_01a7:
					goto __obf_state_52_1;


			}
			finally
			{
				switch (0)
				{
				default:
					SpawnOverrideId = 0;
					break;
				}
			}
		}

		private static bool Enabled()
		{
			return BattleEntryRequest.Current.DeferCharacterRes;
		}

		private static BattleBackupResComponent Ensure(Scene scene)
		{
			object obj;
			if (scene == null)
			{
				obj = null;
				goto IL_00b6;
			}
			int num = 2;
			goto IL_0008;
			IL_0008:
			BattleViewWorldComponent battleViewWorldComponent2 = default;
			BattleBackupResComponent result = default;
			object obj2 = default;
			while (true)
			{
				BattleBackupResComponent battleBackupResComponent;
				switch (num)
				{
				case 5:
					battleBackupResComponent = ((Entity)(battleViewWorldComponent2)).GetComponent<BattleBackupResComponent>();
					if (battleBackupResComponent == null)
					{
						result = battleBackupResComponent;
						num = 0;
						continue;
					}
					goto IL_00ce;
				case 3:
					battleViewWorldComponent2 = (BattleViewWorldComponent)obj2;
					if (battleViewWorldComponent2 != null)
					{
						num = 4;
						continue;
					}
					goto IL_0028;
				case 4:
					if (!((Entity)(battleViewWorldComponent2)).IsDisposed)
					{
						num = 5;
						continue;
					}
					goto IL_0028;
				case 0:
				{
					BattleViewWorldComponent battleViewWorldComponent = battleViewWorldComponent2;
					int num2 = 0;
					TraceRt.ViewEnter((171034243));
					battleBackupResComponent = ((Entity)(battleViewWorldComponent)).AddComponent<BattleBackupResComponent>((((byte)num2)) != 0);
					TraceRt.ViewExit();
					goto IL_00ce;
				}
				case 1:
					{
						return result;
					}
					IL_00ce:
					result = battleBackupResComponent;
					num = 1;
					continue;
					IL_0028:
					return null;
				}
				break;
			}
			obj = ((Entity)(scene)).GetComponent<BattleViewWorldComponent>();
			goto IL_00b6;
			IL_00b6:
			obj2 = obj;
			num = 3;
			goto IL_0008;
		}

		public static BattleBackupResComponent Find(Scene scene)
		{
			if (scene != null)
			{
				int num = 1;
				BattleViewWorldComponent battleViewWorldComponent = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return null;
					case 2:
						return ((Entity)(battleViewWorldComponent)).GetComponent<BattleBackupResComponent>();
					}
					BattleViewWorldComponent battleViewWorldComponent2 = ((Entity)(scene)).GetComponent<BattleViewWorldComponent>();
					if (battleViewWorldComponent2 == null)
					{
						battleViewWorldComponent = battleViewWorldComponent2;
						num = 0;
					}
					else
					{
						battleViewWorldComponent = battleViewWorldComponent2;
						num = 2;
					}
				}
			}
			return null;
		}

		private static void MarkWaiting(UnitView view)
		{
			Scene scene = default;
			BattleBackupResComponent battleBackupResComponent = default;
						goto __obf_state_53_default;
			__obf_state_53_default:
				scene = ((Entity)(view)).DomainScene();
				if (scene == null)
				{
					return;
				}
				goto __obf_state_53_1;
			__obf_state_53_1:
				if (!((Entity)(view)).IsDisposed)
				{
					goto __obf_state_53_0;
				}
				return;
			__obf_state_53_2:
				if (BattleBackupResComponentSystem.ContainsWaiting((BattleBackupResComponent)(battleBackupResComponent), (((UnitView)(view)).LogicId)))
				{
					return;
				}
				goto __obf_state_53_4;
			__obf_state_53_0:
				battleBackupResComponent = BattleBackupResComponentSystem.Ensure((Scene)(scene));
				if (battleBackupResComponent != null)
				{
					goto __obf_state_53_2;
				}
				return;
			__obf_state_53_4:
				battleBackupResComponent.WaitingLogicIds.Add(((UnitView)(view)).LogicId);
				return;


		}

		private static bool ContainsWaiting(BattleBackupResComponent self, int logicId)
		{
			int num = ((self != null) ? 1 : 6);
			int num2 = default;
			List<int> waitingLogicIds = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 3:
					num = ((num2 >= waitingLogicIds.Count) ? 5 : 0);
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_004b;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((waitingLogicIds[num2] != logicId) ? 2 : 4);
					break;
				case 1:
					waitingLogicIds = self.WaitingLogicIds;
					num2 = 0;
					goto IL_004b;
				case 5:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_004b:
					num = 3;
					break;
				}
			}
		}

		private static bool IsDeferredUnit(UnitView view)
		{
			int num = 0;
			UnitView unitView2 = default;
			UnitView unitView = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return ((UnitView)(unitView2)).TeamCode < 0;
				case 1:
					unitView2 = UnitViewRegistry.ViewOf((((UnitView)(view)).ParentLogicId));
					num = ((unitView2 == null) ? 8 : 5);
					break;
				case 9:
					if (((UnitView)(unitView)).TeamCode < 0)
					{
						num = 4;
						break;
					}
					goto IL_0090;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					num = ((((UnitView)(view)).TeamCode >= ExprUtility.Multiply((-1691519837), (0))) ? 7 : 3);
					break;
				case 6:
					if (((UnitView)(view)).RootLogicId != ((UnitView)(view)).LogicId)
					{
						num = 2;
						break;
					}
					goto IL_0090;
				case 2:
					unitView = UnitViewRegistry.ViewOf((((UnitView)(view)).RootLogicId));
					if (unitView != null)
					{
						num = 9;
						break;
					}
					goto IL_0090;
				case 4:
					return (byte)(1) != 0;
				case 7:
					if (((UnitView)(view)).RootLogicId != 0)
					{
						num = 6;
						break;
					}
					goto IL_0090;
				case 8:
					{
						return (byte)(0) != 0;
					}
					IL_0090:
					num = 1;
					break;
				}
			}
		}

		private static bool ShownByLineup(UnitView view)
		{
			switch ((view == null) ? 0 : 1)
			{
			default:
				return (byte)(0) != 0;
			case 1:
			{
				Scene scene = ((Entity)(view)).DomainScene();
				TraceRt.ViewEnter((274747272));
				BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
				TraceRt.ViewExit();
				return BattleBackupResComponentSystem.ShownByLineup((BattleWorldSnapshot)(battleWorldSnapshot), (UnitView)(view));
			}
			}
		}

		private static bool ShownByLineup(BattleWorldSnapshot snapshot, UnitView view)
		{
			int num = ((snapshot != null && view != null) ? 9 : 1);
			int num5 = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 8:
					if (BattleBackupResComponentSystem.IsMember((BattleWorldSnapshot)(snapshot), (num5)))
					{
						num = 12;
						break;
					}
					goto IL_017a;
				case 2:
					num = ((((UnitView)(view)).RootLogicId == 0) ? 0 : 6);
					break;
				case 0:
					num3 = ((UnitView)(view)).LogicId;
					goto IL_01bc;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num3 = ((UnitView)(view)).RootLogicId;
					goto IL_01bc;
				case 5:
					return (byte)(1) != 0;
				case 11:
					num5 = num4;
					if (num5 != ((UnitView)(view)).LogicId)
					{
						num = 8;
						break;
					}
					goto IL_017a;
				case 12:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					if (num2 != ((UnitView)(view)).LogicId)
					{
						num = 3;
						break;
					}
					goto IL_0185;
				case 9:
					num = ((!BattleBackupResComponentSystem.IsMember((BattleWorldSnapshot)(snapshot), (((UnitView)(view)).LogicId))) ? 2 : 5);
					break;
				case 3:
					return BattleBackupResComponentSystem.IsMember((BattleWorldSnapshot)(snapshot), (num2));
				case 7:
					num2 = ((UnitView)(view)).ParentLogicId;
					if (num2 != 0)
					{
						num = 4;
						break;
					}
					goto IL_0185;
				case 10:
					{
						return (byte)(0) != 0;
					}
					IL_01bc:
					num4 = num3;
					num = 11;
					break;
					IL_0185:
					num = 10;
					break;
					IL_017a:
					num = 7;
					break;
				}
			}
		}

		private unsafe static bool IsMember(BattleWorldSnapshot snapshot, int logicId)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			ref BattleWorldTeam reference = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = 0;
					goto IL_00fd;
				case 7:
					num3 += 1;
					goto IL_00fd;
				case 8:
					num2 += 1;
					goto IL_011e;
				case 6:
					num = ((num3 < ((BattleWorldSnapshot)(snapshot)).TeamCount) ? 5 : 0);
					break;
				case 5:
					reference = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_011e;
				case 3:
					num = ((num2 >= reference.MemberCount) ? 7 : 2);
					break;
				case 2:
					num = ((((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (num2)) != logicId) ? 8 : 4);
					break;
				case 4:
					return (byte)(1) != 0;
				case 0:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00fd:
					num = 6;
					break;
					IL_011e:
					num = 3;
					break;
				}
			}
		}

		private unsafe static void SyncLineup(BattleBackupResComponent self)
		{
			int num = 5;
			int num3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			ref BattleWorldTeam reference = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (num4));
					if (BattleBackupResComponentSystem.ContainsWaiting((BattleBackupResComponent)(self), (num3)))
					{
						num = 4;
						break;
					}
					goto IL_019a;
				case 6:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_01a6;
				case 0:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0066;
				case 1:
					num = ((num2 >= ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount) ? 9 : 8);
					break;
				case 11:
				{
					Scene scene = ((Entity)(self)).DomainScene();
					TraceRt.ViewEnter((ExprUtility.Multiply((-1868378017), (955741252))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 7;
					break;
				}
				default:
					if (self.WaitingLogicIds.Count != 0)
					{
						num = 11;
						break;
					}
					return;
				case 8:
					reference = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2));
					num4 = 0;
					goto IL_0066;
				case 3:
					num = ((num4 < reference.MemberCount) ? 2 : 6);
					break;
				case 4:
					BattleBackupResComponentSystem.RequestFor((BattleBackupResComponent)(self), (UnitView)(UnitViewRegistry.ViewOf((num3))));
					goto IL_019a;
				case 7:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).Sequence == self.SeenSequence)
					{
						return;
					}
					num = 10;
					break;
				case 10:
					self.SeenSequence = ((BattleWorldSnapshot)(battleWorldSnapshot)).Sequence;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a6;
				case 9:
					{
						BattleBackupResComponentSystem.SpawnShown((BattleBackupResComponent)(self));
						return;
					}
					IL_019a:
					num = 0;
					break;
					IL_0066:
					num = 3;
					break;
					IL_01a6:
					num = 1;
					break;
				}
			}
		}

		private static void RequestFor(BattleBackupResComponent self, UnitView view)
		{
			if (self == null || view == null)
			{
				return;
			}
						goto __obf_state_54_default;
			__obf_state_54_2:
				if (BattleCharacterLoadsSystem.Find((((UnitView)(view)).ConfigId)) == null)
				{
					goto __obf_state_54_1;
				}
				return;
			__obf_state_54_default:
				if (!((Entity)(view)).IsDisposed)
				{
					goto __obf_state_54_2;
				}
				return;
			__obf_state_54_1:
				BattleBackupResComponentSystem.RequestLoad((BattleBackupResComponent)(self), (BattleBackupResComponentSystem.RootConfigId((UnitView)(view))));
				return;


		}

		private static int RootConfigId(UnitView view)
		{
			int num2 = default;
			UnitView unitView = default;
			UnitView unitView3 = default;
			UnitView unitView2 = default;
						goto __obf_state_55_default;
			__obf_state_55_default:
				if (((UnitView)(view)).RootLogicId != 0)
				{
					goto __obf_state_55_11;
				}
				goto IL_005f;
			__obf_state_55_6:
				if (num2 >= 8)
				{
					goto IL_014f;
				}
				goto __obf_state_55_10;
			__obf_state_55_3:
				unitView = view;
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0068;
			__obf_state_55_11:
				if (((UnitView)(view)).RootLogicId != ((UnitView)(view)).LogicId)
				{
					goto __obf_state_55_1;
				}
				goto IL_005f;
			__obf_state_55_4:
				return ((UnitView)(unitView3)).ConfigId;
			__obf_state_55_7:
				unitView = unitView2;
				num2 += 1;
				goto IL_0068;
			__obf_state_55_9:
				if (!((Entity)(unitView3)).IsDisposed)
				{
					goto __obf_state_55_4;
				}
				goto IL_005f;
			__obf_state_55_10:
				unitView2 = UnitViewRegistry.ViewOf((((UnitView)(unitView)).ParentLogicId));
				if (unitView2 != null)
				{
					goto __obf_state_55_0;
				}
				goto IL_014f;
			__obf_state_55_8:
				if (unitView2 != unitView)
				{
					goto __obf_state_55_7;
				}
				goto IL_014f;
			__obf_state_55_1:
				unitView3 = UnitViewRegistry.ViewOf((((UnitView)(view)).RootLogicId));
				if (unitView3 != null)
				{
					goto __obf_state_55_9;
				}
				goto IL_005f;
			__obf_state_55_0:
				if (!((Entity)(unitView2)).IsDisposed)
				{
					goto __obf_state_55_8;
				}
				goto IL_014f;
			__obf_state_55_2:
				{
					return ((UnitView)(unitView)).ConfigId;
				}
			IL_0068:
				goto __obf_state_55_6;
			IL_014f:
				goto __obf_state_55_2;
			IL_005f:
				goto __obf_state_55_3;


		}

		private static BattleCharacterLoad LoadOf(UnitView view)
		{
			if (view == null)
			{
				return null;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					BattleCharacterLoad battleCharacterLoad = BattleCharacterLoadsSystem.Find((((UnitView)(view)).ConfigId));
					if (battleCharacterLoad != null)
					{
						return battleCharacterLoad;
					}
					break;
				}
				case 1:
					return BattleCharacterLoadsSystem.Find((BattleBackupResComponentSystem.RootConfigId((UnitView)(view))));
				}
				num = 1;
			}
		}

		private static void RequestLoad(BattleBackupResComponent self, int characterId)
		{
			if (self == null)
			{
				return;
			}
			int num = 3;
			object obj8 = default;
			int num22 = default;
			BattleCharacterLoad battleCharacterLoad = default;
			Scene scene = default;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			EBattleResStage eBattleResStage = default;
			int num4 = default;
			int num6 = default;
			int num8 = default;
			int num10 = default;
			BattleResContext battleResContext2 = default;
			BattleResSink battleResSink2 = default;
			PreBattleViewComponent preBattleViewComponent = default;
			object obj6 = default;
			int num18 = default;
			List<int> processIds = default;
			int num17 = default;
			int num12 = default;
			int num13 = default;
			int num14 = default;
			int num15 = default;
			BattleResContext battleResContext3 = default;
			BattleResSink battleResSink3 = default;
			object obj5 = default;
			object obj = default;
			int num2 = default;
			object obj2 = default;
			while (true)
			{
				object obj7;
				int num19;
				string text;
				int num3;
				int num5;
				int num7;
				int num9;
				BattleResContext battleResContext;
				BattleResSink battleResSink;
				object obj3;
				object obj4;
				int num11;
				switch (num)
				{
				case 6:
					obj7 = obj8;
					num19 = num22;
					text = "，战前包";
					goto IL_0435;
				case 5:
				{
					battleCharacterLoad.StartMs = BattleBackupResComponentSystem.NowMs();
					battleCharacterLoad.Sink = new BattleResSink();
					scene = ((Entity)(self)).DomainScene();
					Scene scene2 = scene;
					TraceRt.ViewEnter((ExprUtility.Add((20079272), (110360711))));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene2));
					TraceRt.ViewExit();
					battleWorldSnapshot2 = battleWorldSnapshot;
					num = ((battleWorldSnapshot2 == null) ? 2 : 17);
					break;
				}
				case 8:
					if ((int)eBattleResStage != (1))
					{
						num22 = characterId;
						obj8 = "[BackupRes] 加载角色 {0}{1}";
						num = 13;
					}
					else
					{
						num22 = characterId;
						obj8 = "[BackupRes] 加载角色 {0}{1}";
						num = 6;
					}
					break;
				case 18:
					battleCharacterLoad = BattleCharacterLoadsSystem.Ensure((characterId), (((byte)(0))) != 0);
					if (battleCharacterLoad != null)
					{
						num = 5;
						break;
					}
					return;
				default:
					if (((Entity)(self)).IsDisposed)
					{
						return;
					}
					num = 0;
					break;
				case 20:
					num3 = num4;
					num5 = num6;
					num7 = num8;
					num9 = num10;
					battleResContext = battleResContext2;
					battleResSink = battleResSink2;
					obj3 = null;
					goto IL_03fb;
				case 10:
					obj4 = ((Entity)(scene)).GetComponent<PreBattleViewComponent>();
					goto IL_03bd;
				case 17:
					num11 = (((BattleWorldSnapshot)(battleWorldSnapshot2)).InPreBattle ? 1 : 0);
					goto IL_03af;
				case 16:
					((HashSet<int>)(BattleCharacterLoads.CombatDataWaiting)).Remove((characterId));
					goto IL_01ad;
				case 13:
					obj7 = obj8;
					num19 = num22;
					text = "";
					goto IL_0435;
				case 9:
				{
					preBattleViewComponent = (PreBattleViewComponent)obj6;
					int num20 = 1;
					EBattleResStage eBattleResStage2 = eBattleResStage;
					int num21 = 1;
					BattleResContext context = BattleCharacterLoads.Context;
					BattleResSink sink = battleCharacterLoad.Sink;
					if (preBattleViewComponent == null)
					{
						battleResSink2 = sink;
						battleResContext2 = context;
						num10 = num21;
						num8 = (int)eBattleResStage2;
						num6 = num20;
						num4 = characterId;
						num = 20;
					}
					else
					{
						battleResSink2 = sink;
						battleResContext2 = context;
						num10 = num21;
						num8 = (int)eBattleResStage2;
						num6 = num20;
						num4 = characterId;
						num = 1;
					}
					break;
				}
				case 7:
					num = ((num18 < processIds.Count) ? 22 : 8);
					break;
				case 19:
					if (!BattleTurnResComponentSystem.ExpectLead((Scene)(scene)))
					{
						goto IL_022e;
					}
					num = 10;
					break;
				case 14:
					((HashSet<int>)(BattleCharacterLoads.CombatDataWaiting)).Add((characterId));
					goto IL_01ad;
				case 0:
					if (characterId <= 0)
					{
						return;
					}
					num = 15;
					break;
				case 12:
					processIds = battleCharacterLoad.Sink.ProcessIds;
					num18 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0358;
				case 22:
					BattleCharacterLoadsSystem.Link((processIds[num18]), (BattleCharacterLoad)(battleCharacterLoad));
					num18 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0358;
				case 21:
				{
					int num16 = num17;
					eBattleResStage = BattleCharacterLoadsSystem.BackupCollectStage((((byte)num16)) != 0);
					if (num16 != 0)
					{
						num = 19;
						break;
					}
					goto IL_022e;
				}
				case 11:
					BattleCharacterResCollector.Collect((num12), (num13), (EBattleResStage)(((byte)num14)), (((byte)num15)) != 0, (BattleResContext)(battleResContext3), (BattleResSink)(battleResSink3), (PreBattlePresentationAssets)(obj5));
					battleCharacterLoad.NeedCombatRes = (int)eBattleResStage == (1);
					num = ((!battleCharacterLoad.NeedCombatRes) ? 16 : 14);
					break;
				case 15:
					if (BattleCharacterLoadsSystem.Find((characterId)) == null)
					{
						num = 18;
						break;
					}
					return;
				case 2:
					num11 = 0;
					goto IL_03af;
				case 1:
					num3 = num4;
					num5 = num6;
					num7 = num8;
					num9 = num10;
					battleResContext = battleResContext2;
					battleResSink = battleResSink2;
					obj3 = ((PreBattleViewComponent)(preBattleViewComponent)).PresentationAssets;
					goto IL_03fb;
				case 4:
					{
						Log.Info((string)(ZString.Format((string)(obj), (num2), (string)(obj2))));
						BattleCharacterResViewLoader.Schedule((ALoader)(battleCharacterLoad.Loader), (BattleResSink)(battleCharacterLoad.Sink));
						self.Started = (byte)(1) != 0;
						self.Ready = (byte)(0) != 0;
						self.Loading += ExprUtility.Xor((-2097817526), (-2097817525));
						((ETTask)(BattleBackupResComponentSystem.LoadAsync((BattleBackupResComponent)(self), (BattleCharacterLoad)(battleCharacterLoad), (BattleCharacterLoads.Generation), (PreBattleViewComponent)(preBattleViewComponent)))).Coroutine();
						return;
					}
					IL_03bd:
					obj6 = obj4;
					num = 9;
					break;
					IL_03fb:
					obj5 = obj3;
					battleResSink3 = battleResSink;
					battleResContext3 = battleResContext;
					num15 = num9;
					num14 = num7;
					num13 = num5;
					num12 = num3;
					num = 11;
					break;
					IL_0358:
					num = 7;
					break;
					IL_022e:
					obj4 = null;
					goto IL_03bd;
					IL_0435:
					obj2 = text;
					num2 = num19;
					obj = obj7;
					num = 4;
					break;
					IL_01ad:
					num = 12;
					break;
					IL_03af:
					num17 = num11;
					num = 21;
					break;
				}
			}
		}

		private static void StartCombatRes(BattleBackupResComponent self, BattleCharacterLoad load)
		{
			if (self == null || load == null)
			{
				return;
			}
			int num = 8;
			BattleResSink battleResSink = default;
			List<int> processIds = default;
			int num3 = default;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 7:
					load.NeedCombatRes = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (!load.FromStart)
					{
						num = 4;
						break;
					}
					num5 = load.Count;
					goto IL_01ec;
				case 4:
				{
					Scene scene = ((Entity)(self)).DomainScene();
					TraceRt.ViewEnter((294635334));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					num5 = BattleBackupResComponentSystem.FieldCount((BattleWorldSnapshot)(battleWorldSnapshot), (load.CharacterId));
					goto IL_01ec;
				}
				default:
					if (!load.NeedCombatRes)
					{
						return;
					}
					num = 7;
					break;
				case 1:
					battleResSink = (load.CombatSink = new BattleResSink());
					BattleCharacterResCollector.Collect((load.CharacterId), (ExprUtility.Xor((-2097817526), (-2097817525))), (EBattleResStage)(((byte)2)), (((byte)(1))) != 0, (BattleResContext)(BattleCharacterLoads.Context), (BattleResSink)(battleResSink), (PreBattlePresentationAssets)(null));
					processIds = battleResSink.ProcessIds;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01ac;
				case 6:
					BattleCharacterLoadsSystem.Link((processIds[num3]), (BattleCharacterLoad)(load));
					num3 += 1;
					goto IL_01ac;
				case 0:
					num2 = num4;
					if (num2 < (1))
					{
						num = 3;
						break;
					}
					goto IL_013f;
				case 2:
					num = ((num3 < processIds.Count) ? 6 : 5);
					break;
				case 3:
					num2 = 1;
					goto IL_013f;
				case 5:
					{
						BattleCharacterResViewLoader.Schedule((ALoader)(load.Loader), (BattleResSink)(battleResSink));
						Log.Info((string)(ZString.Format((string)("[BackupRes] 角色 {0} 补局内包，{1} 份"), (load.CharacterId), (num2))));
						BattleCharacterResViewLoader.BuildCombat((BattleBackupResComponent)(self), (BattleCharacterLoad)(load), (BattleResSink)(battleResSink), (num2));
						return;
					}
					IL_01ec:
					num4 = num5;
					num = 0;
					break;
					IL_013f:
					num = 1;
					break;
					IL_01ac:
					num = 2;
					break;
				}
			}
		}

		private static void ScanCombatRes(BattleBackupResComponent self)
		{
			int num = 7;
			BattleCharacterLoad battleCharacterLoad = default;
			int num2 = default;
			List<BattleCharacterLoad> loads = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (battleCharacterLoad.Ready && BattleCharacterLoads.BackgroundCombatRes)
					{
						goto IL_0036;
					}
					goto IL_011d;
				case 0:
					num2 += 1;
					goto IL_00d4;
				case 8:
					if (battleCharacterLoad.NeedCombatRes)
					{
						num = 9;
						break;
					}
					goto IL_011d;
				default:
					loads = BattleCharacterLoads.Loads;
					num2 = 0;
					goto IL_00d4;
				case 6:
					BattleBackupResComponentSystem.StartCombatRes((BattleBackupResComponent)(self), (BattleCharacterLoad)(battleCharacterLoad));
					goto IL_011d;
				case 5:
					if (battleCharacterLoad.PostMs >= 0)
					{
						goto IL_0036;
					}
					goto IL_011d;
				case 9:
					if (!battleCharacterLoad.Installing)
					{
						num = 1;
						break;
					}
					goto IL_011d;
				case 4:
					if (num2 < loads.Count)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					battleCharacterLoad = loads[num2];
					if (battleCharacterLoad != null)
					{
						num = 8;
						break;
					}
					goto IL_011d;
				case 1:
					{
						num = (battleCharacterLoad.FromStart ? 2 : 5);
						break;
					}
					IL_0036:
					num = 6;
					break;
					IL_00d4:
					num = 4;
					break;
					IL_011d:
					num = 0;
					break;
				}
			}
		}

		public static void OnLogicDataPosted(BattleBackupResComponent self, int characterId)
		{
			if (self == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((Entity)(self)).IsDisposed)
					{
						return;
					}
					break;
				case 0:
					((HashSet<int>)(self.PostingCharacters)).Remove((characterId));
					BattleBackupResComponentSystem.ScanCombatRes((BattleBackupResComponent)(self));
					BattleLineupGate.OnDataPosted((BattleBackupResComponent)(self));
					return;
				}
				num = 0;
			}
		}

		public static bool EnsureLogicData(BattleBackupResComponent self, int characterId, int newUnits)
		{
			int num = 0;
			BattleCharacterLoad battleCharacterLoad = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (battleCharacterLoad.Installing)
					{
						goto IL_00fb;
					}
					num = 3;
					break;
				case 6:
					return (byte)(0) != 0;
				case 7:
					if (battleCharacterLoad.Ready)
					{
						num = 5;
						break;
					}
					goto IL_00fb;
				default:
				{
					BattleCharacterLoads.LogicCopies.TryGetValue(characterId, out var value);
					self.CreatedUnits.TryGetValue(characterId, out var value2);
					num = ((value - value2 >= newUnits) ? 9 : 2);
					break;
				}
				case 2:
					num = (((HashSet<int>)(self.PostingCharacters)).Contains((characterId)) ? 4 : 1);
					break;
				case 1:
					battleCharacterLoad = BattleCharacterLoadsSystem.Find((characterId));
					num = ((battleCharacterLoad == null) ? 8 : 7);
					break;
				case 8:
					BattleBackupResComponentSystem.RequestLoad((BattleBackupResComponent)(self), (characterId));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 3:
					{
						((HashSet<int>)(self.PostingCharacters)).Add((characterId));
						BattleCharacterResViewLoader.BuildAndPost((BattleBackupResComponent)(self), (BattleCharacterLoad)(battleCharacterLoad), (newUnits));
						return (byte)(0) != 0;
					}
					IL_00fb:
					num = 6;
					break;
				}
			}
		}

		public static bool EnsureCombatData(BattleBackupResComponent self, int characterId)
		{
			int num = 4;
			int num2 = default;
			BattleCharacterLoad battleCharacterLoad = default;
			while (true)
			{
				switch (num)
				{
				case 8:
				{
					Scene scene = ((Entity)(self)).DomainScene();
					TraceRt.ViewEnter((315452715));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					num2 = BattleBackupResComponentSystem.FieldCount((BattleWorldSnapshot)(battleWorldSnapshot), (characterId));
					num = ((battleCharacterLoad.CombatCopies >= num2) ? 9 : 6);
					break;
				}
				default:
					num = (((HashSet<int>)(BattleCharacterLoads.CombatDataWaiting)).Contains((characterId)) ? 0 : 5);
					break;
				case 6:
					Log.Info((string)(ZString.Format((string)("[BackupRes] 角色 {0} 局内包 {1} 份不够场上 {2} 个，重新解析"), (characterId), (battleCharacterLoad.CombatCopies), (num2))));
					BattleCharacterResViewLoader.BuildCombat((BattleBackupResComponent)(self), (BattleCharacterLoad)(battleCharacterLoad), (BattleResSink)(battleCharacterLoad.CombatSink), (num2));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((battleCharacterLoad.CombatInstall == null) ? 2 : 8);
					break;
				case 5:
					return (byte)(1) != 0;
				case 3:
					if (battleCharacterLoad.CombatSink == null)
					{
						goto IL_0150;
					}
					num = 1;
					break;
				case 0:
					battleCharacterLoad = BattleCharacterLoadsSystem.Find((characterId));
					if (battleCharacterLoad != null)
					{
						num = 3;
						break;
					}
					goto IL_0150;
				case 7:
					BattleBackupResComponentSystem.ScanCombatRes((BattleBackupResComponent)(self));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 9:
					{
						BattleCharacterResViewLoader.PostCombat((BattleBackupResComponent)(self), (BattleCharacterLoad)(battleCharacterLoad));
						return (byte)(1) != 0;
					}
					IL_0150:
					num = 7;
					break;
				}
			}
		}

		public static void CountCreatedUnits(BattleBackupResComponent self, BattleWorldSnapshot snapshot)
		{
			int num = 7;
			ref BattleWorldUnit reference = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					self.CreatedUnits.TryGetValue(reference.ConfigId, out var value);
					self.CreatedUnits[reference.ConfigId] = value + (1);
					goto IL_0083;
				}
				case 2:
					num2 = 0;
					goto IL_008e;
				case 3:
					if (num2 >= ((BattleWorldSnapshot)(snapshot)).UnitCount)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					reference = ref result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num2));
					if (reference.Type == (EEntityType)(1))
					{
						num = 0;
						continue;
					}
					goto IL_0083;
				case 6:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_008e;
				case 5:
					self.SeenGeneration = BattleCharacterLoads.Generation;
					((HashSet<int>)(self.SeenUnitIds)).Clear();
					self.CreatedUnits.Clear();
					((HashSet<int>)(self.PostingCharacters)).Clear();
					break;
				default:
					if (self.SeenGeneration != BattleCharacterLoads.Generation)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					{
						if (((HashSet<int>)(self.SeenUnitIds)).Add((reference.LogicId)))
						{
							num = 4;
							continue;
						}
						goto IL_0083;
					}
					IL_008e:
					num = 3;
					continue;
					IL_0083:
					num = 6;
					continue;
				}
				num = 2;
			}
		}

		private static int FieldCount(BattleWorldSnapshot snapshot, int characterId)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_56_default;
			__obf_state_56_3:
				if (result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num2)).ConfigId == characterId)
				{
					goto __obf_state_56_4;
				}
				goto IL_007a;
			__obf_state_56_4:
				num3 += 1;
				goto IL_007a;
			__obf_state_56_2:
				if (num3 >= (1))
				{
					return num3;
				}
				goto __obf_state_56_6;
			__obf_state_56_1:
				if (num2 < ((BattleWorldSnapshot)(snapshot)).UnitCount)
				{
					goto __obf_state_56_3;
				}
				goto IL_002a;
			__obf_state_56_default:
				num3 = ExprUtility.Multiply((-1691519837), (0));
				num2 = 0;
				goto IL_00cb;
			__obf_state_56_0:
				num2 += 1;
				goto IL_00cb;
			__obf_state_56_6:
				{
					return ExprUtility.Xor((-2097817526), (-2097817525));
				}
			IL_00cb:
				if (snapshot != null)
				{
					goto __obf_state_56_1;
				}
				goto IL_002a;
			IL_007a:
				goto __obf_state_56_0;
			IL_002a:
				goto __obf_state_56_2;


		}

		[AsyncStateMachine(typeof(<LoadAsync>d__35))]
		private unsafe static ETTask LoadAsync(BattleBackupResComponent self, BattleCharacterLoad load, int generation, PreBattleViewComponent preBattle)
		{
			<LoadAsync>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.load = load;
			obj.generation = generation;
			obj.preBattle = preBattle;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleBackupResComponentSystem.<LoadAsync>d__35*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool Alive(BattleBackupResComponent self, BattleCharacterLoad load, int generation)
		{
			int num;
			if (self != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (generation == BattleCharacterLoads.Generation)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					return BattleCharacterLoadsSystem.IsLoaderActive((BattleCharacterLoad)(load));
				default:
					if (!((Entity)(self)).IsDisposed)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					return (byte)(0) != 0;
				}
				break;
			}
			goto IL_0028;
		}

		private unsafe static void SpawnLineup(BattleBackupResComponent self)
		{
			int num = 5;
			int num4 = default;
			UnitView unitView = default;
			int num3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			ref BattleWorldTeam reference = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01d7;
				case 6:
					if (BattleBackupResComponentSystem.TrySpawn((BattleBackupResComponent)(self), (UnitView)(unitView)))
					{
						num = 1;
						continue;
					}
					goto IL_017d;
				case 0:
					if (!((Entity)(unitView)).IsDisposed)
					{
						num = 6;
						continue;
					}
					goto IL_017d;
				case 10:
					if (num3 >= ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount)
					{
						return;
					}
					num = 7;
					continue;
				case 4:
					num3 = 0;
					goto IL_00ff;
				case 7:
					reference = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num3));
					num4 = 0;
					goto IL_01d7;
				case 1:
					self.WaitingLogicIds.Remove(num2);
					goto IL_017d;
				case 8:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (num4));
					if (BattleBackupResComponentSystem.ContainsWaiting((BattleBackupResComponent)(self), (num2)))
					{
						num = 3;
						continue;
					}
					goto IL_017d;
				case 11:
					num = ((num4 < reference.MemberCount) ? 8 : 9);
					continue;
				case 9:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ff;
				case 3:
					{
						unitView = UnitViewRegistry.ViewOf((num2));
						if (unitView != null)
						{
							num = 0;
							continue;
						}
						goto IL_017d;
					}
					IL_017d:
					num = 2;
					continue;
					IL_00ff:
					num = 10;
					continue;
					IL_01d7:
					num = 11;
					continue;
				}
				Scene scene = ((Entity)(self)).DomainScene();
				TraceRt.ViewEnter((411169048));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				if (battleWorldSnapshot == null)
				{
					return;
				}
				num = 4;
			}
		}

		private static void SpawnOne(BattleBackupResComponent self)
		{
			int num = 1;
			List<int> waitingLogicIds = default;
			int num2 = default;
			UnitView unitView = default;
			while (true)
			{
				switch (num)
				{
				default:
					waitingLogicIds = self.WaitingLogicIds;
					num2 = waitingLogicIds.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0032;
				case 5:
					waitingLogicIds.RemoveAt(num2);
					return;
				case 7:
					num2 -= 1;
					goto IL_0032;
				case 6:
					unitView = UnitViewRegistry.ViewOf((waitingLogicIds[num2]));
					if (unitView != null)
					{
						num = 4;
						break;
					}
					goto IL_004a;
				case 2:
					waitingLogicIds.RemoveAt(num2);
					goto IL_0102;
				case 4:
					if (((Entity)(unitView)).IsDisposed)
					{
						goto IL_004a;
					}
					num = 8;
					break;
				case 3:
					num = ((num2 >= 0) ? 6 : 0);
					break;
				case 8:
					if (BattleBackupResComponentSystem.TrySpawn((BattleBackupResComponent)(self), (UnitView)(unitView)))
					{
						num = 5;
						break;
					}
					goto IL_0102;
				case 0:
					{
						self.SpawnDirty = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						return;
					}
					IL_004a:
					num = 2;
					break;
					IL_0102:
					num = 7;
					break;
					IL_0032:
					num = 3;
					break;
				}
			}
		}

		private static void SpawnShown(BattleBackupResComponent self)
		{
			int num = 1;
			List<int> waitingLogicIds = default;
			int num2 = default;
			UnitView unitView = default;
			while (true)
			{
				switch (num)
				{
				default:
					waitingLogicIds = self.WaitingLogicIds;
					num2 = waitingLogicIds.Count - (1);
					goto IL_009c;
				case 4:
					waitingLogicIds.RemoveAt(num2);
					goto IL_005b;
				case 7:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_009c;
				case 0:
					if (num2 >= 0)
					{
						num = 6;
						continue;
					}
					return;
				case 2:
					if (BattleBackupResComponentSystem.TrySpawn((BattleBackupResComponent)(self), (UnitView)(unitView)))
					{
						num = 5;
						continue;
					}
					goto IL_005b;
				case 3:
					if (!((Entity)(unitView)).IsDisposed)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					waitingLogicIds.RemoveAt(num2);
					goto IL_005b;
				case 6:
					{
						unitView = UnitViewRegistry.ViewOf((waitingLogicIds[num2]));
						if (unitView != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_005b:
					num = 7;
					continue;
					IL_009c:
					num = 0;
					continue;
				}
				num = 4;
			}
		}

		private static bool TrySpawn(BattleBackupResComponent self, UnitView view)
		{
			int num = 14;
			GameObjectComponent gameObjectComponent = default;
			BattleCharacterLoad battleCharacterLoad = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 7:
					if ((UnityEngine.Object)(((GameObjectComponent)(gameObjectComponent)).GameObject) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0059;
				case 5:
					if (!battleCharacterLoad.Ready)
					{
						goto IL_0134;
					}
					num = 2;
					break;
				default:
					if (((UnitView)(view)).LogicId != SpawnOverrideId)
					{
						num = 13;
						break;
					}
					goto IL_00c1;
				case 3:
					battleCharacterLoad = BattleBackupResComponentSystem.LoadOf((UnitView)(view));
					if (battleCharacterLoad != null)
					{
						num = 5;
						break;
					}
					goto IL_0134;
				case 2:
					num = (((UnitView)(view)).CreatingGameObject ? 0 : 12);
					break;
				case 1:
					((ETTask)(((UnitView)(view)).CreateGameObjectAsync())).Coroutine();
					if (((UnitView)(view)).CreatingGameObject)
					{
						num = 6;
					}
					else
					{
						num = ((gameObjectComponent == null) ? 9 : 4);
					}
					break;
				case 13:
					if (BattleBackupResComponentSystem.IsDeferredUnit((UnitView)(view)))
					{
						num = 15;
						break;
					}
					goto IL_00c1;
				case 0:
					return (byte)(1) != 0;
				case 11:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return (UnityEngine.Object)(((GameObjectComponent)(gameObjectComponent)).GameObject) != (UnityEngine.Object)(null);
				case 9:
					return (byte)(0) != 0;
				case 15:
					if (!BattleBackupResComponentSystem.ShownByLineup((UnitView)(view)))
					{
						num = 8;
						break;
					}
					goto IL_00c1;
				case 12:
					gameObjectComponent = ((Entity)(view)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent != null)
					{
						num = 7;
						break;
					}
					goto IL_0059;
				case 6:
					{
						return (byte)(1) != 0;
					}
					IL_0059:
					num = 1;
					break;
					IL_0134:
					num = 10;
					break;
					IL_00c1:
					num = 3;
					break;
				}
			}
		}

		private unsafe static bool LineupPending(BattleBackupResComponent self)
		{
			int num = 13;
			int num3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleCharacterLoad battleCharacterLoad = default;
			int num4 = default;
			ref BattleWorldTeam reference = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 = 0;
					goto IL_0115;
				default:
					num = ((self.WaitingLogicIds.Count != 0) ? 10 : 6);
					break;
				case 10:
				{
					Scene scene = ((Entity)(self)).DomainScene();
					TraceRt.ViewEnter((ExprUtility.Multiply((396653021), (-1085697537))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					num = ((battleWorldSnapshot == null) ? 14 : 2);
					break;
				}
				case 6:
					return (byte)(0) != 0;
				case 4:
					if (!battleCharacterLoad.Ready)
					{
						num = 5;
						break;
					}
					goto IL_0145;
				case 3:
					num3 += 1;
					goto IL_0115;
				case 5:
					return (byte)(1) != 0;
				case 9:
					num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (num2));
					if (BattleBackupResComponentSystem.ContainsWaiting((BattleBackupResComponent)(self), (num4)))
					{
						num = 1;
						break;
					}
					goto IL_0145;
				case 7:
					num = ((num3 < ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount) ? 11 : 8);
					break;
				case 1:
					battleCharacterLoad = BattleBackupResComponentSystem.LoadOf((UnitView)(UnitViewRegistry.ViewOf((num4))));
					if (battleCharacterLoad != null)
					{
						num = 4;
						break;
					}
					goto IL_0145;
				case 11:
					reference = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num3));
					num2 = 0;
					goto IL_017d;
				case 14:
					return (byte)(0) != 0;
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_017d;
				case 12:
					num = ((num2 < reference.MemberCount) ? 9 : 3);
					break;
				case 8:
					{
						return (byte)(0) != 0;
					}
					IL_0145:
					num = 0;
					break;
					IL_017d:
					num = 12;
					break;
					IL_0115:
					num = 7;
					break;
				}
			}
		}

		private static void CompleteHold(BattleBackupResComponent self)
		{
			int num = 2;
			IDisposable disposable3 = default;
			float num2 = default;
			IDisposable disposable = default;
			while (true)
			{
				IDisposable disposable2;
				switch (num)
				{
				case 5:
					disposable2 = disposable3;
					self.Warned = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					BattleBackupResComponentSystem.Warn((BattleBackupResComponent)(self), (num2));
					goto IL_00bd;
				case 4:
				{
					IDisposable disposable4 = disposable3;
					if (disposable4 == null)
					{
						disposable = disposable4;
						num = 1;
					}
					else
					{
						disposable = disposable4;
						num = 3;
					}
					break;
				}
				default:
					num2 = Time.realtimeSinceStartup - self.WaitStart;
					self.ResumeWhenReady = (byte)(0) != 0;
					disposable2 = self.LineupHold;
					self.LineupHold = null;
					if (!self.Warned)
					{
						disposable3 = disposable2;
						num = 0;
						break;
					}
					goto IL_00bd;
				case 0:
					disposable2 = disposable3;
					if (num2 > -875652431)
					{
						disposable3 = disposable2;
						num = 5;
						break;
					}
					goto IL_00bd;
				case 1:
					return;
				case 3:
					{
						disposable.Dispose();
						return;
					}
					IL_00bd:
					disposable3 = disposable2;
					num = 4;
					break;
				}
			}
		}

		private unsafe static void Warn(BattleBackupResComponent self, float elapsedSeconds)
		{
			switch (0)
			{
			default:
			{
				int num = (int)(elapsedSeconds * 474423589);
				Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
				try
				{
					int num3 = default;
					List<BattleCharacterLoad> loads = default;
					int num4 = default;
										goto __obf_state_57_default;
					__obf_state_57_4:
						if (num3 < loads.Count)
						{
							goto __obf_state_57_7;
						}
						if (num4 == 0)
						{
							goto __obf_state_57_2;
						}
						goto IL_00ef;
					__obf_state_57_8:
						if (num4 > ExprUtility.Multiply((-1691519837), (0)))
						{
							goto __obf_state_57_1;
						}
						goto IL_01b1;
					__obf_state_57_1:
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(44))));
						goto IL_01b1;
					__obf_state_57_7:
						if (loads[num3] != null)
						{
							goto __obf_state_57_0;
						}
						goto IL_00c8;
					__obf_state_57_0:
						if (!loads[num3].FromStart)
						{
							goto __obf_state_57_8;
						}
						goto IL_00c8;
					__obf_state_57_9:
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((loads[num3].CharacterId));
						num4 = ExprUtility.Add((num4), (1));
						goto IL_00c8;
					__obf_state_57_default:
						loads = BattleCharacterLoads.Loads;
						num4 = 0;
						num3 = 0;
						goto IL_010f;
					__obf_state_57_2:
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(45))));
						goto IL_00ef;
					__obf_state_57_3:
						num3 += 1;
						goto IL_010f;
					__obf_state_57_6:
						{
							Log.Warning((string)(ZString.Format((string)("[BackupRes] 替补表现资源超过 3 秒，角色 {0}，等了 {1} 毫秒"), (string)(utf16ValueStringBuilder.ToString()), (num))));
							return;
						}
					IL_010f:
						goto __obf_state_57_4;
					IL_01b1:
						goto __obf_state_57_9;
					IL_00c8:
						goto __obf_state_57_3;
					IL_00ef:
						goto __obf_state_57_6;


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
			}
		}

		private static void TickSnapshot(BattleBackupResComponent self)
		{
			if (self == null)
			{
				return;
			}
			BattleWorldSnapshot battleWorldSnapshot = default;
						goto __obf_state_58_default;
			__obf_state_58_0:
				if (((BattleWorldSnapshot)(battleWorldSnapshot)).Sequence == self.SeenLogicSequence)
				{
					return;
				}
				goto __obf_state_58_2;
			__obf_state_58_3:
				{
					Scene scene = ((Entity)(self)).DomainScene();
					TraceRt.ViewEnter((23601947));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					goto __obf_state_58_0;
				}
			__obf_state_58_default:
				if (((Entity)(self)).IsDisposed)
				{
					return;
				}
				goto __obf_state_58_3;
			__obf_state_58_2:
				self.SeenLogicSequence = ((BattleWorldSnapshot)(battleWorldSnapshot)).Sequence;
				BattleBackupResComponentSystem.CountCreatedUnits((BattleBackupResComponent)(self), (BattleWorldSnapshot)(battleWorldSnapshot));
				BattleBackupResComponentSystem.TrackRealStart((BattleBackupResComponent)(self), (BattleWorldSnapshot)(battleWorldSnapshot));
				BattleBackupResComponentSystem.ScanCombatRes((BattleBackupResComponent)(self));
				BattleLineupGate.OnDataPosted((BattleBackupResComponent)(self));
				return;


		}

		private static void TrackRealStart(BattleBackupResComponent self, BattleWorldSnapshot snapshot)
		{
			int num = 2;
			PreBattleViewComponent preBattleViewComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					BattleBackupResComponentSystem.ReleaseOpening((BattleBackupResComponent)(self));
					return;
				case 5:
					if (((BattleWorldSnapshot)(snapshot)).BattleEnd)
					{
						goto IL_00af;
					}
					return;
				case 1:
					self.SeenRealStart = (byte)(0) != 0;
					BattleBackupResComponentSystem.ReleaseOpening((BattleBackupResComponent)(self));
					return;
				default:
					num = (((BattleWorldSnapshot)(snapshot)).RealStartBattle ? 3 : 1);
					break;
				case 0:
					if (((BattleWorldSnapshot)(snapshot)).CurTurn == 0)
					{
						num = 8;
						break;
					}
					goto IL_00af;
				case 6:
					BattleBackupResComponentSystem.ReleaseOffField((BattleBackupResComponent)(self), (BattleWorldSnapshot)(snapshot));
					goto IL_0131;
				case 7:
					self.OpeningLeaseId = ((PreBattleViewComponent)(preBattleViewComponent)).PresentationLeaseId;
					goto IL_007b;
				case 3:
					if (!self.SeenRealStart)
					{
						num = 9;
						break;
					}
					goto IL_0131;
				case 8:
					if (!((BattleWorldSnapshot)(snapshot)).SkipOpening)
					{
						num = 5;
						break;
					}
					goto IL_00af;
				case 9:
					{
						self.SeenRealStart = (byte)(1) != 0;
						Scene scene = ((Entity)(self)).DomainScene();
						preBattleViewComponent = ((Entity)(scene)).GetComponent<PreBattleViewComponent>();
						((PreBattleViewComponent)(preBattleViewComponent)).ExitPreBattleStage();
						if (BattleTurnResComponentSystem.ExpectLead((Scene)(scene)))
						{
							num = 7;
							break;
						}
						goto IL_007b;
					}
					IL_00af:
					num = 4;
					break;
					IL_007b:
					if (BattleCharacterLoads.Split)
					{
						num = 6;
						break;
					}
					goto IL_0131;
					IL_0131:
					num = 0;
					break;
				}
			}
		}

		private static void ReleaseOpening(BattleBackupResComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.OpeningLeaseId == 0L)
					{
						return;
					}
					break;
				case 0:
					((PreBattleViewComponent)(((Entity)(((Entity)(self)).DomainScene())).GetComponent<PreBattleViewComponent>())).ReleaseOpeningAssets((self.OpeningLeaseId));
					self.OpeningLeaseId = ExprUtility.Multiply((-1691519837), (0));
					return;
				}
				num = 0;
			}
		}

		private unsafe static void ReleaseOffField(BattleBackupResComponent self, BattleWorldSnapshot snapshot)
		{
			switch (0)
			{
			default:
			{
				Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
				try
				{
					switch (0)
					{
					default:
					{
						HashSet<int> hashSet = default;
						VGame.Core.Pool.PooledObject<HashSet<int>> pooledObject = VGame.Core.Pool.HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet)));
						try
						{
							switch (0)
							{
							default:
							{
								Dictionary<int, UnitView>.ValueCollection.Enumerator enumerator = UnitViewRegistry.All.GetEnumerator();
								int num;
								try
								{
									UnitView current = default;
									GameObjectComponent gameObjectComponent = default;
									object obj = default;
									while (true)
									{
										IL_01e9:
										num = 7;
										while (true)
										{
											object obj2;
											switch (num)
											{
											case 2:
												obj2 = null;
												goto IL_029c;
											case 7:
												if (!enumerator.MoveNext())
												{
													goto end_IL_008d;
												}
												num = 0;
												continue;
											case 10:
												if (BattleBackupResComponentSystem.IsDeferredUnit((UnitView)(current)))
												{
													num = 4;
													continue;
												}
												break;
											case 5:
												((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(44))));
												goto IL_018c;
											case 12:
												obj2 = ((GameObjectComponent)(gameObjectComponent)).GameObject;
												goto IL_029c;
											default:
												current = enumerator.Current;
												if (current != null)
												{
													num = 11;
													continue;
												}
												break;
											case 3:
											{
												object obj3 = obj;
												self.WaitingLogicIds.Remove(((UnitView)(current)).LogicId);
												if (!(UnityEngine.Object)(obj3) == (UnityEngine.Object)(null))
												{
													num = 1;
													continue;
												}
												break;
											}
											case 9:
												((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((((UnitView)(current)).ConfigId));
												break;
											case 11:
												if (!((Entity)(current)).IsDisposed)
												{
													num = 10;
													continue;
												}
												break;
											case 6:
												if (((HashSet<int>)(hashSet)).Count > ExprUtility.Xor((-2097817526), (-2097817525)))
												{
													num = 5;
													continue;
												}
												goto IL_018c;
											case 8:
											{
												GameObjectComponent gameObjectComponent2 = ((Entity)(current)).GetComponent<GameObjectComponent>();
												if (gameObjectComponent2 == null)
												{
													gameObjectComponent = gameObjectComponent2;
													num = 2;
												}
												else
												{
													gameObjectComponent = gameObjectComponent2;
													num = 12;
												}
												continue;
											}
											case 4:
												if (!BattleBackupResComponentSystem.ShownByLineup((BattleWorldSnapshot)(snapshot), (UnitView)(current)))
												{
													num = 8;
													continue;
												}
												break;
											case 1:
												{
													((UnitView)(current)).ReleaseGameObject();
													if (((HashSet<int>)(hashSet)).Add((((UnitView)(current)).ConfigId)))
													{
														num = 6;
														continue;
													}
													break;
												}
												IL_029c:
												obj = obj2;
												num = 3;
												continue;
												IL_018c:
												num = 9;
												continue;
											}
											goto IL_01e9;
											continue;
											end_IL_008d:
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
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										Log.Info((string)(ZString.Format((string)("[BackupRes] 开战放掉没上场的模型 {0}"), (string)(utf16ValueStringBuilder.ToString()))));
										break;
									default:
										if (((HashSet<int>)(hashSet)).Count > 0)
										{
											num = 1;
											continue;
										}
										break;
									}
									break;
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
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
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
						((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				default:
				{
					List<BattleCharacterLoad> list = default;
					VGame.Core.Pool.PooledObject<List<BattleCharacterLoad>> pooledObject2 = VGame.Core.Pool.ListPool<BattleCharacterLoad>.Get(out *(List<BattleCharacterLoad>*)((UIntPtr)(&list)));
					try
					{
						int num = 2;
						int num4 = default;
						List<BattleCharacterLoad> loads = default;
						BattleCharacterLoad battleCharacterLoad = default;
						int num3 = default;
						int num2 = default;
						while (true)
						{
							switch (num)
							{
							case 1:
								num = ((num4 < loads.Count) ? 3 : 0);
								break;
							default:
								loads = BattleCharacterLoads.Loads;
								num4 = 0;
								goto IL_0445;
							case 3:
								list.Add(loads[num4]);
								num4 += 1;
								goto IL_0445;
							case 0:
								{
									Utf16ValueStringBuilder utf16ValueStringBuilder2 = ZString.CreateStringBuilder();
									try
									{
										num = 6;
										while (true)
										{
											switch (num)
											{
											case 2:
												((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder2)))->Append((battleCharacterLoad.CharacterId));
												num3 += 1;
												goto IL_04a7;
											case 7:
												BattleBackupResComponentSystem.ReleaseViews((BattleBackupResComponent)(self), (BattleCharacterLoad)(battleCharacterLoad));
												BattleCharacterLoadsSystem.Release((BattleCharacterLoad)(battleCharacterLoad));
												if (num3 > ExprUtility.Multiply((-1691519837), (0)))
												{
													num = 5;
													break;
												}
												goto IL_0599;
											case 5:
												((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder2)))->Append((char)(((ushort)(44))));
												goto IL_0599;
											case 3:
												if (!BattleBackupResComponentSystem.LoaderNeeded((BattleWorldSnapshot)(snapshot), (BattleCharacterLoad)(battleCharacterLoad)))
												{
													num = 7;
													break;
												}
												goto IL_04a7;
											case 9:
												num2 += ExprUtility.Xor((-2097817526), (-2097817525));
												goto IL_04b0;
											default:
												num3 = ExprUtility.Multiply((-1691519837), (0));
												num2 = 0;
												goto IL_04b0;
											case 8:
												num = ((num2 < list.Count) ? 1 : 4);
												break;
											case 4:
												if (num3 > 0)
												{
													num = 0;
													break;
												}
												return;
											case 0:
												Log.Info((string)(ZString.Format((string)("[BackupRes] 开战放掉没上场的角色 {0}"), (string)(utf16ValueStringBuilder2.ToString()))));
												return;
											case 1:
												{
													battleCharacterLoad = list[num2];
													if (battleCharacterLoad != null)
													{
														num = 3;
														break;
													}
													goto IL_04a7;
												}
												IL_04a7:
												num = 9;
												break;
												IL_0599:
												num = 2;
												break;
												IL_04b0:
												num = 8;
												break;
											}
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)utf16ValueStringBuilder2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
								}
								IL_0445:
								num = 1;
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
			}
		}

		private static bool LoaderNeeded(BattleWorldSnapshot snapshot, BattleCharacterLoad load)
		{
			int num = 2;
			UnitView current = default;
			BattleCharacterLoad value = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!BattleBackupResComponentSystem.OnField((BattleWorldSnapshot)(snapshot), (load.CharacterId))) ? 1 : 0);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
				{
					Dictionary<int, UnitView>.ValueCollection.Enumerator enumerator = UnitViewRegistry.All.GetEnumerator();
					try
					{
						while (true)
						{
							IL_018f:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (((UnitView)(current)).ConfigId != load.CharacterId)
									{
										num = 7;
										continue;
									}
									goto IL_0172;
								case 8:
									if (BattleBackupResComponentSystem.ShownByLineup((BattleWorldSnapshot)(snapshot), (UnitView)(current)))
									{
										num = 3;
										continue;
									}
									break;
								case 7:
									if (BattleBackupResComponentSystem.RootConfigId((UnitView)(current)) != load.CharacterId)
									{
										num = 0;
										continue;
									}
									goto IL_0172;
								case 2:
									if (value == load)
									{
										num = 6;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 5;
										continue;
									}
									goto end_IL_007a;
								case 9:
									if (!((Entity)(current)).IsDisposed)
									{
										num = 8;
										continue;
									}
									break;
								case 4:
									return (byte)(1) != 0;
								case 6:
									return (byte)(1) != 0;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 9;
										continue;
									}
									break;
								case 0:
									{
										if (BattleCharacterLoads.Entries.TryGetValue(((UnitView)(current)).ConfigId, out value))
										{
											num = 2;
											continue;
										}
										break;
									}
									IL_0172:
									num = 4;
									continue;
								}
								goto IL_018f;
								continue;
								end_IL_007a:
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
						_ => (byte)(0) != 0, 
					};
				}
				}
			}
		}

		private unsafe static bool OnField(BattleWorldSnapshot snapshot, int characterId)
		{
			int num = 0;
			int num3 = default;
			int num4 = default;
			ref BattleWorldTeam reference = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = 0;
					goto IL_0038;
				case 4:
					if (result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num4)).ConfigId == characterId)
					{
						num = 2;
						break;
					}
					goto IL_015a;
				case 7:
					num = ((num3 >= ((BattleWorldSnapshot)(snapshot)).TeamCount) ? 3 : 9);
					break;
				case 8:
				{
					int num5 = ((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (num2));
					if (((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((num5), out *(int*)((UIntPtr)(&num4))))
					{
						num = 4;
						break;
					}
					goto IL_015a;
				}
				case 2:
					return (byte)(1) != 0;
				case 6:
					num = ((num2 < reference.MemberCount) ? 8 : 1);
					break;
				case 1:
					num3 += 1;
					goto IL_0038;
				case 9:
					reference = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00fb;
				case 5:
					num2 += 1;
					goto IL_00fb;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_00fb:
					num = 6;
					break;
					IL_0038:
					num = 7;
					break;
					IL_015a:
					num = 5;
					break;
				}
			}
		}

		private static void ReleaseViews(BattleBackupResComponent self, BattleCharacterLoad load)
		{
			switch (0)
			{
			default:
			{
				int characterId = load.CharacterId;
				Dictionary<int, UnitView>.ValueCollection.Enumerator enumerator = UnitViewRegistry.All.GetEnumerator();
				try
				{
					UnitView current = default;
					bool flag = default;
					BattleCharacterLoad value = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								self.WaitingLogicIds.Remove(((UnitView)(current)).LogicId);
								((UnitView)(current)).ReleaseGameObject();
								break;
							case 2:
								flag = BattleBackupResComponentSystem.RootConfigId((UnitView)(current)) == characterId;
								if (!flag)
								{
									num = 4;
									continue;
								}
								goto IL_013d;
							case 4:
								if (BattleCharacterLoads.Entries.TryGetValue(((UnitView)(current)).ConfigId, out value))
								{
									num = 5;
									continue;
								}
								goto IL_013d;
							case 3:
								if (!((Entity)(current)).IsDisposed)
								{
									num = 2;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 3;
									continue;
								}
								break;
							case 5:
								flag = value == load;
								goto IL_013d;
							case 1:
								{
									if (enumerator.MoveNext())
									{
										num = 6;
										continue;
									}
									return;
								}
								IL_013d:
								if (flag)
								{
									num = 0;
									continue;
								}
								break;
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

		public static void HoldUiBlock(BattleBackupResComponent self, int characterId)
		{
			if (self == null)
			{
				return;
			}
			int num = 7;
			List<int> uiBlockedCharacterIds = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (uiBlockedCharacterIds[num2] == characterId)
					{
						return;
					}
					num = 8;
					break;
				case 8:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0131;
				default:
					if (!((Entity)(self)).IsDisposed)
					{
						num = 6;
						break;
					}
					return;
				case 6:
					if (characterId <= 0)
					{
						return;
					}
					num = 2;
					break;
				case 3:
					num = ((num2 < uiBlockedCharacterIds.Count) ? 5 : 1);
					break;
				case 2:
					uiBlockedCharacterIds = self.UiBlockedCharacterIds;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0131;
				case 1:
					if (uiBlockedCharacterIds.Count == 0)
					{
						num = 0;
						break;
					}
					goto IL_009a;
				case 0:
					self.UiBlockSinceMs = BattleBackupResComponentSystem.NowMs();
					goto IL_009a;
				case 4:
					{
						uiBlockedCharacterIds.Add(characterId);
						BattleBackupResComponentSystem.ShowUiBlock((BattleBackupResComponent)(self));
						return;
					}
					IL_009a:
					num = 4;
					break;
					IL_0131:
					num = 3;
					break;
				}
			}
		}

		public static void ReleaseUiBlock(BattleBackupResComponent self, int characterId)
		{
			if (self == null)
			{
				return;
			}
			int num = 8;
			List<int> uiBlockedCharacterIds = default;
			int num2 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (uiBlockedCharacterIds.Count == 0)
					{
						num = 6;
						break;
					}
					return;
				case 1:
					num = ((uiBlockedCharacterIds[num2] != characterId) ? 5 : 4);
					break;
				case 5:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_00bf;
				case 0:
					if (characterId <= 0)
					{
						return;
					}
					num = 2;
					break;
				case 6:
					if (!self.UiBlockLineup)
					{
						num = 9;
						break;
					}
					return;
				case 4:
					uiBlockedCharacterIds.RemoveAt(num2);
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_006e;
				default:
					if (((Entity)(self)).IsDisposed)
					{
						return;
					}
					num = 0;
					break;
				case 3:
					if (num2 >= 0)
					{
						num = 1;
						break;
					}
					goto IL_006e;
				case 9:
					BattleBackupResComponentSystem.HideUiBlock((BattleBackupResComponent)(self));
					return;
				case 2:
					{
						uiBlockedCharacterIds = self.UiBlockedCharacterIds;
						flag = (byte)(0) != 0;
						num2 = uiBlockedCharacterIds.Count - ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_00bf;
					}
					IL_006e:
					if (flag)
					{
						num = 7;
						break;
					}
					return;
					IL_00bf:
					num = 3;
					break;
				}
			}
		}

		public static void HoldLineupBlock(BattleBackupResComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.UiBlockLineup)
					{
						return;
					}
					break;
				case 0:
					self.UiBlockLineup = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					self.UiBlockLineupSinceMs = BattleBackupResComponentSystem.NowMs();
					BattleBackupResComponentSystem.ShowUiBlock((BattleBackupResComponent)(self));
					Log.Info((string)("[BackupRes] 阵容命令在等角色数据，界面先挡住"));
					return;
				}
				num = 0;
			}
		}

		public static void ReleaseLineupBlock(BattleBackupResComponent self)
		{
						goto __obf_state_59_default;
			__obf_state_59_default:
				if (self.UiBlockLineup)
				{
					goto __obf_state_59_2;
				}
				return;
			__obf_state_59_2:
				self.UiBlockLineup = (byte)(0) != 0;
				if (self.UiBlockedCharacterIds.Count == 0)
				{
					goto __obf_state_59_1;
				}
				return;
			__obf_state_59_1:
				BattleBackupResComponentSystem.HideUiBlock((BattleBackupResComponent)(self));
				return;


		}

		private static void TickUiBlock(BattleBackupResComponent self)
		{
			int num = 2;
			BattleCharacterLoad battleCharacterLoad = default;
			List<int> uiBlockedCharacterIds = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					Log.Error((string)(ZString.Format((string)("[BackupRes] 阵容命令等角色数据超过 {0} 毫秒，还在等"), (20000))));
					goto IL_0297;
				case 5:
					num = ((BattleBackupResComponentSystem.NowMs() - self.UiBlockSinceMs >= ExprUtility.Add((-2031459901), (2031479901))) ? 10 : 8);
					break;
				case 0:
					if (!self.UiBlockLineup)
					{
						num = 14;
						break;
					}
					return;
				case 9:
					battleCharacterLoad = BattleCharacterLoadsSystem.Find((uiBlockedCharacterIds[num2]));
					if (battleCharacterLoad != null)
					{
						num = 3;
						break;
					}
					goto IL_0276;
				case 11:
					if (battleCharacterLoad.Installing)
					{
						goto IL_0194;
					}
					goto IL_0276;
				case 3:
					if (battleCharacterLoad.Ready)
					{
						num = 11;
						break;
					}
					goto IL_0194;
				case 16:
					uiBlockedCharacterIds.RemoveAt(num2);
					goto IL_0194;
				default:
					if (self.UiBlockLineup)
					{
						num = 15;
						break;
					}
					goto IL_0297;
				case 8:
					num2 = uiBlockedCharacterIds.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_010c;
				case 15:
					if (BattleBackupResComponentSystem.NowMs() - self.UiBlockLineupSinceMs >= ExprUtility.Add((-2031459901), (2031479901)))
					{
						num = 6;
						break;
					}
					goto IL_0297;
				case 4:
					uiBlockedCharacterIds = self.UiBlockedCharacterIds;
					if (uiBlockedCharacterIds.Count == 0)
					{
						return;
					}
					num = 5;
					break;
				case 13:
					num = ((num2 >= 0) ? 9 : 7);
					break;
				case 1:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_010c;
				case 14:
					BattleBackupResComponentSystem.HideUiBlock((BattleBackupResComponent)(self));
					return;
				case 10:
					Log.Warning((string)(ZString.Format((string)("[BackupRes] 加载超过 {0} 毫秒，解开界面"), (ExprUtility.Add((-2031459901), (2031479901))))));
					uiBlockedCharacterIds.Clear();
					if (self.UiBlockLineup)
					{
						return;
					}
					num = 12;
					break;
				case 12:
					BattleBackupResComponentSystem.HideUiBlock((BattleBackupResComponent)(self));
					return;
				case 7:
					{
						if (uiBlockedCharacterIds.Count == 0)
						{
							num = 0;
							break;
						}
						return;
					}
					IL_0194:
					num = 1;
					break;
					IL_0276:
					num = 16;
					break;
					IL_010c:
					num = 13;
					break;
					IL_0297:
					num = 4;
					break;
				}
			}
		}

		private static void ClearUiBlock(BattleBackupResComponent self)
		{
						goto __obf_state_60_default;
			__obf_state_60_0:
				self.UiBlockedCharacterIds.Clear();
				goto IL_0037;
			__obf_state_60_default:
				self.UiBlockLineup = (byte)(0) != 0;
				if (self.UiBlockedCharacterIds.Count > 0)
				{
					goto __obf_state_60_0;
				}
				goto IL_0037;
			__obf_state_60_2:
				{
					BattleBackupResComponentSystem.HideUiBlock((BattleBackupResComponent)(self));
					return;
				}
			IL_0037:
				goto __obf_state_60_2;


		}

		private static void ShowUiBlock(BattleBackupResComponent self)
		{
			if (self == null)
			{
				return;
			}
			Scene scene2 = default;
						goto __obf_state_61_default;
			__obf_state_61_2:
				if (((Entity)(scene2)).IsDisposed)
				{
					return;
				}
				goto __obf_state_61_1;
			__obf_state_61_0:
				if (self.UiBlockShown)
				{
					return;
				}
				goto __obf_state_61_4;
			__obf_state_61_4:
				scene2 = ((Entity)(self)).ClientScene();
				if (scene2 != null)
				{
					goto __obf_state_61_2;
				}
				return;
			__obf_state_61_default:
				if (!((Entity)(self)).IsDisposed)
				{
					goto __obf_state_61_0;
				}
				return;
			__obf_state_61_1:
				{
					self.UiBlockShown = (byte)(1) != 0;
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = scene2;
					Evt_ShowMiniLoading evt_ShowMiniLoading = new Evt_ShowMiniLoading
					{
						Code = 87000021,
						ShowMask = ((BattleBackupResComponent)(self)).ShowLoadingMask,
						Content = string.Empty,
						ShowLoad = ((byte)(0) != 0)
					};
					TraceRt.ViewEnter((139414713));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowMiniLoading));
					TraceRt.ViewExit();
					Log.Info((string)("[BackupRes] 加载中，界面先挡住"));
					return;
				}


		}

		private static void HideUiBlock(BattleBackupResComponent self)
		{
			if (self == null)
			{
				return;
			}
			Scene scene2 = default;
						goto __obf_state_62_default;
			__obf_state_62_3:
				self.UiBlockShown = (byte)(0) != 0;
				scene2 = ((Entity)(self)).ClientScene();
				if (scene2 == null)
				{
					return;
				}
				goto __obf_state_62_1;
			__obf_state_62_1:
				if (!((Entity)(scene2)).IsDisposed)
				{
					goto __obf_state_62_0;
				}
				return;
			__obf_state_62_default:
				if (self.UiBlockShown)
				{
					goto __obf_state_62_3;
				}
				return;
			__obf_state_62_0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = scene2;
					Evt_HideMiniLoading evt_HideMiniLoading = new Evt_HideMiniLoading
					{
						Code = 87000021
					};
					TraceRt.ViewEnter((60361349));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_HideMiniLoading));
					TraceRt.ViewExit();
					Log.Info((string)("[BackupRes] 界面解开"));
					return;
				}


		}
	}
}
