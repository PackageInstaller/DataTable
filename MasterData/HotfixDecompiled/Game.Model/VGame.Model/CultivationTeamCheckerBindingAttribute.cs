namespace VGame.Model
{
	[AttributeUsage(AttributeTargets.Class)]
	public class CultivationTeamCheckerBindingAttribute : BaseAttribute
	{
		public ECultivationTeamPropertyType PropertyType { get; }

		public CultivationTeamCheckerBindingAttribute(ECultivationTeamPropertyType type)
		{
			PropertyType = type;
		}
	}
}
