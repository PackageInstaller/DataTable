namespace VGame.YIUI.CultivationBubble
{
	public abstract class CultivationDialogDetailItemBase : BaseComponent
	{
		public const string PkgName = "CultivationBubble";

		public const string ResName = "CultivationDialogDetailItem";

		public const string ResLoadPath = "VGameUI/CultivationBubble/Prefabs/DependentRes/Items/CultivationDialogDetailItem.prefab";

		public RectTransform u_ComImg_BGArrowRectTransform { get; private set; }

		public RectTransform u_ComImg_BGFlattenRectTransform { get; private set; }

		public TextMeshProUGUI u_ComText_ContentTextMeshProUGUI { get; private set; }

		public HorizontalLayoutGroup u_ComContentHorizontalLayoutGroup { get; private set; }

		public Animator u_ComContentAnimator { get; private set; }

		public RectTransform u_ComImg_BGArrow_PinkRectTransform { get; private set; }

		public UIStateBinder u_ComStates { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationDialogDetailItemBase)(this)).u_ComImg_BGArrowRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_BGArrowRectTransform")));
			((CultivationDialogDetailItemBase)(this)).u_ComImg_BGFlattenRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_BGFlattenRectTransform")));
			((CultivationDialogDetailItemBase)(this)).u_ComText_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_ContentTextMeshProUGUI")));
			((CultivationDialogDetailItemBase)(this)).u_ComContentHorizontalLayoutGroup = (HorizontalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<HorizontalLayoutGroup>((string)("u_ComContentHorizontalLayoutGroup")));
			((CultivationDialogDetailItemBase)(this)).u_ComContentAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComContentAnimator")));
			((CultivationDialogDetailItemBase)(this)).u_ComImg_BGArrow_PinkRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_BGArrow_PinkRectTransform")));
			((CultivationDialogDetailItemBase)(this)).u_ComStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComStates")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
