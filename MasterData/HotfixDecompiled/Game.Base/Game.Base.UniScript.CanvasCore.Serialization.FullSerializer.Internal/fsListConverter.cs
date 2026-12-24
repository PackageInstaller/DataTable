namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer.Internal
{
	public class fsListConverter : fsConverter
	{
		public override bool CanProcess(Type type)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return type.GetGenericTypeDefinition() == typeof(List<>);
				case 2:
					return (byte)(0) != 0;
				}
				num = (type.IsGenericType ? 1 : 2);
			}
		}

		public override object CreateInstance(fsData data, Type storageType)
		{
			return ((fsMetaType)(fsMetaType.Get((Type)(storageType)))).CreateInstance();
		}

		public unsafe override fsResult TrySerialize(object instance_, out fsData serialized, Type storageType)
		{
			int num = 1;
			object obj = default;
			IList list = default;
			int num2 = default;
			Type type = default;
			fsData fsData4 = default;
			fsResult success = default;
			List<fsData> list2 = default;
			fsData fsData6 = default;
			Type fieldType = default;
			fsData fsData3 = default;
			while (true)
			{
				fsData fsData5;
				Type type2;
				switch (num)
				{
				case 5:
					obj = (list[num2] = ((fsMetaType)(fsMetaType.Get((Type)(type)))).CreateInstance());
					goto IL_0071;
				case 10:
					fsData5 = fsData4;
					type2 = obj.GetType();
					goto IL_01ee;
				case 2:
					if (num2 < list.Count)
					{
						num = 3;
						break;
					}
					return success;
				default:
					list = (IList)instance_;
					success = fsResult.Success;
					type = ((Type)(storageType)).RTGetGenericArguments()[0];
					serialized = fsData.CreateList((list.Count));
					list2 = ((fsData)(serialized)).AsList;
					num2 = 0;
					goto IL_0068;
				case 0:
					fsData6.FieldType = fieldType;
					list2.Add(fsData3);
					goto IL_01ba;
				case 7:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0068;
				case 6:
					fsData5 = fsData4;
					type2 = type;
					goto IL_01ee;
				case 4:
					if (((Type)(type)).RTIsDefined<fsAutoInstance>((((byte)(1))) != 0))
					{
						num = 5;
						break;
					}
					goto IL_0071;
				case 9:
				{
					fsResult fsResult2 = ((fsSerializer)(Serializer)).TrySerialize((Type)(type), (obj), out *(fsData*)((UIntPtr)(&fsData3)));
					((fsResult*)((nint)(&success)))->AddMessages((fsResult2));
					if (!((fsResult*)((nint)(&fsResult2)))->Failed)
					{
						num = 8;
						break;
					}
					goto IL_01ba;
				}
				case 3:
					obj = list[num2];
					if (obj == null)
					{
						num = 4;
						break;
					}
					goto IL_0071;
				case 8:
					{
						fsData fsData2 = fsData3;
						if (obj == null)
						{
							fsData4 = fsData2;
							num = 6;
						}
						else
						{
							fsData4 = fsData2;
							num = 10;
						}
						break;
					}
					IL_0071:
					num = 9;
					break;
					IL_01ee:
					fieldType = type2;
					fsData6 = fsData5;
					num = 0;
					break;
					IL_01ba:
					num = 7;
					break;
					IL_0068:
					num = 2;
					break;
				}
			}
		}

		public unsafe override fsResult TryDeserialize(fsData data, ref object instance_, Type storageType)
		{
			int num = 2;
			object value = default;
			fsResult fsResult3 = default;
			int num3 = default;
			Type type = default;
			int num2 = default;
			fsResult fsResult4 = default;
			IList list = default;
			object value2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					value = null;
					fsResult3 = ((fsSerializer)(Serializer)).TryDeserialize((fsData)(((fsData)(data)).AsList[num3]), (Type)(type), ref *(object*)((UIntPtr)(&value)));
					num = (((fsResult*)((nint)(&fsResult3)))->Failed ? 6 : 9);
					continue;
				case 10:
					num2 = 0;
					goto IL_0260;
				case 6:
					((fsResult*)((nint)(&fsResult4)))->AddMessage((string)(fsResult3.ToString()));
					goto IL_008f;
				case 12:
					if (((fsData)(data)).AsList.Count != 0)
					{
						num = 3;
						continue;
					}
					return fsResult.Success;
				case 1:
					num2 += 1;
					goto IL_0260;
				case 11:
					if (num3 < ((fsData)(data)).AsList.Count)
					{
						num = 8;
						continue;
					}
					return fsResult4;
				case 7:
					list.Clear();
					((Type)(list.GetType())).RTGetProperty((string)("Capacity")).SetValue(list, ((fsData)(data)).AsList.Count);
					num3 = 0;
					goto IL_0287;
				case 0:
				{
					value2 = list[num2];
					fsResult fsResult2 = ((fsSerializer)(Serializer)).TryDeserialize((fsData)(((fsData)(data)).AsList[num2]), (Type)(type), ref *(object*)((UIntPtr)(&value2)));
					if (!((fsResult*)((nint)(&fsResult2)))->Failed)
					{
						num = 5;
						continue;
					}
					goto IL_00f7;
				}
				case 5:
					list[num2] = value2;
					goto IL_00f7;
				case 14:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0287;
				case 3:
					type = ((Type)(storageType)).RTGetGenericArguments()[0];
					if (list.Count == ((fsData)(data)).AsList.Count)
					{
						num = 4;
						continue;
					}
					goto IL_02f3;
				case 9:
					list.Add(value);
					goto IL_008f;
				case 13:
					if (num2 >= ((fsData)(data)).AsList.Count)
					{
						return fsResult.Success;
					}
					num = 0;
					continue;
				case 4:
					{
						if (((fsMetaType)(fsMetaType.Get((Type)(type)))).DeserializeOverwriteRequest)
						{
							num = 10;
							continue;
						}
						goto IL_02f3;
					}
					IL_008f:
					num = 14;
					continue;
					IL_02f3:
					num = 7;
					continue;
					IL_0260:
					num = 13;
					continue;
					IL_00f7:
					num = 1;
					continue;
					IL_0287:
					num = 11;
					continue;
				}
				list = (IList)instance_;
				fsResult4 = fsResult.Success;
				fsResult fsResult5 = (fsResult4 = (fsResult4) + (((fsBaseConverter)(this)).CheckType((fsData)(data), (fsDataType)(ExprUtility.Multiply((-1691519837), (0))))));
				if (!((fsResult*)((nint)(&fsResult5)))->Failed)
				{
					num = 12;
					continue;
				}
				return fsResult4;
			}
		}
	}
}
