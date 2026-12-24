namespace VGame.Model
{
	public class NightScheduleEmotionData : INightScheduleDetailData
	{
		public int BeforePressure;

		public int ChangePressure;

		public int MaxPressure;

		public int StoryCharacterID;

		public string Name;

		public cfg.ip_character.IPCharacterEnum CharacterIP;

		public ENightScheduleType ScheduleType => (ENightScheduleType)(1);

		public ENightScheduleCategory ScheduleCategory => (ENightScheduleCategory)(0);

		public int ID => StoryCharacterID;

		public int AfterPressure => Math.Max(ExprUtility.Subtract((BeforePressure), (ChangePressure)), ExprUtility.Multiply((-1691519837), (0)));
	}
}
