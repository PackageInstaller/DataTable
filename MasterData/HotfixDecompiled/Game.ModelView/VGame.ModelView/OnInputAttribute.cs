namespace VGame.ModelView
{
	[MeansImplicitUse]
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public sealed class OnInputAttribute : Attribute
	{
		public readonly UIInputTypeEnum inputType;

		public float Cd;

		public object[] Param;

		public OnInputAttribute(UIInputTypeEnum inputType, float cd = 0f, params object[] lst)
		{
			this.inputType = inputType;
			Param = lst;
			Cd = cd;
		}
	}
}
