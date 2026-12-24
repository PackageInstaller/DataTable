namespace VGame.RenderCore
{
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class RenderEnvironmentGroupAttribute : PropertyAttribute
	{
		public readonly string Name;

		public RenderEnvironmentGroupAttribute(string name)
		{
			Name = name;
		}
	}
}
