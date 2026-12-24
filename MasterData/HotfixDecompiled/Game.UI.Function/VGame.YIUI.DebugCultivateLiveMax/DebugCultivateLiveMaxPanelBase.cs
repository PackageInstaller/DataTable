namespace VGame.YIUI.DebugCultivateLiveMax
{
	public abstract class DebugCultivateLiveMaxPanelBase : BasePanel
	{
		public const string PkgName = "DebugCultivateLiveMax";

		public const string ResName = "DebugCultivateLiveMaxPanel";

		public const string ResLoadPath = "VGameUI/DebugCultivateLiveMax/Prefabs/DebugCultivateLiveMaxPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 120;

		public TextMeshProUGUI u_ComText_CurrentMaxNum { get; private set; }

		public UIButton u_ComButton_Confirm { get; private set; }

		public UIButton u_ComButton_Cancel { get; private set; }

		public UIButton u_ComButton_Close { get; private set; }

		public TMP_InputField u_ComInput_TargetMaxNum { get; private set; }

		public TextMeshProUGUI u_ComU_Text_Error { get; private set; }

		public UIEventP0 u_EventU_ComButton_Confirm { get; private set; }

		protected UIEventHandleP0 u_EventU_ComButton_ConfirmHandle { get; private set; }

		public UIEventP0 u_EventU_ComButton_Cancel { get; private set; }

		protected UIEventHandleP0 u_EventU_ComButton_CancelHandle { get; private set; }

		public UIEventP0 u_EventU_ComButton_Close { get; private set; }

		protected UIEventHandleP0 u_EventU_ComButton_CloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((DebugCultivateLiveMaxPanelBase)(this)).u_ComText_CurrentMaxNum = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_CurrentMaxNum")));
			((DebugCultivateLiveMaxPanelBase)(this)).u_ComButton_Confirm = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_Confirm")));
			((DebugCultivateLiveMaxPanelBase)(this)).u_ComButton_Cancel = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_Cancel")));
			((DebugCultivateLiveMaxPanelBase)(this)).u_ComButton_Close = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_Close")));
			((DebugCultivateLiveMaxPanelBase)(this)).u_ComInput_TargetMaxNum = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_TargetMaxNum")));
			((DebugCultivateLiveMaxPanelBase)(this)).u_ComU_Text_Error = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComU_Text_Error")));
			((DebugCultivateLiveMaxPanelBase)(this)).u_EventU_ComButton_Confirm = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_ComButton_Confirm")));
			((DebugCultivateLiveMaxPanelBase)(this)).u_EventU_ComButton_ConfirmHandle = (UIEventHandleP0)(((UIEventP0)(((DebugCultivateLiveMaxPanelBase)(this)).u_EventU_ComButton_Confirm)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_ComButton_ConfirmAction))));
			((DebugCultivateLiveMaxPanelBase)(this)).u_EventU_ComButton_Cancel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_ComButton_Cancel")));
			((DebugCultivateLiveMaxPanelBase)(this)).u_EventU_ComButton_CancelHandle = (UIEventHandleP0)(((UIEventP0)(((DebugCultivateLiveMaxPanelBase)(this)).u_EventU_ComButton_Cancel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_ComButton_CancelAction))));
			((DebugCultivateLiveMaxPanelBase)(this)).u_EventU_ComButton_Close = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_ComButton_Close")));
			((DebugCultivateLiveMaxPanelBase)(this)).u_EventU_ComButton_CloseHandle = (UIEventHandleP0)(((UIEventP0)(((DebugCultivateLiveMaxPanelBase)(this)).u_EventU_ComButton_Close)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_ComButton_CloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((DebugCultivateLiveMaxPanelBase)(this)).u_EventU_ComButton_Confirm)).Remove((UIEventHandleP0)(((DebugCultivateLiveMaxPanelBase)(this)).u_EventU_ComButton_ConfirmHandle));
			((UIEventP0)(((DebugCultivateLiveMaxPanelBase)(this)).u_EventU_ComButton_Cancel)).Remove((UIEventHandleP0)(((DebugCultivateLiveMaxPanelBase)(this)).u_EventU_ComButton_CancelHandle));
			((UIEventP0)(((DebugCultivateLiveMaxPanelBase)(this)).u_EventU_ComButton_Close)).Remove((UIEventHandleP0)(((DebugCultivateLiveMaxPanelBase)(this)).u_EventU_ComButton_CloseHandle));
		}

		protected virtual void OnEventU_ComButton_ConfirmAction()
		{
		}

		protected virtual void OnEventU_ComButton_CancelAction()
		{
		}

		protected virtual void OnEventU_ComButton_CloseAction()
		{
		}
	}
}
