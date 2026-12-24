namespace VGame.Model
{
	public struct Evt_UI_CultivationWatchShowItems
	{
		public cfg.Cultivation.ECharacterScheduleType ScheduleType;

		public CultivationWatchTitleData cultivationWatchTitleData;

		public List<ICultivationWatchItemData> cultivationWatchItemDatas;
	}
}
