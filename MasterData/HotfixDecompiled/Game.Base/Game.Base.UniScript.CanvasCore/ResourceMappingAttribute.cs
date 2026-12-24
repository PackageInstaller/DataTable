namespace Game.Base.UniScript.CanvasCore
{
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	public class ResourceMappingAttribute : Attribute
	{
		public EResourceMappingType mappingType;

		public int dataType;

		public ResourceMappingAttribute(EResourceMappingType type, int dt = 0)
		{
			mappingType = type;
			dataType = dt;
		}
	}
}
