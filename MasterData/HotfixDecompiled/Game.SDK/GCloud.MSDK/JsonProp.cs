namespace GCloud.MSDK
{
	[AttributeUsage(AttributeTargets.Property)]
	public class JsonProp : Attribute
	{
		public readonly string Name;

		public JsonProp(string name)
		{
			Name = name;
		}
	}
}
