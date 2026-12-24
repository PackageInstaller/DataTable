namespace VGame.Mono
{
	public static class GameObjectExt
	{
		public static T EnsureComponent<T>(this GameObject target) where T : UnityEngine.Component
		{
			T component = target.GetComponent<T>();
			if ((UnityEngine.Object)(component) == (UnityEngine.Object)(null))
			{
				return target.AddComponent<T>();
			}
			return component;
		}

		public static UnityEngine.Component EnsureComponent(this GameObject target, Type type)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					UnityEngine.Component component = ((GameObject)(target)).GetComponent((Type)(type));
					if ((UnityEngine.Object)(component) == (UnityEngine.Object)(null))
					{
						break;
					}
					return component;
				}
				case 0:
					return ((GameObject)(target)).AddComponent((Type)(type));
				}
				num = 0;
			}
		}

		public static T FindComponent<T>(this GameObject target, string path) where T : UnityEngine.Component
		{
			GameObject gameObject = ((GameObject)(target)).FindGameObject((string)(path));
			if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
			{
				return gameObject.GetComponent<T>();
			}
			return null;
		}

		public static void RemoveAllChildren(this GameObject target, bool immediate = false)
		{
			int num = 1;
			Transform transform = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject));
					goto IL_0095;
				case 4:
					if (num2 < 0)
					{
						return;
					}
					num = 0;
					break;
				case 3:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject));
					goto IL_0095;
				case 6:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_013d;
				case 2:
					if (((UnityEngine.Object)(transform)).name != "Custom")
					{
						num = (immediate ? 3 : 5);
						break;
					}
					goto IL_0095;
				case 0:
					transform = ((Transform)(((GameObject)(target)).transform)).GetChild((num2));
					if ((UnityEngine.Object)(((UnityEngine.Component)(transform)).GetComponent<SkinnedMeshRenderer>()) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0095;
				default:
					{
						num2 = ((Transform)(((GameObject)(target)).transform)).childCount - (1);
						goto IL_013d;
					}
					IL_0095:
					num = 6;
					break;
					IL_013d:
					num = 4;
					break;
				}
			}
		}

		public static GameObject FindGameObject(this GameObject target, string path)
		{
			int num = 0;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					transform = ((Transform)(((GameObject)(target)).transform)).Find((string)(path));
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					break;
				default:
					if ((UnityEngine.Object)(target) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					return ((UnityEngine.Component)(transform)).gameObject;
				}
				break;
			}
			return null;
		}

		public static GameObject FindGameObject2(this GameObject target, string path)
		{
			int num = 10;
			char[] array = default;
			string text = default;
			Transform transform = default;
			int num2 = default;
			Transform transform2 = default;
			string[] array2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					array = text.ToCharArray();
					num = (char.IsLower(array[0]) ? 2 : 1);
					break;
				case 0:
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return null;
				case 9:
					num2 += 1;
					goto IL_0054;
				case 12:
					text = new string(array);
					transform2 = ((Transform)(transform)).Find((string)(text));
					num = ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(null) ? 3 : 8);
					break;
				case 7:
					text = array2[num2];
					transform2 = ((Transform)(transform)).Find((string)(text));
					num = ((!(UnityEngine.Object)(transform2) != (UnityEngine.Object)(null)) ? 5 : 13);
					break;
				case 11:
					array2 = path.Split((char)ExprUtility.Xor((-1358065151), (-1358065105)), (StringSplitOptions)(0));
					transform = ((GameObject)(target)).transform;
					num2 = 0;
					goto IL_0054;
				case 8:
					transform = null;
					goto IL_0082;
				default:
					if (!(UnityEngine.Object)(target) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					return null;
				case 13:
					transform = transform2;
					goto IL_01cb;
				case 3:
					transform = transform2;
					goto IL_01cb;
				case 6:
					if (num2 >= array2.Length)
					{
						goto IL_0082;
					}
					num = 7;
					break;
				case 2:
					array[0] = char.ToUpper(array[ExprUtility.Multiply((-1691519837), (0))]);
					goto IL_00bc;
				case 1:
					array[0] = char.ToLower(array[ExprUtility.Multiply((-1691519837), (0))]);
					goto IL_00bc;
				case 4:
					{
						return ((UnityEngine.Component)(transform)).gameObject;
					}
					IL_00bc:
					num = 12;
					break;
					IL_01cb:
					num = 9;
					break;
					IL_0082:
					num = 0;
					break;
					IL_0054:
					num = 6;
					break;
				}
			}
		}

		public static GameObject FindGameObjByName(this GameObject root, string name)
		{
			int num = 1;
			Transform transform = default;
			int num2 = default;
			Transform[] array = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((UnityEngine.Component)(transform)).gameObject;
				case 4:
					return GameObject.Find((string)(name));
				case 3:
					num2 += 1;
					goto IL_00cd;
				default:
					num = ((!(UnityEngine.Object)(root) == (UnityEngine.Object)(null)) ? 6 : 4);
					break;
				case 6:
					array = ((GameObject)(root)).GetComponentsInChildren<Transform>();
					num2 = 0;
					goto IL_00cd;
				case 5:
					transform = array[num2];
					num = (((UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject)).name.Equals(name) ? 0 : 3);
					break;
				case 2:
					{
						if (num2 < array.Length)
						{
							num = 5;
							break;
						}
						return null;
					}
					IL_00cd:
					num = 2;
					break;
				}
			}
		}

		public static GameObject FindFirstGameObjByPrefix(this GameObject root, string prefix)
		{
			int num = 8;
			int num2 = default;
			Transform[] array = default;
			Transform transform = default;
			Transform[] array2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 < array.Length)
					{
						num = 5;
						break;
					}
					return null;
				case 5:
					transform = array[num2];
					if (((UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject)).name.Length >= prefix.Length)
					{
						num = 1;
						break;
					}
					goto IL_0037;
				case 1:
					if (((UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject)).name.Substring(0, prefix.Length) == prefix)
					{
						num = 3;
						break;
					}
					goto IL_0037;
				case 4:
					array2 = UnityEngine.Object.FindObjectsOfType<Transform>();
					goto IL_00d0;
				case 7:
					array2 = ((GameObject)(root)).GetComponentsInChildren<Transform>();
					goto IL_00d0;
				default:
					num = ((UnityEngine.Object)(root) != (UnityEngine.Object)(null) ? 7 : 4);
					break;
				case 6:
					array = array2;
					num2 = 0;
					goto IL_0057;
				case 3:
					return ((UnityEngine.Component)(transform)).gameObject;
				case 2:
					{
						num2 += 1;
						goto IL_0057;
					}
					IL_0057:
					num = 0;
					break;
					IL_00d0:
					num = 6;
					break;
					IL_0037:
					num = 2;
					break;
				}
			}
		}

		public static void SetLocalXYZ(this GameObject root, float x, float y, float z)
		{
			((Transform)(((GameObject)(((GameObject)(root)).gameObject)).transform)).localPosition = (new Vector3(x, y, z));
		}

		public static void SetRectXY(this GameObject root, float x, float y)
		{
			((RectTransform)(((GameObject)(root)).GetComponent<RectTransform>())).sizeDelta = (new Vector2(x, y));
		}

		public static void SetAnchorXY(this GameObject root, int type, float x, float y)
		{
			int num = 5;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				default:
					rectTransform = ((GameObject)(root)).GetComponent<RectTransform>();
					switch (type)
					{
					case 2:
						num = 2;
						goto end_IL_0007;
					case 1:
						num = 3;
						goto end_IL_0007;
					case 0:
						num = 1;
						goto end_IL_0007;
					case 3:
						num = 6;
						goto end_IL_0007;
					case 4:
						num = 4;
						goto end_IL_0007;
					}
					goto IL_0103;
				case 6:
					((RectTransform)(rectTransform)).anchorMin = (Vector2.right);
					((RectTransform)(rectTransform)).anchorMax = (Vector2.right);
					goto IL_0103;
				case 3:
					((RectTransform)(rectTransform)).anchorMin = (Vector2.up);
					((RectTransform)(rectTransform)).anchorMax = (Vector2.up);
					goto IL_0103;
				case 1:
					((RectTransform)(rectTransform)).anchorMin = ((Vector2.one) * (1671585825));
					((RectTransform)(rectTransform)).anchorMax = (((RectTransform)(rectTransform)).anchorMin);
					goto IL_0103;
				case 2:
					((RectTransform)(rectTransform)).anchorMin = (Vector2.one);
					((RectTransform)(rectTransform)).anchorMax = (Vector2.one);
					goto IL_0103;
				case 4:
					((RectTransform)(rectTransform)).anchorMin = (Vector2.zero);
					((RectTransform)(rectTransform)).anchorMax = (Vector2.zero);
					goto IL_0103;
				case 0:
					{
						((RectTransform)(rectTransform)).anchoredPosition = (new Vector2(x, y));
						return;
					}
					IL_0103:
					num = 0;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		public static void SetActiveRecursively(this GameObject target, bool bActive)
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_003f;
				case 2:
					GameObjectExt.SetActiveRecursively((GameObject)(((UnityEngine.Component)(((Transform)(((GameObject)(target)).transform)).GetChild((num2)))).gameObject), ((bActive ? ((byte)1) : ((byte)0))) != 0);
					goto IL_007c;
				default:
					num2 = ExprUtility.Subtract((((Transform)(((GameObject)(target)).transform)).childCount), (1));
					goto IL_003f;
				case 5:
					if (num2 < ((Transform)(((GameObject)(target)).transform)).childCount)
					{
						num = 2;
						break;
					}
					goto IL_007c;
				case 0:
					num = ((ExprUtility.Multiply((-1691519837), (0)) > num2) ? 3 : 5);
					break;
				case 3:
					{
						((GameObject)(target)).SetActive(((bActive ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_007c:
					num = 1;
					break;
					IL_003f:
					num = 0;
					break;
				}
			}
		}

		public static void SetLayerRecursively(this GameObject target, int layer)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Subtract((((Transform)(((GameObject)(target)).transform)).childCount), (1));
					goto IL_0106;
				case 2:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0106;
				case 1:
					GameObjectExt.SetLayerRecursively((GameObject)(((UnityEngine.Component)(((Transform)(((GameObject)(target)).transform)).GetChild((num2)))).gameObject), (layer));
					goto IL_007a;
				case 5:
					if (num2 < ((Transform)(((GameObject)(target)).transform)).childCount)
					{
						num = 1;
						break;
					}
					goto IL_007a;
				case 3:
					num = ((ExprUtility.Multiply((-1691519837), (0)) > num2) ? 4 : 5);
					break;
				case 4:
					{
						((GameObject)(target)).layer = (layer);
						return;
					}
					IL_0106:
					num = 3;
					break;
					IL_007a:
					num = 2;
					break;
				}
			}
		}

		public static T GetOrAddComponent<T>(this GameObject gameObject) where T : UnityEngine.Component
		{
			T val = gameObject.GetComponent<T>();
			if ((UnityEngine.Object)(val) == (UnityEngine.Object)(null))
			{
				val = gameObject.AddComponent<T>();
			}
			return val;
		}
	}
}
