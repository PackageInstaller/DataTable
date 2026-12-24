namespace VGame.YIUI.BattleStatistics
{
	public abstract class BattleStatisticsCharacterSkillGroupBase : BaseComponent
	{
		public enum ESwitchStatus
		{
			Normal,
			Empty
		}

		public const string PkgName = "BattleStatistics";

		public const string ResName = "BattleStatisticsCharacterSkillGroup";

		public const string ResLoadPath = "VGameUI/BattleStatistics/Prefabs/BattleStatisticsCharacterSkillGroup.prefab";

		public UIAnimationAdapter u_ComBattleStatisticsCharacterSkillGroupUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComSwitchStatus { get; private set; }

		public YIUIMultipleElementAnimEvent u_ComLoopScrollHorizontalYIUIMultipleElementAnimEvent { get; private set; }

		public YIUIMatchUIElementSlot u_ComContentYIUIMatchUIElementSlot { get; private set; }

		public BattleStatisticsCharacterItem u_UIBattleStatisticsCharacterItem { get; private set; }

		public Item_SkillBar_Skill u_UIItem_SkillBar_Skill { get; private set; }

		public Item_SkillBar_Skill u_UIItem_SkillBar_Skill_1 { get; private set; }

		public Item_SkillBar_Skill u_UIItem_SkillBar_Skill_2 { get; private set; }

		public Item_SkillBar_Skill u_UIItem_SkillBar_Skill_3 { get; private set; }

		public BattleStatisticsBuffTokenGroup u_UIBattleStatisticsBuffTokenGroup { get; private set; }

		public List<Item_SkillBar_Skill> Item_SkillBar_SkillList { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleStatisticsCharacterSkillGroupBase)(this)).u_ComBattleStatisticsCharacterSkillGroupUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComBattleStatisticsCharacterSkillGroupUIAnimationAdapter")));
			((BattleStatisticsCharacterSkillGroupBase)(this)).u_ComSwitchStatus = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSwitchStatus")));
			((BattleStatisticsCharacterSkillGroupBase)(this)).u_ComLoopScrollHorizontalYIUIMultipleElementAnimEvent = (YIUIMultipleElementAnimEvent)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMultipleElementAnimEvent>((string)("u_ComLoopScrollHorizontalYIUIMultipleElementAnimEvent")));
			((BattleStatisticsCharacterSkillGroupBase)(this)).u_ComContentYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComContentYIUIMatchUIElementSlot")));
			((BattleStatisticsCharacterSkillGroupBase)(this)).u_UIBattleStatisticsCharacterItem = (BattleStatisticsCharacterItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<BattleStatisticsCharacterItem>((string)("BattleStatisticsCharacterItem")));
			((BattleStatisticsCharacterSkillGroupBase)(this)).u_UIItem_SkillBar_Skill = (Item_SkillBar_Skill)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_SkillBar_Skill>((string)("Item_SkillBar_Skill")));
			((BattleStatisticsCharacterSkillGroupBase)(this)).u_UIItem_SkillBar_Skill_1 = (Item_SkillBar_Skill)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_SkillBar_Skill>((string)("Item_SkillBar_Skill_1")));
			((BattleStatisticsCharacterSkillGroupBase)(this)).u_UIItem_SkillBar_Skill_2 = (Item_SkillBar_Skill)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_SkillBar_Skill>((string)("Item_SkillBar_Skill_2")));
			((BattleStatisticsCharacterSkillGroupBase)(this)).u_UIItem_SkillBar_Skill_3 = (Item_SkillBar_Skill)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_SkillBar_Skill>((string)("Item_SkillBar_Skill_3")));
			((BattleStatisticsCharacterSkillGroupBase)(this)).u_UIBattleStatisticsBuffTokenGroup = (BattleStatisticsBuffTokenGroup)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<BattleStatisticsBuffTokenGroup>((string)("BattleStatisticsBuffTokenGroup")));
			((BattleStatisticsCharacterSkillGroupBase)(this)).Item_SkillBar_SkillList = (List<Item_SkillBar_Skill>)(new List<Item_SkillBar_Skill>(4)
			{
				((BattleStatisticsCharacterSkillGroupBase)(this)).u_UIItem_SkillBar_Skill,
				((BattleStatisticsCharacterSkillGroupBase)(this)).u_UIItem_SkillBar_Skill_1,
				((BattleStatisticsCharacterSkillGroupBase)(this)).u_UIItem_SkillBar_Skill_2,
				((BattleStatisticsCharacterSkillGroupBase)(this)).u_UIItem_SkillBar_Skill_3
			});
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateSwitchStatus(ESwitchStatus stateEnum)
		{
			((UIStateBinder)(((BattleStatisticsCharacterSkillGroupBase)(this)).u_ComSwitchStatus)).ApplyState(((int)stateEnum));
		}
	}
}
