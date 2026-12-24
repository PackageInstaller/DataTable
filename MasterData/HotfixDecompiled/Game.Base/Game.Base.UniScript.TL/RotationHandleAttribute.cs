namespace Game.Base.UniScript.TL
{
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	public class RotationHandleAttribute : Attribute
	{
		public readonly string positionPropertyName;

		public RotationHandleAttribute(string positionPropertyName)
		{
			this.positionPropertyName = positionPropertyName;
		}
	}
}
