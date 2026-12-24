namespace VGame.Model
{
	public struct CultivationStageSwitchContext
	{
		public cfg.Cultivation.EScheduleStageEnterType EnterType;

		public int ScriptID;

		public int PrevScheduleID;

		public int NextScheduleID;

		public cfg.Cultivation.EScheduleStageType PrevStageType;

		public cfg.Cultivation.EScheduleStageType NextStageType;
	}
}
