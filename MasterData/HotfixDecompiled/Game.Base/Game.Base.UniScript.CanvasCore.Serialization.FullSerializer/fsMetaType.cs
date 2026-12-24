namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer
{
	public class fsMetaType
	{
		private delegate object ObjectGenerator();

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static ObjectGenerator <>9__32_2;

			internal object <GetGenerator>b__32_2()
			{
				return string.Empty;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass32_0
		{
			public Type reflectedType;

			internal object <GetGenerator>b__0()
			{
				throw new Exception(ZString.Concat((string)("Cannot create an instance of an interface or abstract type for "), (Type)(reflectedType)));
			}

			internal object <GetGenerator>b__1()
			{
				return Array.CreateInstance(reflectedType.GetElementType(), 0);
			}

			internal object <GetGenerator>b__3()
			{
				return FormatterServices.GetSafeUninitializedObject(reflectedType);
			}

			internal object <GetGenerator>b__4()
			{
				try
				{
					return 0 switch
					{
						_ => Activator.CreateInstance(reflectedType, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0), 
					};
				}
				catch
				{
					return 0 switch
					{
						_ => (object)null, 
					};
				}
			}
		}

		private static ConcurrentDictionary<Type, fsMetaType> _metaTypes = new ConcurrentDictionary<Type, fsMetaType>();

		private static ConcurrentDictionary<Type, object> _defaultInstances = new ConcurrentDictionary<Type, object>();

		private ObjectGenerator generator;

		private readonly Dictionary<string, fsMetaProperty[]> jsonProperties;

		private readonly Dictionary<string, fsMetaProperty[]> jsonPropertiesIgnoreCase;

		private readonly Dictionary<string, fsMetaProperty[]> lubanJsonProperties;

		private readonly Dictionary<string, fsMetaProperty[]> lubanJsonPropertiesIgnoreCase;

		public Type reflectedType { get; private set; }

		public fsMetaProperty[] Properties { get; private set; }

		public fsMetaProperty[] DefaultValueProperties { get; private set; }

		public bool DeserializeOverwriteRequest { get; private set; }

		public static fsMetaType Get(Type type)
		{
			return _metaTypes.GetOrAdd(type, (Type _) => new fsMetaType(type));
		}

		public static void FlushMem()
		{
			_metaTypes.Clear();
			_defaultInstances.Clear();
		}

		private fsMetaType(Type reflectedType)
		{
			((fsMetaType)(this)).reflectedType = (Type)(reflectedType);
			generator = fsMetaType.GetGenerator((Type)(reflectedType));
			List<fsMetaProperty> list = new List<fsMetaProperty>();
			fsMetaType.CollectProperties((List<fsMetaProperty>)(list), (Type)(reflectedType));
			((fsMetaType)(this)).Properties = (list.ToArray());
			((fsMetaType)(this)).DefaultValueProperties = (fsMetaType.CollectDefaultValueProperties((((fsMetaType)(this)).Properties)));
			jsonProperties = fsMetaType.CreatePropertyLookup((((fsMetaType)(this)).Properties), (((byte)(0))) != 0, (StringComparer)(StringComparer.Ordinal));
			jsonPropertiesIgnoreCase = fsMetaType.CreatePropertyLookup((((fsMetaType)(this)).Properties), (((byte)(0))) != 0, (StringComparer)(StringComparer.OrdinalIgnoreCase));
			lubanJsonProperties = fsMetaType.CreatePropertyLookup((((fsMetaType)(this)).Properties), (((byte)(1))) != 0, (StringComparer)(StringComparer.Ordinal));
			lubanJsonPropertiesIgnoreCase = fsMetaType.CreatePropertyLookup((((fsMetaType)(this)).Properties), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (StringComparer)(StringComparer.OrdinalIgnoreCase));
		}

		public bool TryGetProperties(string jsonName, out fsMetaProperty[] properties)
		{
			Dictionary<string, fsMetaProperty[]> dictionary;
			int num;
			Dictionary<string, fsMetaProperty[]> dictionary2;
			if (fsGlobalConfig.LubanMode)
			{
				if (fsGlobalConfig.IsCaseSensitive)
				{
					dictionary = lubanJsonProperties;
					goto IL_007f;
				}
				num = 4;
			}
			else
			{
				if (fsGlobalConfig.IsCaseSensitive)
				{
					dictionary2 = jsonProperties;
					goto IL_0088;
				}
				num = 0;
			}
			goto IL_0008;
			IL_0008:
			Dictionary<string, fsMetaProperty[]> dictionary3 = default;
			Dictionary<string, fsMetaProperty[]> dictionary5 = default;
			Dictionary<string, fsMetaProperty[]> dictionary4 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					goto IL_004d;
				case 3:
					dictionary3 = dictionary5;
					goto IL_0024;
				case 1:
					dictionary3 = dictionary4;
					goto IL_0024;
				case 2:
					{
						return dictionary3.TryGetValue(jsonName, out properties);
					}
					IL_0024:
					num = 2;
					continue;
				}
				break;
			}
			dictionary = lubanJsonPropertiesIgnoreCase;
			goto IL_007f;
			IL_007f:
			dictionary4 = dictionary;
			num = 1;
			goto IL_0008;
			IL_0088:
			dictionary5 = dictionary2;
			num = 3;
			goto IL_0008;
			IL_004d:
			dictionary2 = jsonPropertiesIgnoreCase;
			goto IL_0088;
		}

		private static fsMetaProperty[] CollectDefaultValueProperties(fsMetaProperty[] properties)
		{
			int num = 6;
			fsMetaProperty fsMetaProperty2 = default;
			int num2 = default;
			List<fsMetaProperty> list = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					fsMetaProperty2 = properties[num2];
					if (!((fsMetaProperty)(fsMetaProperty2)).ReadOnly)
					{
						num = 5;
						break;
					}
					goto IL_0032;
				default:
					list = new List<fsMetaProperty>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a4;
				case 5:
					if (((fsMetaProperty)(fsMetaProperty2)).HasDefaultValue)
					{
						num = 1;
						break;
					}
					goto IL_0032;
				case 4:
					num = ((num2 < properties.Length) ? 2 : 0);
					break;
				case 3:
					num2 += 1;
					goto IL_00a4;
				case 1:
					list.Add(fsMetaProperty2);
					goto IL_0032;
				case 0:
					{
						return list.ToArray();
					}
					IL_00a4:
					num = 4;
					break;
					IL_0032:
					num = 3;
					break;
				}
			}
		}

		private static Dictionary<string, fsMetaProperty[]> CreatePropertyLookup(fsMetaProperty[] properties, bool useLubanName, StringComparer comparer)
		{
			int num = 0;
			fsMetaProperty fsMetaProperty2 = default;
			int num2 = default;
			string key = default;
			Dictionary<string, List<fsMetaProperty>> dictionary2 = default;
			List<fsMetaProperty> value = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					fsMetaProperty2 = properties[num2];
					key = ((fsMetaProperty)(fsMetaProperty2)).GetJsonName(((useLubanName ? ((byte)1) : ((byte)0))) != 0);
					if (!dictionary2.TryGetValue(key, out value))
					{
						num = 2;
						break;
					}
					goto IL_0095;
				default:
					dictionary2 = new Dictionary<string, List<fsMetaProperty>>(comparer);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0081;
				case 1:
					num = ((num2 >= properties.Length) ? 3 : 4);
					break;
				case 2:
					value = new List<fsMetaProperty>();
					dictionary2.Add(key, value);
					goto IL_0095;
				case 5:
					value.Add(fsMetaProperty2);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0081;
				case 3:
					{
						Dictionary<string, fsMetaProperty[]> dictionary = new Dictionary<string, fsMetaProperty[]>(dictionary2.Count, comparer);
						Dictionary<string, List<fsMetaProperty>>.Enumerator enumerator = dictionary2.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return dictionary;
									}
									break;
								}
								KeyValuePair<string, List<fsMetaProperty>> current = enumerator.Current;
								dictionary.Add(current.Key, current.Value.ToArray());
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
					IL_0095:
					num = 5;
					break;
					IL_0081:
					num = 1;
					break;
				}
			}
		}

		private static void CollectProperties(List<fsMetaProperty> properties, Type reflectedType)
		{
			int num = 0;
			FieldInfo fieldInfo = default;
			int num3 = default;
			int num2 = default;
			FieldInfo[] array = default;
			Func<FieldInfo, Type, bool> func = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 5:
					if (fsMetaType.CanSerializeField((FieldInfo)(fieldInfo), (Type)(reflectedType)))
					{
						num = 6;
						break;
					}
					goto IL_012a;
				case 4:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0088;
				case 6:
					properties.Add(new fsMetaProperty(fieldInfo));
					goto IL_012a;
				case 7:
					num = ((num2 != 0) ? 8 : 5);
					break;
				case 1:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01b7;
				default:
					array = ((Type)(reflectedType)).RTGetFields();
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0088;
				case 11:
					num4 = (func(fieldInfo, reflectedType) ? 1 : 0);
					goto IL_01b7;
				case 9:
					num = ((num3 >= array.Length) ? 12 : 2);
					break;
				case 2:
					fieldInfo = array[num3];
					if (!(fieldInfo.DeclaringType != reflectedType))
					{
						num = 10;
						break;
					}
					goto IL_012a;
				case 3:
					fsMetaType.CollectProperties((List<fsMetaProperty>)(properties), (Type)(reflectedType.BaseType));
					return;
				case 8:
					properties.Add(new fsMetaProperty(fieldInfo));
					goto IL_012a;
				case 12:
					if (reflectedType.BaseType != null)
					{
						num = 3;
						break;
					}
					return;
				case 10:
					{
						Func<FieldInfo, Type, bool> customFliter = fsGlobalConfig.CustomFliter;
						if (customFliter == null)
						{
							func = customFliter;
							num = 1;
						}
						else
						{
							func = customFliter;
							num = 11;
						}
						break;
					}
					IL_012a:
					num = 4;
					break;
					IL_0088:
					num = 9;
					break;
					IL_01b7:
					num2 = num4;
					num = 7;
					break;
				}
			}
		}

		public static bool CanSerializeField(FieldInfo field, Type reflectedType)
		{
			int num = 12;
			int num3 = default;
			Type[] ignoreSerializeAttributes = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((num3 < fsGlobalConfig.SerializeAttributes.Length) ? 4 : 14);
					break;
				case 4:
					num = (((MemberInfo)(field)).RTIsDefined((Type)(fsGlobalConfig.SerializeAttributes[num3]), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) ? 0 : 6);
					break;
				case 5:
					ignoreSerializeAttributes = fsGlobalConfig.IgnoreSerializeAttributes;
					num2 = 0;
					goto IL_012e;
				case 9:
					num = ((!((MemberInfo)(field)).RTIsDefined<CompilerGeneratedAttribute>((((byte)(1))) != 0)) ? 5 : 15);
					break;
				case 2:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00c6;
				case 0:
					return (byte)(1) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((num2 < ignoreSerializeAttributes.Length) ? 16 : 2);
					break;
				case 6:
					num3 += 1;
					goto IL_00c6;
				case 7:
					return (byte)(0) != 0;
				case 16:
				{
					Type type = ignoreSerializeAttributes[num2];
					num = (((MemberInfo)(field)).RTIsDefined((Type)(type), (((byte)(1))) != 0) ? 3 : 8);
					break;
				}
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!typeof(Delegate).IsAssignableFrom(field.FieldType)) ? 9 : 13);
					break;
				default:
					num = ((!field.IsStatic) ? 1 : 7);
					break;
				case 8:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_012e;
				case 15:
					return (byte)(0) != 0;
				case 14:
					{
						return (byte)(0) != 0;
					}
					IL_00c6:
					num = 10;
					break;
					IL_012e:
					num = 11;
					break;
				}
			}
		}

		private static ObjectGenerator GetGenerator(Type reflectedType)
		{
			int num = 7;
			<>c__DisplayClass32_0 obj = default;
			ObjectGenerator result = default;
			while (true)
			{
				ObjectGenerator objectGenerator;
				switch (num)
				{
				case 10:
					if (obj.reflectedType.IsAbstract)
					{
						goto IL_00af;
					}
					num = 11;
					break;
				case 4:
					if (!obj.reflectedType.IsValueType)
					{
						num = 5;
						break;
					}
					goto IL_00f4;
				case 0:
					objectGenerator = (<>c.<>9__32_2 = () => string.Empty);
					goto IL_01dc;
				case 12:
					return obj.<GetGenerator>b__3;
				case 6:
					return obj.<GetGenerator>b__1;
				case 13:
					if (!fsMetaType.HasDefaultConstructor((Type)(obj.reflectedType)))
					{
						goto IL_00f4;
					}
					num = 3;
					break;
				case 9:
					return result;
				case 11:
					num = ((!obj.reflectedType.IsArray) ? 1 : 6);
					break;
				case 8:
					return obj.<GetGenerator>b__0;
				case 2:
					objectGenerator = <>c.<>9__32_2;
					if (objectGenerator == null)
					{
						result = objectGenerator;
						num = 0;
						break;
					}
					goto IL_01dc;
				case 5:
					if (!((Type)(obj.reflectedType)).RTIsDefined<fsUninitialized>((((byte)(1))) != 0))
					{
						num = 13;
						break;
					}
					goto IL_00f4;
				default:
					obj = new <>c__DisplayClass32_0();
					obj.reflectedType = reflectedType;
					if (!obj.reflectedType.IsInterface)
					{
						num = 10;
						break;
					}
					goto IL_00af;
				case 1:
					num = ((obj.reflectedType == typeof(string)) ? 2 : 4);
					break;
				case 3:
					{
						return obj.<GetGenerator>b__4;
					}
					IL_01dc:
					result = objectGenerator;
					num = 9;
					break;
					IL_00af:
					num = 8;
					break;
					IL_00f4:
					num = 12;
					break;
				}
			}
		}

		private static bool HasDefaultConstructor(Type reflectedType)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 1:
					num = (reflectedType.IsValueType ? 4 : 3);
					break;
				default:
					num = ((!reflectedType.IsArray) ? 1 : 0);
					break;
				case 4:
					return (byte)(1) != 0;
				case 3:
					return ((Type)(reflectedType)).RTGetDefaultConstructor() != null;
				}
			}
		}

		public object GetDefaultInstance()
		{
			return _defaultInstances.GetOrAdd(((fsMetaType)(this)).reflectedType, (Type _) => ((fsMetaType)(this)).CreateInstance());
		}

		public object CreateInstance()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return generator();
				case 0:
					throw new Exception(ZString.Concat((string)("Cant create instance generator for "), (Type)(((fsMetaType)(this)).reflectedType)));
				}
				num = ((generator == null) ? 0 : 1);
			}
		}
	}
}
