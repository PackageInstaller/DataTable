namespace Slate
{
	[AttributeUsage(AttributeTargets.Class)]
	public class AttachableAttribute : Attribute
	{
		public readonly System.Type[] types;

		public AttachableAttribute(params System.Type[] types)
		{
			this.types = types;
		}
	}
}
