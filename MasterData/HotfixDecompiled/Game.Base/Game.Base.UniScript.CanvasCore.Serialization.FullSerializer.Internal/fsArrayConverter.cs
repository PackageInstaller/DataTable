namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer.Internal
{
	public class fsArrayConverter : fsConverter
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<Type, Array> <>9__7_0;

			internal Array <GetEmptyArray>b__7_0(Type type)
			{
				return Array.CreateInstance(type, 0);
			}
		}

		private static readonly ConcurrentDictionary<Type, Array> EmptyArrayCache = new ConcurrentDictionary<Type, Array>();

		public override bool CanProcess(Type type)
		{
			return type.IsArray;
		}

		public override bool RequestCycleSupport(Type storageType)
		{
			return (byte)(0) != 0;
		}

		public override bool RequestInheritanceSupport(Type storageType)
		{
			return (byte)(0) != 0;
		}

		public unsafe override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
		{
			int num = 1;
			fsData fsData5 = default;
			object obj = default;
			fsData fsData3 = default;
			IList list = default;
			Type elementType = default;
			fsResult success = default;
			List<fsData> list2 = default;
			int num2 = default;
			fsData fsData4 = default;
			Type fieldType = default;
			while (true)
			{
				fsData fsData2;
				Type type;
				switch (num)
				{
				case 4:
				{
					fsData fsData6 = fsData5;
					if (obj == null)
					{
						fsData3 = fsData6;
						num = 5;
					}
					else
					{
						fsData3 = fsData6;
						num = 6;
					}
					break;
				}
				default:
					list = (Array)instance;
					elementType = storageType.GetElementType();
					success = fsResult.Success;
					serialized = fsData.CreateList((list.Count));
					list2 = ((fsData)(serialized)).AsList;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0104;
				case 0:
					fsData4.FieldType = fieldType;
					list2.Add(fsData5);
					goto IL_0050;
				case 7:
				{
					obj = list[num2];
					fsResult fsResult2 = ((fsSerializer)(Serializer)).TrySerialize((Type)(elementType), (obj), out *(fsData*)((UIntPtr)(&fsData5)));
					((fsResult*)((nint)(&success)))->AddMessages((fsResult2));
					if (!((fsResult*)((nint)(&fsResult2)))->Failed)
					{
						num = 4;
						break;
					}
					goto IL_0050;
				}
				case 6:
					fsData2 = fsData3;
					type = obj.GetType();
					goto IL_015e;
				case 2:
					num2 += 1;
					goto IL_0104;
				case 3:
					if (num2 < list.Count)
					{
						num = 7;
						break;
					}
					return success;
				case 5:
					{
						fsData2 = fsData3;
						type = elementType;
						goto IL_015e;
					}
					IL_0104:
					num = 3;
					break;
					IL_015e:
					fieldType = type;
					fsData4 = fsData2;
					num = 0;
					break;
					IL_0050:
					num = 2;
					break;
				}
			}
		}

		public unsafe override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
		{
			int num = 3;
			ArrayList arrayList = default;
			List<fsData> list = default;
			int count = default;
			int num2 = default;
			fsData fsData2 = default;
			object value = default;
			fsResult fsResult2 = default;
			Type elementType = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					arrayList = new ArrayList(list.Count);
					count = arrayList.Count;
					num2 = 0;
					goto IL_008e;
				case 8:
					num = ((num2 < list.Count) ? 11 : 6);
					break;
				case 2:
					num = ((num2 < count) ? 5 : 7);
					break;
				case 11:
					fsData2 = list[num2];
					value = null;
					if (num2 < count)
					{
						num = 10;
						break;
					}
					goto IL_0047;
				case 10:
					value = arrayList[num2];
					goto IL_0047;
				default:
				{
					fsResult2 = fsResult.Success;
					fsResult fsResult4 = (fsResult2 = (fsResult2) + (((fsBaseConverter)(this)).CheckType((fsData)(data), (fsDataType)(ExprUtility.Multiply((-1691519837), (0))))));
					if (!((fsResult*)((nint)(&fsResult4)))->Failed)
					{
						num = 12;
						break;
					}
					return fsResult2;
				}
				case 0:
				{
					fsResult fsResult3 = ((fsSerializer)(Serializer)).TryDeserialize((fsData)(fsData2), (Type)(elementType), ref *(object*)((UIntPtr)(&value)));
					((fsResult*)((nint)(&fsResult2)))->AddMessages((fsResult3));
					if (!((fsResult*)((nint)(&fsResult3)))->Failed)
					{
						num = 2;
						break;
					}
					goto IL_01c0;
				}
				case 12:
					elementType = storageType.GetElementType();
					list = ((fsData)(data)).AsList;
					num = ((list.Count == 0) ? 4 : 9);
					break;
				case 5:
					arrayList[num2] = value;
					goto IL_01c0;
				case 7:
					arrayList.Add(value);
					goto IL_01c0;
				case 4:
					instance = fsArrayConverter.GetEmptyArray((Type)(elementType));
					return fsResult2;
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_008e;
				case 6:
					{
						instance = arrayList.ToArray(elementType);
						return fsResult2;
					}
					IL_0047:
					num = 0;
					break;
					IL_01c0:
					num = 1;
					break;
					IL_008e:
					num = 8;
					break;
				}
			}
		}

		public override object CreateInstance(fsData data, Type storageType)
		{
			return ((fsMetaType)(fsMetaType.Get((Type)(storageType)))).CreateInstance();
		}

		private static Array GetEmptyArray(Type elementType)
		{
			int num = 0;
			ConcurrentDictionary<Type, Array> concurrentDictionary = default;
			Type type = default;
			Func<Type, Array> valueFactory = default;
			while (true)
			{
				ConcurrentDictionary<Type, Array> concurrentDictionary2;
				Type type2;
				Func<Type, Array> func;
				switch (num)
				{
				case 2:
					concurrentDictionary2 = concurrentDictionary;
					type2 = type;
					func = (<>c.<>9__7_0 = (Type elementType2) => Array.CreateInstance(elementType2, 0));
					goto IL_0059;
				default:
					concurrentDictionary2 = EmptyArrayCache;
					type2 = elementType;
					func = <>c.<>9__7_0;
					if (func == null)
					{
						valueFactory = func;
						type = type2;
						concurrentDictionary = concurrentDictionary2;
						num = 2;
						break;
					}
					goto IL_0059;
				case 1:
					{
						return concurrentDictionary.GetOrAdd(type, valueFactory);
					}
					IL_0059:
					valueFactory = func;
					type = type2;
					concurrentDictionary = concurrentDictionary2;
					num = 1;
					break;
				}
			}
		}
	}
}
