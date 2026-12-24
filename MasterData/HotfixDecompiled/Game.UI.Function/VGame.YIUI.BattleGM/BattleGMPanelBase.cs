namespace VGame.YIUI.BattleGM
{
	public abstract class BattleGMPanelBase : BasePanel
	{
		public const string PkgName = "BattleGM";

		public const string ResName = "BattleGMPanel";

		public const string ResLoadPath = "VGameUI/BattleGM/Prefabs/BattleGMPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Multiply((-1637440739), (-1612686977));

		public override EUICategory Category => (EUICategory)(0);

		public UIButton u_ComAIButotnUIButton { get; private set; }

		public TextMeshProUGUI u_ComAITextTextMeshProUGUI { get; private set; }

		public UIButton u_ComPauseButtonUIButton { get; private set; }

		public TextMeshProUGUI u_ComPauseTextTextMeshProUGUI { get; private set; }

		public UIButton u_ComAttrButtonUIButton { get; private set; }

		public UIButton u_ComBuffButtonUIButton { get; private set; }

		public UIButton u_ComCloseButtonUIButton { get; private set; }

		public UIButton u_ComInputButtonUIButton { get; private set; }

		public UIButton u_ComClearAPButtonUIButton { get; private set; }

		public TextMeshProUGUI u_ComTextTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTextTextMeshProUGUI_1 { get; private set; }

		public UIButton u_ComToggleHudButtonUIButton { get; private set; }

		public BattleGMAttrView u_UIBattleGMAttrView { get; private set; }

		public BattleGMBuffView u_UIBattleGMBuffView { get; private set; }

		public BattleGMInputView u_UIBattleGMInputView { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((BattleGMPanelBase)(this)).u_ComAIButotnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComAIButotnUIButton")));
			((BattleGMPanelBase)(this)).u_ComAITextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComAITextTextMeshProUGUI")));
			((BattleGMPanelBase)(this)).u_ComPauseButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComPauseButtonUIButton")));
			((BattleGMPanelBase)(this)).u_ComPauseTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComPauseTextTextMeshProUGUI")));
			((BattleGMPanelBase)(this)).u_ComAttrButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComAttrButtonUIButton")));
			((BattleGMPanelBase)(this)).u_ComBuffButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBuffButtonUIButton")));
			((BattleGMPanelBase)(this)).u_ComCloseButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComCloseButtonUIButton")));
			((BattleGMPanelBase)(this)).u_ComInputButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComInputButtonUIButton")));
			((BattleGMPanelBase)(this)).u_ComClearAPButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClearAPButtonUIButton")));
			((BattleGMPanelBase)(this)).u_ComTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTextTextMeshProUGUI")));
			((BattleGMPanelBase)(this)).u_ComTextTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTextTextMeshProUGUI_1")));
			((BattleGMPanelBase)(this)).u_ComToggleHudButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComToggleHudButtonUIButton")));
			((BattleGMPanelBase)(this)).u_UIBattleGMAttrView = (BattleGMAttrView)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<BattleGMAttrView>((string)("BattleGMAttrView")));
			((BattleGMPanelBase)(this)).u_UIBattleGMBuffView = (BattleGMBuffView)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<BattleGMBuffView>((string)("BattleGMBuffView")));
			((BattleGMPanelBase)(this)).u_UIBattleGMInputView = (BattleGMInputView)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<BattleGMInputView>((string)("BattleGMInputView")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
