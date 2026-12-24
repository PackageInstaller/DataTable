namespace VGame.YIUI.MyIdol
{
	public abstract class MyIdolFollowItemBase : BaseComponent
	{
		public const string PkgName = "MyIdol";

		public const string ResName = "MyIdolFollowItem";

		public const string ResLoadPath = "VGameUI/MyIdol/Prefabs/Items/MyIdolFollowItem.prefab";

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComMyIdolIconRectTransform { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter_1 { get; private set; }

		public Image u_ComMyIdolAvatarIconImage { get; private set; }

		public RectTransform u_ComMyIdolNoneFollowIconRectTransform { get; private set; }

		public TextMeshProUGUI u_ComMyIdolNameTexTextMeshProUGUI { get; private set; }

		public RectTransform u_ComImg_SelectFrameRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((MyIdolFollowItemBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((MyIdolFollowItemBase)(this)).u_ComMyIdolIconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMyIdolIconRectTransform")));
			((MyIdolFollowItemBase)(this)).u_ComUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter_1")));
			((MyIdolFollowItemBase)(this)).u_ComMyIdolAvatarIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComMyIdolAvatarIconImage")));
			((MyIdolFollowItemBase)(this)).u_ComMyIdolNoneFollowIconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMyIdolNoneFollowIconRectTransform")));
			((MyIdolFollowItemBase)(this)).u_ComMyIdolNameTexTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMyIdolNameTexTextMeshProUGUI")));
			((MyIdolFollowItemBase)(this)).u_ComImg_SelectFrameRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_SelectFrameRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
