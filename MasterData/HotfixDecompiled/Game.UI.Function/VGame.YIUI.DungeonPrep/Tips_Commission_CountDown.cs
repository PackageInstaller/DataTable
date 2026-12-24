namespace VGame.YIUI.DungeonPrep
{
	public sealed class Tips_Commission_CountDown : Tips_Commission_CountDownBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayAllAnimByEvent>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Tips_Commission_CountDown <>4__this;

			public UIAnimationAdapter.UIAnimEvent animEvent;

			public int addParentFrame;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_Commission_CountDown tips_Commission_CountDown = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((ETTask)(((Tips_Commission_CountDown)(tips_Commission_CountDown)).<>n__0((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (addParentFrame)))).Coroutine();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00eb;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00eb;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00eb:
							num2 = 1;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RunRemainCountDown>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Tips_Commission_CountDown <>4__this;

			public int version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_Commission_CountDown tips_Commission_CountDown = <>4__this;
				try
				{
					if (num != 0)
					{
						goto IL_0141;
					}
					int num2 = 0;
					goto IL_0034;
					IL_0034:
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							((Tips_Commission_CountDown)(tips_Commission_CountDown)).RefreshRemainText();
							break;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (tips_Commission_CountDown.countDownVersion != version)
							{
								goto end_IL_0034;
							}
							num2 = 5;
							continue;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((1000), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_014d;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							if (tips_Commission_CountDown.countDownVersion == version)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_0034;
						case 0:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_014d;
							}
							IL_014d:
							num2 = 4;
							continue;
						}
						goto IL_0141;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_0141:
					num2 = 2;
					goto IL_0034;
					end_IL_002b:;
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

		private long countDownFinishTs;

		private int countDownVersion;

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
			((Tips_Commission_CountDown)(this)).StopRemainCountDown();
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<PlayAllAnimByEvent>d__7))]
		protected unsafe override ETTask PlayAllAnimByEvent(UIAnimationAdapter.UIAnimEvent animEvent, int addParentFrame = 0)
		{
			<PlayAllAnimByEvent>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.animEvent = animEvent;
			obj.addParentFrame = addParentFrame;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void BeginRemainCountDown(long finishTs)
		{
			countDownFinishTs = finishTs;
			countDownVersion += 1;
			((Tips_Commission_CountDown)(this)).RefreshRemainText();
			((ETTask)(((Tips_Commission_CountDown)(this)).RunRemainCountDown((countDownVersion)))).Coroutine();
		}

		public void StopRemainCountDown()
		{
			countDownVersion += 1;
			countDownFinishTs = ExprUtility.Multiply((-1691519837), (0));
		}

		public void SetTips(string tips)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Tips_Commission_CountDownBase)(this)).u_ComTxt_TipsTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((TMP_Text)(((Tips_Commission_CountDownBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).text = (string)(tips);
					return;
				}
				num = 1;
			}
		}

		private void RefreshRemainText()
		{
			((TMP_Text)(((Tips_Commission_CountDownBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).text = (string)(CommissionPrepUtil.BuildRemainText((countDownFinishTs)));
		}

		[AsyncStateMachine(typeof(<RunRemainCountDown>d__12))]
		private unsafe ETTask RunRemainCountDown(int version)
		{
			<RunRemainCountDown>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
