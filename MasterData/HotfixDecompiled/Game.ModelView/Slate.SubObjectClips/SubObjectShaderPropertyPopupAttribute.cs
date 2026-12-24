namespace Slate.SubObjectClips
{
	[AttributeUsage(AttributeTargets.Field)]
	public class SubObjectShaderPropertyPopupAttribute : PropertyAttribute
	{
		public readonly System.Type propertyType;

		public SubObjectShaderPropertyPopupAttribute()
		{
		}

		public SubObjectShaderPropertyPopupAttribute(System.Type propertyType)
		{
			this.propertyType = propertyType;
		}
	}
}
