namespace VGame.YIUI.MyIdol
{
	[PanelEvent]
	public sealed class MyIdolStreamerView : MyIdolStreamerViewBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickAcceptBtnAction>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public MyIdolStreamerView <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolStreamerView myIdolStreamerView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 9 : 3);
					ETTask<StreamerGetLetterResult> awaiter = default;
					StreamerGetLetterResult streamerGetLetterResult = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							awaiter = ((ETTask<StreamerGetLetterResult>)(((MyIdolNetworkComponent)(((MyIdolComponent)(myIdolStreamerView._myIdolComponent)).NetworkComp())).RequestMyIdolStreamerGet())).GetAwaiter();
							if (!((ETTask<StreamerGetLetterResult>)(awaiter)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_016c;
						case 5:
						{
							int num5 = 0;
							int num6 = 0;
							TraceRt.ViewEnter((341243263));
							UIHelper.ShowTips((string)("还不到再次可接收时间"), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							break;
						}
						case 6:
							streamerGetLetterResult = ((ETTask<StreamerGetLetterResult>)(awaiter)).GetResult();
							if (streamerGetLetterResult.Success)
							{
								num2 = 8;
								continue;
							}
							goto IL_00ab;
						case 4:
							if (streamerGetLetterResult.LetterCount <= 0)
							{
								num2 = 1;
								continue;
							}
							break;
						case 8:
							if (streamerGetLetterResult.LetterCount > 0)
							{
								num2 = 7;
								continue;
							}
							goto IL_00ab;
						default:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((-1048512837), (-636274648))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							num2 = (myIdolStreamerView._isAcceptCountdown ? 5 : 0);
							continue;
						case 1:
						{
							((ETTask<StreamGetRewardResult>)(((MyIdolNetworkComponent)(((MyIdolComponent)(((Entity)(YIUIComponent.Instance)).MyIdolComp())).NetworkComp())).RequestMyIdolStreamerReward())).Coroutine();
							string text = Lang.GetText((803017), (((byte)(0))) != 0);
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							int num4 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((19335982));
							UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						case 7:
							((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<MyIdolReceiveSuppportLatterPanel, StreamerGetLetterResult>((streamerGetLetterResult), (EWindowOpenOption)(0)))).Coroutine();
							break;
						case 3:
							awaiter = (ETTask<StreamerGetLetterResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016c;
						case 2:
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							IL_016c:
							num2 = 6;
							continue;
							IL_00ab:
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
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MyIdolStreamerView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolStreamerView myIdolStreamerView = <>4__this;
				bool flag;
				try
				{
					int num2 = num switch
					{
						1 => 7, 
						2 => 9, 
						0 => 4, 
						_ => 8, 
					};
					ETTask eTTask2 = default;
					MyIdolStreamerView myIdolStreamerView2 = default;
					MyIdolStreamerView myIdolStreamerView4 = default;
					object myIdolRunningComponent = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					MyIdolComponent myIdolComponent2 = default;
					while (true)
					{
						MyIdolStreamerView myIdolStreamerView3;
						object obj;
						switch (num2)
						{
						case 7:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cc;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 5:
							myIdolStreamerView3 = myIdolStreamerView2;
							obj = null;
							goto IL_034d;
						case 2:
							myIdolStreamerView4._myIdolRunningComponent = (MyIdolRunningComponent)myIdolRunningComponent;
							((MyIdolStreamerView)(myIdolStreamerView)).SetStreamerName();
							((MyIdolStreamerView)(myIdolStreamerView)).GetSupportLetterTop();
							myIdolStreamerView._hasPendingLetter = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							((MyIdolStreamerView)(myIdolStreamerView)).SetAcceptBtnState();
							eTTask2 = ((ETTask)(((MyIdolStreamerView)(myIdolStreamerView)).RefreshPendingLetterCountAsync())).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00cc;
						case 10:
							((ETTask)(eTTask2)).GetResult();
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<SupportLetterData>)(myIdolStreamerView.dataList), (PooledUIElementCollection<MyIdolSupportLetterItem_1>)(myIdolStreamerView.itemList), (Action<SupportLetterData, MyIdolSupportLetterItem_1, int>)(new Action<SupportLetterData, MyIdolSupportLetterItem_1, int>(myIdolStreamerView.SetDataAction)), (RectTransform)(((MyIdolStreamerViewBase)(myIdolStreamerView)).u_ComMessageListRectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0080;
						default:
							eTTask2 = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00b4;
						case 11:
							myIdolStreamerView3 = myIdolStreamerView2;
							obj = ((MyIdolComponent)(myIdolComponent2)).RunningComp();
							goto IL_034d;
						case 4:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b4;
						case 9:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0080;
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 1:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
						{
							((ETTask)(eTTask2)).GetResult();
							MyIdolComponent myIdolComponent = myIdolStreamerView._myIdolComponent;
							if (myIdolComponent == null)
							{
								myIdolComponent2 = myIdolComponent;
								myIdolStreamerView2 = myIdolStreamerView;
								num2 = 5;
							}
							else
							{
								myIdolComponent2 = myIdolComponent;
								myIdolStreamerView2 = myIdolStreamerView;
								num2 = 11;
							}
							continue;
						}
						case 12:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_034d:
							myIdolRunningComponent = obj;
							myIdolStreamerView4 = myIdolStreamerView3;
							num2 = 2;
							continue;
							IL_00b4:
							num2 = 3;
							continue;
							IL_0080:
							num2 = 12;
							continue;
							IL_00cc:
							num2 = 10;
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
		private struct <RefreshMyIdolDataAsync>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MyIdolStreamerView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolStreamerView myIdolStreamerView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 5);
					MyIdolStreamerView myIdolStreamerView3 = default;
					MyIdolComponent myIdolComponent2 = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					MyIdolStreamerView myIdolStreamerView4 = default;
					object myIdolRunningComponent = default;
					while (true)
					{
						MyIdolStreamerView myIdolStreamerView2;
						object obj;
						switch (num2)
						{
						case 4:
							myIdolStreamerView2 = myIdolStreamerView3;
							obj = ((MyIdolComponent)(myIdolComponent2)).RunningComp();
							goto IL_01b5;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
						{
							MyIdolComponent myIdolComponent = myIdolStreamerView._myIdolComponent;
							if (myIdolComponent == null)
							{
								myIdolComponent2 = myIdolComponent;
								myIdolStreamerView3 = myIdolStreamerView;
								num2 = 1;
							}
							else
							{
								myIdolComponent2 = myIdolComponent;
								myIdolStreamerView3 = myIdolStreamerView;
								num2 = 4;
							}
							continue;
						}
						case 6:
							myIdolStreamerView4._myIdolRunningComponent = (MyIdolRunningComponent)myIdolRunningComponent;
							((MyIdolStreamerView)(myIdolStreamerView)).SetStreamerName();
							((MyIdolStreamerView)(myIdolStreamerView)).GetSupportLetterTop();
							((MyIdolStreamerView)(myIdolStreamerView)).SetAcceptBtnState();
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<SupportLetterData>)(myIdolStreamerView.dataList), (PooledUIElementCollection<MyIdolSupportLetterItem_1>)(myIdolStreamerView.itemList), (Action<SupportLetterData, MyIdolSupportLetterItem_1, int>)(new Action<SupportLetterData, MyIdolSupportLetterItem_1, int>(myIdolStreamerView.SetDataAction)), (RectTransform)(((MyIdolStreamerViewBase)(myIdolStreamerView)).u_ComMessageListRectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0175;
						case 0:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0175;
						case 1:
							myIdolStreamerView2 = myIdolStreamerView3;
							obj = null;
							goto IL_01b5;
						case 3:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_0175:
							num2 = 3;
							continue;
							IL_01b5:
							myIdolRunningComponent = obj;
							myIdolStreamerView4 = myIdolStreamerView2;
							num2 = 6;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshPendingLetterCountAsync>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MyIdolStreamerView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolStreamerView myIdolStreamerView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 2);
					ETTask<StreamerGetLetterResult> eTTask = default;
					StreamerGetLetterResult streamerGetLetterResult = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask<StreamerGetLetterResult>)(((MyIdolNetworkComponent)(((MyIdolComponent)(myIdolStreamerView._myIdolComponent)).NetworkComp())).RequestMyIdolStreamerGet())).GetAwaiter();
							if (!((ETTask<StreamerGetLetterResult>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0162;
						default:
							if (myIdolStreamerView._myIdolComponent == null)
							{
								break;
							}
							num2 = 5;
							continue;
						case 0:
							streamerGetLetterResult = ((ETTask<StreamerGetLetterResult>)(eTTask)).GetResult();
							if (!streamerGetLetterResult.Success)
							{
								break;
							}
							num2 = 1;
							continue;
						case 4:
							myIdolStreamerView._hasPendingLetter = (byte)(0) != 0;
							((MyIdolStreamerView)(myIdolStreamerView)).RefreshAcceptMessageTipsVisible();
							break;
						case 5:
							num2 = (myIdolStreamerView._isAcceptCountdown ? 4 : 3);
							continue;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							eTTask = (ETTask<StreamerGetLetterResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0162;
						case 1:
							{
								myIdolStreamerView._hasPendingLetter = streamerGetLetterResult.LetterCount > ExprUtility.Multiply((-1691519837), (0));
								((MyIdolStreamerView)(myIdolStreamerView)).RefreshAcceptMessageTipsVisible();
								break;
							}
							IL_0162:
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

		private MyIdolComponent _myIdolComponent;

		private PlayerComponent _playerComponent;

		private MyIdolRunningComponent _myIdolRunningComponent;

		private List<SupportLetterData> dataList = new List<SupportLetterData>();

		private PooledUIElementCollection<MyIdolSupportLetterItem_1> itemList;

		private StreamerTextureTransform _streamerTextureTransform;

		private bool _isCountdownRegistered;

		private int _acceptCountdownGuid;

		private bool _isAcceptCountdown;

		private int _countDownTime;

		private const int AcceptEmptyLetterTipsTextId = 803017;

		private bool _hasPendingLetter;

		protected override void Initialize()
		{
			int num = 2;
			MyIdolStreamerView myIdolStreamerView4 = default;
			RectTransform[] array4 = default;
			RectTransform[] array6 = default;
			int num4 = default;
			MyIdolStreamerView myIdolStreamerView7 = default;
			RectTransform[] array12 = default;
			RectTransform[] array11 = default;
			int num7 = default;
			object obj4 = default;
			MyIdolStreamerView myIdolStreamerView6 = default;
			RectTransform[] array8 = default;
			RectTransform[] array10 = default;
			int num6 = default;
			MyIdolStreamerView myIdolStreamerView2 = default;
			RectTransform[] array = default;
			RectTransform[] array2 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				MyIdolStreamerView myIdolStreamerView3;
				RectTransform[] array3;
				RectTransform[] array5;
				int num3;
				object obj2;
				MyIdolStreamerView myIdolStreamerView5;
				RectTransform[] array7;
				RectTransform[] array9;
				int num5;
				object obj3;
				switch (num)
				{
				case 5:
					myIdolStreamerView3 = myIdolStreamerView4;
					array3 = array4;
					array5 = array6;
					num3 = num4;
					obj2 = ((Graphic)(((MyIdolStreamerViewBase)(this)).u_ComMyIdolShadowRawImage_1)).rectTransform;
					goto IL_0227;
				case 3:
				{
					MyIdolStreamerView myIdolStreamerView8 = myIdolStreamerView7;
					RectTransform[] array13 = array12;
					array11[num7] = (RectTransform)obj4;
					int num8 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (!(UnityEngine.Object)(((MyIdolStreamerViewBase)(this)).u_ComMyIdolShadowRawImage_1) != (UnityEngine.Object)(null))
					{
						num4 = num8;
						array6 = array13;
						array4 = array13;
						myIdolStreamerView4 = myIdolStreamerView8;
						num = 0;
					}
					else
					{
						num4 = num8;
						array6 = array13;
						array4 = array13;
						myIdolStreamerView4 = myIdolStreamerView8;
						num = 5;
					}
					continue;
				}
				case 6:
					myIdolStreamerView5 = myIdolStreamerView6;
					array7 = array8;
					array9 = array10;
					num5 = num6;
					obj3 = null;
					goto IL_01ec;
				case 1:
					myIdolStreamerView5 = myIdolStreamerView6;
					array7 = array8;
					array9 = array10;
					num5 = num6;
					obj3 = ((Graphic)(((MyIdolStreamerViewBase)(this)).u_ComMyIdolSketchImgRawImage_1)).rectTransform;
					goto IL_01ec;
				case 0:
					myIdolStreamerView3 = myIdolStreamerView4;
					array3 = array4;
					array5 = array6;
					num3 = num4;
					obj2 = null;
					goto IL_0227;
				case 4:
					{
						MyIdolStreamerView myIdolStreamerView = myIdolStreamerView2;
						RectTransform[] targets = array;
						array2[num2] = (RectTransform)obj;
						myIdolStreamerView._streamerTextureTransform = new StreamerTextureTransform(targets);
						return;
					}
					IL_01ec:
					obj4 = obj3;
					num7 = num5;
					array11 = array9;
					array12 = array7;
					myIdolStreamerView7 = myIdolStreamerView5;
					num = 3;
					continue;
					IL_0227:
					obj = obj2;
					num2 = num3;
					array2 = array5;
					array = array3;
					myIdolStreamerView2 = myIdolStreamerView3;
					num = 4;
					continue;
				}
				_myIdolComponent = ((Entity)(YIUIComponent.Instance)).MyIdolComp();
				_playerComponent = ((Entity)(YIUIComponent.Instance)).PlayerComp();
				EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent<Evt_MyIdolGetReward>((System.Action)(new System.Action(RefreshMyIdolData)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_FoldScreenMetricsChange>)(new Action<Evt_FoldScreenMetricsChange>(OnFoldScreenMetricsChange)), (((byte)(0))) != 0);
				((UnityEngine.Events.UnityEvent)(((Button)(((MyIdolStreamerViewBase)(this)).u_ComAcceptMessageBtnButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventClickAcceptBtnAction)));
				itemList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<MyIdolSupportLetterItem_1>((UIBase)(this));
				RectTransform[] array14 = new RectTransform[2];
				int num9 = 0;
				if (!(UnityEngine.Object)(((MyIdolStreamerViewBase)(this)).u_ComMyIdolSketchImgRawImage_1) != (UnityEngine.Object)(null))
				{
					num6 = num9;
					array10 = array14;
					array8 = array14;
					myIdolStreamerView6 = this;
					num = 6;
				}
				else
				{
					num6 = num9;
					array10 = array14;
					array8 = array14;
					myIdolStreamerView6 = this;
					num = 1;
				}
			}
		}

		protected override void OnClose()
		{
			int num = 0;
			PooledUIElementCollection<MyIdolSupportLetterItem_1> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((PooledUIElementCollection<MyIdolSupportLetterItem_1>)(pooledUIElementCollection)).Clear();
					return;
				}
				PooledUIElementCollection<MyIdolSupportLetterItem_1> pooledUIElementCollection2 = itemList;
				if (pooledUIElementCollection2 == null)
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 2;
				}
				else
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 1;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 7;
			PooledUIElementCollection<MyIdolSupportLetterItem_1> pooledUIElementCollection = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 8:
				{
					((MyIdolStreamerView)(this)).StopAcceptCountdown();
					PooledUIElementCollection<MyIdolSupportLetterItem_1> pooledUIElementCollection2 = itemList;
					if (pooledUIElementCollection2 == null)
					{
						pooledUIElementCollection = pooledUIElementCollection2;
						num = 2;
					}
					else
					{
						pooledUIElementCollection = pooledUIElementCollection2;
						num = 3;
					}
					break;
				}
				case 6:
					obj = null;
					goto IL_00f8;
				case 4:
					eventDispatcherComponent = (EventDispatcherComponent)obj2;
					if (eventDispatcherComponent != null)
					{
						num = 0;
						break;
					}
					goto IL_006f;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 6;
					}
					else
					{
						scene = clientScene;
						num = 5;
					}
					break;
				}
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent<Evt_MyIdolGetReward>((System.Action)(new System.Action(RefreshMyIdolData)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_FoldScreenMetricsChange>)(new Action<Evt_FoldScreenMetricsChange>(OnFoldScreenMetricsChange)));
					goto IL_006f;
				case 5:
					obj = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					goto IL_00f8;
				case 3:
					((PooledUIElementCollection<MyIdolSupportLetterItem_1>)(pooledUIElementCollection)).Dispose();
					goto case 2;
				case 2:
					num = 1;
					break;
				case 1:
					{
						itemList = null;
						return;
					}
					IL_00f8:
					obj2 = obj;
					num = 4;
					break;
					IL_006f:
					num = 8;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__15))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickMoreBtnAction()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<MyIdolMessagePanel>((EWindowOpenOption)(0)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnEventClickAcceptBtnAction>d__17))]
		protected void OnEventClickAcceptBtnAction()
		{
			<OnEventClickAcceptBtnAction>d__17 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		protected override void OnEventClickStreamerTipsAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, RectTransform, string, string>((RectTransform)(((MyIdolStreamerViewBase)(this)).u_ComImg_ExclamationRectTransform), (string)(Lang.GetText((803012), (((byte)(0))) != 0)), (string)(Lang.GetText((803011), (((byte)(0))) != 0)), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		private void OnFoldScreenMetricsChange(Evt_FoldScreenMetricsChange evt)
		{
			int num = 2;
			StreamerTextureTransform streamerTextureTransform = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((StreamerTextureTransform)(streamerTextureTransform)).Reapply();
					return;
				}
				StreamerTextureTransform streamerTextureTransform2 = _streamerTextureTransform;
				if (streamerTextureTransform2 == null)
				{
					streamerTextureTransform = streamerTextureTransform2;
					num = 0;
				}
				else
				{
					streamerTextureTransform = streamerTextureTransform2;
					num = 1;
				}
			}
		}

		private void RefreshMyIdolData()
		{
			((ETTask)(((MyIdolStreamerView)(this)).RefreshMyIdolDataAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<RefreshMyIdolDataAsync>d__21))]
		private unsafe ETTask RefreshMyIdolDataAsync()
		{
			<RefreshMyIdolDataAsync>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void GetSupportLetterTop()
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			List<SupportLetterData> list = default;
			int num4 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 1:
					num = ((num2 < num3) ? 3 : 2);
					break;
				case 5:
					num5 = list.Count;
					goto IL_00ec;
				default:
					num3 = 0;
					dataList.Clear();
					list = ((MyIdolRunningComponent)(_myIdolRunningComponent)).GetSupportLetters();
					if (list.Count < 3)
					{
						num = 5;
						break;
					}
					num5 = 3;
					goto IL_00ec;
				case 4:
					num3 = num4;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0028;
				case 3:
					dataList.Add(list[num2]);
					num2 += 1;
					goto IL_0028;
				case 2:
					{
						bool flag = dataList.Count > 0;
						((GameObject)(((UnityEngine.Component)(((MyIdolStreamerViewBase)(this)).u_ComNoMessageRectTransform)).gameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						((GameObject)(((UnityEngine.Component)(((MyIdolStreamerViewBase)(this)).u_ComHaveMessageRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0028:
					num = 1;
					break;
					IL_00ec:
					num4 = num5;
					num = 4;
					break;
				}
			}
		}

		private void SetDataAction(SupportLetterData data, MyIdolSupportLetterItem_1 item, int arg3)
		{
			if (data != null && item != null)
			{
				switch (0)
				{
				}
				((MyIdolSupportLetterItem_1)(item)).SetSupportLetterData((SupportLetterData)(data), (arg3 + (1)));
			}
		}

		private void SetAcceptBtnState()
		{
			int num = 1;
			MyIdolStreamerView myIdolStreamerView2 = default;
			MyIdolStreamerView myIdolStreamerView3 = default;
			int num3 = default;
			while (true)
			{
				MyIdolStreamerView myIdolStreamerView;
				int num2;
				switch (num)
				{
				case 5:
					myIdolStreamerView = myIdolStreamerView2;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00e2;
				case 4:
					((MyIdolStreamerView)(this)).StartAcceptCountdown();
					goto IL_00bf;
				case 0:
					((MyIdolStreamerViewBase)(myIdolStreamerView3)).ApplyStateAcceptMessage((MyIdolStreamerViewBase.EAcceptMessage)(num3));
					num = ((!_isAcceptCountdown) ? 3 : 4);
					continue;
				case 3:
					((MyIdolStreamerView)(this)).StopAcceptCountdown();
					goto IL_00bf;
				case 2:
					myIdolStreamerView = myIdolStreamerView2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e2;
				case 6:
					{
						((MyIdolStreamerView)(this)).RefreshAcceptMessageTipsVisible();
						return;
					}
					IL_00bf:
					num = 6;
					continue;
					IL_00e2:
					num3 = num2;
					myIdolStreamerView3 = myIdolStreamerView;
					num = 0;
					continue;
				}
				_isAcceptCountdown = ((MyIdolStreamerView)(this)).IsInAcceptCooldown();
				if (!_isAcceptCountdown)
				{
					myIdolStreamerView2 = this;
					num = 2;
				}
				else
				{
					myIdolStreamerView2 = this;
					num = 5;
				}
			}
		}

		[AsyncStateMachine(typeof(<RefreshPendingLetterCountAsync>d__25))]
		private unsafe ETTask RefreshPendingLetterCountAsync()
		{
			<RefreshPendingLetterCountAsync>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshAcceptMessageTipsVisible()
		{
			int num = 0;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject2;
				int num3;
				switch (num)
				{
				case 1:
					gameObject2 = gameObject3;
					num3 = (_hasPendingLetter ? 1 : 0);
					goto IL_00a7;
				default:
					if ((UnityEngine.Object)(((MyIdolStreamerViewBase)(this)).u_ComTips_AcceptMessageRectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 4:
				{
					GameObject gameObject4 = ((UnityEngine.Component)(((MyIdolStreamerViewBase)(this)).u_ComTips_AcceptMessageRectTransform)).gameObject;
					if (!_isAcceptCountdown)
					{
						gameObject3 = gameObject4;
						num = 1;
					}
					else
					{
						gameObject3 = gameObject4;
						num = 2;
					}
					break;
				}
				case 2:
					gameObject2 = gameObject3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a7;
				case 3:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_00a7:
					num2 = num3;
					gameObject = gameObject2;
					num = 3;
					break;
				}
			}
		}

		private bool IsInAcceptCooldown()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((((MyIdolRunningComponent)(_myIdolRunningComponent)).GetLastReceiveTimestamp() > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
				{
					long num2 = ((MyIdolStreamerView)(this)).GetTodayRefreshTimeUnixSeconds();
					return ((MyIdolStreamerView)(this)).GetCurrentServerUnixTimeSeconds() < num2;
				}
				}
			}
		}

		private long GetTodayRefreshTimeUnixSeconds()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((((MyIdolStreamerView)(this)).GetCurrentServerUnixTimeSeconds() <= 0) ? 0 : 2);
					break;
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
				{
					long num2 = ((MyIdolRunningComponent)(_myIdolRunningComponent)).GetLastReceiveTimestamp();
					long num3 = ((MyIdolRunningComponent)(_myIdolRunningComponent)).GetStreamerGetCDSec();
					return num2 + num3;
				}
				}
			}
		}

		private unsafe void StartAcceptCountdown()
		{
			int num = 2;
			CountDownMgr countDownMgr = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					_isCountdownRegistered = (byte)(1) != 0;
					((MyIdolStreamerView)(this)).StopAcceptCountdown();
					long num2 = ExprUtility.Add((((MyIdolRunningComponent)(_myIdolRunningComponent)).GetLastReceiveTimestamp()), (((MyIdolRunningComponent)(_myIdolRunningComponent)).GetStreamerGetCDSec()));
					long num3 = ((MyIdolStreamerView)(this)).GetCurrentServerUnixTimeSeconds();
					_countDownTime = (int)(num2 - num3);
					CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
					if (countDownMgr2 == null)
					{
						countDownMgr = countDownMgr2;
						num = 3;
					}
					else
					{
						countDownMgr = countDownMgr2;
						num = 1;
					}
					break;
				}
				case 3:
					return;
				default:
					if (_isCountdownRegistered)
					{
						return;
					}
					num = 0;
					break;
				case 1:
					((CountDownMgr)(countDownMgr)).Add(ref _acceptCountdownGuid, (_countDownTime), (-690150853), (CountDownMgr.TimerCallback)((CountDownMgr.TimerCallback)((double residueTime, double elapseTime, double totalTime) =>
					{
						((MyIdolStreamerView)(this)).UpdateSupplyDisplay();
					})), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
			}
		}

		private unsafe void StopAcceptCountdown()
		{
			int num = 3;
			CountDownMgr countDownMgr = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					((CountDownMgr)(countDownMgr)).Remove(ref _acceptCountdownGuid);
					goto case 0;
				case 2:
					_isCountdownRegistered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
				CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
				if (countDownMgr2 == null)
				{
					countDownMgr = countDownMgr2;
					num = 0;
				}
				else
				{
					countDownMgr = countDownMgr2;
					num = 1;
				}
			}
		}

		private void UpdateSupplyDisplay()
		{
			int num = 0;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					bool isAcceptCountdown = _isAcceptCountdown;
					((TMP_Text)(((MyIdolStreamerViewBase)(this)).u_ComAcceptTispTxtTextMeshProUGUI)).text = (string)("有新的心意等待接受");
					_isCountdownRegistered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_isAcceptCountdown = (byte)(0) != 0;
					((MyIdolStreamerView)(this)).StopAcceptCountdown();
					if (isAcceptCountdown)
					{
						num = 3;
						break;
					}
					return;
				}
				case 3:
					((ETTask)(((MyIdolStreamerView)(this)).RefreshPendingLetterCountAsync())).Coroutine();
					return;
				default:
					text = ((MyIdolStreamerView)(this)).NextAcceptSupplyDeliveryTime();
					num = (string.IsNullOrEmpty(text) ? 1 : 2);
					break;
				case 2:
					((TMP_Text)(((MyIdolStreamerViewBase)(this)).u_ComAcceptTispTxtTextMeshProUGUI)).text = (string)(ZString.Format((string)("心意正在会集中{0}后可再次接受"), (string)(text)));
					return;
				}
			}
		}

		private string NextAcceptSupplyDeliveryTime()
		{
			int num = 2;
			int num4 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num4 = _countDownTime / (3600);
					num2 = ExprUtility.Divide((_countDownTime % ExprUtility.Multiply((328887379), (87652272))), (60));
					num3 = _countDownTime % 60;
					num = ((num4 > ExprUtility.Multiply((-1691519837), (0))) ? 0 : 3);
					continue;
				case 0:
					return ZString.Format((string)("{0:D2}:{1:D2}:{2:D2}"), (num4), (num2), (num3));
				case 3:
					return ZString.Format((string)("{0:D2}:{1:D2}"), (num2), (num3));
				}
				_countDownTime -= 1;
				if (_countDownTime <= 0)
				{
					return "";
				}
				num = 1;
			}
		}

		private long GetCurrentServerUnixTimeSeconds()
		{
			return (long)((ServerTimeClock)(((ZoneSession)(((Entity)(YIUIComponent.ClientScene)).GetComponent<ZoneSession>())).ServerTimeClock)).GetServerTime();
		}

		private void SetStreamerName()
		{
			int num = 0;
			CStreamerInfo cStreamerInfo = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
				{
					((TMP_Text)(((MyIdolStreamerViewBase)(this)).u_ComStreamerNameTexTextMeshProUGUI)).text = (string)(((PlayerComponent)(_playerComponent)).Name);
					((TMP_Text)(((MyIdolStreamerViewBase)(this)).u_ComSupporTicketTex)).text = (string)("累计收获应援票");
					((TMP_Text)(((MyIdolStreamerViewBase)(this)).u_ComSupporTicketNumText)).text = (string)(((MyIdolRunningComponent)(_myIdolRunningComponent)).GetTotalSupportLetterCount().ToString());
					cfg.ip_character.IPCharacterEnum accountOwner = ((Entity)(YIUIComponent.ClientScene)).PlayerComp().AccountOwner;
					cStreamerInfo = ((TbStreamerInfo)(((Tables)(CfgManager.tables)).TbStreamerInfo)).Get((cfg.ip_character.IPCharacterEnum)((int)accountOwner));
					((ETTask)(((Image)(((MyIdolStreamerViewBase)(this)).u_ComImg_CharacterImage)).SetImageSpriteByIconStr((string)(((CStreamerInfo)(cStreamerInfo)).StreamerIcon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					if (_streamerTextureTransform != null)
					{
						num = 1;
						break;
					}
					obj2 = null;
					goto IL_0132;
				}
				case 1:
					obj2 = ((StreamerTextureTransform)(_streamerTextureTransform)).CreateApplyCallback((CStreamerInfo)(cStreamerInfo));
					goto IL_0132;
				case 2:
					{
						System.Action action = (System.Action)obj;
						VGame.YIUI.TextureLoader.SetTextureByName((RawImage)(((MyIdolStreamerViewBase)(this)).u_ComMyIdolSketchImgRawImage_1), (string)(((CStreamerInfo)(cStreamerInfo)).StreamerTexture), (string)("MyIdolStreamerView"), (((byte)(0))) != 0, (System.Action)(action));
						VGame.YIUI.TextureLoader.SetTextureByName((RawImage)(((MyIdolStreamerViewBase)(this)).u_ComMyIdolShadowRawImage_1), (string)(((CStreamerInfo)(cStreamerInfo)).StreamerTexture), (string)("MyIdolStreamerView"), (((byte)(0))) != 0, (System.Action)(action));
						return;
					}
					IL_0132:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}
	}
}
