namespace VGame.YIUI.LeftTopTips
{
	public sealed class CultivationInquiryCompleteTips : CultivationInquiryCompleteTipsBase, ILeftTopTipsItem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InitializeData>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationInquiryCompleteTips <>4__this;

			public LeftTopTipsDataBase data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationInquiryCompleteTips cultivationInquiryCompleteTips = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num2 = ((!string.IsNullOrEmpty(((CultivationInquiryCompleteTips)(cultivationInquiryCompleteTips)).Data.Text)) ? 6 : 1);
							continue;
						case 1:
							((TMP_Text)(((CultivationInquiryCompleteTipsBase)(cultivationInquiryCompleteTips)).u_ComText_progressTextMeshProUGUI)).text = (string)(ZString.Format((string)(YIUIL10N.GetText((cultivationInquiryCompleteTips.ProgressTextID))), (((CultivationInquiryCompleteTips)(cultivationInquiryCompleteTips)).Data.Progress), (((CultivationInquiryCompleteTips)(cultivationInquiryCompleteTips)).Data.MaxProgress)));
							break;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							((TMP_Text)(((CultivationInquiryCompleteTipsBase)(cultivationInquiryCompleteTips)).u_ComText_progressTextMeshProUGUI)).text = (string)(ZString.Format((string)(YIUIL10N.GetText((cultivationInquiryCompleteTips.NewInquiryTextID))), (string)(((CultivationInquiryCompleteTips)(cultivationInquiryCompleteTips)).Data.Text)));
							break;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0125;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0125;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((GameObject)(((UnityEngine.Component)(cultivationInquiryCompleteTips.OwnerRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								((CultivationInquiryCompleteTips)(cultivationInquiryCompleteTips)).Data = (CultivationInquiryCompleteData)(data as CultivationInquiryCompleteData);
								if (((CultivationInquiryCompleteTips)(cultivationInquiryCompleteTips)).Data != null)
								{
									num2 = 2;
									continue;
								}
								break;
							}
							IL_0125:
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
		private struct <ShowEffect>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationInquiryCompleteTips <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationInquiryCompleteTips cultivationInquiryCompleteTips = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 1, 
						2 => 9, 
						0 => 12, 
						_ => 8, 
					};
					ETTask eTTask = default;
					Action<RectTransform> action = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007f;
						case 5:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((int)((CultivationInquiryCompleteTips)(cultivationInquiryCompleteTips)).Data.StayTime * ExprUtility.Multiply((654786763), (-1431824712))), (ETCancellationToken)(cultivationInquiryCompleteTips._token), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_02f9;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = ((ETTask)(((Animator)(((CultivationInquiryCompleteTipsBase)(cultivationInquiryCompleteTips)).u_ComCultivationInquiryCompleteTipsAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_007f;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02f9;
						case 10:
							action(cultivationInquiryCompleteTips.OwnerRectTransform);
							goto case 6;
						default:
							((CultivationInquiryCompleteTips)(cultivationInquiryCompleteTips)).StopEffect();
							cultivationInquiryCompleteTips._token = new ETCancellationToken();
							eTTask = ((ETTask)(((Animator)(((CultivationInquiryCompleteTipsBase)(cultivationInquiryCompleteTips)).u_ComCultivationInquiryCompleteTipsAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_039d;
						case 0:
						{
							((ETTask)(eTTask)).GetResult();
							Action<RectTransform> onHideAnim = cultivationInquiryCompleteTips._onHideAnim;
							if (onHideAnim == null)
							{
								action = onHideAnim;
								num2 = 6;
							}
							else
							{
								action = onHideAnim;
								num2 = 10;
							}
							continue;
						}
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							num2 = 2;
							continue;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_039d;
						case 11:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((CultivationInquiryCompleteTips)(cultivationInquiryCompleteTips)).ReleaseSelf();
								break;
							}
							IL_007f:
							num2 = 3;
							continue;
							IL_02f9:
							num2 = 0;
							continue;
							IL_039d:
							num2 = 5;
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

		private Action<RectTransform> _onHideAnim;

		private Action<RectTransform> _onRelease;

		private readonly int ProgressTextID = 300576;

		private readonly int NewInquiryTextID = 300577;

		private ETCancellationToken _token;

		public ELeftTopTips SelfEType => (ELeftTopTips)(1);

		public CultivationInquiryCompleteData Data { get; set; }

		public void Reset()
		{
			((GameObject)(((UnityEngine.Component)(OwnerRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		[AsyncStateMachine(typeof(<InitializeData>d__12))]
		public unsafe ETTask InitializeData(LeftTopTipsDataBase data)
		{
			<InitializeData>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowEffect>d__13))]
		public unsafe ETTask ShowEffect()
		{
			<ShowEffect>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void ReleaseSelf()
		{
			int num = 2;
			Action<RectTransform> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					action(OwnerRectTransform);
					return;
				}
				LeftTopTipsPanelManager.ReleaseTipsData((ELeftTopTips)((int)((CultivationInquiryCompleteTips)(this)).SelfEType), (LeftTopTipsDataBase)(((CultivationInquiryCompleteTips)(this)).Data));
				LeftTopTipsPanelManager.ReleaseTips((ELeftTopTips)((int)((CultivationInquiryCompleteTips)(this)).SelfEType), (ILeftTopTipsItem)(this));
				Action<RectTransform> onRelease = _onRelease;
				if (onRelease == null)
				{
					action = onRelease;
					num = 1;
				}
				else
				{
					action = onRelease;
					num = 0;
				}
			}
		}

		private void StopEffect()
		{
			int num = 1;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 2;
				case 2:
					num = 0;
					continue;
				case 0:
					_token = null;
					return;
				}
				ETCancellationToken token = _token;
				if (token == null)
				{
					eTCancellationToken = token;
					num = 2;
				}
				else
				{
					eTCancellationToken = token;
					num = 3;
				}
			}
		}

		public void SetOnHideAnim(Action<RectTransform> onHideAnim)
		{
			_onHideAnim = onHideAnim;
		}

		public void SetOnRelease(Action<RectTransform> onRelease)
		{
			_onRelease = onRelease;
		}

		public void TriggerHideAnimCallback()
		{
			int num = 1;
			Action<RectTransform> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action(OwnerRectTransform);
					return;
				}
				Action<RectTransform> onHideAnim = _onHideAnim;
				if (onHideAnim == null)
				{
					action = onHideAnim;
					num = 2;
				}
				else
				{
					action = onHideAnim;
					num = 0;
				}
			}
		}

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
		}

		protected override void OnDestroy()
		{
		}
	}
}
