namespace Game.Base.UniScript.CanvasCore.Serialization
{
	public interface ISerializedMethodBaseInfo : ISerializedReflectedInfo, IfsSerializationCallbackReceiver
	{
		MethodBase GetMethodBase();

		bool HasChanged();
	}
}
