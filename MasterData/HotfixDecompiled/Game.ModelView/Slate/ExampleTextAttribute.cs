namespace Slate
{
	[AttributeUsage(AttributeTargets.Field)]
	public class ExampleTextAttribute : PropertyAttribute
	{
		public readonly string text;

		public ExampleTextAttribute(string text)
		{
			this.text = text;
		}
	}
}
