namespace cfg
{
	public static class OdinHelper
	{
		private static class EnumLabels<T> where T : struct, Enum
		{
			public static readonly Dictionary<T, string> Labels;

			public static readonly Dictionary<T, string> FullNames;

			static EnumLabels()
			{
				EnumLabelTable enumLabelTable = OdinHelper.Build((System.Type)(typeof(T)));
				Dictionary<T, string> dictionary = new Dictionary<T, string>(enumLabelTable.Labels.Count);
				Dictionary<T, string> dictionary2 = new Dictionary<T, string>(enumLabelTable.FullNames.Count);
				foreach (KeyValuePair<Enum, string> label in enumLabelTable.Labels)
				{
					dictionary.Add((T)label.Key, label.Value);
				}
				foreach (KeyValuePair<Enum, string> fullName in enumLabelTable.FullNames)
				{
					dictionary2.Add((T)fullName.Key, fullName.Value);
				}
				Labels = dictionary;
				FullNames = dictionary2;
			}
		}

		private sealed class EnumLabelTable
		{
			public readonly Dictionary<Enum, string> Labels;

			public readonly Dictionary<Enum, string> FullNames;

			public EnumLabelTable(Dictionary<Enum, string> labels, Dictionary<Enum, string> fullNames)
			{
				Labels = labels;
				FullNames = fullNames;
			}
		}

		private static Dictionary<System.Type, EnumLabelTable> _enumTables;

		public static string ToLabelString<T>(this T data) where T : struct, Enum
		{
			if (!EnumLabels<T>.Labels.TryGetValue(data, out var value))
			{
				return null;
			}
			return value;
		}

		public static string ToFullName<T>(this T data) where T : struct, Enum
		{
			if (!EnumLabels<T>.FullNames.TryGetValue(data, out var value))
			{
				return null;
			}
			return value;
		}

		public static string ToLabelString(this Enum data)
		{
			switch (0)
			{
			default:
			{
				if (!OdinHelper.TableOf((System.Type)(data.GetType())).Labels.TryGetValue(data, out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public static string ToFullName(this Enum data)
		{
			switch (0)
			{
			default:
			{
				if (!OdinHelper.TableOf((System.Type)(data.GetType())).FullNames.TryGetValue(data, out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		private static EnumLabelTable TableOf(System.Type type)
		{
			int num = 1;
			Dictionary<System.Type, EnumLabelTable> enumTables = default;
			EnumLabelTable enumLabelTable = default;
			Dictionary<System.Type, EnumLabelTable> dictionary2 = default;
			while (true)
			{
				Dictionary<System.Type, EnumLabelTable> dictionary3;
				EnumLabelTable value;
				switch (num)
				{
				case 0:
					dictionary3 = new Dictionary<System.Type, EnumLabelTable>(enumTables);
					goto IL_00a8;
				case 2:
					enumLabelTable = OdinHelper.Build((System.Type)(type));
					enumTables = _enumTables;
					if (enumTables != null)
					{
						num = 5;
						break;
					}
					goto IL_002e;
				case 4:
					if (enumTables.TryGetValue(type, out value))
					{
						return value;
					}
					goto IL_005e;
				default:
					enumTables = _enumTables;
					if (enumTables != null)
					{
						num = 4;
						break;
					}
					goto IL_005e;
				case 5:
					if (enumTables.TryGetValue(type, out value))
					{
						return value;
					}
					goto IL_002e;
				case 3:
					{
						Dictionary<System.Type, EnumLabelTable> dictionary = dictionary2;
						dictionary.Add(type, enumLabelTable);
						_enumTables = dictionary;
						return enumLabelTable;
					}
					IL_00a8:
					dictionary2 = dictionary3;
					num = 3;
					break;
					IL_002e:
					if (enumTables != null)
					{
						num = 0;
						break;
					}
					dictionary3 = new Dictionary<System.Type, EnumLabelTable>();
					goto IL_00a8;
					IL_005e:
					num = 2;
					break;
				}
			}
		}

		private unsafe static EnumLabelTable Build(System.Type type)
		{
			switch (0)
			{
			default:
			{
				FieldInfo[] fields = type.GetFields((BindingFlags)(24));
				Dictionary<string, FieldInfo> dictionary = default;
				PooledObject<Dictionary<string, FieldInfo>> pooledObject = DictionaryPool<string, FieldInfo>.Get(out dictionary);
				try
				{
					int num = 10;
					Dictionary<Enum, string> dictionary6 = default;
					Enum obj6 = default;
					string name = default;
					int num2 = default;
					Array values = default;
					Enum obj = default;
					string text2 = default;
					Dictionary<Enum, string> dictionary2 = default;
					Dictionary<Enum, string> dictionary4 = default;
					Enum key = default;
					object value2 = default;
					Dictionary<Enum, string> dictionary3 = default;
					int num3 = default;
					LabelTextAttribute labelTextAttribute2 = default;
					FieldInfo value = default;
					object obj4 = default;
					object obj3 = default;
					while (true)
					{
						Dictionary<Enum, string> dictionary5;
						Enum obj5;
						string text;
						object obj7;
						object obj2;
						switch (num)
						{
						case 8:
							dictionary5 = dictionary6;
							obj5 = obj6;
							text = name;
							goto IL_032c;
						case 16:
							num = ((num2 >= values.Length) ? 2 : 14);
							break;
						case 12:
							name = Enum.GetName(type, obj);
							text2 = name;
							if (name != null)
							{
								num = 7;
								break;
							}
							goto IL_009f;
						case 14:
							obj = (Enum)values.GetValue(num2);
							if (!dictionary2.ContainsKey(obj))
							{
								num = 12;
								break;
							}
							goto IL_02ba;
						case 4:
							dictionary4.Add(key, (string)value2);
							goto IL_02ba;
						case 11:
							values = Enum.GetValues(type);
							dictionary2 = new Dictionary<Enum, string>(values.Length);
							dictionary3 = new Dictionary<Enum, string>(values.Length);
							num2 = 0;
							goto IL_01c4;
						case 19:
							num = ((num3 >= fields.Length) ? 11 : 5);
							break;
						case 3:
							dictionary5 = dictionary6;
							obj5 = obj6;
							text = ZString.Concat((string)(name), (string)("-"), (string)(text2));
							goto IL_032c;
						case 6:
						{
							dictionary2.Add(obj, text2);
							Dictionary<Enum, string> dictionary7 = dictionary3;
							Enum obj8 = obj;
							if (!(text2 != name))
							{
								obj6 = obj8;
								dictionary6 = dictionary7;
								num = 8;
							}
							else
							{
								obj6 = obj8;
								dictionary6 = dictionary7;
								num = 3;
							}
							break;
						}
						case 18:
							obj7 = null;
							goto IL_02e2;
						case 17:
							obj7 = labelTextAttribute2.Text;
							goto IL_02e2;
						case 7:
							if (dictionary.TryGetValue(name, out value))
							{
								num = 13;
								break;
							}
							goto IL_009f;
						case 1:
							text2 = (string)obj4;
							goto IL_009f;
						case 5:
						{
							FieldInfo fieldInfo = fields[num3];
							dictionary[fieldInfo.Name] = fieldInfo;
							num3 += 1;
							goto IL_014d;
						}
						case 0:
							obj2 = name;
							goto IL_02fe;
						case 9:
							obj2 = obj3;
							if (obj2 == null)
							{
								obj4 = obj2;
								num = 0;
								break;
							}
							goto IL_02fe;
						default:
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_014d;
						case 15:
							num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_01c4;
						case 13:
						{
							LabelTextAttribute labelTextAttribute = ((ICustomAttributeProvider)(value)).GetAttribute<LabelTextAttribute>();
							if (labelTextAttribute == null)
							{
								labelTextAttribute2 = labelTextAttribute;
								num = 18;
							}
							else
							{
								labelTextAttribute2 = labelTextAttribute;
								num = 17;
							}
							break;
						}
						case 2:
							{
								return new EnumLabelTable(dictionary2, dictionary3);
							}
							IL_02fe:
							obj4 = obj2;
							num = 1;
							break;
							IL_014d:
							num = 19;
							break;
							IL_02ba:
							num = 15;
							break;
							IL_02e2:
							obj3 = obj7;
							num = 9;
							break;
							IL_032c:
							value2 = text;
							key = obj5;
							dictionary4 = dictionary5;
							num = 4;
							break;
							IL_009f:
							num = 6;
							break;
							IL_01c4:
							num = 16;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public static string ToFlagName(this Enum data, string split = "|")
		{
			int num = 0;
			string text3 = default;
			Enum value = default;
			object obj4 = default;
			object obj3 = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((Enum)(data)).ToLabelString();
				default:
					text3 = "";
					num = ((Convert.ToInt32(data) == 0) ? 1 : 2);
					break;
				case 2:
				{
					IEnumerator enumerator = Enum.GetValues(data.GetType()).GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								object obj;
								string text;
								switch (num)
								{
								default:
									value = (Enum)enumerator.Current;
									if (Convert.ToInt32(value) != 0)
									{
										num = 0;
										continue;
									}
									break;
								case 6:
									text3 = (string)obj4 + ZString.Concat((string)(obj3), (string)(((Enum)(Enum.ToObject(data.GetType(), value) as Enum)).ToLabelString()));
									break;
								case 3:
									obj = obj2;
									text = "";
									goto IL_016a;
								case 4:
									obj = obj2;
									text = split;
									goto IL_016a;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 5;
										continue;
									}
									return text3;
								case 1:
								{
									string text2 = text3;
									if (string.IsNullOrEmpty(text3))
									{
										obj2 = text2;
										num = 3;
									}
									else
									{
										obj2 = text2;
										num = 4;
									}
									continue;
								}
								case 0:
									{
										if (ExprUtility.And((Convert.ToInt32(value)), (Convert.ToInt32(data))) == Convert.ToInt32(value))
										{
											num = 1;
											continue;
										}
										break;
									}
									IL_016a:
									obj3 = text;
									obj4 = obj;
									num = 6;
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
							if (enumerator is IDisposable disposable)
							{
								disposable.Dispose();
							}
							break;
						}
					}
				}
				}
			}
		}

		public static IEnumerable<System.Type> GetFilteredTypeList<T>()
		{
			return ((IEnumerable<System.Type>)(((IEnumerable<System.Type>)(((IEnumerable<System.Type>)(typeof(T).Assembly.GetTypes())).Where((Func<System.Type, bool>)((Func<System.Type, bool>)((System.Type x) => (x.IsAbstract ? 1 : 0) == 0))))).Where((Func<System.Type, bool>)((Func<System.Type, bool>)((System.Type x) => (x.IsGenericTypeDefinition ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))))))).Where((Func<System.Type, bool>)((Func<System.Type, bool>)((System.Type x) => typeof(T).IsAssignableFrom(x))));
		}

		public static IEnumerable GetFilteredTypeListWithName<T>()
		{
			return ((IEnumerable<System.Type>)(GetFilteredTypeList<T>())).Select((Func<System.Type, ValueDropdownItem>)((Func<System.Type, ValueDropdownItem>)((System.Type x) => new ValueDropdownItem(((ICustomAttributeProvider)(x)).GetAttribute<NameAttribute>()?.name ?? ((System.Type)(x)).GetNiceName(), x))));
		}
	}
}
