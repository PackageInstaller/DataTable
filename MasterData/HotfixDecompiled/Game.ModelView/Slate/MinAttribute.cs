namespace Slate
{
	[AttributeUsage(AttributeTargets.Field)]
	public class MinAttribute : PropertyAttribute
	{
		public readonly float min;

		public MinAttribute(float min)
		{
			this.min = min;
		}
	}
}
