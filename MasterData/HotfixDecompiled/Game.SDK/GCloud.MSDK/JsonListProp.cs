namespace GCloud.MSDK
{
	[AttributeUsage(AttributeTargets.Property)]
	public class JsonListProp : Attribute
	{
		public readonly Type ElementType;

		public JsonListProp(Type elementType)
		{
			ElementType = elementType;
		}
	}
}
