namespace VGame.ModelView
{
	[MeansImplicitUse]
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public sealed class OnUIClicked : Attribute
	{
		public readonly string Name;

		public object[] Param;

		public OnUIClicked(string name, params object[] lst)
		{
			Name = name;
			Param = lst;
		}
	}
}
