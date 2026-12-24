namespace VGame.YIUI.BattleCommonPopup
{
	public abstract class BattleCommonPopupPanelBase : BasePanel
	{
		public enum EIsBtn
		{
			Is,
			No
		}

		public const string PkgName = "BattleCommonPopup";

		public const string ResName = "BattleCommonPopupPanel";

		public const string ResLoadPath = "VGameUI/BattleCommonPopup/Prefabs/BattleCommonPopupPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComBattleCommonPopupBgUIAnimationAdapter { get; private set; }

		public UIButton u_ComBtn_CancelUIButton { get; private set; }

		public UIButton u_ComBtn_ConfirmUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public VGameToggleGroup u_ComTipsVGameToggleGroup { get; private set; }

		public UIStateBinder u_ComIsBtn { get; private set; }

		public TextMeshProUGUI u_ComGuideContent { get; private set; }

		public UIEventP0 u_EventGuideClose { get; private set; }

		protected UIEventHandleP0 u_EventGuideCloseHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleCommonPopupPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((BattleCommonPopupPanelBase)(this)).u_ComBattleCommonPopupBgUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComBattleCommonPopupBgUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((BattleCommonPopupPanelBase)(this)).u_ComBattleCommonPopupBgUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((BattleCommonPopupPanelBase)(this)).u_ComBtn_CancelUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CancelUIButton")));
			((BattleCommonPopupPanelBase)(this)).u_ComBtn_ConfirmUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ConfirmUIButton")));
			((BattleCommonPopupPanelBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((BattleCommonPopupPanelBase)(this)).u_ComTipsVGameToggleGroup = (VGameToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggleGroup>((string)("u_ComTipsVGameToggleGroup")));
			((BattleCommonPopupPanelBase)(this)).u_ComIsBtn = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsBtn")));
			((BattleCommonPopupPanelBase)(this)).u_ComGuideContent = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComGuideContent")));
			((BattleCommonPopupPanelBase)(this)).u_EventGuideClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventGuideClose")));
			((BattleCommonPopupPanelBase)(this)).u_EventGuideCloseHandle = (UIEventHandleP0)(((UIEventP0)(((BattleCommonPopupPanelBase)(this)).u_EventGuideClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventGuideCloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((BattleCommonPopupPanelBase)(this)).u_EventGuideClose)).Remove((UIEventHandleP0)(((BattleCommonPopupPanelBase)(this)).u_EventGuideCloseHandle));
		}

		protected virtual void OnEventGuideCloseAction()
		{
		}

		public virtual void ApplyStateIsBtn(EIsBtn stateEnum)
		{
			((UIStateBinder)(((BattleCommonPopupPanelBase)(this)).u_ComIsBtn)).ApplyState(((int)stateEnum));
		}
	}
}
