namespace Slate
{
	[AttributeUsage(AttributeTargets.Field)]
	public class HelpBoxAttribute : PropertyAttribute
	{
		public readonly string text;

		public HelpBoxAttribute(string text)
		{
			this.text = text;
		}
	}
}
