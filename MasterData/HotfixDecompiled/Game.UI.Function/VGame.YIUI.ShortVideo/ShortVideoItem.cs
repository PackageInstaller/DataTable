namespace VGame.YIUI.ShortVideo
{
	public sealed class ShortVideoItem : ShortVideoItemBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DelayStart3Combo>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ShortVideoItem <>4__this;

			private ETCancellationToken <_token>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ShortVideoItem shortVideoItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 3);
					ETTask eTTask = default;
					ETCancellationToken eTCancellationToken = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							((Animator)(((ShortVideoItemBase)(shortVideoItem)).u_ComItemBtnIcon_0Animator)).Play((UIAnimNameDefine.ShowHash));
							((Animator)(((ShortVideoItemBase)(shortVideoItem)).u_ComItemBtnIcon_1Animator)).Play((UIAnimNameDefine.ShowHash));
							((Animator)(((ShortVideoItemBase)(shortVideoItem)).u_ComItemBtnIcon_2Animator)).Play((UIAnimNameDefine.ShowHash));
							shortVideoItem._liked = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							((ShortVideoItem)(shortVideoItem)).RefreshNum((2));
							shortVideoItem._coined = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							((ShortVideoItem)(shortVideoItem)).RefreshNum((3));
							shortVideoItem._collected = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							((ShortVideoItem)(shortVideoItem)).RefreshNum((ExprUtility.Add((2018297415), (-2018297411))));
							if (shortVideoItem._collected)
							{
								num2 = 9;
								continue;
							}
							goto IL_01b9;
						case 0:
							num2 = 2;
							continue;
						default:
						{
							ETCancellationToken startComboToken = shortVideoItem._startComboToken;
							if (startComboToken == null)
							{
								eTCancellationToken = startComboToken;
								num2 = 0;
							}
							else
							{
								eTCancellationToken = startComboToken;
								num2 = 1;
							}
							continue;
						}
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0079;
						case 1:
							((ETCancellationToken)(eTCancellationToken)).Cancel();
							goto case 0;
						case 8:
							((ETTask)(eTTask)).GetResult();
							if (!((ETCancellationToken)(<_token>5__2)).IsCancel())
							{
								num2 = 7;
								continue;
							}
							break;
						case 2:
							shortVideoItem._startComboToken = new ETCancellationToken();
							<_token>5__2 = shortVideoItem._startComboToken;
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((500), (ETCancellationToken)(<_token>5__2), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0079;
						case 9:
							((ShortVideoItem)(shortVideoItem)).ShowMsg((string)(Lang.GetText((ExprUtility.Multiply((-1037496845), (1296322960))), (((byte)(0))) != 0)), (1908845755));
							goto IL_01b9;
						case 4:
							{
								shortVideoItem._responsePointUp = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							IL_0079:
							num2 = 8;
							continue;
							IL_01b9:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<_token>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<_token>5__2 = null;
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
		private struct <StartGuide>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ShortVideoItem <>4__this;

			private ETCancellationToken <_thisToken>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ShortVideoItem shortVideoItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fa;
						default:
							num2 = ((num == (1)) ? 5 : 1);
							continue;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (((ETCancellationToken)(<_thisToken>5__2)).IsCancel())
							{
								break;
							}
							num2 = 2;
							continue;
						case 1:
							shortVideoItem._needGuide = (byte)(1) != 0;
							((ShortVideoItem)(shortVideoItem)).SetAlpha((1908845755));
							((DanmakuPanel)(shortVideoItem._palDanMaku)).StartScroll((((byte)(0))) != 0);
							((GameObject)(((UnityEngine.Component)(((ShortVideoItemBase)(shortVideoItem)).u_ComBottomLeftRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((GameObject)(((UnityEngine.Component)(((ShortVideoItemBase)(shortVideoItem)).u_ComBottomRightRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							shortVideoItem._guideToken = new ETCancellationToken();
							<_thisToken>5__2 = shortVideoItem._guideToken;
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((ShortVideoPanel.GuideWait1 * (1000)), (ETCancellationToken)(<_thisToken>5__2), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00fa;
						case 2:
							((DanmakuPanel)(shortVideoItem._palDanMaku)).StartScroll((((byte)(1))) != 0);
							((GameObject)(((UnityEngine.Component)(((ShortVideoItemBase)(shortVideoItem)).u_ComBottomLeftRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((GameObject)(((UnityEngine.Component)(((ShortVideoItemBase)(shortVideoItem)).u_ComBottomRightRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((Animator)(((ShortVideoItemBase)(shortVideoItem)).u_ComShortVideoItemAnimator)).Play((UIAnimNameDefine.ShowHash));
							((Animator)(((ShortVideoItemBase)(shortVideoItem)).u_ComHeadFrameAnimator)).Play((UIAnimNameDefine.ShowHash));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((ShortVideoPanel.GuideWait2 * (1000)), (ETCancellationToken)(<_thisToken>5__2), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_00d6;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d6;
						case 6:
							((ETTask)(eTTask)).GetResult();
							if (!((ETCancellationToken)(<_thisToken>5__2)).IsCancel())
							{
								num2 = 9;
								continue;
							}
							break;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							{
								((ShortVideoItem)(shortVideoItem)).ShowMsg((string)(Lang.GetText((900012), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (943836882));
								shortVideoItem._guideToken = null;
								break;
							}
							IL_00fa:
							num2 = 4;
							continue;
							IL_00d6:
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
					<_thisToken>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<_thisToken>5__2 = null;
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

		public const string DanmakuPanelRes = "VGameUI/Common/Danmaku/DanmakuPanel.prefab";

		private DanmakuPanel _palDanMaku;

		private bool _subscribe;

		private bool _liked;

		private bool _coined;

		private bool _collected;

		public static readonly string[] TxtConst;

		private ShortVideoData _data;

		private RenderTexture _renderTexture;

		private bool _isSelect;

		private ETCancellationToken _guideToken;

		private ETCancellationToken _startComboToken;

		private const long PressDetection = 500L;

		private long _pressStart;

		private bool _responsePointUp = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private const int TextCollect = 900016;

		private const int TextGuide = 900012;

		private float _lastPlayTime;

		public ShortVideoCriMovieAgent criManaMovieAgent;

		private bool _needGuide;

		private int _msgGuid;

		public bool Subscribe
		{
			get
			{
				return _subscribe;
			}
			set
			{
				int num = 0;
				UIStateBinder uIStateBinder3 = default;
				UIStateBinder uIStateBinder = default;
				int num2 = default;
				while (true)
				{
					UIStateBinder uIStateBinder4;
					int num3;
					switch (num)
					{
					case 3:
						uIStateBinder4 = uIStateBinder3;
						num3 = 1;
						goto IL_0083;
					default:
						if (_subscribe != value)
						{
							num = 1;
							break;
						}
						return;
					case 2:
						uIStateBinder4 = uIStateBinder3;
						num3 = 0;
						goto IL_0083;
					case 1:
					{
						_subscribe = value;
						UIStateBinder uIStateBinder2 = ((ShortVideoItemBase)(this)).u_ComSubUIStateBinder;
						if (!value)
						{
							uIStateBinder3 = uIStateBinder2;
							num = 2;
						}
						else
						{
							uIStateBinder3 = uIStateBinder2;
							num = 3;
						}
						break;
					}
					case 4:
						{
							((UIStateBinder)(uIStateBinder)).ApplyState((num2));
							return;
						}
						IL_0083:
						num2 = num3;
						uIStateBinder = uIStateBinder4;
						num = 4;
						break;
					}
				}
			}
		}

		protected override void Initialize()
		{
			GameObject gameObject = ((YIUILoader)(YIUILoader.Instance)).InstantiateGameObject((string)("VGameUI/Common/Danmaku/DanmakuPanel.prefab"));
			((Transform)(((GameObject)(gameObject)).GetComponent<RectTransform>())).SetParent((Transform)(((ShortVideoItemBase)(this)).u_ComDanmakuPanelRectTransform), (((byte)(0))) != 0);
			_palDanMaku = ((GameObject)(gameObject)).GetComponent<DanmakuPanel>();
			ButtonCallback buttonCallback = ((UnityEngine.Component)(((ShortVideoItemBase)(this)).u_ComImageButton)).GetComponent<ButtonCallback>();
			((ButtonCallback)(buttonCallback)).SetOnPointerDown((Action<PointerEventData>)(new Action<PointerEventData>(OnLikeBtnDown)));
			((ButtonCallback)(buttonCallback)).SetOnPointerUp((Action<PointerEventData>)(new Action<PointerEventData>(OnLikeBtnUp)));
			((ETTask<bool>)(((DanmakuPanel)(_palDanMaku)).OnOpen((0), (((byte)(0))) != 0, (((byte)(0))) != 0, (0), (((byte)(1))) != 0))).Coroutine();
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			int num = 0;
			RenderTexture renderTexture2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = 1;
					break;
				case 4:
					((RenderTexture)(renderTexture2)).Release();
					goto case 5;
				default:
					if ((UnityEngine.Object)(_renderTexture) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_002e;
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(_renderTexture));
					_renderTexture = null;
					goto IL_002e;
				case 3:
				{
					RenderTexture renderTexture = _renderTexture;
					if ((object)renderTexture == null)
					{
						renderTexture2 = renderTexture;
						num = 5;
					}
					else
					{
						renderTexture2 = renderTexture;
						num = 4;
					}
					break;
				}
				case 2:
					{
						((ShortVideoItem)(this)).StopVideo();
						return;
					}
					IL_002e:
					num = 2;
					break;
				}
			}
		}

		public void OnClose()
		{
			((DanmakuPanel)(_palDanMaku)).OnClose();
		}

		public void initVideoAgetnt(ShortVideoCriMovieAgent agent)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ShortVideoItem)(this)).PlayVideo();
					return;
				default:
					if ((UnityEngine.Object)(criManaMovieAgent) == (UnityEngine.Object)(agent))
					{
						return;
					}
					num = 1;
					break;
				case 3:
					((ShortVideoItem)(this)).AspectVideo();
					num = ((!_isSelect) ? 4 : 0);
					break;
				case 4:
					((ShortVideoItem)(this)).Rewind();
					return;
				case 1:
					criManaMovieAgent = agent;
					((ShortVideoCriMovieAgent)(criManaMovieAgent)).SetRefRawImage((RawImage)(((ShortVideoItemBase)(this)).u_ComVideoRawImage));
					((ShortVideoCriMovieAgent)(criManaMovieAgent)).SetPreparedCallback((System.Action)(new System.Action(OnPrepareCompleted)));
					if (((ShortVideoCriMovieAgent)(criManaMovieAgent)).CanPlay())
					{
						num = 3;
						break;
					}
					return;
				}
			}
		}

		public void Refresh(ShortVideoData data, bool select, Vector2 size, bool startDanmaku = true)
		{
			_data = data;
			((RectTransform)(((ShortVideoItemBase)(this)).u_ComShortVideoItemRectTransform)).sizeDelta = (size);
			((ShortVideoItem)(this)).Refresh(((select ? ((byte)1) : ((byte)0))) != 0, ((startDanmaku ? ((byte)1) : ((byte)0))) != 0);
		}

		public void Refresh(bool select, bool startDanmaku = true)
		{
			int num = 3;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					_needGuide = (byte)(0) != 0;
					ETCancellationToken guideToken = _guideToken;
					if (guideToken == null)
					{
						eTCancellationToken = guideToken;
						num = 1;
					}
					else
					{
						eTCancellationToken = guideToken;
						num = 2;
					}
					continue;
				}
				case 2:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 1;
				case 1:
					num = 5;
					continue;
				case 5:
					_guideToken = null;
					((DanmakuPanel)(_palDanMaku)).OnClose();
					((ShortVideoItem)(this)).Rewind();
					return;
				case 0:
					((ETTask<bool>)(((DanmakuPanel)(_palDanMaku)).OnOpen((_data.BulletID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), ((startDanmaku ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					((UIDataValueBase<string>)(((ShortVideoItemBase)(this)).u_DataName)).SetValue((string)(_data.Name), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((UIDataValueBase<string>)(((ShortVideoItemBase)(this)).u_DataDesc)).SetValue((string)(_data.Desc), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((GameObject)(((UnityEngine.Component)(((ShortVideoItemBase)(this)).u_ComTagRectTransform)).gameObject)).SetActive(((_data.Tag ? ((byte)1) : ((byte)0))) != 0);
					((Image)(((ShortVideoItemBase)(this)).u_ComHeadImage)).sprite = (Sprite)(_data.imageSprite);
					((ShortVideoItem)(this)).RefreshNum((0));
					((ShortVideoItem)(this)).RePlayVideo();
					return;
				}
				bool flag = ((select == _isSelect) ? 1 : 0) == 0;
				_isSelect = select;
				((ShortVideoItem)(this)).EndCurAnimation((Animator)(((ShortVideoItemBase)(this)).u_ComItemBtnIcon_0Animator));
				((ShortVideoItem)(this)).EndCurAnimation((Animator)(((ShortVideoItemBase)(this)).u_ComItemBtnIcon_1Animator));
				((ShortVideoItem)(this)).EndCurAnimation((Animator)(((ShortVideoItemBase)(this)).u_ComItemBtnIcon_2Animator));
				((GameObject)(((UnityEngine.Component)(((ShortVideoItemBase)(this)).u_ComBottomLeftRectTransform)).gameObject)).SetActive(((select ? ((byte)1) : ((byte)0))) != 0);
				((GameObject)(((UnityEngine.Component)(((ShortVideoItemBase)(this)).u_ComBottomRightRectTransform)).gameObject)).SetActive(((select ? ((byte)1) : ((byte)0))) != 0);
				if (!select)
				{
					num = 4;
					continue;
				}
				if (flag)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private unsafe void EndCurAnimation(Animator animator)
		{
			AnimatorStateInfo animatorStateInfo = ((Animator)(animator)).GetCurrentAnimatorStateInfo((ExprUtility.Multiply((-1691519837), (0))));
			((Animator)(animator)).Play((((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->shortNameHash), (0), (1908845755));
			((Animator)(animator)).Update((1913848805));
		}

		private void AspectVideo()
		{
			AspectRatioFitter aspectRatioFitter = ((UnityEngine.Component)(((ShortVideoItemBase)(this)).u_ComVideoRawImage)).GetComponent<AspectRatioFitter>();
			int num = ((WwiseCriManaMovieController)(criManaMovieAgent.wwiseCriManaMovieController)).GetVideoWidth();
			int num2 = ((WwiseCriManaMovieController)(criManaMovieAgent.wwiseCriManaMovieController)).GetVideoHeight();
			((AspectRatioFitter)(aspectRatioFitter)).aspectRatio = ((float)num / (float)num2);
			AspectRatioFitter.AspectMode aspectMode = VideoUtils.GetVideoAspectMode((ExprUtility.Divide((((RectTransform)(OwnerRectTransform)).sizeDelta.x), (((RectTransform)(OwnerRectTransform)).sizeDelta.y))));
			((AspectRatioFitter)(aspectRatioFitter)).aspectMode = (AspectRatioFitter.AspectMode)((int)aspectMode);
		}

		private void OnLikeBtnUp(PointerEventData evt)
		{
			int num = 2;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				default:
					((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(((PanelMgr)(m_PanelMgr)).GetPanel<ShortVideoPanel>().LoopScroll)).CanDrag = (((byte)(1))) != 0;
					num = (_responsePointUp ? 5 : 8);
					continue;
				case 0:
					if (TimeHelper.ClientFrameTime() - _pressStart < 500)
					{
						num = 3;
						continue;
					}
					return;
				case 5:
				{
					ETCancellationToken startComboToken = _startComboToken;
					if (startComboToken == null)
					{
						eTCancellationToken = startComboToken;
						num = 7;
					}
					else
					{
						eTCancellationToken = startComboToken;
						num = 1;
					}
					continue;
				}
				case 1:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					break;
				case 3:
					((ShortVideoItemBase)(this)).OnEventLikeAction();
					return;
				case 8:
					_responsePointUp = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				case 6:
					_startComboToken = null;
					num = (_liked ? 4 : 0);
					continue;
				case 4:
					((ShortVideoItemBase)(this)).OnEventLikeAction();
					return;
				case 7:
					break;
				}
				num = 6;
			}
		}

		private void OnLikeBtnDown(PointerEventData evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((ShortVideoItem)(this)).DelayStart3Combo())).Coroutine();
					return;
				}
				((YIUILoopScroll<ShortVideoData, ShortVideoItem>)(((PanelMgr)(m_PanelMgr)).GetPanel<ShortVideoPanel>().LoopScroll)).CanDrag = (((byte)(0))) != 0;
				_pressStart = TimeHelper.ClientFrameTime();
				if (!_liked)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnEventSubAction()
		{
			((ShortVideoItem)(this)).Subscribe = ((((((ShortVideoItem)(this)).Subscribe ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
			((ShortVideoItem)(this)).RefreshNum((1));
		}

		protected override void OnEventLikeAction()
		{
			int num = 1;
			Animator animator3 = default;
			Animator animator = default;
			int num2 = default;
			while (true)
			{
				Animator animator2;
				int num3;
				switch (num)
				{
				case 3:
					animator2 = animator3;
					num3 = UIAnimNameDefine.HideHash;
					goto IL_0092;
				case 2:
					animator2 = animator3;
					num3 = UIAnimNameDefine.ShowHash;
					goto IL_0092;
				case 0:
					{
						((Animator)(animator)).Play((num2));
						return;
					}
					IL_0092:
					num2 = num3;
					animator = animator2;
					num = 0;
					continue;
				}
				_liked = (_liked ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				((ShortVideoItem)(this)).RefreshNum((2));
				Animator animator4 = ((ShortVideoItemBase)(this)).u_ComItemBtnIcon_0Animator;
				if (!_liked)
				{
					animator3 = animator4;
					num = 3;
				}
				else
				{
					animator3 = animator4;
					num = 2;
				}
			}
		}

		protected override void OnEventCoinAction()
		{
			int num = 2;
			Animator animator3 = default;
			Animator animator = default;
			int num2 = default;
			while (true)
			{
				Animator animator2;
				int num3;
				switch (num)
				{
				case 0:
					animator2 = animator3;
					num3 = UIAnimNameDefine.HideHash;
					goto IL_0092;
				case 1:
					animator2 = animator3;
					num3 = UIAnimNameDefine.ShowHash;
					goto IL_0092;
				case 3:
					{
						((Animator)(animator)).Play((num2));
						return;
					}
					IL_0092:
					num2 = num3;
					animator = animator2;
					num = 3;
					continue;
				}
				_coined = (_coined ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				((ShortVideoItem)(this)).RefreshNum((3));
				Animator animator4 = ((ShortVideoItemBase)(this)).u_ComItemBtnIcon_1Animator;
				if (!_coined)
				{
					animator3 = animator4;
					num = 0;
				}
				else
				{
					animator3 = animator4;
					num = 1;
				}
			}
		}

		protected override void OnEventCollectAction()
		{
			int num = 1;
			Animator animator3 = default;
			Animator animator = default;
			int num2 = default;
			while (true)
			{
				Animator animator2;
				int num3;
				switch (num)
				{
				case 4:
				{
					Animator animator4 = ((ShortVideoItemBase)(this)).u_ComItemBtnIcon_2Animator;
					if (!_collected)
					{
						animator3 = animator4;
						num = 0;
					}
					else
					{
						animator3 = animator4;
						num = 2;
					}
					break;
				}
				case 3:
					((ShortVideoItem)(this)).ShowMsg((string)(Lang.GetText((ExprUtility.Multiply((-1037496845), (1296322960))), (((byte)(0))) != 0)), (1908845755));
					goto IL_0041;
				default:
					_collected = (_collected ? 1 : 0) == 0;
					((ShortVideoItem)(this)).RefreshNum((4));
					if (_collected)
					{
						num = 3;
						break;
					}
					goto IL_0041;
				case 2:
					animator2 = animator3;
					num3 = UIAnimNameDefine.ShowHash;
					goto IL_00fb;
				case 0:
					animator2 = animator3;
					num3 = UIAnimNameDefine.HideHash;
					goto IL_00fb;
				case 5:
					{
						((Animator)(animator)).Play((num2));
						return;
					}
					IL_00fb:
					num2 = num3;
					animator = animator2;
					num = 5;
					break;
					IL_0041:
					num = 4;
					break;
				}
			}
		}

		public void RefreshNum(int _case = 0)
		{
			int num;
			switch (_case)
			{
			case 3:
				num = 0;
				break;
			case 0:
				num = 28;
				break;
			case 2:
				num = 16;
				break;
			default:
				return;
			case 1:
				num = 4;
				break;
			case 4:
				num = 22;
				break;
			}
			TextMeshProUGUI textMeshProUGUI27 = default;
			ShortVideoItem shortVideoItem21 = default;
			int num14 = default;
			ShortVideoItem shortVideoItem4 = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			TextMeshProUGUI textMeshProUGUI13 = default;
			ShortVideoItem shortVideoItem11 = default;
			ShortVideoItem shortVideoItem7 = default;
			TextMeshProUGUI textMeshProUGUI8 = default;
			TextMeshProUGUI textMeshProUGUI6 = default;
			ShortVideoItem shortVideoItem5 = default;
			TextMeshProUGUI textMeshProUGUI19 = default;
			ShortVideoItem shortVideoItem16 = default;
			int num11 = default;
			TextMeshProUGUI textMeshProUGUI11 = default;
			ShortVideoItem shortVideoItem10 = default;
			TextMeshProUGUI textMeshProUGUI18 = default;
			ShortVideoItem shortVideoItem15 = default;
			int num10 = default;
			TextMeshProUGUI textMeshProUGUI17 = default;
			ShortVideoItem shortVideoItem14 = default;
			TextMeshProUGUI textMeshProUGUI23 = default;
			ShortVideoItem shortVideoItem19 = default;
			TextMeshProUGUI textMeshProUGUI21 = default;
			ShortVideoItem shortVideoItem18 = default;
			TextMeshProUGUI textMeshProUGUI24 = default;
			ShortVideoItem shortVideoItem20 = default;
			int num13 = default;
			TextMeshProUGUI textMeshProUGUI15 = default;
			ShortVideoItem shortVideoItem13 = default;
			int num9 = default;
			TextMeshProUGUI textMeshProUGUI9 = default;
			ShortVideoItem shortVideoItem8 = default;
			int num6 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			ShortVideoItem shortVideoItem2 = default;
			int num3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			ShortVideoItem shortVideoItem = default;
			int num2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI28;
				ShortVideoItem shortVideoItem22;
				int num15;
				TextMeshProUGUI textMeshProUGUI14;
				ShortVideoItem shortVideoItem12;
				int num8;
				TextMeshProUGUI textMeshProUGUI10;
				ShortVideoItem shortVideoItem9;
				int num7;
				TextMeshProUGUI textMeshProUGUI7;
				ShortVideoItem shortVideoItem6;
				int num5;
				TextMeshProUGUI textMeshProUGUI30;
				ShortVideoItem shortVideoItem24;
				int num17;
				TextMeshProUGUI textMeshProUGUI29;
				ShortVideoItem shortVideoItem23;
				int num16;
				TextMeshProUGUI textMeshProUGUI20;
				ShortVideoItem shortVideoItem17;
				int num12;
				TextMeshProUGUI textMeshProUGUI3;
				ShortVideoItem shortVideoItem3;
				int num4;
				switch (num)
				{
				case 19:
				{
					((TMP_Text)(textMeshProUGUI27)).text = (string)(((ShortVideoItem)(shortVideoItem21)).GetNumString((num14)));
					TextMeshProUGUI textMeshProUGUI32 = ((ShortVideoItemBase)(this)).u_ComTxt2TextMeshProUGUI;
					if (!_coined)
					{
						shortVideoItem4 = this;
						textMeshProUGUI4 = textMeshProUGUI32;
						num = 5;
					}
					else
					{
						shortVideoItem4 = this;
						textMeshProUGUI4 = textMeshProUGUI32;
						num = 14;
					}
					break;
				}
				case 13:
					textMeshProUGUI28 = textMeshProUGUI13;
					shortVideoItem22 = shortVideoItem11;
					num15 = _data.LikeCount + ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0526;
				default:
				{
					TextMeshProUGUI textMeshProUGUI26 = ((ShortVideoItemBase)(this)).u_ComFansNumTextMeshProUGUI;
					if (!((ShortVideoItem)(this)).Subscribe)
					{
						shortVideoItem7 = this;
						textMeshProUGUI8 = textMeshProUGUI26;
						num = 23;
					}
					else
					{
						shortVideoItem7 = this;
						textMeshProUGUI8 = textMeshProUGUI26;
						num = 15;
					}
					break;
				}
				case 10:
					textMeshProUGUI14 = textMeshProUGUI6;
					shortVideoItem12 = shortVideoItem5;
					num8 = _data.CollectCount + (1);
					goto IL_0640;
				case 7:
					((TMP_Text)(textMeshProUGUI19)).text = (string)(ZString.Concat((string)(((ShortVideoItem)(shortVideoItem16)).GetNumString((num11))), (string)(TxtConst[ExprUtility.Multiply((-1691519837), (0))])));
					return;
				case 8:
					textMeshProUGUI10 = textMeshProUGUI11;
					shortVideoItem9 = shortVideoItem10;
					num7 = ExprUtility.Add((_data.LikeCount), (1));
					goto IL_05e2;
				case 9:
					textMeshProUGUI14 = textMeshProUGUI6;
					shortVideoItem12 = shortVideoItem5;
					num8 = _data.CollectCount;
					goto IL_0640;
				case 15:
					textMeshProUGUI7 = textMeshProUGUI8;
					shortVideoItem6 = shortVideoItem7;
					num5 = _data.FansNum + (1);
					goto IL_04f8;
				case 16:
				{
					TextMeshProUGUI textMeshProUGUI31 = ((ShortVideoItemBase)(this)).u_ComTxt1TextMeshProUGUI;
					if (!_liked)
					{
						shortVideoItem10 = this;
						textMeshProUGUI11 = textMeshProUGUI31;
						num = 24;
					}
					else
					{
						shortVideoItem10 = this;
						textMeshProUGUI11 = textMeshProUGUI31;
						num = 8;
					}
					break;
				}
				case 23:
					textMeshProUGUI7 = textMeshProUGUI8;
					shortVideoItem6 = shortVideoItem7;
					num5 = _data.FansNum;
					goto IL_04f8;
				case 2:
					((TMP_Text)(textMeshProUGUI18)).text = (string)(((ShortVideoItem)(shortVideoItem15)).GetNumString((num10)));
					return;
				case 21:
					textMeshProUGUI28 = textMeshProUGUI13;
					shortVideoItem22 = shortVideoItem11;
					num15 = _data.LikeCount;
					goto IL_0526;
				case 25:
					textMeshProUGUI30 = textMeshProUGUI17;
					shortVideoItem24 = shortVideoItem14;
					num17 = _data.CollectCount + (1);
					goto IL_0584;
				case 18:
					textMeshProUGUI29 = textMeshProUGUI23;
					shortVideoItem23 = shortVideoItem19;
					num16 = ExprUtility.Add((_data.FansNum), (1));
					goto IL_05b3;
				case 3:
					textMeshProUGUI30 = textMeshProUGUI17;
					shortVideoItem24 = shortVideoItem14;
					num17 = _data.CollectCount;
					goto IL_0584;
				case 12:
					textMeshProUGUI29 = textMeshProUGUI23;
					shortVideoItem23 = shortVideoItem19;
					num16 = _data.FansNum;
					goto IL_05b3;
				case 17:
					textMeshProUGUI20 = textMeshProUGUI21;
					shortVideoItem17 = shortVideoItem18;
					num12 = _data.CoinCount;
					goto IL_0611;
				case 0:
				{
					TextMeshProUGUI textMeshProUGUI25 = ((ShortVideoItemBase)(this)).u_ComTxt2TextMeshProUGUI;
					if (!_coined)
					{
						shortVideoItem18 = this;
						textMeshProUGUI21 = textMeshProUGUI25;
						num = 17;
					}
					else
					{
						shortVideoItem18 = this;
						textMeshProUGUI21 = textMeshProUGUI25;
						num = 20;
					}
					break;
				}
				case 1:
					((TMP_Text)(textMeshProUGUI24)).text = (string)(((ShortVideoItem)(shortVideoItem20)).GetNumString((num13)));
					return;
				case 4:
				{
					TextMeshProUGUI textMeshProUGUI22 = ((ShortVideoItemBase)(this)).u_ComFansNumTextMeshProUGUI;
					if (!((ShortVideoItem)(this)).Subscribe)
					{
						shortVideoItem19 = this;
						textMeshProUGUI23 = textMeshProUGUI22;
						num = 12;
					}
					else
					{
						shortVideoItem19 = this;
						textMeshProUGUI23 = textMeshProUGUI22;
						num = 18;
					}
					break;
				}
				case 20:
					textMeshProUGUI20 = textMeshProUGUI21;
					shortVideoItem17 = shortVideoItem18;
					num12 = ExprUtility.Add((_data.CoinCount), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0611;
				case 26:
				{
					((TMP_Text)(textMeshProUGUI15)).text = (string)(((ShortVideoItem)(shortVideoItem13)).GetNumString((num9)));
					TextMeshProUGUI textMeshProUGUI16 = ((ShortVideoItemBase)(this)).u_ComTxt3TextMeshProUGUI;
					if (!_collected)
					{
						shortVideoItem14 = this;
						textMeshProUGUI17 = textMeshProUGUI16;
						num = 3;
					}
					else
					{
						shortVideoItem14 = this;
						textMeshProUGUI17 = textMeshProUGUI16;
						num = 25;
					}
					break;
				}
				case 5:
					textMeshProUGUI3 = textMeshProUGUI4;
					shortVideoItem3 = shortVideoItem4;
					num4 = _data.CoinCount;
					goto IL_0555;
				case 6:
				{
					((TMP_Text)(textMeshProUGUI9)).text = (string)(ZString.Concat((string)(((ShortVideoItem)(shortVideoItem8)).GetNumString((num6))), (string)(TxtConst[0])));
					((TMP_Text)(((ShortVideoItemBase)(this)).u_ComPlayNumTextMeshProUGUI)).text = (string)(ZString.Concat((string)(((ShortVideoItem)(this)).GetNumString((_data.ViewCount))), (string)(TxtConst[ExprUtility.Xor((-2097817526), (-2097817525))])));
					TextMeshProUGUI textMeshProUGUI12 = ((ShortVideoItemBase)(this)).u_ComTxt1TextMeshProUGUI;
					if (!_liked)
					{
						shortVideoItem11 = this;
						textMeshProUGUI13 = textMeshProUGUI12;
						num = 21;
					}
					else
					{
						shortVideoItem11 = this;
						textMeshProUGUI13 = textMeshProUGUI12;
						num = 13;
					}
					break;
				}
				case 24:
					textMeshProUGUI10 = textMeshProUGUI11;
					shortVideoItem9 = shortVideoItem10;
					num7 = _data.LikeCount;
					goto IL_05e2;
				case 22:
				{
					TextMeshProUGUI textMeshProUGUI5 = ((ShortVideoItemBase)(this)).u_ComTxt3TextMeshProUGUI;
					if (!_collected)
					{
						shortVideoItem5 = this;
						textMeshProUGUI6 = textMeshProUGUI5;
						num = 9;
					}
					else
					{
						shortVideoItem5 = this;
						textMeshProUGUI6 = textMeshProUGUI5;
						num = 10;
					}
					break;
				}
				case 14:
					textMeshProUGUI3 = textMeshProUGUI4;
					shortVideoItem3 = shortVideoItem4;
					num4 = ExprUtility.Add((_data.CoinCount), (1));
					goto IL_0555;
				case 27:
					((TMP_Text)(textMeshProUGUI2)).text = (string)(((ShortVideoItem)(shortVideoItem2)).GetNumString((num3)));
					return;
				case 11:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(((ShortVideoItem)(shortVideoItem)).GetNumString((num2)));
						return;
					}
					IL_04f8:
					num6 = num5;
					shortVideoItem8 = shortVideoItem6;
					textMeshProUGUI9 = textMeshProUGUI7;
					num = 6;
					break;
					IL_0555:
					num9 = num4;
					shortVideoItem13 = shortVideoItem3;
					textMeshProUGUI15 = textMeshProUGUI3;
					num = 26;
					break;
					IL_05e2:
					num10 = num7;
					shortVideoItem15 = shortVideoItem9;
					textMeshProUGUI18 = textMeshProUGUI10;
					num = 2;
					break;
					IL_0640:
					num2 = num8;
					shortVideoItem = shortVideoItem12;
					textMeshProUGUI = textMeshProUGUI14;
					num = 11;
					break;
					IL_0526:
					num14 = num15;
					shortVideoItem21 = shortVideoItem22;
					textMeshProUGUI27 = textMeshProUGUI28;
					num = 19;
					break;
					IL_0611:
					num3 = num12;
					shortVideoItem2 = shortVideoItem17;
					textMeshProUGUI2 = textMeshProUGUI20;
					num = 27;
					break;
					IL_05b3:
					num11 = num16;
					shortVideoItem16 = shortVideoItem23;
					textMeshProUGUI19 = textMeshProUGUI29;
					num = 7;
					break;
					IL_0584:
					num13 = num17;
					shortVideoItem20 = shortVideoItem24;
					textMeshProUGUI24 = textMeshProUGUI30;
					num = 1;
					break;
				}
			}
		}

		public void SetAlpha(float alpha)
		{
			((CanvasGroup)(((ShortVideoItemBase)(this)).u_ComShortVideoItemCanvasGroup)).alpha = (alpha);
		}

		private string GetNumString(int num)
		{
			int num2 = 0;
			while (true)
			{
				switch (num2)
				{
				case 2:
					return num.ToString();
				case 1:
					return ZString.Concat((string)(ZString.Format((string)("{0:F1}"), ((float)num / -606114301))), (string)("万"));
				}
				num2 = ((num < 10000) ? 2 : 1);
			}
		}

		[AsyncStateMachine(typeof(<StartGuide>d__44))]
		public unsafe ETTask StartGuide()
		{
			<StartGuide>d__44 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnPrepareCompleted()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ShortVideoItem)(this)).PlayVideo();
					return;
				}
				((ShortVideoItem)(this)).AspectVideo();
				if (_isSelect)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<DelayStart3Combo>d__46))]
		private unsafe ETTask DelayStart3Combo()
		{
			<DelayStart3Combo>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public unsafe void ShowMsg(string msg, float lastTime = 1f)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_needGuide)
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_msgGuid));
					goto IL_007d;
				case 0:
					if (_msgGuid != 0)
					{
						num = 4;
						continue;
					}
					goto IL_007d;
				case 3:
					{
						_msgGuid = ExprUtility.Multiply((-1691519837), (0));
						((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref _msgGuid, (ExprUtility.Add((lastTime), (-875652431))), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(ShowGuideMsg)), (((byte)(0))) != 0);
						return;
					}
					IL_007d:
					num = 3;
					continue;
				}
				((DanmakuPanel)(_palDanMaku)).ShowMsg((string)(msg), (lastTime), (0), (ExprUtility.Multiply((-1691519837), (0))));
				if (lastTime >= 1913848805)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void ShowGuideMsg(double residueTime, double elapseTime, double totalTime)
		{
						goto __obf_state_242_default;
			__obf_state_242_2:
				((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_msgGuid));
				goto IL_001a;
			__obf_state_242_default:
				if (_msgGuid != 0)
				{
					goto __obf_state_242_2;
				}
				goto IL_001a;
			__obf_state_242_0:
				{
					_msgGuid = 0;
					((ShortVideoItem)(this)).ShowMsg((string)(Lang.GetText((ExprUtility.Multiply((487555119), (-994195436))), (((byte)(0))) != 0)), (943836882));
					return;
				}
			IL_001a:
				goto __obf_state_242_0;


		}

		public void RePlayVideo()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ShortVideoCriMovieAgent)(criManaMovieAgent)).RePlay();
					return;
				}
				if ((UnityEngine.Object)(criManaMovieAgent) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void PlayVideo()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(criManaMovieAgent) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((ShortVideoCriMovieAgent)(criManaMovieAgent)).Play();
					return;
				}
				num = 0;
			}
		}

		public void ResumeVideo()
		{
						goto __obf_state_243_default;
			__obf_state_243_default:
				if ((UnityEngine.Object)(criManaMovieAgent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_243_2;
				}
				goto IL_001a;
			__obf_state_243_2:
				((ShortVideoCriMovieAgent)(criManaMovieAgent)).Resume();
				goto IL_001a;
			__obf_state_243_0:
				{
					_palDanMaku.PauseScroll = (byte)(0) != 0;
					return;
				}
			IL_001a:
				goto __obf_state_243_0;


		}

		public void Rewind()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(criManaMovieAgent) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((ShortVideoCriMovieAgent)(criManaMovieAgent)).Rewind();
					return;
				}
				num = 0;
			}
		}

		public void PauseVideo(bool clearWwise = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_palDanMaku.PauseScroll = (byte)(1) != 0;
					if ((UnityEngine.Object)(criManaMovieAgent) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((ShortVideoCriMovieAgent)(criManaMovieAgent)).Pause();
					return;
				}
				num = 0;
			}
		}

		public void StopVideo()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(criManaMovieAgent) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((ShortVideoCriMovieAgent)(criManaMovieAgent)).Stop();
					return;
				}
				num = 0;
			}
		}

		static ShortVideoItem()
		{
			string[] array = new string[2];
			array[ExprUtility.Multiply((-1691519837), (0))] = "粉丝";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "播放";
			TxtConst = array;
		}
	}
}
