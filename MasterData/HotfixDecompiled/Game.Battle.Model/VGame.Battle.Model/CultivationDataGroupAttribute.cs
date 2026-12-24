namespace VGame.Battle.Model
{
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
	public class CultivationDataGroupAttribute : System.Attribute
	{
		public string Group { get; }

		public string Tag { get; }

		public CultivationDataGroupAttribute(string group = null, string tag = null)
		{
			Group = group;
			Tag = tag;
		}
	}
}
