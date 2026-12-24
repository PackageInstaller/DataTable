namespace VGame.Model.MyIdol
{
	[ComponentOf(typeof(SystemDomainComponent))]
	[SystemDomainMainComponent(ESystemDomainType.MyIdol)]
	public class MyIdolComponent : Entity, IAwake, IReset
	{
		public const string Module = "MyIdol";

		public const int SupportLetterItemID = 1002000002;

		public int WeekClearDay;

		public int WeekClearHour;

		public int WeekClearMin;

		public List<FollowIdolData> FollowedIdols;
	}
}
