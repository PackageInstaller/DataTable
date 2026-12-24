namespace VGame.Model
{
	public class CultivationScheduleWatchCharacterStepResultData
	{
		public cfg.Cultivation.ECharacterScheduleType ScheduleType;

		public int ScheduleID;

		public bool GreatSuccess;

		public int Pressure;

		public Dictionary<int, int> Attributes;

		public Dictionary<int, int> ExtraAttributes;
	}
}
