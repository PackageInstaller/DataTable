namespace VGame.YIUI.TimePower
{
	public sealed class TimePowerItem : TimePowerItemBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_0
		{
			public TimePowerItem <>4__this;

			public (int org, int target) value;

			internal void <SetItemData>b__0(double b1, double b2, double b3)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (<>4__this.scrollStopped)
						{
							return;
						}
						break;
					case 1:
						((TextRolling)(((TimePowerItemBase)(<>4__this)).u_ComTimePowerItemTextRolling)).ScrollToLine((value.org), (value.target), (1908845755));
						((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30051), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
						return;
					}
					num = 1;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <IEResetToLine>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TimePowerItem <>4__this;

			public int line;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TimePowerItem timePowerItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0085;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0085;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								((TimePowerItem)(timePowerItem)).ResetToLine((line));
								timePowerItem.textInit = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0085:
							num2 = 0;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private const float DurationTime = 1f;

		private const float DelayTime = 0.5f;

		private const int Play_ui_system_power_roll = 30051;

		private int _lastCountDownGuid;

		private bool scrollStopped;

		private bool textInit;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			((TimePowerItem)(this)).StopAnimation();
		}

		protected override void OnDestroy()
		{
			((TimePowerItem)(this)).StopAnimation();
		}

		public unsafe void SetItemData((int org, int target) value)
		{
			int num = 0;
			CountDownMgr countDownMgr = default;
			<>c__DisplayClass11_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
					if (countDownMgr2 == null)
					{
						countDownMgr = countDownMgr2;
						num = 5;
					}
					else
					{
						countDownMgr = countDownMgr2;
						num = 4;
					}
					break;
				}
				default:
					obj = new <>c__DisplayClass11_0();
					obj.<>4__this = this;
					obj.value = value;
					scrollStopped = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((TextRolling)(((TimePowerItemBase)(this)).u_ComTimePowerItemTextRolling)).ResumeScrolling();
					num = (textInit ? 3 : 1);
					break;
				case 1:
					((ETTask)(((TimePowerItem)(this)).IEResetToLine((obj.value.org)))).Coroutine();
					goto IL_003b;
				case 5:
					return;
				case 3:
					((TimePowerItem)(this)).ResetToLine((obj.value.org));
					goto IL_003b;
				case 4:
					{
						((CountDownMgr)(countDownMgr)).Add(ref _lastCountDownGuid, (148753800), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(obj.<SetItemData>b__0)), (((byte)(0))) != 0);
						return;
					}
					IL_003b:
					num = 2;
					break;
				}
			}
		}

		public unsafe void StopAnimation()
		{
			int num = 3;
			CountDownMgr countDownMgr = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 1;
					continue;
				case 0:
					((CountDownMgr)(countDownMgr)).Remove(ref _lastCountDownGuid);
					goto case 2;
				case 1:
					((TextRolling)(((TimePowerItemBase)(this)).u_ComTimePowerItemTextRolling)).StopScrolling();
					return;
				}
				scrollStopped = (byte)(1) != 0;
				CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
				if (countDownMgr2 == null)
				{
					countDownMgr = countDownMgr2;
					num = 2;
				}
				else
				{
					countDownMgr = countDownMgr2;
					num = 0;
				}
			}
		}

		private void ResetToLine(int line)
		{
			((TextRolling)(((TimePowerItemBase)(this)).u_ComTimePowerItemTextRolling)).ResetToLine((line));
		}

		[AsyncStateMachine(typeof(<IEResetToLine>d__14))]
		private unsafe ETTask IEResetToLine(int line)
		{
			<IEResetToLine>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.line = line;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
