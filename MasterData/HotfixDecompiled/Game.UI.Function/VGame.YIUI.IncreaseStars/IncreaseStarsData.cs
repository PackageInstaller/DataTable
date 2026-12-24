namespace VGame.YIUI.IncreaseStars
{
	public class IncreaseStarsData
	{
		public int IP;

		public int Lv;

		public readonly List<IncreaseMedalData> MedalDatas = new List<IncreaseMedalData>();

		public readonly List<IncreaseGrowthData> GrowthDatas = new List<IncreaseGrowthData>();

		public List<IncreaseMaterialData> MaterialDatas;

		public int StyleId;

		public List<cfg.Cultivation.CCultivationStatus> StatusDatas;
	}
}
