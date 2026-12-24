namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer
{
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class LubanNameAttribute : Attribute
	{
		public readonly string Name;

		public LubanNameAttribute(string name)
		{
			Name = name;
		}
	}
}
