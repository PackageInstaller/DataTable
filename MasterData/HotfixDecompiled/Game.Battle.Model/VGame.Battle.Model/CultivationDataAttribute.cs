namespace VGame.Battle.Model
{
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
	public class CultivationDataAttribute : System.Attribute
	{
		public string Group { get; }

		public string Tag { get; }

		public CultivationDataAttribute(string group = null, string tag = null)
		{
			Group = group;
			Tag = tag;
		}
	}
}
