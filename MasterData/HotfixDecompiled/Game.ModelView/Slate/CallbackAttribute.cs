namespace Slate
{
	[AttributeUsage(AttributeTargets.Field)]
	public class CallbackAttribute : PropertyAttribute
	{
		public readonly string methodName;

		public CallbackAttribute(string methodName)
		{
			this.methodName = methodName;
		}
	}
}
