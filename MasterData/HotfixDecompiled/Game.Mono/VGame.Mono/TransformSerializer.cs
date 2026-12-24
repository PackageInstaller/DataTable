namespace VGame.Mono
{
	[Il2CppSetOption(Option.NullChecks, false)]
	public class TransformSerializer : PrefabSerializerBase
	{
		public TransformSerializer()
		{
			((PrefabSerializerBase)(this)).SerializerType = (EPrefabSerializerType)(ExprUtility.Xor((-2097817526), (-2097817525)));
			((PrefabSerializerBase)(this)).ComponentType = (Type)(typeof(Transform));
		}

		protected override void OnSerialize(BinaryWriter writer, GameObject obj, List<GameObject> gameObjects)
		{
			int num = 0;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				default:
					transform = ((GameObject)(obj)).transform;
					num = ((!(UnityEngine.Object)(((Transform)(transform)).parent) != (UnityEngine.Object)(null)) ? 3 : 2);
					break;
				case 3:
					writer.Write((short)-1);
					goto IL_0069;
				case 2:
					writer.Write((short)gameObjects.IndexOf(((UnityEngine.Component)(((Transform)(transform)).parent)).gameObject));
					goto IL_0069;
				case 1:
					{
						((BinaryWriter)(writer)).Write((((Transform)(transform)).localScale));
						writer.Write(((Transform)(transform)).localRotation.x);
						writer.Write(((Transform)(transform)).localRotation.y);
						writer.Write(((Transform)(transform)).localRotation.z);
						writer.Write(((Transform)(transform)).localRotation.w);
						((BinaryWriter)(writer)).Write((((Transform)(transform)).localPosition));
						return;
					}
					IL_0069:
					num = 1;
					break;
				}
			}
		}

		public override void DeSerialize(FastBinaryReader reader, GameObject obj, DeSerializeData data)
		{
			Transform transform = default;
			int num2 = default;
						goto __obf_state_123_default;
			__obf_state_123_default:
				transform = ((GameObject)(obj)).transform;
				num2 = ((FastBinaryReader)(reader)).ReadInt16();
				if (num2 > -1)
				{
					goto __obf_state_123_1;
				}
				goto IL_003c;
			__obf_state_123_1:
				((PrefabSerializerBase)(this)).SetParentOptimize((Transform)(transform), (Transform)(((GameObject)(data.GameObjectMap[num2])).transform), (((byte)(1))) != 0);
				goto IL_003c;
			__obf_state_123_2:
				{
					((Transform)(transform)).localScale = (((FastBinaryReader)(reader)).ReadVector3());
					((Transform)(transform)).localRotation = (new Quaternion(((FastBinaryReader)(reader)).ReadSingle(), ((FastBinaryReader)(reader)).ReadSingle(), ((FastBinaryReader)(reader)).ReadSingle(), ((FastBinaryReader)(reader)).ReadSingle()));
					((Transform)(transform)).localPosition = (((FastBinaryReader)(reader)).ReadVector3());
					return;
				}
			IL_003c:
				goto __obf_state_123_2;


		}
	}
}
