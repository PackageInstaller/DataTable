namespace VGame.YIUI.Common
{
	public abstract class Title_CultivateSettleBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Title_CultivateSettle";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Title_CultivateSettle.prefab";

		public UIAnimationAdapter u_ComTitle_CultivateSettleUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTitleTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Title_CultivateSettleBase)(this)).u_ComTitle_CultivateSettleUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComTitle_CultivateSettleUIAnimationAdapter")));
			((Title_CultivateSettleBase)(this)).u_ComTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTitleTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
