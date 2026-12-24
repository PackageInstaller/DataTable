namespace VGame.Model
{
	public class NightSchedulePartyData : INightScheduleDetailData
	{
		public ENightScheduleType ScheduleType => (ENightScheduleType)3;

		public ENightScheduleCategory ScheduleCategory => (ENightScheduleCategory)(1);

		public int ID => ((NightSchedulePartyData)(this)).EffectID;

		public int EffectID { get; set; }

		public int Pressure { get; set; }
	}
}
