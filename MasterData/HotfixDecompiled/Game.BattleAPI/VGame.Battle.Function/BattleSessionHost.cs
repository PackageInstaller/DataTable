namespace VGame.Battle.Function
{
	[FriendOf(typeof(LocalBattleComponent))]
	internal sealed class BattleSessionHost : IBattleSessionHost
	{
		public static readonly BattleSessionHost Instance = new BattleSessionHost();

		public void OnInitPreBattleCompleted(Scene battleScene)
		{
			int num = 3;
			LocalBattleComponent localBattleComponent = default;
			BattleRecordComponent battleRecordComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((LocalBattleComponent)(localBattleComponent)).OnInitPreBattleCompleted();
					goto case 5;
				default:
				{
					LocalBattleComponent localBattleComponent2 = BattleSessionHost.Local((Scene)(battleScene));
					if (localBattleComponent2 == null)
					{
						localBattleComponent = localBattleComponent2;
						num = 5;
					}
					else
					{
						localBattleComponent = localBattleComponent2;
						num = 1;
					}
					break;
				}
				case 5:
					num = 0;
					break;
				case 4:
					return;
				case 0:
				{
					BattleRecordComponent battleRecordComponent2 = ((Entity)(battleScene)).GetComponent<BattleRecordComponent>();
					if (battleRecordComponent2 == null)
					{
						battleRecordComponent = battleRecordComponent2;
						num = 4;
					}
					else
					{
						battleRecordComponent = battleRecordComponent2;
						num = 2;
					}
					break;
				}
				case 2:
					((BattleWorkerSession)(((BattleRecordComponent)(battleRecordComponent)).WorkerSession)).TryAttach();
					return;
				}
			}
		}

		internal void PerformRealStartBattle(Scene battleScene)
		{
			int num = 1;
			LocalBattleComponent localBattleComponent = default;
			BattleRecordComponent battleRecordComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					localBattleComponent = BattleSessionHost.Local((Scene)(battleScene));
					num = ((localBattleComponent == null) ? 2 : 0);
					break;
				case 2:
					battleRecordComponent = ((Entity)(battleScene)).GetComponent<BattleRecordComponent>();
					num = ((battleRecordComponent != null) ? 4 : 3);
					break;
				case 0:
					((LocalBattleComponent)(localBattleComponent)).PerformRealStartBattle();
					return;
				case 4:
					((BattleRecordComponent)(battleRecordComponent)).PerformRealStartBattle();
					return;
				case 3:
					BattleSessionLoop.RealStartBattle((Scene)(battleScene));
					return;
				}
			}
		}

		public void RequestControlStart(Scene battleScene)
		{
			int num = 1;
			LockStepComponent lockStepComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((LockStepComponent)(lockStepComponent)).OnInputVKey((new Evt_InputPlayerVKey
					{
						vkey = (407)
					}));
					return;
				default:
					lockStepComponent = ((Entity)(battleScene)).GetComponent<LockStepComponent>();
					num = ((!((LockStepComponent)(lockStepComponent)).IsLocalFallback()) ? 2 : 0);
					break;
				case 2:
					((BattleWorkerSession)(((LockStepComponent)(lockStepComponent)).WorkerSession)).RequestControlStart();
					return;
				}
			}
		}

		internal static void DispatchControlStart(Scene battleScene)
		{
			BattleSessionHost.DispatchInput((Scene)(battleScene), (ExprUtility.Xor((-308927376), (-308927001))), (null));
		}

		internal static void SubmitPlayerInput(Scene battleScene, int vkey, int[] args)
		{
			int num = 3;
			BattlePlayerComponent battlePlayerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (VKeyDef.IsTacticChange((vkey)))
					{
						num = 5;
						break;
					}
					return;
				case 2:
					throw new InvalidOperationException("SubmitPlayerInput must run on the main thread.");
				case 1:
					battlePlayerComponent = ((Entity)(battleScene)).GetComponent<BattlePlayerComponent>();
					if (((BattleStateComponent)(((BattlePlayerComponent)(battlePlayerComponent)).BattleStateComp)).IsRecordMode)
					{
						return;
					}
					num = 4;
					break;
				default:
					num = (ThreadBoundary.IsMainThread ? 1 : 2);
					break;
				case 4:
					num = ((!((BattleWorldChannel)(BattleWorldChannel.Find((BattleExecutionContext)(((BattlePlayerComponent)(battlePlayerComponent)).Context)))).InCatchUpWindow) ? 6 : 0);
					break;
				case 5:
					Log.Warning((string)(ZString.Format((string)("[Tactic][Drop] 追帧窗口内丢弃本地指令 vkey={0}"), (vkey))));
					return;
				case 6:
					BattleSessionHost.DispatchInput((Scene)(battleScene), (vkey), (args));
					return;
				}
			}
		}

		private static void DispatchInput(Scene scene, int vkey, int[] args)
		{
			int num = 0;
			LockStepComponent lockStepComponent = default;
			object obj2 = default;
			Evt_InputPlayerVKey evt_InputPlayerVKey = default;
			LocalBattleComponent localBattleComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					lockStepComponent = (LockStepComponent)obj2;
					evt_InputPlayerVKey = new Evt_InputPlayerVKey
					{
						vkey = vkey,
						args = args
					};
					if (localBattleComponent == null)
					{
						if (lockStepComponent != null)
						{
							num = 11;
							break;
						}
						goto IL_0130;
					}
					num = 3;
					break;
				case 3:
					num = ((!((BattleWorkerSession)(((LocalBattleComponent)(localBattleComponent)).WorkerSession)).AcceptsInput) ? 9 : 7);
					break;
				case 9:
					if (VKeyDef.IsTacticChange((vkey)))
					{
						num = 5;
						break;
					}
					return;
				case 7:
					((LocalBattleComponent)(localBattleComponent)).OnInputVKey((evt_InputPlayerVKey));
					return;
				default:
					localBattleComponent = ((Entity)(scene)).GetComponent<LocalBattleComponent>();
					if (localBattleComponent != null)
					{
						obj = null;
						goto IL_01e3;
					}
					num = 1;
					break;
				case 10:
					Log.Warning((string)(ZString.Format((string)("[Tactic][Drop] 没有可接收输入的会话，丢弃指令 vkey={0}"), (vkey))));
					return;
				case 2:
					if (((LockStepComponent)(lockStepComponent)).IsLocalFallback())
					{
						goto IL_0093;
					}
					goto IL_0130;
				case 8:
					((LockStepComponent)(lockStepComponent)).OnInputVKey((evt_InputPlayerVKey));
					return;
				case 4:
					if (VKeyDef.IsTacticChange((vkey)))
					{
						num = 10;
						break;
					}
					return;
				case 11:
					if (!((BattleWorkerSession)(((LockStepComponent)(lockStepComponent)).WorkerSession)).AcceptsInput)
					{
						num = 2;
						break;
					}
					goto IL_0093;
				case 1:
					obj = ((Entity)(scene)).GetComponent<LockStepComponent>();
					goto IL_01e3;
				case 5:
					{
						Log.Warning((string)(ZString.Format((string)("[Tactic][Drop] 本地会话不收输入，丢弃指令 vkey={0}"), (vkey))));
						return;
					}
					IL_0130:
					num = 4;
					break;
					IL_0093:
					num = 8;
					break;
					IL_01e3:
					obj2 = obj;
					num = 6;
					break;
				}
			}
		}

		public unsafe bool TryQueueTriggerAI(Scene battleScene, bool onlyInBattle, out ETTask task)
		{
			int num = 0;
			LocalBattleComponent localBattleComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((LocalBattleComponent)(localBattleComponent)).TryQueueTriggerAIFromOutside(((onlyInBattle ? ((byte)1) : ((byte)0))) != 0, out *(ETTask*)((UIntPtr)Unsafe.AsPointer(ref task)));
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				task = null;
				localBattleComponent = BattleSessionHost.Local((Scene)(battleScene));
				num = ((localBattleComponent != null) ? 2 : 1);
			}
		}

		public bool HasPendingTriggerAI(Scene battleScene)
		{
			LocalBattleComponent localBattleComponent = default;
						goto __obf_state_12_default;
			__obf_state_12_0:
				if (!ThreadBoundary.IsWorkerThread())
				{
					goto __obf_state_12_1;
				}
				goto IL_0049;
			__obf_state_12_1:
				return ((LocalBattleComponent)(localBattleComponent)).HasPendingTriggerAI();
			__obf_state_12_default:
				localBattleComponent = BattleSessionHost.Local((Scene)(battleScene));
				if (localBattleComponent != null)
				{
					goto __obf_state_12_0;
				}
				goto IL_0049;
			__obf_state_12_3:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0049:
				goto __obf_state_12_3;


		}

		public ETTask WaitTriggerAIIdle(Scene battleScene)
		{
			LocalBattleComponent localBattleComponent = default;
						goto __obf_state_13_default;
			__obf_state_13_3:
				if (ThreadBoundary.IsWorkerThread())
				{
					goto IL_0045;
				}
				goto __obf_state_13_0;
			__obf_state_13_default:
				localBattleComponent = BattleSessionHost.Local((Scene)(battleScene));
				if (localBattleComponent != null)
				{
					goto __obf_state_13_3;
				}
				goto IL_0045;
			__obf_state_13_2:
				return ETTask.CompletedTask;
			__obf_state_13_0:
				{
					return ((LocalBattleComponent)(localBattleComponent)).WaitTriggerAIIdle();
				}
			IL_0045:
				goto __obf_state_13_2;


		}

		public void ResetForNewBattle(Scene battleScene)
		{
			int num = 0;
			LocalBattleComponent localBattleComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((LocalBattleComponent)(localBattleComponent)).StopWorkerAndResetForNewBattle();
					return;
				}
				LocalBattleComponent localBattleComponent2 = BattleSessionHost.Local((Scene)(battleScene));
				if (localBattleComponent2 == null)
				{
					localBattleComponent = localBattleComponent2;
					num = 2;
				}
				else
				{
					localBattleComponent = localBattleComponent2;
					num = 1;
				}
			}
		}

		public bool TryGetSimulate(Scene battleScene, out bool simulating, out bool finished)
		{
			int num = 1;
			ref bool reference5 = default;
			LocalBattleComponent localBattleComponent = default;
			ref bool reference3 = default;
			ref bool reference4 = default;
			int num4 = default;
			ref bool reference = default;
			int num2 = default;
			while (true)
			{
				ref bool reference6;
				int num5;
				ref bool reference2;
				int num3;
				switch (num)
				{
				case 5:
					reference6 = ref reference5;
					num5 = 0;
					goto IL_00c6;
				default:
					localBattleComponent = BattleSessionHost.Local((Scene)(battleScene));
					if (localBattleComponent != null)
					{
						reference3 = ref simulating;
						num = 4;
					}
					else
					{
						reference3 = ref simulating;
						num = 6;
					}
					break;
				case 2:
					reference6 = ref reference5;
					num5 = (((LocalBattleComponent)(localBattleComponent)).SimulateFinish ? 1 : 0);
					goto IL_00c6;
				case 4:
					reference2 = ref reference3;
					num3 = (localBattleComponent.simulating ? 1 : 0);
					goto IL_009e;
				case 3:
					reference4 = (byte)num4 != 0;
					if (localBattleComponent != null)
					{
						reference5 = ref finished;
						num = 2;
					}
					else
					{
						reference5 = ref finished;
						num = 5;
					}
					break;
				case 6:
					reference2 = ref reference3;
					num3 = 0;
					goto IL_009e;
				case 0:
					{
						reference = (byte)num2 != 0;
						return localBattleComponent != null;
					}
					IL_00c6:
					num2 = num5;
					reference = ref reference6;
					num = 0;
					break;
					IL_009e:
					num4 = num3;
					reference4 = ref reference2;
					num = 3;
					break;
				}
			}
		}

		public bool TryStopBeforeSceneDispose(Scene battleScene)
		{
			return BattleSceneWorkerLifecycle.TryStopBeforeSceneDispose((Scene)(battleScene));
		}

		private static LocalBattleComponent Local(Scene battleScene)
		{
			if (battleScene == null)
			{
				return null;
			}
			return 0 switch
			{
				_ => ((Entity)(battleScene)).GetComponent<LocalBattleComponent>(), 
			};
		}
	}
}
