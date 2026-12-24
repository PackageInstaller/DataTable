namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer.Internal
{
	public class fsConcurrentDictionaryConverter : fsConverter
	{
		public override bool CanProcess(Type type)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return type.GetGenericTypeDefinition() == typeof(ConcurrentDictionary<, >);
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = (type.IsGenericType ? 0 : 1);
			}
		}

		public override object CreateInstance(fsData data, Type storageType)
		{
			return ((fsMetaType)(fsMetaType.Get((Type)(storageType)))).CreateInstance();
		}

		public unsafe override fsResult TrySerialize(object instance_, out fsData serialized, Type storageType)
		{
			int num = 10;
			fsResult fsResult2 = default;
			Type type2 = default;
			IDictionaryEnumerator enumerator = default;
			fsData fsData2 = default;
			Type type = default;
			bool flag = default;
			List<fsData> list = default;
			List<fsData> list2 = default;
			fsData fsData4 = default;
			int num3 = default;
			fsData fsData5 = default;
			fsData fsData8 = default;
			int num2 = default;
			fsData fsData6 = default;
			Dictionary<string, fsData> dictionary3 = default;
			fsData fsData3 = default;
			Type fieldType = default;
			List<fsData> list3 = default;
			while (true)
			{
				fsResult fsResult3;
				fsData fsData9;
				Type type3;
				switch (num)
				{
				case 7:
					fsResult3 = (fsResult2 = (fsResult2) + (((fsSerializer)(Serializer)).TrySerialize((Type)(type2), (enumerator.Value), out *(fsData*)((UIntPtr)(&fsData2)))));
					if (((fsResult*)((nint)(&fsResult3)))->Failed)
					{
						return fsResult2;
					}
					num = 6;
					continue;
				default:
				{
					serialized = fsData.Null;
					fsResult2 = fsResult.Success;
					IDictionary dictionary2 = (IDictionary)instance_;
					Type[] array = ((Type)(dictionary2.GetType())).RTGetGenericArguments();
					type = array[0];
					type2 = array[ExprUtility.Xor((-2097817526), (-2097817525))];
					flag = (byte)(1) != 0;
					list = new List<fsData>(dictionary2.Count);
					list2 = new List<fsData>(dictionary2.Count);
					enumerator = dictionary2.GetEnumerator();
					goto IL_02a4;
				}
				case 8:
				{
					fsData4 = list[num3];
					fsData5 = list2[num3];
					fsData5.FieldName = ((fsData)(fsData4)).AsString;
					fsData fsData7 = fsData5;
					if (((fsData)(fsData5)).Value == null)
					{
						fsData8 = fsData7;
						num = 13;
					}
					else
					{
						fsData8 = fsData7;
						num = 9;
					}
					continue;
				}
				case 0:
					if (num2 >= list.Count)
					{
						break;
					}
					num = 2;
					continue;
				case 3:
					if (num3 >= list.Count)
					{
						break;
					}
					num = 8;
					continue;
				case 13:
					fsData9 = fsData8;
					type3 = type2;
					goto IL_03b8;
				case 6:
					fsData2.FieldType = enumerator.Value.GetType();
					list.Add(fsData6);
					list2.Add(fsData2);
					flag &= ((fsData)(fsData6)).IsString;
					goto IL_02a4;
				case 4:
					serialized = fsData.CreateDictionary();
					dictionary3 = ((fsData)(serialized)).AsDictionary;
					num3 = 0;
					goto IL_01e9;
				case 9:
					fsData9 = fsData8;
					type3 = ((fsData)(fsData5)).Value.GetType();
					goto IL_03b8;
				case 1:
					fsResult3 = (fsResult2 = (fsResult2) + (((fsSerializer)(Serializer)).TrySerialize((Type)(type), (enumerator.Key), out *(fsData*)((UIntPtr)(&fsData6)))));
					if (((fsResult*)((nint)(&fsResult3)))->Failed)
					{
						return fsResult2;
					}
					num = 7;
					continue;
				case 11:
					fsData3.FieldType = fieldType;
					dictionary3[((fsData)(fsData4)).AsString] = fsData5;
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01e9;
				case 5:
					if (enumerator.MoveNext())
					{
						num = 1;
					}
					else
					{
						num = (flag ? 4 : 12);
					}
					continue;
				case 12:
					serialized = fsData.CreateList((list.Count));
					list3 = ((fsData)(serialized)).AsList;
					num2 = 0;
					goto IL_0314;
				case 2:
					{
						fsData value = list[num2];
						fsData value2 = list2[num2];
						Dictionary<string, fsData> dictionary = new Dictionary<string, fsData>();
						dictionary["Key"] = value;
						dictionary["Value"] = value2;
						list3.Add(new fsData(dictionary));
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0314;
					}
					IL_0314:
					num = 0;
					continue;
					IL_02a4:
					num = 5;
					continue;
					IL_01e9:
					num = 3;
					continue;
					IL_03b8:
					fieldType = type3;
					fsData3 = fsData9;
					num = 11;
					continue;
				}
				break;
			}
			return fsResult2;
		}

		public unsafe override fsResult TryDeserialize(fsData data, ref object instance_, Type storageType)
		{
			int num = 1;
			IDictionary dictionary = default;
			fsResult fsResult3 = default;
			Type type2 = default;
			Type type = default;
			List<fsData> list = default;
			int num2 = default;
			fsData fsData5 = default;
			object value3 = default;
			object key2 = default;
			fsData fsData4 = default;
			fsData fsData3 = default;
			KeyValuePair<string, fsData> current = default;
			fsData value2 = default;
			object key = default;
			object value = default;
			while (true)
			{
				fsResult fsResult2;
				switch (num)
				{
				default:
				{
					dictionary = (IDictionary)instance_;
					fsResult3 = fsResult.Success;
					Type[] array = ((Type)(dictionary.GetType())).RTGetGenericArguments();
					type2 = array[0];
					type = array[1];
					dictionary.Clear();
					if (((fsData)(data)).IsDictionary)
					{
						break;
					}
					num = 6;
					while (true)
					{
						switch (num)
						{
						case 1:
						{
							fsDataType[] array2 = new fsDataType[2];
							array2[1] = (fsDataType)(1);
							return ((fsBaseConverter)(this)).FailExpectedType((fsData)(data), (array2));
						}
						case 3:
							list = ((fsData)(data)).AsList;
							num2 = 0;
							goto IL_0471;
						case 8:
							fsResult2 = (fsResult3 = (fsResult3) + (((fsSerializer)(Serializer)).TryDeserialize((fsData)(fsData5), (Type)(type), ref *(object*)((UIntPtr)(&value3)))));
							if (((fsResult*)((nint)(&fsResult2)))->Failed)
							{
								return fsResult3;
							}
							num = 0;
							break;
						case 7:
							key2 = null;
							value3 = null;
							fsResult2 = (fsResult3 = (fsResult3) + (((fsSerializer)(Serializer)).TryDeserialize((fsData)(fsData4), (Type)(type2), ref *(object*)((UIntPtr)(&key2)))));
							if (((fsResult*)((nint)(&fsResult2)))->Failed)
							{
								return fsResult3;
							}
							num = 8;
							break;
						case 2:
							fsResult2 = (fsResult3 = (fsResult3) + (((fsBaseConverter)(this)).CheckKey((fsData)(fsData3), (string)("Key"), out *(fsData*)((UIntPtr)(&fsData4)))));
							if (!((fsResult*)((nint)(&fsResult2)))->Failed)
							{
								num = 5;
								break;
							}
							return fsResult3;
						default:
							num = ((!((fsData)(data)).IsList) ? 1 : 3);
							break;
						case 0:
							dictionary.Add(key2, value3);
							num2 += 1;
							goto IL_0471;
						case 5:
							fsResult2 = (fsResult3 = (fsResult3) + (((fsBaseConverter)(this)).CheckKey((fsData)(fsData3), (string)("Value"), out *(fsData*)((UIntPtr)(&fsData5)))));
							if (((fsResult*)((nint)(&fsResult2)))->Failed)
							{
								return fsResult3;
							}
							num = 7;
							break;
						case 9:
							fsData3 = list[num2];
							fsResult2 = (fsResult3 = (fsResult3) + (((fsBaseConverter)(this)).CheckType((fsData)(fsData3), (fsDataType)(1))));
							if (((fsResult*)((nint)(&fsResult2)))->Failed)
							{
								return fsResult3;
							}
							num = 2;
							break;
						case 4:
							{
								if (num2 >= list.Count)
								{
									return fsResult3;
								}
								num = 9;
								break;
							}
							IL_0471:
							num = 4;
							break;
						}
					}
				}
				case 0:
				{
					Dictionary<string, fsData>.Enumerator enumerator = ((fsData)(data)).AsDictionary.GetEnumerator();
					fsResult result;
					try
					{
						while (true)
						{
							IL_01d8:
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 2:
									result = fsResult3;
									goto end_IL_0096;
								case 3:
								{
									fsData fsData2 = new fsData(current.Key);
									value2 = current.Value;
									key = null;
									value = null;
									result = (fsResult3 = (fsResult3) + (((fsSerializer)(Serializer)).TryDeserialize((fsData)(fsData2), (Type)(type2), ref *(object*)((UIntPtr)(&key)))));
									num = (((fsResult*)((nint)(&result)))->Failed ? 2 : 6);
									continue;
								}
								case 5:
									result = fsResult3;
									goto end_IL_0096;
								case 4:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return fsResult3;
								default:
									current = enumerator.Current;
									if (!fsSerializer.IsReservedKeyword((string)(current.Key)))
									{
										num = 3;
										continue;
									}
									break;
								case 6:
									fsResult2 = (fsResult3 = (fsResult3) + (((fsSerializer)(Serializer)).TryDeserialize((fsData)(value2), (Type)(type), ref *(object*)((UIntPtr)(&value)))));
									num = (((fsResult*)((nint)(&fsResult2)))->Failed ? 5 : 0);
									continue;
								case 0:
									dictionary.Add(key, value);
									break;
								}
								goto IL_01d8;
								continue;
								end_IL_0096:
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
					return result;
				}
				}
				num = 0;
			}
		}
	}
}
