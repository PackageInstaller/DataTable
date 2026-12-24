namespace Slate
{
	[AttributeUsage(AttributeTargets.Field)]
	public class ShaderPropertyPopupAttribute : PropertyAttribute
	{
		public readonly System.Type propertyType;

		public ShaderPropertyPopupAttribute()
		{
		}

		public ShaderPropertyPopupAttribute(System.Type propertyType)
		{
			this.propertyType = propertyType;
		}
	}
}
