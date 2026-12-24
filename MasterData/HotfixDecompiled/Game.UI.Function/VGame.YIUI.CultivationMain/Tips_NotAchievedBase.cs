namespace VGame.YIUI.CultivationMain
{
	public abstract class Tips_NotAchievedBase : BaseComponent
	{
		public const string PkgName = "CultivationMain";

		public const string ResName = "Tips_NotAchieved";

		public const string ResLoadPath = "VGameUI/CultivationMain/Prefabs/Items/Tips_NotAchieved.prefab";

		public UIButton u_ComClickUIButton { get; private set; }

		public TextMeshProUGUI u_ComTextTextMeshProUGUI { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		protected sealed override void UIBind()
		{
			((Tips_NotAchievedBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
			((Tips_NotAchievedBase)(this)).u_ComTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTextTextMeshProUGUI")));
			((Tips_NotAchievedBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
