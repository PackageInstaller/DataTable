namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer
{
	public class fsSerializer
	{
		internal class fsLazyCycleDefinitionWriter
		{
			private Dictionary<int, fsData> _pendingDefinitions = new Dictionary<int, fsData>();

			private HashSet<int> _references = new HashSet<int>();

			public unsafe void WriteDefinition(int id, fsData data)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = (((HashSet<int>)(_references)).Contains((id)) ? 2 : 1);
						break;
					case 2:
						fsSerializer.EnsureDictionary(ref *(fsData*)((UIntPtr)(&data)));
						((fsData)(data)).AsDictionary["$id"] = new fsData(id.ToString());
						return;
					case 1:
						_pendingDefinitions[id] = data;
						return;
					}
				}
			}

			public unsafe void WriteReference(int id, Dictionary<string, fsData> dict)
			{
				int num = 3;
				fsData value = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						((HashSet<int>)(_references)).Add((id));
						goto IL_0054;
					default:
						num = (_pendingDefinitions.TryGetValue(id, out value) ? 2 : 1);
						break;
					case 2:
						fsSerializer.EnsureDictionary(ref *(fsData*)((UIntPtr)(&value)));
						((fsData)(value)).AsDictionary["$id"] = new fsData(id.ToString());
						_pendingDefinitions.Remove(id);
						goto IL_0054;
					case 0:
						{
							dict["$ref"] = new fsData(id.ToString());
							return;
						}
						IL_0054:
						num = 0;
						break;
					}
				}
			}

			public void Clear()
			{
				_pendingDefinitions.Clear();
				((HashSet<int>)(_references)).Clear();
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<MethodInfo, bool> <>9__65_0;

			internal bool <TryDeserializeMigration>b__65_0(MethodInfo m)
			{
				return m.Name == "Migrate";
			}
		}

		public const string KEY_OBJECT_REFERENCE = "$ref";

		public const string KEY_OBJECT_DEFINITION = "$id";

		public const string KEY_INSTANCE_TYPE = "$type";

		public const string KEY_INSTANCE_TYPE_NAME = "$typename";

		public const string KEY_VERSION = "$version";

		public const string KEY_CONTENT = "$content";

		public static Func<Type, fsData, fsCyclicReferenceManager, Type> todoConnectionType = null;

		private Dictionary<Type, fsBaseConverter> _cachedOverrideConverterInstances;

		private Dictionary<Type, fsBaseConverter> _cachedConverters;

		private readonly List<fsConverter> _availableConverters;

		private readonly Dictionary<Type, fsDirectConverter> _availableDirectConverters;

		private static readonly HashSet<string> schemaGuardFallbackWarnings = new HashSet<string>();

		private static readonly object schemaGuardFallbackWarningsLock = new object();

		private readonly List<fsObjectProcessor> _processors;

		private Dictionary<Type, List<fsObjectProcessor>> _cachedProcessors;

		private fsCyclicReferenceManager _references;

		private fsLazyCycleDefinitionWriter _lazyReferenceWriter;

		private Stack<ISerializationCollector> _collectors;

		private int _collectableDepth;

		private readonly Func<Type, fsData, Func<Type, bool>, fsData> rewriteBeforeTypeResolution;

		[CompilerGenerated]
		private Action<object> m_onBeforeObjectSerialized;

		[CompilerGenerated]
		private Action<object, fsData> m_onAfterObjectSerialized;

		public bool IgnoreSerializeCycleReferences { get; set; }

		public Func<Type, bool> IgnoreTypeOnDeserialize { get; set; }

		public event Action<object> onBeforeObjectSerialized
		{
			[CompilerGenerated]
			add
			{
				int num = 1;
				Action<object> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_onBeforeObjectSerialized;
						break;
					case 0:
					{
						Action<object> action = action2;
						Action<object> value2 = (Action<object>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_onBeforeObjectSerialized, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 0;
				Action<object> action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						Action<object> action2 = action;
						Action<object> value2 = (Action<object>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange(ref this.m_onBeforeObjectSerialized, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_onBeforeObjectSerialized;
						break;
					}
					num = 1;
				}
			}
		}

		public event Action<object, fsData> onAfterObjectSerialized
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				Action<object, fsData> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_onAfterObjectSerialized;
						break;
					case 1:
					{
						Action<object, fsData> action = action2;
						Action<object, fsData> value2 = (Action<object, fsData>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_onAfterObjectSerialized, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				Action<object, fsData> action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						Action<object, fsData> action2 = action;
						Action<object, fsData> value2 = (Action<object, fsData>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange(ref this.m_onAfterObjectSerialized, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_onAfterObjectSerialized;
						break;
					}
					num = 0;
				}
			}
		}

		public static bool IsReservedKeyword(string key)
		{
			int num = 9;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((key == "$ref") ? 8 : 3);
					break;
				case 8:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					num = ((key == "$version") ? 4 : 5);
					break;
				case 0:
					num = ((key == "$type") ? 1 : 6);
					break;
				case 3:
					num = ((key == "$id") ? 7 : 0);
					break;
				case 5:
					num = ((!(key == "$content")) ? 10 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 10:
					return (byte)(0) != 0;
				}
			}
		}

		public static void RemoveMetaData(ref fsData data)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((fsData)(data)).IsDictionary)
					{
						break;
					}
					return;
				case 0:
					((fsData)(data)).AsDictionary.Remove("$ref");
					((fsData)(data)).AsDictionary.Remove("$id");
					((fsData)(data)).AsDictionary.Remove("$type");
					((fsData)(data)).AsDictionary.Remove("$version");
					((fsData)(data)).AsDictionary.Remove("$content");
					return;
				}
				num = 0;
			}
		}

		private static void EnsureDictionary(ref fsData data)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((fsData)(data)).IsDictionary)
					{
						break;
					}
					return;
				case 1:
				{
					fsData value = ((fsData)(data)).Clone();
					((fsData)(data)).BecomeDictionary();
					((fsData)(data)).AsDictionary["$content"] = value;
					return;
				}
				}
				num = 1;
			}
		}

		private static bool IsObjectReference(fsData data)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					return ((fsData)(data)).AsDictionary.ContainsKey("$ref");
				}
				num = ((!((fsData)(data)).IsDictionary) ? 1 : 2);
			}
		}

		private static bool IsObjectDefinition(fsData data)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 1:
					return ((fsData)(data)).AsDictionary.ContainsKey("$id");
				}
				num = ((!((fsData)(data)).IsDictionary) ? 2 : 1);
			}
		}

		private static bool IsVersioned(fsData data)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return ((fsData)(data)).AsDictionary.ContainsKey("$version");
				}
				num = ((!((fsData)(data)).IsDictionary) ? 2 : 0);
			}
		}

		public static bool IsTypeSpecified(fsData data)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					return ((fsData)(data)).AsDictionary.ContainsKey("$type");
				}
				num = ((!((fsData)(data)).IsDictionary) ? 1 : 0);
			}
		}

		private static bool IsWrappedData(fsData data)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return ((fsData)(data)).AsDictionary.ContainsKey("$content");
				}
				num = ((!((fsData)(data)).IsDictionary) ? 0 : 1);
			}
		}

		private static void Invoke_OnBeforeSerialize(List<fsObjectProcessor> processors, Type storageType, object instance)
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num2 >= processors.Count) ? 3 : 2);
					break;
				case 2:
					((fsObjectProcessor)(processors[num2])).OnBeforeSerialize((Type)(storageType), (instance));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_002a;
				case 0:
					((IfsSerializationCallbackReceiver)((IfsSerializationCallbackReceiver)instance)).OnBeforeSerialize();
					return;
				default:
					num2 = 0;
					goto IL_002a;
				case 3:
					{
						if (instance is IfsSerializationCallbackReceiver)
						{
							num = 0;
							break;
						}
						return;
					}
					IL_002a:
					num = 1;
					break;
				}
			}
		}

		private unsafe static void Invoke_OnAfterSerialize(List<fsObjectProcessor> processors, Type storageType, object instance, ref fsData data)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((fsObjectProcessor)(processors[num2])).OnAfterSerialize((Type)(storageType), (instance), ref *(fsData*)((UIntPtr)Unsafe.AsPointer(ref data)));
					num2 -= 1;
					break;
				default:
					num2 = processors.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 1:
					if (num2 < 0)
					{
						return;
					}
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		private unsafe static void Invoke_OnBeforeDeserialize(List<fsObjectProcessor> processors, Type storageType, ref fsData data)
		{
			int num2 = default;
						goto __obf_state_264_default;
			__obf_state_264_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_001a;
			__obf_state_264_2:
				if (num2 < processors.Count)
				{
					goto __obf_state_264_1;
				}
				return;
			__obf_state_264_1:
				{
					((fsObjectProcessor)(processors[num2])).OnBeforeDeserialize((Type)(storageType), ref *(fsData*)((UIntPtr)Unsafe.AsPointer(ref data)));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_264_2;


		}

		private unsafe static void Invoke_OnBeforeDeserializeAfterInstanceCreation(List<fsObjectProcessor> processors, Type storageType, object instance, ref fsData data)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((fsObjectProcessor)(processors[num2])).OnBeforeDeserializeAfterInstanceCreation((Type)(storageType), (instance), ref *(fsData*)((UIntPtr)Unsafe.AsPointer(ref data)));
					num2 += 1;
					break;
				case 1:
					if (num2 >= processors.Count)
					{
						return;
					}
					num = 2;
					continue;
				default:
					num2 = 0;
					break;
				}
				num = 1;
			}
		}

		private static void Invoke_OnAfterDeserialize(List<fsObjectProcessor> processors, Type storageType, object instance)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((IfsSerializationCallbackReceiver)((IfsSerializationCallbackReceiver)instance)).OnAfterDeserialize();
					return;
				case 4:
					((fsObjectProcessor)(processors[num2])).OnAfterDeserialize((Type)(storageType), (instance));
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0073;
				default:
					num2 = processors.Count - (1);
					goto IL_0073;
				case 2:
					num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 3 : 4);
					break;
				case 3:
					{
						if (instance is IfsSerializationCallbackReceiver)
						{
							num = 1;
							break;
						}
						return;
					}
					IL_0073:
					num = 2;
					break;
				}
			}
		}

		public fsSerializer()
			: this(null)
		{
		}

		internal fsSerializer(Func<Type, fsData, Func<Type, bool>, fsData> rewriteBeforeTypeResolution)
		{
			int num = 2;
			Type[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					this.rewriteBeforeTypeResolution = rewriteBeforeTypeResolution;
					_cachedOverrideConverterInstances = new Dictionary<Type, fsBaseConverter>();
					_cachedConverters = new Dictionary<Type, fsBaseConverter>();
					_cachedProcessors = new Dictionary<Type, List<fsObjectProcessor>>();
					_references = new fsCyclicReferenceManager();
					_lazyReferenceWriter = new fsLazyCycleDefinitionWriter();
					_collectors = new Stack<ISerializationCollector>();
					_availableConverters = new List<fsConverter>
					{
						new fsTypeConverter
						{
							Serializer = this
						},
						new fsEnumConverter
						{
							Serializer = this
						},
						new fsPrimitiveConverter
						{
							Serializer = this
						},
						new fsArrayConverter
						{
							Serializer = this
						},
						new fsDictionaryConverter
						{
							Serializer = this
						},
						new fsConcurrentDictionaryConverter
						{
							Serializer = this
						},
						new fsListConverter
						{
							Serializer = this
						},
						new fsReflectedConverter
						{
							Serializer = this
						}
					};
					_availableDirectConverters = new Dictionary<Type, fsDirectConverter>();
					_processors = new List<fsObjectProcessor>();
					array = ReflectionTools.GetImplementationsOf((Type)(typeof(fsDirectConverter)));
					num2 = 0;
					break;
				case 1:
					((fsSerializer)(this)).AddConverter((fsBaseConverter)(Activator.CreateInstance(array[num2]) as fsDirectConverter));
					num2 += 1;
					break;
				case 0:
					if (num2 < array.Length)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 0;
			}
		}

		public void PurgeTemporaryData()
		{
			((fsCyclicReferenceManager)(_references)).Clear();
			((fsSerializer.fsLazyCycleDefinitionWriter)(_lazyReferenceWriter)).Clear();
			_collectors.Clear();
		}

		private List<fsObjectProcessor> GetProcessors(Type type)
		{
			int num = 1;
			fsObjectAttribute fsObjectAttribute2 = default;
			List<fsObjectProcessor> value = default;
			fsObjectProcessor fsObjectProcessor2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (fsObjectAttribute2.Processor != null)
					{
						num = 5;
						continue;
					}
					goto IL_01d2;
				case 8:
					_cachedProcessors[type] = value;
					break;
				case 5:
				{
					fsObjectProcessor item = (fsObjectProcessor)Activator.CreateInstance(fsObjectAttribute2.Processor);
					value = new List<fsObjectProcessor>();
					value.Add(item);
					_cachedProcessors[type] = value;
					break;
				}
				case 2:
					fsObjectAttribute2 = ((Type)(type)).RTGetAttribute<fsObjectAttribute>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (fsObjectAttribute2 != null)
					{
						num = 7;
						continue;
					}
					goto IL_01d2;
				case 4:
					value.Add(fsObjectProcessor2);
					goto IL_013b;
				case 3:
					fsObjectProcessor2 = _processors[num2];
					if (((fsObjectProcessor)(fsObjectProcessor2)).CanProcess((Type)(type)))
					{
						num = 4;
						continue;
					}
					goto IL_013b;
				case 9:
					if (!_cachedProcessors.TryGetValue(type, out value))
					{
						num = 10;
						continue;
					}
					break;
				case 0:
					num = ((num2 < _processors.Count) ? 3 : 8);
					continue;
				default:
					if (_cachedProcessors.TryGetValue(type, out value))
					{
						return value;
					}
					num = 2;
					continue;
				case 6:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0102;
				case 10:
					{
						value = new List<fsObjectProcessor>();
						num2 = 0;
						goto IL_0102;
					}
					IL_0102:
					num = 0;
					continue;
					IL_013b:
					num = 6;
					continue;
					IL_01d2:
					num = 9;
					continue;
				}
				break;
			}
			return value;
		}

		public void AddConverter(fsBaseConverter converter)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 6:
					throw new InvalidOperationException(ZString.Concat((string)("Cannot add a single converter instance to "), (string)("multiple fsConverters -- please construct a new instance for "), (fsBaseConverter)(converter)));
				case 2:
					_availableConverters.Insert(0, (fsConverter)converter);
					goto IL_0031;
				case 7:
					num = ((converter is fsConverter) ? 2 : 4);
					break;
				case 5:
					num = ((converter is fsDirectConverter) ? 0 : 7);
					break;
				case 4:
					throw new InvalidOperationException(ZString.Concat((string)("Unable to add converter "), (fsBaseConverter)(converter), (string)("; the type association strategy is unknown. Please use either "), (string)("fsDirectConverter or fsConverter as your base type.")));
				default:
					num = ((converter.Serializer == null) ? 5 : 6);
					break;
				case 0:
				{
					fsDirectConverter fsDirectConverter2 = (fsDirectConverter)converter;
					_availableDirectConverters[((fsDirectConverter)(fsDirectConverter2)).ModelType] = fsDirectConverter2;
					goto IL_0031;
				}
				case 3:
					{
						converter.Serializer = this;
						_cachedConverters = new Dictionary<Type, fsBaseConverter>();
						return;
					}
					IL_0031:
					num = 3;
					break;
				}
			}
		}

		private static void LogSchemaGuardFallback(fsDirectConverter converter, Type storageType, string reason)
		{
			switch (0)
			{
			}
			string[] array = new string[5];
			array[0] = converter.GetType().FullName;
			array[1] = "|";
			array[2] = storageType.FullName;
			array[3] = "|";
			array[ExprUtility.Add((2018297415), (-2018297411))] = reason;
			string text = string.Concat(array);
			object obj = schemaGuardFallbackWarningsLock;
			bool lockTaken = (byte)(0) != 0;
			try
			{
				switch (0)
				{
				}
				System.Threading.Monitor.Enter(obj, ref lockTaken);
				((HashSet<string>)(schemaGuardFallbackWarnings)).Add((string)(text));
			}
			finally
			{
				if (lockTaken)
				{
					System.Threading.Monitor.Exit(obj);
				}
			}
		}

		private unsafe fsBaseConverter GetConverter(Type type, Type overrideConverterType)
		{
			int num = 18;
			int num2 = default;
			fsDirectConverter value = default;
			string text = default;
			IfsSchemaGuardedDirectConverter ifsSchemaGuardedDirectConverter = default;
			fsObjectAttribute fsObjectAttribute2 = default;
			fsForwardAttribute fsForwardAttribute2 = default;
			while (true)
			{
				fsBaseConverter value2;
				switch (num)
				{
				case 3:
					num = ((num2 < _availableConverters.Count) ? 13 : 10);
					break;
				case 11:
					fsSerializer.LogSchemaGuardFallback((fsDirectConverter)(value), (Type)(type), (string)(text));
					goto IL_0368;
				case 16:
					if (!_cachedOverrideConverterInstances.TryGetValue(overrideConverterType, out value2))
					{
						num = 19;
						break;
					}
					goto IL_030f;
				case 5:
					if (((IfsSchemaGuardedDirectConverter)(ifsSchemaGuardedDirectConverter)).IsSchemaCompatible((Type)(type), out *(string*)((UIntPtr)(&text))))
					{
						goto IL_031d;
					}
					num = 11;
					break;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02df;
				case 20:
				{
					fsBaseConverter fsBaseConverter3 = (fsBaseConverter)Activator.CreateInstance(fsObjectAttribute2.Converter);
					fsBaseConverter3.Serializer = this;
					return _cachedConverters[type] = fsBaseConverter3;
				}
				case 2:
					return _cachedConverters[type] = _availableConverters[num2];
				case 12:
					fsObjectAttribute2 = ((Type)(type)).RTGetAttribute<fsObjectAttribute>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (fsObjectAttribute2 != null)
					{
						num = 9;
						break;
					}
					goto IL_00d7;
				case 1:
				{
					if (_cachedConverters.TryGetValue(type, out var fsBaseConverter3))
					{
						return fsBaseConverter3;
					}
					num = 12;
					break;
				}
				case 13:
					num = ((!((fsConverter)(_availableConverters[num2])).CanProcess((Type)(type))) ? 7 : 2);
					break;
				case 14:
					fsForwardAttribute2 = ((Type)(type)).RTGetAttribute<fsForwardAttribute>((((byte)(1))) != 0);
					num = ((fsForwardAttribute2 != null) ? 15 : 17);
					break;
				case 4:
					num = ((!(overrideConverterType != null)) ? 1 : 16);
					break;
				case 19:
					value2 = (fsBaseConverter)Activator.CreateInstance(overrideConverterType);
					value2.Serializer = this;
					_cachedOverrideConverterInstances[overrideConverterType] = value2;
					goto IL_030f;
				case 8:
					num2 = 0;
					goto IL_02df;
				case 6:
					return _cachedConverters[type] = value;
				case 0:
					ifsSchemaGuardedDirectConverter = value as IfsSchemaGuardedDirectConverter;
					if (ifsSchemaGuardedDirectConverter != null)
					{
						num = 5;
						break;
					}
					goto IL_031d;
				case 17:
					if (_availableDirectConverters.TryGetValue(type, out value))
					{
						num = 0;
						break;
					}
					goto IL_0368;
				case 15:
				{
					fsBaseConverter fsBaseConverter3 = new fsForwardConverter(fsForwardAttribute2);
					fsBaseConverter3.Serializer = this;
					return _cachedConverters[type] = fsBaseConverter3;
				}
				case 9:
					if (fsObjectAttribute2.Converter != null)
					{
						num = 20;
						break;
					}
					goto IL_00d7;
				default:
					if (type == null)
					{
						return null;
					}
					num = 4;
					break;
				case 10:
					{
						return _cachedConverters[type] = null;
					}
					IL_00d7:
					num = 14;
					break;
					IL_02df:
					num = 3;
					break;
					IL_031d:
					num = 6;
					break;
					IL_0368:
					num = 8;
					break;
					IL_030f:
					return value2;
				}
			}
		}

		public unsafe fsResult TrySerialize(Type storageType, object instance, out fsData data)
		{
			return ((fsSerializer)(this)).TrySerialize((Type)(storageType), (instance), out *(fsData*)((UIntPtr)Unsafe.AsPointer(ref data)), (Type)(null));
		}

		public unsafe fsResult TrySerialize(Type storageType, object instance, out fsData data, Type overrideConverterType)
		{
			int num;
			if (instance != null)
			{
				num = 0;
				goto IL_000b;
			}
			Type type = storageType;
			goto IL_00af;
			IL_00af:
			Type type2 = type;
			num = 1;
			goto IL_000b;
			IL_000b:
			List<fsObjectProcessor> list = default;
			while (true)
			{
				fsResult result;
				switch (num)
				{
				case 3:
					this.m_onBeforeObjectSerialized(instance);
					goto IL_00bd;
				case 4:
					data = new fsData();
					fsSerializer.Invoke_OnAfterSerialize((List<fsObjectProcessor>)(list), (Type)(storageType), (instance), ref *(fsData*)((UIntPtr)Unsafe.AsPointer(ref data)));
					return fsResult.Success;
				case 2:
					if (this.m_onBeforeObjectSerialized != null)
					{
						num = 3;
						continue;
					}
					goto IL_00bd;
				case 1:
					{
						Type type3 = type2;
						list = ((fsSerializer)(this)).GetProcessors((Type)(type3));
						fsSerializer.Invoke_OnBeforeSerialize((List<fsObjectProcessor>)(list), (Type)(storageType), (instance));
						num = ((instance != null) ? 2 : 4);
						continue;
					}
					IL_00bd:
					try
					{
						switch (0)
						{
						default:
							((fsCyclicReferenceManager)(_references)).Enter();
							result = ((fsSerializer)(this)).Internal_Serialize((Type)(storageType), (instance), out *(fsData*)((UIntPtr)Unsafe.AsPointer(ref data)), (Type)(overrideConverterType));
							break;
						}
					}
					finally
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								((fsSerializer.fsLazyCycleDefinitionWriter)(_lazyReferenceWriter)).Clear();
								break;
							default:
								if (((fsCyclicReferenceManager)(_references)).Exit())
								{
									num = 0;
									continue;
								}
								break;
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
							((fsSerializer)(this)).TrySerializeVersioning((instance), ref *(fsData*)((UIntPtr)Unsafe.AsPointer(ref data)));
							fsSerializer.Invoke_OnAfterSerialize((List<fsObjectProcessor>)(list), (Type)(storageType), (instance), ref *(fsData*)((UIntPtr)Unsafe.AsPointer(ref data)));
							if (this.m_onAfterObjectSerialized != null)
							{
								goto IL_0161;
							}
							break;
						case 1:
							this.m_onAfterObjectSerialized(instance, data);
							break;
						}
						break;
						IL_0161:
						num = 1;
					}
					return result;
				}
				break;
			}
			type = instance.GetType();
			goto IL_00af;
		}

		private unsafe fsResult Internal_Serialize(Type storageType, object instance, out fsData data, Type overrideConverterType)
		{
			int num = 7;
			bool flag = default;
			Type type = default;
			ushort num2 = default;
			fsBaseConverter fsBaseConverter2 = default;
			fsResult result = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					data = new fsData();
					return fsResult.Success;
				case 5:
					flag = ((Type)(type)).RTIsDefined<fsSerializeAsReference>((((byte)(1))) != 0);
					if (flag)
					{
						num = 2;
						continue;
					}
					goto IL_0072;
				case 0:
					fsSerializer.EnsureDictionary(ref *(fsData*)((UIntPtr)Unsafe.AsPointer(ref data)));
					num = ((!fsGlobalConfig.LubanMode) ? 8 : 13);
					continue;
				case 6:
					((fsData)(data)).AsDictionary["$type"] = new fsData(num2);
					if (!fsGlobalConfig.ReleaseMode)
					{
						num = 10;
						continue;
					}
					goto IL_0110;
				case 15:
					throw new Exception($"类型未注册: {type}");
				default:
					type = instance.GetType();
					fsBaseConverter2 = ((fsSerializer)(this)).GetConverter((Type)(type), (Type)(overrideConverterType));
					num = ((fsBaseConverter2 == null) ? 3 : 5);
					continue;
				case 14:
					data = fsData.CreateDictionary();
					((fsSerializer.fsLazyCycleDefinitionWriter)(_lazyReferenceWriter)).WriteReference((((fsCyclicReferenceManager)(_references)).GetReferenceId((instance))), (Dictionary<string, fsData>)(((fsData)(data)).AsDictionary));
					return fsResult.Success;
				case 11:
					if (storageType != type)
					{
						num = 1;
						continue;
					}
					goto IL_0110;
				case 13:
					((fsData)(data)).AsDictionary["$type"] = new fsData(type.FullName.Replace("cfg.", ""));
					goto IL_0110;
				case 1:
					if (((fsBaseConverter)(((fsSerializer)(this)).GetConverter((Type)(storageType), (Type)(overrideConverterType)))).RequestInheritanceSupport((Type)(storageType)))
					{
						num = 0;
						continue;
					}
					goto IL_0110;
				case 2:
					num = (((fsCyclicReferenceManager)(_references)).IsReference((instance)) ? 14 : 12);
					continue;
				case 10:
					((fsData)(data)).AsDictionary["$typename"] = new fsData(type.FullName);
					goto IL_0110;
				case 4:
					((fsSerializer)(this)).TryPush((instance));
					result = ((fsBaseConverter)(fsBaseConverter2)).TrySerialize((instance), out *(fsData*)((UIntPtr)Unsafe.AsPointer(ref data)), (Type)(type));
					((fsSerializer)(this)).TryPop((instance));
					if (!((fsResult*)((nint)(&result)))->Failed)
					{
						num = 11;
						continue;
					}
					return result;
				case 8:
					num2 = TypeIdResolver.GetIdByType((Type)(storageType), (Type)(type));
					num = ((num2 == 65535) ? 15 : 6);
					continue;
				case 9:
					((fsSerializer.fsLazyCycleDefinitionWriter)(_lazyReferenceWriter)).WriteDefinition((((fsCyclicReferenceManager)(_references)).GetReferenceId((instance))), (fsData)(data));
					break;
				case 12:
					{
						((fsCyclicReferenceManager)(_references)).MarkSerialized((instance));
						goto IL_0072;
					}
					IL_0072:
					num = 4;
					continue;
					IL_0110:
					if (flag)
					{
						num = 9;
						continue;
					}
					break;
				}
				break;
			}
			return result;
		}

		public unsafe fsResult TryDeserialize(fsData data, Type storageType, ref object result)
		{
			return ((fsSerializer)(this)).TryDeserialize((fsData)(data), (Type)(storageType), ref *(object*)((UIntPtr)Unsafe.AsPointer(ref result)), (Type)(null));
		}

		public unsafe fsResult TryDeserialize(fsData data, Type storageType, ref object result, Type overrideConverterType)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((fsData)(data)).IsNull)
					{
						break;
					}
					try
					{
						switch (0)
						{
						default:
							((fsCyclicReferenceManager)(_references)).Enter();
							return ((fsSerializer)(this)).Internal_Deserialize((fsData)(data), (Type)(storageType), ref *(object*)((UIntPtr)Unsafe.AsPointer(ref result)), (Type)(overrideConverterType));
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((fsCyclicReferenceManager)(_references)).Exit();
							break;
						}
					}
				case 0:
				{
					result = null;
					List<fsObjectProcessor> list = ((fsSerializer)(this)).GetProcessors((Type)(storageType));
					fsSerializer.Invoke_OnBeforeDeserialize((List<fsObjectProcessor>)(list), (Type)(storageType), ref *(fsData*)((UIntPtr)(&data)));
					fsSerializer.Invoke_OnAfterDeserialize((List<fsObjectProcessor>)(list), (Type)(storageType), (null));
					return fsResult.Success;
				}
				}
				num = 0;
			}
		}

		private unsafe fsResult Internal_Deserialize(fsData data, Type storageType, ref object result, Type overrideConverterType)
		{
			int num = 6;
			fsBaseConverter fsBaseConverter2 = default;
			Type type = default;
			fsResult fsResult2 = default;
			Type type3 = default;
			fsData fsData3 = default;
			fsMigrateToAttribute fsMigrateToAttribute2 = default;
			long num2 = default;
			string text = default;
			fsData fsData4 = default;
			List<fsObjectProcessor> list = default;
			Type type5 = default;
			fsData fsData5 = default;
			Type type4 = default;
			while (true)
			{
				Type type2;
				fsData fsData2;
				switch (num)
				{
				case 2:
					fsBaseConverter2 = ((fsSerializer)(this)).GetConverter((Type)(type), (Type)(overrideConverterType));
					num = ((fsBaseConverter2 == null) ? 0 : 17);
					continue;
				case 24:
					((fsResult*)((nint)(&fsResult2)))->AddMessage((string)(ZString.Format((string)("{0} value must be a integer"), (string)("$type"))));
					goto IL_046d;
				case 22:
					((fsResult*)((nint)(&fsResult2)))->AddMessage((string)(ZString.Format((string)("Ignoring type specifier. Field or type {0} can't hold and instance of type {1}"), (Type)(storageType), (Type)(type3))));
					goto IL_046d;
				case 10:
					if (((fsSerializer)(this)).IgnoreTypeOnDeserialize != null)
					{
						num = 33;
						continue;
					}
					goto IL_023c;
				case 21:
					if (((fsData)(data)).AsDictionary.ContainsKey("_name"))
					{
						num = 27;
						continue;
					}
					goto IL_05ec;
				default:
					num = (fsSerializer.IsObjectReference((fsData)(data)) ? 13 : 19);
					continue;
				case 8:
					if (!storageType.IsAssignableFrom(type3))
					{
						num = 22;
						continue;
					}
					type = type3;
					goto IL_046d;
				case 1:
					((fsResult*)((nint)(&fsResult2)))->AddMessage((string)(ZString.Format((string)("Luban type {0} can not be resolved for {1}"), (string)(((fsData)(fsData3)).AsString), (Type)(storageType))));
					goto IL_046d;
				case 14:
					type3 = fsMigrateToAttribute2.targetType;
					goto IL_01f6;
				case 4:
					fsMigrateToAttribute2 = ((Type)(type3)).RTGetAttribute<fsMigrateToAttribute>((((byte)(1))) != 0);
					if (fsMigrateToAttribute2 != null)
					{
						num = 34;
						continue;
					}
					goto IL_01f6;
				case 31:
					num2 = ((fsData)(fsData3)).AsInt64;
					text = ((fsData)(fsData4)).AsString;
					type3 = TypeIdResolver.GetTypeById((Type)(storageType), (((ushort)num2)));
					if (type3 == null)
					{
						num = 21;
						continue;
					}
					goto IL_0415;
				case 29:
					list = ((fsSerializer)(this)).GetProcessors((Type)(type));
					fsSerializer.Invoke_OnBeforeDeserialize((List<fsObjectProcessor>)(list), (Type)(type), ref *(fsData*)((UIntPtr)(&data)));
					if (fsSerializer.IsTypeSpecified((fsData)(data)))
					{
						num = 30;
						continue;
					}
					goto IL_046d;
				case 15:
					if (((fsData)(fsData3)).IsString)
					{
						num = 7;
						continue;
					}
					goto IL_0224;
				case 25:
					type3 = fsMigrateToAttribute2.targetType.MakeGenericType(type3.GetGenericArguments());
					goto IL_01f6;
				case 23:
					type5 = type3;
					if (type3.IsGenericType)
					{
						num = 3;
						continue;
					}
					goto IL_00b7;
				case 13:
				{
					int num3 = int.Parse(((fsData)(((fsData)(data)).AsDictionary["$ref"])).AsString);
					result = ((fsCyclicReferenceManager)(_references)).GetReferenceObject((num3));
					return fsResult.Success;
				}
				case 17:
					if (result != null)
					{
						num = 5;
						continue;
					}
					goto IL_0640;
				case 9:
					throw new Exception("TargetType of [fsMigrateToAttribute] must implement IMigratable<T> with T being the target type");
				case 16:
					num = ((!((fsData)(fsData3)).IsInt64) ? 24 : 31);
					continue;
				case 34:
					num = (typeof(IMigratable).IsAssignableFrom(fsMigrateToAttribute2.targetType) ? 23 : 9);
					continue;
				case 3:
					if (fsMigrateToAttribute2.targetType.IsGenericTypeDefinition)
					{
						num = 25;
						continue;
					}
					goto IL_00b7;
				case 11:
					data = rewriteBeforeTypeResolution(storageType, data, ((fsSerializer)(this)).IgnoreTypeOnDeserialize);
					goto IL_0598;
				case 12:
					((fsResult*)((nint)(&fsResult2)))->AddMessage((string)(ZString.Format((string)("{0}{1} type can not be resolved"), (num2), (string)(text))));
					goto IL_046d;
				case 0:
					return fsResult.Warn((string)(ZString.Format((string)("No Converter available for {0}"), (Type)(type))));
				case 27:
					((fsData)(((fsData)(data)).AsDictionary["_name"])).AsString;
					goto IL_05ec;
				case 33:
					if (!((fsSerializer)(this)).IgnoreTypeOnDeserialize(type3))
					{
						goto IL_023c;
					}
					goto IL_046d;
				case 20:
					type2 = result.GetType();
					goto IL_0623;
				case 28:
					fsData2 = new fsData("");
					goto IL_0631;
				case 7:
					type3 = ReflectionTools.GetType((string)(((fsData)(fsData3)).AsString), (((byte)(1))) != 0, (Type)(storageType));
					if (type3 == null)
					{
						num = 1;
						continue;
					}
					goto IL_0415;
				case 32:
					fsData4 = fsData5;
					if (fsGlobalConfig.LubanMode)
					{
						num = 15;
						continue;
					}
					goto IL_0224;
				case 26:
					type = type4;
					type5 = null;
					if (rewriteBeforeTypeResolution != null)
					{
						num = 11;
						continue;
					}
					goto IL_0598;
				case 30:
					fsData3 = ((fsData)(data)).AsDictionary["$type"];
					num = ((!((fsData)(data)).AsDictionary.ContainsKey("$typename")) ? 28 : 18);
					continue;
				case 19:
					fsResult2 = fsResult.Success;
					if (result != null)
					{
						num = 20;
						continue;
					}
					type2 = storageType;
					goto IL_0623;
				case 18:
					fsData2 = ((fsData)(data)).AsDictionary["$typename"];
					goto IL_0631;
				case 5:
					{
						if (!(result.GetType() != type))
						{
							break;
						}
						goto IL_0640;
					}
					IL_05ec:
					num = 12;
					continue;
					IL_0415:
					num = 10;
					continue;
					IL_01f6:
					num = 8;
					continue;
					IL_0631:
					fsData5 = fsData2;
					num = 32;
					continue;
					IL_0623:
					type4 = type2;
					num = 26;
					continue;
					IL_0598:
					num = 29;
					continue;
					IL_023c:
					num = 4;
					continue;
					IL_0640:
					try
					{
						switch (0)
						{
						default:
							result = ((fsBaseConverter)(fsBaseConverter2)).CreateInstance((fsData)(data), (Type)(type));
							break;
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							return fsResult.Fail((string)(ZString.Format((string)("CreateInstance Failed: {0}"), (Exception)(ex2))));
						}
						}
					}
					break;
					IL_00b7:
					num = 14;
					continue;
					IL_0224:
					num = 16;
					continue;
					IL_046d:
					num = 2;
					continue;
				}
				break;
			}
			num = 1;
			while (true)
			{
				switch (num)
				{
				case 7:
				{
					object obj = ((fsBaseConverter)(((fsSerializer)(this)).GetConverter((Type)(type5), (Type)(null)))).CreateInstance((fsData)(data), (Type)(type5));
					((fsSerializer)(this)).TryDeserializeVersioning(ref *(object*)((UIntPtr)(&obj)), ref *(fsData*)((UIntPtr)(&data)));
					((fsSerializer)(this)).TryDeserializeMigration(ref *(object*)((UIntPtr)Unsafe.AsPointer(ref result)), ref *(fsData*)((UIntPtr)(&data)), (Type)(type5), (obj));
					break;
				}
				case 5:
					fsSerializer.Invoke_OnBeforeDeserializeAfterInstanceCreation((List<fsObjectProcessor>)(list), (Type)(type), (result), ref *(fsData*)((UIntPtr)(&data)));
					if (fsSerializer.IsObjectDefinition((fsData)(data)))
					{
						num = 3;
						continue;
					}
					goto IL_085f;
				case 8:
					((fsSerializer)(this)).TryPop((result));
					return fsResult2;
				case 4:
					data = ((fsData)(data)).AsDictionary["$content"];
					goto IL_0888;
				case 3:
				{
					int num4 = int.Parse(((fsData)(((fsData)(data)).AsDictionary["$id"])).AsString);
					((fsCyclicReferenceManager)(_references)).AddReferenceWithId((num4), (result));
					goto IL_085f;
				}
				case 2:
					((fsSerializer)(this)).TryPush((result));
					fsResult2 = (fsResult2) + (((fsBaseConverter)(fsBaseConverter2)).TryDeserialize((fsData)(data), ref *(object*)((UIntPtr)Unsafe.AsPointer(ref result)), (Type)(type)));
					if (((fsResult*)((nint)(&fsResult2)))->Succeeded)
					{
						num = 6;
						continue;
					}
					goto IL_0783;
				case 9:
					if (fsSerializer.IsWrappedData((fsData)(data)))
					{
						num = 4;
						continue;
					}
					goto IL_0888;
				case 6:
					fsSerializer.Invoke_OnAfterDeserialize((List<fsObjectProcessor>)(list), (Type)(type), (result));
					goto IL_0783;
				default:
					num = ((!(type5 != null)) ? 0 : 7);
					continue;
				case 0:
					{
						((fsSerializer)(this)).TryDeserializeVersioning(ref *(object*)((UIntPtr)Unsafe.AsPointer(ref result)), ref *(fsData*)((UIntPtr)(&data)));
						break;
					}
					IL_085f:
					num = 9;
					continue;
					IL_0783:
					num = 8;
					continue;
					IL_0888:
					num = 2;
					continue;
				}
				num = 5;
			}
		}

		private void TryPush(object o)
		{
			int num = 2;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					if (o is ISerializationCollector)
					{
						num = 0;
						continue;
					}
					return;
				case 6:
				{
					ISerializationCollector serializationCollector = (ISerializationCollector)obj2;
					_collectors.Push((ISerializationCollector)o);
					((ISerializationCollector)((ISerializationCollector)o)).OnPush((ISerializationCollector)(serializationCollector));
					return;
				}
				case 3:
					obj = _collectors.Peek();
					break;
				default:
					if (o is ISerializationCollectable)
					{
						num = 1;
						continue;
					}
					goto IL_0108;
				case 5:
					((ISerializationCollector)(_collectors.Peek())).OnCollect((ISerializationCollectable)((ISerializationCollectable)o), (_collectableDepth));
					goto IL_0108;
				case 0:
					_collectableDepth = -1;
					if (_collectors.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						obj = null;
						break;
					}
					num = 3;
					continue;
				case 1:
					{
						_collectableDepth += 1;
						if (_collectors.Count > 0)
						{
							num = 5;
							continue;
						}
						goto IL_0108;
					}
					IL_0108:
					num = 4;
					continue;
				}
				obj2 = obj;
				num = 6;
			}
		}

		private void TryPop(object o)
		{
			int num = 6;
			ISerializationCollector serializationCollector = default;
			object obj = default;
			ISerializationCollector serializationCollector3 = default;
			while (true)
			{
				ISerializationCollector serializationCollector4;
				object obj2;
				switch (num)
				{
				default:
					if (o is ISerializationCollector)
					{
						num = 4;
						break;
					}
					goto IL_0052;
				case 3:
					((ISerializationCollector)(serializationCollector)).OnPop((ISerializationCollector)(obj));
					goto IL_0052;
				case 1:
					serializationCollector4 = serializationCollector3;
					obj2 = _collectors.Peek();
					goto IL_00e6;
				case 2:
					serializationCollector4 = serializationCollector3;
					obj2 = null;
					goto IL_00e6;
				case 4:
				{
					_collectableDepth = 0;
					ISerializationCollector serializationCollector2 = _collectors.Pop();
					if (_collectors.Count <= 0)
					{
						serializationCollector3 = serializationCollector2;
						num = 2;
					}
					else
					{
						serializationCollector3 = serializationCollector2;
						num = 1;
					}
					break;
				}
				case 0:
					if (o is ISerializationCollectable)
					{
						num = 5;
						break;
					}
					return;
				case 5:
					{
						_collectableDepth -= 1;
						return;
					}
					IL_0052:
					num = 0;
					break;
					IL_00e6:
					obj = obj2;
					serializationCollector = serializationCollector4;
					num = 3;
					break;
				}
			}
		}

		private void TrySerializeVersioning(object currentInstance, ref fsData data)
		{
			fsMigrateVersionsAttribute fsMigrateVersionsAttribute2 = default;
						goto __obf_state_265_default;
			__obf_state_265_0:
				((fsData)(data)).AsDictionary["$version"] = new fsData(fsMigrateVersionsAttribute2.previousTypes.Length);
				return;
			__obf_state_265_3:
				if (fsMigrateVersionsAttribute2.previousTypes.Length != 0)
				{
					goto __obf_state_265_0;
				}
				return;
			__obf_state_265_1:
				if (((fsData)(data)).IsDictionary)
				{
					goto __obf_state_265_2;
				}
				return;
			__obf_state_265_2:
				fsMigrateVersionsAttribute2 = ((Type)(currentInstance.GetType())).RTGetAttribute<fsMigrateVersionsAttribute>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				if (fsMigrateVersionsAttribute2 != null)
				{
					goto __obf_state_265_3;
				}
				return;
			__obf_state_265_default:
				if (currentInstance is IMigratable)
				{
					goto __obf_state_265_1;
				}
				return;


		}

		private unsafe void TryDeserializeVersioning(ref object currentInstance, ref fsData currentData)
		{
			int num = 3;
			fsMigrateVersionsAttribute fsMigrateVersionsAttribute2 = default;
			Type type2 = default;
			int num2 = default;
			fsData value = default;
			Type[] previousTypes = default;
			while (true)
			{
				Type type3;
				switch (num)
				{
				case 5:
					fsMigrateVersionsAttribute2 = ((Type)(type2)).RTGetAttribute<fsMigrateVersionsAttribute>((((byte)(1))) != 0);
					if (fsMigrateVersionsAttribute2 != null)
					{
						num = 4;
						break;
					}
					return;
				case 2:
					type3 = type2;
					num2 = (int)((fsData)(value)).AsInt64;
					goto IL_0129;
				case 4:
					previousTypes = fsMigrateVersionsAttribute2.previousTypes;
					if (previousTypes.Length > num2)
					{
						num = 0;
						break;
					}
					return;
				case 1:
					type3 = currentInstance.GetType();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((fsData)(currentData)).AsDictionary.TryGetValue("$version", out value))
					{
						type2 = type3;
						num = 2;
						break;
					}
					goto IL_0129;
				case 6:
					if (((fsData)(currentData)).IsDictionary)
					{
						num = 1;
						break;
					}
					return;
				default:
					if (currentInstance is IMigratable)
					{
						num = 6;
						break;
					}
					return;
				case 0:
					{
						Type type = previousTypes[num2];
						((fsSerializer)(this)).TryDeserializeMigration(ref *(object*)((UIntPtr)Unsafe.AsPointer(ref currentInstance)), ref *(fsData*)((UIntPtr)Unsafe.AsPointer(ref currentData)), (Type)(type), (null));
						return;
					}
					IL_0129:
					type2 = type3;
					num = 5;
					break;
				}
			}
		}

		private unsafe void TryDeserializeMigration(ref object currentInstance, ref fsData currentData, Type previousType, object previousInstance)
		{
			int num = 0;
			Type type = default;
			MethodInfo[] array2 = default;
			Func<MethodInfo, bool> func = default;
			MethodInfo methodInfo2 = default;
			fsBaseConverter fsBaseConverter2 = default;
			fsData fsData2 = default;
			while (true)
			{
				InterfaceMapping interfaceMap;
				switch (num)
				{
				case 1:
					type = currentInstance.GetType();
					if (type.IsGenericType)
					{
						num = 4;
						break;
					}
					goto IL_00a2;
				case 3:
					if (((fsData)(currentData)).IsDictionary)
					{
						num = 1;
						break;
					}
					return;
				default:
					if (currentInstance is IMigratable)
					{
						num = 3;
						break;
					}
					return;
				case 4:
					if (previousType.IsGenericTypeDefinition)
					{
						num = 2;
						break;
					}
					goto IL_00a2;
				case 2:
					{
						previousType = previousType.MakeGenericType(type.GetGenericArguments());
						goto IL_00a2;
					}
					IL_00a2:
					try
					{
						switch (0)
						{
						default:
						{
							Type type2 = type;
							Type typeFromHandle = typeof(IMigratable<>);
							Type[] array = new Type[ExprUtility.Xor((-2097817526), (-2097817525))];
							array[0] = previousType;
							interfaceMap = type2.GetInterfaceMap(typeFromHandle.MakeGenericType(array));
							break;
						}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							throw new Exception(ZString.Concat((string)("Type must implement IMigratable<T> for each one of the types specified in the [fsMigrateVersionsAttribute] or [fsMigrateToAttribute]\n"), (string)(ex2.Message)));
						}
						}
					}
					num = 2;
					while (true)
					{
						MethodInfo[] array3;
						Func<MethodInfo, bool> func2;
						MethodInfo methodInfo3;
						switch (num)
						{
						case 1:
							array3 = array2;
							func2 = (<>c.<>9__65_0 = (MethodInfo m) => m.Name == "Migrate");
							goto IL_01e5;
						default:
							array3 = interfaceMap.InterfaceMethods;
							func2 = <>c.<>9__65_0;
							if (func2 == null)
							{
								func = func2;
								array2 = array3;
								num = 1;
								break;
							}
							goto IL_01e5;
						case 0:
							methodInfo3 = methodInfo2;
							previousInstance = ((fsBaseConverter)(fsBaseConverter2)).CreateInstance((fsData)(currentData), (Type)(previousType));
							goto IL_0203;
						case 3:
							methodInfo3 = ((IEnumerable<MethodInfo>)(array2)).First((Func<MethodInfo, bool>)(func));
							fsBaseConverter2 = ((fsSerializer)(this)).GetConverter((Type)(previousType), (Type)(null));
							if (previousInstance == null)
							{
								methodInfo2 = methodInfo3;
								num = 0;
								break;
							}
							goto IL_0203;
						case 4:
							{
								MethodInfo methodInfo = methodInfo2;
								fsResult fsResult2 = ((fsBaseConverter)(fsBaseConverter2)).TryDeserialize((fsData)(currentData), ref *(object*)((UIntPtr)(&previousInstance)), (Type)(previousType));
								((fsResult*)((nint)(&fsResult2)))->AssertSuccess();
								methodInfo.Invoke(currentInstance, ReflectionTools.SingleTempArgsArray((previousInstance)));
								fsResult2 = ((fsBaseConverter)(fsBaseConverter2)).TrySerialize((previousInstance), out *(fsData*)((UIntPtr)(&fsData2)), (Type)(previousType));
								((fsResult*)((nint)(&fsResult2)))->AssertSuccess();
								Dictionary<string, fsData>.Enumerator enumerator = ((fsData)(fsData2)).AsDictionary.GetEnumerator();
								try
								{
									while (true)
									{
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (enumerator.MoveNext())
												{
													num = 1;
													continue;
												}
												return;
											}
											break;
										}
										KeyValuePair<string, fsData> current = enumerator.Current;
										((fsData)(currentData)).AsDictionary.Remove(current.Key);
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
							IL_0203:
							methodInfo2 = methodInfo3;
							num = 4;
							break;
							IL_01e5:
							func = func2;
							array2 = array3;
							num = 3;
							break;
						}
					}
				}
			}
		}

		public void AddProcessor(fsObjectProcessor processor)
		{
			_processors.Add(processor);
			_cachedProcessors = new Dictionary<Type, List<fsObjectProcessor>>();
		}

		public void RemoveProcessor<TProcessor>()
		{
			int num = ExprUtility.Multiply((-1691519837), (0));
			while (num < _processors.Count)
			{
				if (_processors[num] is TProcessor)
				{
					_processors.RemoveAt(num);
				}
				else
				{
					num += 1;
				}
			}
			_cachedProcessors = new Dictionary<Type, List<fsObjectProcessor>>();
		}
	}
}
