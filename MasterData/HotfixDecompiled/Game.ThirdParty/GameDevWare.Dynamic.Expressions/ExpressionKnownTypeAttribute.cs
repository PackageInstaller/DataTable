namespace GameDevWare.Dynamic.Expressions
{
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class ExpressionKnownTypeAttribute : Attribute
	{
		public Type Type { get; private set; }

		public ExpressionKnownTypeAttribute(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			Type = type;
		}
	}
}
