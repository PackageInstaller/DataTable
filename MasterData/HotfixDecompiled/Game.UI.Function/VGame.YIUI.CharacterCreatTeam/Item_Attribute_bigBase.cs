namespace VGame.YIUI.CharacterCreatTeam
{
	public abstract class Item_Attribute_bigBase : BaseComponent
	{
		public const string PkgName = "CharacterCreatTeam";

		public const string ResName = "Item_Attribute_big";

		public const string ResLoadPath = "VGameUI/CharacterCreatTeam/Prefabs/DependentRes/Item_Attribute_big.prefab";

		public Image u_ComImg_AttributeModifiedImage { get; private set; }

		protected sealed override void UIBind()
		{
			((VGame.YIUI.CharacterCreatTeam.Item_Attribute_bigBase)(this)).u_ComImg_AttributeModifiedImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_AttributeModifiedImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
