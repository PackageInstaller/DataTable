namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer
{
	public sealed class fsData
	{
		private object _value;

		public string FieldName;

		public Type FieldType;

		public FieldInfo FieldInfo;

		public object FieldInstance;

		public static readonly fsData True = new fsData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);

		public static readonly fsData False = new fsData((byte)(0) != 0);

		public static readonly fsData Null = new fsData();

		public object Value => _value;

		public fsDataType Type
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((!(_value is List<fsData>)) ? 6 : 10);
						break;
					case 7:
						return (fsDataType)(1);
					case 8:
						if (_value is double)
						{
							return (fsDataType)2;
						}
						num = 9;
						break;
					case 10:
						return (fsDataType)ExprUtility.Multiply((-1691519837), (0));
					case 0:
						num = ((_value is bool) ? 4 : 5);
						break;
					case 4:
						return (fsDataType)(4);
					case 5:
						if (_value is string)
						{
							return (fsDataType)5;
						}
						num = 2;
						break;
					default:
						if (_value == null)
						{
							return (fsDataType)6;
						}
						num = 8;
						break;
					case 9:
						if (!(_value is long))
						{
							num = 0;
							break;
						}
						return (fsDataType)3;
					case 2:
						num = ((!(_value is Dictionary<string, fsData>)) ? 1 : 7);
						break;
					case 6:
						throw new InvalidOperationException("unknown JSON data type");
					}
				}
			}
		}

		public bool IsNull => _value == null;

		public bool IsDouble => _value is double;

		public bool IsInt64 => _value is long;

		public bool IsBool => _value is bool;

		public bool IsString => _value is string;

		public bool IsDictionary => _value is Dictionary<string, fsData>;

		public bool IsList => _value is List<fsData>;

		public double AsDouble => ((fsData)(this)).Cast<double>();

		public long AsInt64 => ((fsData)(this)).Cast<long>();

		public bool AsBool => ((fsData)(this)).Cast<bool>();

		public string AsString => ((fsData)(this)).Cast<string>();

		public Dictionary<string, fsData> AsDictionary => ((fsData)(this)).Cast<Dictionary<string, fsData>>();

		public List<fsData> AsList => ((fsData)(this)).Cast<List<fsData>>();

		public fsData()
		{
			_value = null;
		}

		public fsData(bool boolean)
		{
			_value = boolean;
		}

		public fsData(double f)
		{
			_value = f;
		}

		public fsData(long i)
		{
			_value = i;
		}

		public fsData(string str)
		{
			_value = str;
		}

		public fsData(Dictionary<string, fsData> dict)
		{
			_value = dict;
		}

		public fsData(List<fsData> list)
		{
			_value = list;
		}

		public static fsData CreateDictionary()
		{
			StringComparer comparer = (fsGlobalConfig.IsCaseSensitive ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase);
			return 0 switch
			{
				_ => new fsData(new Dictionary<string, fsData>(comparer)), 
			};
		}

		public static fsData CreateList()
		{
			return new fsData(new List<fsData>());
		}

		public static fsData CreateList(int capacity)
		{
			return new fsData(new List<fsData>(capacity));
		}

		internal void BecomeDictionary()
		{
			_value = new Dictionary<string, fsData>(StringComparer.Ordinal);
		}

		internal fsData Clone()
		{
			return new fsData
			{
				_value = _value
			};
		}

		private T Cast<T>()
		{
			if (_value is T)
			{
				return (T)_value;
			}
			throw new InvalidCastException(ZString.Concat((string)("Unable to cast <"), (fsData)(this), (string)("> (with type = "), (Type)(_value.GetType()), (string)(") to type "), (Type)(typeof(T))));
		}

		public override string ToString()
		{
			return fsJsonPrinter.CompressedJson((fsData)(this));
		}

		public override bool Equals(object obj)
		{
			return ((fsData)(this)).Equals((fsData)(obj as fsData));
		}

		public bool Equals(fsData other)
		{
			int num = 17;
			int num2 = default;
			Dictionary<string, fsData> dictionary = default;
			Dictionary<string, fsData> dictionary2 = default;
			List<fsData> list = default;
			List<fsData> list2 = default;
			string current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((fsData)(this)).AsDouble == ((fsData)(other)).AsDouble) ? 4 : 21);
					continue;
				case 8:
					if (((fsData)(this)).Type == ((fsData)(other)).Type)
					{
						num = 15;
						continue;
					}
					goto IL_015e;
				case 14:
					return ((fsData)(this)).AsInt64 == ((fsData)(other)).AsInt64;
				default:
					if (!(fsData)(other) == (fsData)(null))
					{
						num = 8;
						continue;
					}
					goto IL_015e;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0191;
				case 7:
					return ((fsData)(this)).AsBool == ((fsData)(other)).AsBool;
				case 19:
					num2 = 0;
					goto IL_0191;
				case 5:
					dictionary = ((fsData)(this)).AsDictionary;
					dictionary2 = ((fsData)(other)).AsDictionary;
					num = ((dictionary.Count == dictionary2.Count) ? 10 : 12);
					continue;
				case 21:
					return Math.Abs(ExprUtility.Subtract((((fsData)(this)).AsDouble), (((fsData)(other)).AsDouble))) < -1492135657;
				case 15:
					switch (((fsData)(this)).Type)
					{
					case fsDataType.Null:
						num = 2;
						continue;
					case fsDataType.Int64:
						num = 14;
						continue;
					case fsDataType.Double:
						num = 1;
						continue;
					case fsDataType.Boolean:
						num = 7;
						continue;
					case fsDataType.String:
						num = 13;
						continue;
					case fsDataType.Object:
						num = 5;
						continue;
					case fsDataType.Array:
						num = 11;
						continue;
					}
					num = 1;
					break;
				case 16:
					return (byte)(0) != 0;
				case 0:
					num = ((!((fsData)(list[num2])).Equals((fsData)(list2[num2]))) ? 20 : 9);
					continue;
				case 11:
					list = ((fsData)(this)).AsList;
					list2 = ((fsData)(other)).AsList;
					num = ((list.Count != list2.Count) ? 3 : 19);
					continue;
				case 2:
					return (byte)(1) != 0;
				case 18:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 20:
					return (byte)(0) != 0;
				case 6:
					num = ((num2 < list.Count) ? 0 : 18);
					continue;
				case 3:
					return (byte)(0) != 0;
				case 13:
					return ((fsData)(this)).AsString == ((fsData)(other)).AsString;
				case 12:
					return (byte)(0) != 0;
				case 10:
					{
						Dictionary<string, fsData>.KeyCollection.Enumerator enumerator = dictionary.Keys.GetEnumerator();
						try
						{
							while (true)
							{
								IL_03c7:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 3:
										return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 4;
											continue;
										}
										goto end_IL_03aa;
									case 1:
										return (byte)(0) != 0;
									default:
										current = enumerator.Current;
										num = ((!dictionary2.ContainsKey(current)) ? 3 : 0);
										continue;
									case 0:
										break;
									}
									if (!((fsData)(dictionary[current])).Equals((fsData)(dictionary2[current])))
									{
										num = 1;
										continue;
									}
									goto IL_03c7;
									continue;
									end_IL_03aa:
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
						num = 0;
						break;
					}
					IL_015e:
					num = 16;
					continue;
					IL_0191:
					num = 6;
					continue;
				}
				break;
			}
			return num switch
			{
				1 => throw new Exception("Unknown data type"), 
				_ => (byte)(1) != 0, 
			};
		}

		public static bool operator ==(fsData a, fsData b)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((fsData)(b)).IsDouble)
					{
						num = 4;
						break;
					}
					goto IL_00c0;
				case 6:
					return (byte)(1) != 0;
				case 5:
					if (((fsData)(a)).IsDouble)
					{
						num = 2;
						break;
					}
					goto IL_00c0;
				default:
					if ((object)a == b)
					{
						num = 6;
					}
					else
					{
						num = (((object)a == null || (object)b == null) ? 3 : 5);
					}
					break;
				case 3:
					return (byte)(0) != 0;
				case 4:
					return Math.Abs(ExprUtility.Subtract((((fsData)(a)).AsDouble), (((fsData)(b)).AsDouble))) < -1492135657;
				case 1:
					{
						return ((fsData)(a)).Equals((fsData)(b));
					}
					IL_00c0:
					num = 1;
					break;
				}
			}
		}

		public static bool operator !=(fsData a, fsData b)
		{
			return ((fsData)(a) == (fsData)(b) ? 1 : 0) == 0;
		}

		public override int GetHashCode()
		{
			return _value.GetHashCode();
		}
	}
}
