namespace VGame.YIUI.CultivationSchedule
{
	public class Item_SpecialityValue_2Data
	{
		public cfg.Cultivation.ESpecialityType type;

		public int currentLevel;

		public int requiredLevel;

		public bool isRequired;

		public bool isScheduled;

		public Item_SpecialityValue_2Data(cfg.Cultivation.ESpecialityType type, int currentLevel, int requiredLevel, bool isRequired, bool isScheduled)
		{
			this.type = type;
			this.currentLevel = currentLevel;
			this.requiredLevel = requiredLevel;
			this.isRequired = isRequired;
			this.isScheduled = isScheduled;
		}

		public void Update(cfg.Cultivation.ESpecialityType type, int currentLevel, int requiredLevel, bool isRequired, bool isScheduled)
		{
			this.type = type;
			this.currentLevel = currentLevel;
			this.requiredLevel = requiredLevel;
			this.isRequired = isRequired;
			this.isScheduled = isScheduled;
		}
	}
}
