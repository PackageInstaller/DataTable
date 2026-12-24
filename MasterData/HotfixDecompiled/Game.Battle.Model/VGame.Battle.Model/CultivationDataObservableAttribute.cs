namespace VGame.Battle.Model
{
	[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
	public class CultivationDataObservableAttribute : System.Attribute
	{
		public string DisplayName { get; }

		public CultivationDataObservableAttribute(string displayName = null)
		{
			DisplayName = displayName;
		}
	}
}
