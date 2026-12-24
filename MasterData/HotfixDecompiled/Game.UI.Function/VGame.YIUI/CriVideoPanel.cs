namespace VGame.YIUI
{
	public class CriVideoPanel : MonoBehaviour
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AniHideBottomPanel>d__77 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CriVideoPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CriVideoPanel criVideoPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((ETTask)(eTTask)).GetResult();
							if (((ETCancellationToken)(((Animator)(criVideoPanel.bottomPanelAnimator)).GetETCancellationToken())).IsCancel())
							{
								break;
							}
							num2 = 0;
							continue;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00dd;
						default:
							eTTask = ((ETTask)(((Animator)(criVideoPanel.bottomPanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00dd;
						case 0:
							{
								((CriVideoPanel)(criVideoPanel)).ShowBottomPanel((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								break;
							}
							IL_00dd:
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
		private struct <AniShowBottomPanel>d__78 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CriVideoPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CriVideoPanel criVideoPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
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
							((CriVideoPanel)(criVideoPanel)).ShowBottomPanel((((byte)(1))) != 0);
							eTTask = ((ETTask)(((Animator)(criVideoPanel.bottomPanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_015d;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015d;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_015d:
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
		private struct <AutoFinish>d__47 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CriVideoPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CriVideoPanel criVideoPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 5);
					ETTask eTTask = default;
					System.Action action = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
						{
							((ETTask)(eTTask)).GetResult();
							System.Action videoFinishedCallback = criVideoPanel._videoFinishedCallback;
							if (videoFinishedCallback == null)
							{
								action = videoFinishedCallback;
								num2 = 4;
							}
							else
							{
								action = videoFinishedCallback;
								num2 = 3;
							}
							continue;
						}
						case 3:
							action();
							goto end_IL_0034;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 4:
							goto end_IL_0034;
						default:
							Log.Warning((string)(ZString.Concat((string)("视频播放失败,将在2秒后自动结束 URL:"), (string)(((WwiseCriManaMovieController)(criVideoPanel.wwiseCriManaMovieController)).GetVideoPath()))));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((2000), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						num2 = 1;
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
		private struct <PlayVideo>d__62 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CriVideoPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CriVideoPanel criVideoPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (((WwiseCriManaMovieController)(criVideoPanel.wwiseCriManaMovieController)).GetCurrentTimeFrame() >= (uint)((int)((WwiseCriManaMovieController)(criVideoPanel.wwiseCriManaMovieController)).GetTotalDurationFrames() - (1)))
							{
								num2 = 2;
								continue;
							}
							goto IL_0058;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto IL_0058;
						case 2:
							eTTask = ((ETTask)(((CriVideoPanel)(criVideoPanel)).SetVideoFrame((0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0122;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0122;
						case 5:
							{
								((WwiseCriManaMovieController)(criVideoPanel.wwiseCriManaMovieController)).Play();
								break;
							}
							IL_0058:
							num2 = 5;
							continue;
							IL_0122:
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
		private struct <SeekToSeconds>d__73 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public CriVideoPanel <>4__this;

			public double seconds;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CriVideoPanel criVideoPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask<bool> awaiter = default;
					while (true)
					{
						switch (num2)
						{
						default:
							awaiter = ((ETTask<bool>)(((WwiseCriManaMovieController)(criVideoPanel.wwiseCriManaMovieController)).SeekToSeconds((seconds)))).GetAwaiter();
							if (!((ETTask<bool>)(awaiter)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0092;
						case 0:
							awaiter = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0092;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 1:
							{
								((ETTask<bool>)(awaiter)).GetResult();
								((WwiseCriManaMovieController)(criVideoPanel.wwiseCriManaMovieController)).Play();
								break;
							}
							IL_0092:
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
					Exception exception = ex;
					<>1__state = -2;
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
		private struct <SetVideoFrame>d__63 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CriVideoPanel <>4__this;

			public int frame;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CriVideoPanel criVideoPanel = <>4__this;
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
							goto IL_00fa;
						default:
							eTTask = ((ETTask<bool>)(((WwiseCriManaMovieController)(criVideoPanel.wwiseCriManaMovieController)).SeekToFrame((frame)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00fa;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								((CriVideoPanel)(criVideoPanel)).UpdateProgressText(((float)frame / (float)((WwiseCriManaMovieController)(criVideoPanel.wwiseCriManaMovieController)).GetTotalDurationFrames()));
								break;
							}
							IL_00fa:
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

		private const float Interval = 0.03f;

		public WwiseCriManaMovieController wwiseCriManaMovieController;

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

		private bool _sliderDragging;

		private float _lastUpdateTime;

		private GameObject _bottomPanelGameObject;

		private double _videoTotalTime;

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
				((CriVideoPanel)(this)).RefreshSpeed();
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
					case 2:
						uIStateBinder2 = uIStateBinder3;
						num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0074;
					case 0:
						uIStateBinder2 = uIStateBinder3;
						num3 = 0;
						goto IL_0074;
					case 3:
						{
							((UIStateBinder)(uIStateBinder)).ApplyState((num2));
							return;
						}
						IL_0074:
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
						num = 2;
					}
					else
					{
						uIStateBinder3 = uIStateBinder4;
						num = 0;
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
				((GameObject)(((UnityEngine.Component)(BlockMsg)).gameObject)).SetActive(((((value ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		public bool VideoLoop => wwiseCriManaMovieController.VideoLoop;

		private void Awake()
		{
			_bottomPanelGameObject = ((UnityEngine.Component)(bottomPanelAnimator)).gameObject;
			((WwiseCriManaMovieController)(wwiseCriManaMovieController)).RegisterVideoEventCallback((Action<CriManaMovieMaterial, Player.Status>)(new Action<CriManaMovieMaterial, Player.Status>(OnVideoEvent)));
			((UnityEvent<int>)(((TMP_Dropdown)(dropdown)).onValueChanged)).AddListener((UnityAction<int>)(new UnityAction<int>(OnDropdownValueChanged)));
			ButtonCallback buttonCallback = ((UnityEngine.Component)(slider)).GetComponent<ButtonCallback>();
			((ButtonCallback)(buttonCallback)).SetOnPointerDown((Action<PointerEventData>)(new Action<PointerEventData>(OnSliderDragStart)));
			((ButtonCallback)(buttonCallback)).SetOnPointerUp((Action<PointerEventData>)(new Action<PointerEventData>(OnSliderDragEnd)));
			((TMP_Text)(txtTotalTime)).text = (string)("00:00");
			((TMP_Text)(txtCurTime)).text = (string)("00:00");
			((CriVideoPanel)(this)).RefreshDropdownOptions((ExprUtility.Multiply((-1691519837), (0))));
		}

		private void OnEnable()
		{
			((CriVideoPanel)(this)).ShowBottomPanel((((byte)(0))) != 0);
		}

		private void Update()
		{
						goto __obf_state_2_default;
			__obf_state_2_2:
				if (!((WwiseCriManaMovieController)(wwiseCriManaMovieController)).CanPlay())
				{
					return;
				}
				goto __obf_state_2_5;
			__obf_state_2_4:
				if (!_sliderDragging)
				{
					goto __obf_state_2_2;
				}
				return;
			__obf_state_2_5:
				if (!(ExprUtility.Subtract((Time.time), (_lastUpdateTime)) < -1860229462))
				{
					goto __obf_state_2_3;
				}
				return;
			__obf_state_2_default:
				if (!((CriVideoPanel)(this)).Playing)
				{
					return;
				}
				goto __obf_state_2_4;
			__obf_state_2_3:
				if (!((GameObject)(_bottomPanelGameObject)).activeSelf)
				{
					return;
				}
				goto __obf_state_2_0;
			__obf_state_2_0:
				{
					_lastUpdateTime = Time.time;
					float num2 = ((WwiseCriManaMovieController)(wwiseCriManaMovieController)).GetProgress();
					((UnityEngine.UI.Slider)(slider)).value = (num2);
					((CriVideoPanel)(this)).UpdateProgressText((num2));
					return;
				}


		}

		private void OnDisable()
		{
			((WwiseCriManaMovieController)(wwiseCriManaMovieController)).Stop();
			((CriVideoPanel)(this)).ShowBottomPanel((((byte)(0))) != 0);
		}

		private void OnDestroy()
		{
						goto __obf_state_3_default;
			__obf_state_3_2:
				((RenderTexture)(_renderTexture)).Release();
				UnityEngine.Object.Destroy((UnityEngine.Object)(_renderTexture));
				_renderTexture = null;
				goto IL_0060;
			__obf_state_3_default:
				if ((UnityEngine.Object)(_renderTexture) != (UnityEngine.Object)(null))
				{
					goto __obf_state_3_2;
				}
				goto IL_0060;
			__obf_state_3_1:
				{
					((UnityEvent<int>)(((TMP_Dropdown)(dropdown)).onValueChanged)).RemoveListener((UnityAction<int>)(new UnityAction<int>(OnDropdownValueChanged)));
					return;
				}
			IL_0060:
				goto __obf_state_3_1;


		}

		public unsafe void OnPointerClickVideo()
		{
			int num = 8;
			AnimatorStateInfo animatorStateInfo = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((ETTask)(((CriVideoPanel)(this)).AniHideBottomPanel())).Coroutine();
					return;
				default:
					animatorStateInfo = ((Animator)(bottomPanelAnimator)).GetCurrentAnimatorStateInfo((0));
					num = ((((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->shortNameHash == UIAnimNameDefine.EmptyHash) ? 2 : 7);
					break;
				case 7:
					if (((GameObject)(_bottomPanelGameObject)).activeSelf)
					{
						num = 0;
						break;
					}
					goto IL_0032;
				case 3:
					((ETTask)(((CriVideoPanel)(this)).AniShowBottomPanel())).Coroutine();
					return;
				case 0:
					if (((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->shortNameHash == UIAnimNameDefine.HideHash)
					{
						goto IL_0032;
					}
					num = 1;
					break;
				case 1:
					if (((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->shortNameHash == UIAnimNameDefine.ShowHash)
					{
						num = 4;
						break;
					}
					return;
				case 2:
					num = ((!((GameObject)(_bottomPanelGameObject)).activeSelf) ? 5 : 6);
					break;
				case 6:
					((ETTask)(((CriVideoPanel)(this)).AniHideBottomPanel())).Coroutine();
					return;
				case 5:
					{
						((ETTask)(((CriVideoPanel)(this)).AniShowBottomPanel())).Coroutine();
						return;
					}
					IL_0032:
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<AutoFinish>d__47))]
		private unsafe ETTask AutoFinish()
		{
			<AutoFinish>d__47 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnVideoEvent(CriManaMovieMaterial controller, Player.Status status)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((CriVideoPanel)(this)).OnVideoFinished();
					return;
				case 3:
					((ETTask)(((CriVideoPanel)(this)).AutoFinish())).Coroutine();
					return;
				case 0:
					((CriVideoPanel)(this)).OnPrepareCompleted();
					return;
				}
				switch (status - 6)
				{
				default:
					return;
				case Player.Status.Stop:
					num = 2;
					break;
				case Player.Status.Prep:
					num = 0;
					break;
				case Player.Status.Dechead:
					num = 3;
					break;
				case Player.Status.WaitPrep:
					return;
				}
			}
		}

		private unsafe void OnPrepareCompleted()
		{
			int num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					((AspectRatioFitter)(videoAspectRatioFitter)).aspectRatio = (ExprUtility.Divide((((WwiseCriManaMovieController)(wwiseCriManaMovieController)).GetVideoWidth()), (((WwiseCriManaMovieController)(wwiseCriManaMovieController)).GetVideoHeight())));
					RectTransform rectTransform = ((UnityEngine.Component)(this)).GetComponent<RectTransform>();
					Rect rect = ((RectTransform)(rectTransform)).rect;
					float num2 = ((Rect*)((nint)(&rect)))->width;
					rect = ((RectTransform)(rectTransform)).rect;
					float num3 = num2 / ((Rect*)((nint)(&rect)))->height;
					((AspectRatioFitter)(videoAspectRatioFitter)).aspectMode = (AspectRatioFitter.AspectMode)((int)VideoUtils.GetVideoAspectMode((num3)));
					if (wwiseCriManaMovieController.AutoPlay)
					{
						num = 4;
						break;
					}
					goto IL_0022;
				}
				case 4:
					((CriVideoPanel)(this)).Playing = (((byte)(1))) != 0;
					goto IL_0022;
				case 3:
					return;
				case 2:
				{
					_videoTotalTime = ((WwiseCriManaMovieController)(wwiseCriManaMovieController)).GetTotalDurationSeconds();
					((TMP_Text)(txtTotalTime)).text = (string)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).GetFormattedTotalTime());
					System.Action videoPreparedCallback = _videoPreparedCallback;
					if (videoPreparedCallback == null)
					{
						action = videoPreparedCallback;
						num = 3;
					}
					else
					{
						action = videoPreparedCallback;
						num = 1;
					}
					break;
				}
				case 1:
					{
						action();
						return;
					}
					IL_0022:
					num = 2;
					break;
				}
			}
		}

		public void OnDropdownValueChanged(int index)
		{
			((CriVideoPanel)(this)).RefreshSpeed();
		}

		private void OnVideoFinished()
		{
			int num = 1;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					((CriVideoPanel)(this)).Playing = (((byte)(0))) != 0;
					System.Action videoFinishedCallback = _videoFinishedCallback;
					if (videoFinishedCallback == null)
					{
						action = videoFinishedCallback;
						num = 3;
					}
					else
					{
						action = videoFinishedCallback;
						num = 0;
					}
					break;
				}
				default:
					if (!wwiseCriManaMovieController.VideoLoop)
					{
						num = 2;
						break;
					}
					return;
				case 3:
					return;
				case 0:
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
				case 2:
					((CriVideoPanel)(this)).PlayVideo();
					return;
				default:
					((CriVideoPanel)(this)).Playing = ((((((CriVideoPanel)(this)).Playing ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
					num = (((CriVideoPanel)(this)).Playing ? 2 : 1);
					break;
				case 1:
					((WwiseCriManaMovieController)(wwiseCriManaMovieController)).Pause((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
			}
		}

		public void OnBtnMute()
		{
			((CriVideoPanel)(this)).Mute = ((((((CriVideoPanel)(this)).Mute ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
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
					_sliderDragging = (byte)(1) != 0;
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
					((ETTask<bool>)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).SeekToProgress((num2)))).Coroutine();
					return;
				}
				}
				num = 0;
			}
		}

		public void SetVideoAutoSound(string videoUrl, bool autoPlay = true, bool mute = false, bool loop = false)
		{
			((CriVideoPanel)(this)).OnPreSetVideo();
			wwiseCriManaMovieController.AutoWwise = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			wwiseCriManaMovieController.VideoLoop = loop;
			wwiseCriManaMovieController.AutoPlay = autoPlay;
			wwiseCriManaMovieController.videoRelativePath = videoUrl;
			((CriVideoPanel)(this)).Mute = ((mute ? ((byte)1) : ((byte)0))) != 0;
			((ETTask)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).LoadVideo())).Coroutine();
			((CriVideoPanel)(this)).OnSetVideo();
		}

		public void SetVideoWithSound(string videoUrl, int wwizeID, bool autoPlay = true, bool mute = false, bool loop = false)
		{
			((CriVideoPanel)(this)).OnPreSetVideo();
			wwiseCriManaMovieController.VideoLoop = loop;
			wwiseCriManaMovieController.AutoWwise = (byte)(0) != 0;
			((WwiseCriManaMovieController)(wwiseCriManaMovieController)).WwiseID = (wwizeID);
			wwiseCriManaMovieController.videoRelativePath = videoUrl;
			wwiseCriManaMovieController.AutoPlay = autoPlay;
			((CriVideoPanel)(this)).Mute = ((mute ? ((byte)1) : ((byte)0))) != 0;
			((ETTask)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).LoadVideo())).Coroutine();
			((CriVideoPanel)(this)).OnSetVideo();
		}

		private void OnPreSetVideo()
		{
			((WwiseCriManaMovieController)(wwiseCriManaMovieController)).WwiseID = (0);
			((CriVideoPanel)(this)).Playing = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((TMP_Text)(txtCurTime)).text = (string)("00:00");
			((TMP_Text)(txtTotalTime)).text = (string)("00:00");
		}

		private void OnSetVideo()
		{
		}

		public void RefreshSpeed()
		{
			_speed = SpeedOptions[SpeedOptionsList[((TMP_Dropdown)(dropdown)).value]];
			((WwiseCriManaMovieController)(wwiseCriManaMovieController)).SetPlaybackRate((_speed));
		}

		public void PlayOrResumeVideo()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.Warning((string)("Video not prepared"));
					return;
				default:
					num = ((!((WwiseCriManaMovieController)(wwiseCriManaMovieController)).CanPlay()) ? 1 : 2);
					break;
				case 2:
					((ETTask)(((CriVideoPanel)(this)).PlayVideo())).Coroutine();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayVideo>d__62))]
		public unsafe ETTask PlayVideo()
		{
			<PlayVideo>d__62 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SetVideoFrame>d__63))]
		public unsafe ETTask SetVideoFrame(int frame)
		{
			<SetVideoFrame>d__63 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.frame = frame;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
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
			((WwiseCriManaMovieController)(wwiseCriManaMovieController)).Stop();
		}

		public void PauseVideo(bool operateMusic = true)
		{
			((WwiseCriManaMovieController)(wwiseCriManaMovieController)).Pause(((operateMusic ? ((byte)1) : ((byte)0))) != 0);
		}

		public void ResumeVideo()
		{
			((WwiseCriManaMovieController)(wwiseCriManaMovieController)).Play();
		}

		public bool SetVideoAlpha(float alpha)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((WwiseCriManaMovieController)(wwiseCriManaMovieController)).SetVideoAlpha((alpha));
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((!(UnityEngine.Object)(wwiseCriManaMovieController) != (UnityEngine.Object)(null)) ? 2 : 0);
			}
		}

		public unsafe bool TryGetVideoAlpha(out float alpha)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((WwiseCriManaMovieController)(wwiseCriManaMovieController)).TryGetVideoAlpha(out alpha);
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				alpha = 1908845755;
				num = ((UnityEngine.Object)(wwiseCriManaMovieController) != (UnityEngine.Object)(null) ? 1 : 2);
			}
		}

		public void ResetVideoAlpha()
		{
			int num = 0;
			WwiseCriManaMovieController wwiseCriManaMovieController = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((WwiseCriManaMovieController)(wwiseCriManaMovieController)).ResetVideoAlpha();
					return;
				}
				WwiseCriManaMovieController wwiseCriManaMovieController2 = this.wwiseCriManaMovieController;
				if ((object)wwiseCriManaMovieController2 == null)
				{
					wwiseCriManaMovieController = wwiseCriManaMovieController2;
					num = 2;
				}
				else
				{
					wwiseCriManaMovieController = wwiseCriManaMovieController2;
					num = 1;
				}
			}
		}

		public void SetVideoLoop(bool value)
		{
			wwiseCriManaMovieController.VideoLoop = value;
		}

		[AsyncStateMachine(typeof(<SeekToSeconds>d__73))]
		public void SeekToSeconds(double seconds = -3.0)
		{
			<SeekToSeconds>d__73 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.seconds = seconds;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		public void SetEndLoop(double seconds = -3.0)
		{
			wwiseCriManaMovieController.VideoLoop = (byte)(1) != 0;
			((WwiseCriManaMovieController)(wwiseCriManaMovieController)).SetEndLoop((seconds));
		}

		public void SetStyle(EBottomPanelStyle style)
		{
			((UIStateBinder)(bottomPanelState)).ApplyState(((int)style));
			((CriVideoPanel)(this)).SetSliderInteractable(((((uint)style > (uint)(0)) ? ((byte)1) : ((byte)0))) != 0);
		}

		public void ShowBottomPanel(bool bshow)
		{
			((GameObject)(_bottomPanelGameObject)).SetActive(((bshow ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<AniHideBottomPanel>d__77))]
		public unsafe ETTask AniHideBottomPanel()
		{
			<AniHideBottomPanel>d__77 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<AniShowBottomPanel>d__78))]
		public unsafe ETTask AniShowBottomPanel()
		{
			<AniShowBottomPanel>d__78 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void UpdateProgressText(float percent)
		{
			int num = (int)(_videoTotalTime * (double)percent);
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
