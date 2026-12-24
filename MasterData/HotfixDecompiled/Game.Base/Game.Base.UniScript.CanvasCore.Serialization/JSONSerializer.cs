namespace Game.Base.UniScript.CanvasCore.Serialization
{
	public class JSONSerializer
	{
		private static ThreadLocal<List<JSONSerializer>> instancePool;

		private static ConcurrentDictionary<string, fsData> dataCache;

		private static readonly Encoding Utf8NoBom;

		private readonly fsSerializer serializer = JSONSerializer.CreateSerializer();

		private static JSONSerializer getInstance()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0077;
			IL_0077:
			num = 3;
			goto IL_0008;
			IL_0008:
			JSONSerializer jSONSerializer2 = default;
			List<JSONSerializer> list2 = default;
			int num3 = default;
			while (true)
			{
				JSONSerializer jSONSerializer;
				List<JSONSerializer> list;
				int num2;
				switch (num)
				{
				case 0:
					jSONSerializer = jSONSerializer2;
					list = list2;
					num2 = num3;
					TraceRt.WS((489225494));
					goto IL_00f0;
				case 1:
				{
					JSONSerializer result = jSONSerializer2;
					list2.RemoveAt(num3);
					return result;
				}
				case 3:
					if (instancePool.Value.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						continue;
					}
					return new JSONSerializer();
				case 2:
					{
						jSONSerializer = instancePool.Value[0];
						list = instancePool.Value;
						num2 = 0;
						if (TraceRt.On)
						{
							num3 = num2;
							list2 = list;
							jSONSerializer2 = jSONSerializer;
							num = 0;
							continue;
						}
						goto IL_00f0;
					}
					IL_00f0:
					num3 = num2;
					list2 = list;
					jSONSerializer2 = jSONSerializer;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((194142325));
			goto IL_0077;
		}

		private void returnPool()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0076;
			IL_0076:
			num = 2;
			goto IL_0008;
			IL_0008:
			JSONSerializer jSONSerializer = default;
			List<JSONSerializer> list = default;
			while (true)
			{
				List<JSONSerializer> list2;
				JSONSerializer jSONSerializer2;
				switch (num)
				{
				case 2:
					list2 = instancePool.Value;
					jSONSerializer2 = this;
					if (TraceRt.On)
					{
						jSONSerializer = jSONSerializer2;
						list = list2;
						num = 0;
						continue;
					}
					goto IL_0088;
				case 0:
					list2 = list;
					jSONSerializer2 = jSONSerializer;
					TraceRt.WS((119144123));
					goto IL_0088;
				case 1:
					{
						list.Add(jSONSerializer);
						return;
					}
					IL_0088:
					jSONSerializer = jSONSerializer2;
					list = list2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((475199648));
			goto IL_0076;
		}

		internal static fsSerializer CreateSerializer()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return new fsSerializer(PresentationTaskReference.RewriteUnavailableTask);
			}
			TraceRt.E0((487425980));
			goto IL_0021;
		}

		static JSONSerializer()
		{
			instancePool = new ThreadLocal<List<JSONSerializer>>(() => new List<JSONSerializer>());
			dataCache = new ConcurrentDictionary<string, fsData>();
			Utf8NoBom = new UTF8Encoding((byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			JSONSerializer.FlushMem();
		}

		public static void FlushMem()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_005b;
			IL_005b:
			num = 3;
			goto IL_0008;
			IL_0008:
			ConcurrentDictionary<string, fsData> concurrentDictionary2 = default;
			ConcurrentDictionary<string, fsData> concurrentDictionary3 = default;
			while (true)
			{
				ConcurrentDictionary<string, fsData> concurrentDictionary;
				switch (num)
				{
				case 3:
				{
					ConcurrentDictionary<string, fsData> concurrentDictionary4 = dataCache;
					if (concurrentDictionary4 == null)
					{
						concurrentDictionary2 = concurrentDictionary4;
						num = 6;
					}
					else
					{
						concurrentDictionary2 = concurrentDictionary4;
						num = 2;
					}
					continue;
				}
				case 1:
					concurrentDictionary = concurrentDictionary3;
					TraceRt.WS((ExprUtility.Multiply((-363245587), (1467348194))));
					goto IL_00d0;
				case 5:
					concurrentDictionary3.Clear();
					goto case 6;
				case 6:
					num = 4;
					continue;
				case 2:
					concurrentDictionary = concurrentDictionary2;
					if (TraceRt.On)
					{
						concurrentDictionary3 = concurrentDictionary;
						num = 1;
						continue;
					}
					goto IL_00d0;
				case 4:
					{
						fsMetaType.FlushMem();
						return;
					}
					IL_00d0:
					concurrentDictionary3 = concurrentDictionary;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((224205203));
			goto IL_005b;
		}

		public static void SerializeToFile(string path, Type type, object instance, bool pretyJson = false, bool releaseMode = false)
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E2((ExprUtility.Add((-1570198025), (1910361117))), (pretyJson ? 1 : 0), (releaseMode ? 1 : 0));
			}
			try
			{
				switch (0)
				{
				}
				JSONSerializer.SerializeToFileStream((string)(path), (Type)(type), (instance), ((pretyJson ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0, ((releaseMode ? ((byte)1) : ((byte)0))) != 0);
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Log.Error((Exception)(ex));
			}
		}

		public static void SerializeToFileStream(string path, Type type, object instance, bool pretyJson = false, bool bSaveJson = true, bool releaseMode = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003f;
			IL_003f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				bool releaseMode2 = fsGlobalConfig.ReleaseMode;
				JSONSerializer jSONSerializer = JSONSerializer.getInstance();
				try
				{
					num = 1;
					while (true)
					{
						switch (num)
						{
						default:
							fsGlobalConfig.ReleaseMode = releaseMode;
							num = (Threader.applicationIsPlaying ? 2 : 0);
							break;
						case 2:
						{
							string contents = ((JSONSerializer)(jSONSerializer))._internal_Serialize((Type)(type), (instance), ((pretyJson ? ((byte)1) : ((byte)0))) != 0, ((bSaveJson ? ((byte)1) : ((byte)0))) != 0);
							File.WriteAllText(path, contents, Utf8NoBom);
							return;
						}
						case 0:
							((JSONSerializer)(jSONSerializer))._internal_SerializeToFile((string)(path), (Type)(type), (instance), ((pretyJson ? ((byte)1) : ((byte)0))) != 0, ((bSaveJson ? ((byte)1) : ((byte)0))) != 0);
							return;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						fsGlobalConfig.ReleaseMode = releaseMode2;
						((JSONSerializer)(jSONSerializer)).returnPool();
						break;
					}
				}
			}
			}
			TraceRt.E3((421117579), (pretyJson ? 1 : 0), (bSaveJson ? 1 : 0), (releaseMode ? 1 : 0));
			goto IL_003f;
		}

		public static string Serialize(Type type, object instance, bool pretyJson = false, bool bSaveJson = true, bool releaseMode = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002d;
			IL_002d:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				bool releaseMode2 = fsGlobalConfig.ReleaseMode;
				JSONSerializer jSONSerializer = JSONSerializer.getInstance();
				try
				{
					switch (0)
					{
					default:
						fsGlobalConfig.ReleaseMode = releaseMode;
						return ((JSONSerializer)(jSONSerializer))._internal_Serialize((Type)(type), (instance), ((pretyJson ? ((byte)1) : ((byte)0))) != 0, ((bSaveJson ? ((byte)1) : ((byte)0))) != 0);
					}
				}
				finally
				{
					switch (0)
					{
					default:
						fsGlobalConfig.ReleaseMode = releaseMode2;
						((JSONSerializer)(jSONSerializer)).returnPool();
						break;
					}
				}
			}
			}
			TraceRt.E3((169380241), (pretyJson ? 1 : 0), (bSaveJson ? 1 : 0), (releaseMode ? 1 : 0));
			goto IL_002d;
		}

		public string SerializeNonStatic(Type type, object instance, bool pretyJson = false, bool bSaveJson = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((JSONSerializer)(this))._internal_Serialize((Type)(type), (instance), ((pretyJson ? ((byte)1) : ((byte)0))) != 0, ((bSaveJson ? ((byte)1) : ((byte)0))) != 0);
			}
			TraceRt.E2((345361581), (pretyJson ? 1 : 0), (bSaveJson ? 1 : 0));
			goto IL_0029;
		}

		public unsafe static fsData SerializeToCSharpFsData(Type type, object instance)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0023;
			IL_0023:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				JSONSerializer jSONSerializer = JSONSerializer.getInstance();
				try
				{
					switch (0)
					{
					default:
					{
						((fsSerializer)(jSONSerializer.serializer)).PurgeTemporaryData();
						fsData result = default;
						fsResult fsResult2 = ((fsSerializer)(jSONSerializer.serializer)).TrySerialize((Type)(type), (instance), out *(fsData*)((UIntPtr)(&result)), (Type)(null));
						fsResult fsResult3 = ((fsResult*)((nint)(&fsResult2)))->AssertSuccess();
						((fsResult*)((nint)(&fsResult3)))->HasWarnings;
						return result;
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((JSONSerializer)(jSONSerializer)).returnPool();
						break;
					}
				}
			}
			}
			TraceRt.E0((0x986620B ^ 412835363));
			goto IL_0023;
		}

		private unsafe string _internal_Serialize(Type type, object instance, bool pretyJson = false, bool bSaveJson = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_001a;
			IL_001a:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				using SerializationContext.SerializationFrame serializationFrame = SerializationContext.BeginFrame((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				num = 2;
				ConcurrentDictionary<string, fsData> concurrentDictionary = default;
				object obj = default;
				fsData fsData2 = default;
				string text = default;
				fsData fsData3 = default;
				SerializationContext.SerializationFrame serializationFrame2 = default;
				int num2 = default;
				while (true)
				{
					ConcurrentDictionary<string, fsData> concurrentDictionary2;
					object obj2;
					fsData fsData4;
					SerializationContext.SerializationFrame serializationFrame3;
					int num3;
					switch (num)
					{
					case 0:
						concurrentDictionary2 = concurrentDictionary;
						obj2 = obj;
						fsData4 = fsData2;
						TraceRt.WS((229766284));
						goto IL_01ca;
					case 4:
						concurrentDictionary2 = dataCache;
						obj2 = text;
						fsData4 = fsData3;
						if (TraceRt.On)
						{
							fsData2 = fsData4;
							obj = obj2;
							concurrentDictionary = concurrentDictionary2;
							num = 0;
							break;
						}
						goto IL_01ca;
					case 3:
						serializationFrame3 = serializationFrame2;
						num3 = TraceRt.WI((num2), (100745604));
						goto IL_01a8;
					default:
						serializationFrame3 = serializationFrame;
						num3 = (((bSaveJson ? 1 : 0) == 0) ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							serializationFrame2 = serializationFrame3;
							num = 3;
							break;
						}
						goto IL_01a8;
					case 1:
					{
						serializationFrame2.noInterSerialize = (byte)num2 != 0;
						((fsSerializer)(serializer)).PurgeTemporaryData();
						fsResult fsResult2 = ((fsSerializer)(serializer)).TrySerialize((Type)(type), (instance), out *(fsData*)((UIntPtr)(&fsData3)), (Type)(null));
						fsResult fsResult3 = ((fsResult*)((nint)(&fsResult2)))->AssertSuccess();
						((fsResult*)((nint)(&fsResult3)))->HasWarnings;
						text = fsJsonPrinter.ToJson((fsData)(fsData3), ((pretyJson ? ((byte)1) : ((byte)0))) != 0);
						if (Threader.applicationIsPlaying)
						{
							num = 4;
							break;
						}
						goto IL_0114;
					}
					case 6:
						concurrentDictionary[(string)obj] = fsData2;
						goto IL_0114;
					case 5:
						{
							return text;
						}
						IL_01ca:
						fsData2 = fsData4;
						obj = obj2;
						concurrentDictionary = concurrentDictionary2;
						num = 6;
						break;
						IL_0114:
						num = 5;
						break;
						IL_01a8:
						num2 = num3;
						serializationFrame2 = serializationFrame3;
						num = 1;
						break;
					}
				}
			}
			}
			TraceRt.E2((514553851), (pretyJson ? 1 : 0), (bSaveJson ? 1 : 0));
			goto IL_001a;
		}

		private unsafe void _internal_SerializeToFile(string path, Type type, object instance, bool pretyJson = false, bool bSaveJson = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_002c;
			IL_002c:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				using SerializationContext.SerializationFrame serializationFrame = SerializationContext.BeginFrame((((byte)(0))) != 0);
				num = 0;
				int num2 = default;
				SerializationContext.SerializationFrame serializationFrame2 = default;
				fsData fsData2 = default;
				while (true)
				{
					SerializationContext.SerializationFrame serializationFrame3;
					int num3;
					switch (num)
					{
					default:
						serializationFrame3 = serializationFrame;
						num3 = (((bSaveJson ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							serializationFrame2 = serializationFrame3;
							num = 2;
							break;
						}
						goto IL_00d9;
					case 2:
						serializationFrame3 = serializationFrame2;
						num3 = TraceRt.WI((num2), (ExprUtility.Xor((403310089), (251129599))));
						goto IL_00d9;
					case 1:
						{
							serializationFrame2.noInterSerialize = (byte)num2 != 0;
							((fsSerializer)(serializer)).PurgeTemporaryData();
							fsResult fsResult2 = ((fsSerializer)(serializer)).TrySerialize((Type)(type), (instance), out *(fsData*)((UIntPtr)(&fsData2)), (Type)(null));
							fsResult fsResult3 = ((fsResult*)((nint)(&fsResult2)))->AssertSuccess();
							((fsResult*)((nint)(&fsResult3)))->HasWarnings;
							using StreamWriter streamWriter = new StreamWriter(path, (byte)(0) != 0, Utf8NoBom);
							switch (pretyJson ? 1 : 0)
							{
							default:
								fsJsonPrinter.PrettyJson((fsData)(fsData2), (TextWriter)(streamWriter));
								break;
							case 0:
								fsJsonPrinter.CompressedJson((fsData)(fsData2), (StreamWriter)(streamWriter));
								break;
							}
							return;
						}
						IL_00d9:
						num2 = num3;
						serializationFrame2 = serializationFrame3;
						num = 1;
						break;
					}
				}
			}
			}
			TraceRt.E2((230708809), (pretyJson ? 1 : 0), (bSaveJson ? 1 : 0));
			goto IL_002c;
		}

		public static T Deserialize<T>(string json)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Xor((2016438161), (1846856335))));
			}
			T result = default;
			JSONSerializer jSONSerializer = JSONSerializer.getInstance();
			try
			{
				result = (T)((JSONSerializer)(jSONSerializer)).Internal_Deserialize((Type)(typeof(T)), (string)(json), (null));
			}
			catch (Exception ex)
			{
				Log.Error((string)(ZString.Format((string)("解析graph报错:\nerror{0}"), (Exception)(ex))));
			}
			((JSONSerializer)(jSONSerializer)).returnPool();
			return result;
		}

		public static object Deserialize(Type type, string json)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				JSONSerializer jSONSerializer = JSONSerializer.getInstance();
				object result = ((JSONSerializer)(jSONSerializer)).Internal_Deserialize((Type)(type), (string)(json), (null));
				((JSONSerializer)(jSONSerializer)).returnPool();
				return result;
			}
			}
			TraceRt.E0((ExprUtility.Multiply((77372553), (144952279))));
			goto IL_0049;
		}

		public static T TryDeserializeOverwrite<T>(T instance, string json) where T : class
		{
			if (TraceRt.On)
			{
				TraceRt.E0((274923904));
			}
			JSONSerializer jSONSerializer = JSONSerializer.getInstance();
			T result = (T)((JSONSerializer)(jSONSerializer)).Internal_Deserialize((Type)(typeof(T)), (string)(json), (instance));
			((JSONSerializer)(jSONSerializer)).returnPool();
			return result;
		}

		public static object TryDeserializeOverwrite(object instance, string json)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				JSONSerializer jSONSerializer = JSONSerializer.getInstance();
				object result = ((JSONSerializer)(jSONSerializer)).Internal_Deserialize((Type)(instance.GetType()), (string)(json), (instance));
				((JSONSerializer)(jSONSerializer)).returnPool();
				return result;
			}
			}
			TraceRt.E0((518713820));
			goto IL_0029;
		}

		private unsafe object Internal_Deserialize(Type type, string json, object instance)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00be;
			IL_00be:
			num = 1;
			goto IL_0008;
			IL_0008:
			fsData value = default;
			fsData fsData2 = default;
			object obj = default;
			ConcurrentDictionary<string, fsData> concurrentDictionary = default;
			while (true)
			{
				ConcurrentDictionary<string, fsData> concurrentDictionary2;
				object obj2;
				fsData fsData3;
				switch (num)
				{
				case 1:
					((fsSerializer)(serializer)).PurgeTemporaryData();
					value = null;
					num = ((!Threader.applicationIsPlaying) ? 2 : 6);
					continue;
				case 6:
					if (!dataCache.TryGetValue(json, out value))
					{
						num = 4;
						continue;
					}
					goto IL_00c9;
				case 4:
					concurrentDictionary2 = dataCache;
					obj2 = json;
					fsData3 = (value = fsJsonParser.Parse((string)(json)));
					if (TraceRt.On)
					{
						fsData2 = fsData3;
						obj = obj2;
						concurrentDictionary = concurrentDictionary2;
						num = 0;
						continue;
					}
					goto IL_012f;
				case 2:
					value = fsJsonParser.Parse((string)(json));
					goto IL_00c9;
				case 0:
					concurrentDictionary2 = concurrentDictionary;
					obj2 = obj;
					fsData3 = fsData2;
					TraceRt.WS((373732675));
					goto IL_012f;
				case 7:
					concurrentDictionary[(string)obj] = fsData2;
					goto IL_00c9;
				case 5:
					{
						fsResult fsResult2 = ((fsSerializer)(serializer)).TryDeserialize((fsData)(value), (Type)(type), ref *(object*)((UIntPtr)(&instance)), (Type)(null));
						fsResult fsResult3 = ((fsResult*)((nint)(&fsResult2)))->AssertSuccess();
						((fsResult*)((nint)(&fsResult3)))->HasWarnings;
						return instance;
					}
					IL_00c9:
					num = 5;
					continue;
					IL_012f:
					fsData2 = fsData3;
					obj = obj2;
					concurrentDictionary = concurrentDictionary2;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1087249297), (-472398905))));
			goto IL_00be;
		}

		private void _internal_SerializeAndExecuteNoCycles(Type type, object instance, Action<object, fsData> call)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((fsSerializer)(serializer)).IgnoreSerializeCycleReferences = (((byte)(1))) != 0;
				((fsSerializer)(serializer)).onAfterObjectSerialized += (Action<object, fsData>)(call);
				try
				{
					switch (0)
					{
					}
					((JSONSerializer)(this)).SerializeNonStatic((Type)(type), (instance), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				finally
				{
					switch (0)
					{
					default:
						((fsSerializer)(serializer)).IgnoreSerializeCycleReferences = (((byte)(0))) != 0;
						((fsSerializer)(serializer)).onAfterObjectSerialized -= (Action<object, fsData>)(call);
						break;
					}
				}
			}
			TraceRt.E0((161433096));
			goto IL_0029;
		}

		public static void SerializeAndExecuteNoCycles(Type type, object instance, Action<object, fsData> call)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				JSONSerializer jSONSerializer = JSONSerializer.getInstance();
				((JSONSerializer)(jSONSerializer))._internal_SerializeAndExecuteNoCycles((Type)(type), (instance), (Action<object, fsData>)(call));
				((JSONSerializer)(jSONSerializer)).returnPool();
				return;
			}
			}
			TraceRt.E0((ExprUtility.Multiply((1276720895), (430611339))));
			goto IL_0049;
		}

		public static void SerializeAndExecuteNoCycles(Type type, object instance, Action<object> beforeCall, Action<object, fsData> afterCall)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				JSONSerializer jSONSerializer = JSONSerializer.getInstance();
				((JSONSerializer)(jSONSerializer))._internal_SerializeAndExecuteNoCycles((Type)(type), (instance), (Action<object>)(beforeCall), (Action<object, fsData>)(afterCall));
				((JSONSerializer)(jSONSerializer)).returnPool();
				return;
			}
			}
			TraceRt.E0((421313677));
			goto IL_0029;
		}

		private void _internal_SerializeAndExecuteNoCycles(Type type, object instance, Action<object> beforeCall, Action<object, fsData> afterCall)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((fsSerializer)(serializer)).IgnoreSerializeCycleReferences = (((byte)(1))) != 0;
				((fsSerializer)(serializer)).onBeforeObjectSerialized += (Action<object>)(beforeCall);
				((fsSerializer)(serializer)).onAfterObjectSerialized += (Action<object, fsData>)(afterCall);
				try
				{
					switch (0)
					{
					}
					JSONSerializer.Serialize((Type)(type), (instance), (((byte)(0))) != 0, (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				finally
				{
					switch (0)
					{
					default:
						((fsSerializer)(serializer)).IgnoreSerializeCycleReferences = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						((fsSerializer)(serializer)).onBeforeObjectSerialized -= (Action<object>)(beforeCall);
						((fsSerializer)(serializer)).onAfterObjectSerialized -= (Action<object, fsData>)(afterCall);
						break;
					}
				}
			}
			TraceRt.E0((119944842));
			goto IL_002f;
		}

		public static T Clone<T>(T original)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((133321180));
			}
			JSONSerializer jSONSerializer = JSONSerializer.getInstance();
			T result = (T)((JSONSerializer)(jSONSerializer)).EditorClone((original));
			((JSONSerializer)(jSONSerializer)).returnPool();
			return result;
		}

		public unsafe static object CloneIgnoringTypes(Type type, object instance, Func<Type, bool> ignoreType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_004c;
			IL_004c:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				JSONSerializer jSONSerializer = JSONSerializer.getInstance();
				try
				{
					switch (0)
					{
					default:
					{
						using SerializationContext.SerializationFrame serializationFrame = SerializationContext.BeginFrame((((byte)(1))) != 0);
						num = 0;
						SerializationContext.SerializationFrame serializationFrame2 = default;
						int num2 = default;
						SerializationContext.SerializationFrame serializationFrame4 = default;
						int num4 = default;
						fsData fsData2 = default;
						while (true)
						{
							SerializationContext.SerializationFrame serializationFrame5;
							int num5;
							SerializationContext.SerializationFrame serializationFrame3;
							int num3;
							switch (num)
							{
							case 1:
								serializationFrame5 = serializationFrame2;
								num5 = TraceRt.WI((num2), (0x72D904DC ^ 2132834815));
								goto IL_0169;
							case 4:
								serializationFrame4.noInterSerialize = (byte)num4 != 0;
								serializationFrame5 = serializationFrame;
								num5 = ExprUtility.Xor((-2097817526), (-2097817525));
								if (TraceRt.On)
								{
									num2 = num5;
									serializationFrame2 = serializationFrame5;
									num = 1;
									break;
								}
								goto IL_0169;
							case 2:
								serializationFrame3 = serializationFrame4;
								num3 = TraceRt.WI((num4), (563945915 ^ 0x2BDB7F83));
								goto IL_0149;
							default:
								serializationFrame3 = serializationFrame;
								num3 = 1;
								if (TraceRt.On)
								{
									num4 = num3;
									serializationFrame4 = serializationFrame3;
									num = 2;
									break;
								}
								goto IL_0149;
							case 3:
								{
									serializationFrame2.SkipGraphValidate = (byte)num2 != 0;
									((fsSerializer)(jSONSerializer.serializer)).PurgeTemporaryData();
									fsResult fsResult2 = ((fsSerializer)(jSONSerializer.serializer)).TrySerialize((Type)(type), (instance), out *(fsData*)((UIntPtr)(&fsData2)), (Type)(null));
									((fsResult*)((nint)(&fsResult2)))->AssertSuccess();
									((fsSerializer)(jSONSerializer.serializer)).PurgeTemporaryData();
									((fsSerializer)(jSONSerializer.serializer)).IgnoreTypeOnDeserialize = (Func<Type, bool>)(ignoreType);
									object result = null;
									fsResult2 = ((fsSerializer)(jSONSerializer.serializer)).TryDeserialize((fsData)(fsData2), (Type)(type), ref *(object*)((UIntPtr)(&result)), (Type)(null));
									((fsResult*)((nint)(&fsResult2)))->AssertSuccess();
									return result;
								}
								IL_0149:
								num4 = num3;
								serializationFrame4 = serializationFrame3;
								num = 4;
								break;
								IL_0169:
								num2 = num5;
								serializationFrame2 = serializationFrame5;
								num = 3;
								break;
							}
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((fsSerializer)(jSONSerializer.serializer)).IgnoreTypeOnDeserialize = (Func<Type, bool>)(null);
						((JSONSerializer)(jSONSerializer)).returnPool();
						break;
					}
				}
			}
			}
			TraceRt.E0((ExprUtility.Multiply((1171228129), (-1211624498))));
			goto IL_004c;
		}

		public object EditorClone(object original)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				Type type = original.GetType();
				string text = JSONSerializer.Serialize((Type)(type), (original), (((byte)(1))) != 0, (((byte)(0))) != 0, (((byte)(0))) != 0);
				return JSONSerializer.Deserialize((Type)(type), (string)(text));
			}
			}
			TraceRt.E0((123046357));
			goto IL_0021;
		}

		public object Clone(object original)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				Type type = original.GetType();
				string text = JSONSerializer.Serialize((Type)(type), (original), (((byte)(0))) != 0, (((byte)(1))) != 0, (((byte)(0))) != 0);
				return JSONSerializer.Deserialize((Type)(type), (string)(text));
			}
			}
			TraceRt.E0((490059584));
			goto IL_0029;
		}

		public void CopySerialized(object source, object target)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				string text = JSONSerializer.Serialize((Type)(source.GetType()), (source), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0, (((byte)(0))) != 0);
				JSONSerializer.TryDeserializeOverwrite((target), (string)(text));
				return;
			}
			}
			TraceRt.E0((167667463));
			goto IL_0020;
		}

		public static void ShowData(string json, string fileName = "")
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0082;
			IL_0082:
			num = 1;
			goto IL_0008;
			IL_0008:
			object obj4 = default;
			string contents = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				string text2;
				switch (num)
				{
				case 4:
					obj3 = obj4;
					text2 = Guid.NewGuid().ToString();
					goto IL_00a5;
				case 1:
				{
					contents = JSONSerializer.PrettifyJson((string)(json));
					string tempPath = Path.GetTempPath();
					if (!string.IsNullOrEmpty(fileName))
					{
						obj4 = tempPath;
						num = 2;
					}
					else
					{
						obj4 = tempPath;
						num = 4;
					}
					continue;
				}
				case 2:
					obj3 = obj4;
					text2 = fileName;
					goto IL_00a5;
				case 3:
					{
						string text = ZString.Concat((string)(obj), (string)(obj2), (string)(".json"));
						File.WriteAllText(text, contents);
						Process.Start((string)(text));
						return;
					}
					IL_00a5:
					obj2 = text2;
					obj = obj3;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((379978573));
			goto IL_0082;
		}

		public static string PrettifyJson(string json)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return fsJsonPrinter.PrettyJson((fsData)(fsJsonParser.Parse((string)(json))));
			}
			TraceRt.E0((448584858));
			goto IL_0021;
		}
	}
}
