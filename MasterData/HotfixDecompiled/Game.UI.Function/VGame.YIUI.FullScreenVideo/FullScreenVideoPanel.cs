namespace VGame.YIUI.FullScreenVideo
{
	[PanelEvent]
	public sealed class FullScreenVideoPanel : FullScreenVideoPanelBase, IYIUIOpen<string, VideoEventObserver>, IYIUIOpen, IYIUIOpen<string, VideoEventObserver, VideoFadeData>, IYIUIOpen<string, VideoEventObserver, VideoFadeData, VideoSetting>, IYIUIOpen<bool>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ArmFadeIn>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int flag;

			public FullScreenVideoPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FullScreenVideoPanel fullScreenVideoPanel = <>4__this;
				try
				{
					if (num != 0)
					{
						goto IL_0093;
					}
					int num2 = 6;
					goto IL_0037;
					IL_0037:
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d7;
						case 7:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00d7;
						case 3:
							if (((FullScreenVideoPanel)(fullScreenVideoPanel)).SetVideoAlpha((1913848805)))
							{
								goto end_IL_0037;
							}
							num2 = 7;
							continue;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							if (((VideoFadeData)(fullScreenVideoPanel._fade)).HasFadeIn)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_0037;
						default:
							if (flag == fullScreenVideoPanel._fadeFlag)
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0037;
						case 2:
							if (fullScreenVideoPanel._fade == null)
							{
								goto end_IL_0037;
							}
							num2 = 0;
							continue;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d7:
							num2 = 1;
							continue;
						}
						goto IL_0093;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_0093:
					num2 = 4;
					goto IL_0037;
					end_IL_002b:;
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
		private struct <FadeOutAndFinish>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public FullScreenVideoPanel <>4__this;

			public int flag;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FullScreenVideoPanel fullScreenVideoPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 3);
					VideoEventObserver videoEventObserver2 = default;
					Func<ETTask> func = default;
					ETTask<bool> eTTask = default;
					float fadeOut = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
						{
							VideoEventObserver videoEventObserver = fullScreenVideoPanel._videoEventObserver;
							if (videoEventObserver == null)
							{
								videoEventObserver2 = videoEventObserver;
								num2 = 7;
							}
							else
							{
								videoEventObserver2 = videoEventObserver;
								num2 = 10;
							}
							continue;
						}
						case 10:
						{
							Func<ETTask> onVideoFadeOutStart = videoEventObserver2.OnVideoFadeOutStart;
							if (onVideoFadeOutStart == null)
							{
								func = onVideoFadeOutStart;
								num2 = 2;
							}
							else
							{
								func = onVideoFadeOutStart;
								num2 = 6;
							}
							continue;
						}
						case 8:
							((CriVideoPanel)(((FullScreenVideoPanelBase)(fullScreenVideoPanel)).u_ComCriVideoPanelCriVideoPanel)).PauseVideo((((byte)(0))) != 0);
							goto IL_0123;
						case 1:
							if (fullScreenVideoPanel._fade == null)
							{
								break;
							}
							num2 = 11;
							continue;
						case 2:
						case 7:
							num2 = 13;
							continue;
						case 5:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b0;
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							eTTask = ((ETTask<bool>)(((FullScreenVideoPanel)(fullScreenVideoPanel)).FadeVideoAlpha((((FullScreenVideoPanel)(fullScreenVideoPanel)).GetVideoAlpha()), (1913848805), (fadeOut), (flag)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_00b0;
						default:
							if (!fullScreenVideoPanel._fadeOutStarted)
							{
								num2 = 1;
								continue;
							}
							break;
						case 6:
							func();
							goto case 2;
						case 11:
							((GameObject)(((UnityEngine.Component)(((FullScreenVideoPanelBase)(fullScreenVideoPanel)).u_ComOptionsRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							fullScreenVideoPanel._fadeOutStarted = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							fadeOut = fullScreenVideoPanel._fade.FadeOut;
							((CriVideoPanel)(((FullScreenVideoPanelBase)(fullScreenVideoPanel)).u_ComCriVideoPanelCriVideoPanel)).SetVideoLoop((((byte)(0))) != 0);
							if (((VideoFadeData)(fullScreenVideoPanel._fade)).HoldLastFrame)
							{
								num2 = 8;
								continue;
							}
							goto IL_0123;
						case 12:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								break;
							}
							num2 = 0;
							continue;
						case 0:
							{
								((FullScreenVideoPanel)(fullScreenVideoPanel)).InvokeVideoFinish();
								break;
							}
							IL_0123:
							num2 = 4;
							continue;
							IL_00b0:
							num2 = 12;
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
		private struct <FadeVideoAlpha>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public float duration;

			public FullScreenVideoPanel <>4__this;

			public float to;

			public int flag;

			public float from;

			private float <elapsed>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FullScreenVideoPanel fullScreenVideoPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 11 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((!(duration <= 1913848805)) ? 10 : 7);
							continue;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0159;
						case 3:
							num2 = ((<elapsed>5__2 < duration) ? 5 : 2);
							continue;
						case 7:
							((FullScreenVideoPanel)(fullScreenVideoPanel)).SetVideoAlpha((to));
							flag = this.flag == fullScreenVideoPanel._fadeFlag;
							break;
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0159;
						case 4:
							if (!fullScreenVideoPanel._videoPaused)
							{
								num2 = 8;
								continue;
							}
							goto IL_0135;
						case 8:
						{
							<elapsed>5__2 = ExprUtility.Add((<elapsed>5__2), (Time.deltaTime));
							float num3 = Mathf.Lerp((from), (to), (Mathf.Clamp01((<elapsed>5__2 / duration))));
							((FullScreenVideoPanel)(fullScreenVideoPanel)).SetVideoAlpha((num3));
							goto IL_0135;
						}
						case 6:
							flag = (byte)(0) != 0;
							break;
						case 10:
							((FullScreenVideoPanel)(fullScreenVideoPanel)).SetVideoAlpha((from));
							<elapsed>5__2 = 1913848805;
							goto IL_0135;
						case 1:
							((ETTask)(eTTask)).GetResult();
							num2 = ((this.flag != fullScreenVideoPanel._fadeFlag) ? 6 : 4);
							continue;
						case 2:
							{
								((FullScreenVideoPanel)(fullScreenVideoPanel)).SetVideoAlpha((to));
								flag = (byte)(1) != 0;
								break;
							}
							IL_0159:
							num2 = 1;
							continue;
							IL_0135:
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

			public FullScreenVideoPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FullScreenVideoPanel fullScreenVideoPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00df;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00df;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((FullScreenVideoPanel)(fullScreenVideoPanel)).StopFadeFlow();
								fullScreenVideoPanel._fade = null;
								((FullScreenVideoPanel)(fullScreenVideoPanel)).ResetVideoAlpha();
								((FullScreenVideoPanel)(fullScreenVideoPanel)).SetColorBgActive((((byte)(0))) != 0);
								((FullScreenVideoPanel)(fullScreenVideoPanel)).RegisterEvent();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00df:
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
		private struct <OnOpen>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public FullScreenVideoPanel <>4__this;

			public bool showBg;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FullScreenVideoPanel fullScreenVideoPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_007d;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007d;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((FullScreenVideoPanel)(fullScreenVideoPanel)).SetColorBgActive(((showBg ? ((byte)1) : ((byte)0))) != 0);
								flag = (byte)(1) != 0;
								break;
							}
							IL_007d:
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
		private struct <OnOpen>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public FullScreenVideoPanel <>4__this;

			public string url;

			public VideoEventObserver observer;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FullScreenVideoPanel fullScreenVideoPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0074;
						default:
							eTTask = ((ETTask<bool>)(((FullScreenVideoPanel)(fullScreenVideoPanel)).OpenVideo((string)(url), (VideoEventObserver)(observer), (VideoFadeData)(null), (VideoSetting)(null)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0074;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0074:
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public FullScreenVideoPanel <>4__this;

			public string url;

			public VideoEventObserver observer;

			public VideoFadeData fade;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FullScreenVideoPanel fullScreenVideoPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<bool>)(((FullScreenVideoPanel)(fullScreenVideoPanel)).OpenVideo((string)(url), (VideoEventObserver)(observer), (VideoFadeData)(fade), (VideoSetting)(null)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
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
		private struct <OnOpen>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public FullScreenVideoPanel <>4__this;

			public string url;

			public VideoEventObserver observer;

			public VideoFadeData fade;

			public VideoSetting setting;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FullScreenVideoPanel fullScreenVideoPanel = <>4__this;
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
							eTTask = ((ETTask<bool>)(((FullScreenVideoPanel)(fullScreenVideoPanel)).OpenVideo((string)(url), (VideoEventObserver)(observer), (VideoFadeData)(fade), (VideoSetting)(setting)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00fb;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fb;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00fb:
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
		private struct <OpenVideo>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public FullScreenVideoPanel <>4__this;

			public VideoFadeData fade;

			public VideoEventObserver observer;

			public string url;

			public VideoSetting setting;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FullScreenVideoPanel fullScreenVideoPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 26);
					int num26 = default;
					CriVideoPanel criVideoPanel6 = default;
					object obj8 = default;
					int num13 = default;
					CriVideoPanel criVideoPanel2 = default;
					object obj2 = default;
					int num11 = default;
					VideoSetting videoSetting = default;
					int num20 = default;
					int num18 = default;
					object obj7 = default;
					CriVideoPanel criVideoPanel5 = default;
					int num16 = default;
					ETTask eTTask = default;
					int num7 = default;
					CriVideoPanel criVideoPanel = default;
					object obj = default;
					int num8 = default;
					int num9 = default;
					int num10 = default;
					int num6 = default;
					FullScreenVideoPanel fullScreenVideoPanel3 = default;
					int num27 = default;
					int num4 = default;
					int num23 = default;
					FullScreenVideoPanel fullScreenVideoPanel5 = default;
					object obj5 = default;
					while (true)
					{
						int num14;
						CriVideoPanel criVideoPanel3;
						object obj3;
						int num12;
						int num25;
						int num15;
						CriVideoPanel criVideoPanel4;
						object obj6;
						int num17;
						int num19;
						int num21;
						int num5;
						FullScreenVideoPanel fullScreenVideoPanel4;
						object obj4;
						int num3;
						FullScreenVideoPanel fullScreenVideoPanel2;
						switch (num2)
						{
						case 17:
							num14 = num26;
							criVideoPanel3 = criVideoPanel6;
							obj3 = obj8;
							num12 = (((((VideoFadeData)(fullScreenVideoPanel._fade)).HoldFirstFrame ? 1 : 0) == 0) ? 1 : 0);
							goto IL_05af;
						case 6:
						{
							int num29 = num13;
							CriVideoPanel criVideoPanel8 = criVideoPanel2;
							object obj9 = obj2;
							int num30 = num11;
							int num31 = ExprUtility.Multiply((-1691519837), (0));
							VideoSetting videoSetting2 = setting;
							if (videoSetting2 == null)
							{
								videoSetting = videoSetting2;
								num20 = num31;
								num18 = num30;
								obj7 = obj9;
								criVideoPanel5 = criVideoPanel8;
								num16 = num29;
								num2 = 12;
							}
							else
							{
								videoSetting = videoSetting2;
								num20 = num31;
								num18 = num30;
								obj7 = obj9;
								criVideoPanel5 = criVideoPanel8;
								num16 = num29;
								num2 = 4;
							}
							continue;
						}
						case 10:
							num25 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0553;
						case 26:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0462;
						case 4:
							num15 = num16;
							criVideoPanel4 = criVideoPanel5;
							obj6 = obj7;
							num17 = num18;
							num19 = num20;
							num21 = (videoSetting.Loop ? 1 : 0);
							goto IL_05f3;
						case 22:
							num5 = num7;
							((CriVideoPanel)(criVideoPanel)).SetVideoAutoSound((string)(obj), (((byte)num8)) != 0, (((byte)num9)) != 0, (((byte)num10)) != 0);
							if (setting != null)
							{
								num6 = num5;
								num2 = 0;
								continue;
							}
							goto IL_0627;
						case 23:
						{
							string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(fullScreenVideoPanel.mUrl);
							fileNameWithoutExtension = ZString.Concat((string)("视频"), (string)(fileNameWithoutExtension));
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_OnCutsceneInfoChange evt_OnCutsceneInfoChange = new Evt_OnCutsceneInfoChange
							{
								isAdd = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
								cutsceneName = fileNameWithoutExtension
							};
							TraceRt.ViewEnter((39317169));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_OnCutsceneInfoChange));
							TraceRt.ViewExit();
							goto IL_047a;
						}
						case 16:
							num5 = num6;
							((CriVideoPanel)(((FullScreenVideoPanelBase)(fullScreenVideoPanel)).u_ComCriVideoPanelCriVideoPanel)).SetEndLoop((setting.EndLoop));
							goto IL_0627;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0462;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 18:
							if (!string.IsNullOrEmpty(fullScreenVideoPanel.mUrl))
							{
								num2 = 23;
								continue;
							}
							goto IL_047a;
						case 11:
							fullScreenVideoPanel4 = fullScreenVideoPanel3;
							obj4 = null;
							goto IL_0543;
						case 14:
						{
							int num28 = num27;
							CriVideoPanel criVideoPanel7 = ((FullScreenVideoPanelBase)(fullScreenVideoPanel)).u_ComCriVideoPanelCriVideoPanel;
							string mUrl = fullScreenVideoPanel.mUrl;
							if (fullScreenVideoPanel._fade != null)
							{
								obj8 = mUrl;
								criVideoPanel6 = criVideoPanel7;
								num26 = num28;
								num2 = 17;
							}
							else
							{
								obj8 = mUrl;
								criVideoPanel6 = criVideoPanel7;
								num26 = num28;
								num2 = 15;
							}
							continue;
						}
						case 24:
							num3 = num4;
							((FullScreenVideoPanel)(fullScreenVideoPanel)).SetColorBgActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((FullScreenVideoPanel)(fullScreenVideoPanel)).ResetVideoAlpha();
							goto IL_057d;
						case 12:
							num15 = num16;
							criVideoPanel4 = criVideoPanel5;
							obj6 = obj7;
							num17 = num18;
							num19 = num20;
							num21 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_05f3;
						case 15:
							num14 = num26;
							criVideoPanel3 = criVideoPanel6;
							obj3 = obj8;
							num12 = 1;
							goto IL_05af;
						case 13:
							num25 = (((VideoFadeData)(fullScreenVideoPanel._fade)).HasFadeIn ? 1 : 0);
							goto IL_0553;
						case 9:
							((ETTask)(((FullScreenVideoPanel)(fullScreenVideoPanel)).ArmFadeIn((fullScreenVideoPanel._fadeFlag)))).Coroutine();
							goto IL_04c1;
						case 19:
						{
							int num24 = num6;
							((CriVideoPanel)(((FullScreenVideoPanelBase)(fullScreenVideoPanel)).u_ComCriVideoPanelCriVideoPanel)).CanOperate = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
							if (num24 != 0)
							{
								num2 = 9;
								continue;
							}
							goto IL_04c1;
						}
						case 20:
						{
							int num22 = num23;
							if (num22 != 0)
							{
								num4 = num22;
								num2 = 7;
							}
							else
							{
								num4 = num22;
								num2 = 24;
							}
							continue;
						}
						case 21:
							fullScreenVideoPanel5._fade = (VideoFadeData)obj5;
							fullScreenVideoPanel._videoPaused = (byte)(0) != 0;
							fullScreenVideoPanel._videoTotalTime = 1913848805;
							fullScreenVideoPanel._videoFrameRate = 1913848805;
							((FullScreenVideoPanel)(fullScreenVideoPanel)).RegisterEvent();
							fullScreenVideoPanel._videoEventObserver = observer;
							fullScreenVideoPanel.mUrl = url;
							num2 = ((fullScreenVideoPanel._fade == null) ? 10 : 13);
							continue;
						case 5:
							fullScreenVideoPanel4 = fullScreenVideoPanel3;
							obj4 = fade;
							goto IL_0543;
						case 25:
							fullScreenVideoPanel2 = fullScreenVideoPanel3;
							if (!((VideoFadeData)(fade)).HasFade)
							{
								goto IL_0527;
							}
							fullScreenVideoPanel3 = fullScreenVideoPanel2;
							num2 = 5;
							continue;
						case 0:
							num5 = num6;
							if (setting.Loop)
							{
								num6 = num5;
								num2 = 16;
								continue;
							}
							goto IL_0627;
						case 3:
							((ETTask)(eTTask)).GetResult();
							((FullScreenVideoPanel)(fullScreenVideoPanel)).StopFadeFlow();
							fullScreenVideoPanel2 = fullScreenVideoPanel;
							if (fade != null)
							{
								fullScreenVideoPanel3 = fullScreenVideoPanel2;
								num2 = 25;
								continue;
							}
							goto IL_0527;
						case 7:
							num3 = num4;
							((FullScreenVideoPanel)(fullScreenVideoPanel)).SetColorBgActive((((byte)(0))) != 0);
							((FullScreenVideoPanel)(fullScreenVideoPanel)).SetVideoAlpha((1913848805));
							goto IL_057d;
						case 8:
							{
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_047a:
							num2 = 8;
							continue;
							IL_0527:
							fullScreenVideoPanel3 = fullScreenVideoPanel2;
							num2 = 11;
							continue;
							IL_05af:
							num11 = num12;
							obj2 = obj3;
							criVideoPanel2 = criVideoPanel3;
							num13 = num14;
							num2 = 6;
							continue;
							IL_0627:
							num6 = num5;
							num2 = 19;
							continue;
							IL_05f3:
							num10 = num21;
							num9 = num19;
							num8 = num17;
							obj = obj6;
							criVideoPanel = criVideoPanel4;
							num7 = num15;
							num2 = 22;
							continue;
							IL_0462:
							num2 = 3;
							continue;
							IL_04c1:
							num2 = 18;
							continue;
							IL_057d:
							num27 = num3;
							num2 = 14;
							continue;
							IL_0553:
							num23 = num25;
							num2 = 20;
							continue;
							IL_0543:
							obj5 = obj4;
							fullScreenVideoPanel5 = fullScreenVideoPanel4;
							num2 = 21;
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
		private struct <RunFadeFlow>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public FullScreenVideoPanel <>4__this;

			private int <flag>5__2;

			private VideoFadeData <fade>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FullScreenVideoPanel fullScreenVideoPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 8, 
						1 => 4, 
						2 => 14, 
						_ => 3, 
					};
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							<flag>5__2 = (fullScreenVideoPanel._fadeFlag += 1);
							fullScreenVideoPanel._fadeOutStarted = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							<fade>5__3 = fullScreenVideoPanel._fade;
							if (<fade>5__3 == null)
							{
								break;
							}
							num2 = 11;
							continue;
						case 10:
							((CriVideoPanel)(((FullScreenVideoPanelBase)(fullScreenVideoPanel)).u_ComCriVideoPanelCriVideoPanel)).Playing = (((byte)(1))) != 0;
							((CriVideoPanel)(((FullScreenVideoPanelBase)(fullScreenVideoPanel)).u_ComCriVideoPanelCriVideoPanel)).PlayOrResumeVideo();
							goto IL_0095;
						case 6:
							eTTask2 = ((ETTask<bool>)(((FullScreenVideoPanel)(fullScreenVideoPanel)).FadeVideoAlpha((1913848805), (1908845755), (<fade>5__3.FadeIn), (<flag>5__2)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_0308;
						case 5:
							if (!((ETTask<bool>)(eTTask2)).GetResult())
							{
								break;
							}
							num2 = 1;
							continue;
						case 13:
							if (((CriVideoPanel)(((FullScreenVideoPanelBase)(fullScreenVideoPanel)).u_ComCriVideoPanelCriVideoPanel)).VideoLoop)
							{
								break;
							}
							num2 = 12;
							continue;
						case 15:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 9:
							((FullScreenVideoPanel)(fullScreenVideoPanel)).ResetVideoAlpha();
							goto IL_0095;
						case 17:
							if (((VideoFadeData)(<fade>5__3)).HoldFirstFrame)
							{
								num2 = 10;
								continue;
							}
							goto IL_0095;
						case 4:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0401;
						case 11:
							num2 = ((!((VideoFadeData)(<fade>5__3)).HasFadeIn) ? 9 : 6);
							continue;
						case 1:
							eTTask = ((ETTask)(((FullScreenVideoPanel)(fullScreenVideoPanel)).FadeOutAndFinish((<flag>5__2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_0419;
						case 12:
							eTTask2 = ((ETTask<bool>)(((FullScreenVideoPanel)(fullScreenVideoPanel)).WaitFadeOutTiming((<flag>5__2)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0401;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0419;
						case 16:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							if (((VideoFadeData)(<fade>5__3)).HasFadeOut)
							{
								num2 = 13;
								continue;
							}
							break;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 18:
							if (((ETTask<bool>)(eTTask2)).GetResult())
							{
								num2 = 17;
								continue;
							}
							break;
						case 8:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0308;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0095:
							num2 = 0;
							continue;
							IL_0419:
							num2 = 2;
							continue;
							IL_0401:
							num2 = 5;
							continue;
							IL_0308:
							num2 = 18;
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
					<fade>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<fade>5__3 = null;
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
		private struct <WaitFadeOutTiming>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public FullScreenVideoPanel <>4__this;

			public int flag;

			private WwiseCriManaMovieController <ctrl>5__2;

			private bool <started>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FullScreenVideoPanel fullScreenVideoPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 23 : 8);
					float num5 = default;
					float num6 = default;
					double num3 = default;
					ETTask eTTask = default;
					ref <WaitFadeOutTiming>d__35 reference2 = default;
					ref <WaitFadeOutTiming>d__35 reference3 = default;
					object obj2 = default;
					while (true)
					{
						float num7;
						ref <WaitFadeOutTiming>d__35 reference;
						object obj;
						switch (num2)
						{
						case 2:
						{
							float num4 = num5;
							num6 = Mathf.Max((1913848805), (fullScreenVideoPanel._videoTotalTime - num4));
							goto IL_03c5;
						}
						case 9:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 20:
							num6 = Mathf.Max((1913848805), (fullScreenVideoPanel._videoTotalTime - fullScreenVideoPanel._fade.FadeOut));
							goto IL_03c5;
						case 21:
							num2 = ((!((WwiseCriManaMovieController)(<ctrl>5__2)).TryGetCurrentTimeSeconds(out num3)) ? 3 : 12);
							continue;
						case 12:
							<started>5__3 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							num2 = ((fullScreenVideoPanel._fade.Mode == EVideoFadeMode.Sync) ? 20 : 1);
							continue;
						case 17:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_028b;
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (!(UnityEngine.Object)(((FullScreenVideoPanelBase)(fullScreenVideoPanel)).u_ComCriVideoPanelCriVideoPanel) != (UnityEngine.Object)(null))
							{
								reference2 = ref this;
								num2 = 0;
							}
							else
							{
								reference2 = ref this;
								num2 = 7;
							}
							continue;
						case 23:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_028b;
						case 16:
							if (fullScreenVideoPanel._fade != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_01ef;
						case 13:
							flag = (byte)(0) != 0;
							break;
						case 15:
							if ((float)num3 >= num6)
							{
								num2 = 22;
								continue;
							}
							goto IL_0406;
						case 24:
							<started>5__3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto IL_0406;
						case 18:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 19:
							flag = (byte)(0) != 0;
							break;
						case 25:
							((ETTask)(eTTask)).GetResult();
							if (this.flag == fullScreenVideoPanel._fadeFlag)
							{
								num2 = 16;
								continue;
							}
							goto IL_01ef;
						case 5:
							num7 = ExprUtility.Divide((-1719887780), (fullScreenVideoPanel._videoFrameRate));
							goto IL_0489;
						case 4:
							((FullScreenVideoPanel)(fullScreenVideoPanel)).CacheVideoTimeInfo();
							goto IL_0406;
						case 1:
							if (fullScreenVideoPanel._videoFrameRate > 1913848805)
							{
								num2 = 5;
								continue;
							}
							num7 = 1555229842;
							goto IL_0489;
						case 10:
							num2 = (fullScreenVideoPanel._fadeOutStarted ? 9 : 14);
							continue;
						case 0:
							reference = ref reference2;
							obj = null;
							goto IL_0479;
						case 6:
							reference3.<ctrl>5__2 = (WwiseCriManaMovieController)obj2;
							num2 = ((!(UnityEngine.Object)(<ctrl>5__2) == (UnityEngine.Object)(null)) ? 24 : 18);
							continue;
						case 3:
							if (<started>5__3)
							{
								num2 = 19;
								continue;
							}
							goto IL_0406;
						case 7:
							reference = ref reference2;
							obj = ((FullScreenVideoPanelBase)(fullScreenVideoPanel)).u_ComCriVideoPanelCriVideoPanel.wwiseCriManaMovieController;
							goto IL_0479;
						case 14:
							num2 = ((fullScreenVideoPanel._videoTotalTime <= 1913848805) ? 4 : 21);
							continue;
						case 22:
							{
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0479:
							obj2 = obj;
							reference3 = ref reference;
							num2 = 6;
							continue;
							IL_03c5:
							num2 = 15;
							continue;
							IL_028b:
							num2 = 25;
							continue;
							IL_0489:
							num5 = num7;
							num2 = 2;
							continue;
							IL_0406:
							num2 = 17;
							continue;
							IL_01ef:
							num2 = 13;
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
					<ctrl>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<ctrl>5__2 = null;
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

		private VideoEventObserver _videoEventObserver;

		private string mUrl;

		private bool _registered;

		private VideoFadeData _fade;

		private int _fadeFlag;

		private bool _fadeOutStarted;

		private bool _videoPaused;

		private float _videoTotalTime;

		private float _videoFrameRate;

		private const float HoldLastFrameCount = 1.5f;

		private DialogueText _choiceCfg;

		private Dictionary<int, EReviewChoiceBlockReason> _reviewBlockReasons;

		private Action<int, CDialogueChoice> _choiceSelectedCallback;

		private readonly List<ChoseButton> _cachedButtons = new List<ChoseButton>();

		public float VideoTotalTime => _videoTotalTime;

		protected override void Initialize()
		{
			((CriVideoPanel)(((FullScreenVideoPanelBase)(this)).u_ComCriVideoPanelCriVideoPanel)).SetFinishCallback((System.Action)(new System.Action(OnVideoFinish)));
			((CriVideoPanel)(((FullScreenVideoPanelBase)(this)).u_ComCriVideoPanelCriVideoPanel)).SetPreparedCallback((System.Action)(new System.Action(OnVideoPrepared)));
			((CriVideoPanel)(((FullScreenVideoPanelBase)(this)).u_ComCriVideoPanelCriVideoPanel)).SetStyle((EBottomPanelStyle)(0));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__11))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		public unsafe ETTask<bool> OnOpen(bool showBg)
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.showBg = showBg;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__13))]
		public unsafe ETTask<bool> OnOpen(string url, VideoEventObserver observer)
		{
			<OnOpen>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.url = url;
			obj.observer = observer;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		public unsafe ETTask<bool> OnOpen(string url, VideoEventObserver observer, VideoFadeData fade)
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.url = url;
			obj.observer = observer;
			obj.fade = fade;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__15))]
		public unsafe ETTask<bool> OnOpen(string url, VideoEventObserver observer, VideoFadeData fade, VideoSetting setting)
		{
			<OnOpen>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.url = url;
			obj.observer = observer;
			obj.fade = fade;
			obj.setting = setting;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenVideo>d__16))]
		private unsafe ETTask<bool> OpenVideo(string url, VideoEventObserver observer, VideoFadeData fade, VideoSetting setting = null)
		{
			<OpenVideo>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.url = url;
			obj.observer = observer;
			obj.fade = fade;
			obj.setting = setting;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((FullScreenVideoPanel)(this)).StopFadeFlow();
					_fade = null;
					_videoPaused = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_videoTotalTime = 1913848805;
					_videoFrameRate = 1913848805;
					((CriVideoPanel)(((FullScreenVideoPanelBase)(this)).u_ComCriVideoPanelCriVideoPanel)).StopVideo();
					((FullScreenVideoPanel)(this)).ResetVideoAlpha();
					((FullScreenVideoPanel)(this)).SetColorBgActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((FullScreenVideoPanel)(this)).ResetChoiceButtons();
					((FullScreenVideoPanel)(this)).UnRegisterEvent();
					((FullScreenVideoPanel)(this)).InvokeVideoFinish();
					if (!string.IsNullOrEmpty(mUrl))
					{
						break;
					}
					return;
				case 1:
				{
					string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(mUrl);
					fileNameWithoutExtension = ZString.Concat((string)("视频"), (string)(fileNameWithoutExtension));
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_OnCutsceneInfoChange evt_OnCutsceneInfoChange = new Evt_OnCutsceneInfoChange
					{
						isAdd = ((byte)(0) != 0),
						cutsceneName = fileNameWithoutExtension
					};
					TraceRt.ViewEnter((380579944));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_OnCutsceneInfoChange));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 1;
			}
		}

		private void RegisterEvent()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_registered)
					{
						return;
					}
					break;
				case 1:
				{
					_registered = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_StopCurVideo>)(new Action<Evt_StopCurVideo>(StopVideo)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CloseFullScreenVideoPanel>)(new Action<Evt_CloseFullScreenVideoPanel>(OnCloseFullScreenVideoEvt)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PauseFullScreenVideo>)(new Action<Evt_PauseFullScreenVideo>(PauseVideo)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_ResumeFullScreenVideo>)(new Action<Evt_ResumeFullScreenVideo>(ResumeVideo)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_FinishFullScreenVideo>)(new Action<Evt_FinishFullScreenVideo>(OnEvtFinishVideo)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_FullScreenVideoShowChoice>)(new Action<Evt_FullScreenVideoShowChoice>(OnEvtShowChoice)), (((byte)(0))) != 0);
					return;
				}
				}
				num = 1;
			}
		}

		private void UnRegisterEvent()
		{
			EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_StopCurVideo>)(new Action<Evt_StopCurVideo>(StopVideo)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CloseFullScreenVideoPanel>)(new Action<Evt_CloseFullScreenVideoPanel>(OnCloseFullScreenVideoEvt)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PauseFullScreenVideo>)(new Action<Evt_PauseFullScreenVideo>(PauseVideo)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_ResumeFullScreenVideo>)(new Action<Evt_ResumeFullScreenVideo>(ResumeVideo)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_FinishFullScreenVideo>)(new Action<Evt_FinishFullScreenVideo>(OnEvtFinishVideo)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_FullScreenVideoShowChoice>)(new Action<Evt_FullScreenVideoShowChoice>(OnEvtShowChoice)));
			_registered = (byte)(0) != 0;
		}

		public void StopVideo(Evt_StopCurVideo p2)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((FullScreenVideoPanelBase)(this)).u_ComCriVideoPanelCriVideoPanel) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((FullScreenVideoPanel)(this)).StopFadeFlow();
					((CriVideoPanel)(((FullScreenVideoPanelBase)(this)).u_ComCriVideoPanelCriVideoPanel)).StopVideo();
					((FullScreenVideoPanel)(this)).ResetVideoAlpha();
					((FullScreenVideoPanel)(this)).SetColorBgActive((((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		public void PauseVideo(Evt_PauseFullScreenVideo evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((FullScreenVideoPanelBase)(this)).u_ComCriVideoPanelCriVideoPanel) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					_videoPaused = (byte)(1) != 0;
					((CriVideoPanel)(((FullScreenVideoPanelBase)(this)).u_ComCriVideoPanelCriVideoPanel)).PauseVideo((((byte)(1))) != 0);
					return;
				}
				num = 0;
			}
		}

		public void ResumeVideo(Evt_ResumeFullScreenVideo evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((FullScreenVideoPanelBase)(this)).u_ComCriVideoPanelCriVideoPanel) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					_videoPaused = (byte)(0) != 0;
					((CriVideoPanel)(((FullScreenVideoPanelBase)(this)).u_ComCriVideoPanelCriVideoPanel)).ResumeVideo();
					return;
				}
				num = 0;
			}
		}

		public void OnEvtFinishVideo(Evt_FinishFullScreenVideo evt)
		{
			((CriVideoPanel)(((FullScreenVideoPanelBase)(this)).u_ComCriVideoPanelCriVideoPanel)).SetVideoLoop((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((FullScreenVideoPanel)(this)).OnVideoFinish();
		}

		public void OnEvtShowChoice(Evt_FullScreenVideoShowChoice evt)
		{
			int num = 8;
			DialogueChoiceOpenArgs dialogueChoiceOpenArgs3 = default;
			FullScreenVideoPanel fullScreenVideoPanel7 = default;
			FullScreenVideoPanel fullScreenVideoPanel2 = default;
			DialogueChoiceOpenArgs dialogueChoiceOpenArgs2 = default;
			FullScreenVideoPanel fullScreenVideoPanel4 = default;
			object obj3 = default;
			DialogueChoiceOpenArgs dialogueChoiceOpenArgs = default;
			int num2 = default;
			object obj4 = default;
			FullScreenVideoPanel fullScreenVideoPanel5 = default;
			FullScreenVideoPanel fullScreenVideoPanel9 = default;
			object obj6 = default;
			int num3 = default;
			object obj7 = default;
			FullScreenVideoPanel fullScreenVideoPanel8 = default;
			object reviewBlockReasons = default;
			while (true)
			{
				FullScreenVideoPanel fullScreenVideoPanel;
				object obj;
				FullScreenVideoPanel fullScreenVideoPanel10;
				object obj8;
				int num4;
				object obj9;
				FullScreenVideoPanel fullScreenVideoPanel6;
				object obj5;
				switch (num)
				{
				case 5:
				{
					_choiceCfg = evt.Cfg;
					DialogueChoiceOpenArgs choiceArgs3 = evt.ChoiceArgs;
					if (choiceArgs3 == null)
					{
						dialogueChoiceOpenArgs3 = choiceArgs3;
						fullScreenVideoPanel7 = this;
						num = 6;
					}
					else
					{
						dialogueChoiceOpenArgs3 = choiceArgs3;
						fullScreenVideoPanel7 = this;
						num = 4;
					}
					break;
				}
				case 7:
					fullScreenVideoPanel = fullScreenVideoPanel2;
					obj = dialogueChoiceOpenArgs2.SelectIds;
					goto IL_01e3;
				case 11:
				{
					FullScreenVideoPanel fullScreenVideoPanel3 = fullScreenVideoPanel4;
					object obj2 = obj3;
					bool hideSelectedBtn = evt.HideSelectedBtn;
					DialogueChoiceOpenArgs choiceArgs = evt.ChoiceArgs;
					if (choiceArgs == null)
					{
						dialogueChoiceOpenArgs = choiceArgs;
						num2 = (hideSelectedBtn ? 1 : 0);
						obj4 = obj2;
						fullScreenVideoPanel5 = fullScreenVideoPanel3;
						num = 12;
					}
					else
					{
						dialogueChoiceOpenArgs = choiceArgs;
						num2 = (hideSelectedBtn ? 1 : 0);
						obj4 = obj2;
						fullScreenVideoPanel5 = fullScreenVideoPanel3;
						num = 2;
					}
					break;
				}
				case 1:
					fullScreenVideoPanel = fullScreenVideoPanel2;
					obj = null;
					goto IL_01e3;
				case 12:
					fullScreenVideoPanel10 = fullScreenVideoPanel5;
					obj8 = obj4;
					num4 = num2;
					obj9 = null;
					goto IL_0218;
				case 2:
					fullScreenVideoPanel10 = fullScreenVideoPanel5;
					obj8 = obj4;
					num4 = num2;
					obj9 = dialogueChoiceOpenArgs.DynamicOptions;
					goto IL_0218;
				case 9:
					((GameObject)(((UnityEngine.Component)(((FullScreenVideoPanelBase)(this)).u_ComOptionsRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 4:
					fullScreenVideoPanel6 = fullScreenVideoPanel7;
					obj5 = dialogueChoiceOpenArgs3.ReviewBlockReasons;
					goto IL_01b7;
				case 0:
					((FullScreenVideoPanel)(fullScreenVideoPanel9)).InitChoiceBtn((List<int>)(obj6), (((byte)num3)) != 0, (List<DynamicChoiceOptionData>)(obj7));
					if ((UnityEngine.Object)(((FullScreenVideoPanelBase)(this)).u_ComOptionsRectTransform) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					return;
				case 3:
				{
					fullScreenVideoPanel8._reviewBlockReasons = (Dictionary<int, EReviewChoiceBlockReason>)reviewBlockReasons;
					_choiceSelectedCallback = evt.OnChoiceSelected;
					DialogueChoiceOpenArgs choiceArgs2 = evt.ChoiceArgs;
					if (choiceArgs2 == null)
					{
						dialogueChoiceOpenArgs2 = choiceArgs2;
						fullScreenVideoPanel2 = this;
						num = 1;
					}
					else
					{
						dialogueChoiceOpenArgs2 = choiceArgs2;
						fullScreenVideoPanel2 = this;
						num = 7;
					}
					break;
				}
				case 10:
					Log.Warning((string)("[FullScreenVideoPanel] OnEvtShowChoice cfg 为空，跳过渲染"));
					return;
				case 6:
					fullScreenVideoPanel6 = fullScreenVideoPanel7;
					obj5 = null;
					goto IL_01b7;
				default:
					{
						num = ((evt.Cfg == null) ? 10 : 5);
						break;
					}
					IL_01e3:
					obj3 = obj;
					fullScreenVideoPanel4 = fullScreenVideoPanel;
					num = 11;
					break;
					IL_01b7:
					reviewBlockReasons = obj5;
					fullScreenVideoPanel8 = fullScreenVideoPanel6;
					num = 3;
					break;
					IL_0218:
					obj7 = obj9;
					num3 = num4;
					obj6 = obj8;
					fullScreenVideoPanel9 = fullScreenVideoPanel10;
					num = 0;
					break;
				}
			}
		}

		private void OnVideoFinish()
		{
						goto __obf_state_625_default;
			__obf_state_625_0:
				if (_fade != null)
				{
					goto __obf_state_625_5;
				}
				goto IL_0059;
			__obf_state_625_default:
				if (_videoEventObserver != null)
				{
					goto __obf_state_625_0;
				}
				return;
			__obf_state_625_1:
				if (_fadeOutStarted)
				{
					return;
				}
				goto __obf_state_625_2;
			__obf_state_625_6:
				((ETTask)(((FullScreenVideoPanel)(this)).FadeOutAndFinish((_fadeFlag)))).Coroutine();
				return;
			__obf_state_625_5:
				if (((VideoFadeData)(_fade)).HasFadeOut)
				{
					goto __obf_state_625_3;
				}
				goto IL_0059;
			__obf_state_625_3:
				if (!_fadeOutStarted)
				{
					goto __obf_state_625_6;
				}
				goto IL_0059;
			__obf_state_625_2:
				{
					((FullScreenVideoPanel)(this)).InvokeVideoFinish();
					return;
				}
			IL_0059:
				goto __obf_state_625_1;


		}

		private void InvokeVideoFinish()
		{
			int num = 3;
			Func<ETTask> func = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!ShaderPreLoader.SilentWarmupEnable)
					{
						ShaderPreLoader.PauseShaderWarmup();
					}
					return;
				default:
					if (_videoEventObserver == null)
					{
						return;
					}
					num = 1;
					break;
				case 2:
					func();
					goto case 0;
				case 1:
				{
					Func<ETTask> onVideoFinish = _videoEventObserver.OnVideoFinish;
					_videoEventObserver = null;
					if (onVideoFinish == null)
					{
						func = onVideoFinish;
						num = 0;
					}
					else
					{
						func = onVideoFinish;
						num = 2;
					}
					break;
				}
				}
			}
		}

		private void OnVideoPrepared()
		{
			int num = 0;
			Func<ETTask> func = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (_videoEventObserver == null)
					{
						return;
					}
					num = 4;
					break;
				case 2:
					func();
					goto case 5;
				case 5:
					if (!ShaderPreLoader.SilentWarmupEnable)
					{
						num = 3;
						break;
					}
					return;
				case 1:
					((ETTask)(((FullScreenVideoPanel)(this)).RunFadeFlow())).Coroutine();
					goto IL_004d;
				case 4:
				{
					Func<ETTask> onVideoPrepareComplete = _videoEventObserver.OnVideoPrepareComplete;
					if (onVideoPrepareComplete == null)
					{
						func = onVideoPrepareComplete;
						num = 5;
					}
					else
					{
						func = onVideoPrepareComplete;
						num = 2;
					}
					break;
				}
				default:
					((FullScreenVideoPanel)(this)).CacheVideoTimeInfo();
					if (_fade != null)
					{
						num = 1;
						break;
					}
					goto IL_004d;
				case 3:
					{
						ShaderPreLoader.StartShaderWarmup((20));
						return;
					}
					IL_004d:
					num = 6;
					break;
				}
			}
		}

		private unsafe void CacheVideoTimeInfo()
		{
			int num = 3;
			double num2 = default;
			float videoFrameRate = default;
			WwiseCriManaMovieController wwiseCriManaMovieController = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					_videoTotalTime = (float)num2;
					_videoFrameRate = videoFrameRate;
					if (_videoEventObserver != null)
					{
						num = 1;
						continue;
					}
					return;
				case 5:
					obj = ((FullScreenVideoPanelBase)(this)).u_ComCriVideoPanelCriVideoPanel.wwiseCriManaMovieController;
					break;
				default:
					_videoTotalTime = 1913848805;
					_videoFrameRate = 1913848805;
					if (!(UnityEngine.Object)(((FullScreenVideoPanelBase)(this)).u_ComCriVideoPanelCriVideoPanel) != (UnityEngine.Object)(null))
					{
						obj = null;
						break;
					}
					num = 5;
					continue;
				case 4:
					Log.Warning((string)(ZString.Format((string)("[FullScreenVideoPanel] 取不到视频时长 url:{0}"), (string)(mUrl))));
					return;
				case 6:
					wwiseCriManaMovieController = (WwiseCriManaMovieController)obj2;
					if ((UnityEngine.Object)(wwiseCriManaMovieController) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					num = (((WwiseCriManaMovieController)(wwiseCriManaMovieController)).TryGetMovieTimeInfo(out num2, out videoFrameRate) ? 2 : 4);
					continue;
				case 1:
					_videoEventObserver.TotalTime = _videoTotalTime;
					return;
				}
				obj2 = obj;
				num = 6;
			}
		}

		private void OnCloseFullScreenVideoEvt(Evt_CloseFullScreenVideoPanel obj)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (mUrl != obj.VideoUrl)
					{
						return;
					}
					break;
				case 1:
					((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<ArmFadeIn>d__32))]
		private unsafe ETTask ArmFadeIn(int flag)
		{
			<ArmFadeIn>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flag = flag;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RunFadeFlow>d__33))]
		private unsafe ETTask RunFadeFlow()
		{
			<RunFadeFlow>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<FadeOutAndFinish>d__34))]
		private unsafe ETTask FadeOutAndFinish(int flag)
		{
			<FadeOutAndFinish>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flag = flag;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<WaitFadeOutTiming>d__35))]
		private unsafe ETTask<bool> WaitFadeOutTiming(int flag)
		{
			<WaitFadeOutTiming>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.flag = flag;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<FadeVideoAlpha>d__36))]
		private unsafe ETTask<bool> FadeVideoAlpha(float from, float to, float duration, int flag)
		{
			<FadeVideoAlpha>d__36 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.from = from;
			obj.to = to;
			obj.duration = duration;
			obj.flag = flag;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void StopFadeFlow()
		{
			_fadeFlag = ExprUtility.Add((_fadeFlag), (ExprUtility.Xor((-2097817526), (-2097817525))));
			_fadeOutStarted = (byte)(0) != 0;
		}

		private bool SetVideoAlpha(float alpha)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((CriVideoPanel)(((FullScreenVideoPanelBase)(this)).u_ComCriVideoPanelCriVideoPanel)).SetVideoAlpha((alpha));
				case 2:
					return (byte)(0) != 0;
				}
				num = ((UnityEngine.Object)(((FullScreenVideoPanelBase)(this)).u_ComCriVideoPanelCriVideoPanel) != (UnityEngine.Object)(null) ? 1 : 2);
			}
		}

		private unsafe float GetVideoAlpha()
		{
			int num = 1;
			float result = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((FullScreenVideoPanelBase)(this)).u_ComCriVideoPanelCriVideoPanel) != (UnityEngine.Object)(null))
					{
						goto IL_0018;
					}
					break;
				case 0:
					if (((CriVideoPanel)(((FullScreenVideoPanelBase)(this)).u_ComCriVideoPanelCriVideoPanel)).TryGetVideoAlpha(out result))
					{
						return result;
					}
					break;
				}
				break;
				IL_0018:
				num = 0;
			}
			return 1908845755;
		}

		private void ResetVideoAlpha()
		{
			int num = 1;
			CriVideoPanel criVideoPanel = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((CriVideoPanel)(criVideoPanel)).ResetVideoAlpha();
					return;
				}
				CriVideoPanel criVideoPanel2 = ((FullScreenVideoPanelBase)(this)).u_ComCriVideoPanelCriVideoPanel;
				if ((object)criVideoPanel2 == null)
				{
					criVideoPanel = criVideoPanel2;
					num = 2;
				}
				else
				{
					criVideoPanel = criVideoPanel2;
					num = 0;
				}
			}
		}

		private void SetColorBgActive(bool active)
		{
			GameObject gameObject = default;
						goto __obf_state_626_default;
			__obf_state_626_2:
				gameObject = ((UnityEngine.Component)(((FullScreenVideoPanelBase)(this)).u_ComColorBgInRectTransform)).gameObject;
				if (((GameObject)(gameObject)).activeSelf != active)
				{
					goto __obf_state_626_1;
				}
				return;
			__obf_state_626_1:
				((GameObject)(gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_626_default:
				if (!(UnityEngine.Object)(((FullScreenVideoPanelBase)(this)).u_ComColorBgInRectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_626_2;
				}
				return;


		}

		private void InitChoiceBtn(List<int> selectIds, bool hideSelectedBtn, List<DynamicChoiceOptionData> dynamicOptions)
		{
			int num = 4;
			ChoseButton choseButton2 = default;
			Dictionary<int, EReviewChoiceBlockReason> dictionary = default;
			int num2 = default;
			EReviewChoiceBlockReason value = default;
			ChoseButton choseButton5 = default;
			int num3 = default;
			int num5 = default;
			ChoseButton choseButton8 = default;
			ChoseButton choseButton12 = default;
			int num7 = default;
			CDialogueChoiceCondition cDialogueChoiceCondition = default;
			int count2 = default;
			int count = default;
			ChoseButton choseButton7 = default;
			ChoseButton choseButton4 = default;
			object obj = default;
			while (true)
			{
				ChoseButton choseButton;
				ChoseButton choseButton10;
				int num6;
				ChoseButton choseButton9;
				object obj2;
				ChoseButton choseButton3;
				switch (num)
				{
				case 14:
					choseButton = choseButton2;
					dictionary.TryGetValue(num2, out value);
					goto IL_0456;
				case 20:
					choseButton10 = choseButton5;
					num6 = 0;
					break;
				case 16:
					((FullScreenVideoPanel)(this)).InitDynamicChoiceBtn((List<DynamicChoiceOptionData>)(dynamicOptions));
					return;
				case 3:
				{
					List<ChoseButton> cachedButtons2 = _cachedButtons;
					int num8 = num3;
					num3 = num8 + ExprUtility.Xor((-2097817526), (-2097817525));
					ChoseButton choseButton13 = cachedButtons2[num8];
					((GameObject)(choseButton13.OwnerGameObject)).SetActive((((byte)(1))) != 0);
					((Transform)(choseButton13.OwnerRectTransform)).SetParent((Transform)(((FullScreenVideoPanelBase)(this)).u_ComOptionsRectTransform), (((byte)(0))) != 0);
					value = (EReviewChoiceBlockReason)ExprUtility.Multiply((-1691519837), (0));
					Dictionary<int, EReviewChoiceBlockReason> reviewBlockReasons = _reviewBlockReasons;
					if (reviewBlockReasons == null)
					{
						dictionary = reviewBlockReasons;
						choseButton2 = choseButton13;
						num = 19;
					}
					else
					{
						dictionary = reviewBlockReasons;
						choseButton2 = choseButton13;
						num = 14;
					}
					continue;
				}
				case 13:
					if (num2 >= num5)
					{
						return;
					}
					num = 6;
					continue;
				case 1:
					if (dynamicOptions.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 16;
						continue;
					}
					goto IL_028a;
				case 11:
					choseButton9 = choseButton8;
					obj2 = ((DialogueText)(_choiceCfg)).ChoicesConditions[num2];
					goto IL_0480;
				default:
					if (_choiceCfg == null)
					{
						return;
					}
					if (dynamicOptions != null)
					{
						num = 1;
						continue;
					}
					goto IL_028a;
				case 0:
					choseButton3 = choseButton5;
					if (selectIds.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						choseButton5 = choseButton3;
						num = 5;
						continue;
					}
					goto IL_04ac;
				case 9:
					choseButton9 = choseButton8;
					obj2 = null;
					goto IL_0480;
				case 21:
				{
					ChoseButton choseButton11 = choseButton12;
					bool flag = (byte)num7 != 0;
					((ETTask)(((ChoseButton)(choseButton11)).Update((num2), (CDialogueChoice)(((DialogueText)(_choiceCfg)).Choices[num2]), (Action<int, CDialogueChoice>)(new Action<int, CDialogueChoice>(Finalize)), (((DialogueText)(_choiceCfg)).Time), (CDialogueChoiceCondition)(cDialogueChoiceCondition), (((byte)(1))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0, (EReviewChoiceBlockReason)((int)value)))).Coroutine();
					goto IL_03e3;
				}
				case 5:
					choseButton10 = choseButton5;
					num6 = (selectIds.Contains(num2) ? 1 : 0);
					break;
				case 7:
					count2 = ((DialogueText)(_choiceCfg)).Choices.Count;
					count = _cachedButtons.Count;
					num5 = Mathf.Max((count2), (count));
					num3 = 0;
					num2 = 0;
					goto IL_0086;
				case 6:
					if (num3 < count2)
					{
						if (hideSelectedBtn && selectIds != null)
						{
							num = 8;
							continue;
						}
						goto IL_01de;
					}
					num = 18;
					continue;
				case 15:
				{
					ChoseButton item = YIUIFactory.Create<ChoseButton>();
					_cachedButtons.Add(item);
					goto IL_035f;
				}
				case 2:
				{
					List<ChoseButton> cachedButtons = _cachedButtons;
					int num4 = num3;
					num3 = num4 + (1);
					((GameObject)(cachedButtons[num4].OwnerGameObject)).SetActive((((byte)(0))) != 0);
					goto IL_03e3;
				}
				case 8:
					if (selectIds.Count > 0)
					{
						num = 12;
						continue;
					}
					goto IL_01de;
				case 23:
					if (num2 >= count)
					{
						num = 15;
						continue;
					}
					goto IL_035f;
				case 18:
					if (num3 < count)
					{
						num = 2;
						continue;
					}
					goto IL_03e3;
				case 10:
				{
					ChoseButton choseButton6 = choseButton7;
					if (((DialogueText)(_choiceCfg)).ChoicesConditions.Count <= num2)
					{
						choseButton8 = choseButton6;
						num = 9;
					}
					else
					{
						choseButton8 = choseButton6;
						num = 11;
					}
					continue;
				}
				case 12:
					if (!selectIds.Contains(num2))
					{
						goto IL_01de;
					}
					goto IL_03e3;
				case 22:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0086;
				case 17:
					choseButton3 = choseButton4;
					cDialogueChoiceCondition = (CDialogueChoiceCondition)obj;
					if (selectIds != null)
					{
						choseButton5 = choseButton3;
						num = 0;
						continue;
					}
					goto IL_04ac;
				case 19:
					{
						choseButton = choseButton2;
						goto IL_0456;
					}
					IL_0456:
					choseButton7 = choseButton;
					num = 10;
					continue;
					IL_0480:
					obj = obj2;
					choseButton4 = choseButton9;
					num = 17;
					continue;
					IL_035f:
					num = 3;
					continue;
					IL_028a:
					num = 7;
					continue;
					IL_01de:
					num = 23;
					continue;
					IL_0086:
					num = 13;
					continue;
					IL_03e3:
					num = 22;
					continue;
					IL_04ac:
					choseButton5 = choseButton3;
					num = 20;
					continue;
				}
				num7 = num6;
				choseButton12 = choseButton10;
				num = 21;
			}
		}

		private void InitDynamicChoiceBtn(List<DynamicChoiceOptionData> dynamicOptions)
		{
			int num = 6;
			int num2 = default;
			int num4 = default;
			int count = default;
			int num3 = default;
			int count2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_019b;
				case 8:
				{
					List<ChoseButton> cachedButtons = _cachedButtons;
					int num5 = num4;
					num4 = num5 + ExprUtility.Xor((-2097817526), (-2097817525));
					ChoseButton choseButton = cachedButtons[num5];
					((GameObject)(choseButton.OwnerGameObject)).SetActive((((byte)(1))) != 0);
					((Transform)(choseButton.OwnerRectTransform)).SetParent((Transform)(((FullScreenVideoPanelBase)(this)).u_ComOptionsRectTransform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((ETTask)(((ChoseButton)(choseButton)).UpdateDynamic((DynamicChoiceOptionData)(dynamicOptions[num2]), (Action<int, CDialogueChoice>)(new Action<int, CDialogueChoice>(Finalize))))).Coroutine();
					break;
				}
				case 4:
				{
					ChoseButton item = YIUIFactory.Create<ChoseButton>();
					_cachedButtons.Add(item);
					goto IL_01f4;
				}
				case 2:
				{
					List<ChoseButton> cachedButtons2 = _cachedButtons;
					int num6 = num4;
					num4 = num6 + ExprUtility.Xor((-2097817526), (-2097817525));
					((GameObject)(cachedButtons2[num6].OwnerGameObject)).SetActive((((byte)(0))) != 0);
					break;
				}
				case 7:
					if (num4 < count)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					if (num2 < num3)
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					num = ((num4 < count2) ? 0 : 7);
					continue;
				default:
					count2 = dynamicOptions.Count;
					count = _cachedButtons.Count;
					num3 = Mathf.Max((count2), (count));
					num4 = 0;
					num2 = 0;
					goto IL_019b;
				case 0:
					{
						if (num2 >= count)
						{
							num = 4;
							continue;
						}
						goto IL_01f4;
					}
					IL_01f4:
					num = 8;
					continue;
					IL_019b:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		private void Finalize(int index, CDialogueChoice cfg)
		{
			int num = 5;
			Action<int, CDialogueChoice> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((GameObject)(((UnityEngine.Component)(((FullScreenVideoPanelBase)(this)).u_ComOptionsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_005a;
				case 3:
					if ((UnityEngine.Object)(((FullScreenVideoPanelBase)(this)).u_ComOptionsRectTransform) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_005a;
				default:
					if (_choiceCfg == null)
					{
						return;
					}
					num = 3;
					break;
				case 0:
				{
					Action<int, CDialogueChoice> choiceSelectedCallback = _choiceSelectedCallback;
					((FullScreenVideoPanel)(this)).ResetChoiceButtons();
					if (choiceSelectedCallback == null)
					{
						action = choiceSelectedCallback;
						num = 4;
					}
					else
					{
						action = choiceSelectedCallback;
						num = 1;
					}
					break;
				}
				case 4:
					return;
				case 1:
					{
						action(index, cfg);
						return;
					}
					IL_005a:
					num = 0;
					break;
				}
			}
		}

		private void ResetChoiceButtons()
		{
			int num = 4;
			int num2 = default;
			ChoseButton choseButton = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 += 1;
					goto IL_0061;
				case 0:
					num = ((num2 >= _cachedButtons.Count) ? 7 : 2);
					break;
				case 7:
					_choiceCfg = null;
					_reviewBlockReasons = null;
					_choiceSelectedCallback = null;
					if ((UnityEngine.Object)(((FullScreenVideoPanelBase)(this)).u_ComOptionsRectTransform) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				default:
					num2 = 0;
					goto IL_0061;
				case 5:
					((GameObject)(choseButton.OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_002e;
				case 1:
					((GameObject)(((UnityEngine.Component)(((FullScreenVideoPanelBase)(this)).u_ComOptionsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 3:
					if ((UnityEngine.Object)(choseButton.OwnerGameObject) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_002e;
				case 2:
					{
						choseButton = _cachedButtons[num2];
						if (choseButton != null)
						{
							num = 3;
							break;
						}
						goto IL_002e;
					}
					IL_002e:
					num = 6;
					break;
					IL_0061:
					num = 0;
					break;
				}
			}
		}
	}
}
