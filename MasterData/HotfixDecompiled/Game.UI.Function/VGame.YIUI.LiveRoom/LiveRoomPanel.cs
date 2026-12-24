namespace VGame.YIUI.LiveRoom
{
	[PanelEvent]
	public sealed class LiveRoomPanel : LiveRoomPanelBase, IYIUIOpen<LiveRoomData, bool>, IYIUIOpen, IYIUIOpen<LiveRoomData, bool, bool>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AutoFinish>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LiveRoomPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LiveRoomPanel liveRoomPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
						{
							string text = ZString.Concat((string)("视频播放失败,将在2秒后自动结束 URL:"), (string)(((LiveRoomPanelBase)(liveRoomPanel)).u_ComVideoWwiseCriManaMovieController.videoRelativePath));
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((255904295));
							UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((2000), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_017a;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_017a;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((LiveRoomPanel)(liveRoomPanel)).PauseVideo();
								((ETTask)(((BasePanel)(liveRoomPanel)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).Coroutine();
								break;
							}
							IL_017a:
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
		private struct <DelayHideBlockImage>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int delay;

			public LiveRoomPanel <>4__this;

			private object <>u__1;

			private TaskAwaiter <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LiveRoomPanel liveRoomPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 9);
					TaskAwaiter taskAwaiter = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__2 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 4:
							taskAwaiter = System.Threading.Tasks.Task.Delay(delay).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0218;
						default:
							num2 = ((num == (1)) ? 1 : 5);
							continue;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto IL_0117;
						case 2:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((delay), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_018f;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018f;
						case 5:
							num2 = ((ET.Singleton<TimerComponent>.Instance == null) ? 4 : 2);
							continue;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							taskAwaiter = <>u__2;
							<>u__2 = default;
							num = (<>1__state = -1);
							goto IL_0218;
						case 6:
							{
								((GameObject)(((UnityEngine.Component)(((LiveRoomPanelBase)(liveRoomPanel)).u_ComBlockerImage)).gameObject)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_0117:
							num2 = 6;
							continue;
							IL_018f:
							num2 = 3;
							continue;
							IL_0218:
							taskAwaiter.GetResult();
							goto IL_0117;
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
		private struct <OnOpen>d__12 : IAsyncStateMachine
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
							goto IL_0076;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0076;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0076:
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

			public LiveRoomPanel <>4__this;

			public bool luckyMomentTick;

			public LiveRoomData data;

			public bool subscribe;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LiveRoomPanel liveRoomPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0074;
						default:
							liveRoomPanel._withLuckyMomentTick = luckyMomentTick;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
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
								((ETTask)(eTTask)).GetResult();
								liveRoomPanel._data = data;
								((Image)(((LiveRoomPanelBase)(liveRoomPanel)).u_ComMainHeadImage)).sprite = (Sprite)(liveRoomPanel._data.imageSprite);
								((TMP_Text)(((LiveRoomPanelBase)(liveRoomPanel)).u_ComNameTextMeshProUGUI)).text = (string)(liveRoomPanel._data.Name);
								((TMP_Text)(((LiveRoomPanelBase)(liveRoomPanel)).u_ComSeenTextMeshProUGUI)).text = (string)(ZString.Concat((string)(((LiveRoomPanel)(liveRoomPanel)).GetNumString((liveRoomPanel._data.ViewCount))), (string)("人看过")));
								((Image)(((LiveRoomPanelBase)(liveRoomPanel)).u_ComHead0Image)).sprite = (Sprite)(liveRoomPanel._data.imageSprite0);
								((Image)(((LiveRoomPanelBase)(liveRoomPanel)).u_ComHead1Image)).sprite = (Sprite)(liveRoomPanel._data.imageSprite1);
								((Image)(((LiveRoomPanelBase)(liveRoomPanel)).u_ComHead2Image)).sprite = (Sprite)(liveRoomPanel._data.imageSprite2);
								((Image)(((LiveRoomPanelBase)(liveRoomPanel)).u_ComHead3Image)).sprite = (Sprite)(liveRoomPanel._data.imageSprite3);
								((TMP_Text)(((LiveRoomPanelBase)(liveRoomPanel)).u_ComCaptainTextMeshProUGUI)).text = (string)(((LiveRoomPanel)(liveRoomPanel)).GetNumString((liveRoomPanel._data.CaptainCount)));
								((LiveRoomPanelBase)(liveRoomPanel)).u_ComVideoWwiseCriManaMovieController.VideoLoop = liveRoomPanel._data.Loop;
								((LiveRoomPanelBase)(liveRoomPanel)).u_ComVideoWwiseCriManaMovieController.videoRelativePath = liveRoomPanel._data.videoUrl;
								((ETTask)(((WwiseCriManaMovieController)(((LiveRoomPanelBase)(liveRoomPanel)).u_ComVideoWwiseCriManaMovieController)).LoadVideo())).Coroutine();
								((LiveRoomPanel)(liveRoomPanel)).Subscribe = ((subscribe ? ((byte)1) : ((byte)0))) != 0;
								((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Register((Action<Evt_OnLuckyMomentBtn>)(new Action<Evt_OnLuckyMomentBtn>(liveRoomPanel.OnLuckyClose)));
								flag = (byte)(1) != 0;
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LiveRoomPanel <>4__this;

			public LiveRoomData data;

			public bool subscribe;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LiveRoomPanel liveRoomPanel = <>4__this;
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
							eTTask = ((ETTask<bool>)(((LiveRoomPanel)(liveRoomPanel)).OnOpen((LiveRoomData)(data), ((subscribe ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0))).GetAwaiter();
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
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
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

		private bool _subscribe;

		private LiveRoomData _data;

		private bool _withLuckyMomentTick;

		private int curVolumeId = -1;

		public bool Subscribe
		{
			get
			{
				return _subscribe;
			}
			set
			{
				int num = 3;
				UIStateBinder uIStateBinder3 = default;
				UIStateBinder uIStateBinder = default;
				int num2 = default;
				while (true)
				{
					UIStateBinder uIStateBinder2;
					int num3;
					switch (num)
					{
					case 4:
						uIStateBinder2 = uIStateBinder3;
						num3 = 1;
						goto IL_0083;
					case 1:
						uIStateBinder2 = uIStateBinder3;
						num3 = 0;
						goto IL_0083;
					case 0:
					{
						_subscribe = value;
						UIStateBinder uIStateBinder4 = ((LiveRoomPanelBase)(this)).u_ComSubUIStateBinder;
						if (!value)
						{
							uIStateBinder3 = uIStateBinder4;
							num = 1;
						}
						else
						{
							uIStateBinder3 = uIStateBinder4;
							num = 4;
						}
						break;
					}
					default:
						if (_subscribe == value)
						{
							return;
						}
						num = 0;
						break;
					case 2:
						{
							((UIStateBinder)(uIStateBinder)).ApplyState((num2));
							return;
						}
						IL_0083:
						num2 = num3;
						uIStateBinder = uIStateBinder2;
						num = 2;
						break;
					}
				}
			}
		}

		protected override void Initialize()
		{
			((DragCallback)(((LiveRoomPanelBase)(this)).u_ComPanelDragCallback)).SetOnBeginDrag((Action<PointerEventData>)(new Action<PointerEventData>(OnEventStartDrag)));
			((DragCallback)(((LiveRoomPanelBase)(this)).u_ComPanelDragCallback)).SetOnEndDrag((Action<PointerEventData>)(new Action<PointerEventData>(OnEventEndDrag)));
			((WwiseCriManaMovieController)(((LiveRoomPanelBase)(this)).u_ComVideoWwiseCriManaMovieController)).RegisterVideoEventCallback((Action<CriManaMovieMaterial, Player.Status>)(new Action<CriManaMovieMaterial, Player.Status>(OnVideoEvent)));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			((LiveRoomPanel)(this)).PauseVideo();
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__13))]
		public unsafe ETTask<bool> OnOpen(LiveRoomData data, bool subscribe, bool luckyMomentTick)
		{
			<OnOpen>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.subscribe = subscribe;
			obj.luckyMomentTick = luckyMomentTick;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		public unsafe ETTask<bool> OnOpen(LiveRoomData data, bool subscribe)
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.subscribe = subscribe;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			((BaseWindow)(this)).OnClose();
			((WwiseCriManaMovieController)(((LiveRoomPanelBase)(this)).u_ComVideoWwiseCriManaMovieController)).Stop();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OnUIClose<bool>
			{
				PanelName = "LiveRoomPanel",
				p1 = ((LiveRoomPanel)(this)).Subscribe
			}));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegister((Action<Evt_OnLuckyMomentBtn>)(new Action<Evt_OnLuckyMomentBtn>(OnLuckyClose)));
		}

		protected override void OnEventSubAction()
		{
			((LiveRoomPanel)(this)).Subscribe = ((((((LiveRoomPanel)(this)).Subscribe ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
		}

		private void OnEventStartDrag(PointerEventData eventData)
		{
			Scene scene2 = default;
						goto __obf_state_563_default;
			__obf_state_563_2:
				if (curVolumeId > 0)
				{
					goto __obf_state_563_4;
				}
				goto IL_00ad;
			__obf_state_563_0:
				{
					UIPostProcessComponent uIPostProcessComponent = UIPostProcessComponentSystem.GetOrAdd((Scene)(scene2));
					curVolumeId = ((UIPostProcessComponent)(uIPostProcessComponent)).AddVolume((VolumeAssetPathType)(1), (string)(null), ((FP)(ExprUtility.Multiply((-1691519837), (0)))), (default));
					return;
				}
			__obf_state_563_3:
				Log.Info((string)("播放扰动特效"));
				scene2 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
				if (scene2 != null)
				{
					goto __obf_state_563_2;
				}
				return;
			__obf_state_563_4:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = scene2;
					Evt_HidePostProcess evt_HidePostProcess = new Evt_HidePostProcess
					{
						VolumeId = curVolumeId
					};
					TraceRt.ViewEnter((24469411));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_HidePostProcess));
					TraceRt.ViewExit();
					goto IL_00ad;
				}
			__obf_state_563_default:
				{
					if (MathF.Abs((((PointerEventData)(eventData)).position) - (((PointerEventData)(eventData)).pressPosition).y) > 1908845755)
					{
						goto __obf_state_563_3;
					}
					return;
				}
			IL_00ad:
				goto __obf_state_563_0;


		}

		private void OnEventEndDrag(PointerEventData eventData)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (curVolumeId < 0)
					{
						return;
					}
					break;
				case 0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					Evt_HidePostProcess evt_HidePostProcess = new Evt_HidePostProcess
					{
						VolumeId = curVolumeId
					};
					TraceRt.ViewEnter((471323289));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_HidePostProcess));
					TraceRt.ViewExit();
					curVolumeId = -1;
					return;
				}
				}
				num = 0;
			}
		}

		private void OnVideoFinished()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_data.Loop)
					{
						return;
					}
					break;
				case 0:
					((LiveRoomPanel)(this)).PauseVideo();
					((Image)(((LiveRoomPanelBase)(this)).u_ComBlockerImage)).sprite = (Sprite)(_data.blockerSprite);
					((GameObject)(((UnityEngine.Component)(((LiveRoomPanelBase)(this)).u_ComBlockerImage)).gameObject)).SetActive((((byte)(1))) != 0);
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OnUIClose<bool>
					{
						PanelName = "LiveRoomPanel",
						p1 = ((LiveRoomPanel)(this)).Subscribe
					}));
					return;
				}
				num = 0;
			}
		}

		private void OnVideoEvent(CriManaMovieMaterial controller, Player.Status status)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					((ETTask)(((LiveRoomPanel)(this)).AutoFinish())).Coroutine();
					return;
				case 1:
					((LiveRoomPanel)(this)).OnPrepareCompleted();
					((ETTask)(((LiveRoomPanel)(this)).DelayHideBlockImage((200)))).Coroutine();
					return;
				case 0:
					((LiveRoomPanel)(this)).OnVideoFinished();
					return;
				}
				switch (status - 6)
				{
				default:
					return;
				case Player.Status.Prep:
					num = 1;
					break;
				case Player.Status.Dechead:
					num = 2;
					break;
				case Player.Status.Stop:
					num = 0;
					break;
				case Player.Status.WaitPrep:
					return;
				}
			}
		}

		private void OnPrepareCompleted()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((LiveRoomPanel)(this)).aspectVideo();
					if (_withLuckyMomentTick)
					{
						break;
					}
					return;
				case 1:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<LuckyMomentPanel, WwiseCriManaMovieController>((WwiseCriManaMovieController)(((LiveRoomPanelBase)(this)).u_ComVideoWwiseCriManaMovieController), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<DelayHideBlockImage>d__22))]
		public unsafe ETTask DelayHideBlockImage(int delay = 200)
		{
			<DelayHideBlockImage>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.delay = delay;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private string GetNumString(int num)
		{
			int num2 = 2;
			while (true)
			{
				switch (num2)
				{
				case 0:
					return num.ToString();
				case 1:
					return ZString.Concat((string)(ZString.Format((string)("{0:F1}"), ((float)num / -606114301))), (string)("万"));
				}
				num2 = ((num >= 10000) ? 1 : 0);
			}
		}

		private void aspectVideo()
		{
			AspectRatioFitter aspectRatioFitter = ((UnityEngine.Component)(((LiveRoomPanelBase)(this)).u_ComVideoWwiseCriManaMovieController)).GetComponent<AspectRatioFitter>();
			int num = ((WwiseCriManaMovieController)(((LiveRoomPanelBase)(this)).u_ComVideoWwiseCriManaMovieController)).GetVideoWidth();
			int num2 = ((WwiseCriManaMovieController)(((LiveRoomPanelBase)(this)).u_ComVideoWwiseCriManaMovieController)).GetVideoHeight();
			((AspectRatioFitter)(aspectRatioFitter)).aspectRatio = (ExprUtility.Divide((num), (num2)));
			float num3 = ExprUtility.Divide((((RectTransform)(OwnerRectTransform)).sizeDelta.x), (((RectTransform)(OwnerRectTransform)).sizeDelta.y));
			((AspectRatioFitter)(aspectRatioFitter)).aspectMode = (AspectRatioFitter.AspectMode)((int)VideoUtils.GetVideoAspectMode((num3)));
		}

		[AsyncStateMachine(typeof(<AutoFinish>d__25))]
		private unsafe ETTask AutoFinish()
		{
			<AutoFinish>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PauseVideo()
		{
						goto __obf_state_564_default;
			__obf_state_564_default:
				if (curVolumeId > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_564_0;
				}
				goto IL_001a;
			__obf_state_564_0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					Evt_HidePostProcess evt_HidePostProcess = new Evt_HidePostProcess
					{
						VolumeId = curVolumeId
					};
					TraceRt.ViewEnter((131584309));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_HidePostProcess));
					TraceRt.ViewExit();
					curVolumeId = -1;
					goto IL_001a;
				}
			__obf_state_564_2:
				{
					((WwiseCriManaMovieController)(((LiveRoomPanelBase)(this)).u_ComVideoWwiseCriManaMovieController)).Pause((((byte)(1))) != 0);
					return;
				}
			IL_001a:
				goto __obf_state_564_2;


		}

		private void OnLuckyClose(Evt_OnLuckyMomentBtn evt)
		{
			((Image)(((LiveRoomPanelBase)(this)).u_ComBlockerImage)).sprite = (Sprite)(_data.blockerSprite);
			((GameObject)(((UnityEngine.Component)(((LiveRoomPanelBase)(this)).u_ComBlockerImage)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}
	}
}
