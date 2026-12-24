namespace VGame.Model
{
	public struct Evt_CultivationUnitStoryRequestEnd
	{
		public cfg.Cultivation.EScheduleStageType CurrentStage;

		public ICultivationLogicStoryData LogicData;

		public CultivationUnitStoryData UnitData;

		public ETTask<bool> RequestTask;
	}
}
