namespace VGame.FunctionView
{
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class TagLogicAttribute : System.Attribute
	{
		public readonly string LogicName;

		public TagLogicAttribute(string logicName)
		{
			LogicName = logicName;
		}
	}
}
