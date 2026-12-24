namespace Slate
{
	public class TransformSnapshot
	{
		public enum StoreMode
		{
			All,
			RootOnly,
			ChildrenOnly
		}

		private struct TransformData(Transform transform, Transform parent, Vector3 pos, Quaternion rot, Vector3 scale)
		{
			public Transform transform = transform;

			public Transform parent = parent;

			public Vector3 pos = pos;

			public Quaternion rot = rot;

			public Vector3 scale = scale;
		}

		private List<TransformData> data;

		public TransformSnapshot(GameObject root, StoreMode mode)
		{
			((TransformSnapshot)(this)).Store((GameObject)(root), (TransformSnapshot.StoreMode)((int)mode));
		}

		public void Store(GameObject root, StoreMode mode)
		{
			int num = 1;
			int num2 = default;
			Transform transform2 = default;
			Transform[] array = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += 1;
					goto IL_0030;
				default:
					if ((UnityEngine.Object)(root) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					continue;
				case 7:
					transform2 = array[num2];
					if ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(((GameObject)(root)).transform) || mode == StoreMode.All)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					data = new List<TransformData>();
					num = ((mode == (StoreMode)(1)) ? 6 : 5);
					continue;
				case 4:
					data.Add(new TransformData(transform2, ((Transform)(transform2)).parent, ((Transform)(transform2)).localPosition, ((Transform)(transform2)).localRotation, ((Transform)(transform2)).localScale));
					break;
				case 5:
					array = ((GameObject)(root)).GetComponentsInChildren<Transform>((((byte)(1))) != 0);
					num2 = 0;
					goto IL_0030;
				case 3:
					if (num2 < array.Length)
					{
						num = 7;
						continue;
					}
					return;
				case 6:
					{
						Transform transform = ((GameObject)(root)).transform;
						data.Add(new TransformData(transform, ((Transform)(transform)).parent, ((Transform)(transform)).localPosition, ((Transform)(transform)).localRotation, ((Transform)(transform)).localScale));
						return;
					}
					IL_0030:
					num = 3;
					continue;
				}
				num = 0;
			}
		}

		public void Restore()
		{
			int num = 7;
			int num4 = default;
			TransformData transformData = default;
			Transform transform3 = default;
			Transform transform2 = default;
			Transform transform6 = default;
			Transform transform7 = default;
			int num3 = default;
			while (true)
			{
				Transform transform4;
				Transform transform5;
				int num2;
				switch (num)
				{
				default:
					num4 = 0;
					goto IL_0132;
				case 4:
					transformData = data[num4];
					if (!(UnityEngine.Object)(transformData.transform) == (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_0163;
				case 6:
					transform4 = transform3;
					transform5 = transform2;
					num2 = 0;
					break;
				case 3:
					if (num4 >= data.Count)
					{
						return;
					}
					num = 4;
					continue;
				case 2:
					num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0132;
				case 1:
					((Transform)(transform6)).SetParent((Transform)(transform7), (((byte)num3)) != 0);
					((Transform)(transformData.transform)).localPosition = (transformData.pos);
					((Transform)(transformData.transform)).localRotation = (transformData.rot);
					((Transform)(transformData.transform)).localScale = (transformData.scale);
					goto IL_0163;
				case 0:
					transform4 = transform3;
					transform5 = transform2;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 5:
					{
						Transform transform = transformData.transform;
						Transform parent = transformData.parent;
						if (!(transformData.transform is RectTransform))
						{
							transform2 = parent;
							transform3 = transform;
							num = 0;
						}
						else
						{
							transform2 = parent;
							transform3 = transform;
							num = 6;
						}
						continue;
					}
					IL_0132:
					num = 3;
					continue;
					IL_0163:
					num = 2;
					continue;
				}
				num3 = num2;
				transform7 = transform5;
				transform6 = transform4;
				num = 1;
			}
		}
	}
}
