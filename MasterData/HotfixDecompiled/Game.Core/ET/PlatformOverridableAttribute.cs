namespace ET
{
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class PlatformOverridableAttribute : PropertyAttribute
	{
		public PlatformOverridableAttribute()
		{
			order = -100;
		}
	}
}
