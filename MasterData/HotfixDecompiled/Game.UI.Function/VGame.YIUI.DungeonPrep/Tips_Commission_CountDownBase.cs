namespace VGame.YIUI.DungeonPrep
{
	public abstract class Tips_Commission_CountDownBase : BaseComponent
	{
		public const string PkgName = "DungeonPrep";

		public const string ResName = "Tips_Commission_CountDown";

		public const string ResLoadPath = "VGameUI/DungeonPrep/Prefabs/DependentRes/Tips_Commission_CountDown.prefab";

		public UIAnimationAdapter u_ComTips_Commission_CountDownUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Tips_Commission_CountDownBase)(this)).u_ComTips_Commission_CountDownUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComTips_Commission_CountDownUIAnimationAdapter")));
			((Tips_Commission_CountDownBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
