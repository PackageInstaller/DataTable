namespace VGame.Mono
{
	[Il2CppSetOption(Option.NullChecks, false)]
	public class GameObjectSerializer : PrefabSerializerBase
	{
		public GameObjectSerializer()
		{
			((PrefabSerializerBase)(this)).SerializerType = (EPrefabSerializerType)(0);
			((PrefabSerializerBase)(this)).ComponentType = (Type)(typeof(GameObject));
		}

		protected unsafe override void OnSerialize(BinaryWriter writer, GameObject obj, List<GameObject> gameObjects)
		{
			ComponentMask componentMask = PrefabSerializeManager.GetComponentsTypeId((((GameObject)(obj)).GetComponents<UnityEngine.Component>()), (((byte)(0))) != 0);
			((ComponentMask*)((nint)(&componentMask)))->Serialize((BinaryWriter)(writer));
			writer.Write(gameObjects.IndexOf(obj));
			((BinaryWriter)(writer)).WriteStrEncryption((string)(((UnityEngine.Object)(obj)).name));
			writer.Write((byte)((GameObject)(obj)).layer);
			writer.Write(((GameObject)(obj)).activeSelf);
		}

		public override void DeSerialize(FastBinaryReader reader, GameObject obj, DeSerializeData data)
		{
			int key = default;
			bool flag = default;
						goto __obf_state_122_default;
			__obf_state_122_default:
				key = ((FastBinaryReader)(reader)).ReadInt();
				((UnityEngine.Object)(obj)).name = (string)(((FastBinaryReader)(reader)).ReadStringDecryption());
				((GameObject)(obj)).layer = (((FastBinaryReader)(reader)).ReadByte());
				flag = ((FastBinaryReader)(reader)).ReadBool();
				if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(data.RootObject))
				{
					goto __obf_state_122_1;
				}
				goto IL_001e;
			__obf_state_122_1:
				if (((GameObject)(obj)).activeSelf != flag)
				{
					goto __obf_state_122_0;
				}
				goto IL_001e;
			__obf_state_122_0:
				((GameObject)(obj)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
				goto IL_001e;
			__obf_state_122_2:
				{
					data.GameObjectMap[key] = obj;
					return;
				}
			IL_001e:
				goto __obf_state_122_2;


		}
	}
}
