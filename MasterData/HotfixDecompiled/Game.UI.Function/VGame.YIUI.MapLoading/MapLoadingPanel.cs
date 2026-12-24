namespace VGame.YIUI.MapLoading
{
	[PanelEvent]
	public sealed class MapLoadingPanel : MapLoadingPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MapLoadingPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MapLoadingPanel mapLoadingPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d3;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d3;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								((MapLoadingPanel)(mapLoadingPanel)).InitUI();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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

		protected override void Initialize()
		{
			int num = 1;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				default:
					transform = ((Transform)(((GameObject)(YIUIFramework.Singleton<PanelMgr>.Inst.UIRoot)).transform)).Find((string)("MapLoadingPanel"));
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject));
					transform = null;
					return;
				}
				num = 0;
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_LoadingProgress>)(new Action<Evt_LoadingProgress>(OnLoadingProgress)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_LoadingTipText>)(new Action<Evt_LoadingTipText>(OnLoadingTipText)), (((byte)(0))) != 0);
			((MapLoadingPanel)(this)).SetProgress((1913848805));
		}

		private void OnLoadingProgress(Evt_LoadingProgress loadingProgress)
		{
			((MapLoadingPanel)(this)).SetProgress((Mathf.Clamp01((loadingProgress.Percent))));
		}

		private void SetProgress(float progress)
		{
						goto __obf_state_548_default;
			__obf_state_548_4:
				((TMP_Text)(((MapLoadingPanelBase)(this)).u_ComTxtProgressTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}%"), (Mathf.RoundToInt((progress * -1148162845)))));
				return;
			__obf_state_548_default:
				if ((UnityEngine.Object)(((MapLoadingPanelBase)(this)).u_ComW_SliderSlider) != (UnityEngine.Object)(null))
				{
					goto __obf_state_548_2;
				}
				goto IL_0115;
			__obf_state_548_3:
				((UnityEngine.UI.Slider)(((MapLoadingPanelBase)(this)).u_ComW_SliderSlider)).value = (progress);
				goto IL_0115;
			__obf_state_548_1:
				((GameObject)(((UnityEngine.Component)(((UnityEngine.UI.Slider)(((MapLoadingPanelBase)(this)).u_ComW_SliderSlider)).fillRect)).gameObject)).SetActive((((progress > 1913848805) ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0070;
			__obf_state_548_2:
				if ((UnityEngine.Object)(((UnityEngine.UI.Slider)(((MapLoadingPanelBase)(this)).u_ComW_SliderSlider)).fillRect) != (UnityEngine.Object)(null))
				{
					goto __obf_state_548_1;
				}
				goto IL_0070;
			__obf_state_548_5:
				{
					if ((UnityEngine.Object)(((MapLoadingPanelBase)(this)).u_ComTxtProgressTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						goto __obf_state_548_4;
					}
					return;
				}
			IL_0115:
				goto __obf_state_548_5;
			IL_0070:
				goto __obf_state_548_3;


		}

		private void OnLoadingTipText(Evt_LoadingTipText tipText)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((MapLoadingPanelBase)(this)).u_ComTipTextTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((TMP_Text)(((MapLoadingPanelBase)(this)).u_ComTipTextTextMeshProUGUI)).text = (string)(tipText.TipText);
					return;
				}
				num = 0;
			}
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_LoadingProgress>)(new Action<Evt_LoadingProgress>(OnLoadingProgress)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_LoadingTipText>)(new Action<Evt_LoadingTipText>(OnLoadingTipText)));
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__8))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void InitUI()
		{
			int num = 6;
			VersionManager versionManager2 = default;
			VersionManager versionManager = default;
			object obj3 = default;
			object value = default;
			while (true)
			{
				object obj2;
				object obj;
				switch (num)
				{
				case 0:
					obj2 = ((VersionManager)(versionManager2)).ResVersion;
					goto IL_0116;
				case 5:
					obj = ((VersionManager)(versionManager)).ResVersion;
					goto IL_013d;
				case 3:
					obj = null;
					goto IL_013d;
				default:
					if ((UnityEngine.Object)(((MapLoadingPanelBase)(this)).u_ComTxtGameVerTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					return;
				case 7:
				{
					string text = (string)obj3;
					string text2 = VersionManager.AppVersion;
					((TMP_Text)(((MapLoadingPanelBase)(this)).u_ComTxtGameVerTextMeshProUGUI)).text = (string)(ZString.Format((string)("当前程序版本:{0}\n当前资源版本:{1}"), (string)(text2), (string)(text)));
					return;
				}
				case 8:
				{
					VersionManager instance2 = VersionManager.Instance;
					if (instance2 == null)
					{
						versionManager2 = instance2;
						num = 1;
					}
					else
					{
						versionManager2 = instance2;
						num = 0;
					}
					break;
				}
				case 1:
					obj2 = null;
					goto IL_0116;
				case 2:
				{
					VersionManager instance = VersionManager.Instance;
					if (instance == null)
					{
						versionManager = instance;
						num = 3;
					}
					else
					{
						versionManager = instance;
						num = 5;
					}
					break;
				}
				case 4:
					{
						if (string.IsNullOrEmpty((string)value))
						{
							obj = "0.0.0.0";
							goto IL_013d;
						}
						num = 2;
						break;
					}
					IL_0116:
					value = obj2;
					num = 4;
					break;
					IL_013d:
					obj3 = obj;
					num = 7;
					break;
				}
			}
		}

		protected override void OnEventOpenNoticeAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<AnnouncementLoginPanel>((EWindowOpenOption)(0)))).Coroutine();
		}
	}
}
