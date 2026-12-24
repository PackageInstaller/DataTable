namespace VGame.YIUI.IncreaseStars
{
	public class IncreaseGrowthData
	{
		public int OriginValue;

		public int CurrentValue;

		public cfg.Cultivation.EAttributeType AttributeType;

		public int AddValue => CurrentValue - OriginValue;
	}
}
