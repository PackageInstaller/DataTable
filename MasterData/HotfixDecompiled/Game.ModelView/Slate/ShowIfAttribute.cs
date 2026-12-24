namespace Slate
{
	[AttributeUsage(AttributeTargets.Field)]
	public class ShowIfAttribute : PropertyAttribute
	{
		public readonly string propertyName;

		public readonly int value;

		public readonly bool readOnly;

		public ShowIfAttribute(string propertyName, int value, bool readOnly = false)
		{
			this.propertyName = propertyName;
			this.value = value;
			this.readOnly = readOnly;
		}
	}
}
