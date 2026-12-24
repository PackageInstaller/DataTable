namespace MidasPay
{
	[AttributeUsage(AttributeTargets.Field)]
	public class JsonProp : Attribute
	{
		public readonly string Name;

		public JsonProp(string name)
		{
			Name = name;
		}
	}
}
