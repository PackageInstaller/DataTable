namespace VGame.YIUI.PauseGameCover
{
	[PanelEvent]
	public sealed class PauseGameCoverPanel : PauseGameCoverPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PauseGameCoverPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PauseGameCoverPanel pauseGameCoverPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 4 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							((PauseGameCoverPanel)(pauseGameCoverPanel)).ResetLocalDebugPauseState();
							goto IL_006e;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0103;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0103;
						case 2:
							((ETTask)(eTTask)).GetResult();
							if (BattleToolBoxLocalDebugSession.IsActive)
							{
								num2 = 3;
								continue;
							}
							goto IL_006e;
						case 5:
							{
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_006e:
							num2 = 5;
							continue;
							IL_0103:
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

		private bool bPause;

		private float oldTimeScale = 1908845755;

		private int pauseClickTime;

		protected override void Initialize()
		{
			MouseTrack mouseTrack = default;
						goto __obf_state_464_default;
			__obf_state_464_0:
				((UnityEventBase)(mouseTrack.OnClickZ)).RemoveAllListeners();
				((UnityEventBase)(mouseTrack.OnClickX)).RemoveAllListeners();
				((UnityEventBase)(mouseTrack.OnClickN)).RemoveAllListeners();
				((UnityEventBase)(mouseTrack.OnClick)).RemoveAllListeners();
				((UnityEngine.Events.UnityEvent)(mouseTrack.OnClickZ)).AddListener((UnityAction)(new UnityAction(PauseGameZ)));
				((UnityEngine.Events.UnityEvent)(mouseTrack.OnClickX)).AddListener((UnityAction)(new UnityAction(PauseGameX)));
				((UnityEngine.Events.UnityEvent)(mouseTrack.OnClickN)).AddListener((UnityAction)(new UnityAction(OnClickN)));
				((UnityEngine.Events.UnityEvent)(mouseTrack.OnClick)).AddListener((UnityAction)(new UnityAction(OnClick)));
				return;
			__obf_state_464_default:
				((Graphic)(((PauseGameCoverPanelBase)(this)).u_ComCoverImage)).raycastTarget = (((byte)(0))) != 0;
				YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
				mouseTrack = ((GameObject)(GameObject.Find((string)("mouse")))).GetComponent<MouseTrack>();
				if ((UnityEngine.Object)(mouseTrack) != (UnityEngine.Object)(null))
				{
					goto __obf_state_464_0;
				}
				return;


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
		}

		private void Update()
		{
						goto __obf_state_465_default;
			__obf_state_465_3:
				((PauseGameCoverPanel)(this)).OnClickN();
				return;
			__obf_state_465_10:
				((PauseGameCoverPanel)(this)).ResumeGame();
				goto IL_006c;
			__obf_state_465_7:
				if (bPause)
				{
					goto __obf_state_465_10;
				}
				goto IL_006c;
			__obf_state_465_5:
				((PauseGameCoverPanel)(this)).PauseGameZ();
				goto IL_0064;
			__obf_state_465_default:
				if (Input.GetMouseButtonDown((0)))
				{
					goto __obf_state_465_7;
				}
				goto IL_006c;
			__obf_state_465_1:
				if (Input.GetKeyDown((KeyCode)(120)))
				{
					goto __obf_state_465_4;
				}
				goto IL_0131;
			__obf_state_465_0:
				((PauseGameCoverPanel)(this)).PauseGameX();
				goto IL_0131;
			__obf_state_465_8:
				if (Input.GetKeyDown((KeyCode)(122)))
				{
					goto __obf_state_465_2;
				}
				goto IL_0064;
			__obf_state_465_9:
				if (Input.GetKeyDown((KeyCode)(110)))
				{
					goto __obf_state_465_3;
				}
				return;
			__obf_state_465_2:
				if (!bPause)
				{
					goto __obf_state_465_5;
				}
				goto IL_0064;
			__obf_state_465_4:
				{
					if (!bPause)
					{
						goto __obf_state_465_0;
					}
					goto IL_0131;
				}
			IL_0064:
				goto __obf_state_465_1;
			IL_0131:
				goto __obf_state_465_9;
			IL_006c:
				goto __obf_state_465_8;


		}

		public void PauseGameZ()
		{
			((PauseGameCoverPanel)(this)).PauseGame((1));
		}

		public void PauseGameX()
		{
			((PauseGameCoverPanel)(this)).PauseGame((2));
		}

		public void OnClick()
		{
			((PauseGameCoverPanel)(this)).ResumeGame();
		}

		public void OnClickN()
		{
			int num = 0;
			Scene scene2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					scene2 = ((Scene)(((ClientSceneManagerComponent)(ClientSceneManagerComponent.Instance)).Get((1)))).CurrentScene();
					if (scene2 == null)
					{
						return;
					}
					break;
				case 1:
				{
					Scene scene = scene2;
					TraceRt.ViewEnter((274636606));
					ETTask eTTask = BattleAPI.EnterPreBattle((Scene)(scene));
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
					return;
				}
				}
				num = 1;
			}
		}

		private void PauseGame(int time)
		{
			((Graphic)(((PauseGameCoverPanelBase)(this)).u_ComCoverImage)).raycastTarget = (((byte)(1))) != 0;
			pauseClickTime = time;
			bPause = (byte)(1) != 0;
			oldTimeScale = Time.timeScale;
			Time.timeScale = (1913848805);
		}

		private void ResumeGame()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Graphic)(((PauseGameCoverPanelBase)(this)).u_ComCoverImage)).raycastTarget = (((byte)(0))) != 0;
					bPause = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					Time.timeScale = (oldTimeScale);
					return;
				}
				pauseClickTime = ExprUtility.Subtract((pauseClickTime), (1));
				if (pauseClickTime <= ExprUtility.Multiply((-1691519837), (0)))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__15))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ResetLocalDebugPauseState()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((Graphic)(((PauseGameCoverPanelBase)(this)).u_ComCoverImage)).raycastTarget = (((byte)(0))) != 0;
					pauseClickTime = 0;
					if (bPause)
					{
						break;
					}
					return;
				case 0:
					bPause = (byte)(0) != 0;
					Time.timeScale = (oldTimeScale);
					return;
				}
				num = 0;
			}
		}
	}
}
