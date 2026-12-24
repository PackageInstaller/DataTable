namespace VGame.YIUI.Opinion
{
	public abstract class OpinionPanelBase : BasePanel
	{
		public const string PkgName = "Opinion";

		public const string ResName = "OpinionPanel";

		public const string ResLoadPath = "VGameUI/Opinion/Prefabs/OpinionPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0x3508B6C7 ^ 889763139;

		public override EUICategory Category => (EUICategory)(1);

		protected override float CachePanelTime => -649406715;

		public UIButton u_ComList_panelButton { get; private set; }

		public TMP_InputField u_ComDetailInputFieldTMP_InputField { get; private set; }

		public TMP_InputField u_ComSimpleInputFieldTMP_InputField { get; private set; }

		public TMP_Dropdown u_ComDropdownTMP_Dropdown { get; private set; }

		public VGame.YIUI.Common.Item_DropdownMenu u_UIItem_DropdownMenu { get; private set; }

		public UIEventP0 u_EventClosePanel { get; private set; }

		protected UIEventHandleP0 u_EventClosePanelHandle { get; private set; }

		public UIEventP0 u_EventSubmit { get; private set; }

		protected UIEventHandleP0 u_EventSubmitHandle { get; private set; }

		public UIEventP0 u_EventSelectImg { get; private set; }

		protected UIEventHandleP0 u_EventSelectImgHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((OpinionPanelBase)(this)).u_ComList_panelButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComList_panelButton")));
			((OpinionPanelBase)(this)).u_ComDetailInputFieldTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComDetailInputFieldTMP_InputField")));
			((OpinionPanelBase)(this)).u_ComSimpleInputFieldTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComSimpleInputFieldTMP_InputField")));
			((OpinionPanelBase)(this)).u_ComDropdownTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComDropdownTMP_Dropdown")));
			((OpinionPanelBase)(this)).u_EventClosePanel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClosePanel")));
			((OpinionPanelBase)(this)).u_EventClosePanelHandle = (UIEventHandleP0)(((UIEventP0)(((OpinionPanelBase)(this)).u_EventClosePanel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClosePanelAction))));
			((OpinionPanelBase)(this)).u_EventSubmit = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSubmit")));
			((OpinionPanelBase)(this)).u_EventSubmitHandle = (UIEventHandleP0)(((UIEventP0)(((OpinionPanelBase)(this)).u_EventSubmit)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSubmitAction))));
			((OpinionPanelBase)(this)).u_EventSelectImg = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSelectImg")));
			((OpinionPanelBase)(this)).u_EventSelectImgHandle = (UIEventHandleP0)(((UIEventP0)(((OpinionPanelBase)(this)).u_EventSelectImg)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSelectImgAction))));
			((OpinionPanelBase)(this)).u_UIItem_DropdownMenu = (VGame.YIUI.Common.Item_DropdownMenu)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<VGame.YIUI.Common.Item_DropdownMenu>((string)("Item_DropdownMenu")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((OpinionPanelBase)(this)).u_EventClosePanel)).Remove((UIEventHandleP0)(((OpinionPanelBase)(this)).u_EventClosePanelHandle));
			((UIEventP0)(((OpinionPanelBase)(this)).u_EventSubmit)).Remove((UIEventHandleP0)(((OpinionPanelBase)(this)).u_EventSubmitHandle));
			((UIEventP0)(((OpinionPanelBase)(this)).u_EventSelectImg)).Remove((UIEventHandleP0)(((OpinionPanelBase)(this)).u_EventSelectImgHandle));
		}

		protected virtual void OnEventClosePanelAction()
		{
		}

		protected virtual void OnEventSubmitAction()
		{
		}

		protected virtual void OnEventSelectImgAction()
		{
		}
	}
}
