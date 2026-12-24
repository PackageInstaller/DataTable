namespace VGame.YIUI.EnterInstance
{
	[PanelEvent]
	public sealed class EnterInstancePanel : EnterInstancePanelBase, IYIUIBack
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public EnterInstancePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EnterInstancePanel enterInstancePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 4 : 5);
					ETTask eTTask = default;
					EnterInstancePanel enterInstancePanel3 = default;
					EnterInstancePanel enterInstancePanel2 = default;
					int num3 = default;
					while (true)
					{
						EnterInstancePanel enterInstancePanel4;
						int num4;
						switch (num2)
						{
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0090;
						case 6:
							enterInstancePanel4 = enterInstancePanel3;
							num4 = 0;
							goto IL_015a;
						case 0:
							enterInstancePanel4 = enterInstancePanel3;
							num4 = 1;
							goto IL_015a;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0090;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							((ETTask)(eTTask)).GetResult();
							if (!EnterInstancePanel.IsGrandSlamUnlocked())
							{
								enterInstancePanel3 = enterInstancePanel;
								num2 = 0;
							}
							else
							{
								enterInstancePanel3 = enterInstancePanel;
								num2 = 6;
							}
							continue;
						case 2:
							{
								((EnterInstancePanelBase)(enterInstancePanel2)).ApplyStateGloryState((EnterInstancePanelBase.EGloryState)(num3));
								flag = (byte)(1) != 0;
								break;
							}
							IL_015a:
							num3 = num4;
							enterInstancePanel2 = enterInstancePanel4;
							num2 = 2;
							continue;
							IL_0090:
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

		private const string SfxEnter = "Play_ui_system_virtualleague_enter";

		private bool _backFromPanel;

		private static int GrandSlamScriptID => ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).GrandSlamScriptID;

		public void DoBackAdd(PanelInfo info)
		{
			_backFromPanel = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public void DoBackClose(PanelInfo info)
		{
		}

		public void DoBackHome(PanelInfo info)
		{
		}

		protected override void Initialize()
		{
			((Panel_Back)(((EnterInstancePanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(OnClickBack)));
			((Panel_Back)(((EnterInstancePanelBase)(this)).u_UIPanel_Back)).SetClickHome((System.Action)(new System.Action(OnClickHome)));
			((EnterInstancePanelBase)(this)).u_ComBtn_MainstoryUIButton.btnAudioId = 30013;
			((EnterInstancePanelBase)(this)).u_ComBtn_GloryUIButton.btnAudioId = 30013;
			((TMP_Text)(((EnterInstancePanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(Lang.GetText((300792), (((byte)(0))) != 0));
			((TMP_Text)(((EnterInstancePanelBase)(this)).u_ComTxt_TipTextMeshProUGUI)).text = (string)(Lang.GetText((300793), (((byte)(0))) != 0));
			((TMP_Text)(((EnterInstancePanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI_1)).text = (string)(Lang.GetText((ExprUtility.Add((1493128564), (-1492827769))), (((byte)(0))) != 0));
			((TMP_Text)(((EnterInstancePanelBase)(this)).u_ComTxt_TipTextMeshProUGUI_1)).text = (string)(Lang.GetText((0x47C7381F ^ 1204006627), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 0;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					UIAnimationAdapter uIAnimationAdapter2 = ((EnterInstancePanelBase)(this)).u_ComEnterInstancePanelUIAnimationAdapter;
					if ((object)uIAnimationAdapter2 == null)
					{
						uIAnimationAdapter = uIAnimationAdapter2;
						num = 2;
					}
					else
					{
						uIAnimationAdapter = uIAnimationAdapter2;
						num = 3;
					}
					break;
				}
				default:
					if (_backFromPanel)
					{
						num = 4;
						break;
					}
					goto case 2;
				case 3:
					((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(2), (0)))).Coroutine();
					goto case 2;
				case 2:
					num = 1;
					break;
				case 1:
					_backFromPanel = (byte)(0) != 0;
					return;
				}
			}
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(37));
			((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(0), (string)("Play_ui_system_virtualleague_enter"), ((ulong)(0)), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
		}

		protected override void OnCloseTweenStart()
		{
			((BasePanel)(this)).OnCloseTweenStart();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).LeaveSystem((ESystemType)(37));
		}

		protected override void OnEventClickMainstoryAction()
		{
			((EnterInstancePanel)(this)).OpenSelectInstance();
		}

		protected override void OnEventClickGloryAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = (EnterInstancePanel.IsGrandSlamUnlocked() ? 2 : 1);
					break;
				case 1:
				{
					string text = Lang.GetText((((CSystemUnlockConf)(((TbSystemUnlockConf)(((Tables)(CfgManager.tables)).TbSystemUnlockConf)).GetOrDefault((ESystemType)(0x663CB294 ^ 1715253903)))).LockTextID), (((byte)(0))) != 0);
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((269636782));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 2:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_ShowUIPanel<int> evt_ShowUIPanel = new Evt_ShowUIPanel<int>
					{
						PanelName = "SelectInstancePanel",
						p1 = EnterInstancePanel.GrandSlamScriptID
					};
					TraceRt.ViewEnter((121865132));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowUIPanel));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}

		private static bool IsGrandSlamUnlocked()
		{
			int num = 0;
			int num3 = default;
			ICultivationScriptDetailData cultivationScriptDetailData = default;
			int num2 = default;
			while (true)
			{
				bool flag;
				switch (num)
				{
				case 3:
					flag = (EnterInstancePanel.IsGrandSlamScript((num3)) ? 1 : 0) == 0;
					goto IL_0086;
				case 1:
					flag = ((ICultivationScriptDetailData)(cultivationScriptDetailData)).ScriptStatus == (EnumCultivateScriptStatus)(0);
					goto IL_0086;
				case 2:
					{
						return num2 == 0;
					}
					IL_0086:
					num2 = (flag ? 1 : 0);
					num = 2;
					continue;
				}
				num3 = EnterInstancePanel.GrandSlamScriptID;
				cultivationScriptDetailData = EnterInstancePanel.ResolveScriptDetail((num3));
				num = ((cultivationScriptDetailData != null) ? 1 : 3);
			}
		}

		private static ICultivationScriptDetailData ResolveScriptDetail(int scriptID)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (scriptID <= 0)
					{
						return null;
					}
					break;
				case 0:
					return ((ScenarioComponent)(((Entity)(YIUIComponent.ClientScene)).ScenarioComp())).GetScriptDetail((scriptID));
				}
				num = 0;
			}
		}

		private static bool IsGrandSlamScript(int scriptID)
		{
			int num = 3;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type == (cfg.Cultivation.EScriptType)2;
				default:
					num = ((scriptID <= 0) ? 2 : 4);
					break;
				case 2:
					return (byte)(0) != 0;
				case 4:
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptID));
					num = ((cCultivationScript == null) ? 1 : 0);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private void OpenSelectInstance()
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
			{
				PanelName = "SelectInstancePanel"
			};
			TraceRt.ViewEnter((ExprUtility.Xor((87597633), (394474543))));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowUIPanel));
			TraceRt.ViewExit();
		}

		private void OnClickBack()
		{
			((ScenarioComponent)(((Entity)(YIUIComponent.ClientScene)).ScenarioComp())).SetStartupScript((ExprUtility.Multiply((-1691519837), (0))));
			Scene clientScene = YIUIComponent.ClientScene;
			TraceRt.ViewEnter((75371754));
			ETTask eTTask = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene), (string)(""));
			TraceRt.ViewExit();
			((ETTask)(eTTask)).Coroutine();
		}

		private void OnClickHome()
		{
			Scene clientScene = YIUIComponent.ClientScene;
			TraceRt.ViewEnter((359710489));
			ETTask eTTask = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene), (string)(""));
			TraceRt.ViewExit();
			((ETTask)(eTTask)).Coroutine();
		}
	}
}
