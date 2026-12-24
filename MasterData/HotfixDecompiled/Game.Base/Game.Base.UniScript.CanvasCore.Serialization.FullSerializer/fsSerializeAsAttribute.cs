namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer
{
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class fsSerializeAsAttribute : Attribute
	{
		public readonly string Name;

		public fsSerializeAsAttribute(string name)
		{
			Name = name;
		}
	}
}
