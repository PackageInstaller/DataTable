namespace Game.Base.UniScript.CanvasCore
{
	public static class UnityObjectUtility
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass10_0
		{
			public string name;

			internal bool <FindInChildren>b__0(Transform t)
			{
				return ((UnityEngine.Object)(t)).name.ToUpper() == name.ToUpper();
			}
		}

		private static MethodInfo _getLocalEulerAngles;

		private static MethodInfo _setLocalEulerAngles;

		private static PropertyInfo _rotationOrder;

		private static object[] _rotationOrderArgGet;

		private static object[] _rotationOrderArgSet;

		static UnityObjectUtility()
		{
			Type typeFromHandle = typeof(Transform);
			_getLocalEulerAngles = typeFromHandle.GetMethod("GetLocalEulerAngles", (BindingFlags)36);
			_setLocalEulerAngles = typeFromHandle.GetMethod("SetLocalEulerAngles", (BindingFlags)36);
			_rotationOrder = typeFromHandle.GetProperty("rotationOrder", (BindingFlags)36);
			_rotationOrderArgGet = new object[1];
			_rotationOrderArgSet = new object[2];
		}

		public static Vector3 GetLocalEulerAngles(this Transform transform)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					_rotationOrderArgGet[0] = _rotationOrder.GetValue(transform, null);
					return (Vector3)_getLocalEulerAngles.Invoke(transform, _rotationOrderArgGet);
				default:
					num = ((!Application.isPlaying) ? 2 : 1);
					break;
				case 1:
					return ((Transform)(transform)).localEulerAngles;
				}
			}
		}

		public static void SetLocalEulerAngles(this Transform transform, Vector3 value)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					_rotationOrderArgSet[0] = value;
					_rotationOrderArgSet[ExprUtility.Xor((-2097817526), (-2097817525))] = _rotationOrder.GetValue(transform, null);
					_setLocalEulerAngles.Invoke(transform, _rotationOrderArgSet);
					return;
				default:
					num = ((!Application.isPlaying) ? 1 : 0);
					break;
				case 0:
					((Transform)(transform)).localEulerAngles = (value);
					return;
				}
			}
		}

		public static string CalculateTransformPath(this Transform root, Transform child)
		{
			Transform transform = default;
			List<string> list = default;
						goto __obf_state_213_default;
			__obf_state_213_4:
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(root))
				{
					goto __obf_state_213_3;
				}
				goto IL_008e;
			__obf_state_213_0:
				list.Add(((UnityEngine.Object)(transform)).name);
				transform = ((Transform)(transform)).parent;
				goto IL_0083;
			__obf_state_213_3:
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_213_0;
				}
				goto IL_008e;
			__obf_state_213_default:
				list = new List<string>();
				transform = child;
				goto IL_0083;
			__obf_state_213_1:
				{
					list.Reverse();
					return string.Join("/", list.ToArray());
				}
			IL_008e:
				goto __obf_state_213_1;
			IL_0083:
				goto __obf_state_213_4;


		}

		public static Transform ResolveTransformPath(this Transform root, string path)
		{
			int num2 = default;
			string[] array = default;
			Transform transform = default;
						goto __obf_state_214_default;
			__obf_state_214_2:
				if (num2 < array.Length)
				{
					goto __obf_state_214_1;
				}
				return transform;
			__obf_state_214_1:
				{
					string text = array[num2];
					transform = ((Transform)(transform)).Find((string)(text));
					if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						return null;
					}
					goto __obf_state_214_0;
				}
			__obf_state_214_default:
				transform = root;
				array = path.Split((char)47, (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0020;
			__obf_state_214_0:
				{
					num2 += 1;
					goto IL_0020;
				}
			IL_0020:
				goto __obf_state_214_2;


		}

		public static Transform FindInChildren(this Transform root, string name, bool includeHidden)
		{
			<>c__DisplayClass10_0 obj = default;
						goto __obf_state_215_default;
			__obf_state_215_2:
				if (string.IsNullOrEmpty(obj.name))
				{
					goto IL_0029;
				}
				goto __obf_state_215_0;
			__obf_state_215_default:
				obj = new <>c__DisplayClass10_0();
				obj.name = name;
				if (!(UnityEngine.Object)(root) == (UnityEngine.Object)(null))
				{
					goto __obf_state_215_2;
				}
				goto IL_0029;
			__obf_state_215_0:
				{
					return ((IEnumerable<Transform>)(((UnityEngine.Component)(root)).GetComponentsInChildren<Transform>(((includeHidden ? ((byte)1) : ((byte)0))) != 0))).FirstOrDefault((Func<Transform, bool>)(new Func<Transform, bool>(obj.<FindInChildren>b__0)));
				}
			IL_0029:
				return root;


		}

		public static void ResetLocalCoords(this Transform transform, bool includeScale = true)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((Transform)(transform)).localPosition = (Vector3.zero);
					((Transform)(transform)).localRotation = (Quaternion.identity);
					if (includeScale)
					{
						break;
					}
					return;
				case 1:
					((Transform)(transform)).localScale = (Vector3.one);
					return;
				}
				num = 1;
			}
		}

		public static void SetLocalCoordsFrom(this Transform transform, Transform source)
		{
			((Transform)(transform)).localPosition = (((Transform)(source)).localPosition);
			((Transform)(transform)).localRotation = (((Transform)(source)).localRotation);
			((Transform)(transform)).localScale = (((Transform)(source)).localScale);
		}

		public static Transform InsertParentInChain(this Transform transform, string name)
		{
			Transform transform2 = ((GameObject)(new GameObject(name))).transform;
			((Transform)(transform2)).SetParent((Transform)(((Transform)(transform)).parent), (((byte)(0))) != 0);
			((Transform)(transform2)).SetLocalCoordsFrom((Transform)(transform));
			((Transform)(transform)).SetParent((Transform)(transform2), (((byte)(1))) != 0);
			return transform2;
		}

		public static T GetAddComponent<T>(this GameObject go) where T : UnityEngine.Component
		{
			return ((GameObject)(go)).GetAddComponent((Type)(typeof(T))) as T;
		}

		public static T GetAddComponent<T>(this UnityEngine.Component comp) where T : UnityEngine.Component
		{
			return ((GameObject)(((UnityEngine.Component)(comp)).gameObject)).GetAddComponent((Type)(typeof(T))) as T;
		}

		public static UnityEngine.Component GetAddComponent(this GameObject go, Type type)
		{
			int num = 0;
			UnityEngine.Component component;
			while (true)
			{
				switch (num)
				{
				case 1:
					component = ((GameObject)(go)).AddComponent((Type)(type));
					break;
				default:
					component = ((GameObject)(go)).GetComponent((Type)(type));
					if ((UnityEngine.Object)(component) == (UnityEngine.Object)(null))
					{
						goto IL_002d;
					}
					break;
				}
				break;
				IL_002d:
				num = 1;
			}
			return component;
		}

		public static List<string> GetBlendShapeNames(this SkinnedMeshRenderer skinnedMesh)
		{
			int num = 2;
			List<string> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					list.Add(((Mesh)(((SkinnedMeshRenderer)(skinnedMesh)).sharedMesh)).GetBlendShapeName((num2)));
					num2 += 1;
					goto IL_0062;
				case 3:
					num2 = 0;
					goto IL_0062;
				case 0:
					{
						if (num2 < ((Mesh)(((SkinnedMeshRenderer)(skinnedMesh)).sharedMesh)).blendShapeCount)
						{
							num = 1;
							continue;
						}
						return list;
					}
					IL_0062:
					num = 0;
					continue;
				}
				list = new List<string>();
				if ((UnityEngine.Object)(skinnedMesh) == (UnityEngine.Object)(null))
				{
					return list;
				}
				num = 3;
			}
		}

		public static int GetBlendShapeIndex(this SkinnedMeshRenderer skinnedMesh, string shapeName)
		{
			int num2 = default;
						goto __obf_state_216_default;
			__obf_state_216_1:
				num2 += 1;
				goto IL_0040;
			__obf_state_216_default:
				if ((UnityEngine.Object)(skinnedMesh) == (UnityEngine.Object)(null))
				{
					return -1;
				}
				goto __obf_state_216_3;
			__obf_state_216_3:
				num2 = 0;
				goto IL_0040;
			__obf_state_216_4:
				if (num2 < ((Mesh)(((SkinnedMeshRenderer)(skinnedMesh)).sharedMesh)).blendShapeCount)
				{
					goto __obf_state_216_0;
				}
				return -1;
			__obf_state_216_0:
				{
					if (!(((Mesh)(((SkinnedMeshRenderer)(skinnedMesh)).sharedMesh)).GetBlendShapeName((num2)) == shapeName))
					{
						goto __obf_state_216_1;
					}
					return num2;
				}
			IL_0040:
				goto __obf_state_216_4;


		}
	}
}
