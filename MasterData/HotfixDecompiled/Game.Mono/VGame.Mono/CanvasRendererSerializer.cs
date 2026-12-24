namespace VGame.Mono
{
	[Il2CppSetOption(Option.NullChecks, false)]
	public class CanvasRendererSerializer : PrefabSerializerBase
	{
		public CanvasRendererSerializer()
		{
			((PrefabSerializerBase)(this)).SerializerType = (EPrefabSerializerType)(4);
			((PrefabSerializerBase)(this)).ComponentType = (Type)(typeof(CanvasRenderer));
		}

		protected override void OnSerialize(BinaryWriter writer, GameObject obj, List<GameObject> gameObjects)
		{
			CanvasRenderer canvasRenderer = ((GameObject)(obj)).GetComponent<CanvasRenderer>();
			writer.Write(((CanvasRenderer)(canvasRenderer)).cullTransparentMesh);
		}

		public override void DeSerialize(FastBinaryReader reader, GameObject obj, DeSerializeData data)
		{
			int num = 0;
			CanvasRenderer canvasRenderer = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				default:
					canvasRenderer = ((GameObject)(obj)).GetComponent<CanvasRenderer>();
					flag = ((FastBinaryReader)(reader)).ReadBool();
					if (((CanvasRenderer)(canvasRenderer)).cullTransparentMesh != flag)
					{
						break;
					}
					return;
				case 1:
					((CanvasRenderer)(canvasRenderer)).cullTransparentMesh = ((flag ? ((byte)1) : ((byte)0))) != 0;
					return;
				}
				num = 1;
			}
		}
	}
}
