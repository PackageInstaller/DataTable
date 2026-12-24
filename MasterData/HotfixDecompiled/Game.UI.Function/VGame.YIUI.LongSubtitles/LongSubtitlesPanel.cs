namespace VGame.YIUI.LongSubtitles
{
	[PanelEvent]
	public sealed class LongSubtitlesPanel : LongSubtitlesPanelBase, IYIUIOpen<LongSubtitleNode>, IYIUIOpen, IYIUIOpen<LongSubtitlesData>, IYIUIOpen<LongSubtitlesData, System.Action>, IYIUIOpen<LongSubtitleNode, bool>, IYIUIOpen<LongSubtitlesData, bool>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DelayAndCheckFlag>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public float delay;

			public LongSubtitlesPanel <>4__this;

			public int flag;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LongSubtitlesPanel longSubtitlesPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((long)(delay * 474423589)), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_011a;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011a;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = ((LongSubtitlesPanel)(longSubtitlesPanel)).CheckCurTimelineStop((this.flag));
								break;
							}
							IL_011a:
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
		private struct <DelayButtonInteractable>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public float delay;

			public LongSubtitlesPanel <>4__this;

			public bool interactable;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LongSubtitlesPanel longSubtitlesPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (delay != 1913848805)
							{
								num2 = 5;
								continue;
							}
							goto IL_013e;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0055;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto IL_013e;
						case 5:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((long)(delay * 474423589)), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0055;
						case 0:
							{
								((Selectable)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComButtonButton)).interactable = ((interactable ? ((byte)1) : ((byte)0))) != 0;
								break;
							}
							IL_013e:
							num2 = 0;
							continue;
							IL_0055:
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
		private struct <DelayDoFade>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public float delay;

			public LongSubtitlesPanel <>4__this;

			public int timelineFlag;

			public System.Action startAction;

			public float duration;

			public CanvasGroup group;

			public float alpha;

			public Ease ease;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LongSubtitlesPanel longSubtitlesPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 4);
					ETTask eTTask = default;
					System.Action action2 = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							((TweenerCore<float, float, FloatOptions>)(((CanvasGroup)(group)).DoFade((alpha), (duration), (Ease)((int)ease)))).SetId((string)("LongSubtitlesID"));
							goto end_IL_0037;
						case 10:
							if (((LongSubtitlesPanel)(longSubtitlesPanel)).CheckCurTimelineStop((timelineFlag)))
							{
								goto end_IL_0037;
							}
							num2 = 6;
							break;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0085;
						case 8:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							num2 = ((duration != 1913848805) ? 9 : 1);
							break;
						case 1:
							((CanvasGroup)(group)).alpha = (alpha);
							goto end_IL_0037;
						case 2:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((long)(delay * 474423589)), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								break;
							}
							goto IL_0085;
						default:
							if (delay != 1913848805)
							{
								num2 = 2;
								break;
							}
							goto IL_0242;
						case 0:
							action2();
							goto case 5;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto IL_0242;
						case 6:
						{
							System.Action action = startAction;
							if (action == null)
							{
								action2 = action;
								num2 = 5;
							}
							else
							{
								action2 = action;
								num2 = 0;
							}
							break;
						}
						case 5:
							{
								num2 = 11;
								break;
							}
							IL_0242:
							num2 = 10;
							break;
							IL_0085:
							num2 = 3;
							break;
						}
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
		private struct <DelayFadeOutMsg>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LongSubtitlesPanel <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				LongSubtitlesPanel longSubtitlesPanel = <>4__this;
				try
				{
					switch (0)
					{
					default:
						Mathf.Max((longSubtitlesPanel._data.ImgBgDisappearDelay + longSubtitlesPanel._data.ImgBgFadeOut), (ExprUtility.Add((longSubtitlesPanel._data.TxtDisAppearDelay), (longSubtitlesPanel._data.TxtFadeOut))));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DelayHideSkipButton>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public float delay;

			public LongSubtitlesPanel <>4__this;

			public int timelineFlag;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LongSubtitlesPanel longSubtitlesPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							if (((LongSubtitlesPanel)(longSubtitlesPanel)).CheckCurTimelineStop((timelineFlag)))
							{
								break;
							}
							num2 = 4;
							continue;
						default:
							if (delay != 1913848805)
							{
								num2 = 2;
								continue;
							}
							goto IL_005e;
						case 2:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((long)(delay * 474423589)), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_009a;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto IL_005e;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009a;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							{
								((LongSubtitlesPanel)(longSubtitlesPanel)).HideSkipButton();
								break;
							}
							IL_005e:
							num2 = 6;
							continue;
							IL_009a:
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
		private struct <OnCloseTween>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LongSubtitlesPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LongSubtitlesPanel longSubtitlesPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 12);
					ETTask eTTask = default;
					CanvasGroup canvasGroup = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02c1;
						case 1:
							Log.Error((string)("LongSubtitlesPanel error: 枚举缺失"));
							canvasGroup = ((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComPanel_BlackModelCanvasGroup;
							goto IL_00a0;
						case 11:
							num2 = ((longSubtitlesPanel._data.BgStyle != (LongSubtitlesData.EBgStyle)2) ? 1 : 3);
							continue;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto IL_0074;
						case 10:
							num2 = ((longSubtitlesPanel._data.BgStyle == LongSubtitlesData.EBgStyle.Black) ? 8 : 4);
							continue;
						case 2:
							canvasGroup = ((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComPanel_WhiteModelCanvasGroup;
							goto IL_00a0;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (longSubtitlesPanel._data != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_0074;
						case 9:
						{
							float num3 = Mathf.Max((longSubtitlesPanel._data.ImgBgDisappearDelay + longSubtitlesPanel._data.ImgBgFadeOut), (longSubtitlesPanel._data.TxtDisAppearDelay + longSubtitlesPanel._data.TxtFadeOut));
							int playingFlag = longSubtitlesPanel._playingFlag;
							((ETTask)(((LongSubtitlesPanel)(longSubtitlesPanel)).DelayHideSkipButton((longSubtitlesPanel._data.ImgBgDisappearDelay), (playingFlag)))).Coroutine();
							((ETTask)(((LongSubtitlesPanel)(longSubtitlesPanel)).DelayDoFade((longSubtitlesPanel._data.ImgBgDisappearDelay), (CanvasGroup)(canvasGroup), (1913848805), (longSubtitlesPanel._data.ImgBgFadeOut), (Ease)(1), (System.Action)(longSubtitlesPanel._onBgFadeOutStart), (playingFlag)))).Coroutine();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((long)ExprUtility.Multiply((num3), (474423589))), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_02c1;
						}
						case 8:
							canvasGroup = ((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComPanel_BlackModelCanvasGroup;
							goto IL_00a0;
						case 3:
							canvasGroup = ((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComImgBgCanvasGroup;
							goto IL_00a0;
						case 4:
							num2 = ((longSubtitlesPanel._data.BgStyle != (LongSubtitlesData.EBgStyle)ExprUtility.Xor((-2097817526), (-2097817525))) ? 11 : 2);
							continue;
						case 0:
							{
								((LongSubtitlesPanelBase)(longSubtitlesPanel)).OnEventPlayFinishedAction();
								break;
							}
							IL_0074:
							num2 = 0;
							continue;
							IL_02c1:
							num2 = 5;
							continue;
							IL_00a0:
							num2 = 9;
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
		private struct <OnOpen>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LongSubtitlesPanel <>4__this;

			public LongSubtitleNode node;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LongSubtitlesPanel longSubtitlesPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 12);
					LongSubtitlesPanel longSubtitlesPanel3 = default;
					ETTask eTTask = default;
					LongSubtitlesPanel longSubtitlesPanel2 = default;
					int delayFadeOut = default;
					while (true)
					{
						LongSubtitlesPanel longSubtitlesPanel4;
						int num3;
						switch (num2)
						{
						case 11:
							longSubtitlesPanel._data = new LongSubtitlesData();
							goto IL_0135;
						case 4:
							longSubtitlesPanel4 = longSubtitlesPanel3;
							num3 = (((Port)(node.output)).isConnected ? 1 : 0);
							goto IL_02d0;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0087;
						case 5:
							((ETTask)(eTTask)).GetResult();
							((LongSubtitleNode)(node)).SetDataTo((LongSubtitlesData)(longSubtitlesPanel._data));
							eTTask = ((ETTask)(((LongSubtitlesPanel)(longSubtitlesPanel)).UpdateData((LongSubtitlesData)(longSubtitlesPanel._data)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_014d;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014d;
						case 8:
							longSubtitlesPanel4 = longSubtitlesPanel3;
							num3 = 0;
							goto IL_02d0;
						case 7:
							((CanvasGroup)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComSubTitleCanvasGroup)).alpha = (1913848805);
							eTTask = ((ETTask)(((LongSubtitleNode)(node)).LoadSpriteAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0087;
						default:
							num2 = ((num == (1)) ? 9 : 10);
							continue;
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((ETTask)(eTTask)).GetResult();
							if (node.AsCutToNode)
							{
								longSubtitlesPanel3 = longSubtitlesPanel;
								num2 = 4;
							}
							else
							{
								longSubtitlesPanel3 = longSubtitlesPanel;
								num2 = 8;
							}
							continue;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							if (longSubtitlesPanel._data == null)
							{
								num2 = 11;
								continue;
							}
							goto IL_0135;
						case 0:
							{
								longSubtitlesPanel2.delayFadeOut = (byte)delayFadeOut != 0;
								((LongSubtitlesPanel)(longSubtitlesPanel)).PlayTimeline();
								flag = (byte)(1) != 0;
								break;
							}
							IL_014d:
							num2 = 1;
							continue;
							IL_0087:
							num2 = 5;
							continue;
							IL_02d0:
							delayFadeOut = num3;
							longSubtitlesPanel2 = longSubtitlesPanel4;
							num2 = 0;
							continue;
							IL_0135:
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
		private struct <OnOpen>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public bool prepare;

			public LongSubtitlesPanel <>4__this;

			public LongSubtitleNode node;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LongSubtitlesPanel longSubtitlesPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 5 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_027c;
						case 1:
							((ETTask)(eTTask)).GetResult();
							((LongSubtitleNode)(node)).SetDataTo((LongSubtitlesData)(longSubtitlesPanel._data));
							eTTask = ((ETTask)(((LongSubtitlesPanel)(longSubtitlesPanel)).UpdateData((LongSubtitlesData)(longSubtitlesPanel._data)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_025c;
						case 8:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							((CanvasGroup)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComSubTitleCanvasGroup)).alpha = (1913848805);
							eTTask = ((ETTask)(((LongSubtitleNode)(node)).LoadSpriteAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_027c;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_025c;
						case 10:
							flag = (byte)(1) != 0;
							break;
						case 3:
							if (longSubtitlesPanel._data == null)
							{
								num2 = 7;
								continue;
							}
							goto IL_01bb;
						case 11:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num != (1)) ? 2 : 0);
							continue;
						case 7:
							longSubtitlesPanel._data = new LongSubtitlesData();
							goto IL_01bb;
						case 2:
							num2 = ((!prepare) ? 10 : 3);
							continue;
						case 9:
							{
								((ETTask)(eTTask)).GetResult();
								((LongSubtitlesPanel)(longSubtitlesPanel)).ApplyPrepareState();
								flag = (byte)(1) != 0;
								break;
							}
							IL_027c:
							num2 = 1;
							continue;
							IL_025c:
							num2 = 9;
							continue;
							IL_01bb:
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
		private struct <OnOpen>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public bool prepare;

			public LongSubtitlesPanel <>4__this;

			public LongSubtitlesData d;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LongSubtitlesPanel longSubtitlesPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num2 = ((!prepare) ? 6 : 7);
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a2;
						case 9:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((LongSubtitlesPanel)(longSubtitlesPanel)).UpdateData((LongSubtitlesData)(d)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_00a2;
						case 7:
							longSubtitlesPanel.delayFadeOut = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							((CanvasGroup)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComSubTitleCanvasGroup)).alpha = (1913848805);
							eTTask = ((ETTask)(((LongSubtitlesData)(d)).LoadSpriteAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0124;
						default:
							num2 = ((num != (1)) ? 4 : 2);
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0124;
						case 6:
							flag = (byte)(1) != 0;
							break;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((LongSubtitlesPanel)(longSubtitlesPanel)).ApplyPrepareState();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00a2:
							num2 = 1;
							continue;
							IL_0124:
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
		private struct <OnOpen>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LongSubtitlesPanel <>4__this;

			public LongSubtitlesData d;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LongSubtitlesPanel longSubtitlesPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((LongSubtitlesPanel)(longSubtitlesPanel)).UpdateData((LongSubtitlesData)(d)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0108;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0108;
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0142;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							longSubtitlesPanel.delayFadeOut = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							((CanvasGroup)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComSubTitleCanvasGroup)).alpha = (1913848805);
							eTTask = ((ETTask)(((LongSubtitlesData)(d)).LoadSpriteAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0142;
						default:
							num2 = ((num == (1)) ? 1 : 2);
							continue;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								((LongSubtitlesPanel)(longSubtitlesPanel)).PlayTimeline();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0108:
							num2 = 4;
							continue;
							IL_0142:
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

			public LongSubtitlesPanel <>4__this;

			public System.Action onBgFadeOutStart;

			public LongSubtitlesData d;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LongSubtitlesPanel longSubtitlesPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c5;
						case 7:
							longSubtitlesPanel.delayFadeOut = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							longSubtitlesPanel._onBgFadeOutStart = onBgFadeOutStart;
							((CanvasGroup)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComSubTitleCanvasGroup)).alpha = (1913848805);
							eTTask = ((ETTask)(((LongSubtitlesData)(d)).LoadSpriteAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_015f;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015f;
						default:
							num2 = ((num == (1)) ? 5 : 7);
							continue;
						case 6:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((LongSubtitlesPanel)(longSubtitlesPanel)).UpdateData((LongSubtitlesData)(d)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00c5;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((LongSubtitlesPanel)(longSubtitlesPanel)).PlayTimeline();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_015f:
							num2 = 6;
							continue;
							IL_00c5:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LongSubtitlesPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LongSubtitlesPanel longSubtitlesPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							longSubtitlesPanel.delayFadeOut = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00c4;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c4;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00c4:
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
		private struct <PlayTimeline>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public LongSubtitlesPanel <>4__this;

			private int <curFlag>5__2;

			private CanvasGroup <ImgBg>5__3;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LongSubtitlesPanel longSubtitlesPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 3, 
						2 => 0, 
						3 => 10, 
						0 => 9, 
						_ => 28, 
					};
					ETTask<bool> awaiter2 = default;
					float num3 = default;
					UIEventP0 uIEventP2 = default;
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 35:
							num = (<>1__state = 1);
							<>u__1 = awaiter2;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						case 4:
							<ImgBg>5__3 = ((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComPanel_BlackModelCanvasGroup;
							goto IL_01d2;
						case 26:
							<ImgBg>5__3 = ((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComImgBgCanvasGroup;
							goto IL_01d2;
						case 16:
							if (!longSubtitlesPanel.delayFadeOut)
							{
								num2 = 19;
								continue;
							}
							break;
						case 3:
							awaiter2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0196;
						case 25:
							if (((ETTask<bool>)(awaiter2)).GetResult())
							{
								break;
							}
							goto IL_0673;
						case 34:
							num2 = ((longSubtitlesPanel._data.TxtAppearStyle != LongSubtitlesData.EAppearStyle.All) ? 21 : 36);
							continue;
						case 22:
							((Selectable)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComButtonButton)).interactable = (((byte)(1))) != 0;
							((GameObject)(((UnityEngine.Component)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComButtonButton)).gameObject)).SetActive(((longSubtitlesPanel._data.ShowSkipButton ? ((byte)1) : ((byte)0))) != 0);
							num3 = longSubtitlesPanel._data.ImgBgFadeIn;
							((ETTask)(((LongSubtitlesPanel)(longSubtitlesPanel)).DelayDoFade((1913848805), (CanvasGroup)(<ImgBg>5__3), (1908845755), (num3), (Ease)(1), (System.Action)(null), (<curFlag>5__2)))).Coroutine();
							((TweenerCore<float, float, FloatOptions>)(((CanvasGroup)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComButtonCanvasGroup)).DoFade((1908845755), (num3), (Ease)(ExprUtility.Xor((-2097817526), (-2097817525)))))).SetId((string)("LongSubtitlesID"));
							if (longSubtitlesPanel._data.TxtAppearDelay > 1913848805)
							{
								num2 = 2;
								continue;
							}
							goto IL_0673;
						case 19:
						{
							UIEventP0 uIEventP = ((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_EventPlayFinished;
							if (uIEventP == null)
							{
								uIEventP2 = uIEventP;
								num2 = 23;
							}
							else
							{
								uIEventP2 = uIEventP;
								num2 = 29;
							}
							continue;
						}
						case 14:
							((CanvasGroup)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComSubTitleCanvasGroup)).alpha = (1908845755);
							goto IL_088f;
						case 13:
							((ETTask)(awaiter)).GetResult();
							if (((LongSubtitlesPanel)(longSubtitlesPanel)).CheckCurTimelineStop((<curFlag>5__2)))
							{
								break;
							}
							goto IL_088f;
						case 18:
							num2 = ((!(longSubtitlesPanel._data.ImgBgFadeIn > 1913848805)) ? 1 : 20);
							continue;
						case 7:
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_LongSubtitlesFinish
							{
								closeImedia = ((byte)(0) != 0)
							}));
							goto IL_0544;
						case 5:
							((TweenerCore<float, float, FloatOptions>)(((CanvasGroup)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComSubTitleCanvasGroup)).DoFade((1908845755), (longSubtitlesPanel._data.TxtFadeIn), (Ease)(ExprUtility.Xor((-2097817526), (-2097817525)))))).SetId((string)("LongSubtitlesID"));
							awaiter2 = ((ETTask<bool>)(((LongSubtitlesPanel)(longSubtitlesPanel)).DelayAndCheckFlag((longSubtitlesPanel._data.TxtFadeIn), (<curFlag>5__2)))).GetAwaiter();
							if (!((ETTask<bool>)(awaiter2)).IsCompleted)
							{
								num2 = 35;
								continue;
							}
							goto IL_0196;
						case 11:
							num2 = ((longSubtitlesPanel._data.BgStyle == (LongSubtitlesData.EBgStyle)2) ? 26 : 33);
							continue;
						case 20:
							((CanvasGroup)(<ImgBg>5__3)).alpha = (1913848805);
							((CanvasGroup)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComButtonCanvasGroup)).alpha = (1913848805);
							goto IL_05b7;
						case 9:
							awaiter2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a2;
						case 10:
							awaiter2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0a17;
						case 15:
							<ImgBg>5__3 = ((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComPanel_WhiteModelCanvasGroup;
							goto IL_01d2;
						case 23:
							break;
						case 21:
							awaiter = ((ETTask)(((LongSubtitlesPanel)(longSubtitlesPanel)).TypewriterStart((<curFlag>5__2)))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 30;
								continue;
							}
							goto IL_03a1;
						case 1:
							((CanvasGroup)(<ImgBg>5__3)).alpha = (1908845755);
							((CanvasGroup)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComButtonCanvasGroup)).alpha = (1908845755);
							goto IL_05b7;
						case 6:
							num = (<>1__state = 3);
							<>u__1 = awaiter2;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = awaiter2;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						default:
							((LongSubtitlesPanel)(longSubtitlesPanel)).StopTimeline();
							<curFlag>5__2 = (longSubtitlesPanel._playingFlag += ExprUtility.Xor((-2097817526), (-2097817525)));
							((TypeWriter)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComSubTitleTypeWriter)).Stop();
							longSubtitlesPanel._isPlaying = (byte)(1) != 0;
							num2 = ((longSubtitlesPanel._data.BgStyle == LongSubtitlesData.EBgStyle.Black) ? 4 : 27);
							continue;
						case 29:
							((UIEventP0)(uIEventP2)).Invoke();
							break;
						case 2:
							awaiter2 = ((ETTask<bool>)(((LongSubtitlesPanel)(longSubtitlesPanel)).DelayAndCheckFlag((longSubtitlesPanel._data.TxtAppearDelay), (<curFlag>5__2)))).GetAwaiter();
							if (!((ETTask<bool>)(awaiter2)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_01a2;
						case 33:
							Log.Error((string)("LongSubtitlesPanel error: 枚举缺失"));
							<ImgBg>5__3 = ((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComPanel_BlackModelCanvasGroup;
							goto IL_01d2;
						case 31:
							((ETTask)(((LongSubtitlesPanel)(longSubtitlesPanel)).DelayDoFade((longSubtitlesPanel._data.ImgBgDisappearDelay), (CanvasGroup)(<ImgBg>5__3), (1913848805), (longSubtitlesPanel._data.ImgBgFadeOut), (Ease)(1), (System.Action)(longSubtitlesPanel._onBgFadeOutStart), (<curFlag>5__2)))).Coroutine();
							goto IL_0544;
						case 17:
							num3 = Mathf.Max((longSubtitlesPanel._data.ImgBgDisappearDelay + longSubtitlesPanel._data.ImgBgFadeOut), (ExprUtility.Add((longSubtitlesPanel._data.TxtDisAppearDelay), (longSubtitlesPanel._data.TxtFadeOut))));
							((ETTask)(((LongSubtitlesPanel)(longSubtitlesPanel)).DelayHideSkipButton((longSubtitlesPanel._data.ImgBgDisappearDelay), (<curFlag>5__2)))).Coroutine();
							if (num3 > 1913848805)
							{
								num2 = 24;
								continue;
							}
							goto IL_0486;
						case 37:
							if (((ETTask<bool>)(awaiter2)).GetResult())
							{
								break;
							}
							goto IL_0486;
						case 32:
							if (((ETTask<bool>)(awaiter2)).GetResult())
							{
								break;
							}
							goto IL_088f;
						case 12:
							((ETTask)(((LongSubtitlesPanel)(longSubtitlesPanel)).DelayDoFade((longSubtitlesPanel._data.TxtDisAppearDelay), (CanvasGroup)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComSubTitleCanvasGroup), (1913848805), (longSubtitlesPanel._data.TxtFadeOut), (Ease)(1), (System.Action)(null), (<curFlag>5__2)))).Coroutine();
							num2 = (longSubtitlesPanel.delayFadeOut ? 7 : 31);
							continue;
						case 27:
							num2 = ((longSubtitlesPanel._data.BgStyle != (LongSubtitlesData.EBgStyle)ExprUtility.Xor((-2097817526), (-2097817525))) ? 11 : 15);
							continue;
						case 24:
							awaiter2 = ((ETTask<bool>)(((LongSubtitlesPanel)(longSubtitlesPanel)).DelayAndCheckFlag((num3), (<curFlag>5__2)))).GetAwaiter();
							if (!((ETTask<bool>)(awaiter2)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0a17;
						case 36:
							((CanvasGroup)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComSubTitleCanvasGroup)).alpha = (1913848805);
							((TMP_Text)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComSubTitleTextMeshProUGUI)).maxVisibleCharacters = (((TMP_Text)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComSubTitleTextMeshProUGUI)).textInfo.characterCount);
							((TMP_Text)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComSubTitleTextMeshProUGUI)).SetText((string)(longSubtitlesPanel._data.Txt), (((byte)(1))) != 0);
							num2 = ((longSubtitlesPanel._data.TxtFadeIn == 1913848805) ? 14 : 5);
							continue;
						case 0:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03a1;
						case 30:
							{
								num = (<>1__state = 2);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							IL_0196:
							num2 = 32;
							continue;
							IL_088f:
							num2 = 12;
							continue;
							IL_0486:
							num2 = 16;
							continue;
							IL_03a1:
							num2 = 13;
							continue;
							IL_0a17:
							num2 = 37;
							continue;
							IL_01a2:
							num2 = 25;
							continue;
							IL_05b7:
							num2 = 22;
							continue;
							IL_01d2:
							num2 = 18;
							continue;
							IL_0673:
							num2 = 34;
							continue;
							IL_0544:
							num2 = 17;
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
					<>1__state = -2;
					<ImgBg>5__3 = null;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<ImgBg>5__3 = null;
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
		private struct <TypewriterStart>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LongSubtitlesPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LongSubtitlesPanel longSubtitlesPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComSubTitleTypeWriter.txtFadeIn = longSubtitlesPanel._data.TxtFadeIn;
							((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComSubTitleTypeWriter.txtFadeInNextDelay = longSubtitlesPanel._data.TxtFadeInNextDelay;
							((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComSubTitleTypeWriter.txtAppearStyle = (TypeWriterData.EAppearStyle)longSubtitlesPanel._data.TxtAppearStyle;
							eTTask = ((ETTask)(((TypeWriter)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComSubTitleTypeWriter)).Play())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0138;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0138;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0138:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <UpdateData>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LongSubtitlesPanel <>4__this;

			public LongSubtitlesData d;

			private LongSubtitlesData <>7__wrap1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LongSubtitlesPanel longSubtitlesPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 15 : 16);
					ETTask<Sprite> eTTask = default;
					TextMeshProUGUI textMeshProUGUI = default;
					TextMeshProUGUI textMeshProUGUI3 = default;
					Sprite imgSprite = default;
					TextMeshProUGUI textMeshProUGUI5 = default;
					Color color2 = default;
					while (true)
					{
						TextMeshProUGUI textMeshProUGUI2;
						Color color;
						Rect rect;
						switch (num2)
						{
						case 3:
							<>7__wrap1 = longSubtitlesPanel._data;
							eTTask = ((ETTask<Sprite>)(SpriteLoader.LoadSpriteAsync((string)(longSubtitlesPanel._data.ImgBg), (string)(null)))).GetAwaiter();
							if (!((ETTask<Sprite>)(eTTask)).IsCompleted)
							{
								num2 = 23;
								continue;
							}
							goto IL_05cc;
						case 11:
							textMeshProUGUI = ((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComSubTitleTextMeshProUGUI;
							((RectTransform)(((TMP_Text)(textMeshProUGUI)).rectTransform)).SetSizeWithCurrentAnchors((RectTransform.Axis)(0), (longSubtitlesPanel._data.TxtWidth));
							((TMP_Text)(textMeshProUGUI)).maxVisibleCharacters = (1275490744 ^ 0x4C07F727);
							((TMP_Text)(textMeshProUGUI)).text = (string)(longSubtitlesPanel._data.Txt);
							((TMP_Text)(textMeshProUGUI)).alignment = (TextAlignmentOptions)((int)((LongSubtitlesPanel)(longSubtitlesPanel)).GetCombinedAlignment((LongSubtitlesData.ETxtAlignmentH)((int)longSubtitlesPanel._data.TxtAlignmentH), (LongSubtitlesData.ETxtAlignmentV)((int)longSubtitlesPanel._data.TxtAlignmentV)));
							((TMP_Text)(textMeshProUGUI)).fontSize = (longSubtitlesPanel._data.FontSize);
							if (!longSubtitlesPanel._defaultTxtColorCaptured)
							{
								num2 = 21;
								continue;
							}
							goto IL_0510;
						case 17:
						{
							Vector2 vector2 = ((RectTransform)(((UnityEngine.Component)(YIUIFramework.Singleton<PanelMgr>.Inst.UICanvas)).GetComponent<RectTransform>())).sizeDelta;
							((AspectRatioFitter)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComImg_PicAspectRatioFitter)).aspectRatio = (vector2.x / vector2.y);
							goto IL_03e8;
						}
						case 14:
							((UIStateBinder)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComThreemodelswitching)).ApplyState((1));
							goto IL_05b4;
						case 0:
							textMeshProUGUI2 = textMeshProUGUI3;
							color = longSubtitlesPanel._data.TxtColor;
							goto IL_05f4;
						case 2:
							((UIStateBinder)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComThreemodelswitching)).ApplyState((2));
							goto IL_05b4;
						case 9:
						{
							AspectRatioFitter aspectRatioFitter = ((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComImg_PicAspectRatioFitter;
							rect = ((Sprite)(imgSprite)).rect;
							float num3 = ((Rect*)((nint)(&rect)))->width;
							rect = ((Sprite)(imgSprite)).rect;
							((AspectRatioFitter)(aspectRatioFitter)).aspectRatio = (num3 / ((Rect*)((nint)(&rect)))->height);
							goto IL_03e8;
						}
						case 19:
						{
							Sprite imgSprite2 = ((ETTask<Sprite>)(eTTask)).GetResult();
							<>7__wrap1.ImgSprite = imgSprite2;
							<>7__wrap1 = null;
							goto IL_025f;
						}
						case 13:
							num2 = ((d.BgStyle != (LongSubtitlesData.EBgStyle)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 14);
							continue;
						default:
							longSubtitlesPanel._data = d;
							((LongSubtitlesData)(longSubtitlesPanel._data)).ApplyTxtStyle();
							num2 = ((d.BgStyle == LongSubtitlesData.EBgStyle.Black) ? 2 : 13);
							continue;
						case 23:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							if (longSubtitlesPanel._data.BgStyle == (LongSubtitlesData.EBgStyle)2)
							{
								num2 = 8;
								continue;
							}
							goto IL_0318;
						case 15:
							eTTask = (ETTask<Sprite>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_05cc;
						case 21:
							longSubtitlesPanel._defaultTxtColor = ((Graphic)(textMeshProUGUI)).color;
							longSubtitlesPanel._defaultTxtColorCaptured = (byte)(1) != 0;
							goto IL_0510;
						case 4:
							((Graphic)(textMeshProUGUI5)).color = (color2);
							((Image)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComImgBgImage)).sprite = (Sprite)(longSubtitlesPanel._data.ImgSprite);
							((Graphic)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComImgBgImage)).color = (longSubtitlesPanel._data.ImgBgColor);
							num2 = ((!longSubtitlesPanel._data.EqualRatio) ? 17 : 12);
							continue;
						case 8:
							if (!string.IsNullOrEmpty(longSubtitlesPanel._data.ImgBg))
							{
								num2 = 3;
								continue;
							}
							goto IL_0318;
						case 18:
							rect = ((Sprite)(imgSprite)).rect;
							if (((Rect*)((nint)(&rect)))->height > 1913848805)
							{
								num2 = 9;
								continue;
							}
							goto IL_03e8;
						case 22:
							longSubtitlesPanel._data.ImgSprite = null;
							goto IL_025f;
						case 12:
							imgSprite = longSubtitlesPanel._data.ImgSprite;
							if ((UnityEngine.Object)(imgSprite) != (UnityEngine.Object)(null))
							{
								num2 = 18;
								continue;
							}
							goto IL_03e8;
						case 7:
							((UIStateBinder)(((LongSubtitlesPanelBase)(longSubtitlesPanel)).u_ComThreemodelswitching)).ApplyState((0));
							goto IL_05b4;
						case 1:
							if (d.BgStyle == (LongSubtitlesData.EBgStyle)2)
							{
								num2 = 7;
								continue;
							}
							goto IL_05b4;
						case 20:
						{
							TextMeshProUGUI textMeshProUGUI4 = textMeshProUGUI;
							if (!longSubtitlesPanel._data.ChangeTxtColor)
							{
								textMeshProUGUI3 = textMeshProUGUI4;
								num2 = 10;
							}
							else
							{
								textMeshProUGUI3 = textMeshProUGUI4;
								num2 = 0;
							}
							continue;
						}
						case 10:
							textMeshProUGUI2 = textMeshProUGUI3;
							color = longSubtitlesPanel._defaultTxtColor;
							goto IL_05f4;
						case 5:
							{
								((TMP_Text)(textMeshProUGUI)).ForceMeshUpdate((((byte)(0))) != 0, (((byte)(0))) != 0);
								Vector2 vector = ((TMP_Text)(textMeshProUGUI)).GetRenderedValues();
								((RectTransform)(((TMP_Text)(textMeshProUGUI)).rectTransform)).sizeDelta = (vector);
								((RectTransform)(((TMP_Text)(textMeshProUGUI)).rectTransform)).anchorMax = (new Vector2((float)longSubtitlesPanel._data.AlignmentH / -1492999995, (float)longSubtitlesPanel._data.AlignmentV / -1492999995));
								((RectTransform)(((TMP_Text)(textMeshProUGUI)).rectTransform)).anchorMin = (new Vector2((float)longSubtitlesPanel._data.AlignmentH / -1492999995, (float)longSubtitlesPanel._data.AlignmentV / -1492999995));
								((RectTransform)(((TMP_Text)(textMeshProUGUI)).rectTransform)).pivot = (new Vector2((float)longSubtitlesPanel._data.AlignmentH / -1492999995, (float)longSubtitlesPanel._data.AlignmentV / -1492999995));
								((RectTransform)(((TMP_Text)(textMeshProUGUI)).rectTransform)).anchoredPosition = (longSubtitlesPanel._data.TxtOffset);
								break;
							}
							IL_025f:
							num2 = 11;
							continue;
							IL_05f4:
							color2 = color;
							textMeshProUGUI5 = textMeshProUGUI2;
							num2 = 4;
							continue;
							IL_05b4:
							num2 = 6;
							continue;
							IL_03e8:
							num2 = 5;
							continue;
							IL_0318:
							num2 = 22;
							continue;
							IL_05cc:
							num2 = 19;
							continue;
							IL_0510:
							num2 = 20;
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

		public const string DoTweenID = "LongSubtitlesID";

		private LongSubtitlesData _data;

		private bool _isPlaying;

		private TMP_TextInfo _tmpInfo;

		private int _playingFlag;

		private System.Action _onBgFadeOutStart;

		private bool delayFadeOut;

		private Color _defaultTxtColor;

		private bool _defaultTxtColorCaptured;

		[AsyncStateMachine(typeof(<OnOpen>d__9))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		public unsafe ETTask<bool> OnOpen(LongSubtitleNode node)
		{
			<OnOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__11))]
		public unsafe ETTask<bool> OnOpen(LongSubtitleNode node, bool prepare)
		{
			<OnOpen>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.node = node;
			obj.prepare = prepare;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		public unsafe ETTask<bool> OnOpen(LongSubtitlesData d, bool prepare)
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.d = d;
			obj.prepare = prepare;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ApplyPrepareState()
		{
			int num = 0;
			CanvasGroup canvasGroup = default;
			while (true)
			{
				switch (num)
				{
				default:
					((LongSubtitlesPanel)(this)).StopTimeline();
					((TypeWriter)(((LongSubtitlesPanelBase)(this)).u_ComSubTitleTypeWriter)).Stop();
					canvasGroup = ((LongSubtitlesPanel)(this)).GetBgCanvasGroup();
					num = ((!(_data.ImgBgFadeIn > 1913848805)) ? 2 : 1);
					break;
				case 1:
					((CanvasGroup)(canvasGroup)).alpha = (1913848805);
					((CanvasGroup)(((LongSubtitlesPanelBase)(this)).u_ComButtonCanvasGroup)).alpha = (1913848805);
					return;
				case 2:
					((CanvasGroup)(canvasGroup)).alpha = (1908845755);
					((CanvasGroup)(((LongSubtitlesPanelBase)(this)).u_ComButtonCanvasGroup)).alpha = (1908845755);
					return;
				}
			}
		}

		private CanvasGroup GetBgCanvasGroup()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_data.BgStyle != LongSubtitlesData.EBgStyle.Black) ? 5 : 6);
					break;
				case 0:
					return ((LongSubtitlesPanelBase)(this)).u_ComPanel_WhiteModelCanvasGroup;
				case 5:
					num = ((_data.BgStyle == (LongSubtitlesData.EBgStyle)ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 4);
					break;
				case 1:
					return ((LongSubtitlesPanelBase)(this)).u_ComImgBgCanvasGroup;
				case 6:
					return ((LongSubtitlesPanelBase)(this)).u_ComPanel_BlackModelCanvasGroup;
				case 4:
					num = ((_data.BgStyle != (LongSubtitlesData.EBgStyle)2) ? 2 : 1);
					break;
				case 2:
					Log.Error((string)("LongSubtitlesPanel error: 枚举缺失"));
					return ((LongSubtitlesPanelBase)(this)).u_ComPanel_BlackModelCanvasGroup;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__15))]
		public unsafe ETTask<bool> OnOpen(LongSubtitlesData d)
		{
			<OnOpen>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.d = d;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__16))]
		public unsafe ETTask<bool> OnOpen(LongSubtitlesData d, System.Action onBgFadeOutStart)
		{
			<OnOpen>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.d = d;
			obj.onBgFadeOutStart = onBgFadeOutStart;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			((LongSubtitlesPanel)(this)).StopTimeline();
			_onBgFadeOutStart = null;
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OnUIClose
			{
				PanelName = "LongSubtitlesPanel"
			}));
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__18))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventPlayFinishedAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((LongSubtitlesPanel)(this)).StopTimeline();
					((Selectable)(((LongSubtitlesPanelBase)(this)).u_ComButtonButton)).interactable = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_LongSubtitlesFinish
					{
						closeImedia = ((byte)(1) != 0)
					}));
					if (!delayFadeOut)
					{
						break;
					}
					return;
				case 1:
					((ETTask)(((BasePanel)(this)).CloseAsync((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).Coroutine();
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OnUIClose
					{
						PanelName = "LongSubtitlesPanel"
					}));
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<UpdateData>d__20))]
		public unsafe ETTask UpdateData(LongSubtitlesData d)
		{
			<UpdateData>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.d = d;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayTimeline>d__21))]
		public void PlayTimeline()
		{
			<PlayTimeline>d__21 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		[AsyncStateMachine(typeof(<DelayFadeOutMsg>d__22))]
		private unsafe ETTask DelayFadeOutMsg()
		{
			<DelayFadeOutMsg>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<DelayHideSkipButton>d__23))]
		private unsafe ETTask DelayHideSkipButton(float delay, int timelineFlag)
		{
			<DelayHideSkipButton>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.delay = delay;
			obj.timelineFlag = timelineFlag;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void HideSkipButton()
		{
			((Selectable)(((LongSubtitlesPanelBase)(this)).u_ComButtonButton)).interactable = (((byte)(0))) != 0;
			((GameObject)(((UnityEngine.Component)(((LongSubtitlesPanelBase)(this)).u_ComButtonButton)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		public void StopTimeline()
		{
			_isPlaying = (byte)(0) != 0;
			((TypeWriter)(((LongSubtitlesPanelBase)(this)).u_ComSubTitleTypeWriter)).Stop();
			DOTween.Kill(("LongSubtitlesID"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		[AsyncStateMachine(typeof(<TypewriterStart>d__26))]
		private unsafe ETTask TypewriterStart(int curFlag)
		{
			<TypewriterStart>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<DelayDoFade>d__27))]
		private unsafe ETTask DelayDoFade(float delay, CanvasGroup group, float alpha, float duration, Ease ease, System.Action startAction = null, int timelineFlag = 0)
		{
			<DelayDoFade>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.delay = delay;
			obj.group = group;
			obj.alpha = alpha;
			obj.duration = duration;
			obj.ease = ease;
			obj.startAction = startAction;
			obj.timelineFlag = timelineFlag;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<DelayButtonInteractable>d__28))]
		private unsafe ETTask DelayButtonInteractable(float delay, bool interactable)
		{
			<DelayButtonInteractable>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.delay = delay;
			obj.interactable = interactable;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<DelayAndCheckFlag>d__29))]
		private unsafe ETTask<bool> DelayAndCheckFlag(float delay, int flag)
		{
			<DelayAndCheckFlag>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.delay = delay;
			obj.flag = flag;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool CheckCurTimelineStop(int curFlag)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (_isPlaying ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return (byte)(1) != 0;
				}
				num = ((curFlag != _playingFlag) ? 2 : 1);
			}
		}

		public TextAlignmentOptions GetCombinedAlignment(LongSubtitlesData.ETxtAlignmentH horizontal, LongSubtitlesData.ETxtAlignmentV vertical)
		{
			int num;
			switch (horizontal)
			{
			case LongSubtitlesData.ETxtAlignmentH.Left:
				switch (vertical)
				{
				case LongSubtitlesData.ETxtAlignmentV.Middle:
					break;
				case LongSubtitlesData.ETxtAlignmentV.Top:
					goto IL_00d4;
				default:
					goto IL_0128;
				case LongSubtitlesData.ETxtAlignmentV.Bottom:
					goto IL_014a;
				}
				num = 1;
				break;
			default:
				goto IL_0128;
			case LongSubtitlesData.ETxtAlignmentH.Center:
				switch (vertical)
				{
				case LongSubtitlesData.ETxtAlignmentV.Bottom:
					goto IL_0155;
				case LongSubtitlesData.ETxtAlignmentV.Top:
					goto IL_01b1;
				case LongSubtitlesData.ETxtAlignmentV.Middle:
					goto IL_01e3;
				}
				goto IL_0128;
			case LongSubtitlesData.ETxtAlignmentH.Right:
				switch (vertical)
				{
				case LongSubtitlesData.ETxtAlignmentV.Bottom:
					break;
				case LongSubtitlesData.ETxtAlignmentV.Middle:
					goto IL_00b1;
				case LongSubtitlesData.ETxtAlignmentV.Top:
					goto IL_011b;
				default:
					goto IL_0128;
				}
				num = 6;
				break;
			case LongSubtitlesData.ETxtAlignmentH.Justified:
				{
					switch (vertical)
					{
					case LongSubtitlesData.ETxtAlignmentV.Bottom:
						break;
					default:
						goto IL_0128;
					case LongSubtitlesData.ETxtAlignmentV.Middle:
						goto IL_0207;
					case LongSubtitlesData.ETxtAlignmentV.Top:
						goto IL_0229;
					}
					num = 3;
					break;
				}
				IL_0229:
				num = 5;
				break;
				IL_0207:
				num = 4;
				break;
				IL_0128:
				num = 0;
				break;
				IL_011b:
				num = 11;
				break;
				IL_00b1:
				num = 9;
				break;
				IL_00d4:
				num = 12;
				break;
				IL_01e3:
				num = 2;
				break;
				IL_01b1:
				num = 7;
				break;
				IL_0155:
				num = 10;
				break;
				IL_014a:
				num = 8;
				break;
			}
			return num switch
			{
				6 => (TextAlignmentOptions)1028, 
				4 => (TextAlignmentOptions)ExprUtility.Add((1520485355), (-1520481251)), 
				8 => (TextAlignmentOptions)(1025), 
				10 => (TextAlignmentOptions)(1026), 
				0 => (TextAlignmentOptions)ExprUtility.Multiply((1251504971), (-1265344157)), 
				7 => (TextAlignmentOptions)(258), 
				11 => (TextAlignmentOptions)(260), 
				9 => (TextAlignmentOptions)516, 
				3 => (TextAlignmentOptions)(1032), 
				1 => (TextAlignmentOptions)(513), 
				2 => (TextAlignmentOptions)(514), 
				5 => (TextAlignmentOptions)ExprUtility.Xor((-451745045), (-451744797)), 
				_ => (TextAlignmentOptions)(257), 
			};
		}

		private unsafe void ResizeImage(Image image)
		{
			int num = 1;
			RectTransform rectTransform3 = default;
			float num3 = default;
			float num5 = default;
			float num2 = default;
			float num6 = default;
			float num4 = default;
			RectTransform rectTransform = default;
			while (true)
			{
				RectTransform rectTransform2;
				switch (num)
				{
				case 0:
					rectTransform2 = rectTransform3;
					num3 = num5 / num2;
					goto IL_0110;
				case 3:
					rectTransform2 = rectTransform3;
					num3 = num6 / num4;
					goto IL_0110;
				case 2:
					{
						((RectTransform)(rectTransform)).sizeDelta = (new Vector2(ExprUtility.Multiply((num2), (num3)), ExprUtility.Multiply((num4), (num3))));
						return;
					}
					IL_0110:
					rectTransform = rectTransform2;
					num = 2;
					continue;
				}
				RectTransform rectTransform4 = ((UnityEngine.Component)(image)).GetComponent<RectTransform>();
				Rect rect = ((Sprite)(((Image)(image)).sprite)).rect;
				num2 = ((Rect*)((nint)(&rect)))->width;
				rect = ((Sprite)(((Image)(image)).sprite)).rect;
				num4 = ((Rect*)((nint)(&rect)))->height;
				float num7 = num2 / num4;
				rect = ((RectTransform)(((LongSubtitlesPanelBase)(this)).u_ComUI_LongSuntitleRectTransform)).rect;
				num5 = ((Rect*)((nint)(&rect)))->width;
				rect = ((RectTransform)(((LongSubtitlesPanelBase)(this)).u_ComUI_LongSuntitleRectTransform)).rect;
				num6 = ((Rect*)((nint)(&rect)))->height;
				if (ExprUtility.Divide((num5), (num6)) > num7)
				{
					rectTransform3 = rectTransform4;
					num = 3;
				}
				else
				{
					rectTransform3 = rectTransform4;
					num = 0;
				}
			}
		}
	}
}
