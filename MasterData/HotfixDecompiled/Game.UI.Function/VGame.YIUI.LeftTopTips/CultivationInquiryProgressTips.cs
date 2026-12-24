namespace VGame.YIUI.LeftTopTips
{
	public sealed class CultivationInquiryProgressTips : CultivationInquiryProgressTipsBase, ILeftTopTipsItem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InitializeData>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationInquiryProgressTips <>4__this;

			public LeftTopTipsDataBase data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationInquiryProgressTips cultivationInquiryProgressTips = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 3);
					ETTask eTTask = default;
					int num4 = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							((ETTask)(eTTask)).GetResult();
							((CultivationInquiryProgressTips)(cultivationInquiryProgressTips)).Data = (CultivationInquiryProgressData)(data as CultivationInquiryProgressData);
							((GameObject)(((UnityEngine.Component)(cultivationInquiryProgressTips.OwnerRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							((CultivationInquiryProgressTips)(cultivationInquiryProgressTips)).SetProgress((((byte)(0))) != 0);
							if (((CultivationInquiryProgressTips)(cultivationInquiryProgressTips)).Data != null)
							{
								num2 = 7;
								continue;
							}
							goto end_IL_0037;
						case 8:
							num2 = ((num4 >= ((CultivationInquiryProgressTips)(cultivationInquiryProgressTips)).Data.MaxProgress) ? 9 : 4);
							continue;
						case 4:
							((CultivationInquiryProgressTips)(cultivationInquiryProgressTips)).SeMaxProgress((num4));
							num4 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0181;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c8;
						case 2:
							if (num3 >= ((CultivationInquiryProgressTips)(cultivationInquiryProgressTips)).Data.Progress)
							{
								goto end_IL_0037;
							}
							num2 = 0;
							continue;
						case 7:
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0181;
						case 9:
							num3 = ExprUtility.Multiply((-1691519837), (0));
							break;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01c8;
						case 0:
							{
								((CultivationInquiryProgressTips)(cultivationInquiryProgressTips)).SetCompleteProgress((num3));
								num3 += ExprUtility.Xor((-2097817526), (-2097817525));
								break;
							}
							IL_01c8:
							num2 = 6;
							continue;
							IL_0181:
							num2 = 8;
							continue;
						}
						num2 = 2;
						continue;
						end_IL_0037:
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
		private struct <ShowEffect>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationInquiryProgressTips <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationInquiryProgressTips cultivationInquiryProgressTips = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 0, 
						2 => 12, 
						1 => 2, 
						_ => 4, 
					};
					ETTask eTTask = default;
					Action<RectTransform> action = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((CultivationInquiryProgressTips)(cultivationInquiryProgressTips)).StopEffect();
							cultivationInquiryProgressTips._token = new ETCancellationToken();
							eTTask = ((ETTask)(((Animator)(((CultivationInquiryProgressTipsBase)(cultivationInquiryProgressTips)).u_ComCultivationInquiryProgressTipsAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_01e4;
						case 1:
							num2 = 3;
							continue;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e4;
						case 10:
						{
							((ETTask)(eTTask)).GetResult();
							Action<RectTransform> onHideAnim = cultivationInquiryProgressTips._onHideAnim;
							if (onHideAnim == null)
							{
								action = onHideAnim;
								num2 = 1;
							}
							else
							{
								action = onHideAnim;
								num2 = 9;
							}
							continue;
						}
						case 3:
							eTTask = ((ETTask)(((Animator)(((CultivationInquiryProgressTipsBase)(cultivationInquiryProgressTips)).u_ComCultivationInquiryProgressTipsAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_02ec;
						case 9:
							action(cultivationInquiryProgressTips.OwnerRectTransform);
							goto case 1;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02ec;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((ExprUtility.Multiply(((int)((CultivationInquiryProgressTips)(cultivationInquiryProgressTips)).Data.StayTime), (1000))), (ETCancellationToken)(cultivationInquiryProgressTips._token), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_01b0;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b0;
						case 11:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								((CultivationInquiryProgressTips)(cultivationInquiryProgressTips)).ReleaseSelf();
								break;
							}
							IL_01b0:
							num2 = 10;
							continue;
							IL_02ec:
							num2 = 8;
							continue;
							IL_01e4:
							num2 = 7;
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

		private Action<RectTransform> _onHideAnim;

		private Action<RectTransform> _onRelease;

		private List<Transform> _progressTransforms;

		private ETCancellationToken _token;

		public ELeftTopTips SelfEType => (ELeftTopTips)ExprUtility.Multiply((-1691519837), (0));

		public CultivationInquiryProgressData Data { get; set; }

		public void Reset()
		{
			((GameObject)(((UnityEngine.Component)(OwnerRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((CultivationInquiryProgressTips)(this)).SetProgress((((byte)(0))) != 0);
		}

		[AsyncStateMachine(typeof(<InitializeData>d__11))]
		public unsafe ETTask InitializeData(LeftTopTipsDataBase data)
		{
			<InitializeData>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetProgress(bool state)
		{
			switch (0)
			{
			default:
			{
				List<Transform>.Enumerator enumerator = _progressTransforms.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						((GameObject)(((UnityEngine.Component)(enumerator.Current)).gameObject)).SetActive(((state ? ((byte)1) : ((byte)0))) != 0);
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

		private void SeMaxProgress(int index)
		{
			((GameObject)(((UnityEngine.Component)(_progressTransforms[index])).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((GameObject)(((UnityEngine.Component)(((Transform)(_progressTransforms[index])).GetChild((0)))).gameObject)).SetActive((((byte)(1))) != 0);
			((GameObject)(((UnityEngine.Component)(((Transform)(_progressTransforms[index])).GetChild((ExprUtility.Xor((-2097817526), (-2097817525)))))).gameObject)).SetActive((((byte)(0))) != 0);
		}

		private void SetCompleteProgress(int index)
		{
			((GameObject)(((UnityEngine.Component)(((Transform)(_progressTransforms[index])).GetChild((0)))).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Transform)(_progressTransforms[index])).GetChild((1)))).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		[AsyncStateMachine(typeof(<ShowEffect>d__15))]
		public unsafe ETTask ShowEffect()
		{
			<ShowEffect>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void ReleaseSelf()
		{
			int num = 0;
			Action<RectTransform> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					action(OwnerRectTransform);
					return;
				}
				LeftTopTipsPanelManager.ReleaseTipsData((ELeftTopTips)((int)((CultivationInquiryProgressTips)(this)).SelfEType), (LeftTopTipsDataBase)(((CultivationInquiryProgressTips)(this)).Data));
				LeftTopTipsPanelManager.ReleaseTips((ELeftTopTips)((int)((CultivationInquiryProgressTips)(this)).SelfEType), (ILeftTopTipsItem)(this));
				Action<RectTransform> onRelease = _onRelease;
				if (onRelease == null)
				{
					action = onRelease;
					num = 1;
				}
				else
				{
					action = onRelease;
					num = 2;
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
			int num = 2;
			Action<RectTransform> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action(OwnerRectTransform);
					return;
				}
				Action<RectTransform> onHideAnim = _onHideAnim;
				if (onHideAnim == null)
				{
					action = onHideAnim;
					num = 0;
				}
				else
				{
					action = onHideAnim;
					num = 1;
				}
			}
		}

		protected override void Initialize()
		{
			_progressTransforms = new List<Transform>
			{
				((CultivationInquiryProgressTipsBase)(this)).u_ComSectionRectTransform,
				((CultivationInquiryProgressTipsBase)(this)).u_ComSection_1RectTransform,
				((CultivationInquiryProgressTipsBase)(this)).u_ComSection_2RectTransform,
				((CultivationInquiryProgressTipsBase)(this)).u_ComSection_3RectTransform
			};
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
