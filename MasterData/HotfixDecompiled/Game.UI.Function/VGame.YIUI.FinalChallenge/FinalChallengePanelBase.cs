namespace VGame.YIUI.FinalChallenge
{
	public abstract class FinalChallengePanelBase : BasePanel
	{
		public const string PkgName = "FinalChallenge";

		public const string ResName = "FinalChallengePanel";

		public const string ResLoadPath = "VGameUI/FinalChallenge/Prefabs/FinalChallengePanel.prefab";

		public static string Item_Final_Bubble = "VGameUI/FinalChallenge/Prefabs/DependentRes/Item_Final_Bubble.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)ExprUtility.Multiply((-1691519837), (0));

		public UIAnimationAdapter u_ComFinalChallengePanelUIAnimationAdapter { get; private set; }

		public FinalChallengePanel_DesignLayer u_UIDesignLayer { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_Final_Bubble);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((FinalChallengePanelBase)(this)).u_ComFinalChallengePanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComFinalChallengePanelUIAnimationAdapter")));
			((FinalChallengePanelBase)(this)).u_UIDesignLayer = (FinalChallengePanel_DesignLayer)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<FinalChallengePanel_DesignLayer>((string)("DesignLayer")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
