namespace VGame.YIUI.Common
{
	public abstract class Item_SkillList_Type_2Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_SkillList_Type_2";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_SkillList_Type_2.prefab";

		public YIUIPrefabSlot u_ComSlot_Item_SkillCardYIUIPrefabSlot { get; private set; }

		public Item_SkillCard_2 u_UISlot_Item_SkillCard { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SkillList_Type_2Base)(this)).u_ComSlot_Item_SkillCardYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Item_SkillCardYIUIPrefabSlot")));
			((Item_SkillList_Type_2Base)(this)).u_UISlot_Item_SkillCard = (Item_SkillCard_2)(YIUIFactory.InstantiateResetToFullScreen<Item_SkillCard_2>((RectTransform)(((Item_SkillList_Type_2Base)(this)).u_ComSlot_Item_SkillCardYIUIPrefabSlot.rectTransform)));
			((Item_SkillList_Type_2Base)(this)).u_ComSlot_Item_SkillCardYIUIPrefabSlot.rumTimeChildUIBase = ((Item_SkillList_Type_2Base)(this)).u_UISlot_Item_SkillCard;
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
