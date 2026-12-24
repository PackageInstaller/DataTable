namespace VGame.Model
{
	public interface INightScheduleDetailData
	{
		ENightScheduleType ScheduleType { get; }

		ENightScheduleCategory ScheduleCategory { get; }

		int ID { get; }
	}
}
