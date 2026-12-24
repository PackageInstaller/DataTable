namespace VGame.YIUI.Common
{
	public abstract class btnEnterStoryItemBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "btnEnterStoryItem";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/btnEnterStoryItem.prefab";

		public Animator u_ComBtnEnterStoryItemAnimator { get; private set; }

		public Image u_ComHeadMarkImage { get; private set; }

		public RectTransform u_ComLeft_questionRectTransform { get; private set; }

		public Image u_ComDeco_styleImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_styleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComLeftDecoRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_1TextMeshProUGUI { get; private set; }

		public RectTransform u_ComTapRectTransform { get; private set; }

		public RectTransform u_ComStoryPanelRectTransform { get; private set; }

		public RectTransform u_ComHeadMark_UnkownRectTransform { get; private set; }

		public UIButton u_ComBtnEnterStoryItemUIButton { get; private set; }

		protected sealed override void UIBind()
		{
			((btnEnterStoryItemBase)(this)).u_ComBtnEnterStoryItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBtnEnterStoryItemAnimator")));
			((btnEnterStoryItemBase)(this)).u_ComHeadMarkImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComHeadMarkImage")));
			((btnEnterStoryItemBase)(this)).u_ComLeft_questionRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLeft_questionRectTransform")));
			((btnEnterStoryItemBase)(this)).u_ComDeco_styleImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComDeco_styleImage")));
			((btnEnterStoryItemBase)(this)).u_ComTxt_styleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_styleTextMeshProUGUI")));
			((btnEnterStoryItemBase)(this)).u_ComLeftDecoRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLeftDecoRectTransform")));
			((btnEnterStoryItemBase)(this)).u_ComTxt_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_1TextMeshProUGUI")));
			((btnEnterStoryItemBase)(this)).u_ComTapRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTapRectTransform")));
			((btnEnterStoryItemBase)(this)).u_ComStoryPanelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComStoryPanelRectTransform")));
			((btnEnterStoryItemBase)(this)).u_ComHeadMark_UnkownRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComHeadMark_UnkownRectTransform")));
			((btnEnterStoryItemBase)(this)).u_ComBtnEnterStoryItemUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtnEnterStoryItemUIButton")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
