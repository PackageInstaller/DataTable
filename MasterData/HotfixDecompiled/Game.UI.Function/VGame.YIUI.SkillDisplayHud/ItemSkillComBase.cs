namespace VGame.YIUI.SkillDisplayHud
{
	public abstract class ItemSkillComBase : BaseComponent
	{
		public const string PkgName = "SkillDisplayHud";

		public const string ResName = "ItemSkillCom";

		public const string ResLoadPath = "VGameUI/SkillDisplayHud/Prefabs/DependentRes/Item/ItemSkillCom.prefab";

		public PressBtn u_ComSkill_btnPressBtn { get; private set; }

		public Item_SkillClickTipsRight u_UIItem_SkillClickTipsRight { get; private set; }

		public Item_SkillClickTips u_UIItem_SkillClickTips { get; private set; }

		public Item_Skill u_UIItem_Skill { get; private set; }

		protected sealed override void UIBind()
		{
			((ItemSkillComBase)(this)).u_ComSkill_btnPressBtn = (PressBtn)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<PressBtn>((string)("u_ComSkill_btnPressBtn")));
			((ItemSkillComBase)(this)).u_UIItem_SkillClickTipsRight = (Item_SkillClickTipsRight)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_SkillClickTipsRight>((string)("Item_SkillClickTipsRight")));
			((ItemSkillComBase)(this)).u_UIItem_SkillClickTips = (Item_SkillClickTips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_SkillClickTips>((string)("Item_SkillClickTips")));
			((ItemSkillComBase)(this)).u_UIItem_Skill = (Item_Skill)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Skill>((string)("Item_Skill")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
