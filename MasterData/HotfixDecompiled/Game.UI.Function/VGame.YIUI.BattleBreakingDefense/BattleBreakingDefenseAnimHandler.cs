namespace VGame.YIUI.BattleBreakingDefense
{
	public class BattleBreakingDefenseAnimHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Close>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleBreakingDefenseAnimHandler <>4__this;

			public Animator u_ComAnimStateAnimator;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				BattleBreakingDefenseAnimHandler battleBreakingDefenseAnimHandler = <>4__this;
				try
				{
					int num = 3;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (battleBreakingDefenseAnimHandler._countDownGuid != 0)
							{
								num = 1;
								continue;
							}
							goto IL_0060;
						default:
							if (!battleBreakingDefenseAnimHandler.isPlay)
							{
								break;
							}
							num = 0;
							continue;
						case 1:
							((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((battleBreakingDefenseAnimHandler._countDownGuid));
							battleBreakingDefenseAnimHandler._countDownGuid = 0;
							goto IL_0060;
						case 2:
							{
								((Animator)(u_ComAnimStateAnimator)).StartPlayback();
								((Animator)(u_ComAnimStateAnimator)).Rebind();
								break;
							}
							IL_0060:
							num = 2;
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

		public static int BreakHash = Animator.StringToHash((string)("Break"));

		public static int BreakToAssistHash = Animator.StringToHash((string)("Assist"));

		public static int BreakToChanceHash = Animator.StringToHash((string)("Chance"));

		public static int BreakToComboHash = Animator.StringToHash((string)("Combo"));

		public static int CounterHash = Animator.StringToHash((string)("Counter"));

		private BreakingDefenseType currentType;

		private int _countDownGuid;

		private bool isPlay;

		public unsafe void Play(Animator animator, BreakingDefenseType type, float maxDuration)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 8:
					((Animator)(animator)).StopPlayback();
					goto IL_00dd;
				case 5:
					((Animator)(animator)).Play((BreakToComboHash), (0), (1913848805));
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((0xF5D371B ^ 257770115), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					goto IL_0065;
				case 9:
					((Animator)(animator)).Play((BreakToAssistHash), (0), (1913848805));
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((1359612190), (1359641739))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					goto IL_0065;
				case 0:
					((Animator)(animator)).Play((BreakToChanceHash), (0), (1913848805));
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((1737838704), (1737827815))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					goto IL_0065;
				case 4:
					((Animator)(animator)).Play((CounterHash), (0), (1913848805));
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30102), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					goto IL_0065;
				case 3:
					((Animator)(animator)).Rebind();
					switch (currentType)
					{
					case BreakingDefenseType.BreakToCombo:
						num = 5;
						goto end_IL_0007;
					case BreakingDefenseType.BreakToAssist:
						num = 9;
						goto end_IL_0007;
					case BreakingDefenseType.BreakToChance:
						num = 0;
						goto end_IL_0007;
					case BreakingDefenseType.Counter:
						num = 4;
						goto end_IL_0007;
					case BreakingDefenseType.Break:
						num = 2;
						goto end_IL_0007;
					}
					goto IL_0065;
				case 7:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_countDownGuid));
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref _countDownGuid, (maxDuration), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(OnTimeout)), (((byte)(0))) != 0);
					goto IL_005e;
				case 2:
					((Animator)(animator)).Play((BreakHash), (0), (1913848805));
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((-1438406025), (-1438392349))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					goto IL_0065;
				default:
					currentType = type;
					if (maxDuration > 1913848805)
					{
						num = 7;
						break;
					}
					goto IL_005e;
				case 1:
					{
						isPlay = (byte)(1) != 0;
						return;
					}
					IL_005e:
					if ((object)animator != null)
					{
						num = 8;
						break;
					}
					goto IL_00dd;
					IL_00dd:
					num = 3;
					break;
					IL_0065:
					num = 1;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private void OnTimeout(double residuetime, double elapsetime, double totaltime)
		{
			isPlay = (byte)(0) != 0;
			((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanel<BattleBreakingDefensePanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		[AsyncStateMachine(typeof(<Close>d__10))]
		public unsafe ETTask Close(Animator u_ComAnimStateAnimator)
		{
			<Close>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.u_ComAnimStateAnimator = u_ComAnimStateAnimator;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
