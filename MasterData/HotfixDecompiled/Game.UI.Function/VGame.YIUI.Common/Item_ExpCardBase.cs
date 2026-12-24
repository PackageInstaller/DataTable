namespace VGame.YIUI.Common
{
	public abstract class Item_ExpCardBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_ExpCard";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_ExpCard.prefab";

		public Image u_ComImg_IconImage { get; private set; }

		public Image u_ComBg_CardImage { get; private set; }

		public PressBtn u_ComPressBtnPressBtn { get; private set; }

		public Image u_ComPic_state_1Image { get; private set; }

		public Image u_ComPic_state_2Image { get; private set; }

		public Image u_ComPic_state_3Image { get; private set; }

		public RectTransform u_ComImg_SelectFrammeRectTransform { get; private set; }

		public UIStateBinder u_ComState { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ExpCardBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_ExpCardBase)(this)).u_ComBg_CardImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_CardImage")));
			((Item_ExpCardBase)(this)).u_ComPressBtnPressBtn = (PressBtn)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<PressBtn>((string)("u_ComPressBtnPressBtn")));
			((Item_ExpCardBase)(this)).u_ComPic_state_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_state_1Image")));
			((Item_ExpCardBase)(this)).u_ComPic_state_2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_state_2Image")));
			((Item_ExpCardBase)(this)).u_ComPic_state_3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_state_3Image")));
			((Item_ExpCardBase)(this)).u_ComImg_SelectFrammeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_SelectFrammeRectTransform")));
			((Item_ExpCardBase)(this)).u_ComState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComState")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
