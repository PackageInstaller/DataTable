namespace VGame.YIUI.Common
{
	public struct Item_AwardData(string dataName, string icon, EItemQualityType dataQuality)
	{
		public string Name = dataName;

		public string Icon = icon;

		public EItemQualityType BG = dataQuality;
	}
}
