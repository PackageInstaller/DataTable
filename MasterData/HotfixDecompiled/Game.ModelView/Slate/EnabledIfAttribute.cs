namespace Slate
{
	[AttributeUsage(AttributeTargets.Field)]
	public class EnabledIfAttribute : PropertyAttribute
	{
		public readonly string propertyName;

		public readonly int value;

		public EnabledIfAttribute(string propertyName, int value)
		{
			this.propertyName = propertyName;
			this.value = value;
		}
	}
}
