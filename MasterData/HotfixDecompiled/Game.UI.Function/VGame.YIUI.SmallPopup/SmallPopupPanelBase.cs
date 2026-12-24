namespace VGame.YIUI.SmallPopup
{
	public abstract class SmallPopupPanelBase : BasePanel
	{
		public enum EDifferentBg
		{
			InGame,
			OutGame
		}

		public const string PkgName = "SmallPopup";

		public const string ResName = "SmallPopupPanel";

		public const string ResLoadPath = "VGameUI/SmallPopup/Prefabs/SmallPopupPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public UIBindEventTable u_ComSmallPopupPanelUIBindEventTable { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComDifferentBg { get; private set; }

		public Item_TipsWithDontShowAgain u_UIItem_TipsWithDontShowAgain { get; private set; }

		public Item_TextInput u_UIItem_TextInput { get; private set; }

		public UIEventP0 u_EventClickConfirm { get; private set; }

		protected UIEventHandleP0 u_EventClickConfirmHandle { get; private set; }

		public UIEventP0 u_EventClickCancel { get; private set; }

		protected UIEventHandleP0 u_EventClickCancelHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((SmallPopupPanelBase)(this)).u_ComSmallPopupPanelUIBindEventTable = (UIBindEventTable)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIBindEventTable>((string)("u_ComSmallPopupPanelUIBindEventTable")));
			((SmallPopupPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((SmallPopupPanelBase)(this)).u_ComDifferentBg = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComDifferentBg")));
			((SmallPopupPanelBase)(this)).u_EventClickConfirm = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickConfirm")));
			((SmallPopupPanelBase)(this)).u_EventClickConfirmHandle = (UIEventHandleP0)(((UIEventP0)(((SmallPopupPanelBase)(this)).u_EventClickConfirm)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickConfirmAction))));
			((SmallPopupPanelBase)(this)).u_EventClickCancel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickCancel")));
			((SmallPopupPanelBase)(this)).u_EventClickCancelHandle = (UIEventHandleP0)(((UIEventP0)(((SmallPopupPanelBase)(this)).u_EventClickCancel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCancelAction))));
			((SmallPopupPanelBase)(this)).u_UIItem_TipsWithDontShowAgain = (Item_TipsWithDontShowAgain)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TipsWithDontShowAgain>((string)("Item_TipsWithDontShowAgain")));
			((SmallPopupPanelBase)(this)).u_UIItem_TextInput = (Item_TextInput)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TextInput>((string)("Item_TextInput")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((SmallPopupPanelBase)(this)).u_EventClickConfirm)).Remove((UIEventHandleP0)(((SmallPopupPanelBase)(this)).u_EventClickConfirmHandle));
			((UIEventP0)(((SmallPopupPanelBase)(this)).u_EventClickCancel)).Remove((UIEventHandleP0)(((SmallPopupPanelBase)(this)).u_EventClickCancelHandle));
		}

		protected virtual void OnEventClickConfirmAction()
		{
		}

		protected virtual void OnEventClickCancelAction()
		{
		}

		public virtual void ApplyStateDifferentBg(EDifferentBg stateEnum)
		{
			((UIStateBinder)(((SmallPopupPanelBase)(this)).u_ComDifferentBg)).ApplyState(((int)stateEnum));
		}
	}
}
