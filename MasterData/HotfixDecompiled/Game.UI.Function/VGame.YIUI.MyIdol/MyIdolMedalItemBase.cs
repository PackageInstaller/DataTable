namespace VGame.YIUI.MyIdol
{
	public abstract class MyIdolMedalItemBase : BaseComponent
	{
		public const string PkgName = "MyIdol";

		public const string ResName = "MyIdolMedalItem";

		public const string ResLoadPath = "VGameUI/MyIdol/Prefabs/Items/MyIdolMedalItem.prefab";

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public Image u_ComMyIdolMedalIconImage { get; private set; }

		public TextMeshProUGUI u_ComMyIdolNameTexTextMeshProUGUI { get; private set; }

		public RectTransform u_ComMyIdolMedalSelectRectTransform { get; private set; }

		public RectTransform u_ComWearMedalLogoRectTransform { get; private set; }

		public UIEventP0 u_EventClickSelectMedal { get; private set; }

		protected UIEventHandleP0 u_EventClickSelectMedalHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((MyIdolMedalItemBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((MyIdolMedalItemBase)(this)).u_ComMyIdolMedalIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComMyIdolMedalIconImage")));
			((MyIdolMedalItemBase)(this)).u_ComMyIdolNameTexTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMyIdolNameTexTextMeshProUGUI")));
			((MyIdolMedalItemBase)(this)).u_ComMyIdolMedalSelectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMyIdolMedalSelectRectTransform")));
			((MyIdolMedalItemBase)(this)).u_ComWearMedalLogoRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComWearMedalLogoRectTransform")));
			((MyIdolMedalItemBase)(this)).u_EventClickSelectMedal = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickSelectMedal")));
			((MyIdolMedalItemBase)(this)).u_EventClickSelectMedalHandle = (UIEventHandleP0)(((UIEventP0)(((MyIdolMedalItemBase)(this)).u_EventClickSelectMedal)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickSelectMedalAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MyIdolMedalItemBase)(this)).u_EventClickSelectMedal)).Remove((UIEventHandleP0)(((MyIdolMedalItemBase)(this)).u_EventClickSelectMedalHandle));
		}

		protected virtual void OnEventClickSelectMedalAction()
		{
		}
	}
}
