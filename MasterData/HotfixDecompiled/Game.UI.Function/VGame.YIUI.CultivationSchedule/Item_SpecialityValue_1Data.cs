namespace VGame.YIUI.CultivationSchedule
{
	public class Item_SpecialityValue_1Data
	{
		public cfg.Cultivation.ESpecialityType type;

		public bool isActive;

		public int num;

		public Item_SpecialityValue_1Data(cfg.Cultivation.ESpecialityType type, bool isActive, int num)
		{
			this.type = type;
			this.isActive = isActive;
			this.num = num;
		}

		public void Update(cfg.Cultivation.ESpecialityType type, bool isActive, int num)
		{
			this.type = type;
			this.isActive = isActive;
			this.num = num;
		}
	}
}
