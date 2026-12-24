namespace VGame.YIUI.MyIdol
{
	[PanelEvent]
	public sealed class MyIdolPlayerView : MyIdolPlayerViewBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass51_0
		{
			public Evt_MyIdolSendLetter evt;

			public MyIdolPlayerView <>4__this;

			internal void <PlayExperienceAccumulationEffect>b__0(object ui)
			{
				int num = 0;
				MyIdolLevelItem myIdolLevelItem = default;
				while (true)
				{
					switch (num)
					{
					default:
						myIdolLevelItem = ui as MyIdolLevelItem;
						if (myIdolLevelItem != null)
						{
							break;
						}
						return;
					case 1:
						((MyIdolLevelItem)(myIdolLevelItem)).SetData((evt.PrevLevel), (evt.NextLevel), (System.Action)(new System.Action(<>4__this.CloseMyidolLevelPanel)));
						return;
					}
					num = 1;
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass71_0
		{
			public MyIdolPlayerView <>4__this;

			public CanvasGroup canvasGroup;

			internal void <ShowSwipeTips>b__0()
			{
				((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(<>4__this)).u_ComBot_TipsRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((CanvasGroup)(canvasGroup)).alpha = (1908845755);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MyIdolPlayerView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolPlayerView myIdolPlayerView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 8 : 5);
					MyIdolPlayerView myIdolPlayerView6 = default;
					ETTask eTTask = default;
					MyIdolComponent myIdolComponent = default;
					MyIdolPlayerView myIdolPlayerView4 = default;
					MyIdolPlayerView myIdolPlayerView7 = default;
					object myIdolRunningComponent = default;
					MyIdolPlayerView myIdolPlayerView9 = default;
					MyIdolPlayerView myIdolPlayerView10 = default;
					int isMute = default;
					MyIdolPlayerView myIdolPlayerView2 = default;
					int num3 = default;
					while (true)
					{
						MyIdolPlayerView myIdolPlayerView5;
						int num4;
						MyIdolPlayerView myIdolPlayerView8;
						int num5;
						MyIdolPlayerView myIdolPlayerView3;
						object obj;
						switch (num2)
						{
						case 12:
							myIdolPlayerView5 = myIdolPlayerView6;
							num4 = 0;
							goto IL_022c;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01b8;
						case 6:
						{
							((ETTask)(eTTask)).GetResult();
							MyIdolComponent myIdolComponent2 = myIdolPlayerView._myIdolComponent;
							if (myIdolComponent2 == null)
							{
								myIdolComponent = myIdolComponent2;
								myIdolPlayerView4 = myIdolPlayerView;
								num2 = 4;
							}
							else
							{
								myIdolComponent = myIdolComponent2;
								myIdolPlayerView4 = myIdolPlayerView;
								num2 = 7;
							}
							continue;
						}
						case 11:
							myIdolPlayerView7._myIdolRunningComponent = (MyIdolRunningComponent)myIdolRunningComponent;
							if (myIdolPlayerView._myIdolRunningComponent != null)
							{
								myIdolPlayerView6 = myIdolPlayerView;
								num2 = 9;
							}
							else
							{
								myIdolPlayerView6 = myIdolPlayerView;
								num2 = 12;
							}
							continue;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							myIdolPlayerView8 = myIdolPlayerView9;
							num5 = 0;
							goto IL_0258;
						case 3:
							myIdolPlayerView10.isMute = (byte)isMute != 0;
							if (!myIdolPlayerView.isMute)
							{
								myIdolPlayerView9 = myIdolPlayerView;
								num2 = 10;
							}
							else
							{
								myIdolPlayerView9 = myIdolPlayerView;
								num2 = 0;
							}
							continue;
						case 0:
							myIdolPlayerView8 = myIdolPlayerView9;
							num5 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0258;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b8;
						case 7:
							myIdolPlayerView3 = myIdolPlayerView4;
							obj = ((MyIdolComponent)(myIdolComponent)).RunningComp();
							goto IL_0200;
						case 9:
							myIdolPlayerView5 = myIdolPlayerView6;
							num4 = (((MyIdolRunningComponent)(myIdolPlayerView._myIdolRunningComponent)).TryGetVideoMuteResult() ? 1 : 0);
							goto IL_022c;
						case 4:
							myIdolPlayerView3 = myIdolPlayerView4;
							obj = null;
							goto IL_0200;
						case 2:
							{
								((MyIdolPlayerViewBase)(myIdolPlayerView2)).ApplyStateSwitchIcon((MyIdolPlayerViewBase.ESwitchIcon)(num3));
								((MyIdolPlayerView)(myIdolPlayerView)).RefreshPlayerInfo();
								((MyIdolPlayerView)(myIdolPlayerView)).ApplyVideoMute();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0200:
							myIdolRunningComponent = obj;
							myIdolPlayerView7 = myIdolPlayerView3;
							num2 = 11;
							continue;
							IL_01b8:
							num2 = 6;
							continue;
							IL_0258:
							num3 = num5;
							myIdolPlayerView2 = myIdolPlayerView8;
							num2 = 2;
							continue;
							IL_022c:
							isMute = num4;
							myIdolPlayerView10 = myIdolPlayerView5;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayByAnimEventHide>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MyIdolPlayerView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolPlayerView myIdolPlayerView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((MyIdolPlayerView)(myIdolPlayerView)).CancelSwitchSequence();
							eTTask = ((ETTask)(((MyIdolPlayerView)(myIdolPlayerView)).<>n__0())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00de;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00de;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00de:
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
		private struct <PlaySwitchSequenceAsync>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MyIdolPlayerView <>4__this;

			private int <version>5__2;

			private ETTask <settle>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolPlayerView myIdolPlayerView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 10 : 8);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							myIdolPlayerView._isOldPlaying = (byte)(0) != 0;
							((MyIdolPlayerView)(myIdolPlayerView)).ApplyPresentation();
							eTTask = ((ETTask)(((UIAnimationAdapter)(myIdolPlayerView.uIAnimationAdapter)).Play((string)("UI_MyIdolPanel_Switch_New"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_02ae;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02ae;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0264;
						case 14:
							<version>5__2 = (myIdolPlayerView._switchVersion += ExprUtility.Xor((-2097817526), (-2097817525)));
							((MyIdolPlayerView)(myIdolPlayerView)).CompleteSwitchSettle((ETTask)(null));
							<settle>5__3 = ETTask.Create((((byte)(0))) != 0);
							myIdolPlayerView._switchSettleTask = <settle>5__3;
							myIdolPlayerView._isOldPlaying = (byte)(1) != 0;
							eTTask = ((ETTask)(((UIAnimationAdapter)(myIdolPlayerView.uIAnimationAdapter)).Play((string)("UI_MyIdolPanel_Switch_Old"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0264;
						case 13:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							if (!((GameObject)(myIdolPlayerView.OwnerGameObject)).activeInHierarchy)
							{
								goto IL_031e;
							}
							num2 = 5;
							continue;
						case 1:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 == myIdolPlayerView._switchVersion)
							{
								num2 = 7;
								continue;
							}
							goto IL_0376;
						case 7:
							if (!(UnityEngine.Object)(myIdolPlayerView.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								num2 = 9;
								continue;
							}
							goto IL_0376;
						case 6:
							((MyIdolPlayerView)(myIdolPlayerView)).CompleteSwitchSettle((ETTask)(<settle>5__3));
							break;
						case 0:
							if (!(UnityEngine.Object)(myIdolPlayerView.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								num2 = 4;
								continue;
							}
							goto IL_031e;
						case 2:
							((MyIdolPlayerView)(myIdolPlayerView)).CompleteSwitchSettle((ETTask)(<settle>5__3));
							break;
						case 12:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 == myIdolPlayerView._switchVersion)
							{
								num2 = 0;
								continue;
							}
							goto IL_031e;
						default:
							num2 = ((num != (1)) ? 14 : 11);
							continue;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							{
								((ETTask)(((UIAnimationAdapter)(myIdolPlayerView.uIAnimationAdapter)).Play((string)("UI_MyIdolPanel_Loop"), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
								((MyIdolPlayerView)(myIdolPlayerView)).CompleteSwitchSettle((ETTask)(<settle>5__3));
								break;
							}
							IL_02ae:
							num2 = 12;
							continue;
							IL_0264:
							num2 = 1;
							continue;
							IL_0376:
							num2 = 6;
							continue;
							IL_031e:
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
					<settle>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<settle>5__3 = null;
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
		private struct <WaitSwitchSettledAsync>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MyIdolPlayerView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolPlayerView myIdolPlayerView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					ETTask switchSettleTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0084;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								eTTask = ((ETTask)(switchSettleTask)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_0084;
							}
							IL_0084:
							num2 = 2;
							continue;
						}
						myIdolPlayerView._closing = (byte)(1) != 0;
						switchSettleTask = myIdolPlayerView._switchSettleTask;
						if (switchSettleTask != null)
						{
							num2 = 1;
							continue;
						}
						break;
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

		private MyIdolComponent _myIdolComponent;

		private PlayerComponent _playerComponent;

		private MyIdolRunningComponent _myIdolRunningComponent;

		private StreamerTextureTransform _playerTextureTransform;

		private StreamerTextureTransform _silhouetteTextureTransform;

		private FollowIdolData _curShowIdolDtata;

		private bool isMute;

		private int _curShowVideoIndex;

		private int _lastShowIdolCharacterIP;

		private int _switchVersion;

		private bool _isOldPlaying;

		private ETTask _switchSettleTask;

		private bool _closing;

		private string[] weekNames;

		private YIUILoopScroll<string, MyidolVideoItem> _videoLoopScroll;

		private List<ShortVideoCriMovieAgent> _videoAgents;

		private bool _isVideoDragging;

		private bool _videosStoppedByDisable;

		private const string AgentsParentName = "VideoPlayerAgents";

		private const string AgentsPreName = "VideoPlayerAgent_";

		private const string SwitchOldClipName = "UI_MyIdolPanel_Switch_Old";

		private const string SwitchNewClipName = "UI_MyIdolPanel_Switch_New";

		private const string LoopClipName = "UI_MyIdolPanel_Loop";

		private Transform AgentsParent;

		private int _dragTargetVideoIndex;

		protected override void Initialize()
		{
			int num = 1;
			MyIdolPlayerView myIdolPlayerView6 = default;
			RectTransform[] array10 = default;
			RectTransform[] array9 = default;
			int num6 = default;
			MyIdolPlayerView myIdolPlayerView8 = default;
			RectTransform[] array13 = default;
			RectTransform[] array14 = default;
			int num8 = default;
			MyIdolPlayerView myIdolPlayerView3 = default;
			RectTransform[] array6 = default;
			RectTransform[] array4 = default;
			int num3 = default;
			object obj2 = default;
			MyIdolPlayerView myIdolPlayerView2 = default;
			RectTransform[] array = default;
			RectTransform[] array2 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				MyIdolPlayerView myIdolPlayerView7;
				RectTransform[] array11;
				RectTransform[] array12;
				int num7;
				object obj4;
				MyIdolPlayerView myIdolPlayerView4;
				RectTransform[] array7;
				RectTransform[] array5;
				int num4;
				object obj3;
				switch (num)
				{
				case 0:
					myIdolPlayerView7 = myIdolPlayerView6;
					array11 = array10;
					array12 = array9;
					num7 = num6;
					obj4 = null;
					goto IL_03b5;
				case 5:
				{
					_videoLoopScroll = new YIUILoopScroll<string, MyidolVideoItem>(((MyIdolPlayerViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, OnVideoItemRefresh);
					UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect loopScrollRect = ((YIUILoopScroll<string, MyidolVideoItem>)(_videoLoopScroll)).GetScrollRect();
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).SetOnBeginDragCB((Action<PointerEventData>)(new Action<PointerEventData>(OnVideoBeginDrag)));
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).SetOnEndDragCB((Action<PointerEventData>)(new Action<PointerEventData>(OnVideoEndDrag)));
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).SetOnDragCB((Action<PointerEventData>)(new Action<PointerEventData>(OnVideoDrag)));
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).SetOnScrollToCB((Action<Vector2>)(new Action<Vector2>(OnVideoScrollTo)));
					goto IL_034f;
				}
				case 2:
					myIdolPlayerView4 = myIdolPlayerView8;
					array7 = array13;
					array5 = array14;
					num4 = num8;
					obj3 = ((Graphic)(((MyIdolPlayerViewBase)(this)).u_ComMyIdolSketchImgRawImage)).rectTransform;
					goto IL_037a;
				case 3:
					myIdolPlayerView4 = myIdolPlayerView8;
					array7 = array13;
					array5 = array14;
					num4 = num8;
					obj3 = null;
					goto IL_037a;
				case 8:
					myIdolPlayerView7 = myIdolPlayerView6;
					array11 = array10;
					array12 = array9;
					num7 = num6;
					obj4 = ((Graphic)(((MyIdolPlayerViewBase)(this)).u_ComMyIdolShadowRawImage)).rectTransform;
					goto IL_03b5;
				case 4:
				{
					MyIdolPlayerView myIdolPlayerView5 = myIdolPlayerView3;
					RectTransform[] array8 = array6;
					array4[num3] = (RectTransform)obj2;
					int num5 = 1;
					if (!(UnityEngine.Object)(((MyIdolPlayerViewBase)(this)).u_ComMyIdolShadowRawImage) != (UnityEngine.Object)(null))
					{
						num6 = num5;
						array9 = array8;
						array10 = array8;
						myIdolPlayerView6 = myIdolPlayerView5;
						num = 0;
					}
					else
					{
						num6 = num5;
						array9 = array8;
						array10 = array8;
						myIdolPlayerView6 = myIdolPlayerView5;
						num = 8;
					}
					continue;
				}
				case 7:
				{
					MyIdolPlayerView myIdolPlayerView = myIdolPlayerView2;
					RectTransform[] targets = array;
					array2[num2] = (RectTransform)obj;
					myIdolPlayerView._playerTextureTransform = new StreamerTextureTransform(targets);
					RectTransform[] array3 = new RectTransform[1];
					array3[ExprUtility.Multiply((-1691519837), (0))] = ((MyIdolPlayerViewBase)(this)).u_ComMyIdolSketchImg_silhouetteRectTransform;
					_silhouetteTextureTransform = new StreamerTextureTransform(array3);
					if ((UnityEngine.Object)(((MyIdolPlayerViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_034f;
				}
				case 6:
					{
						((TMP_Text)(((MyIdolPlayerViewBase)(this)).u_ComPlayerNameTexTextMeshProUGUI_1)).text = (string)(Lang.GetText((ExprUtility.Multiply((1220078255), (1587697867))), (((byte)(0))) != 0));
						((TMP_Text)(((MyIdolPlayerViewBase)(this)).u_ComNoMyIdolTipsTextMeshProUGUI)).text = (string)(Lang.GetText((525020416 ^ 0x1F476DC7), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
						((TMP_Text)(((MyIdolPlayerViewBase)(this)).u_ComTxt_Deco_1TextMeshProUGUI)).text = (string)(Lang.GetText((803016), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
						return;
					}
					IL_037a:
					obj2 = obj3;
					num3 = num4;
					array4 = array5;
					array6 = array7;
					myIdolPlayerView3 = myIdolPlayerView4;
					num = 4;
					continue;
					IL_034f:
					num = 6;
					continue;
					IL_03b5:
					obj = obj4;
					num2 = num7;
					array2 = array12;
					array = array11;
					myIdolPlayerView2 = myIdolPlayerView7;
					num = 7;
					continue;
				}
				_myIdolComponent = ((Entity)(YIUIComponent.Instance)).MyIdolComp();
				_playerComponent = ((Entity)(YIUIComponent.Instance)).PlayerComp();
				EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_MyIdolFollow>)(new Action<Evt_MyIdolFollow>(RefreshMyIdolFollowList)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_MyIdolSendLetter>)(new Action<Evt_MyIdolSendLetter>(PlayExperienceAccumulationEffect)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_MyIdolReplaceShow>)(new Action<Evt_MyIdolReplaceShow>(ReplaceShowIdol)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_MyIdolWearMedal>)(new Action<Evt_MyIdolWearMedal>(RefreshWearMedal)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_FoldScreenMetricsChange>)(new Action<Evt_FoldScreenMetricsChange>(OnFoldScreenMetricsChange)), (((byte)(0))) != 0);
				((UnityEngine.Events.UnityEvent)(((Button)(((MyIdolPlayerViewBase)(this)).u_ComImg_IconUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(ClickHelp)));
				((UnityEngine.Events.UnityEvent)(((Button)(((MyIdolPlayerViewBase)(this)).u_ComBtn_SetupUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(ClickOpenFollowPanel)));
				RectTransform[] array15 = new RectTransform[2];
				int num9 = 0;
				if (!(UnityEngine.Object)(((MyIdolPlayerViewBase)(this)).u_ComMyIdolSketchImgRawImage) != (UnityEngine.Object)(null))
				{
					num8 = num9;
					array14 = array15;
					array13 = array15;
					myIdolPlayerView8 = this;
					num = 3;
				}
				else
				{
					num8 = num9;
					array14 = array15;
					array13 = array15;
					myIdolPlayerView8 = this;
					num = 2;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					eventDispatcherComponent = (EventDispatcherComponent)obj2;
					if (eventDispatcherComponent != null)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					obj = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					break;
				case 2:
					obj = null;
					break;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 2;
					}
					else
					{
						scene = clientScene;
						num = 3;
					}
					continue;
				}
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_MyIdolFollow>)(new Action<Evt_MyIdolFollow>(RefreshMyIdolFollowList)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_MyIdolSendLetter>)(new Action<Evt_MyIdolSendLetter>(PlayExperienceAccumulationEffect)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_MyIdolReplaceShow>)(new Action<Evt_MyIdolReplaceShow>(ReplaceShowIdol)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_MyIdolWearMedal>)(new Action<Evt_MyIdolWearMedal>(RefreshWearMedal)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_FoldScreenMetricsChange>)(new Action<Evt_FoldScreenMetricsChange>(OnFoldScreenMetricsChange)));
					return;
				}
				obj2 = obj;
				num = 0;
			}
		}

		protected override void OnDisable()
		{
			_isVideoDragging = (byte)(0) != 0;
			((MyIdolPlayerView)(this)).CancelSwitchSequence();
			_videosStoppedByDisable = _videoAgents.Count > 0;
			((MyIdolPlayerView)(this)).StopAllVideos();
		}

		protected override void OnEnable()
		{
			int num = 3;
			ShortVideoCriMovieAgent shortVideoCriMovieAgent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((ShortVideoCriMovieAgent)(shortVideoCriMovieAgent)).CanPlay())
					{
						num = 5;
						break;
					}
					return;
				case 0:
					shortVideoCriMovieAgent = _videoAgents[_curShowVideoIndex];
					if ((UnityEngine.Object)(shortVideoCriMovieAgent) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 5:
					((ShortVideoCriMovieAgent)(shortVideoCriMovieAgent)).Play();
					return;
				case 6:
					num = ((!_videosStoppedByDisable) ? 2 : 4);
					break;
				default:
					_closing = (byte)(0) != 0;
					if (_curShowVideoIndex < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 1;
					break;
				case 1:
					if (_curShowVideoIndex >= _videoAgents.Count)
					{
						return;
					}
					num = 0;
					break;
				case 4:
					_videosStoppedByDisable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((MyIdolPlayerView)(this)).ReloadVideo((_curShowVideoIndex));
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__29))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickMuteBtnAction()
		{
			int num = 3;
			MyIdolPlayerView myIdolPlayerView3 = default;
			MyIdolPlayerView myIdolPlayerView = default;
			int num2 = default;
			while (true)
			{
				MyIdolPlayerView myIdolPlayerView2;
				int num3;
				switch (num)
				{
				case 0:
					myIdolPlayerView2 = myIdolPlayerView3;
					num3 = 1;
					goto IL_00a7;
				case 1:
					myIdolPlayerView2 = myIdolPlayerView3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a7;
				case 2:
					{
						((MyIdolPlayerViewBase)(myIdolPlayerView)).ApplyStateSwitchIcon((MyIdolPlayerViewBase.ESwitchIcon)(num2));
						((MyIdolPlayerView)(this)).ApplyVideoMute();
						return;
					}
					IL_00a7:
					num2 = num3;
					myIdolPlayerView = myIdolPlayerView2;
					num = 2;
					continue;
				}
				isMute = (isMute ? 1 : 0) == 0;
				((MyIdolRunningComponent)(((MyIdolComponent)(_myIdolComponent)).RunningComp())).SetVideoMuteResult(((isMute ? ((byte)1) : ((byte)0))) != 0);
				if (!isMute)
				{
					myIdolPlayerView3 = this;
					num = 1;
				}
				else
				{
					myIdolPlayerView3 = this;
					num = 0;
				}
			}
		}

		protected override void OnEventClickLastVideoBtnAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_curShowVideoIndex > 0)
					{
						break;
					}
					return;
				case 0:
					((MyIdolPlayerView)(this)).SwitchToVideo((ExprUtility.Subtract((_curShowVideoIndex), (ExprUtility.Xor((-2097817526), (-2097817525))))));
					return;
				}
				num = 0;
			}
		}

		protected override void OnEventClickNextVideoBtnAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((MyIdolPlayerView)(this)).SwitchToVideo((_curShowVideoIndex + (1)));
					return;
				}
				if (_curShowVideoIndex < ExprUtility.Subtract((_videoAgents.Count), (1)))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnEventClickFansMedalAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<MyIdolMedalPanel>((EWindowOpenOption)(0)))).Coroutine();
		}

		protected override void OnEventClickGiveSupportLatterAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<MyIdolVotingPanel, FollowIdolData>((FollowIdolData)(_curShowIdolDtata), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		protected void ClickHelp()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
			{
				target = ((MyIdolPlayerViewBase)(this)).u_ComImg_IconRectTransform,
				desc = Lang.GetText((803005), (((byte)(0))) != 0),
				title = Lang.GetText((803004), (((byte)(0))) != 0),
				corner = (TipsAlignCorner)2,
				dir = (TipsAlignDir)2,
				pivotOnVisualCorner = ((byte)(1) != 0),
				offset = new Vector2(1913848805, -1148162845)
			}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		protected void ClickOpenFollowPanel()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<MyIdolFollowPanel>((EWindowOpenOption)(0)))).Coroutine();
		}

		private void RefreshPlayerInfo()
		{
			((MyIdolPlayerView)(this)).SetPlayerLevelAndNowExp();
			((MyIdolPlayerView)(this)).SetAttentionStreamerList();
			((MyIdolPlayerView)(this)).SetIdolSketchAndVideo((((byte)(0))) != 0);
		}

		private void RefreshMyIdolFollowList(Evt_MyIdolFollow evt)
		{
			((MyIdolPlayerView)(this)).SetAttentionStreamerList();
			((MyIdolPlayerView)(this)).SetIdolSketchAndVideo((((byte)(1))) != 0);
			((MyIdolPlayerView)(this)).SetPlayerLevelAndNowExp();
		}

		private void OnFoldScreenMetricsChange(Evt_FoldScreenMetricsChange evt)
		{
			int num = 3;
			StreamerTextureTransform streamerTextureTransform2 = default;
			StreamerTextureTransform streamerTextureTransform = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((StreamerTextureTransform)(streamerTextureTransform2)).Reapply();
					goto case 1;
				case 1:
					num = 5;
					break;
				default:
				{
					StreamerTextureTransform playerTextureTransform = _playerTextureTransform;
					if (playerTextureTransform == null)
					{
						streamerTextureTransform2 = playerTextureTransform;
						num = 1;
					}
					else
					{
						streamerTextureTransform2 = playerTextureTransform;
						num = 4;
					}
					break;
				}
				case 5:
				{
					StreamerTextureTransform silhouetteTextureTransform = _silhouetteTextureTransform;
					if (silhouetteTextureTransform == null)
					{
						streamerTextureTransform = silhouetteTextureTransform;
						num = 0;
					}
					else
					{
						streamerTextureTransform = silhouetteTextureTransform;
						num = 2;
					}
					break;
				}
				case 0:
					return;
				case 2:
					((StreamerTextureTransform)(streamerTextureTransform)).Reapply();
					return;
				}
			}
		}

		private void SetIdolSketchAndVideo(bool allowSwitch)
		{
			int num = 3;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 2:
					num = ((_curShowIdolDtata != null) ? 9 : 6);
					break;
				case 10:
					((MyIdolPlayerView)(this)).ApplyPresentation();
					return;
				case 1:
					((ETTask)(((MyIdolPlayerView)(this)).PlaySwitchSequenceAsync())).Coroutine();
					return;
				case 11:
					if ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00cb;
				default:
					if (_closing)
					{
						return;
					}
					num = 5;
					break;
				case 4:
					if (((GameObject)(OwnerGameObject)).activeInHierarchy)
					{
						num = 1;
						break;
					}
					goto IL_00cb;
				case 5:
					if (!_isOldPlaying)
					{
						num = 2;
						break;
					}
					return;
				case 6:
					num4 = 0;
					goto IL_0174;
				case 9:
					num4 = (int)_curShowIdolDtata.CharacterIP;
					goto IL_0174;
				case 0:
				{
					int num2 = num3;
					if (_lastShowIdolCharacterIP != num2)
					{
						if (allowSwitch)
						{
							num = 7;
							break;
						}
						goto IL_00cb;
					}
					num = 10;
					break;
				}
				case 7:
					if ((UnityEngine.Object)(uIAnimationAdapter) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_00cb;
				case 8:
					{
						((MyIdolPlayerView)(this)).ApplyPresentation();
						return;
					}
					IL_0174:
					num3 = num4;
					num = 0;
					break;
					IL_00cb:
					num = 8;
					break;
				}
			}
		}

		private void ApplyPresentation()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_curShowIdolDtata != null) ? 1 : 2);
					break;
				case 2:
					((MyIdolPlayerView)(this)).ApplyEmptyPresentation();
					return;
				case 1:
					((MyIdolPlayerView)(this)).ApplyIdolPresentation();
					return;
				}
			}
		}

		private void ApplyEmptyPresentation()
		{
			int num = 6;
			YIUILoopScroll<string, MyidolVideoItem> yIUILoopScroll = default;
			object obj2 = default;
			CStreamerInfo cStreamerInfo = default;
			StreamerTextureTransform streamerTextureTransform = default;
			List<cfg.ip_character.IPCharacterEnum> list = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					((YIUILoopScroll<string, MyidolVideoItem>)(yIUILoopScroll)).SetDataRefresh((IList<string>)(new List<string>()));
					goto case 1;
				case 9:
				{
					System.Action action = (System.Action)obj2;
					VGame.YIUI.TextureLoader.SetTextureByName((RawImage)(((MyIdolPlayerViewBase)(this)).u_ComMyIdolSketchImg_silhouetteRawImage), (string)(((CStreamerInfo)(cStreamerInfo)).StreamerTexture), (string)("MyIdolPlayerView"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (System.Action)(action));
					return;
				}
				case 8:
					obj = ((StreamerTextureTransform)(_silhouetteTextureTransform)).CreateApplyCallback((CStreamerInfo)(cStreamerInfo));
					goto IL_031a;
				case 3:
				{
					StreamerTextureTransform silhouetteTextureTransform = _silhouetteTextureTransform;
					if (silhouetteTextureTransform == null)
					{
						streamerTextureTransform = silhouetteTextureTransform;
						num = 5;
					}
					else
					{
						streamerTextureTransform = silhouetteTextureTransform;
						num = 7;
					}
					continue;
				}
				case 5:
					return;
				case 1:
					num = 2;
					continue;
				case 2:
					list = ((MyIdolRunningComponent)(_myIdolRunningComponent)).GetCanFollowIdols();
					num = ((list.Count > 0) ? 0 : 3);
					continue;
				case 0:
				{
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = list[UnityEngine.Random.Range((ExprUtility.Multiply((-1691519837), (0))), (list.Count))];
					cStreamerInfo = ((TbStreamerInfo)(((Tables)(CfgManager.tables)).TbStreamerInfo)).Get((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
					if (_silhouetteTextureTransform == null)
					{
						obj = null;
						goto IL_031a;
					}
					num = 8;
					continue;
				}
				case 7:
					{
						((StreamerTextureTransform)(streamerTextureTransform)).Reset();
						return;
					}
					IL_031a:
					obj2 = obj;
					num = 9;
					continue;
				}
				((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComShowdolInfoRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComMyIdolSketchImg_silhouetteRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComMyIdolSketchImgRawImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComMyIdolShadowRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComBot_TipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				((MyIdolPlayerView)(this)).DestroyVideoAgents();
				_curShowVideoIndex = -1;
				_lastShowIdolCharacterIP = ExprUtility.Multiply((-1691519837), (0));
				((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComMaskRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
				((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComMaskRectTransform_1)).gameObject)).SetActive((((byte)(1))) != 0);
				YIUILoopScroll<string, MyidolVideoItem> videoLoopScroll = _videoLoopScroll;
				if (videoLoopScroll == null)
				{
					yIUILoopScroll = videoLoopScroll;
					num = 1;
				}
				else
				{
					yIUILoopScroll = videoLoopScroll;
					num = 4;
				}
			}
		}

		private void ApplyIdolPresentation()
		{
			int num = 11;
			GameObject gameObject7 = default;
			bool flag = default;
			int num8 = default;
			GameObject gameObject3 = default;
			GameObject gameObject5 = default;
			int num5 = default;
			CStreamerInfo cStreamerInfo = default;
			MyIdolPlayerView myIdolPlayerView2 = default;
			object obj2 = default;
			GameObject gameObject = default;
			int num3 = default;
			MyIdolPlayerView myIdolPlayerView3 = default;
			int curShowVideoIndex = default;
			while (true)
			{
				GameObject gameObject6;
				int num6;
				GameObject gameObject4;
				int num4;
				object obj;
				int num7;
				MyIdolPlayerView myIdolPlayerView;
				int num2;
				switch (num)
				{
				case 19:
					gameObject6 = gameObject7;
					num6 = ((((_curShowVideoIndex > 0) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0586;
				default:
					num = ((_curShowIdolDtata == null) ? 3 : 10);
					break;
				case 7:
					flag = (byte)num8 != 0;
					((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComShowdolInfoRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComMyIdolSketchImg_silhouetteRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComMyIdolSketchImgRawImage)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComMyIdolShadowRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					if (_curShowIdolDtata != null)
					{
						num = 2;
						break;
					}
					return;
				case 15:
					gameObject4 = gameObject3;
					num4 = 1;
					goto IL_05b2;
				case 9:
					((GameObject)(gameObject5)).SetActive((((byte)num5)) != 0);
					if (_playerTextureTransform != null)
					{
						num = 5;
						break;
					}
					obj = null;
					goto IL_05c2;
				case 12:
					gameObject4 = gameObject3;
					num4 = ((((_curShowVideoIndex < ExprUtility.Subtract((((CStreamerInfo)(cStreamerInfo)).VideoList.Count), (1))) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_05b2;
				case 0:
					((MyIdolPlayerView)(this)).InitVideoLoopScroll((CStreamerInfo)(cStreamerInfo));
					return;
				case 17:
				{
					GameObject gameObject8 = ((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComMaskRectTransform)).gameObject;
					if (((CStreamerInfo)(cStreamerInfo)).VideoList.Count > (1))
					{
						gameObject7 = gameObject8;
						num = 19;
					}
					else
					{
						gameObject7 = gameObject8;
						num = 6;
					}
					break;
				}
				case 2:
					((MyIdolPlayerView)(this)).SetAvatarStatus();
					cStreamerInfo = ((TbStreamerInfo)(((Tables)(CfgManager.tables)).TbStreamerInfo)).Get((cfg.ip_character.IPCharacterEnum)((int)_curShowIdolDtata.CharacterIP));
					num = (flag ? 14 : 18);
					break;
				case 3:
					num7 = 0;
					goto IL_0530;
				case 4:
					myIdolPlayerView = myIdolPlayerView2;
					num2 = _curShowVideoIndex;
					goto IL_055a;
				case 10:
					num7 = ((_lastShowIdolCharacterIP == (int)_curShowIdolDtata.CharacterIP) ? 1 : 0);
					goto IL_0530;
				case 18:
					_curShowVideoIndex = ExprUtility.Multiply((-1691519837), (0));
					_lastShowIdolCharacterIP = (int)_curShowIdolDtata.CharacterIP;
					goto IL_0060;
				case 13:
				{
					System.Action action = (System.Action)obj2;
					VGame.YIUI.TextureLoader.SetTextureByName((RawImage)(((MyIdolPlayerViewBase)(this)).u_ComMyIdolSketchImgRawImage), (string)(((CStreamerInfo)(cStreamerInfo)).StreamerTexture), (string)("MyIdolPlayerView"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (System.Action)(action));
					VGame.YIUI.TextureLoader.SetTextureByName((RawImage)(((MyIdolPlayerViewBase)(this)).u_ComMyIdolShadowRawImage), (string)(((CStreamerInfo)(cStreamerInfo)).StreamerTexture), (string)("MyIdolPlayerView"), (((byte)(0))) != 0, (System.Action)(action));
					((MyIdolPlayerViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect.canDrag = ((CStreamerInfo)(cStreamerInfo)).VideoList.Count > ExprUtility.Xor((-2097817526), (-2097817525));
					cfg.ip_character.CIPCharacter cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).Get((cfg.ip_character.IPCharacterEnum)((int)_curShowIdolDtata.CharacterIP));
					((TMP_Text)(((MyIdolPlayerViewBase)(this)).u_ComShowIdolNameTexTextMeshProUGUI)).text = (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name);
					((TMP_Text)(((MyIdolPlayerViewBase)(this)).u_ComShowIdolDexTexTextMeshProUGUI)).text = (string)(Lang.GetText((((StreamVideoInfo)(((CStreamerInfo)(cStreamerInfo)).VideoList[_curShowVideoIndex])).DescriptionTextID), (((byte)(0))) != 0));
					if (!flag)
					{
						num = 0;
						break;
					}
					return;
				}
				case 14:
					if (_curShowVideoIndex < ((CStreamerInfo)(cStreamerInfo)).VideoList.Count)
					{
						myIdolPlayerView2 = this;
						num = 4;
					}
					else
					{
						myIdolPlayerView2 = this;
						num = 16;
					}
					break;
				case 6:
					gameObject6 = gameObject7;
					num6 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0586;
				case 8:
				{
					((GameObject)(gameObject)).SetActive((((byte)num3)) != 0);
					GameObject gameObject2 = ((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComMaskRectTransform_1)).gameObject;
					if (((CStreamerInfo)(cStreamerInfo)).VideoList.Count > (1))
					{
						gameObject3 = gameObject2;
						num = 12;
					}
					else
					{
						gameObject3 = gameObject2;
						num = 15;
					}
					break;
				}
				case 1:
					myIdolPlayerView3._curShowVideoIndex = curShowVideoIndex;
					goto IL_0060;
				case 5:
					obj = ((StreamerTextureTransform)(_playerTextureTransform)).CreateApplyCallback((CStreamerInfo)(cStreamerInfo));
					goto IL_05c2;
				case 16:
					{
						myIdolPlayerView = myIdolPlayerView2;
						num2 = ((CStreamerInfo)(cStreamerInfo)).VideoList.Count - ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_055a;
					}
					IL_05c2:
					obj2 = obj;
					num = 13;
					break;
					IL_0060:
					num = 17;
					break;
					IL_055a:
					curShowVideoIndex = num2;
					myIdolPlayerView3 = myIdolPlayerView;
					num = 1;
					break;
					IL_0530:
					num8 = num7;
					num = 7;
					break;
					IL_05b2:
					num5 = num4;
					gameObject5 = gameObject4;
					num = 9;
					break;
					IL_0586:
					num3 = num6;
					gameObject = gameObject6;
					num = 8;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlaySwitchSequenceAsync>d__44))]
		private unsafe ETTask PlaySwitchSequenceAsync()
		{
			<PlaySwitchSequenceAsync>d__44 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void CompleteSwitchSettle(ETTask expected = null)
		{
			ETTask switchSettleTask = default;
						goto __obf_state_517_default;
			__obf_state_517_default:
				switchSettleTask = _switchSettleTask;
				if (switchSettleTask == null)
				{
					return;
				}
				if (expected != null)
				{
					goto __obf_state_517_1;
				}
				goto IL_0027;
			__obf_state_517_1:
				if (switchSettleTask != expected)
				{
					return;
				}
				goto IL_0027;
			__obf_state_517_2:
				{
					_switchSettleTask = null;
					((ETTask)(switchSettleTask)).SetResult();
					return;
				}
			IL_0027:
				goto __obf_state_517_2;


		}

		[AsyncStateMachine(typeof(<WaitSwitchSettledAsync>d__46))]
		public unsafe ETTask WaitSwitchSettledAsync()
		{
			<WaitSwitchSettledAsync>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void CancelSwitchSequence()
		{
			_switchVersion = ExprUtility.Add((_switchVersion), (1));
			_isOldPlaying = (byte)(0) != 0;
			((MyIdolPlayerView)(this)).CompleteSwitchSettle((ETTask)(null));
		}

		[AsyncStateMachine(typeof(<PlayByAnimEventHide>d__48))]
		public unsafe override ETTask PlayByAnimEventHide()
		{
			<PlayByAnimEventHide>d__48 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetPlayerLevelAndNowExp()
		{
			int num = 1;
			int num2 = default;
			List<FollowIdolData> list = default;
			CItemConf cItemConf = default;
			string text = default;
			object obj = default;
			FollowIdolData followIdolData = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 0:
					if (num2 >= list.Count)
					{
						goto IL_0388;
					}
					num = 10;
					break;
				case 5:
					text2 = ((CItemConf)(cItemConf)).ItemIconName;
					goto IL_03d0;
				case 6:
					text = (string)obj;
					if (!string.IsNullOrEmpty(text))
					{
						num = 12;
						break;
					}
					return;
				case 11:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0068;
				case 7:
				{
					CStreamerInfo cStreamerInfo = ((TbStreamerInfo)(((Tables)(CfgManager.tables)).TbStreamerInfo)).Get((cfg.ip_character.IPCharacterEnum)((int)followIdolData.CharacterIP));
					((ETTask)(((Image)(((MyIdolPlayerViewBase)(this)).u_ComIdolMedalIconImage)).SetImageSpriteByIconStr((string)(((CStreamerInfo)(cStreamerInfo)).MedalIconSmall), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					goto IL_008f;
				}
				default:
				{
					int num3 = ((PlayerComponent)(_playerComponent)).GetAccountLevel();
					var (num4, num5) = ((PlayerComponent)(_playerComponent)).GetAccountExp();
					((TMP_Text)(((MyIdolPlayerViewBase)(this)).u_ComPlayerLevelText)).text = (string)(ZString.Format((string)("Lv.{0}"), (num3)));
					((UnityEngine.UI.Slider)(((MyIdolPlayerViewBase)(this)).u_ComPlayerExperienceSlider)).value = ((float)num4 / (float)num5);
					((TMP_Text)(((MyIdolPlayerViewBase)(this)).u_ComTxt_ExperienceTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (num4), (num5)));
					((TMP_Text)(((MyIdolPlayerViewBase)(this)).u_ComPlayerNameTexTextMeshProUGUI)).text = (string)(((PlayerComponent)(_playerComponent)).Name);
					long num6 = ((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetBagItemCountByItemID((1002000002));
					((TMP_Text)(((MyIdolPlayerViewBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (num6)));
					list = ((MyIdolComponent)(_myIdolComponent)).GetFollowIdols();
					followIdolData = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0068;
				}
				case 2:
					((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComNoneIdolMedalIconRectTransform)).gameObject)).SetActive((((followIdolData == null) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComIdolMedalIconRectTransform)).gameObject)).SetActive((((followIdolData != null) ? ((byte)1) : ((byte)0))) != 0);
					if (followIdolData != null)
					{
						num = 7;
						break;
					}
					goto IL_008f;
				case 4:
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((1002000002));
					if (cItemConf != null)
					{
						num = 9;
						break;
					}
					return;
				case 10:
					num = (list[num2].IsWearingMedal ? 3 : 11);
					break;
				case 12:
					((ETTask)(((Image)(((MyIdolPlayerViewBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(text), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				case 8:
					text2 = ((CItemConf)(cItemConf)).CurrencySmallIconName;
					goto IL_03d0;
				case 3:
					followIdolData = list[num2];
					goto IL_0388;
				case 9:
					{
						num = (string.IsNullOrEmpty(((CItemConf)(cItemConf)).CurrencySmallIconName) ? 5 : 8);
						break;
					}
					IL_0068:
					num = 0;
					break;
					IL_0388:
					num = 2;
					break;
					IL_03d0:
					obj = text2;
					num = 6;
					break;
					IL_008f:
					num = 4;
					break;
				}
			}
		}

		private void SetAttentionStreamerList()
		{
			int num = 7;
			List<FollowIdolData> list = default;
			MyIdolPlayerView myIdolPlayerView2 = default;
			MyIdolPlayerView myIdolPlayerView3 = default;
			object curShowIdolDtata = default;
			int num5 = default;
			while (true)
			{
				MyIdolPlayerView myIdolPlayerView;
				object obj;
				switch (num)
				{
				case 13:
					if (list.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						myIdolPlayerView2 = this;
						num = 9;
					}
					else
					{
						myIdolPlayerView2 = this;
						num = 5;
					}
					break;
				case 0:
					if (list[0].CharacterIP == _curShowIdolDtata.CharacterIP)
					{
						goto IL_00e6;
					}
					goto IL_019f;
				case 2:
					myIdolPlayerView3._curShowIdolDtata = (FollowIdolData)curShowIdolDtata;
					goto IL_00e6;
				case 11:
					if (list.Count > 0)
					{
						num = 0;
						break;
					}
					goto IL_019f;
				case 1:
					num = ((num5 >= ((MyIdolPlayerViewBase)(this)).MyIdolAvatarItemList.Count) ? 4 : 3);
					break;
				case 8:
					num5 = 0;
					goto IL_010d;
				case 12:
					((MyIdolAvatarItem)(((MyIdolPlayerViewBase)(this)).MyIdolAvatarItemList[num5])).SetMyIdolAvatarItem((FollowIdolData)(null));
					goto IL_01b7;
				case 9:
					myIdolPlayerView = myIdolPlayerView2;
					obj = null;
					goto IL_022a;
				case 10:
					((MyIdolAvatarItem)(((MyIdolPlayerViewBase)(this)).MyIdolAvatarItemList[num5])).SetMyIdolAvatarItem((FollowIdolData)(list[num5]));
					goto IL_01b7;
				case 6:
					num5 += 1;
					goto IL_010d;
				default:
					list = ((MyIdolComponent)(_myIdolComponent)).GetFollowIdols();
					if (_curShowIdolDtata != null)
					{
						num = 11;
						break;
					}
					goto IL_019f;
				case 3:
					num = ((num5 >= list.Count) ? 12 : 10);
					break;
				case 5:
					myIdolPlayerView = myIdolPlayerView2;
					obj = list[0];
					goto IL_022a;
				case 4:
					{
						((MyIdolPlayerView)(this)).SetAvatarStatus();
						int count = list.Count;
						((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComNoMyIdolRectTransform)).gameObject)).SetActive((((((count > 0) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComVotingTicketBtnRectTransform)).gameObject)).SetActive((((count > ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
						((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComTips_ProgressRectTransform)).gameObject)).SetActive((((count > 0) ? ((byte)1) : ((byte)0))) != 0);
						long num2 = ((MyIdolRunningComponent)(_myIdolRunningComponent)).GetLetterExp();
						float num3 = ((TbMyIdolConst)(((Tables)(CfgManager.tables)).TbMyIdolConst)).ExpPerLevel;
						((UnityEngine.UI.Slider)(((MyIdolPlayerViewBase)(this)).u_ComSlider_ProgressSlider)).value = ((float)num2 / num3);
						((TMP_Text)(((MyIdolPlayerViewBase)(this)).u_ComTxt_TitleTextMeshProUGUI_1)).text = (string)(Lang.GetText((ExprUtility.Xor((-53036445), (-52757853))), (((byte)(0))) != 0));
						((TMP_Text)(((MyIdolPlayerViewBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(Lang.GetText((803009), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
						((TMP_Text)(((MyIdolPlayerViewBase)(this)).u_ComTxt_NumTextMeshProUGUI_1)).text = (string)(ZString.Format((string)("{0}/{1}"), (num2), (num3)));
						((TMP_Text)(((MyIdolPlayerViewBase)(this)).u_ComTxt_TimeTextMeshProUGUI)).text = (string)(ZString.Format((string)(Lang.GetText((ExprUtility.Xor((-1822294827), (-1821524969))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(weekNames[_myIdolComponent.WeekClearDay]), (string)(_myIdolComponent.WeekClearHour.ToString("D2")), (string)(_myIdolComponent.WeekClearMin.ToString("D2"))));
						long num4 = ((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetBagItemCountByItemID((1002000002));
						((TMP_Text)(((MyIdolPlayerViewBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (num4)));
						return;
					}
					IL_022a:
					curShowIdolDtata = obj;
					myIdolPlayerView3 = myIdolPlayerView;
					num = 2;
					break;
					IL_01b7:
					num = 6;
					break;
					IL_010d:
					num = 1;
					break;
					IL_019f:
					num = 13;
					break;
					IL_00e6:
					num = 8;
					break;
				}
			}
		}

		private void PlayExperienceAccumulationEffect(Evt_MyIdolSendLetter evt)
		{
			<>c__DisplayClass51_0 obj = default;
						goto __obf_state_518_default;
			__obf_state_518_default:
				obj = new <>c__DisplayClass51_0();
				obj.evt = evt;
				obj.<>4__this = this;
				if (obj.evt.NextLevel > obj.evt.PrevLevel)
				{
					goto __obf_state_518_0;
				}
				goto IL_0050;
			__obf_state_518_0:
				((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PopupPanel, PopupData>((PopupData)(new PopupData
				{
					PopupState = (CommonPopupState)(1),
					Title = "领队等级已提升",
					Style = (MessageBoxStyle)(0),
					UIType = typeof(MyIdolLevelItem),
					ContentPrefabPath = "VGameUI/MyIdol/Prefabs/Items/MyIdolLevelItem.prefab",
					SetupUIAction = obj.<PlayExperienceAccumulationEffect>b__0
				}), (EWindowOpenOption)(0)))).Coroutine();
				goto IL_0050;
			__obf_state_518_2:
				{
					((MyIdolPlayerView)(this)).SetPlayerLevelAndNowExp();
					return;
				}
			IL_0050:
				goto __obf_state_518_2;


		}

		private void CloseMyidolLevelPanel()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<PopupPanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		private void ReplaceShowIdol(Evt_MyIdolReplaceShow evt)
		{
						goto __obf_state_519_default;
			__obf_state_519_default:
				if (_closing)
				{
					return;
				}
				goto __obf_state_519_1;
			__obf_state_519_0:
				_curShowIdolDtata = evt.FollowIdolData;
				_curShowVideoIndex = 0;
				((MyIdolPlayerView)(this)).SetAvatarStatus();
				((MyIdolPlayerView)(this)).SetIdolSketchAndVideo((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				return;
			__obf_state_519_1:
				if (_curShowIdolDtata != null)
				{
					goto __obf_state_519_3;
				}
				return;
			__obf_state_519_3:
				if (_curShowIdolDtata.CharacterIP != evt.FollowIdolData.CharacterIP)
				{
					goto __obf_state_519_0;
				}
				return;


		}

		private void RefreshWearMedal(Evt_MyIdolWearMedal evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComNoneIdolMedalIconRectTransform)).gameObject)).SetActive(((((evt.WearMedal ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComIdolMedalIconRectTransform)).gameObject)).SetActive(((evt.WearMedal ? ((byte)1) : ((byte)0))) != 0);
					if (evt.WearMedal)
					{
						break;
					}
					return;
				case 1:
				{
					CStreamerInfo cStreamerInfo = ((TbStreamerInfo)(((Tables)(CfgManager.tables)).TbStreamerInfo)).Get((cfg.ip_character.IPCharacterEnum)((int)evt.CharacterIP));
					((ETTask)(((Image)(((MyIdolPlayerViewBase)(this)).u_ComIdolMedalIconImage)).SetImageSpriteByIconStr((string)(((CStreamerInfo)(cStreamerInfo)).MedalIconSmall), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				}
				}
				num = 1;
			}
		}

		private void SetAvatarStatus()
		{
			int num = 1;
			int num4 = default;
			int num3 = default;
			List<FollowIdolData> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num4 >= ((MyIdolPlayerViewBase)(this)).MyIdolAvatarItemList.Count)
					{
						return;
					}
					num = 2;
					break;
				case 6:
					num3 = list.FindIndex((FollowIdolData x) => x.CharacterIP == _curShowIdolDtata.CharacterIP);
					num4 = 0;
					goto IL_004a;
				case 4:
					((MyIdolAvatarItem)(((MyIdolPlayerViewBase)(this)).MyIdolAvatarItemList[num2])).SetSelectStatus((((byte)(0))) != 0);
					num2 += 1;
					goto IL_00c4;
				case 3:
					num2 = 0;
					goto IL_00c4;
				case 2:
					((MyIdolAvatarItem)(((MyIdolPlayerViewBase)(this)).MyIdolAvatarItemList[num4])).SetSelectStatus((((num4 == num3) ? ((byte)1) : ((byte)0))) != 0);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_004a;
				default:
					list = ((MyIdolComponent)(_myIdolComponent)).GetFollowIdols();
					num = ((_curShowIdolDtata == null) ? 3 : 6);
					break;
				case 0:
					{
						if (num2 < ((MyIdolPlayerViewBase)(this)).MyIdolAvatarItemList.Count)
						{
							num = 4;
							break;
						}
						return;
					}
					IL_004a:
					num = 5;
					break;
					IL_00c4:
					num = 0;
					break;
				}
			}
		}

		private void InitVideoLoopScroll(CStreamerInfo streamerCfg)
		{
			int num = 3;
			List<string> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComBot_TipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 7:
					if ((UnityEngine.Object)(((MyIdolPlayerViewBase)(this)).u_ComBot_TipsRectTransform) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					return;
				case 5:
					((MyIdolPlayerView)(this)).ShowSwipeTips();
					return;
				case 2:
					((MyIdolPlayerView)(this)).CreateVideoPlayerAgents((CStreamerInfo)(streamerCfg));
					_curShowVideoIndex = 0;
					((YIUILoopScroll<string, MyidolVideoItem>)(_videoLoopScroll)).SetDataRefresh((IList<string>)(list));
					((YIUILoopScroll<string, MyidolVideoItem>)(_videoLoopScroll)).ScrollToCellImmediately((0));
					num = ((((CStreamerInfo)(streamerCfg)).VideoList.Count > (1)) ? 5 : 7);
					continue;
				case 4:
					list = new List<string>();
					num2 = 0;
					break;
				default:
					((MyIdolPlayerView)(this)).DestroyVideoAgents();
					if (_videoLoopScroll != null)
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					list.Add(((StreamVideoInfo)(((CStreamerInfo)(streamerCfg)).VideoList[num2])).VideoPath);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				case 0:
					num = ((num2 >= ((CStreamerInfo)(streamerCfg)).VideoList.Count) ? 2 : 1);
					continue;
				}
				num = 0;
			}
		}

		private void CreateVideoPlayerAgents(CStreamerInfo streamerCfg)
		{
			int num2 = default;
						goto __obf_state_520_default;
			__obf_state_520_1:
				num2 = 0;
				goto IL_011a;
			__obf_state_520_4:
				if (num2 >= ((CStreamerInfo)(streamerCfg)).VideoList.Count)
				{
					return;
				}
				goto __obf_state_520_0;
			__obf_state_520_5:
				{
					GameObject gameObject2 = new GameObject(string.Format("{0}{1}", "VideoPlayerAgent_", num2));
					((Transform)(((GameObject)(gameObject2)).transform)).SetParent((Transform)(AgentsParent));
					_videoAgents.Add(((GameObject)(gameObject2)).AddComponent<ShortVideoCriMovieAgent>());
					((ShortVideoCriMovieAgent)(_videoAgents[num2])).Init();
					((ShortVideoCriMovieAgent)(_videoAgents[num2])).SetMute(((isMute ? ((byte)1) : ((byte)0))) != 0);
					goto IL_003e;
				}
			__obf_state_520_default:
				if ((UnityEngine.Object)(AgentsParent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_520_2;
				}
				goto IL_0061;
			__obf_state_520_0:
				if (num2 >= _videoAgents.Count)
				{
					goto __obf_state_520_5;
				}
				goto IL_003e;
			__obf_state_520_2:
				{
					GameObject gameObject = new GameObject("VideoPlayerAgents");
					AgentsParent = ((GameObject)(gameObject)).transform;
					((Transform)(((UnityEngine.Component)(AgentsParent)).transform)).SetParent((Transform)(((MyIdolPlayerViewBase)(this)).u_ComRoomRectTransform));
					goto IL_0061;
				}
			__obf_state_520_6:
				{
					((ShortVideoCriMovieAgent)(_videoAgents[num2])).SetUrl((string)(((StreamVideoInfo)(((CStreamerInfo)(streamerCfg)).VideoList[num2])).VideoPath), (((byte)(0))) != 0);
					num2 += 1;
					goto IL_011a;
				}
			IL_011a:
				goto __obf_state_520_4;
			IL_0061:
				goto __obf_state_520_1;
			IL_003e:
				goto __obf_state_520_6;


		}

		private void DestroyVideoAgents()
		{
			switch (0)
			{
			}
			List<ShortVideoCriMovieAgent>.Enumerator enumerator = _videoAgents.GetEnumerator();
			try
			{
				ShortVideoCriMovieAgent current = default;
				while (true)
				{
					IL_0099:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 0:
							((ShortVideoCriMovieAgent)(current)).Stop();
							UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(current)).gameObject));
							break;
						default:
							current = enumerator.Current;
							if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
							{
								num = 0;
								continue;
							}
							break;
						case 1:
							if (enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							goto end_IL_002e;
						}
						goto IL_0099;
						continue;
						end_IL_002e:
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
			switch (0)
			{
			}
			_videoAgents.Clear();
		}

		private void OnVideoItemRefresh(int index, string videoPath, MyidolVideoItem item, bool select)
		{
			float num3 = default;
						goto __obf_state_521_default;
			__obf_state_521_default:
				if (index < 0)
				{
					return;
				}
				goto __obf_state_521_1;
			__obf_state_521_1:
				if (index < _videoAgents.Count)
				{
					goto __obf_state_521_0;
				}
				return;
			__obf_state_521_0:
				{
					((MyidolVideoItem)(item)).SetVideoAgent((ShortVideoCriMovieAgent)(_videoAgents[index]), (index));
					bool flag = index == _curShowVideoIndex;
					((MyidolVideoItem)(item)).Refresh(((flag ? ((byte)1) : ((byte)0))) != 0);
					num3 = ((!flag) ? 1913848805 : 1908845755);
					goto __obf_state_521_2;
				}
			__obf_state_521_2:
				{
					float num2 = num3;
					((MyidolVideoItem)(item)).SetAlpha((num2));
					return;
				}


		}

		private void OnVideoBeginDrag(PointerEventData eventData)
		{
			_isVideoDragging = (byte)(1) != 0;
			((MyIdolPlayerView)(this)).PauseAllVideosExceptCurrent();
		}

		private void OnVideoDrag(PointerEventData eventData)
		{
			((MyIdolPlayerView)(this)).RefreshVideoItemAlpha();
		}

		private void OnVideoEndDrag(PointerEventData eventData)
		{
			int num = 5;
			int num2 = default;
			float num3 = default;
			float num4 = default;
			float y = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((num2 == _curShowVideoIndex) ? 2 : 6);
					break;
				case 6:
					((MyIdolPlayerView)(this)).SwitchToVideo((num2));
					return;
				default:
					_isVideoDragging = (byte)(0) != 0;
					num3 = ((YIUILoopScroll<string, MyidolVideoItem>)(_videoLoopScroll)).GetCurVerticalPercent();
					num4 = 1908845755 / (float)(((YIUILoopScroll<string, MyidolVideoItem>)(_videoLoopScroll)).ItemCount - ExprUtility.Xor((-2097817526), (-2097817525)));
					y = ((PointerEventData)(eventData)).delta.y;
					num2 = _curShowVideoIndex;
					if (y > 1913848805)
					{
						num = 1;
						break;
					}
					goto IL_00ff;
				case 3:
					num2 = Mathf.Min((ExprUtility.Add((num2), (1))), (((YIUILoopScroll<string, MyidolVideoItem>)(_videoLoopScroll)).ItemCount - (1)));
					goto IL_018f;
				case 1:
					if (num3 < ExprUtility.Multiply((num2 + (1)), (num4)))
					{
						num = 3;
						break;
					}
					goto IL_00ff;
				case 4:
					if (num3 > (float)(num2 - (1)) * num4)
					{
						num = 7;
						break;
					}
					goto IL_018f;
				case 0:
					if (y < 1913848805)
					{
						num = 4;
						break;
					}
					goto IL_018f;
				case 7:
					num2 = Mathf.Max((num2 - (1)), (0));
					goto IL_018f;
				case 2:
					{
						((YIUILoopScroll<string, MyidolVideoItem>)(_videoLoopScroll)).ScrollToCellImmediately((_curShowVideoIndex));
						((MyIdolPlayerView)(this)).ResumeAllVideos();
						return;
					}
					IL_00ff:
					num = 0;
					break;
					IL_018f:
					num = 8;
					break;
				}
			}
		}

		private void OnVideoScrollTo(Vector2 delta)
		{
			((MyIdolPlayerView)(this)).ResumeAllVideos();
		}

		private void RefreshVideoItemAlpha()
		{
			int num = 4;
			MyidolVideoItem myidolVideoItem2 = default;
			float num6 = default;
			int num2 = default;
			float num5 = default;
			float num4 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((YIUILoopScroll<string, MyidolVideoItem>)(_videoLoopScroll)).ItemCount <= ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return;
					}
					num = 6;
					break;
				case 2:
					((MyidolVideoItem)(myidolVideoItem2)).SetAlpha((num6));
					goto case 7;
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00f4;
				default:
					if (_videoLoopScroll == null)
					{
						return;
					}
					num = 3;
					break;
				case 6:
					num5 = ((YIUILoopScroll<string, MyidolVideoItem>)(_videoLoopScroll)).GetCurVerticalPercent();
					num4 = ExprUtility.Divide((1908845755), (((YIUILoopScroll<string, MyidolVideoItem>)(_videoLoopScroll)).ItemCount - (1)));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f4;
				case 7:
					num = 1;
					break;
				case 0:
				{
					float num3 = Mathf.Abs((ExprUtility.Multiply((num2), (num4)) - num5));
					num6 = ExprUtility.Subtract((1908845755), (Mathf.Clamp((num3 / num4), (1913848805), (1908845755))));
					MyidolVideoItem myidolVideoItem = ((YIUILoopScroll<string, MyidolVideoItem>)(_videoLoopScroll)).GetItemByIndex((num2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (myidolVideoItem == null)
					{
						myidolVideoItem2 = myidolVideoItem;
						num = 7;
					}
					else
					{
						myidolVideoItem2 = myidolVideoItem;
						num = 2;
					}
					break;
				}
				case 5:
					{
						if (num2 >= ((YIUILoopScroll<string, MyidolVideoItem>)(_videoLoopScroll)).ItemCount)
						{
							return;
						}
						num = 0;
						break;
					}
					IL_00f4:
					num = 5;
					break;
				}
			}
		}

		private void SwitchToVideo(int index)
		{
			int num = 1;
			int curShowVideoIndex = default;
			ShortVideoCriMovieAgent shortVideoCriMovieAgent = default;
			CStreamerInfo cStreamerInfo = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					curShowVideoIndex = _curShowVideoIndex;
					_curShowVideoIndex = index;
					if (curShowVideoIndex >= 0)
					{
						num = 7;
						break;
					}
					goto case 2;
				case 11:
				{
					ShortVideoCriMovieAgent shortVideoCriMovieAgent2 = _videoAgents[curShowVideoIndex];
					if ((object)shortVideoCriMovieAgent2 == null)
					{
						shortVideoCriMovieAgent = shortVideoCriMovieAgent2;
						num = 2;
					}
					else
					{
						shortVideoCriMovieAgent = shortVideoCriMovieAgent2;
						num = 12;
					}
					break;
				}
				case 8:
					if (index >= _videoAgents.Count)
					{
						return;
					}
					num = 14;
					break;
				case 3:
					((ShortVideoCriMovieAgent)(_videoAgents[index])).RePlay();
					goto IL_01f3;
				case 13:
					((MyIdolPlayerView)(this)).ReloadVideo((index));
					goto IL_01f3;
				case 14:
					if (index == _curShowVideoIndex)
					{
						return;
					}
					num = 5;
					break;
				case 7:
					if (curShowVideoIndex < _videoAgents.Count)
					{
						num = 11;
						break;
					}
					goto case 2;
				case 12:
					((ShortVideoCriMovieAgent)(shortVideoCriMovieAgent)).Rewind();
					goto case 2;
				case 9:
					num = ((!((ShortVideoCriMovieAgent)(_videoAgents[index])).CanPlay()) ? 13 : 3);
					break;
				case 10:
					((TMP_Text)(((MyIdolPlayerViewBase)(this)).u_ComShowIdolDexTexTextMeshProUGUI)).text = (string)(Lang.GetText((((StreamVideoInfo)(((CStreamerInfo)(cStreamerInfo)).VideoList[index])).DescriptionTextID), (((byte)(0))) != 0));
					goto IL_0230;
				default:
					if (index >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 8;
						break;
					}
					return;
				case 2:
					num = 9;
					break;
				case 4:
					cStreamerInfo = ((TbStreamerInfo)(((Tables)(CfgManager.tables)).TbStreamerInfo)).Get((cfg.ip_character.IPCharacterEnum)((int)_curShowIdolDtata.CharacterIP));
					if (cStreamerInfo != null)
					{
						num = 6;
						break;
					}
					goto IL_0230;
				case 6:
					if (index < ((CStreamerInfo)(cStreamerInfo)).VideoList.Count)
					{
						num = 10;
						break;
					}
					goto IL_0230;
				case 0:
					{
						((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComMaskRectTransform)).gameObject)).SetActive((((((_curShowVideoIndex > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComMaskRectTransform_1)).gameObject)).SetActive((((((_curShowVideoIndex < ExprUtility.Subtract((_videoAgents.Count), (1))) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						((YIUILoopScroll<string, MyidolVideoItem>)(_videoLoopScroll)).ScrollToCellImmediately((index));
						((MyIdolPlayerView)(this)).RefreshVideoItemAlpha();
						return;
					}
					IL_01f3:
					num = 4;
					break;
					IL_0230:
					num = 0;
					break;
				}
			}
		}

		private void StopAllVideos()
		{
			switch (0)
			{
			default:
			{
				List<ShortVideoCriMovieAgent>.Enumerator enumerator = _videoAgents.GetEnumerator();
				try
				{
					ShortVideoCriMovieAgent shortVideoCriMovieAgent = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								((ShortVideoCriMovieAgent)(shortVideoCriMovieAgent)).Stop();
								break;
							default:
							{
								ShortVideoCriMovieAgent current = enumerator.Current;
								if ((object)current == null)
								{
									shortVideoCriMovieAgent = current;
									num = 1;
								}
								else
								{
									shortVideoCriMovieAgent = current;
									num = 2;
								}
								continue;
							}
							case 0:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return;
							case 1:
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

		private void ReloadVideo(int index)
		{
			CStreamerInfo cStreamerInfo = default;
						goto __obf_state_522_default;
			__obf_state_522_2:
				if (index >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_522_5;
				}
				return;
			__obf_state_522_1:
				cStreamerInfo = ((TbStreamerInfo)(((Tables)(CfgManager.tables)).TbStreamerInfo)).Get((cfg.ip_character.IPCharacterEnum)((int)_curShowIdolDtata.CharacterIP));
				if (cStreamerInfo != null)
				{
					goto __obf_state_522_0;
				}
				return;
			__obf_state_522_5:
				if (index < _videoAgents.Count)
				{
					goto __obf_state_522_1;
				}
				return;
			__obf_state_522_0:
				if (index >= ((CStreamerInfo)(cStreamerInfo)).VideoList.Count)
				{
					return;
				}
				goto __obf_state_522_3;
			__obf_state_522_default:
				if (_curShowIdolDtata == null)
				{
					return;
				}
				goto __obf_state_522_2;
			__obf_state_522_3:
				((ShortVideoCriMovieAgent)(_videoAgents[index])).SetUrl((string)(((StreamVideoInfo)(((CStreamerInfo)(cStreamerInfo)).VideoList[index])).VideoPath), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				return;


		}

		private void ApplyVideoMute()
		{
			switch (0)
			{
			default:
			{
				List<ShortVideoCriMovieAgent>.Enumerator enumerator = _videoAgents.GetEnumerator();
				try
				{
					ShortVideoCriMovieAgent shortVideoCriMovieAgent = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 2:
								((ShortVideoCriMovieAgent)(shortVideoCriMovieAgent)).SetMute(((isMute ? ((byte)1) : ((byte)0))) != 0);
								break;
							case 0:
								break;
							default:
							{
								ShortVideoCriMovieAgent current = enumerator.Current;
								if ((object)current == null)
								{
									shortVideoCriMovieAgent = current;
									num = 0;
								}
								else
								{
									shortVideoCriMovieAgent = current;
									num = 2;
								}
								continue;
							}
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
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

		private void PauseAllVideosExceptCurrent()
		{
			int num = 1;
			int num2 = default;
			ShortVideoCriMovieAgent shortVideoCriMovieAgent2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_002a;
				case 0:
					num = 3;
					break;
				case 2:
					if (num2 != _curShowVideoIndex)
					{
						num = 6;
						break;
					}
					goto case 0;
				case 4:
					((ShortVideoCriMovieAgent)(shortVideoCriMovieAgent2)).Pause();
					goto case 0;
				case 6:
				{
					ShortVideoCriMovieAgent shortVideoCriMovieAgent = _videoAgents[num2];
					if ((object)shortVideoCriMovieAgent == null)
					{
						shortVideoCriMovieAgent2 = shortVideoCriMovieAgent;
						num = 0;
					}
					else
					{
						shortVideoCriMovieAgent2 = shortVideoCriMovieAgent;
						num = 4;
					}
					break;
				}
				case 5:
					if (num2 < _videoAgents.Count)
					{
						num = 2;
						break;
					}
					return;
				default:
					{
						num2 = 0;
						goto IL_002a;
					}
					IL_002a:
					num = 5;
					break;
				}
			}
		}

		private void ResumeAllVideos()
		{
			int num = 7;
			int num2 = default;
			ShortVideoCriMovieAgent shortVideoCriMovieAgent = default;
			ShortVideoCriMovieAgent shortVideoCriMovieAgent2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b5;
				case 8:
				{
					ShortVideoCriMovieAgent shortVideoCriMovieAgent3 = _videoAgents[num2];
					if ((object)shortVideoCriMovieAgent3 == null)
					{
						shortVideoCriMovieAgent = shortVideoCriMovieAgent3;
						num = 3;
					}
					else
					{
						shortVideoCriMovieAgent = shortVideoCriMovieAgent3;
						num = 1;
					}
					break;
				}
				case 5:
				{
					ShortVideoCriMovieAgent shortVideoCriMovieAgent4 = _videoAgents[num2];
					if ((object)shortVideoCriMovieAgent4 == null)
					{
						shortVideoCriMovieAgent2 = shortVideoCriMovieAgent4;
						num = 0;
					}
					else
					{
						shortVideoCriMovieAgent2 = shortVideoCriMovieAgent4;
						num = 2;
					}
					break;
				}
				case 0:
				case 3:
					num = 4;
					break;
				case 6:
					if (num2 >= _videoAgents.Count)
					{
						return;
					}
					num = 9;
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b5;
				case 2:
					((ShortVideoCriMovieAgent)(shortVideoCriMovieAgent2)).Pause();
					goto case 0;
				case 9:
					num = ((num2 == _curShowVideoIndex) ? 8 : 5);
					break;
				case 1:
					{
						((ShortVideoCriMovieAgent)(shortVideoCriMovieAgent)).Play();
						goto case 0;
					}
					IL_00b5:
					num = 6;
					break;
				}
			}
		}

		private void ShowSwipeTips()
		{
			<>c__DisplayClass71_0 obj = default;
						goto __obf_state_523_default;
			__obf_state_523_0:
				((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComBot_TipsRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
				obj.canvasGroup = ((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComBot_TipsRectTransform)).GetComponent<CanvasGroup>();
				if ((UnityEngine.Object)(obj.canvasGroup) == (UnityEngine.Object)(null))
				{
					goto __obf_state_523_1;
				}
				goto IL_00b3;
			__obf_state_523_default:
				obj = new <>c__DisplayClass71_0();
				obj.<>4__this = this;
				if ((UnityEngine.Object)(((MyIdolPlayerViewBase)(this)).u_ComBot_TipsRectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_523_0;
			__obf_state_523_1:
				obj.canvasGroup = ((GameObject)(((UnityEngine.Component)(((MyIdolPlayerViewBase)(this)).u_ComBot_TipsRectTransform)).gameObject)).AddComponent<CanvasGroup>();
				goto IL_00b3;
			__obf_state_523_2:
				{
					((CanvasGroup)(obj.canvasGroup)).alpha = (1908845755);
					((TweenerCore<float, float, FloatOptions>)(((TweenerCore<float, float, FloatOptions>)(((CanvasGroup)(obj.canvasGroup)).DOFade((1913848805), (1671585825)))).SetDelay((-875652431)))).OnComplete((TweenCallback)(new TweenCallback(obj.<ShowSwipeTips>b__0)));
					return;
				}
			IL_00b3:
				goto __obf_state_523_2;


		}

		public MyIdolPlayerView()
		{
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "周日";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "周一";
			array[2] = "周二";
			array[3] = "周三";
			array[4] = "周四";
			array[5] = "周五";
			array[6] = "周六";
			weekNames = array;
			_videoAgents = new List<ShortVideoCriMovieAgent>();
			base..ctor();
		}
	}
}
