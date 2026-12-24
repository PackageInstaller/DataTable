namespace VGame.Model
{
	public struct Evt_CultivationStoryStageRecord
	{
		public cfg.Cultivation.EScheduleStageType CurrentStage;

		public ICultivationLogicStoryData LogicData;

		public CultivationUnitStoryData UnitData;
	}
}
