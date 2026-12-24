namespace Slate.SubObjectClips
{
	internal static class SubObjectClipUtil
	{
		public static GameObject GetTargetGameObject(IDirectable directable)
		{
			if (directable != null)
			{
				int num = 1;
				SubObjectPathTrack subObjectPathTrack = default;
				while (true)
				{
					switch (num)
					{
					default:
						subObjectPathTrack = ((Slate.IDirectable)(directable)).parent as SubObjectPathTrack;
						if (!(UnityEngine.Object)(subObjectPathTrack) != (UnityEngine.Object)(null))
						{
							return null;
						}
						break;
					case 0:
						return ((SubObjectPathTrack)(subObjectPathTrack)).TargetGameObject;
					}
					num = 0;
				}
			}
			return null;
		}

		public static Renderer GetTargetRenderer(IDirectable directable)
		{
			GameObject gameObject = default;
						goto __obf_state_426_default;
			__obf_state_426_0:
				{
					Renderer renderer = ((GameObject)(gameObject)).GetComponent<Renderer>();
					if (!(UnityEngine.Object)(renderer) != (UnityEngine.Object)(null))
					{
						goto __obf_state_426_1;
					}
					return renderer;
				}
			__obf_state_426_default:
				gameObject = SubObjectClipUtil.GetTargetGameObject((Slate.IDirectable)(directable));
				if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_426_0;
				}
				return null;
			__obf_state_426_1:
				return ((GameObject)(gameObject)).GetComponentInChildren<Renderer>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);


		}

		public static Material GetTargetMaterial(IDirectable directable, int materialIndex)
		{
			int num = 6;
			Renderer renderer = default;
			Material[] array = default;
			Material[] array2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (materialIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 7;
						break;
					}
					goto IL_010a;
				default:
					renderer = SubObjectClipUtil.GetTargetRenderer((Slate.IDirectable)(directable));
					if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					return null;
				case 8:
					array = ((Renderer)(renderer)).sharedMaterials;
					if (array != null)
					{
						num = 4;
						break;
					}
					goto IL_0117;
				case 1:
					return array2[materialIndex];
				case 4:
					if (materialIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						break;
					}
					goto IL_0117;
				case 0:
					if (materialIndex >= array.Length)
					{
						goto IL_0117;
					}
					num = 3;
					break;
				case 9:
					num = ((!Application.isPlaying) ? 8 : 5);
					break;
				case 5:
					array2 = ((Renderer)(renderer)).materials;
					if (array2 != null)
					{
						num = 2;
						break;
					}
					goto IL_010a;
				case 7:
					if (materialIndex < array2.Length)
					{
						num = 1;
						break;
					}
					goto IL_010a;
				case 3:
					{
						return array[materialIndex];
					}
					IL_010a:
					return null;
					IL_0117:
					return null;
				}
			}
		}
	}
}
