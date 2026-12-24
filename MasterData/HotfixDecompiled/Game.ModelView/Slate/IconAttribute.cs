namespace Slate
{
	[AttributeUsage(AttributeTargets.Class)]
	public class IconAttribute : Attribute
	{
		public readonly string iconName;

		public readonly System.Type fromType;

		public IconAttribute(string iconName)
		{
			this.iconName = iconName;
		}

		public IconAttribute(System.Type fromType)
		{
			this.fromType = fromType;
		}
	}
}
