namespace VGame.YIUI.LeagueRigister
{
	public abstract class LeagueRigisterPanelBase : BasePanel
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventCommitActionAction>d__203 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00af;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00af;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00af:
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

		public const string PkgName = "LeagueRigister";

		public const string ResName = "LeagueRigisterPanel";

		public const string ResLoadPath = "VGameUI/LeagueRigister/Prefabs/LeagueRigisterPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 10;

		protected override float CachePanelTime => -649406715;

		public RectTransform u_ComPal1RectTransform { get; private set; }

		public RectTransform u_ComPal2RectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxtTipsTextMeshProUGUI { get; private set; }

		public TMP_InputField u_ComInputNameTMP_InputField { get; private set; }

		public TextMeshProUGUI u_ComTitle_1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTitle_2TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTitle_3TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTitle_4TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTitle_5TextMeshProUGUI { get; private set; }

		public RectTransform u_ComPalPopRectTransform { get; private set; }

		public RectTransform u_ComPalPop1RectTransform { get; private set; }

		public TextMeshProUGUI u_ComPalPopTxtMsgTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComPalPop1TxtMsgTextMeshProUGUI { get; private set; }

		public Toggle u_ComToggle0Toggle { get; private set; }

		public Toggle u_ComToggle1Toggle { get; private set; }

		public Animator u_ComPanelPopUp02Animator { get; private set; }

		public Animator u_ComPanellPopUp01Animator { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueText1MeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueText2MeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueText3MeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueText4MeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueText5MeshProUGUI { get; private set; }

		public RectTransform u_ComRegisterItemRectTransform { get; private set; }

		public RectTransform u_ComRegisterItem_1RectTransform { get; private set; }

		public RectTransform u_ComRegisterItem_2RectTransform { get; private set; }

		public RectTransform u_ComRegisterItem_3RectTransform { get; private set; }

		public RectTransform u_ComRegisterItem_4RectTransform { get; private set; }

		public Animator u_ComRegisterAnimator { get; private set; }

		public RectTransform u_ComNameTipsPanelRectTransform { get; private set; }

		public Animator u_ComBtnCancelAnimator { get; private set; }

		public Animator u_ComBtnCommitAnimator { get; private set; }

		public UIButton u_ComBtnRandomUIButton { get; private set; }

		public UIButton u_ComBtnCommitButton { get; private set; }

		public UIButton u_ComBtnCancelButton { get; private set; }

		public UIEventP0 u_EventRandom { get; private set; }

		protected UIEventHandleP0 u_EventRandomHandle { get; private set; }

		public UITaskEventP0 u_EventCommitAction { get; private set; }

		protected UITaskEventHandleP0 u_EventCommitActionHandle { get; private set; }

		public UIEventP0 u_EventCancel { get; private set; }

		protected UIEventHandleP0 u_EventCancelHandle { get; private set; }

		public UIEventP0 u_EventFinish { get; private set; }

		protected UIEventHandleP0 u_EventFinishHandle { get; private set; }

		public UIEventP1<bool> u_EventToggle1 { get; private set; }

		protected UIEventHandleP1<bool> u_EventToggle1Handle { get; private set; }

		public UIEventP1<bool> u_EventToggle0 { get; private set; }

		protected UIEventHandleP1<bool> u_EventToggle0Handle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((LeagueRigisterPanelBase)(this)).u_ComPal1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPal1RectTransform")));
			((LeagueRigisterPanelBase)(this)).u_ComPal2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPal2RectTransform")));
			((LeagueRigisterPanelBase)(this)).u_ComTxtTipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTipsTextMeshProUGUI")));
			((LeagueRigisterPanelBase)(this)).u_ComInputNameTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInputNameTMP_InputField")));
			((LeagueRigisterPanelBase)(this)).u_ComTitle_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTitle_1TextMeshProUGUI")));
			((LeagueRigisterPanelBase)(this)).u_ComTitle_2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTitle_2TextMeshProUGUI")));
			((LeagueRigisterPanelBase)(this)).u_ComTitle_3TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTitle_3TextMeshProUGUI")));
			((LeagueRigisterPanelBase)(this)).u_ComTitle_4TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTitle_4TextMeshProUGUI")));
			((LeagueRigisterPanelBase)(this)).u_ComTitle_5TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTitle_5TextMeshProUGUI")));
			((LeagueRigisterPanelBase)(this)).u_ComPalPopRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPalPopRectTransform")));
			((LeagueRigisterPanelBase)(this)).u_ComPalPop1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPalPop1RectTransform")));
			((LeagueRigisterPanelBase)(this)).u_ComPalPopTxtMsgTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComPalPopTxtMsgTextMeshProUGUI")));
			((LeagueRigisterPanelBase)(this)).u_ComPalPop1TxtMsgTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComPalPop1TxtMsgTextMeshProUGUI")));
			((LeagueRigisterPanelBase)(this)).u_ComToggle0Toggle = (Toggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Toggle>((string)("u_ComToggle0Toggle")));
			((LeagueRigisterPanelBase)(this)).u_ComToggle1Toggle = (Toggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Toggle>((string)("u_ComToggle1Toggle")));
			((LeagueRigisterPanelBase)(this)).u_ComPanelPopUp02Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPanelPopUp02Animator")));
			((LeagueRigisterPanelBase)(this)).u_ComPanellPopUp01Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPanellPopUp01Animator")));
			((LeagueRigisterPanelBase)(this)).u_ComTxt_ValueText1MeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueText1MeshProUGUI")));
			((LeagueRigisterPanelBase)(this)).u_ComTxt_ValueText2MeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueText2MeshProUGUI")));
			((LeagueRigisterPanelBase)(this)).u_ComTxt_ValueText3MeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueText3MeshProUGUI")));
			((LeagueRigisterPanelBase)(this)).u_ComTxt_ValueText4MeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueText4MeshProUGUI")));
			((LeagueRigisterPanelBase)(this)).u_ComTxt_ValueText5MeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueText5MeshProUGUI")));
			((LeagueRigisterPanelBase)(this)).u_ComRegisterItemRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRegisterItemRectTransform")));
			((LeagueRigisterPanelBase)(this)).u_ComRegisterItem_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRegisterItem_1RectTransform")));
			((LeagueRigisterPanelBase)(this)).u_ComRegisterItem_2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRegisterItem_2RectTransform")));
			((LeagueRigisterPanelBase)(this)).u_ComRegisterItem_3RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRegisterItem_3RectTransform")));
			((LeagueRigisterPanelBase)(this)).u_ComRegisterItem_4RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRegisterItem_4RectTransform")));
			((LeagueRigisterPanelBase)(this)).u_ComRegisterAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComRegisterAnimator")));
			((LeagueRigisterPanelBase)(this)).u_ComNameTipsPanelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNameTipsPanelRectTransform")));
			((LeagueRigisterPanelBase)(this)).u_ComBtnCancelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBtnCancelAnimator")));
			((LeagueRigisterPanelBase)(this)).u_ComBtnCommitAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBtnCommitAnimator")));
			((LeagueRigisterPanelBase)(this)).u_ComBtnRandomUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtnRandomUIButton")));
			((LeagueRigisterPanelBase)(this)).u_ComBtnCommitButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtnCommitButton")));
			((LeagueRigisterPanelBase)(this)).u_ComBtnCancelButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtnCancelButton")));
			((LeagueRigisterPanelBase)(this)).u_EventRandom = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventRandom")));
			((LeagueRigisterPanelBase)(this)).u_EventRandomHandle = (UIEventHandleP0)(((UIEventP0)(((LeagueRigisterPanelBase)(this)).u_EventRandom)).Add((UIEventDelegate)(new UIEventDelegate(OnEventRandomAction))));
			((LeagueRigisterPanelBase)(this)).u_EventCommitAction = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventCommitAction")));
			((LeagueRigisterPanelBase)(this)).u_EventCommitActionHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((LeagueRigisterPanelBase)(this)).u_EventCommitAction)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventCommitActionAction))));
			((LeagueRigisterPanelBase)(this)).u_EventCancel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCancel")));
			((LeagueRigisterPanelBase)(this)).u_EventCancelHandle = (UIEventHandleP0)(((UIEventP0)(((LeagueRigisterPanelBase)(this)).u_EventCancel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCancelAction))));
			((LeagueRigisterPanelBase)(this)).u_EventFinish = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventFinish")));
			((LeagueRigisterPanelBase)(this)).u_EventFinishHandle = (UIEventHandleP0)(((UIEventP0)(((LeagueRigisterPanelBase)(this)).u_EventFinish)).Add((UIEventDelegate)(new UIEventDelegate(OnEventFinishAction))));
			((LeagueRigisterPanelBase)(this)).u_EventToggle1 = (UIEventP1<bool>)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP1<bool>>((string)("u_EventToggle1")));
			((LeagueRigisterPanelBase)(this)).u_EventToggle1Handle = (UIEventHandleP1<bool>)(((UIEventP1<bool>)(((LeagueRigisterPanelBase)(this)).u_EventToggle1)).Add((UIEventDelegate<bool>)(new UIEventDelegate<bool>(OnEventToggle1Action))));
			((LeagueRigisterPanelBase)(this)).u_EventToggle0 = (UIEventP1<bool>)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP1<bool>>((string)("u_EventToggle0")));
			((LeagueRigisterPanelBase)(this)).u_EventToggle0Handle = (UIEventHandleP1<bool>)(((UIEventP1<bool>)(((LeagueRigisterPanelBase)(this)).u_EventToggle0)).Add((UIEventDelegate<bool>)(new UIEventDelegate<bool>(OnEventToggle0Action))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((LeagueRigisterPanelBase)(this)).u_EventRandom)).Remove((UIEventHandleP0)(((LeagueRigisterPanelBase)(this)).u_EventRandomHandle));
			((UITaskEventP0)(((LeagueRigisterPanelBase)(this)).u_EventCommitAction)).Remove((UITaskEventHandleP0)(((LeagueRigisterPanelBase)(this)).u_EventCommitActionHandle));
			((UIEventP0)(((LeagueRigisterPanelBase)(this)).u_EventCancel)).Remove((UIEventHandleP0)(((LeagueRigisterPanelBase)(this)).u_EventCancelHandle));
			((UIEventP0)(((LeagueRigisterPanelBase)(this)).u_EventFinish)).Remove((UIEventHandleP0)(((LeagueRigisterPanelBase)(this)).u_EventFinishHandle));
			((UIEventP1<bool>)(((LeagueRigisterPanelBase)(this)).u_EventToggle1)).Remove((UIEventHandleP1<bool>)(((LeagueRigisterPanelBase)(this)).u_EventToggle1Handle));
			((UIEventP1<bool>)(((LeagueRigisterPanelBase)(this)).u_EventToggle0)).Remove((UIEventHandleP1<bool>)(((LeagueRigisterPanelBase)(this)).u_EventToggle0Handle));
		}

		protected virtual void OnEventRandomAction()
		{
		}

		[AsyncStateMachine(typeof(<OnEventCommitActionAction>d__203))]
		protected unsafe virtual ETTask OnEventCommitActionAction()
		{
			<OnEventCommitActionAction>d__203 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected virtual void OnEventCancelAction()
		{
		}

		protected virtual void OnEventFinishAction()
		{
		}

		protected virtual void OnEventToggle1Action(bool p1)
		{
		}

		protected virtual void OnEventToggle0Action(bool p1)
		{
		}
	}
}
