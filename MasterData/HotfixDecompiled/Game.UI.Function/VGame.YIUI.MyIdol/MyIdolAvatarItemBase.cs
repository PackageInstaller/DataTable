namespace VGame.YIUI.MyIdol
{
	public abstract class MyIdolAvatarItemBase : BaseComponent
	{
		public const string PkgName = "MyIdol";

		public const string ResName = "MyIdolAvatarItem";

		public const string ResLoadPath = "VGameUI/MyIdol/Prefabs/Items/MyIdolAvatarItem.prefab";

		public UIAnimationAdapter u_ComUIAnimationAdapter_1 { get; private set; }

		public RectTransform u_ComMyIdolIconRectTransform { get; private set; }

		public UIButton u_ComMyIdolIconUIButton { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public Image u_ComMyIdolAvatarIconImage { get; private set; }

		public RectTransform u_ComMyIdolNoneIconRectTransform { get; private set; }

		public UIButton u_ComMyIdolNoneIconUIButton { get; private set; }

		public TextMeshProUGUI u_ComMyIdolNameTexTextMeshProUGUI { get; private set; }

		public RectTransform u_ComImg_SelectFrameRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((MyIdolAvatarItemBase)(this)).u_ComUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter_1")));
			((MyIdolAvatarItemBase)(this)).u_ComMyIdolIconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMyIdolIconRectTransform")));
			((MyIdolAvatarItemBase)(this)).u_ComMyIdolIconUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComMyIdolIconUIButton")));
			((MyIdolAvatarItemBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((MyIdolAvatarItemBase)(this)).u_ComMyIdolAvatarIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComMyIdolAvatarIconImage")));
			((MyIdolAvatarItemBase)(this)).u_ComMyIdolNoneIconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMyIdolNoneIconRectTransform")));
			((MyIdolAvatarItemBase)(this)).u_ComMyIdolNoneIconUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComMyIdolNoneIconUIButton")));
			((MyIdolAvatarItemBase)(this)).u_ComMyIdolNameTexTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMyIdolNameTexTextMeshProUGUI")));
			((MyIdolAvatarItemBase)(this)).u_ComImg_SelectFrameRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_SelectFrameRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
