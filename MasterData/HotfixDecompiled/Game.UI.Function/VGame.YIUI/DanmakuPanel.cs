namespace VGame.YIUI
{
	public class DanmakuPanel : MonoBehaviour
	{
		public class BulletCommentData
		{
			public string Content;

			public float ShootTime;

			public object ExternalData;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__61 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DanmakuPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DanmakuPanel danmakuPanel = <>4__this;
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
							((DanmakuPanel)(danmakuPanel)).SetTopBulletOffset((0));
							((DanmakuPanel)(danmakuPanel)).ShowBottom((((byte)(0))) != 0, (((byte)(0))) != 0);
							((DanmakuPanel)(danmakuPanel))._OnOpen((((byte)(1))) != 0);
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 2:
							eTTask = (ETTask)<>u__1;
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
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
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
		private struct <OnOpen>d__62 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DanmakuPanel <>4__this;

			public int bulletID;

			public int offsety;

			public bool bshowBottom;

			public bool bshowGift;

			public bool startDanmaku;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DanmakuPanel danmakuPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							danmakuPanel._bulletID = bulletID;
							((DanmakuPanel)(danmakuPanel)).SetTopBulletOffset((offsety));
							((DanmakuPanel)(danmakuPanel)).ShowBottom(((bshowBottom ? ((byte)1) : ((byte)0))) != 0, ((bshowGift ? ((byte)1) : ((byte)0))) != 0);
							((DanmakuPanel)(danmakuPanel))._OnOpen(((startDanmaku ? ((byte)1) : ((byte)0))) != 0);
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0050;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0050:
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
		private struct <SendBullet>d__89 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string content;

			public DanmakuPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DanmakuPanel danmakuPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 1);
					ETTask<string> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask<string>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ba;
						default:
							eTTask = ((ETTask<string>)(TextUtils.SensitiveWordFilter((string)(content), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask<string>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00ba;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
						{
							string text = ((ETTask<string>)(eTTask)).GetResult();
							content = text;
							if (!string.IsNullOrEmpty(content))
							{
								num2 = 3;
								continue;
							}
							break;
						}
						case 3:
							{
								BulletCommentData bulletCommentData = ((VGame.Core.Pool.ObjectPool<DanmakuPanel.BulletCommentData>)(BulletDataPool)).Get();
								bulletCommentData.Content = content;
								danmakuPanel._specialComment.Enqueue(bulletCommentData);
								break;
							}
							IL_00ba:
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

		private static readonly string DanmakuRes = "VGameUI/Common/Danmaku/Danmaku.prefab";

		private const int MsgMarginH = 52;

		private const int MsgMarginV = 31;

		private const int TickMaxTime = 600;

		public UIStateBinder u_ComStateBinder;

		public RectTransform u_ComTopRectTransform;

		public RectTransform u_ComBulletCommentRectTransform;

		public RectTransform u_ComMsgBoxRectTransform;

		public CanvasGroup u_ComTopCanvasGroup;

		public TextMeshProUGUI u_ComMsgTextTextMeshProUGUI;

		public TMP_InputField u_ComInputFieldTMP_InputField;

		public Button u_ComDanmakuButton;

		public UIStateBinder u_ComDanmakuStateBinder;

		public Button u_ComSendButton;

		public Button u_ComGiftButton;

		public System.Action EvtOnBulletOn;

		public System.Action EvtOnSend;

		public System.Action EvtOnGift;

		public Func<GameObject> CreateItemFunc;

		public Action<GameObject> BindItemAction;

		public Action<GameObject> ReleaseItemAction;

		public Func<IDanmakuItem, bool> CanAddAfterItemFunc;

		public Action<IDanmakuItem, object> BindDataAction;

		private bool useExternalItem;

		public static int BulletSpeed = 7;

		private const float ExternalBulletSpeed = 300f;

		public static int BulletInterval = 60;

		public static int BulletLineInterval = 36;

		public static int MaxLine = 3;

		public static float FillBulletTimeInterval = 1908845755;

		public static float _deltaTime = -406687305;

		private int _bulletID;

		private int _updateGuid;

		private int _disposePoolGuid;

		private int _normalCommentFinishTimes;

		private readonly Queue<BulletCommentData> _fixedNormalComment = new Queue<BulletCommentData>();

		private readonly Queue<BulletCommentData> _fixedFillComment = new Queue<BulletCommentData>();

		private readonly Queue<BulletCommentData> _specialComment = new Queue<BulletCommentData>();

		[PoolManualRelease("由 DanmakuPanel 统一 Get/Release 维护")]
		public static VGame.Core.Pool.ObjectPool<BulletCommentData> BulletDataPool;

		private readonly Dictionary<int, Danmaku> _lastText = new Dictionary<int, Danmaku>
		{
			{
				0,
				null
			},
			{
				1,
				null
			},
			{
				2,
				null
			}
		};

		private readonly Dictionary<int, IDanmakuItem> _lastExternal = new Dictionary<int, IDanmakuItem>
		{
			{
				0,
				null
			},
			{
				1,
				null
			},
			{
				2,
				null
			}
		};

		private readonly HashSet<Danmaku> _allTexts = new HashSet<Danmaku>();

		private readonly HashSet<Danmaku> _removeCache = new HashSet<Danmaku>();

		private readonly HashSet<IDanmakuItem> _allExternal = new HashSet<IDanmakuItem>();

		private readonly HashSet<IDanmakuItem> _removeExternal = new HashSet<IDanmakuItem>();

		private readonly List<string> loopTexts = new List<string>();

		private readonly List<object> loopExternalData = new List<object>();

		[PoolManualRelease("由 DanmakuPanel 统一 Get/Release 维护")]
		private UnityEngine.Pool.ObjectPool<GameObject> _textPool;

		private double _lastAddBulletComment;

		private bool _bulletOn = (byte)(1) != 0;

		private int _msgGuid;

		public bool PauseScroll;

		public bool BulletOn
		{
			get
			{
				return _bulletOn;
			}
			set
			{
				int num = 1;
				UIStateBinder uIStateBinder3 = default;
				UIStateBinder uIStateBinder = default;
				int num2 = default;
				bool flag = default;
				while (true)
				{
					UIStateBinder uIStateBinder2;
					int num3;
					switch (num)
					{
					case 2:
						uIStateBinder2 = uIStateBinder3;
						num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_009a;
					case 0:
						uIStateBinder2 = uIStateBinder3;
						num3 = 0;
						goto IL_009a;
					case 3:
						{
							((UIStateBinder)(uIStateBinder)).ApplyState((num2));
							((DanmakuPanel)(this)).OnBulletOn(((flag ? ((byte)1) : ((byte)0))) != 0);
							return;
						}
						IL_009a:
						num2 = num3;
						uIStateBinder = uIStateBinder2;
						num = 3;
						continue;
					}
					flag = ((_bulletOn == value) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					_bulletOn = value;
					UIStateBinder uIStateBinder4 = u_ComDanmakuStateBinder;
					if (!_bulletOn)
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

		public static void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(DanmakuRes);
		}

		public void SetPool(UnityEngine.Pool.ObjectPool<GameObject> pool)
		{
			_textPool = pool;
		}

		public void Awake()
		{
			int num;
			if (BulletDataPool == null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				_textPool = new UnityEngine.Pool.ObjectPool<GameObject>(OnCreateFunc, OnGet, OnRelease, OnDestroy1, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, 1, 100);
				((GameObject)(((UnityEngine.Component)(u_ComMsgBoxRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				((UnityEngine.Events.UnityEvent)(((Button)(u_ComDanmakuButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventBulletOnAction)));
				((UnityEngine.Events.UnityEvent)(((Button)(u_ComSendButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventSendAction)));
				((UnityEngine.Events.UnityEvent)(((Button)(u_ComGiftButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventGiftAction)));
				return;
			}
			BulletDataPool = new VGame.Core.Pool.ObjectPool<BulletCommentData>(OnGetBulletCommentData, OnReleaseBulletCommentData);
			goto IL_0018;
		}

		public void OnDisable()
		{
			((DanmakuPanel)(this)).StartScroll((((byte)(0))) != 0);
		}

		public void OnDestroy()
		{
			((DanmakuPanel)(this)).StartScroll((((byte)(0))) != 0);
			((DanmakuPanel)(this)).DelayDisposePool((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((UnityEngine.Pool.ObjectPool<GameObject>)(_textPool)).Dispose();
			((UnityEngine.Events.UnityEvent)(((Button)(u_ComDanmakuButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnEventBulletOnAction)));
			((UnityEngine.Events.UnityEvent)(((Button)(u_ComSendButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnEventSendAction)));
			((UnityEngine.Events.UnityEvent)(((Button)(u_ComGiftButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnEventGiftAction)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__61))]
		public unsafe ETTask<bool> OnOpen()
		{
			<OnOpen>d__61 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__62))]
		public unsafe ETTask<bool> OnOpen(int bulletID, bool bshowBottom, bool bshowGift, int offsety, bool startDanmaku = true)
		{
			<OnOpen>d__62 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.bulletID = bulletID;
			obj.bshowBottom = bshowBottom;
			obj.bshowGift = bshowGift;
			obj.offsety = offsety;
			obj.startDanmaku = startDanmaku;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void _OnOpen(bool startDanmaku = true)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_SendBulletComment>)(new Action<Evt_SendBulletComment>(OnSendBulletEvt)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_ShowBulletMsg>)(new Action<Evt_ShowBulletMsg>(OnShowMsgEvt)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(u_ComTopRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((DanmakuPanel)(this)).StartScroll((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					_normalCommentFinishTimes = 0;
					((DanmakuPanel)(this)).ClearData();
					((DanmakuPanel)(this)).LoadFixedComment((0), (1913848805));
					if (startDanmaku)
					{
						break;
					}
					return;
				}
				case 1:
					((DanmakuPanel)(this)).StartScroll((((byte)(1))) != 0);
					return;
				}
				num = 1;
			}
		}

		public void OnClose()
		{
			EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_SendBulletComment>)(new Action<Evt_SendBulletComment>(OnSendBulletEvt)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_ShowBulletMsg>)(new Action<Evt_ShowBulletMsg>(OnShowMsgEvt)));
			((DanmakuPanel)(this)).StartScroll((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((DanmakuPanel)(this)).ClearData();
			((DanmakuPanel)(this)).HideMsg();
			((GameObject)(((UnityEngine.Component)(u_ComTopRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((DanmakuPanel)(this)).DelayDisposePool((((byte)(1))) != 0);
		}

		public static void OnGetBulletCommentData(BulletCommentData data)
		{
		}

		public static void OnReleaseBulletCommentData(BulletCommentData data)
		{
			data.Content = "";
			data.ShootTime = 1913848805;
			data.ExternalData = null;
		}

		public void OnEventBulletOnAction()
		{
			int num = 2;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					action();
					return;
				}
				((DanmakuPanel)(this)).BulletOn = ((((((DanmakuPanel)(this)).BulletOn ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
				System.Action evtOnBulletOn = EvtOnBulletOn;
				if (evtOnBulletOn == null)
				{
					action = evtOnBulletOn;
					num = 1;
				}
				else
				{
					action = evtOnBulletOn;
					num = 0;
				}
			}
		}

		public void OnEventSendAction()
		{
			int num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 2;
					continue;
				case 1:
					action();
					goto case 3;
				case 2:
					((TMP_InputField)(u_ComInputFieldTMP_InputField)).text = (string)("");
					return;
				}
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_SendBulletComment
				{
					Content = ((TMP_InputField)(u_ComInputFieldTMP_InputField)).text
				}));
				System.Action evtOnSend = EvtOnSend;
				if (evtOnSend == null)
				{
					action = evtOnSend;
					num = 3;
				}
				else
				{
					action = evtOnSend;
					num = 1;
				}
			}
		}

		public void OnEventGiftAction()
		{
			int num = 1;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action();
					return;
				}
				System.Action evtOnGift = EvtOnGift;
				if (evtOnGift == null)
				{
					action = evtOnGift;
					num = 2;
				}
				else
				{
					action = evtOnGift;
					num = 0;
				}
			}
		}

		private GameObject OnCreateFunc()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return CreateItemFunc();
				case 2:
					return ((YIUILoader)(YIUILoader.Instance)).InstantiateGameObject((string)(DanmakuRes));
				}
				num = ((!useExternalItem) ? 2 : 0);
			}
		}

		private void OnGet(GameObject obj)
		{
			int num = 2;
			Danmaku danmaku = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					danmaku = ((GameObject)(obj)).GetComponent<Danmaku>();
					if ((UnityEngine.Object)(((Transform)(danmaku.palTsf)).parent) != (UnityEngine.Object)(u_ComTopRectTransform))
					{
						num = 3;
						break;
					}
					return;
				case 1:
					BindItemAction(obj);
					return;
				case 3:
					((Transform)(danmaku.palTsf)).SetParent((Transform)(u_ComTopRectTransform), (((byte)(0))) != 0);
					return;
				default:
					num = (useExternalItem ? 1 : 0);
					break;
				}
			}
		}

		private void OnRelease(GameObject obj)
		{
			int num = 3;
			Action<GameObject> action = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (useExternalItem)
					{
						num = 2;
						break;
					}
					return;
				case 0:
					return;
				case 1:
					action(obj);
					return;
				case 2:
				{
					Action<GameObject> releaseItemAction = ReleaseItemAction;
					if (releaseItemAction == null)
					{
						action = releaseItemAction;
						num = 0;
					}
					else
					{
						action = releaseItemAction;
						num = 1;
					}
					break;
				}
				}
			}
		}

		private void OnDestroy1(GameObject obj)
		{
			((UnityEngine.Object)(obj)).SafeDestroySelf();
		}

		private void ClearData()
		{
			((DanmakuPanel)(this))._clearQueue((Queue<DanmakuPanel.BulletCommentData>)(_fixedNormalComment));
			((DanmakuPanel)(this))._clearQueue((Queue<DanmakuPanel.BulletCommentData>)(_fixedFillComment));
			((DanmakuPanel)(this))._clearQueue((Queue<DanmakuPanel.BulletCommentData>)(_specialComment));
			loopTexts.Clear();
			loopExternalData.Clear();
			_lastAddBulletComment = 1124146265;
		}

		private void _clearQueue(Queue<BulletCommentData> queue)
		{
			while (true)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						num = ((queue.Count <= 0) ? 1 : 2);
						continue;
					case 1:
						queue.Clear();
						return;
					}
					break;
				}
				BulletCommentData bulletCommentData = queue.Dequeue();
				((VGame.Core.Pool.ObjectPool<DanmakuPanel.BulletCommentData>)(BulletDataPool)).Release((DanmakuPanel.BulletCommentData)(bulletCommentData));
			}
		}

		public unsafe void ClearScreen()
		{
			float x = default;
			while (true)
			{
				switch (num)
				{
				default:
					x = ((RectTransform)(((UnityEngine.Component)(YIUIFramework.Singleton<PanelMgr>.Inst.UICanvas)).GetComponent<RectTransform>())).sizeDelta.x;
					((RectTransform)(u_ComTopRectTransform)).sizeDelta;
					if (useExternalItem)
					{
						goto IL_0018;
					}
					num = 2;
					break;
				case 0:
				{
					HashSet<IDanmakuItem>.Enumerator enumerator = _allExternal.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0121:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (((HashSet<IDanmakuItem>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0086;
								}
								IDanmakuItem danmakuItem = ((HashSet<IDanmakuItem>.Enumerator*)((nint)(&enumerator)))->Current;
								Vector2 vector = ((RectTransform)(((IDanmakuItem)(danmakuItem)).MoveRect)).anchoredPosition;
								vector.x = 0f - x;
								((RectTransform)(((IDanmakuItem)(danmakuItem)).MoveRect)).anchoredPosition = (vector);
								((UnityEngine.Pool.ObjectPool<GameObject>)(_textPool)).Release((GameObject)(((UnityEngine.Component)(((IDanmakuItem)(danmakuItem)).MoveRect)).gameObject));
								goto IL_0121;
								continue;
								end_IL_0086:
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
					num = 1;
					break;
				}
				}
				break;
				IL_0018:
				num = 0;
			}
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num3 < MaxLine)
					{
						num = 3;
						break;
					}
					return;
				default:
					((HashSet<IDanmakuItem>)(_allExternal)).Clear();
					num3 = 0;
					goto IL_01e0;
				case 3:
					_lastExternal[num3] = null;
					num3 += 1;
					goto IL_01e0;
				case 2:
					{
						HashSet<Danmaku>.Enumerator enumerator2 = _allTexts.GetEnumerator();
						try
						{
							while (true)
							{
								IL_028c:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!((HashSet<Danmaku>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
										{
											goto end_IL_0202;
										}
										num = 1;
										continue;
									}
									Danmaku danmaku = ((HashSet<Danmaku>.Enumerator*)((nint)(&enumerator2)))->Current;
									Vector2 vector2 = ((RectTransform)(danmaku.palTsf)).anchoredPosition;
									vector2.x = 0f - x;
									((RectTransform)(danmaku.palTsf)).anchoredPosition = (vector2);
									((UnityEngine.Pool.ObjectPool<GameObject>)(_textPool)).Release((GameObject)(((UnityEngine.Component)(danmaku)).gameObject));
									goto IL_028c;
									continue;
									end_IL_0202:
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
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 0;
												goto __obf_state_4_1;
						__obf_state_4_default:
							((HashSet<Danmaku>)(_allTexts)).Clear();
							num2 = 0;
							goto IL_02e4;
						__obf_state_4_2:
							_lastText[num2] = null;
							num2 += 1;
							goto IL_02e4;
						__obf_state_4_1:
							{
								if (num2 >= MaxLine)
								{
									return;
								}
								goto __obf_state_4_2;
							}
						IL_02e4:
							goto __obf_state_4_1;


					}
					IL_01e0:
					num = 0;
					break;
				}
			}
		}

		public void LoadFixedComment(int _case = 0, float elapseTime = 0f)
		{
			int num = 0;
			CDanmaku cDanmaku = default;
			BulletCommentData bulletCommentData = default;
			cfg.Danmaku.Item current = default;
			while (true)
			{
				switch (num)
				{
				default:
					cDanmaku = ((TbDanmaku)(((Tables)(CfgManager.tables)).TbDanmaku)).GetOrDefault((_bulletID));
					if (cDanmaku == null)
					{
						return;
					}
					break;
				case 1:
				{
					List<cfg.Danmaku.Item>.Enumerator enumerator = ((CDanmaku)(cDanmaku)).Items.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 4:
									_fixedFillComment.Enqueue(bulletCommentData);
									break;
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 2;
									continue;
								default:
									current = enumerator.Current;
									bulletCommentData = ((VGame.Core.Pool.ObjectPool<DanmakuPanel.BulletCommentData>)(BulletDataPool)).Get();
									bulletCommentData.Content = ((cfg.Danmaku.Item)(current)).Text;
									num = ((((cfg.Danmaku.Item)(current)).Type != (EType)(1)) ? 3 : 1);
									continue;
								case 3:
									if (((cfg.Danmaku.Item)(current)).Type == EType.FILLING && _case == 0)
									{
										num = 4;
										continue;
									}
									break;
								case 1:
									bulletCommentData.ShootTime = ExprUtility.Add((ExprUtility.Divide((((cfg.Danmaku.Item)(current)).Time), (474423589))), (elapseTime));
									_fixedNormalComment.Enqueue(bulletCommentData);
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
				num = 1;
			}
		}

		public void SetLoopTexts(List<string> texts, List<object> externalData)
		{
			if (BulletDataPool == null)
			{
				return;
			}
			int num2 = default;
			string text = default;
			object item = default;
						goto __obf_state_5_default;
			__obf_state_5_10:
				if (num2 < externalData.Count)
				{
					goto __obf_state_5_2;
				}
				goto IL_004e;
			__obf_state_5_1:
				useExternalItem = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				((DanmakuPanel)(this)).StartScroll((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((DanmakuPanel)(this)).ClearScreen();
				((DanmakuPanel)(this)).ClearData();
				if (texts != null)
				{
					goto __obf_state_5_11;
				}
				goto IL_012a;
			__obf_state_5_3:
				if (num2 >= texts.Count)
				{
					goto IL_012a;
				}
				goto __obf_state_5_8;
			__obf_state_5_9:
				loopTexts.Add(text);
				loopExternalData.Add(item);
				goto IL_01c3;
			__obf_state_5_8:
				text = texts[num2];
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_5_0;
				}
				goto IL_01c3;
			__obf_state_5_6:
				((DanmakuPanel)(this)).EnqueueLoopTexts();
				if (_fixedNormalComment.Count != 0)
				{
					goto __obf_state_5_5;
				}
				return;
			__obf_state_5_11:
				num2 = 0;
				goto IL_00d7;
			__obf_state_5_7:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_00d7;
			__obf_state_5_2:
				item = externalData[num2];
				goto IL_004e;
			__obf_state_5_0:
				item = null;
				if (externalData != null)
				{
					goto __obf_state_5_10;
				}
				goto IL_004e;
			__obf_state_5_default:
				if (_textPool == null)
				{
					return;
				}
				goto __obf_state_5_1;
			__obf_state_5_5:
				{
					((DanmakuPanel)(this)).StartScroll((((byte)(1))) != 0);
					return;
				}
			IL_00d7:
				goto __obf_state_5_3;
			IL_004e:
				goto __obf_state_5_9;
			IL_012a:
				goto __obf_state_5_6;
			IL_01c3:
				goto __obf_state_5_7;


		}

		private void EnqueueLoopTexts()
		{
			int num2 = default;
			BulletCommentData bulletCommentData = default;
						goto __obf_state_6_default;
			__obf_state_6_3:
				if (num2 >= loopTexts.Count)
				{
					return;
				}
				goto __obf_state_6_0;
			__obf_state_6_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0070;
			__obf_state_6_4:
				bulletCommentData.ExternalData = loopExternalData[num2];
				goto IL_0068;
			__obf_state_6_2:
				_fixedNormalComment.Enqueue(bulletCommentData);
				num2 += 1;
				goto IL_0070;
			__obf_state_6_0:
				{
					bulletCommentData = ((VGame.Core.Pool.ObjectPool<DanmakuPanel.BulletCommentData>)(BulletDataPool)).Get();
					bulletCommentData.Content = loopTexts[num2];
					bulletCommentData.ShootTime = 1913848805;
					if (num2 < loopExternalData.Count)
					{
						goto __obf_state_6_4;
					}
					goto IL_0068;
				}
			IL_0068:
				goto __obf_state_6_2;
			IL_0070:
				goto __obf_state_6_3;


		}

		private void EnqueueNextExternalLoopIfFinished()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_fixedNormalComment.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 3;
					break;
				case 5:
					num2 = 0;
					goto IL_002e;
				case 2:
					_lastExternal[num2] = null;
					num2 += 1;
					goto IL_002e;
				case 3:
					if (((HashSet<IDanmakuItem>)(_allExternal)).Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						break;
					}
					return;
				case 0:
					num = ((num2 >= MaxLine) ? 1 : 2);
					break;
				case 1:
					{
						((DanmakuPanel)(this)).EnqueueLoopTexts();
						return;
					}
					IL_002e:
					num = 0;
					break;
				}
			}
		}

		public void AppendText(string content, object externalData)
		{
			if (BulletDataPool == null)
			{
				return;
			}
						goto __obf_state_7_default;
			__obf_state_7_0:
				if (string.IsNullOrEmpty(content))
				{
					return;
				}
				goto __obf_state_7_3;
			__obf_state_7_2:
				((DanmakuPanel)(this)).StartScroll((((byte)(1))) != 0);
				return;
			__obf_state_7_default:
				if (_textPool != null)
				{
					goto __obf_state_7_0;
				}
				return;
			__obf_state_7_3:
				{
					BulletCommentData bulletCommentData = ((VGame.Core.Pool.ObjectPool<DanmakuPanel.BulletCommentData>)(BulletDataPool)).Get();
					bulletCommentData.Content = content;
					bulletCommentData.ShootTime = 1913848805;
					bulletCommentData.ExternalData = externalData;
					_fixedNormalComment.Enqueue(bulletCommentData);
					loopTexts.Add(content);
					loopExternalData.Add(externalData);
					if (_updateGuid == 0)
					{
						goto __obf_state_7_2;
					}
					return;
				}


		}

		public unsafe void StartScroll(bool b)
		{
			int num;
			if (b)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_006d;
			IL_006d:
			num = 0;
			goto IL_000b;
			IL_000b:
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					double num3 = num2;
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref _updateGuid, (1068053989), (num3), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(OnUpdate)), (((byte)(0))) != 0, (((byte)(1))) != 0);
					return;
				}
				case 1:
					PauseScroll = (byte)(0) != 0;
					((DanmakuPanel)(this)).DelayDisposePool((((byte)(0))) != 0);
					num2 = (useExternalItem ? 1913848805 : _deltaTime);
					num = 2;
					continue;
				case 0:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_updateGuid));
					_updateGuid = ExprUtility.Multiply((-1691519837), (0));
					return;
				}
				if (_updateGuid != 0)
				{
					break;
				}
				num = 1;
			}
			goto IL_006d;
		}

		private unsafe void OnUpdate(double residueTime, double elapseTime, double totalTime)
		{
			int num = 2;
			Rect rect;
			IDanmakuItem danmakuItem = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((DanmakuPanel)(this)).TryAddBullet((elapseTime));
					if (useExternalItem)
					{
						num = 1;
						continue;
					}
					num = 0;
					break;
				case 1:
					if (((HashSet<IDanmakuItem>)(_allExternal)).Count == 0)
					{
						return;
					}
					num = 0;
					continue;
				default:
					if (PauseScroll)
					{
						return;
					}
					num = 3;
					continue;
				case 0:
				{
					rect = ((RectTransform)(u_ComTopRectTransform)).rect;
					float num2 = ((Rect*)((nint)(&rect)))->width;
					HashSet<IDanmakuItem>.Enumerator enumerator = _allExternal.GetEnumerator();
					try
					{
						while (true)
						{
							IL_016e:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (((HashSet<IDanmakuItem>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_00b3;
								default:
								{
									danmakuItem = ((HashSet<IDanmakuItem>.Enumerator*)((nint)(&enumerator)))->Current;
									Vector2 vector = ((RectTransform)(((IDanmakuItem)(danmakuItem)).MoveRect)).anchoredPosition;
									vector.x -= -946001045 * Time.unscaledDeltaTime;
									((RectTransform)(((IDanmakuItem)(danmakuItem)).MoveRect)).anchoredPosition = (vector);
									if (((RectTransform)(((IDanmakuItem)(danmakuItem)).MoveRect)).anchoredPosition.x <= 0f - num2)
									{
										num = 2;
										continue;
									}
									break;
								}
								case 2:
									((HashSet<IDanmakuItem>)(_removeExternal)).Add((IDanmakuItem)(danmakuItem));
									break;
								}
								goto IL_016e;
								continue;
								end_IL_00b3:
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
					enumerator = _removeExternal.GetEnumerator();
					try
					{
						while (true)
						{
							IL_020a:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!((HashSet<IDanmakuItem>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										goto end_IL_01e7;
									}
									num = 0;
									continue;
								}
								IDanmakuItem danmakuItem2 = ((HashSet<IDanmakuItem>.Enumerator*)((nint)(&enumerator)))->Current;
								((HashSet<IDanmakuItem>)(_allExternal)).Remove((IDanmakuItem)(danmakuItem2));
								((UnityEngine.Pool.ObjectPool<GameObject>)(_textPool)).Release((GameObject)(((UnityEngine.Component)(((IDanmakuItem)(danmakuItem2)).MoveRect)).gameObject));
								goto IL_020a;
								continue;
								end_IL_01e7:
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
					num = 2;
					break;
				}
				}
				break;
			}
			Danmaku danmaku = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((HashSet<Danmaku>)(_allTexts)).Count == 0)
					{
						return;
					}
					break;
				default:
					((HashSet<IDanmakuItem>)(_removeExternal)).Clear();
					return;
				case 1:
				{
					rect = ((RectTransform)(u_ComTopRectTransform)).rect;
					float num3 = ((Rect*)((nint)(&rect)))->width;
					HashSet<Danmaku>.Enumerator enumerator2 = _allTexts.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0351:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
									((HashSet<Danmaku>)(_removeCache)).Add((Danmaku)(danmaku));
									break;
								default:
								{
									danmaku = ((HashSet<Danmaku>.Enumerator*)((nint)(&enumerator2)))->Current;
									Vector2 vector2 = ((RectTransform)(danmaku.palTsf)).anchoredPosition;
									vector2.x -= BulletSpeed;
									((RectTransform)(danmaku.palTsf)).anchoredPosition = (vector2);
									if (((RectTransform)(danmaku.palTsf)).anchoredPosition.x <= ExprUtility.Negate((num3)))
									{
										num = 1;
										continue;
									}
									break;
								}
								case 2:
									if (((HashSet<Danmaku>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0327;
								}
								goto IL_0351;
								continue;
								end_IL_0327:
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
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					}
					enumerator2 = _removeCache.GetEnumerator();
					try
					{
						while (true)
						{
							IL_04bd:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (((HashSet<Danmaku>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0452;
								}
								Danmaku danmaku2 = ((HashSet<Danmaku>.Enumerator*)((nint)(&enumerator2)))->Current;
								((HashSet<Danmaku>)(_allTexts)).Remove((Danmaku)(danmaku2));
								((UnityEngine.Pool.ObjectPool<GameObject>)(_textPool)).Release((GameObject)(((UnityEngine.Component)(danmaku2)).gameObject));
								goto IL_04bd;
								continue;
								end_IL_0452:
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
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					}
					((HashSet<Danmaku>)(_removeCache)).Clear();
					return;
				}
				}
				num = 1;
			}
		}

		private unsafe void DelayDisposePool(bool b)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref _disposePoolGuid, (-652000555), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(OnDisposePool)), (((byte)(0))) != 0);
					return;
				}
				((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_disposePoolGuid));
				_disposePoolGuid = 0;
				if (b)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnDisposePool(double residueTime, double elapseTime, double totalTime)
		{
			((UnityEngine.Pool.ObjectPool<GameObject>)(_textPool)).Dispose();
			_disposePoolGuid = 0;
		}

		public void AddSpecialComment(string content)
		{
			BulletCommentData bulletCommentData = ((VGame.Core.Pool.ObjectPool<DanmakuPanel.BulletCommentData>)(BulletDataPool)).Get();
			bulletCommentData.Content = content;
			_specialComment.Enqueue(bulletCommentData);
		}

		private unsafe void TryAddBullet(double elapseTime)
		{
			int num = 17;
			bool flag = default;
			RectTransform rectTransform = default;
			IDanmakuItem danmakuItem = default;
			IDanmakuItem danmakuItem2 = default;
			int num3 = default;
			BulletCommentData bulletCommentData = default;
			int num2 = default;
			UIBindCDETable uIBindCDETable = default;
			while (true)
			{
				bool flag2;
				switch (num)
				{
				case 10:
					((DanmakuPanel)(this)).EnqueueNextExternalLoopIfFinished();
					goto IL_074a;
				case 4:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_03fa;
				case 32:
					rectTransform = ((IDanmakuItem)(danmakuItem)).MoveRect;
					((RectTransform)(rectTransform)).anchorMin = (new Vector2(1908845755, 1908845755));
					((RectTransform)(rectTransform)).anchorMax = (new Vector2(1908845755, 1908845755));
					((RectTransform)(rectTransform)).pivot = (new Vector2(1908845755, 1908845755));
					if (!(danmakuItem is IDanmakuManualLayoutItem))
					{
						num = 2;
						break;
					}
					goto IL_06d6;
				case 20:
					if (elapseTime - _lastAddBulletComment >= (double)FillBulletTimeInterval)
					{
						num = 21;
						break;
					}
					goto IL_015e;
				case 0:
					danmakuItem2 = _lastExternal[num3];
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num = ((CanAddAfterItemFunc != null) ? 37 : 19);
					break;
				case 38:
					num = (useExternalItem ? 23 : 35);
					break;
				case 34:
					((VGame.Core.Pool.ObjectPool<DanmakuPanel.BulletCommentData>)(BulletDataPool)).Release((DanmakuPanel.BulletCommentData)(bulletCommentData));
					goto IL_074a;
				case 22:
					bulletCommentData = _fixedNormalComment.Dequeue();
					goto IL_015e;
				case 18:
				{
					Rect rect = ((RectTransform)(rectTransform)).rect;
					float x = ((Rect*)((nint)(&rect)))->width;
					rect = ((RectTransform)(rectTransform)).rect;
					float num4 = ((Rect*)((nint)(&rect)))->height;
					((RectTransform)(rectTransform)).anchoredPosition = (new Vector2(x, ExprUtility.Negate(((float)BulletLineInterval + num4)) * (float)num3));
					((HashSet<IDanmakuItem>)(_allExternal)).Add((IDanmakuItem)(danmakuItem));
					_lastExternal[num3] = danmakuItem;
					goto IL_04fb;
				}
				case 42:
					flag = (byte)(0) != 0;
					num3 = 0;
					goto IL_08b0;
				case 1:
					((DanmakuPanel)(this)).LoadFixedComment((1), ((float)elapseTime));
					_normalCommentFinishTimes += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_074a;
				case 36:
					flag = (byte)(1) != 0;
					goto IL_03fa;
				case 14:
					if (_fixedFillComment.Count <= 0)
					{
						num = 25;
						break;
					}
					goto IL_0396;
				case 25:
					if (_specialComment.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					goto IL_0396;
				case 5:
					if (bulletCommentData.ExternalData != null)
					{
						num = 8;
						break;
					}
					goto IL_068e;
				case 39:
					if (_fixedNormalComment.Count == 0)
					{
						num = 1;
						break;
					}
					goto IL_074a;
				case 28:
					if (elapseTime >= (double)_specialComment.Peek().ShootTime)
					{
						num = 43;
						break;
					}
					goto IL_04ef;
				case 13:
					flag = (byte)(1) != 0;
					goto IL_03fa;
				case 26:
					bulletCommentData = null;
					num2 = 0;
					if (_specialComment.Count > 0)
					{
						num = 28;
						break;
					}
					goto IL_04ef;
				case 23:
					uIBindCDETable = ((GameObject)(((UnityEngine.Pool.ObjectPool<GameObject>)(_textPool)).Get())).GetComponent<UIBindCDETable>();
					if ((UnityEngine.Object)(uIBindCDETable) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_04fb;
				case 15:
					if (_fixedFillComment.Count > 0)
					{
						num = 20;
						break;
					}
					goto IL_015e;
				case 8:
					BindDataAction(danmakuItem, bulletCommentData.ExternalData);
					goto IL_07d8;
				case 37:
					flag2 = CanAddAfterItemFunc(danmakuItem2);
					goto IL_0812;
				case 33:
					num = ((_lastExternal[num3] == null) ? 13 : 0);
					break;
				case 30:
					if (num3 < MaxLine)
					{
						num = 29;
						break;
					}
					goto IL_03fa;
				case 9:
					danmakuItem = uIBindCDETable.UIBase as IDanmakuItem;
					if (danmakuItem != null)
					{
						num = 27;
						break;
					}
					goto IL_04fb;
				case 35:
				{
					Danmaku danmaku = ((GameObject)(((UnityEngine.Pool.ObjectPool<GameObject>)(_textPool)).Get())).GetComponent<Danmaku>();
					((HashSet<Danmaku>)(_allTexts)).Add((Danmaku)(danmaku));
					((DanmakuPanel)(this)).InitTMP((Danmaku)(danmaku), (num3), (DanmakuPanel.BulletCommentData)(bulletCommentData), (num2));
					_lastText[num3] = danmaku;
					goto IL_04fb;
				}
				case 27:
					if (BindDataAction != null)
					{
						num = 5;
						break;
					}
					goto IL_068e;
				case 19:
					flag2 = ((!(((RectTransform)(((IDanmakuItem)(danmakuItem2)).MoveRect)).anchoredPosition.x + (float)BulletInterval <= 1913848805)) ? 1 : 0) == 0;
					goto IL_0812;
				case 21:
				{
					bulletCommentData = _fixedFillComment.Dequeue();
					_lastAddBulletComment = elapseTime;
					BulletCommentData bulletCommentData2 = ((VGame.Core.Pool.ObjectPool<DanmakuPanel.BulletCommentData>)(BulletDataPool)).Get();
					bulletCommentData2.Content = bulletCommentData.Content;
					_fixedFillComment.Enqueue(bulletCommentData2);
					goto IL_015e;
				}
				case 40:
					if (_fixedNormalComment.Count > 0)
					{
						num = 6;
						break;
					}
					goto IL_04e3;
				case 6:
					if (elapseTime >= (double)_fixedNormalComment.Peek().ShootTime)
					{
						num = 22;
						break;
					}
					goto IL_04e3;
				case 16:
					if (_fixedNormalComment.Count <= 0)
					{
						num = 14;
						break;
					}
					goto IL_0396;
				default:
					num = ((!useExternalItem) ? 12 : 10);
					break;
				case 24:
					((IDanmakuItem)(danmakuItem)).SetText((string)(bulletCommentData.Content));
					goto IL_07d8;
				case 3:
					if (((RectTransform)(_lastText[num3].palTsf)).anchoredPosition.x + (float)BulletInterval <= 1913848805)
					{
						num = 36;
						break;
					}
					goto IL_08bc;
				case 29:
					num = ((!useExternalItem) ? 7 : 33);
					break;
				case 2:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(rectTransform));
					goto IL_06d6;
				case 31:
					flag = (byte)(1) != 0;
					goto IL_03fa;
				case 44:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_08b0;
				case 41:
					if (((DanmakuPanel)(this)).BulletOn)
					{
						num = 38;
						break;
					}
					goto IL_074a;
				case 7:
					num = (((object)_lastText[num3] == null) ? 31 : 3);
					break;
				case 11:
					if (_normalCommentFinishTimes > 0)
					{
						num = 15;
						break;
					}
					goto IL_015e;
				case 12:
					if (_normalCommentFinishTimes < (1))
					{
						num = 39;
						break;
					}
					goto IL_074a;
				case 43:
					{
						bulletCommentData = _specialComment.Dequeue();
						num2 = 1;
						goto IL_015e;
					}
					IL_03fa:
					if (flag)
					{
						num = 26;
						break;
					}
					return;
					IL_015e:
					if (bulletCommentData != null)
					{
						num = 41;
						break;
					}
					return;
					IL_068e:
					num = 24;
					break;
					IL_074a:
					num = 16;
					break;
					IL_0396:
					num = 42;
					break;
					IL_08b0:
					num = 30;
					break;
					IL_04e3:
					num = 11;
					break;
					IL_04fb:
					num = 34;
					break;
					IL_0812:
					if (flag2)
					{
						num = 4;
						break;
					}
					goto IL_08bc;
					IL_08bc:
					num = 44;
					break;
					IL_07d8:
					num = 32;
					break;
					IL_06d6:
					num = 18;
					break;
					IL_04ef:
					num = 40;
					break;
				}
			}
		}

		private void InitTMP(Danmaku s, int line, BulletCommentData d, int style = 0)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					TextMeshProUGUI text = s.text;
					((TMP_Text)(text)).text = (string)(d.Content);
					((TMP_Text)(text)).ForceMeshUpdate((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					Vector2 vector = ((TMP_Text)(text)).GetRenderedValues();
					((RectTransform)(s.palTsf)).sizeDelta = (vector);
					((RectTransform)(s.palTsf)).anchoredPosition = (new Vector2(vector.x, (0f - ((float)BulletLineInterval + vector.y)) * (float)line));
					((RectTransform)(s.textTsf)).sizeDelta = (vector);
					((RectTransform)(s.textTsf)).anchoredPosition = (Vector2.zero);
					if (((GameObject)(((UnityEngine.Component)(s.imgTsf)).gameObject)).activeSelf != (style == (1)))
					{
						break;
					}
					return;
				}
				case 1:
					((GameObject)(((UnityEngine.Component)(s.imgTsf)).gameObject)).SetActive((((style == (1)) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<SendBullet>d__89))]
		private unsafe ETTask SendBullet(string content)
		{
			<SendBullet>d__89 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.content = content;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnSendBulletEvt(Evt_SendBulletComment evt)
		{
			((ETTask)(((DanmakuPanel)(this)).SendBullet((string)(evt.Content)))).Coroutine();
		}

		private void OnShowMsgEvt(Evt_ShowBulletMsg evt)
		{
			((DanmakuPanel)(this)).ShowMsg((string)(evt.Content), (-2146324607), (0), (0));
		}

		public void SetTopBulletOffset(int offsety)
		{
			((RectTransform)(u_ComTopRectTransform)).anchoredPosition = (new Vector2(1913848805, offsety));
		}

		public void ShowBottom(bool bshow, bool bshowGift = false)
		{
			((GameObject)(((UnityEngine.Component)(u_ComBulletCommentRectTransform)).gameObject)).SetActive(((bshow ? ((byte)1) : ((byte)0))) != 0);
			((DanmakuPanel)(this)).SetCanGift(((bshowGift ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetCanGift(bool b)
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
					goto IL_005f;
				case 2:
					uIStateBinder2 = uIStateBinder3;
					num3 = 0;
					goto IL_005f;
				case 3:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						return;
					}
					IL_005f:
					num2 = num3;
					uIStateBinder = uIStateBinder2;
					num = 3;
					continue;
				}
				UIStateBinder uIStateBinder4 = u_ComStateBinder;
				if (!b)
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

		private void OnBulletOn(bool changed)
		{
			if (!changed)
			{
				return;
			}
			int num = 4;
			CanvasGroup canvasGroup2 = default;
			CanvasGroup canvasGroup3 = default;
			int num3 = default;
			while (true)
			{
				CanvasGroup canvasGroup;
				int num2;
				switch (num)
				{
				case 0:
					((DanmakuPanel)(this)).ClearScreen();
					return;
				case 2:
					canvasGroup = canvasGroup2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b8;
				case 1:
					((CanvasGroup)(canvasGroup3)).alpha = (num3);
					if (((DanmakuPanel)(this)).BulletOn)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					{
						canvasGroup = canvasGroup2;
						num2 = 1;
						goto IL_00b8;
					}
					IL_00b8:
					num3 = num2;
					canvasGroup3 = canvasGroup;
					num = 1;
					continue;
				}
				CanvasGroup canvasGroup4 = u_ComTopCanvasGroup;
				if (!((DanmakuPanel)(this)).BulletOn)
				{
					canvasGroup2 = canvasGroup4;
					num = 2;
				}
				else
				{
					canvasGroup2 = canvasGroup4;
					num = 3;
				}
			}
		}

		public unsafe void ShowMsg(string msg, float lastTime = 5f, int offsetx = 0, int offsety = 0)
		{
						goto __obf_state_8_default;
			__obf_state_8_3:
				((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref _msgGuid, (lastTime), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(HideMsg)), (((byte)(0))) != 0);
				return;
			__obf_state_8_2:
				{
					((GameObject)(((UnityEngine.Component)(u_ComMsgBoxRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((RectTransform)(u_ComMsgBoxRectTransform)).anchoredPosition = (new Vector2(offsetx, offsety));
					((TMP_Text)(u_ComMsgTextTextMeshProUGUI)).text = (string)(msg);
					((TMP_Text)(u_ComMsgTextTextMeshProUGUI)).ForceMeshUpdate((((byte)(0))) != 0, (((byte)(0))) != 0);
					Vector2 vector = ((TMP_Text)(u_ComMsgTextTextMeshProUGUI)).GetRenderedValues();
					float x = ExprUtility.Add((vector.x), (523304115));
					float y = vector.y + 1261911199;
					((RectTransform)(u_ComMsgBoxRectTransform)).sizeDelta = (new Vector2(x, y));
					if (lastTime >= 1913848805)
					{
						goto __obf_state_8_3;
					}
					return;
				}
			__obf_state_8_default:
				if (_msgGuid != 0)
				{
					goto __obf_state_8_1;
				}
				goto IL_0153;
			__obf_state_8_1:
				{
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_msgGuid));
					goto IL_0153;
				}
			IL_0153:
				goto __obf_state_8_2;


		}

		public void HideMsg(double residueTime, double elapseTime, double totalTime)
		{
			((DanmakuPanel)(this)).HideMsg();
		}

		public void HideMsg()
		{
						goto __obf_state_9_default;
			__obf_state_9_2:
				((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_msgGuid));
				goto IL_0037;
			__obf_state_9_default:
				if (_msgGuid != 0)
				{
					goto __obf_state_9_2;
				}
				goto IL_0037;
			__obf_state_9_1:
				{
					_msgGuid = 0;
					((GameObject)(((UnityEngine.Component)(u_ComMsgBoxRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
			IL_0037:
				goto __obf_state_9_1;


		}
	}
}
