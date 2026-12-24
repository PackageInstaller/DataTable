namespace VGame.YIUI.BattleVideo
{
	[PanelEvent]
	public sealed class BattleVideoPanel : BattleVideoPanelBase, IYIUIOpen<LiveRoomData, System.Action>, IYIUIOpen, IYIUIOpen<TimelineIntroPlayback>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AutoFinish>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleVideoPanel <>4__this;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleVideoPanel battleVideoPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							<version>5__2 = battleVideoPanel._playVersion;
							string text = ZString.Concat((string)("视频播放失败,将在2秒后自动结束 URL:"), (string)(((BattleVideoPanelBase)(battleVideoPanel)).u_ComVideoWwiseCriManaMovieController.videoRelativePath));
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((252128377));
							UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((2000), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0065;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0065;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 == battleVideoPanel._playVersion)
							{
								num2 = 3;
								continue;
							}
							break;
						case 3:
							{
								((BattleVideoPanel)(battleVideoPanel)).PauseVideo();
								((ETTask)(((BasePanel)(battleVideoPanel)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
								break;
							}
							IL_0065:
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
		private struct <CloseIntroAsync>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene battleScene;

			public BattleVideoPanel <>4__this;

			private IDisposable <hold>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleVideoPanel battleVideoPanel = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<hold>5__2 = BattleAPI.HoldPresentation((Scene)(battleScene), (3000));
					}
					try
					{
						int num2 = ((num != 0) ? 3 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask)(((BasePanel)(battleVideoPanel)).CloseAsync((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_00ea;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00ea;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00ea:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 1;
									continue;
								}
								break;
							case 0:
								<hold>5__2.Dispose();
								break;
							case 1:
								if (<hold>5__2 != null)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<hold>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<hold>5__2 = null;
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
		private struct <DelayHideBlockImage>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleVideoPanel <>4__this;

			public int delay;

			private int <version>5__2;

			private object <>u__1;

			private TaskAwaiter <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleVideoPanel battleVideoPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 9);
					ETTask eTTask = default;
					TaskAwaiter taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 1 : 5);
							break;
						case 1:
							taskAwaiter = <>u__2;
							<>u__2 = default;
							num = (<>1__state = -1);
							goto IL_0175;
						case 8:
							if (<version>5__2 == battleVideoPanel._playVersion)
							{
								num2 = 3;
								break;
							}
							goto end_IL_0034;
						case 10:
							taskAwaiter = System.Threading.Tasks.Task.Delay(delay).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_0175;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0215;
						case 6:
							((ETTask)(eTTask)).GetResult();
							goto IL_0245;
						case 3:
							((GameObject)(((UnityEngine.Component)(((BattleVideoPanelBase)(battleVideoPanel)).u_ComBlockerImage)).gameObject)).SetActive((((byte)(0))) != 0);
							goto end_IL_0034;
						case 7:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((delay), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								break;
							}
							goto IL_0215;
						case 5:
							<version>5__2 = battleVideoPanel._playVersion;
							num2 = ((ET.Singleton<TimerComponent>.Instance == null) ? 10 : 7);
							break;
						case 0:
							{
								num = (<>1__state = 1);
								<>u__2 = taskAwaiter;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
								return;
							}
							IL_0175:
							taskAwaiter.GetResult();
							goto IL_0245;
							IL_0245:
							num2 = 8;
							break;
							IL_0215:
							num2 = 6;
							break;
						}
						continue;
						end_IL_0034:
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

			public TimelineIntroPlayback playback;

			public BattleVideoPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleVideoPanel battleVideoPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 5 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b2;
						case 0:
							flag = (byte)(0) != 0;
							break;
						case 3:
							((ETTask)(eTTask)).GetResult();
							num2 = (playback.Finished ? 0 : 2);
							continue;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00b2;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((BattleVideoPanel)(battleVideoPanel)).ReleaseIntro();
								battleVideoPanel._intro = playback;
								((TimelineIntroPlayback)(playback)).BeginLoading();
								((BattleVideoPanel)(battleVideoPanel)).StartVideo((LiveRoomData)(new LiveRoomData
								{
									videoUrl = playback.VideoUrl,
									Loop = ((byte)(0) != 0)
								}), (System.Action)(null));
								playback.Close = battleVideoPanel.CloseIntro;
								flag = (byte)(1) != 0;
								break;
							}
							IL_00b2:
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

			public BattleVideoPanel <>4__this;

			public LiveRoomData data;

			public System.Action onCloseCallback;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleVideoPanel battleVideoPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 0:
							eTTask = (ETTask)<>u__1;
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
								((ETTask)(eTTask)).GetResult();
								((BattleVideoPanel)(battleVideoPanel)).ReleaseIntro();
								((BattleVideoPanel)(battleVideoPanel)).StartVideo((LiveRoomData)(data), (System.Action)(onCloseCallback));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
		private struct <OnOpen>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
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
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a3;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a3;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00a3:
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

		private LiveRoomData _data;

		private System.Action _onCloseCallback;

		private TimelineIntroPlayback _intro;

		private int _playVersion;

		protected override void Initialize()
		{
			((WwiseCriManaMovieController)(((BattleVideoPanelBase)(this)).u_ComVideoWwiseCriManaMovieController)).RegisterVideoEventCallback((Action<CriManaMovieMaterial, Player.Status>)(new Action<CriManaMovieMaterial, Player.Status>(OnVideoEvent)));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
						goto __obf_state_928_default;
			__obf_state_928_0:
				_intro.Finished = (byte)(1) != 0;
				goto IL_0042;
			__obf_state_928_default:
				if (_intro != null)
				{
					goto __obf_state_928_0;
				}
				goto IL_0042;
			__obf_state_928_1:
				{
					((BattleVideoPanel)(this)).PauseVideo();
					return;
				}
			IL_0042:
				goto __obf_state_928_1;


		}

		protected override void OnDestroy()
		{
			((BattleVideoPanel)(this)).ReleaseIntro();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__9))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		public unsafe ETTask<bool> OnOpen(TimelineIntroPlayback playback)
		{
			<OnOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.playback = playback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void CloseIntro()
		{
			((ETTask)(((BattleVideoPanel)(this)).CloseIntroAsync((Scene)(((TimelineIntroPlayback)(_intro)).BattleScene)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<CloseIntroAsync>d__12))]
		private unsafe ETTask CloseIntroAsync(Scene battleScene)
		{
			<CloseIntroAsync>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.battleScene = battleScene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ReleaseIntro()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_intro == null)
					{
						return;
					}
					break;
				case 1:
					_intro.Finished = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					_intro.Close = null;
					_intro = null;
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		public unsafe ETTask<bool> OnOpen(LiveRoomData data, System.Action onCloseCallback)
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.onCloseCallback = onCloseCallback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void StartVideo(LiveRoomData data, System.Action onCloseCallback)
		{
			_playVersion += 1;
			_data = data;
			_onCloseCallback = onCloseCallback;
			((GameObject)(((UnityEngine.Component)(((BattleVideoPanelBase)(this)).u_ComBlockerImage)).gameObject)).SetActive((((byte)(1))) != 0);
			((BattleVideoPanelBase)(this)).u_ComVideoWwiseCriManaMovieController.VideoLoop = _data.Loop;
			((BattleVideoPanelBase)(this)).u_ComVideoWwiseCriManaMovieController.videoRelativePath = _data.videoUrl;
			((ETTask)(((WwiseCriManaMovieController)(((BattleVideoPanelBase)(this)).u_ComVideoWwiseCriManaMovieController)).LoadVideo())).Coroutine();
		}

		protected override void OnClose()
		{
			int num = 3;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					action();
					goto case 0;
				case 0:
					num = 2;
					continue;
				case 2:
					_onCloseCallback = null;
					return;
				}
				_playVersion += 1;
				((BattleVideoPanel)(this)).ReleaseIntro();
				((BaseWindow)(this)).OnClose();
				((WwiseCriManaMovieController)(((BattleVideoPanelBase)(this)).u_ComVideoWwiseCriManaMovieController)).Stop();
				System.Action onCloseCallback = _onCloseCallback;
				if (onCloseCallback == null)
				{
					action = onCloseCallback;
					num = 0;
				}
				else
				{
					action = onCloseCallback;
					num = 1;
				}
			}
		}

		protected override void OnEventSubAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((BattleVideoPanel)(this)).OnVideoFinished();
					return;
				}
				if (_intro != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnVideoFinished()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					_intro.Finished = (byte)(1) != 0;
					return;
				case 1:
					((BattleVideoPanel)(this)).PauseVideo();
					num = ((_intro == null) ? 3 : 2);
					continue;
				case 3:
					((Image)(((BattleVideoPanelBase)(this)).u_ComBlockerImage)).sprite = (Sprite)(_data.blockerSprite);
					((GameObject)(((UnityEngine.Component)(((BattleVideoPanelBase)(this)).u_ComBlockerImage)).gameObject)).SetActive((((byte)(1))) != 0);
					((ETTask)(((BasePanel)(this)).CloseAsync((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).Coroutine();
					return;
				}
				if (!_data.Loop)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnVideoEvent(CriManaMovieMaterial controller, Player.Status status)
		{
			int num = 1;
			TimelineIntroPlayback timelineIntroPlayback = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((BattleVideoPanel)(this)).OnVideoFinished();
					return;
				case 0:
				{
					TimelineIntroPlayback intro = _intro;
					if (intro == null)
					{
						timelineIntroPlayback = intro;
						num = 6;
					}
					else
					{
						timelineIntroPlayback = intro;
						num = 5;
					}
					continue;
				}
				case 4:
					_intro.Finished = (byte)(1) != 0;
					return;
				case 8:
					((ETTask)(((BattleVideoPanel)(this)).AutoFinish())).Coroutine();
					return;
				case 6:
					num = 7;
					continue;
				case 2:
					num = ((_intro != null) ? 4 : 8);
					continue;
				case 7:
					((BattleVideoPanel)(this)).OnPrepareCompleted();
					((ETTask)(((BattleVideoPanel)(this)).DelayHideBlockImage((ExprUtility.Multiply((-1222258517), (-646131112)))))).Coroutine();
					return;
				case 5:
					((TimelineIntroPlayback)(timelineIntroPlayback)).OnReady();
					goto case 6;
				}
				switch (status - 6)
				{
				case Player.Status.Prep:
					num = 0;
					break;
				case Player.Status.Stop:
					num = 3;
					break;
				case Player.Status.Dechead:
					num = 2;
					break;
				default:
					return;
				case Player.Status.WaitPrep:
					return;
				}
			}
		}

		private void OnPrepareCompleted()
		{
			((BattleVideoPanel)(this)).aspectVideo();
		}

		[AsyncStateMachine(typeof(<DelayHideBlockImage>d__21))]
		public unsafe ETTask DelayHideBlockImage(int delay = 200)
		{
			<DelayHideBlockImage>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.delay = delay;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void aspectVideo()
		{
			int num = ((WwiseCriManaMovieController)(((BattleVideoPanelBase)(this)).u_ComVideoWwiseCriManaMovieController)).GetVideoWidth();
			int num2 = ((WwiseCriManaMovieController)(((BattleVideoPanelBase)(this)).u_ComVideoWwiseCriManaMovieController)).GetVideoHeight();
			((AspectRatioFitter)(((BattleVideoPanelBase)(this)).u_ComVideoAspectRatioFitter)).aspectRatio = ((float)num / (float)num2);
			float num3 = ((RectTransform)(OwnerRectTransform)).sizeDelta.x / ((RectTransform)(OwnerRectTransform)).sizeDelta.y;
			((AspectRatioFitter)(((BattleVideoPanelBase)(this)).u_ComVideoAspectRatioFitter)).aspectMode = (AspectRatioFitter.AspectMode)((int)VideoUtils.GetVideoAspectMode((num3)));
		}

		[AsyncStateMachine(typeof(<AutoFinish>d__23))]
		private unsafe ETTask AutoFinish()
		{
			<AutoFinish>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PauseVideo()
		{
			((WwiseCriManaMovieController)(((BattleVideoPanelBase)(this)).u_ComVideoWwiseCriManaMovieController)).Pause((((byte)(1))) != 0);
		}
	}
}
