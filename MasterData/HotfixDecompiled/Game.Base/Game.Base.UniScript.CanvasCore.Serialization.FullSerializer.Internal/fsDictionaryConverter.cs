namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer.Internal
{
	public class fsDictionaryConverter : fsConverter
	{
		public override bool CanProcess(Type type)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return type.GetGenericTypeDefinition() == typeof(Dictionary<, >);
				case 0:
					return (byte)(0) != 0;
				}
				num = (type.IsGenericType ? 1 : 0);
			}
		}

		public override object CreateInstance(fsData data, Type storageType)
		{
			return ((fsMetaType)(fsMetaType.Get((Type)(storageType)))).CreateInstance();
		}

		public unsafe override fsResult TrySerialize(object instance_, out fsData serialized, Type storageType)
		{
			int num = 1;
			Dictionary<string, fsData> dictionary = default;
			int num2 = default;
			List<fsData> list = default;
			int num3 = default;
			List<fsData> list2 = default;
			List<fsData> list3 = default;
			fsResult fsResult3 = default;
			Type type3 = default;
			IDictionaryEnumerator enumerator = default;
			fsData fsData3 = default;
			Type type2 = default;
			fsData fsData2 = default;
			fsData fsData8 = default;
			fsData fsData6 = default;
			fsData fsData5 = default;
			bool flag = default;
			fsData fsData7 = default;
			Type fieldType = default;
			while (true)
			{
				fsResult fsResult2;
				fsData fsData4;
				Type type;
				switch (num)
				{
				case 9:
					serialized = fsData.CreateDictionary();
					dictionary = ((fsData)(serialized)).AsDictionary;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d9;
				case 13:
				{
					fsData value = list[num3];
					fsData value2 = list2[num3];
					Dictionary<string, fsData> dictionary2 = new Dictionary<string, fsData>();
					dictionary2["Key"] = value;
					dictionary2["Value"] = value2;
					list3.Add(new fsData(dictionary2));
					num3 += 1;
					goto IL_0372;
				}
				case 3:
					fsResult2 = (fsResult3 = (fsResult3) + (((fsSerializer)(Serializer)).TrySerialize((Type)(type3), (enumerator.Key), out *(fsData*)((UIntPtr)(&fsData3)))));
					if (!((fsResult*)((nint)(&fsResult2)))->Failed)
					{
						num = 12;
						continue;
					}
					return fsResult3;
				case 12:
					fsResult2 = (fsResult3 = (fsResult3) + (((fsSerializer)(Serializer)).TrySerialize((Type)(type2), (enumerator.Value), out *(fsData*)((UIntPtr)(&fsData2)))));
					if (((fsResult*)((nint)(&fsResult2)))->Failed)
					{
						return fsResult3;
					}
					num = 7;
					continue;
				case 4:
					if (num2 >= list.Count)
					{
						break;
					}
					num = 0;
					continue;
				case 0:
				{
					fsData8 = list[num2];
					fsData6 = list2[num2];
					fsData6.FieldName = ((fsData)(fsData8)).AsString;
					fsData fsData9 = fsData6;
					if (((fsData)(fsData6)).Value == null)
					{
						fsData5 = fsData9;
						num = 5;
					}
					else
					{
						fsData5 = fsData9;
						num = 11;
					}
					continue;
				}
				case 2:
					serialized = fsData.CreateList((list.Count));
					list3 = ((fsData)(serialized)).AsList;
					num3 = 0;
					goto IL_0372;
				default:
				{
					serialized = fsData.Null;
					fsResult3 = fsResult.Success;
					IDictionary dictionary3 = (IDictionary)instance_;
					Type[] array = ((Type)(dictionary3.GetType())).RTGetGenericArguments();
					type3 = array[0];
					type2 = array[1];
					flag = (byte)(1) != 0;
					list = new List<fsData>(dictionary3.Count);
					list2 = new List<fsData>(dictionary3.Count);
					enumerator = dictionary3.GetEnumerator();
					goto IL_0324;
				}
				case 5:
					fsData4 = fsData5;
					type = type2;
					goto IL_03a6;
				case 6:
					if (enumerator.MoveNext())
					{
						num = 3;
					}
					else
					{
						num = (flag ? 9 : 2);
					}
					continue;
				case 10:
					if (num3 < list.Count)
					{
						num = 13;
						continue;
					}
					break;
				case 8:
					fsData7.FieldType = fieldType;
					dictionary[((fsData)(fsData8)).AsString] = fsData6;
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00d9;
				case 11:
					fsData4 = fsData5;
					type = ((fsData)(fsData6)).Value.GetType();
					goto IL_03a6;
				case 7:
					{
						fsData2.FieldType = enumerator.Value.GetType();
						list.Add(fsData3);
						list2.Add(fsData2);
						flag &= ((fsData)(fsData3)).IsString;
						goto IL_0324;
					}
					IL_00d9:
					num = 4;
					continue;
					IL_0372:
					num = 10;
					continue;
					IL_03a6:
					fieldType = type;
					fsData7 = fsData4;
					num = 8;
					continue;
					IL_0324:
					num = 6;
					continue;
				}
				break;
			}
			return fsResult3;
		}

		public unsafe override fsResult TryDeserialize(fsData data, ref object instance_, Type storageType)
		{
			int num = 0;
			IDictionary dictionary = default;
			fsResult fsResult2 = default;
			Type type2 = default;
			Type type = default;
			fsData fsData4 = default;
			fsData fsData5 = default;
			int num2 = default;
			List<fsData> list = default;
			object key2 = default;
			object value3 = default;
			fsData fsData3 = default;
			fsData value2 = default;
			object value = default;
			KeyValuePair<string, fsData> current = default;
			object key = default;
			while (true)
			{
				fsResult fsResult3;
				switch (num)
				{
				default:
				{
					dictionary = (IDictionary)instance_;
					fsResult2 = fsResult.Success;
					Type[] array = ((Type)(dictionary.GetType())).RTGetGenericArguments();
					type2 = array[ExprUtility.Multiply((-1691519837), (0))];
					type = array[1];
					dictionary.Clear();
					if (((fsData)(data)).IsDictionary)
					{
						break;
					}
					num = 1;
					while (true)
					{
						switch (num)
						{
						case 0:
							fsResult3 = (fsResult2 = (fsResult2) + (((fsBaseConverter)(this)).CheckKey((fsData)(fsData4), (string)("Key"), out *(fsData*)((UIntPtr)(&fsData5)))));
							if (((fsResult*)((nint)(&fsResult3)))->Failed)
							{
								return fsResult2;
							}
							num = 6;
							break;
						case 5:
						{
							fsDataType[] array2 = new fsDataType[2];
							array2[ExprUtility.Xor((-2097817526), (-2097817525))] = (fsDataType)(1);
							return ((fsBaseConverter)(this)).FailExpectedType((fsData)(data), (array2));
						}
						case 7:
							if (num2 < list.Count)
							{
								num = 4;
								break;
							}
							return fsResult2;
						case 3:
							dictionary.Add(key2, value3);
							num2 = ExprUtility.Add((num2), (1));
							goto IL_0309;
						case 2:
							key2 = null;
							value3 = null;
							fsResult3 = (fsResult2 = (fsResult2) + (((fsSerializer)(Serializer)).TryDeserialize((fsData)(fsData5), (Type)(type2), ref *(object*)((UIntPtr)(&key2)))));
							if (!((fsResult*)((nint)(&fsResult3)))->Failed)
							{
								num = 8;
								break;
							}
							return fsResult2;
						default:
							num = (((fsData)(data)).IsList ? 9 : 5);
							break;
						case 9:
							list = ((fsData)(data)).AsList;
							num2 = 0;
							goto IL_0309;
						case 6:
							fsResult3 = (fsResult2 = (fsResult2) + (((fsBaseConverter)(this)).CheckKey((fsData)(fsData4), (string)("Value"), out *(fsData*)((UIntPtr)(&fsData3)))));
							if (((fsResult*)((nint)(&fsResult3)))->Failed)
							{
								return fsResult2;
							}
							num = 2;
							break;
						case 4:
							fsData4 = list[num2];
							fsResult3 = (fsResult2 = (fsResult2) + (((fsBaseConverter)(this)).CheckType((fsData)(fsData4), (fsDataType)(1))));
							if (!((fsResult*)((nint)(&fsResult3)))->Failed)
							{
								num = 0;
								break;
							}
							return fsResult2;
						case 8:
							{
								fsResult3 = (fsResult2 = (fsResult2) + (((fsSerializer)(Serializer)).TryDeserialize((fsData)(fsData3), (Type)(type), ref *(object*)((UIntPtr)(&value3)))));
								if (!((fsResult*)((nint)(&fsResult3)))->Failed)
								{
									num = 3;
									break;
								}
								return fsResult2;
							}
							IL_0309:
							num = 7;
							break;
						}
					}
				}
				case 1:
				{
					Dictionary<string, fsData>.Enumerator enumerator = ((fsData)(data)).AsDictionary.GetEnumerator();
					fsResult result;
					try
					{
						while (true)
						{
							IL_0189:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 6:
									fsResult3 = (fsResult2 = (fsResult2) + (((fsSerializer)(Serializer)).TryDeserialize((fsData)(value2), (Type)(type), ref *(object*)((UIntPtr)(&value)))));
									num = ((!((fsResult*)((nint)(&fsResult3)))->Failed) ? 5 : 3);
									continue;
								case 0:
									result = fsResult2;
									goto end_IL_00a2;
								case 3:
									result = fsResult2;
									goto end_IL_00a2;
								case 1:
								{
									fsData fsData2 = new fsData(current.Key);
									value2 = current.Value;
									key = null;
									value = null;
									result = (fsResult2 = (fsResult2) + (((fsSerializer)(Serializer)).TryDeserialize((fsData)(fsData2), (Type)(type2), ref *(object*)((UIntPtr)(&key)))));
									num = ((!((fsResult*)((nint)(&result)))->Failed) ? 6 : 0);
									continue;
								}
								case 2:
									if (enumerator.MoveNext())
									{
										num = 4;
										continue;
									}
									return fsResult2;
								default:
									current = enumerator.Current;
									if (!fsSerializer.IsReservedKeyword((string)(current.Key)))
									{
										num = 1;
										continue;
									}
									break;
								case 5:
									dictionary.Add(key, value);
									break;
								}
								goto IL_0189;
								continue;
								end_IL_00a2:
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
				num = 1;
			}
		}
	}
}
