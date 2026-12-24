namespace VGame.YIUI.CultivationDaySettlement
{
	public class DaySettlementData
	{
		public int storyCharacterId;

		public cfg.ip_character.IPCharacterEnum ip;

		public string name;

		public int pressureBefore;

		public int pressureLimitBefore;

		public int pressureAfter;

		public int pressureLimitAfter;

		public int willpower;

		public int logic;

		public int perception;

		public int willpowerGrowth;

		public int logicGrowth;

		public int perceptionGrowth;

		public int liveId;

		public bool liveGreatSuccess;

		public int trainingId;

		public bool trainingGreatSuccess;

		public int restId;

		public int dateId;

		public List<CultivationCharacterStatusData> NewStatuses;

		public List<CNumericSkill> NewSkills;
	}
}
