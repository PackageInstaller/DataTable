namespace VGame.Model
{
	public struct CultivateStageSwitchResult
	{
		public int ScheduleID;

		public cfg.Cultivation.EScheduleStageType StageType;

		public ICultivationScheduleStage ScheduleStage;
	}
}
