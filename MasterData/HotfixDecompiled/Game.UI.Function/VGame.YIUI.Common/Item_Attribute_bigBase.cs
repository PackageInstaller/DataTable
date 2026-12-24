namespace VGame.YIUI.Common
{
	public abstract class Item_Attribute_bigBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_Attribute_big";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Attribute_big.prefab";

		public TextMeshProUGUI u_ComText_AttributeNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_AttributeValueTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_GradeTextMeshProUGUI { get; private set; }

		public Image u_ComImg_AttributeModifiedImage { get; private set; }

		public Image u_ComImg_AttributeOriginImage { get; private set; }

		public TextMeshProUGUI u_ComText_AttributeAddedValueTextMeshProUGUI { get; private set; }

		public Animator u_ComItem_Attribute_bigAnimator { get; private set; }

		public CultivationAttributeGrowthItem u_UICultivationAttributeGrowthItem { get; private set; }

		protected sealed override void UIBind()
		{
			((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComText_AttributeNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_AttributeNameTextMeshProUGUI")));
			((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComText_AttributeValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_AttributeValueTextMeshProUGUI")));
			((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComText_GradeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_GradeTextMeshProUGUI")));
			((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComImg_AttributeModifiedImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_AttributeModifiedImage")));
			((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComImg_AttributeOriginImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_AttributeOriginImage")));
			((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComText_AttributeAddedValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_AttributeAddedValueTextMeshProUGUI")));
			((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComItem_Attribute_bigAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_Attribute_bigAnimator")));
			((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_UICultivationAttributeGrowthItem = (CultivationAttributeGrowthItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationAttributeGrowthItem>((string)("CultivationAttributeGrowthItem")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
