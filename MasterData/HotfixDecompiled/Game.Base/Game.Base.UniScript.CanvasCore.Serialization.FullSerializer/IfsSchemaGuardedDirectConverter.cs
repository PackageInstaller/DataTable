namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer
{
	public interface IfsSchemaGuardedDirectConverter
	{
		bool IsSchemaCompatible(Type storageType, out string reason);
	}
}
