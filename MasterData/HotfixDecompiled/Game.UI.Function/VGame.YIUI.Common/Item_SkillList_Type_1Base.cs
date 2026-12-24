namespace VGame.YIUI.Common
{
	public abstract class Item_SkillList_Type_1Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_SkillList_Type_1";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_SkillList_Type_1.prefab";

		public YIUIPrefabSlot u_ComSlot_Item_LogicSkill_2YIUIPrefabSlot { get; private set; }

		public Item_LogicSkill_2 u_UISlot_Item_LogicSkill_2 { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SkillList_Type_1Base)(this)).u_ComSlot_Item_LogicSkill_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Item_LogicSkill_2YIUIPrefabSlot")));
			((Item_SkillList_Type_1Base)(this)).u_UISlot_Item_LogicSkill_2 = (Item_LogicSkill_2)(YIUIFactory.InstantiateResetToFullScreen<Item_LogicSkill_2>((RectTransform)(((Item_SkillList_Type_1Base)(this)).u_ComSlot_Item_LogicSkill_2YIUIPrefabSlot.rectTransform)));
			((Item_SkillList_Type_1Base)(this)).u_ComSlot_Item_LogicSkill_2YIUIPrefabSlot.rumTimeChildUIBase = ((Item_SkillList_Type_1Base)(this)).u_UISlot_Item_LogicSkill_2;
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
