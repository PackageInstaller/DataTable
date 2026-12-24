namespace VGame.Mono
{
	[Il2CppSetOption(Option.NullChecks, false)]
	public class CanvasSerializer : PrefabSerializerDelayBindReference<Canvas>
	{
		public CanvasSerializer()
		{
			((PrefabSerializerBase)(this)).SerializerType = (EPrefabSerializerType)(3);
		}

		protected override void OnSerialize(BinaryWriter writer, GameObject obj, List<GameObject> gameObjects)
		{
			Canvas canvas = ((GameObject)(obj)).GetComponent<Canvas>();
			UnityEngine.Object[] array = new UnityEngine.Object[1];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((Canvas)(canvas)).worldCamera;
			((PrefabSerializerDelayBindReference<Canvas>)(this)).SerializeReference((BinaryWriter)(writer), (List<GameObject>)(gameObjects), (array));
			writer.Write((byte)((Canvas)(canvas)).renderMode);
			writer.Write(((Canvas)(canvas)).planeDistance);
			writer.Write(((Canvas)(canvas)).pixelPerfect);
			writer.Write(((Canvas)(canvas)).overrideSorting);
			writer.Write(((Canvas)(canvas)).overridePixelPerfect);
			writer.Write(((Canvas)(canvas)).normalizedSortingGridSize);
			writer.Write((byte)((Canvas)(canvas)).additionalShaderChannels);
			writer.Write(((Canvas)(canvas)).sortingLayerID);
			writer.Write(((Canvas)(canvas)).sortingOrder);
			writer.Write(((Canvas)(canvas)).targetDisplay);
			writer.Write(((Behaviour)(canvas)).enabled);
		}

		public override void DeSerialize(FastBinaryReader reader, GameObject obj, DeSerializeData data)
		{
			Canvas canvas = ((GameObject)(obj)).GetComponent<Canvas>();
			((PrefabSerializerDelayBindReference<Canvas>)(this)).ReadReferences((Canvas)(canvas), (FastBinaryReader)(reader), (DeSerializeData)(data));
			((Canvas)(canvas)).renderMode = (RenderMode)(((FastBinaryReader)(reader)).ReadByte());
			((Canvas)(canvas)).planeDistance = (((FastBinaryReader)(reader)).ReadSingle());
			((Canvas)(canvas)).pixelPerfect = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			bool flag = ((FastBinaryReader)(reader)).ReadBool();
			((Canvas)(canvas)).overrideSorting = ((flag ? ((byte)1) : ((byte)0))) != 0;
			((Canvas)(canvas)).overridePixelPerfect = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((Canvas)(canvas)).normalizedSortingGridSize = (((FastBinaryReader)(reader)).ReadSingle());
			((Canvas)(canvas)).additionalShaderChannels = (AdditionalCanvasShaderChannels)(((FastBinaryReader)(reader)).ReadByte());
			((Canvas)(canvas)).sortingLayerID = (((FastBinaryReader)(reader)).ReadInt());
			((Canvas)(canvas)).sortingOrder = (((FastBinaryReader)(reader)).ReadInt());
			((Canvas)(canvas)).targetDisplay = (((FastBinaryReader)(reader)).ReadInt());
			((Behaviour)(canvas)).enabled = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		protected override void DelayBindReference(Canvas obj, DelayBindReferenceDatas referenceDatas, DeSerializeData data)
		{
			((PrefabSerializerDelayBindReference<Canvas>)(this)).DelayBindReference((Canvas)(obj), (PrefabSerializerDelayBindReference<Canvas>.DelayBindReferenceDatas)(referenceDatas), (DeSerializeData)(data));
			((Canvas)(obj)).worldCamera = (Camera)(((PrefabSerializerDelayBindReference<Canvas>)(this)).DeSerializeNextComponent<Camera>((PrefabSerializerDelayBindReference<Canvas>.DelayBindReferenceDatas)(referenceDatas), (DeSerializeData)(data)));
		}

		protected override void OnRelease(UnityEngine.Component component)
		{
			((Behaviour)((Canvas)component)).enabled = (((byte)(0))) != 0;
		}
	}
}
