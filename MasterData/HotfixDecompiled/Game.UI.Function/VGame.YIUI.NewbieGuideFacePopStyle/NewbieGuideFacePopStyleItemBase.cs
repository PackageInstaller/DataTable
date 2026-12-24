namespace VGame.YIUI.NewbieGuideFacePopStyle
{
	public abstract class NewbieGuideFacePopStyleItemBase : BaseComponent
	{
		public const string PkgName = "NewbieGuideFacePopStyle";

		public const string ResName = "NewbieGuideFacePopStyleItem";

		public const string ResLoadPath = "VGameUI/NewbieGuideFacePopStyle/Prefabs/DependentRes/NewbieGuideFacePopStyleItem.prefab";

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComContainer_ContentRectTransform { get; private set; }

		public Image u_ComBg_PopupImage { get; private set; }

		public Image u_ComImg_SignImage { get; private set; }

		public Animator u_ComCultivationTipsItemAnimator { get; private set; }

		protected sealed override void UIBind()
		{
			((NewbieGuideFacePopStyleItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((NewbieGuideFacePopStyleItemBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((NewbieGuideFacePopStyleItemBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((NewbieGuideFacePopStyleItemBase)(this)).u_ComContainer_ContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_ContentRectTransform")));
			((NewbieGuideFacePopStyleItemBase)(this)).u_ComBg_PopupImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_PopupImage")));
			((NewbieGuideFacePopStyleItemBase)(this)).u_ComImg_SignImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_SignImage")));
			((NewbieGuideFacePopStyleItemBase)(this)).u_ComCultivationTipsItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCultivationTipsItemAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
