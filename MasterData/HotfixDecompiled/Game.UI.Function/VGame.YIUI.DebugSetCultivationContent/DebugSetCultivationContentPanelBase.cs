namespace VGame.YIUI.DebugSetCultivationContent
{
	public abstract class DebugSetCultivationContentPanelBase : BasePanel
	{
		public const string PkgName = "DebugSetCultivationContent";

		public const string ResName = "DebugSetCultivationContentPanel";

		public const string ResLoadPath = "VGameUI/DebugSetCultivationContent/Prefabs/DebugSetCultivationContentPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => ExprUtility.Add((-171522565), (171522685));

		public TMP_Dropdown u_ComU_LiveDropdownTMP_Dropdown { get; private set; }

		public TextMeshProUGUI u_ComU_CurrentDateID { get; private set; }

		public TextMeshProUGUI u_ComU_Text_Errortip { get; private set; }

		public UIButton u_ComU_Button_Close_X { get; private set; }

		public TMP_InputField u_ComU_TNInput_Rand { get; private set; }

		public Toggle u_ComU_TNToggle { get; private set; }

		public TMP_InputField u_ComU_CLInput_Rand { get; private set; }

		public Toggle u_ComU_CLToggle { get; private set; }

		public TMP_InputField u_ComU_BYInput_Rand { get; private set; }

		public Toggle u_ComU_BYToggle { get; private set; }

		public Toggle u_ComU_LiveToggle { get; private set; }

		public TMP_InputField u_ComU_ResearchInput_Rand { get; private set; }

		public UIButton u_ComU_Button_Confirm { get; private set; }

		public UIButton u_ComU_Button_Close { get; private set; }

		public TextMeshProUGUI u_ComU_LiveText { get; private set; }

		public UIEventP0 u_EventU_Button_Close_X { get; private set; }

		protected UIEventHandleP0 u_EventU_Button_Close_XHandle { get; private set; }

		public UIEventP0 u_EventU_Button_Confirm { get; private set; }

		protected UIEventHandleP0 u_EventU_Button_ConfirmHandle { get; private set; }

		public UIEventP0 u_EventU_Button_Close { get; private set; }

		protected UIEventHandleP0 u_EventU_Button_CloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((DebugSetCultivationContentPanelBase)(this)).u_ComU_LiveDropdownTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComU_LiveDropdownTMP_Dropdown")));
			((DebugSetCultivationContentPanelBase)(this)).u_ComU_CurrentDateID = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComU_CurrentDateID")));
			((DebugSetCultivationContentPanelBase)(this)).u_ComU_Text_Errortip = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComU_Text_Errortip")));
			((DebugSetCultivationContentPanelBase)(this)).u_ComU_Button_Close_X = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComU_Button_Close_X")));
			((DebugSetCultivationContentPanelBase)(this)).u_ComU_TNInput_Rand = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComU_TNInput_Rand")));
			((DebugSetCultivationContentPanelBase)(this)).u_ComU_TNToggle = (Toggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Toggle>((string)("u_ComU_TNToggle")));
			((DebugSetCultivationContentPanelBase)(this)).u_ComU_CLInput_Rand = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComU_CLInput_Rand")));
			((DebugSetCultivationContentPanelBase)(this)).u_ComU_CLToggle = (Toggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Toggle>((string)("u_ComU_CLToggle")));
			((DebugSetCultivationContentPanelBase)(this)).u_ComU_BYInput_Rand = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComU_BYInput_Rand")));
			((DebugSetCultivationContentPanelBase)(this)).u_ComU_BYToggle = (Toggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Toggle>((string)("u_ComU_BYToggle")));
			((DebugSetCultivationContentPanelBase)(this)).u_ComU_LiveToggle = (Toggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Toggle>((string)("u_ComU_LiveToggle")));
			((DebugSetCultivationContentPanelBase)(this)).u_ComU_ResearchInput_Rand = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComU_ResearchInput_Rand")));
			((DebugSetCultivationContentPanelBase)(this)).u_ComU_Button_Confirm = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComU_Button_Confirm")));
			((DebugSetCultivationContentPanelBase)(this)).u_ComU_Button_Close = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComU_Button_Close")));
			((DebugSetCultivationContentPanelBase)(this)).u_ComU_LiveText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComU_LiveText")));
			((DebugSetCultivationContentPanelBase)(this)).u_EventU_Button_Close_X = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_Button_Close_X")));
			((DebugSetCultivationContentPanelBase)(this)).u_EventU_Button_Close_XHandle = (UIEventHandleP0)(((UIEventP0)(((DebugSetCultivationContentPanelBase)(this)).u_EventU_Button_Close_X)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_Button_Close_XAction))));
			((DebugSetCultivationContentPanelBase)(this)).u_EventU_Button_Confirm = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_Button_Confirm")));
			((DebugSetCultivationContentPanelBase)(this)).u_EventU_Button_ConfirmHandle = (UIEventHandleP0)(((UIEventP0)(((DebugSetCultivationContentPanelBase)(this)).u_EventU_Button_Confirm)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_Button_ConfirmAction))));
			((DebugSetCultivationContentPanelBase)(this)).u_EventU_Button_Close = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_Button_Close")));
			((DebugSetCultivationContentPanelBase)(this)).u_EventU_Button_CloseHandle = (UIEventHandleP0)(((UIEventP0)(((DebugSetCultivationContentPanelBase)(this)).u_EventU_Button_Close)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_Button_CloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((DebugSetCultivationContentPanelBase)(this)).u_EventU_Button_Close_X)).Remove((UIEventHandleP0)(((DebugSetCultivationContentPanelBase)(this)).u_EventU_Button_Close_XHandle));
			((UIEventP0)(((DebugSetCultivationContentPanelBase)(this)).u_EventU_Button_Confirm)).Remove((UIEventHandleP0)(((DebugSetCultivationContentPanelBase)(this)).u_EventU_Button_ConfirmHandle));
			((UIEventP0)(((DebugSetCultivationContentPanelBase)(this)).u_EventU_Button_Close)).Remove((UIEventHandleP0)(((DebugSetCultivationContentPanelBase)(this)).u_EventU_Button_CloseHandle));
		}

		protected virtual void OnEventU_Button_Close_XAction()
		{
		}

		protected virtual void OnEventU_Button_ConfirmAction()
		{
		}

		protected virtual void OnEventU_Button_CloseAction()
		{
		}
	}
}
