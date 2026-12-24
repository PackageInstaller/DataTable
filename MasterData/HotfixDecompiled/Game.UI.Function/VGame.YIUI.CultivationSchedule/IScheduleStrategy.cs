namespace VGame.YIUI.CultivationSchedule
{
	public interface IScheduleStrategy
	{
		void Update();

		void UpdateEntryState();

		void OnClickAction();
	}
}
