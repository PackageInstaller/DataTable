namespace Game.Base.UniScript.CanvasCore.Design
{
	[AttributeUsage(AttributeTargets.Class)]
	[Conditional("UNITY_EDITOR")]
	public class GenerateByAttribute : Attribute
	{
		private Type type;

		public GenerateByAttribute(Type type)
		{
			this.type = type;
		}
	}
}
