namespace Game.Base.UniScript.CanvasCore.Serialization
{
	public interface ISerializedReflectedInfo : IfsSerializationCallbackReceiver
	{
		MemberInfo AsMemberInfo();

		string AsString();
	}
}
