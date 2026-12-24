namespace VGame.Model
{
	[ComponentOf(typeof(CultivationComponent))]
	[SystemDomainSubComponent(ESystemDomainComponentLifetime.Scoped)]
	public class CultivationArchiveComponent : Entity, IAwake, IReset
	{
		public KeyedList<CultivationCalendarDateData, int> CalendarDates;

		public List<int> MatchSchedules;
	}
}
