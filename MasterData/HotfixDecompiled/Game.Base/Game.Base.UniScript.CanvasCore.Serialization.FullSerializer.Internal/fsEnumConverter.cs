namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer.Internal
{
	public class fsEnumConverter : fsConverter
	{
		public override bool CanProcess(Type type)
		{
			return type.IsEnum;
		}

		public override bool RequestCycleSupport(Type storageType)
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public override bool RequestInheritanceSupport(Type storageType)
		{
			return (byte)(0) != 0;
		}

		public override object CreateInstance(fsData data, Type storageType)
		{
			return Enum.ToObject(storageType, (object)(0));
		}

		public unsafe override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
		{
			int num;
			if (fsGlobalConfig.LubanMode)
			{
				num = 2;
			}
			else
			{
				num = (fsGlobalConfig.SerializeEnumsAsInteger ? 6 : 1);
			}
			string str = default;
			StringBuilder stringBuilder = default;
			object current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Type)(storageType)).RTIsDefined<FlagsAttribute>((((byte)(0))) != 0))
					{
						num = 7;
						continue;
					}
					num = 1;
					goto IL_025c;
				case 0:
					serialized = new fsData(str);
					break;
				default:
					num = ((!((Type)(storageType)).RTIsDefined<FlagsAttribute>((((byte)(0))) != 0)) ? 5 : 3);
					continue;
				case 6:
					serialized = new fsData(Convert.ToInt64(instance));
					break;
				case 5:
					serialized = new fsData(fsEnumConverter.GetLubanSerializedName((Type)(storageType), (instance)));
					break;
				case 3:
					num = (fsEnumConverter.TryGetLubanFlagsSerializedName((Type)(storageType), (instance), out *(string*)((UIntPtr)(&str))) ? 0 : 4);
					continue;
				case 4:
					serialized = null;
					return fsResult.Fail((string)(ZString.Concat((string)("Cannot serialize undefined flags value "), (instance), (string)(" on type "), (Type)(storageType))));
				case 7:
					{
						long num2 = Convert.ToInt64(instance);
						stringBuilder = new StringBuilder();
						bool flag = (byte)(1) != 0;
						IEnumerator enumerator = Enum.GetValues(storageType).GetEnumerator();
						try
						{
							while (true)
							{
								IL_0211:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_017a;
										}
										num = 1;
										continue;
									case 3:
										flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										stringBuilder.Append(current.ToString());
										break;
									case 2:
										stringBuilder.Append(",");
										goto IL_01c8;
									default:
										{
											current = enumerator.Current;
											long num3 = Convert.ToInt64(current);
											if ((num2 & num3) != num3)
											{
												break;
											}
											if (!flag)
											{
												num = 2;
												continue;
											}
											goto IL_01c8;
										}
										IL_01c8:
										num = 3;
										continue;
									}
									goto IL_0211;
									continue;
									end_IL_017a:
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
								if (enumerator is IDisposable disposable)
								{
									disposable.Dispose();
								}
								break;
							}
						}
						num = 0;
						goto IL_025c;
					}
					IL_025c:
					switch (num)
					{
					default:
						serialized = new fsData(stringBuilder.ToString());
						break;
					case 1:
						serialized = new fsData(Enum.GetName(storageType, instance));
						break;
					}
					break;
				}
				break;
			}
			return fsResult.Success;
		}

		public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
		{
			int num = 12;
			string text4 = default;
			long num3 = default;
			int num4 = default;
			string[] array2 = default;
			string text3 = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				int num6;
				string text2;
				switch (num)
				{
				case 5:
					if (!((Type)(storageType)).RTIsDefined<FlagsAttribute>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))
					{
						goto IL_02d5;
					}
					num = 0;
					break;
				case 13:
					num6 = ExprUtility.Xor((-1719841873), (-1719841917));
					goto IL_02e1;
				case 11:
				{
					long num7 = (long)Convert.ChangeType(Enum.Parse(storageType, text4), typeof(long));
					num3 |= num7;
					num4 = ExprUtility.Add((num4), (1));
					goto IL_017c;
				}
				default:
					if (((fsData)(data)).IsString)
					{
						if (fsGlobalConfig.LubanMode)
						{
							num = 5;
							break;
						}
						goto IL_02d5;
					}
					num = 8;
					break;
				case 6:
					num = ((num4 < array2.Length) ? 3 : 9);
					break;
				case 15:
					return fsResult.Fail((string)(ZString.Concat((string)("Cannot find enum name "), (string)(text3), (string)(" on type "), (Type)(storageType))));
				case 8:
					num = ((!((fsData)(data)).IsInt64) ? 4 : 1);
					break;
				case 3:
					text3 = array2[num4].Trim();
					if (fsGlobalConfig.LubanMode)
					{
						num = 2;
						break;
					}
					text2 = text3;
					goto IL_02ef;
				case 14:
					text4 = (string)obj;
					if (!string.IsNullOrEmpty(text4))
					{
						num = 10;
						break;
					}
					goto IL_009d;
				case 10:
					if (fsEnumConverter.ArrayContains<string>((Enum.GetNames(storageType)), (string)(text4)))
					{
						num = 11;
						break;
					}
					goto IL_009d;
				case 0:
					num6 = 124;
					goto IL_02e1;
				case 9:
					instance = Enum.ToObject(storageType, (object)num3);
					return fsResult.Success;
				case 1:
				{
					int num5 = (int)((fsData)(data)).AsInt64;
					instance = Enum.ToObject(storageType, (object)num5);
					return fsResult.Success;
				}
				case 2:
					text2 = fsEnumConverter.GetLubanEnumName((Type)(storageType), (string)(text3));
					goto IL_02ef;
				case 7:
				{
					char c = (char)num2;
					string text = ((fsData)(data)).AsString;
					char[] array = new char[ExprUtility.Xor((-2097817526), (-2097817525))];
					array[0] = c;
					array2 = text.Split(array, (StringSplitOptions)(1));
					num3 = 0;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_017c;
				}
				case 4:
					{
						return fsResult.Fail((string)("EnumConverter encountered an unknown JSON data type"));
					}
					IL_009d:
					num = 15;
					break;
					IL_02e1:
					num2 = num6;
					num = 7;
					break;
					IL_02ef:
					obj = text2;
					num = 14;
					break;
					IL_02d5:
					num = 13;
					break;
					IL_017c:
					num = 6;
					break;
				}
			}
		}

		private static string GetLubanEnumName(Type storageType, string serializedName)
		{
			int num = 3;
			LabelTextAttribute labelTextAttribute2 = default;
			string text = default;
			string[] names = default;
			int num2 = default;
			FieldInfo fieldInfo = default;
			object a = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = labelTextAttribute2.Text;
					goto IL_0151;
				case 5:
					obj = null;
					goto IL_0151;
				case 7:
				{
					text = names[num2];
					FieldInfo field = storageType.GetField(text);
					if ((object)field == null)
					{
						fieldInfo = field;
						num = 5;
					}
					else
					{
						fieldInfo = field;
						num = 2;
					}
					break;
				}
				case 2:
				{
					LabelTextAttribute labelTextAttribute = ((MemberInfo)(fieldInfo)).RTGetAttribute<LabelTextAttribute>((((byte)(0))) != 0);
					if (labelTextAttribute == null)
					{
						labelTextAttribute2 = labelTextAttribute;
						num = 1;
					}
					else
					{
						labelTextAttribute2 = labelTextAttribute;
						num = 0;
					}
					break;
				}
				case 4:
					num2 += 1;
					goto IL_004d;
				default:
					if (!fsEnumConverter.ArrayContains<string>((Enum.GetNames(storageType)), (string)(serializedName)))
					{
						num = 6;
						break;
					}
					return serializedName;
				case 8:
					if (!string.Equals((string)a, serializedName, (StringComparison)(4)))
					{
						num = 4;
						break;
					}
					return text;
				case 9:
					if (num2 < names.Length)
					{
						num = 7;
						break;
					}
					return null;
				case 1:
					obj = null;
					goto IL_0151;
				case 6:
					{
						names = Enum.GetNames(storageType);
						num2 = 0;
						goto IL_004d;
					}
					IL_004d:
					num = 9;
					break;
					IL_0151:
					a = obj;
					num = 8;
					break;
				}
			}
		}

		private static string GetLubanSerializedName(Type storageType, object instance)
		{
			int num = 0;
			LabelTextAttribute labelTextAttribute2 = default;
			string name = default;
			FieldInfo fieldInfo = default;
			object obj3 = default;
			object result = default;
			while (true)
			{
				object obj;
				object obj2;
				switch (num)
				{
				case 8:
					obj = labelTextAttribute2.Text;
					goto IL_00ec;
				case 4:
					return instance.ToString();
				case 3:
				{
					FieldInfo field = storageType.GetField(name);
					if ((object)field == null)
					{
						fieldInfo = field;
						num = 2;
					}
					else
					{
						fieldInfo = field;
						num = 1;
					}
					break;
				}
				case 7:
					obj2 = obj3;
					if (obj2 == null)
					{
						result = obj2;
						num = 9;
						break;
					}
					goto IL_0106;
				case 1:
				{
					LabelTextAttribute labelTextAttribute = ((MemberInfo)(fieldInfo)).RTGetAttribute<LabelTextAttribute>((((byte)(0))) != 0);
					if (labelTextAttribute == null)
					{
						labelTextAttribute2 = labelTextAttribute;
						num = 6;
					}
					else
					{
						labelTextAttribute2 = labelTextAttribute;
						num = 8;
					}
					break;
				}
				default:
					name = Enum.GetName(storageType, instance);
					num = ((!string.IsNullOrEmpty(name)) ? 3 : 4);
					break;
				case 2:
					obj = null;
					goto IL_00ec;
				case 9:
					obj2 = name;
					goto IL_0106;
				case 6:
					obj = null;
					goto IL_00ec;
				case 5:
					{
						return (string)result;
					}
					IL_0106:
					result = obj2;
					num = 5;
					break;
					IL_00ec:
					obj3 = obj;
					num = 7;
					break;
				}
			}
		}

		private static bool TryGetLubanFlagsSerializedName(Type storageType, object instance, out string serializedName)
		{
			int num = 5;
			long num4 = default;
			long num3 = default;
			object current = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					serializedName = fsEnumConverter.GetLubanSerializedName((Type)(storageType), (instance));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((!string.IsNullOrEmpty(Enum.GetName(storageType, instance))) ? 4 : 2);
					break;
				case 3:
					num = ((num4 < 0) ? 0 : 6);
					break;
				case 2:
					serializedName = null;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num4 = Convert.ToInt64(instance);
					num = ((num4 != 0L) ? 3 : 1);
					break;
				case 1:
					serializedName = fsEnumConverter.GetLubanSerializedName((Type)(storageType), (instance));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
				{
					long num2 = ExprUtility.Multiply((-1691519837), (0));
					HashSet<long> hashSet = new HashSet<long>();
					StringBuilder stringBuilder = new StringBuilder();
					IEnumerator enumerator = Enum.GetValues(storageType).GetEnumerator();
					try
					{
						while (true)
						{
							IL_017d:
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 7:
									stringBuilder.Append((char)(124));
									goto IL_0216;
								case 2:
									if (ExprUtility.And((num3), (ExprUtility.Subtract((num3), (1)))) == 0L)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									if (((HashSet<long>)(hashSet)).Add((num3)))
									{
										num = 5;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									num3 = Convert.ToInt64(current);
									if (num3 > 0)
									{
										num = 2;
										continue;
									}
									break;
								case 5:
									if ((num4 & num3) == num3)
									{
										num = 3;
										continue;
									}
									break;
								case 6:
									stringBuilder.Append(fsEnumConverter.GetLubanSerializedName((Type)(storageType), (current)));
									num2 |= num3;
									break;
								case 3:
									if (stringBuilder.Length > 0)
									{
										num = 7;
										continue;
									}
									goto IL_0216;
								case 4:
									{
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_013d;
									}
									IL_0216:
									num = 6;
									continue;
								}
								goto IL_017d;
								continue;
								end_IL_013d:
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
							if (enumerator is IDisposable disposable)
							{
								disposable.Dispose();
							}
							break;
						}
					}
					num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							num = ((num2 == num4) ? 2 : 1);
							break;
						case 1:
							serializedName = null;
							return (byte)(0) != 0;
						case 2:
							serializedName = stringBuilder.ToString();
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
					}
				}
				}
			}
		}

		private static bool ArrayContains<T>(T[] values, T value)
		{
			for (int num = ExprUtility.Multiply((-1691519837), (0)); num < values.Length; num = ExprUtility.Add((num), (1)))
			{
				if (EqualityComparer<T>.Default.Equals(values[num], value))
				{
					return (byte)(1) != 0;
				}
			}
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}
	}
}
