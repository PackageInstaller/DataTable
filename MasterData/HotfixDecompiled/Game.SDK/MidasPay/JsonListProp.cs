namespace MidasPay
{
	[AttributeUsage(AttributeTargets.Field)]
	public class JsonListProp : Attribute
	{
		public readonly Type ElementType;

		public JsonListProp(Type elementType)
		{
			ElementType = elementType;
		}
	}
}
