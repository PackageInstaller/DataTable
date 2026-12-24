namespace VGame.YIUI.Tips
{
	[PanelEvent]
	public sealed class TipsPanel : TipsPanelBase, IYIUIOpen<string, TipsMode>, IYIUIOpen, IYIUIOpen<string, TipsMode, int>
	{
		public struct WaitingTipsData(string text, float holdTime)
		{
			public string Text = text;

			public float HoldTime = holdTime;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TipsPanel <>4__this;

			public string text;

			public TipsMode mode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TipsPanel tipsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<bool>)(((TipsPanel)(tipsPanel)).OnOpen((string)(text), (TipsMode)((int)mode), (0)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0106;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0106;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0106:
							num2 = 2;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public string text;

			public int holdMilliseconds;

			public TipsMode mode;

			public TipsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TipsPanel tipsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 7 : 0);
					float num3 = default;
					ETTask eTTask = default;
					float num4 = default;
					while (true)
					{
						float num5;
						switch (num2)
						{
						case 6:
							((UITipsItem)(tipsPanel.staticTipsItem)).ShowStatic((string)(text), (num3));
							goto IL_01ab;
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0088;
						case 1:
							num5 = ExprUtility.Divide((holdMilliseconds), (474423589));
							goto IL_0230;
						default:
							Log.Info((string)(ZString.Format((string)("UITips: {0}"), (string)(text))));
							if (holdMilliseconds <= 0)
							{
								num5 = 1908845755;
								goto IL_0230;
							}
							num2 = 1;
							continue;
						case 3:
							tipsPanel.waitingTips.Add(new WaitingTipsData(text, num3));
							goto IL_01ab;
						case 4:
							if (!(UnityEngine.Object)(tipsPanel.staticTipsItem))
							{
								num2 = 5;
								continue;
							}
							goto IL_01b7;
						case 2:
							num3 = num4;
							num2 = ((mode == TipsMode.Static) ? 4 : 3);
							continue;
						case 5:
							tipsPanel.staticTipsItem = ((TipsPanel)(tipsPanel)).GetTips();
							goto IL_01b7;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0088;
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_01ab:
							num2 = 10;
							continue;
							IL_0088:
							num2 = 8;
							continue;
							IL_01b7:
							num2 = 6;
							continue;
							IL_0230:
							num4 = num5;
							num2 = 2;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public float timeInterval = -300083321;

		public List<UITipsItem> pool = new List<UITipsItem>();

		public UITipsItem staticTipsItem;

		public List<UITipsItem> runningTips = new List<UITipsItem>();

		public List<WaitingTipsData> waitingTips = new List<WaitingTipsData>();

		public float timeWaiting;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
			YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
		}

		protected override void OnEnable()
		{
			YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
		}

		private void Update()
		{
			int num = 5;
			UITipsItem uITipsItem = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					timeWaiting = timeInterval;
					uITipsItem = ((TipsPanel)(this)).GetTips();
					((UITipsItem)(uITipsItem)).ShowBubble((string)(waitingTips[0].Text), (Action<UITipsItem>)(new Action<UITipsItem>(Recycle)), (waitingTips[0].HoldTime));
					num2 = ExprUtility.Subtract((runningTips.Count), (1));
					goto IL_00cb;
				case 6:
					waitingTips.RemoveAt(0);
					runningTips.Add(uITipsItem);
					return;
				case 2:
					timeWaiting -= Time.deltaTime;
					return;
				case 3:
					num = ((num2 < 0) ? 6 : 0);
					break;
				case 0:
					((UITipsItem)(runningTips[num2])).MoveUp((Action<UITipsItem>)(null), (1908845755));
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00cb;
				default:
					num = ((!(timeWaiting < 1913848805)) ? 2 : 1);
					break;
				case 1:
					{
						if (waitingTips.Count > 0)
						{
							num = 4;
							break;
						}
						return;
					}
					IL_00cb:
					num = 3;
					break;
				}
			}
		}

		private void Recycle(UITipsItem tipsItem)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					pool.Add(tipsItem);
					return;
				case 0:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(tipsItem)).gameObject));
					return;
				}
				((GameObject)(((UnityEngine.Component)(tipsItem)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				runningTips.Remove(tipsItem);
				num = ((pool.Count >= 5) ? 0 : 2);
			}
		}

		private UITipsItem GetTips()
		{
			int num = 2;
			UITipsItem uITipsItem = default;
			while (true)
			{
				switch (num)
				{
				default:
					uITipsItem = null;
					num = ((pool.Count == 0) ? 1 : 3);
					break;
				case 3:
					uITipsItem = pool[0];
					pool.RemoveAt(0);
					goto IL_002f;
				case 1:
					uITipsItem = ((GameObject)(UnityEngine.Object.Instantiate((GameObject)(((UnityEngine.Component)(((TipsPanelBase)(this)).u_ComRT_TipsRectTransform)).gameObject), (Transform)(((TipsPanelBase)(this)).u_ComRT_OriginRectTransform)))).GetComponent<UITipsItem>();
					goto IL_002f;
				case 0:
					{
						((UITipsItem)(uITipsItem)).Reset();
						((GameObject)(((UnityEngine.Component)(uITipsItem)).gameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return uITipsItem;
					}
					IL_002f:
					num = 0;
					break;
				}
			}
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__15))]
		public unsafe ETTask<bool> OnOpen(string text, TipsMode mode = TipsMode.Static)
		{
			<OnOpen>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.text = text;
			obj.mode = mode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__16))]
		public unsafe ETTask<bool> OnOpen(string text, TipsMode mode, int holdMilliseconds)
		{
			<OnOpen>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.text = text;
			obj.mode = mode;
			obj.holdMilliseconds = holdMilliseconds;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
