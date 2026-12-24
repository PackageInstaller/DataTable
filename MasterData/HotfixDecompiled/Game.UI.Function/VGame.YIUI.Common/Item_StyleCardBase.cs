namespace VGame.YIUI.Common
{
	public abstract class Item_StyleCardBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_StyleCard";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_StyleCard.prefab";

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public Image u_ComImg_IconShadowImage { get; private set; }

		public Animator u_ComItem_StyleCardAnimator { get; private set; }

		public PressBtn u_ComPressBtnPressBtn { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_StyleCardBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_StyleCardBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_StyleCardBase)(this)).u_ComImg_IconShadowImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconShadowImage")));
			((Item_StyleCardBase)(this)).u_ComItem_StyleCardAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_StyleCardAnimator")));
			((Item_StyleCardBase)(this)).u_ComPressBtnPressBtn = (PressBtn)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<PressBtn>((string)("u_ComPressBtnPressBtn")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
