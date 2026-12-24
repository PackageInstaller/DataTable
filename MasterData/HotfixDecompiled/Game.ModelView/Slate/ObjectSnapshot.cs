namespace Slate
{
	public class ObjectSnapshot
	{
		private static List<System.Type> ignoreTypes = new List<System.Type>();

		private Dictionary<UnityEngine.Object, string> serialized;

		public static void AppendIgnoreType(System.Type type)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!ignoreTypes.Contains(type))
					{
						break;
					}
					return;
				case 1:
					ignoreTypes.Add(type);
					return;
				}
				num = 1;
			}
		}

		public ObjectSnapshot(UnityEngine.Object target, bool fullObjectHierarchy = false)
		{
			((ObjectSnapshot)(this)).Store((UnityEngine.Object)(target), ((fullObjectHierarchy ? ((byte)1) : ((byte)0))) != 0);
		}

		public void Store(UnityEngine.Object target, bool fullObjectHierarchy = false)
		{
			int num = 2;
			GameObject gameObject = default;
			UnityEngine.Component[] array = default;
			UnityEngine.Component[] array2 = default;
			int num2 = default;
			UnityEngine.Component component = default;
			while (true)
			{
				UnityEngine.Component[] array3;
				switch (num)
				{
				case 6:
					array3 = ((GameObject)(gameObject)).GetComponents<UnityEngine.Component>();
					goto IL_0214;
				case 10:
					if (!(target is ScriptableObject))
					{
						goto IL_006f;
					}
					goto IL_00ab;
				default:
					if ((UnityEngine.Object)(target) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 12;
					break;
				case 9:
					array = array2;
					num2 = 0;
					goto IL_01a8;
				case 8:
					array3 = ((GameObject)(gameObject)).GetComponentsInChildren<UnityEngine.Component>((((byte)(1))) != 0);
					goto IL_0214;
				case 7:
					if (target is GameObject)
					{
						num = 13;
						break;
					}
					return;
				case 11:
					serialized[component] = JsonUtility.ToJson((component));
					goto IL_00d2;
				case 3:
					serialized[target] = JsonUtility.ToJson((target));
					goto IL_006f;
				case 0:
					if (!ignoreTypes.Contains(target.GetType()))
					{
						num = 11;
						break;
					}
					goto IL_00d2;
				case 13:
					gameObject = (GameObject)target;
					num = ((!fullObjectHierarchy) ? 6 : 8);
					break;
				case 5:
					if (num2 < array.Length)
					{
						num = 4;
						break;
					}
					return;
				case 1:
					if (!ignoreTypes.Contains(target.GetType()))
					{
						num = 3;
						break;
					}
					goto IL_006f;
				case 4:
					component = array[num2];
					if (component is MonoBehaviour)
					{
						num = 0;
						break;
					}
					goto IL_00d2;
				case 12:
					serialized = new Dictionary<UnityEngine.Object, string>();
					if (!(target is MonoBehaviour))
					{
						num = 10;
						break;
					}
					goto IL_00ab;
				case 14:
					{
						num2 += 1;
						goto IL_01a8;
					}
					IL_01a8:
					num = 5;
					break;
					IL_0214:
					array2 = array3;
					num = 9;
					break;
					IL_00ab:
					num = 1;
					break;
					IL_006f:
					num = 7;
					break;
					IL_00d2:
					num = 14;
					break;
				}
			}
		}

		public void Restore()
		{
			switch (0)
			{
			default:
			{
				Dictionary<UnityEngine.Object, string>.Enumerator enumerator = serialized.GetEnumerator();
				try
				{
					KeyValuePair<UnityEngine.Object, string> current = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 3:
								JsonUtility.FromJsonOverwrite((string)(current.Value), (current.Key));
								break;
							case 1:
								if (!(current.Key is ScriptableObject))
								{
									break;
								}
								goto IL_0054;
							case 4:
								if (!(current.Key is MonoBehaviour))
								{
									num = 1;
									continue;
								}
								goto IL_0054;
							case 5:
								if (!ignoreTypes.Contains(current.Key.GetType()))
								{
									num = 3;
									continue;
								}
								break;
							default:
								{
									current = enumerator.Current;
									if ((UnityEngine.Object)(current.Key) != (UnityEngine.Object)(null))
									{
										num = 4;
										continue;
									}
									break;
								}
								IL_0054:
								num = 5;
								continue;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}
	}
}
