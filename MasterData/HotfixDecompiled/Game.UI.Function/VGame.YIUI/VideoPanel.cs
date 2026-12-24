namespace VGame.YIUI
{
	public class VideoPanel : MonoBehaviour
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AniHideBottomPanel>d__76 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public VideoPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VideoPanel videoPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((Animator)(videoPanel.bottomPanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d3;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (((ETCancellationToken)(((Animator)(videoPanel.bottomPanelAnimator)).GetETCancellationToken())).IsCancel())
							{
								break;
							}
							num2 = 1;
							continue;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d3;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((VideoPanel)(videoPanel)).ShowBottomPanel((((byte)(0))) != 0);
								break;
							}
							IL_00d3:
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
		private struct <AniShowBottomPanel>d__77 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public VideoPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VideoPanel videoPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						default:
							((VideoPanel)(videoPanel)).ShowBottomPanel((((byte)(1))) != 0);
							eTTask = ((ETTask)(((Animator)(videoPanel.bottomPanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_004d;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_004d:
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
		private struct <AutoFinish>d__51 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public VideoPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VideoPanel videoPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 0);
					System.Action action = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							break;
						case 1:
							action();
							break;
						default:
						{
							string text = ZString.Concat((string)("视频播放失败,将在2秒后自动结束 URL:"), (string)(((VideoPlayer)(videoPanel.videoPlayer)).url));
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((514144806));
							UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((2000), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_012e;
						}
						case 5:
						{
							((ETTask)(eTTask)).GetResult();
							System.Action videoFinishedCallback = videoPanel._videoFinishedCallback;
							if (videoFinishedCallback == null)
							{
								action = videoFinishedCallback;
								num2 = 2;
							}
							else
							{
								action = videoFinishedCallback;
								num2 = 1;
							}
							continue;
						}
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_012e;
							}
							IL_012e:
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

		private const float Interval = 0.03f;

		public VideoPlayer videoPlayer;

		public WwiseVideoPlayerController wwiseVideoController;

		public RawImage rawImage;

		public UIStateBinder bottomPanelState;

		public UIStateBinder btnPlayState;

		public UIStateBinder btnVoiceState;

		public UIStateBinder btnSizeState;

		public TextMeshProUGUI txtCurTime;

		public TextMeshProUGUI txtTotalTime;

		public UnityEngine.UI.Slider slider;

		public Animator bottomPanelAnimator;

		public TMP_Dropdown dropdown;

		public RectTransform BlockMsg;

		public AspectRatioFitter videoAspectRatioFitter;

		private float _speed = 1908845755;

		private bool _playing;

		private bool _mute;

		private bool _canOperate = (byte)(1) != 0;

		[NonSerialized]
		public List<string> SpeedOptionsList = new List<string> { "0.5x", "1x", "1.5x" };

		[NonSerialized]
		public Dictionary<string, float> SpeedOptions = new Dictionary<string, float>
		{
			["0.5x"] = 1671585825,
			["1x"] = 1908845755,
			["1.5x"] = -1719887780
		};

		private RenderTexture _renderTexture;

		private bool _autoPlay;

		private float _startProgress;

		private bool _sliderDragging;

		private float _lastUpdateTime;

		private GameObject _bottomPanelGameObject;

		private bool _seeking;

		private float _videoTotalTime;

		private System.Action _videoFinishedCallback;

		private System.Action _videoPreparedCallback;

		public int SpeedIdx
		{
			get
			{
				return ((TMP_Dropdown)(dropdown)).value;
			}
			set
			{
				((TMP_Dropdown)(dropdown)).SetValueWithoutNotify((value));
				((VideoPanel)(this)).RefreshSpeed();
			}
		}

		public bool Playing
		{
			get
			{
				return _playing;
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
					case 0:
						uIStateBinder2 = uIStateBinder3;
						num3 = 0;
						goto IL_0074;
					case 1:
						uIStateBinder2 = uIStateBinder3;
						num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0074;
					case 2:
						{
							((UIStateBinder)(uIStateBinder)).ApplyState((num2));
							return;
						}
						IL_0074:
						num2 = num3;
						uIStateBinder = uIStateBinder2;
						num = 2;
						continue;
					}
					_playing = value;
					UIStateBinder uIStateBinder4 = btnPlayState;
					if (!_playing)
					{
						uIStateBinder3 = uIStateBinder4;
						num = 1;
					}
					else
					{
						uIStateBinder3 = uIStateBinder4;
						num = 0;
					}
				}
			}
		}

		public bool Mute
		{
			get
			{
				return _mute;
			}
			set
			{
				int num = 1;
				UIStateBinder uIStateBinder3 = default;
				UIStateBinder uIStateBinder = default;
				int num2 = default;
				while (true)
				{
					UIStateBinder uIStateBinder2;
					int num3;
					switch (num)
					{
					case 0:
						uIStateBinder2 = uIStateBinder3;
						num3 = 1;
						goto IL_006b;
					case 2:
						uIStateBinder2 = uIStateBinder3;
						num3 = 0;
						goto IL_006b;
					case 3:
						{
							((UIStateBinder)(uIStateBinder)).ApplyState((num2));
							return;
						}
						IL_006b:
						num2 = num3;
						uIStateBinder = uIStateBinder2;
						num = 3;
						continue;
					}
					_mute = value;
					UIStateBinder uIStateBinder4 = btnVoiceState;
					if (!_mute)
					{
						uIStateBinder3 = uIStateBinder4;
						num = 0;
					}
					else
					{
						uIStateBinder3 = uIStateBinder4;
						num = 2;
					}
				}
			}
		}

		public bool CanOperate
		{
			get
			{
				return _canOperate;
			}
			set
			{
				_canOperate = value;
				((GameObject)(((UnityEngine.Component)(BlockMsg)).gameObject)).SetActive(((((value ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		private void Awake()
		{
			_bottomPanelGameObject = ((UnityEngine.Component)(bottomPanelAnimator)).gameObject;
			((VideoPlayer)(videoPlayer)).prepareCompleted += (VideoPlayer.EventHandler)(new VideoPlayer.EventHandler(OnPrepareCompleted));
			((VideoPlayer)(videoPlayer)).loopPointReached += (VideoPlayer.EventHandler)(new VideoPlayer.EventHandler(OnVideoFinished));
			((VideoPlayer)(videoPlayer)).seekCompleted += (VideoPlayer.EventHandler)(new VideoPlayer.EventHandler(OnSeekCompleted));
			((VideoPlayer)(videoPlayer)).errorReceived += (VideoPlayer.ErrorEventHandler)(new VideoPlayer.ErrorEventHandler(OnVideoError));
			((UnityEvent<int>)(((TMP_Dropdown)(dropdown)).onValueChanged)).AddListener((UnityAction<int>)(new UnityAction<int>(OnDropdownValueChanged)));
			ButtonCallback buttonCallback = ((UnityEngine.Component)(slider)).GetComponent<ButtonCallback>();
			((ButtonCallback)(buttonCallback)).SetOnPointerDown((Action<PointerEventData>)(new Action<PointerEventData>(OnSliderDragStart)));
			((ButtonCallback)(buttonCallback)).SetOnPointerUp((Action<PointerEventData>)(new Action<PointerEventData>(OnSliderDragEnd)));
			((TMP_Text)(txtTotalTime)).text = (string)("00:00");
			((TMP_Text)(txtCurTime)).text = (string)("00:00");
			((VideoPanel)(this)).RefreshDropdownOptions((0));
			((Behaviour)(rawImage)).enabled = (((byte)(0))) != 0;
		}

		private void OnEnable()
		{
			((VideoPanel)(this)).ShowBottomPanel((((byte)(0))) != 0);
		}

		private void Update()
		{
						goto __obf_state_40_default;
			__obf_state_40_2:
				if (_seeking)
				{
					return;
				}
				goto __obf_state_40_5;
			__obf_state_40_3:
				if (!_sliderDragging)
				{
					goto __obf_state_40_2;
				}
				return;
			__obf_state_40_5:
				if (!(Time.time - _lastUpdateTime < -1860229462))
				{
					goto __obf_state_40_4;
				}
				return;
			__obf_state_40_default:
				if (!((VideoPanel)(this)).Playing)
				{
					return;
				}
				goto __obf_state_40_3;
			__obf_state_40_4:
				if (!((GameObject)(_bottomPanelGameObject)).activeSelf)
				{
					return;
				}
				goto __obf_state_40_0;
			__obf_state_40_0:
				{
					_lastUpdateTime = Time.time;
					float num2 = (float)((VideoPlayer)(videoPlayer)).frame / (float)((VideoPlayer)(videoPlayer)).frameCount;
					((UnityEngine.UI.Slider)(slider)).value = (num2);
					((VideoPanel)(this)).UpdateProgressText((num2));
					return;
				}


		}

		private void OnDisable()
		{
			((WwiseVideoPlayerController)(wwiseVideoController)).Stop();
			((VideoPanel)(this)).ShowBottomPanel((((byte)(0))) != 0);
		}

		private void OnDestroy()
		{
						goto __obf_state_41_default;
			__obf_state_41_1:
				((RenderTexture)(_renderTexture)).Release();
				UnityEngine.Object.Destroy((UnityEngine.Object)(_renderTexture));
				_renderTexture = null;
				goto IL_001a;
			__obf_state_41_default:
				if ((UnityEngine.Object)(_renderTexture) != (UnityEngine.Object)(null))
				{
					goto __obf_state_41_1;
				}
				goto IL_001a;
			__obf_state_41_2:
				{
					((VideoPlayer)(videoPlayer)).prepareCompleted -= (VideoPlayer.EventHandler)(new VideoPlayer.EventHandler(OnPrepareCompleted));
					((VideoPlayer)(videoPlayer)).loopPointReached -= (VideoPlayer.EventHandler)(new VideoPlayer.EventHandler(OnVideoFinished));
					((VideoPlayer)(videoPlayer)).seekCompleted -= (VideoPlayer.EventHandler)(new VideoPlayer.EventHandler(OnSeekCompleted));
					((VideoPlayer)(videoPlayer)).errorReceived -= (VideoPlayer.ErrorEventHandler)(new VideoPlayer.ErrorEventHandler(OnVideoError));
					((UnityEvent<int>)(((TMP_Dropdown)(dropdown)).onValueChanged)).RemoveListener((UnityAction<int>)(new UnityAction<int>(OnDropdownValueChanged)));
					return;
				}
			IL_001a:
				goto __obf_state_41_2;


		}

		public unsafe void OnPointerClickVideo()
		{
			int num = 7;
			AnimatorStateInfo animatorStateInfo = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((VideoPanel)(this)).AniHideBottomPanel())).Coroutine();
					return;
				case 3:
					((ETTask)(((VideoPanel)(this)).AniShowBottomPanel())).Coroutine();
					return;
				case 8:
					if (((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->shortNameHash == UIAnimNameDefine.ShowHash)
					{
						num = 1;
						break;
					}
					return;
				case 0:
					num = ((!((GameObject)(_bottomPanelGameObject)).activeSelf) ? 2 : 6);
					break;
				case 5:
					if (((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->shortNameHash == UIAnimNameDefine.HideHash)
					{
						goto IL_00f9;
					}
					num = 8;
					break;
				case 6:
					((ETTask)(((VideoPanel)(this)).AniHideBottomPanel())).Coroutine();
					return;
				case 4:
					if (((GameObject)(_bottomPanelGameObject)).activeSelf)
					{
						num = 5;
						break;
					}
					goto IL_00f9;
				case 2:
					((ETTask)(((VideoPanel)(this)).AniShowBottomPanel())).Coroutine();
					return;
				default:
					{
						animatorStateInfo = ((Animator)(bottomPanelAnimator)).GetCurrentAnimatorStateInfo((ExprUtility.Multiply((-1691519837), (0))));
						num = ((((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->shortNameHash == UIAnimNameDefine.EmptyHash) ? 0 : 4);
						break;
					}
					IL_00f9:
					num = 3;
					break;
				}
			}
		}

		private void OnSeekCompleted(VideoPlayer player)
		{
			_seeking = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_lastUpdateTime = Time.time;
		}

		private void OnVideoError(VideoPlayer source, string error)
		{
			VideoUtils.LogVideoError((string)(error), (string)(((VideoPlayer)(videoPlayer)).url));
			((ETTask)(((VideoPanel)(this)).AutoFinish())).Coroutine();
		}

		[AsyncStateMachine(typeof(<AutoFinish>d__51))]
		private unsafe ETTask AutoFinish()
		{
			<AutoFinish>d__51 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnPrepareCompleted(VideoPlayer player)
		{
			int num = 4;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					_renderTexture = new RenderTexture((int)((VideoPlayer)(videoPlayer)).width, (int)((VideoPlayer)(videoPlayer)).height, ExprUtility.Multiply((-1691519837), (0)), (RenderTextureFormat)(0));
					((RawImage)(rawImage)).texture = (UnityEngine.Texture)(_renderTexture);
					((Behaviour)(rawImage)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((VideoPlayer)(videoPlayer)).targetTexture = (RenderTexture)(_renderTexture);
					((AspectRatioFitter)(videoAspectRatioFitter)).aspectRatio = ((float)((VideoPlayer)(videoPlayer)).width / (float)((VideoPlayer)(videoPlayer)).height);
					((VideoPanel)(this)).SetVideoFrame(((int)((float)((VideoPlayer)(videoPlayer)).frameCount * _startProgress)));
					_startProgress = 1913848805;
					_videoTotalTime = (float)((VideoPlayer)(videoPlayer)).frameCount / ((VideoPlayer)(videoPlayer)).frameRate;
					((TMP_Text)(txtTotalTime)).text = (string)(ZString.Format((string)("{0:00}:{1:00}"), ((int)_videoTotalTime / 60), ((int)_videoTotalTime % 60)));
					if (_autoPlay)
					{
						num = 6;
						break;
					}
					goto IL_01e7;
				case 6:
					_autoPlay = (byte)(0) != 0;
					((WwiseVideoPlayerController)(wwiseVideoController)).Play();
					((VideoPanel)(this)).Playing = (((byte)(1))) != 0;
					goto IL_01e7;
				case 5:
					return;
				case 0:
					((RenderTexture)(_renderTexture)).Release();
					UnityEngine.Object.Destroy((UnityEngine.Object)(_renderTexture));
					_renderTexture = null;
					goto IL_002d;
				default:
					Log.Info((string)("视频准备完成 url " + ((VideoPlayer)(player)).url));
					if ((UnityEngine.Object)(_renderTexture) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_002d;
				case 1:
				{
					System.Action videoPreparedCallback = _videoPreparedCallback;
					if (videoPreparedCallback == null)
					{
						action = videoPreparedCallback;
						num = 5;
					}
					else
					{
						action = videoPreparedCallback;
						num = 2;
					}
					break;
				}
				case 2:
					{
						action();
						return;
					}
					IL_01e7:
					num = 1;
					break;
					IL_002d:
					num = 3;
					break;
				}
			}
		}

		public void OnDropdownValueChanged(int index)
		{
			((VideoPanel)(this)).RefreshSpeed();
		}

		private void OnVideoFinished(VideoPlayer player)
		{
			int num = 2;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				default:
					if (!((VideoPlayer)(videoPlayer)).isLooping)
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					((VideoPanel)(this)).Playing = (((byte)(0))) != 0;
					System.Action videoFinishedCallback = _videoFinishedCallback;
					if (videoFinishedCallback == null)
					{
						action = videoFinishedCallback;
						num = 0;
					}
					else
					{
						action = videoFinishedCallback;
						num = 3;
					}
					break;
				}
				case 3:
					action();
					return;
				}
			}
		}

		public void OnBtnPlay()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((VideoPanel)(this)).Playing = ((((((VideoPanel)(this)).Playing ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
					num = (((VideoPanel)(this)).Playing ? 2 : 1);
					break;
				case 2:
					((VideoPanel)(this)).PlayVideo();
					return;
				case 1:
					((WwiseVideoPlayerController)(wwiseVideoController)).Pause((((byte)(0))) != 0);
					return;
				}
			}
		}

		public void OnBtnMute()
		{
			((VideoPanel)(this)).Mute = ((((((VideoPanel)(this)).Mute ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
		}

		public void OnSliderDragStart(PointerEventData eventData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((Selectable)(slider)).interactable)
					{
						return;
					}
					break;
				case 1:
					_sliderDragging = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
				num = 1;
			}
		}

		public void OnSliderDragEnd(PointerEventData eventData)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((Selectable)(slider)).interactable)
					{
						return;
					}
					break;
				case 0:
				{
					_sliderDragging = (byte)(0) != 0;
					float num2 = ((UnityEngine.UI.Slider)(slider)).value;
					((VideoPanel)(this)).SetVideoFrame(((int)((float)((VideoPlayer)(videoPlayer)).frameCount * num2)));
					return;
				}
				}
				num = 0;
			}
		}

		public void SetVideoAutoSound(VideoClip videoClip, bool autoPlay = true, float progress = 0f, bool mute = false, bool loop = false)
		{
			((VideoPanel)(this)).OnPreSetVideo();
			wwiseVideoController.AutoWwise = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			((VideoPlayer)(videoPlayer)).isLooping = ((loop ? ((byte)1) : ((byte)0))) != 0;
			((VideoPanel)(this)).Mute = ((mute ? ((byte)1) : ((byte)0))) != 0;
			_startProgress = progress;
			_autoPlay = autoPlay;
			((VideoPlayer)(videoPlayer)).source = (VideoSource)(ExprUtility.Multiply((-1691519837), (0)));
			((VideoPlayer)(videoPlayer)).clip = (VideoClip)(videoClip);
			((VideoPlayer)(videoPlayer)).Prepare();
			((VideoPanel)(this)).OnSetVideo();
		}

		public void SetVideoAutoSound(string videoUrl, bool autoPlay = true, float progress = 0f, bool mute = false, bool loop = false)
		{
			((VideoPanel)(this)).OnPreSetVideo();
			wwiseVideoController.AutoWwise = (byte)(1) != 0;
			((VideoPlayer)(videoPlayer)).isLooping = ((loop ? ((byte)1) : ((byte)0))) != 0;
			((VideoPanel)(this)).Mute = ((mute ? ((byte)1) : ((byte)0))) != 0;
			_startProgress = progress;
			_autoPlay = autoPlay;
			((VideoPlayer)(videoPlayer)).SetUrl((string)(videoUrl), (((byte)(0))) != 0);
			((VideoPlayer)(videoPlayer)).Prepare();
			((VideoPanel)(this)).OnSetVideo();
		}

		public void SetVideoWithSound(VideoClip videoClip, int wwizeID, bool autoPlay = true, float progress = 0f, bool mute = false, bool loop = false)
		{
			((VideoPanel)(this)).OnPreSetVideo();
			((VideoPlayer)(videoPlayer)).isLooping = ((loop ? ((byte)1) : ((byte)0))) != 0;
			wwiseVideoController.AutoWwise = (byte)(0) != 0;
			((WwiseVideoPlayerController)(wwiseVideoController)).WwiseID = (wwizeID);
			((VideoPanel)(this)).Mute = ((mute ? ((byte)1) : ((byte)0))) != 0;
			_startProgress = progress;
			_autoPlay = autoPlay;
			((VideoPlayer)(videoPlayer)).source = (VideoSource)(0);
			((VideoPlayer)(videoPlayer)).clip = (VideoClip)(videoClip);
			((VideoPlayer)(videoPlayer)).Prepare();
			((VideoPanel)(this)).OnSetVideo();
		}

		public void SetVideoWithSound(string videoUrl, int wwizeID, bool autoPlay = true, float progress = 0f, bool mute = false, bool loop = false)
		{
			((VideoPanel)(this)).OnPreSetVideo();
			((VideoPlayer)(videoPlayer)).isLooping = ((loop ? ((byte)1) : ((byte)0))) != 0;
			wwiseVideoController.AutoWwise = (byte)(0) != 0;
			((WwiseVideoPlayerController)(wwiseVideoController)).WwiseID = (wwizeID);
			((VideoPanel)(this)).Mute = ((mute ? ((byte)1) : ((byte)0))) != 0;
			_startProgress = progress;
			_autoPlay = autoPlay;
			((VideoPlayer)(videoPlayer)).SetUrl((string)(videoUrl), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((VideoPlayer)(videoPlayer)).Prepare();
			((VideoPanel)(this)).OnSetVideo();
		}

		public void SetVideo(VideoClip videoClip, bool autoPlay = true, float progress = 0f, bool mute = false, bool loop = false)
		{
			((VideoPanel)(this)).OnPreSetVideo();
			((VideoPlayer)(videoPlayer)).isLooping = ((loop ? ((byte)1) : ((byte)0))) != 0;
			wwiseVideoController.AutoWwise = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((WwiseVideoPlayerController)(wwiseVideoController)).WwiseID = (ExprUtility.Multiply((-1691519837), (0)));
			((VideoPanel)(this)).Mute = ((mute ? ((byte)1) : ((byte)0))) != 0;
			_startProgress = progress;
			_autoPlay = autoPlay;
			((VideoPlayer)(videoPlayer)).source = (VideoSource)(0);
			((VideoPlayer)(videoPlayer)).clip = (VideoClip)(videoClip);
			((VideoPlayer)(videoPlayer)).Prepare();
			((VideoPanel)(this)).OnSetVideo();
		}

		public void SetVideo(string videoUrl, bool autoPlay = true, float progress = 0f, bool mute = false, bool loop = false)
		{
			((VideoPanel)(this)).OnPreSetVideo();
			((VideoPlayer)(videoPlayer)).isLooping = ((loop ? ((byte)1) : ((byte)0))) != 0;
			wwiseVideoController.AutoWwise = (byte)(0) != 0;
			((WwiseVideoPlayerController)(wwiseVideoController)).WwiseID = (0);
			((VideoPanel)(this)).Mute = ((mute ? ((byte)1) : ((byte)0))) != 0;
			_startProgress = progress;
			_autoPlay = autoPlay;
			((VideoPlayer)(videoPlayer)).SetUrl((string)(videoUrl), (((byte)(0))) != 0);
			((VideoPlayer)(videoPlayer)).Prepare();
			((VideoPanel)(this)).OnSetVideo();
		}

		private void OnPreSetVideo()
		{
			((Behaviour)(rawImage)).enabled = (((byte)(0))) != 0;
			((WwiseVideoPlayerController)(wwiseVideoController)).Stop();
			((WwiseVideoPlayerController)(wwiseVideoController)).WwiseID = (0);
			((VideoPanel)(this)).Playing = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((TMP_Text)(txtCurTime)).text = (string)("00:00");
			((TMP_Text)(txtTotalTime)).text = (string)("00:00");
		}

		private void OnSetVideo()
		{
		}

		public void RefreshSpeed()
		{
			_speed = SpeedOptions[SpeedOptionsList[((TMP_Dropdown)(dropdown)).value]];
			((VideoPlayer)(videoPlayer)).playbackSpeed = (_speed);
		}

		public void PlayOrResumeVideo()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((VideoPlayer)(videoPlayer)).isPrepared) ? 2 : 1);
					break;
				case 1:
					if (((VideoPanel)(this)).Playing)
					{
						return;
					}
					num = 3;
					break;
				case 2:
					Log.Warning((string)("Video not prepared"));
					return;
				case 3:
					((VideoPanel)(this)).Playing = (((byte)(1))) != 0;
					((VideoPanel)(this)).PlayVideo();
					return;
				}
			}
		}

		public void PlayVideo()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					((VideoPanel)(this)).SetVideoFrame((0));
					((WwiseVideoPlayerController)(wwiseVideoController)).Play();
					return;
				default:
					num = ((((VideoPlayer)(videoPlayer)).frame == 0L) ? 3 : 1);
					break;
				case 3:
					((WwiseVideoPlayerController)(wwiseVideoController)).Play();
					return;
				case 1:
					num = (((ulong)((VideoPlayer)(videoPlayer)).frame >= (ulong)((long)((VideoPlayer)(videoPlayer)).frameCount - (long)(1))) ? 0 : 2);
					break;
				case 2:
					((WwiseVideoPlayerController)(wwiseVideoController)).Resume();
					return;
				}
			}
		}

		public void SetVideoFrame(int frame)
		{
			((VideoPlayer)(videoPlayer)).frame = (frame);
			_seeking = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			((VideoPanel)(this)).UpdateProgressText(((float)frame / (float)((VideoPlayer)(videoPlayer)).frameCount));
		}

		public void SetFinishCallback(System.Action callback)
		{
			_videoFinishedCallback = callback;
		}

		public void SetPreparedCallback(System.Action callback)
		{
			_videoPreparedCallback = callback;
		}

		public void StopVideo()
		{
			((WwiseVideoPlayerController)(wwiseVideoController)).Stop();
		}

		public void SetStyle(EBottomPanelStyle style)
		{
			((UIStateBinder)(bottomPanelState)).ApplyState(((int)style));
			((VideoPanel)(this)).SetSliderInteractable(((((uint)style > (uint)(0)) ? ((byte)1) : ((byte)0))) != 0);
		}

		public void ShowBottomPanel(bool bshow)
		{
			((GameObject)(_bottomPanelGameObject)).SetActive(((bshow ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<AniHideBottomPanel>d__76))]
		public unsafe ETTask AniHideBottomPanel()
		{
			<AniHideBottomPanel>d__76 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<AniShowBottomPanel>d__77))]
		public unsafe ETTask AniShowBottomPanel()
		{
			<AniShowBottomPanel>d__77 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void UpdateProgressText(float percent)
		{
			int num = (int)ExprUtility.Multiply((_videoTotalTime), (percent));
			((TMP_Text)(txtCurTime)).text = (string)(ZString.Format((string)("{0:00}:{1:00}"), (num / 60), (num % 60)));
		}

		public void RefreshDropdownOptions(int curIndex = 0)
		{
			((TMP_Dropdown)(dropdown)).ClearOptions();
			((TMP_Dropdown)(dropdown)).AddOptions((List<string>)(SpeedOptionsList));
			((TMP_Dropdown)(dropdown)).value = (curIndex);
		}

		public void SetSliderInteractable(bool value)
		{
			((Selectable)(slider)).interactable = ((value ? ((byte)1) : ((byte)0))) != 0;
		}

		public void SetHandleActive(bool value)
		{
			((GameObject)(((UnityEngine.Component)(((UnityEngine.UI.Slider)(slider)).handleRect)).gameObject)).SetActive(((value ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
