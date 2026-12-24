namespace Slate
{
	[AttributeUsage(AttributeTargets.Class)]
	public class NameAttribute : Attribute
	{
		public readonly string name;

		public NameAttribute(string name)
		{
			this.name = name;
		}
	}
}
