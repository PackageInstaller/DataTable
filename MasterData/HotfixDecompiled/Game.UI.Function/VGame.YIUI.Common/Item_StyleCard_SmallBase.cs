namespace VGame.YIUI.Common
{
	public abstract class Item_StyleCard_SmallBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_StyleCard_Small";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_StyleCard_Small.prefab";

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public Image u_ComImg_IconShadowImage { get; private set; }

		public Animator u_ComItem_StyleCardAnimator { get; private set; }

		public RectTransform u_ComSelectRectTransform { get; private set; }

		public RectTransform u_ComLockedRectTransform { get; private set; }

		public PressBtn u_ComPressBtnPressBtn { get; private set; }

		public TextMeshProUGUI u_ComTxt_lockTextMeshProUGUI { get; private set; }

		public RectTransform u_ComTxt_lockRectTransform { get; private set; }

		public UIButton u_ComLockTipsBtnUIButton { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_StyleCard_SmallBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_StyleCard_SmallBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_StyleCard_SmallBase)(this)).u_ComImg_IconShadowImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconShadowImage")));
			((Item_StyleCard_SmallBase)(this)).u_ComItem_StyleCardAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_StyleCardAnimator")));
			((Item_StyleCard_SmallBase)(this)).u_ComSelectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSelectRectTransform")));
			((Item_StyleCard_SmallBase)(this)).u_ComLockedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLockedRectTransform")));
			((Item_StyleCard_SmallBase)(this)).u_ComPressBtnPressBtn = (PressBtn)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<PressBtn>((string)("u_ComPressBtnPressBtn")));
			((Item_StyleCard_SmallBase)(this)).u_ComTxt_lockTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_lockTextMeshProUGUI")));
			((Item_StyleCard_SmallBase)(this)).u_ComTxt_lockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTxt_lockRectTransform")));
			((Item_StyleCard_SmallBase)(this)).u_ComLockTipsBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComLockTipsBtnUIButton")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
