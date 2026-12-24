namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
	public sealed class fsObjectAttribute : Attribute
	{
		public Type Converter;

		public Type Processor;
	}
}
