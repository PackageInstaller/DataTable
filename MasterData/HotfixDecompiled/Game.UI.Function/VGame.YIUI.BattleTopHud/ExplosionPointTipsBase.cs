namespace VGame.YIUI.BattleTopHud
{
	public abstract class ExplosionPointTipsBase : BaseComponent
	{
		public const string PkgName = "BattleTopHud";

		public const string ResName = "ExplosionPointTips";

		public const string ResLoadPath = "VGameUI/BattleTopHud/Prefabs/ExplosionPointTips.prefab";

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		public TextAnimation u_ComTextAnimation { get; private set; }

		public Animator u_ComExplosionPointTipsAnimator { get; private set; }

		protected sealed override void UIBind()
		{
			((ExplosionPointTipsBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((ExplosionPointTipsBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
			((ExplosionPointTipsBase)(this)).u_ComTextAnimation = (TextAnimation)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextAnimation>((string)("u_ComTextAnimation")));
			((ExplosionPointTipsBase)(this)).u_ComExplosionPointTipsAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComExplosionPointTipsAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
