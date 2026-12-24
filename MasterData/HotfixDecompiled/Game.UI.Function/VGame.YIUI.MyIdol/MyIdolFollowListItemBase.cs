namespace VGame.YIUI.MyIdol
{
	public abstract class MyIdolFollowListItemBase : BaseComponent
	{
		public const string PkgName = "MyIdol";

		public const string ResName = "MyIdolFollowListItem";

		public const string ResLoadPath = "VGameUI/MyIdol/Prefabs/Items/MyIdolFollowListItem.prefab";

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComMyIdolIconRectTransform { get; private set; }

		public UIButton u_ComMyIdolIconUIButton { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter_1 { get; private set; }

		public Image u_ComMyIdolAvatarIconImage { get; private set; }

		public TextMeshProUGUI u_ComMyIdolNameTexTextMeshProUGUI { get; private set; }

		public Image u_ComImg_SelectFrameImage { get; private set; }

		protected sealed override void UIBind()
		{
			((MyIdolFollowListItemBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((MyIdolFollowListItemBase)(this)).u_ComMyIdolIconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMyIdolIconRectTransform")));
			((MyIdolFollowListItemBase)(this)).u_ComMyIdolIconUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComMyIdolIconUIButton")));
			((MyIdolFollowListItemBase)(this)).u_ComUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter_1")));
			((MyIdolFollowListItemBase)(this)).u_ComMyIdolAvatarIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComMyIdolAvatarIconImage")));
			((MyIdolFollowListItemBase)(this)).u_ComMyIdolNameTexTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMyIdolNameTexTextMeshProUGUI")));
			((MyIdolFollowListItemBase)(this)).u_ComImg_SelectFrameImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_SelectFrameImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
