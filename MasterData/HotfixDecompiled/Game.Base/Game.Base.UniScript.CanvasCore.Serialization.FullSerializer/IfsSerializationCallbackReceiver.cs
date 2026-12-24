namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer
{
	public interface IfsSerializationCallbackReceiver
	{
		void OnBeforeSerialize();

		void OnAfterDeserialize();
	}
}
