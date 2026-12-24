namespace VGame.Mono
{
	[Il2CppSetOption(Option.NullChecks, false)]
	public class CameraSerializer : PrefabSerializerBase
	{
		public CameraSerializer()
		{
			((PrefabSerializerBase)(this)).SerializerType = (EPrefabSerializerType)(7);
			((PrefabSerializerBase)(this)).ComponentType = (Type)(typeof(Camera));
		}

		protected override void OnSerialize(BinaryWriter writer, GameObject obj, List<GameObject> gameObjects)
		{
			Camera camera = ((GameObject)(obj)).GetComponent<Camera>();
			UniversalAdditionalCameraData universalAdditionalCameraData = ((Camera)(camera)).GetUniversalAdditionalCameraData();
			writer.Write((byte)((UniversalAdditionalCameraData)(universalAdditionalCameraData)).renderType);
			writer.Write(((Camera)(camera)).orthographic);
			writer.Write(((Camera)(camera)).fieldOfView);
			writer.Write(((Camera)(camera)).nearClipPlane);
			writer.Write(((Camera)(camera)).farClipPlane);
			writer.Write(((UniversalAdditionalCameraData)(universalAdditionalCameraData)).renderPostProcessing);
			writer.Write(((UniversalAdditionalCameraData)(universalAdditionalCameraData)).renderShadows);
			writer.Write(((Camera)(camera)).cullingMask);
			((BinaryWriter)(writer)).Write((((Camera)(camera)).backgroundColor));
			writer.Write(((Behaviour)(camera)).enabled);
		}

		public override void DeSerialize(FastBinaryReader reader, GameObject obj, DeSerializeData data)
		{
			Camera camera = ((GameObject)(obj)).GetComponent<Camera>();
			UniversalAdditionalCameraData universalAdditionalCameraData = ((Camera)(camera)).GetUniversalAdditionalCameraData();
			((UniversalAdditionalCameraData)(universalAdditionalCameraData)).renderType = (CameraRenderType)(((FastBinaryReader)(reader)).ReadByte());
			((Camera)(camera)).orthographic = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((Camera)(camera)).fieldOfView = (((FastBinaryReader)(reader)).ReadSingle());
			((Camera)(camera)).nearClipPlane = (((FastBinaryReader)(reader)).ReadSingle());
			((Camera)(camera)).farClipPlane = (((FastBinaryReader)(reader)).ReadSingle());
			((UniversalAdditionalCameraData)(universalAdditionalCameraData)).renderPostProcessing = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((UniversalAdditionalCameraData)(universalAdditionalCameraData)).renderShadows = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((Camera)(camera)).cullingMask = (((FastBinaryReader)(reader)).ReadInt());
			((Camera)(camera)).backgroundColor = (((FastBinaryReader)(reader)).ReadColor());
			((Behaviour)(camera)).enabled = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}
	}
}
