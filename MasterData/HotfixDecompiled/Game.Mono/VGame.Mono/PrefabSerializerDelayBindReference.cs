namespace VGame.Mono
{
	[Il2CppSetOption(Option.NullChecks, false)]
	public abstract class PrefabSerializerDelayBindReference<T> : PrefabSerializerBase where T : UnityEngine.Object
	{
		protected class DelayBindReferenceDatas
		{
			private Queue<short> _datas = new Queue<short>();

			public void Enqueue(short data)
			{
				_datas.Enqueue(data);
			}

			public short Dequeue()
			{
				if (_datas.Count == 0)
				{
					return (short)-1;
				}
				return _datas.Dequeue();
			}
		}

		private Dictionary<int, Dictionary<T, DelayBindReferenceDatas>> _delayBindMap = new Dictionary<int, Dictionary<T, DelayBindReferenceDatas>>();

		public PrefabSerializerDelayBindReference()
		{
			((PrefabSerializerBase)(this)).ComponentType = (Type)(typeof(T));
		}

		protected void SerializeReference(BinaryWriter writer, List<GameObject> gameObjects, params UnityEngine.Object[] objects)
		{
			writer.Write((short)objects.Length);
			for (int i = 0; i < objects.Length; i += 1)
			{
				UnityEngine.Object obj = objects[i];
				if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
				{
					GameObject gameObject = obj as GameObject;
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						writer.Write((short)gameObjects.IndexOf(gameObject));
						continue;
					}
					UnityEngine.Component component = obj as UnityEngine.Component;
					if ((UnityEngine.Object)(component) != (UnityEngine.Object)(null))
					{
						writer.Write((short)gameObjects.IndexOf(((UnityEngine.Component)(component)).gameObject));
					}
				}
				else
				{
					writer.Write((short)-1);
				}
			}
		}

		protected void ReadReferences(T obj, FastBinaryReader reader, DeSerializeData data)
		{
			if (!_delayBindMap.TryGetValue(data.PrefabId, out var value))
			{
				value = new Dictionary<T, DelayBindReferenceDatas>();
				_delayBindMap[data.PrefabId] = value;
			}
			if (!value.TryGetValue(obj, out var value2))
			{
				value2 = (value[obj] = new DelayBindReferenceDatas());
			}
			int num = ((FastBinaryReader)(reader)).ReadInt16();
			for (int i = 0; i < num; i += 1)
			{
				value2.Enqueue(((FastBinaryReader)(reader)).ReadInt16());
			}
		}

		public override void AfterDeSerialize(DeSerializeData data)
		{
			if (!_delayBindMap.TryGetValue(data.PrefabId, out var value))
			{
				return;
			}
			foreach (KeyValuePair<T, DelayBindReferenceDatas> item in value)
			{
				DelayBindReference(item.Key, item.Value, data);
			}
			_delayBindMap.Remove(data.PrefabId);
		}

		protected virtual void DelayBindReference(T obj, DelayBindReferenceDatas referenceDatas, DeSerializeData data)
		{
		}

		protected TComponent DeSerializeNextComponent<TComponent>(DelayBindReferenceDatas referenceDatas, DeSerializeData data) where TComponent : UnityEngine.Component
		{
			int num = referenceDatas.Dequeue();
			if (num > -1)
			{
				return data.GameObjectMap[num].GetComponent<TComponent>();
			}
			return null;
		}

		protected GameObject DeSerializeNextGameObject(DelayBindReferenceDatas referenceDatas, DeSerializeData data)
		{
			int num = referenceDatas.Dequeue();
			if (num > -1)
			{
				return data.GameObjectMap[num];
			}
			return null;
		}
	}
}
