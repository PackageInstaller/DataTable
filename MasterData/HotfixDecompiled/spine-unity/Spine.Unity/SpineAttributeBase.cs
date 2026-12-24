namespace Spine.Unity
{
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
	public abstract class SpineAttributeBase : PropertyAttribute
	{
		public string dataField = "";

		public string startsWith = "";

		public bool includeNone = true;

		public bool fallbackToTextField;

		public bool avoidGenericMenu;
	}
}
