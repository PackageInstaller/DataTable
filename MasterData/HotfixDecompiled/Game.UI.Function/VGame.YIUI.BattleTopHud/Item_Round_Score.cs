namespace VGame.YIUI.BattleTopHud
{
	public sealed class Item_Round_Score : Item_Round_ScoreBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayFinalBattle>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Round_Score <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Round_Score item_Round_Score = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((Animator)(((Item_Round_ScoreBase)(item_Round_Score)).u_ComItem_Round_ScoreAnimator)).PlayAndWaitAnimation((AnimHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0050:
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

		private int _blueWinCount;

		private int _redWinCount;

		private static readonly int AnimHash = Animator.StringToHash((string)("UI_Item_Round_Score_FinalBattle"));

		protected override void Initialize()
		{
			((TMP_Text)(((Item_Round_ScoreBase)(this)).u_ComTxt_Title_1TextMeshProUGUI)).text = (string)("1");
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetRound(int round)
		{
			((TMP_Text)(((Item_Round_ScoreBase)(this)).u_ComTxt_Title_1TextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (round)));
		}

		public void SetScore(int blueWinCount, int redWinCount)
		{
			_blueWinCount = blueWinCount;
			_redWinCount = redWinCount;
			((TMP_Text)(((Item_Round_ScoreBase)(this)).u_ComTxt_Score_LeftTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (_blueWinCount)));
			((TMP_Text)(((Item_Round_ScoreBase)(this)).u_ComTxt_Score_RightTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (_redWinCount)));
		}

		public void OnBlueWin()
		{
		}

		public void OnRedWin()
		{
		}

		public void ResetScore()
		{
			((Item_Round_Score)(this)).SetRound((ExprUtility.Xor((-2097817526), (-2097817525))));
			_blueWinCount = 0;
			_redWinCount = ExprUtility.Multiply((-1691519837), (0));
			((TMP_Text)(((Item_Round_ScoreBase)(this)).u_ComTxt_Score_LeftTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (_blueWinCount)));
			((TMP_Text)(((Item_Round_ScoreBase)(this)).u_ComTxt_Score_RightTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (_redWinCount)));
		}

		[AsyncStateMachine(typeof(<PlayFinalBattle>d__13))]
		public unsafe ETTask PlayFinalBattle()
		{
			<PlayFinalBattle>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
