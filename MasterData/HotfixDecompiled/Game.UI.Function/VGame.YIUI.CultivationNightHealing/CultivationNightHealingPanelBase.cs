namespace VGame.YIUI.CultivationNightHealing
{
	public abstract class CultivationNightHealingPanelBase : BasePanel
	{
		public const string PkgName = "CultivationNightHealing";

		public const string ResName = "CultivationNightHealingPanel";

		public const string ResLoadPath = "VGameUI/CultivationNightHealing/Prefabs/CultivationNightHealingPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Xor((537900291), (537900387));

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)(0);

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(1);

		public UIAnimationAdapter u_ComCultivationNightHealingPanelUIAnimationAdapter { get; private set; }

		public RectTransform u_ComImageBlurRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationNightHealingPanelBase)(this)).u_ComCultivationNightHealingPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCultivationNightHealingPanelUIAnimationAdapter")));
			((CultivationNightHealingPanelBase)(this)).u_ComImageBlurRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImageBlurRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
