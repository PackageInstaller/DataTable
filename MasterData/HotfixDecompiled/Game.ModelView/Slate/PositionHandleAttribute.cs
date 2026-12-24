namespace Slate
{
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	public class PositionHandleAttribute : Attribute
	{
		public readonly string rotationPropertyName;

		public PositionHandleAttribute()
		{
		}

		public PositionHandleAttribute(string rotationPropertyName)
		{
			this.rotationPropertyName = rotationPropertyName;
		}
	}
}
