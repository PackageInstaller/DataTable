namespace VGame.Battle.Model.EventDef
{
	public struct Evt_MacroBattleSkillUISwitch
	{
		public Unit unit;

		public int UnitId;

		public int skillId;

		public int skillLv;

		public BattleSkillType skillType;

		public bool show;

		public int showState;

		public int highlightSkillId;

		public int highlightSkillLv;

		public bool isStrategyTips;
	}
}
