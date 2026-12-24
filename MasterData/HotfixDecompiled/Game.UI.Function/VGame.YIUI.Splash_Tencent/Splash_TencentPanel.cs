namespace VGame.YIUI.Splash_Tencent
{
	[PanelEvent]
	public sealed class Splash_TencentPanel : Splash_TencentPanelBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public Splash_TencentPanel <>4__this;

			public bool prepared;

			public VideoPlayer.EventHandler prepareHandler;

			internal void <OnOpen>b__0(VideoPlayer vp)
			{
				prepared = (byte)(1) != 0;
				((VideoPlayer)(<>4__this.videoPlayer)).prepareCompleted -= (VideoPlayer.EventHandler)(prepareHandler);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Splash_TencentPanel <>4__this;

			private <>c__DisplayClass7_0 <>8__1;

			private CanvasGroup <canvasGroup>5__2;

			private int <waitCount>5__3;

			private object <>u__1;

			private TaskAwaiter <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Splash_TencentPanel splash_TencentPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = num switch
					{
						5 => 15, 
						0 => 8, 
						3 => 7, 
						4 => 5, 
						1 => 19, 
						2 => 30, 
						_ => 13, 
					};
					ETTask eTTask = default;
					TaskAwaiter taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 26:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((ExprUtility.Add((-2060908889), (2060908989))), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_02be;
						case 9:
							((CanvasGroup)(<canvasGroup>5__2)).alpha = (1908845755);
							((CanvasGroup)(<canvasGroup>5__2)).blocksRaycasts = (((byte)(0))) != 0;
							num2 = ((!(UnityEngine.Object)(splash_TencentPanel.videoPlayer) != (UnityEngine.Object)(null)) ? 17 : 25);
							continue;
						case 21:
							((ETTask)(eTTask)).GetResult();
							goto IL_025d;
						case 17:
							Log.Info((string)("未找到VideoPlayer，使用图片模式"));
							((CanvasGroup)(<canvasGroup>5__2)).alpha = (1913848805);
							taskAwaiter = ((Tween)(((TweenerCore<float, float, FloatOptions>)(((CanvasGroup)(<canvasGroup>5__2)).DOFade((1908845755), (1671585825)))).SetUpdate((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).AsyncWaitForCompletion().GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 22;
								continue;
							}
							goto IL_022d;
						case 3:
							<canvasGroup>5__2 = ((GameObject)(splash_TencentPanel.OwnerGameObject)).AddComponent<CanvasGroup>();
							goto IL_0251;
						case 19:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0586;
						case 16:
							Log.Error((string)("视频准备超时，跳过播放"));
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 4:
							taskAwaiter = ((Tween)(((TweenerCore<float, float, FloatOptions>)(((CanvasGroup)(<canvasGroup>5__2)).DOFade((1913848805), (-1530698754)))).SetUpdate((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).AsyncWaitForCompletion().GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 28;
								continue;
							}
							goto IL_0525;
						default:
							<>8__1 = new <>c__DisplayClass7_0();
							<>8__1.<>4__this = <>4__this;
							<canvasGroup>5__2 = ((GameObject)(splash_TencentPanel.OwnerGameObject)).GetComponent<CanvasGroup>();
							if ((UnityEngine.Object)(<canvasGroup>5__2) == (UnityEngine.Object)(null))
							{
								num2 = 3;
								continue;
							}
							goto IL_0251;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02be;
						case 25:
							if (!((VideoPlayer)(splash_TencentPanel.videoPlayer)).isPrepared)
							{
								num2 = 33;
								continue;
							}
							goto IL_0836;
						case 5:
							taskAwaiter = <>u__2;
							<>u__2 = default;
							num = (<>1__state = -1);
							goto IL_0525;
						case 12:
							Log.Info((string)("腾讯启动视频播放完成"));
							goto IL_019a;
						case 33:
							Log.Info((string)("等待视频准备完成..."));
							<>8__1.prepared = (byte)(0) != 0;
							<>8__1.prepareHandler = null;
							<>8__1.prepareHandler = (VideoPlayer vp) =>
							{
								<>8__1.prepared = (byte)(1) != 0;
								((VideoPlayer)(<>8__1.<>4__this.videoPlayer)).prepareCompleted -= (VideoPlayer.EventHandler)(<>8__1.prepareHandler);
							};
							((VideoPlayer)(splash_TencentPanel.videoPlayer)).prepareCompleted += (VideoPlayer.EventHandler)(<>8__1.prepareHandler);
							((VideoPlayer)(splash_TencentPanel.videoPlayer)).Prepare();
							<waitCount>5__3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0423;
						case 28:
							num = (<>1__state = 4);
							<>u__2 = taskAwaiter;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 0:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((100), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0586;
						case 31:
							taskAwaiter.GetResult();
							((CanvasGroup)(<canvasGroup>5__2)).blocksRaycasts = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync((string)("Splash_TencentPanel"), (((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 18;
								continue;
							}
							goto IL_03d7;
						case 24:
						{
							((ETTask)(eTTask)).GetResult();
							int num3 = <waitCount>5__3;
							<waitCount>5__3 = num3 + (1);
							goto IL_0423;
						}
						case 20:
							Log.Info((string)("开始播放腾讯启动视频"));
							splash_TencentPanel.videoFinished = (byte)(0) != 0;
							((VideoPlayer)(splash_TencentPanel.videoPlayer)).loopPointReached += (VideoPlayer.EventHandler)(new VideoPlayer.EventHandler(splash_TencentPanel.OnVideoFinished));
							((VideoPlayer)(splash_TencentPanel.videoPlayer)).Play();
							goto IL_025d;
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 29:
							num2 = ((!<>8__1.prepared) ? 16 : 27);
							continue;
						case 1:
							taskAwaiter.GetResult();
							((CanvasGroup)(<canvasGroup>5__2)).blocksRaycasts = (((byte)(1))) != 0;
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((ExprUtility.Multiply((-1980609793), (-715880924))), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_07d8;
						case 22:
							num = (<>1__state = 2);
							<>u__2 = taskAwaiter;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 27:
							Log.Info((string)("视频准备完成"));
							goto IL_0836;
						case 18:
							num = (<>1__state = 5);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							if (!<>8__1.prepared)
							{
								num2 = 32;
								continue;
							}
							goto IL_02a6;
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03d7;
						case 34:
							num2 = ((!splash_TencentPanel.videoFinished) ? 0 : 12);
							continue;
						case 10:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_07d8;
						case 30:
							taskAwaiter = <>u__2;
							<>u__2 = default;
							num = (<>1__state = -1);
							goto IL_022d;
						case 32:
							if (<waitCount>5__3 < 50)
							{
								num2 = 26;
								continue;
							}
							goto IL_02a6;
						case 23:
							((ETTask)(eTTask)).GetResult();
							goto IL_019a;
						case 14:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0586:
							num2 = 21;
							continue;
							IL_02a6:
							num2 = 29;
							continue;
							IL_0251:
							num2 = 9;
							continue;
							IL_07d8:
							num2 = 23;
							continue;
							IL_02be:
							num2 = 24;
							continue;
							IL_022d:
							num2 = 1;
							continue;
							IL_03d7:
							num2 = 14;
							continue;
							IL_0423:
							num2 = 2;
							continue;
							IL_019a:
							num2 = 4;
							continue;
							IL_025d:
							num2 = 34;
							continue;
							IL_0836:
							num2 = 20;
							continue;
							IL_0525:
							num2 = 31;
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
					<>8__1 = null;
					<canvasGroup>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				<canvasGroup>5__2 = null;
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

		private VideoPlayer videoPlayer;

		private bool videoFinished;

		protected override void Initialize()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					videoPlayer = ((GameObject)(OwnerGameObject)).GetComponentInChildren<VideoPlayer>();
					num = ((UnityEngine.Object)(videoPlayer) == (UnityEngine.Object)(null) ? 1 : 0);
					break;
				case 1:
					Log.Warning((string)("Splash_TencentPanel: 未找到VideoPlayer组件"));
					return;
				case 0:
				{
					((VideoPlayer)(videoPlayer)).source = (VideoSource)(1);
					((VideoPlayer)(videoPlayer)).audioOutputMode = (VideoAudioOutputMode)(2);
					((VideoPlayer)(videoPlayer)).SetDirectAudioVolume((((ushort)(0))), (1908845755));
					string text = "Video/TencentS.mp4";
					((VideoPlayer)(videoPlayer)).SetUrl((string)(text), (((byte)(0))) != 0);
					Log.Info((string)($"VideoPlayer配置: Path={text}, AudioMode={((VideoPlayer)(videoPlayer)).audioOutputMode}, Volume=1.0"));
					((VideoPlayer)(videoPlayer)).Prepare();
					return;
				}
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(videoPlayer) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((VideoPlayer)(videoPlayer)).loopPointReached -= (VideoPlayer.EventHandler)(new VideoPlayer.EventHandler(OnVideoFinished));
					return;
				}
				num = 1;
			}
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__7))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnVideoPrepared(VideoPlayer vp)
		{
			object[] array = new object[ExprUtility.Add((2018297415), (-2018297411))];
			array[0] = ((VideoPlayer)(vp)).length;
			array[1] = ((VideoPlayer)(vp)).frameRate;
			array[2] = ((VideoPlayer)(vp)).width;
			array[3] = ((VideoPlayer)(vp)).height;
			Log.Info((string)(string.Format("视频准备完成: 时长={0}秒, 帧率={1}, 分辨率={2}x{3}", array)));
		}

		private void OnVideoFinished(VideoPlayer vp)
		{
			videoFinished = (byte)(1) != 0;
			Log.Info((string)("腾讯视频播放完成回调"));
		}
	}
}
