namespace VGame.YIUI.SelectCoreBox
{
	public abstract class SelectCoreBoxPanelBase : BasePanel
	{
		public const string PkgName = "SelectCoreBox";

		public const string ResName = "SelectCoreBoxPanel";

		public const string ResLoadPath = "VGameUI/SelectCoreBox/Prefabs/SelectCoreBoxPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComSelectCoreBoxPanelUIAnimationAdapter_1 { get; private set; }

		public TextMeshProUGUI u_ComText_TipTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_TitleTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComSelectCoreBoxListYIUIMatchUIElementSlot { get; private set; }

		public VGameToggleGroup u_ComSelectCoreBoxListVGameToggleGroup { get; private set; }

		public Btn_Battle_Back u_UIBtn_Battle_Back { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((SelectCoreBoxPanelBase)(this)).u_ComSelectCoreBoxPanelUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComSelectCoreBoxPanelUIAnimationAdapter_1")));
			((SelectCoreBoxPanelBase)(this)).u_ComText_TipTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_TipTextMeshProUGUI")));
			((SelectCoreBoxPanelBase)(this)).u_ComText_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_TitleTextMeshProUGUI")));
			((SelectCoreBoxPanelBase)(this)).u_ComSelectCoreBoxListYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSelectCoreBoxListYIUIMatchUIElementSlot")));
			((SelectCoreBoxPanelBase)(this)).u_ComSelectCoreBoxListVGameToggleGroup = (VGameToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggleGroup>((string)("u_ComSelectCoreBoxListVGameToggleGroup")));
			((SelectCoreBoxPanelBase)(this)).u_UIBtn_Battle_Back = (Btn_Battle_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_Back>((string)("Btn_Battle_Back")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
