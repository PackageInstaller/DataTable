namespace VGame.Mono
{
	[Il2CppSetOption(Option.NullChecks, false)]
	public class RectTransformSerializer : PrefabSerializerBase
	{
		public RectTransformSerializer()
		{
			((PrefabSerializerBase)(this)).SerializerType = (EPrefabSerializerType)(2);
			((PrefabSerializerBase)(this)).ComponentType = (Type)(typeof(RectTransform));
		}

		protected override void OnSerialize(BinaryWriter writer, GameObject obj, List<GameObject> gameObjects)
		{
			int num = 3;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					writer.Write((short)gameObjects.IndexOf(((UnityEngine.Component)(((Transform)(rectTransform)).parent)).gameObject));
					goto IL_0052;
				default:
					rectTransform = ((GameObject)(obj)).GetComponent<RectTransform>();
					num = ((!(UnityEngine.Object)(((Transform)(rectTransform)).parent) != (UnityEngine.Object)(null)) ? 2 : 1);
					break;
				case 2:
					writer.Write((short)-1);
					goto IL_0052;
				case 0:
					{
						((BinaryWriter)(writer)).Write((((Transform)(rectTransform)).localScale));
						writer.Write(((Transform)(rectTransform)).localRotation.x);
						writer.Write(((Transform)(rectTransform)).localRotation.y);
						writer.Write(((Transform)(rectTransform)).localRotation.z);
						writer.Write(((Transform)(rectTransform)).localRotation.w);
						((BinaryWriter)(writer)).Write((((Transform)(rectTransform)).localPosition));
						((BinaryWriter)(writer)).Write((((RectTransform)(rectTransform)).pivot));
						((BinaryWriter)(writer)).Write((((RectTransform)(rectTransform)).anchorMin));
						((BinaryWriter)(writer)).Write((((RectTransform)(rectTransform)).anchorMax));
						((BinaryWriter)(writer)).Write((((RectTransform)(rectTransform)).sizeDelta));
						((BinaryWriter)(writer)).Write((((RectTransform)(rectTransform)).anchoredPosition));
						return;
					}
					IL_0052:
					num = 0;
					break;
				}
			}
		}

		public override void DeSerialize(FastBinaryReader reader, GameObject obj, DeSerializeData data)
		{
			RectTransform rectTransform = default;
			int num2 = default;
						goto __obf_state_124_default;
			__obf_state_124_default:
				rectTransform = ((GameObject)(obj)).GetComponent<RectTransform>();
				num2 = ((FastBinaryReader)(reader)).ReadInt16();
				if (num2 > -1)
				{
					goto __obf_state_124_1;
				}
				goto IL_001a;
			__obf_state_124_1:
				((PrefabSerializerBase)(this)).SetParentOptimize((Transform)(rectTransform), (Transform)(((GameObject)(data.GameObjectMap[num2])).transform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_001a;
			__obf_state_124_0:
				{
					((Transform)(rectTransform)).localScale = (((FastBinaryReader)(reader)).ReadVector3());
					((Transform)(rectTransform)).localRotation = (new Quaternion(((FastBinaryReader)(reader)).ReadSingle(), ((FastBinaryReader)(reader)).ReadSingle(), ((FastBinaryReader)(reader)).ReadSingle(), ((FastBinaryReader)(reader)).ReadSingle()));
					((Transform)(rectTransform)).localPosition = (((FastBinaryReader)(reader)).ReadVector3());
					((RectTransform)(rectTransform)).pivot = (((FastBinaryReader)(reader)).ReadVector2());
					((RectTransform)(rectTransform)).anchorMin = (((FastBinaryReader)(reader)).ReadVector2());
					((RectTransform)(rectTransform)).anchorMax = (((FastBinaryReader)(reader)).ReadVector2());
					((RectTransform)(rectTransform)).sizeDelta = (((FastBinaryReader)(reader)).ReadVector2());
					((RectTransform)(rectTransform)).anchoredPosition = (((FastBinaryReader)(reader)).ReadVector2());
					return;
				}
			IL_001a:
				goto __obf_state_124_0;


		}
	}
}
