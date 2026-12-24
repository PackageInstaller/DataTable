namespace VGame.ModelView.Profile.PlatformPerformance
{
	public static class PlatformOverrideResolver
	{
		private sealed class ReferenceComparer : IEqualityComparer<object>
		{
			public static readonly ReferenceComparer Instance = new ReferenceComparer();

			public new bool Equals(object x, object y)
			{
				return x == y;
			}

			public int GetHashCode(object obj)
			{
				return RuntimeHelpers.GetHashCode(obj);
			}
		}

		private static readonly Dictionary<(System.Type, string), FieldInfo[]> s_ChainCache = new Dictionary<(System.Type, string), FieldInfo[]>();

		private static readonly MethodInfo s_MemberwiseClone = typeof(object).GetMethod("MemberwiseClone", (BindingFlags)36);

		public static bool HasActive(List<PlatformFieldOverride> list, PerformanceLevel level, PlatformKind platform)
		{
			switch ((list != null) ? 1 : 0)
			{
			default:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 1:
			{
				List<PlatformFieldOverride>.Enumerator enumerator = list.GetEnumerator();
				try
				{
					PlatformFieldOverride current = default;
					while (true)
					{
						IL_0084:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0051;
								}
								num = 1;
								continue;
							case 5:
								if (current.level == level)
								{
									num = 2;
									continue;
								}
								break;
							case 3:
								return (byte)(1) != 0;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 4;
									continue;
								}
								break;
							case 4:
								if (current.enabled)
								{
									num = 5;
									continue;
								}
								break;
							case 2:
								if (((PlatformFieldOverride)(current)).Get((PlatformKind)((int)platform)).enabled)
								{
									num = 3;
									continue;
								}
								break;
							}
							goto IL_0084;
							continue;
							end_IL_0051:
							break;
						}
						break;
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
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		public unsafe static T Resolve<T>(List<PlatformFieldOverride> list, PerformanceLevel level, PlatformKind platform, T source, string ownerName = null) where T : class
		{
			if (source == null || list == null || list.Count == 0)
			{
				return source;
			}
			object obj = null;
			HashSet<object> hashSet = null;
			object obj2 = default;
			foreach (PlatformFieldOverride item in list)
			{
				if (item == null || !item.enabled || item.level != level || string.IsNullOrEmpty(item.path))
				{
					continue;
				}
				PlatformOverrideValue platformOverrideValue = ((PlatformFieldOverride)(item)).Get((PlatformKind)((int)platform));
				if (!platformOverrideValue.enabled)
				{
					continue;
				}
				FieldInfo[] array = PlatformOverrideResolver.GetFieldChain((System.Type)(source.GetType()), (string)(item.path));
				if (array == null)
				{
					Log.LogWarning((string)(ZString.Format((string)("[PlatformOverride] {0} 档位 {1} 的覆盖路径无效或字段没有 [PlatformOverridable]：{2}"), (string)(ownerName), (PerformanceLevel)((int)level), (string)(item.path))));
					continue;
				}
				if (!PlatformOverrideResolver.TryConvert((System.Type)(array[array.Length - (1)].FieldType), (platformOverrideValue), out *(object*)((UIntPtr)(&obj2))))
				{
					Log.LogWarning((string)(ZString.Format((string)("[PlatformOverride] {0} 不支持的字段类型：{1}"), (string)(ownerName), (string)(item.path))));
					continue;
				}
				if (obj == null)
				{
					hashSet = new HashSet<object>(ReferenceComparer.Instance);
					obj = PlatformOverrideResolver.Clone((source));
					((HashSet<object>)(hashSet)).Add((obj));
				}
				PlatformOverrideResolver.SetAlongPath((obj), (array), (0), (obj2), (HashSet<object>)(hashSet));
			}
			if (obj == null)
			{
				return source;
			}
			return (T)obj;
		}

		public static FieldInfo[] GetFieldChain(System.Type rootType, string path)
		{
			int num = 1;
			FieldInfo[] value = default;
			int num2 = default;
			string[] array = default;
			FieldInfo fieldInfo = default;
			System.Type type2 = default;
			(System.Type, string) key = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (value[ExprUtility.Subtract((value.Length), (1))].GetCustomAttribute<PlatformOverridableAttribute>() == null)
					{
						value = null;
					}
					goto IL_00c8;
				case 3:
					value = null;
					goto IL_00d4;
				case 6:
					if (num2 >= array.Length)
					{
						goto IL_00d4;
					}
					num = 4;
					continue;
				case 7:
					value[num2] = fieldInfo;
					type2 = fieldInfo.FieldType;
					num2 += 1;
					goto IL_00d9;
				case 5:
					array = path.Split((char)ExprUtility.Xor((-1358065151), (-1358065105)), (StringSplitOptions)(0));
					value = new FieldInfo[array.Length];
					type2 = rootType;
					num2 = 0;
					goto IL_00d9;
				case 4:
					fieldInfo = PlatformOverrideResolver.FindField((System.Type)(type2), (string)(array[num2]));
					num = ((fieldInfo == null) ? 3 : 7);
					continue;
				case 2:
					{
						s_ChainCache[key] = value;
						return value;
					}
					IL_00d9:
					num = 6;
					continue;
					IL_00d4:
					if (value != null)
					{
						num = 0;
						continue;
					}
					goto IL_00c8;
					IL_00c8:
					num = 2;
					continue;
				}
				key = (rootType, path);
				if (!s_ChainCache.TryGetValue(key, out value))
				{
					num = 5;
					continue;
				}
				return value;
			}
		}

		private static FieldInfo FindField(System.Type type, string name)
		{
			int num = 4;
			System.Type type2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					type2 = type2.BaseType;
					goto IL_0049;
				case 0:
				{
					FieldInfo field = type2.GetField(name, (BindingFlags)(54));
					if (field != null)
					{
						return field;
					}
					num = 2;
					continue;
				}
				case 1:
					if (type2 != typeof(object))
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					if (type2 != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						type2 = type;
						goto IL_0049;
					}
					IL_0049:
					num = 3;
					continue;
				}
				break;
			}
			return null;
		}

		private static void SetAlongPath(object owner, FieldInfo[] chain, int index, object value, HashSet<object> cloned)
		{
			int num = 4;
			object obj = default;
			FieldInfo fieldInfo = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					PlatformOverrideResolver.SetAlongPath((obj), (chain), (index + ExprUtility.Xor((-2097817526), (-2097817525))), (value), (HashSet<object>)(cloned));
					fieldInfo.SetValue(owner, obj);
					return;
				case 1:
					if (!((HashSet<object>)(cloned)).Contains((obj)))
					{
						num = 3;
						break;
					}
					goto IL_0039;
				case 2:
					fieldInfo.SetValue(owner, value);
					return;
				case 5:
					num = (fieldInfo.FieldType.IsValueType ? 7 : 1);
					break;
				default:
					fieldInfo = chain[index];
					num = ((index != chain.Length - (1)) ? 0 : 2);
					break;
				case 3:
					obj = PlatformOverrideResolver.Clone((obj));
					((HashSet<object>)(cloned)).Add((obj));
					fieldInfo.SetValue(owner, obj);
					goto IL_0039;
				case 0:
					obj = fieldInfo.GetValue(owner);
					if (obj != null)
					{
						num = 5;
						break;
					}
					return;
				case 6:
					{
						PlatformOverrideResolver.SetAlongPath((obj), (chain), (index + ExprUtility.Xor((-2097817526), (-2097817525))), (value), (HashSet<object>)(cloned));
						return;
					}
					IL_0039:
					num = 6;
					break;
				}
			}
		}

		public static bool TryConvert(System.Type type, PlatformOverrideValue value, out object result)
		{
			int num = 9;
			while (true)
			{
				switch (num)
				{
				case 4:
					result = (LayerMask)(value.intValue);
					return (byte)(1) != 0;
				case 1:
					num = ((type == typeof(float)) ? 10 : 0);
					break;
				case 8:
					result = Enum.ToObject(type, value.intValue);
					return (byte)(1) != 0;
				case 7:
					result = value.intValue;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 10:
					result = value.floatValue;
					return (byte)(1) != 0;
				case 0:
					num = (type.IsEnum ? 8 : 2);
					break;
				case 3:
					num = ((type == typeof(int)) ? 7 : 1);
					break;
				case 2:
					num = ((!(type == typeof(LayerMask))) ? 5 : 4);
					break;
				case 6:
					result = value.boolValue;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					num = ((!(type == typeof(bool))) ? 3 : 6);
					break;
				case 5:
					result = null;
					return (byte)(0) != 0;
				}
			}
		}

		private static object Clone(object source)
		{
			return s_MemberwiseClone.Invoke(source, null);
		}
	}
}
