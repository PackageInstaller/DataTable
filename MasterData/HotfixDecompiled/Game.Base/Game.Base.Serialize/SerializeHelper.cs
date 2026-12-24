namespace Game.Base.Serialize
{
	public class SerializeHelper
	{
		public static bool UseBinary = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public static bool UseRelease = (byte)(1) != 0;

		private static SerializationContext.SerializationFrame BeginDeserializeFrame(bool isOffline)
		{
			int num = 1;
			SerializationContext.SerializationFrame serializationFrame = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = SerializationContext.Current != null;
					serializationFrame = SerializationContext.BeginFrame(((isOffline ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						goto IL_004f;
					}
					break;
				}
				case 0:
					serializationFrame.SkipGraphValidate = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					break;
				}
				break;
				IL_004f:
				num = 0;
			}
			return serializationFrame;
		}

		public static T DeserializeFromJson<T>(string path)
		{
			object obj = SerializeHelper.DeserializeFromJson((Type)(typeof(T)), (string)(path));
			if (obj is T)
			{
				return (T)obj;
			}
			return default;
		}

		public static object DeserializeFromJson(Type type, string path)
		{
			try
			{
				switch (0)
				{
				default:
					using (SerializeHelper.BeginDeserializeFrame((((byte)(1))) != 0))
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								return null;
							default:
								num = (File.Exists(path) ? 1 : 0);
								break;
							case 1:
							{
								string text = File.ReadAllText(path, Encoding.UTF8);
								object result = JSONSerializer.Deserialize((Type)(type), (string)(text));
								SerializationContext.Current.IsOffline = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								return result;
							}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
					Log.Error((Exception)(ex));
					Log.Error((string)(ZString.Format((string)("反序列化失败: {0}"), (string)(path))));
					return null;
				}
			}
		}

		public static T Deserialize<T>(string path, bool release = true)
		{
			try
			{
				using (SerializeHelper.BeginDeserializeFrame((((byte)(0))) != 0))
				{
					if (UseBinary)
					{
						byte[] array = null;
						try
						{
							array = SerializeDelegates.Load<byte[]>((string)(path));
						}
						catch (Exception ex)
						{
							Log.Warning((string)(ZString.Format((string)("资源加载异常，已跳过: {0}, 原因: {1}"), (string)(path), (string)(ex.Message))));
							return default;
						}
						if (array == null)
						{
							Log.Warning((string)(ZString.Format((string)("资源未加载，可能尚未准备好: {0}"), (string)(path))));
							return default;
						}
						return MemoryPackSerializeHelper.DeserializeFromBytes<T>(array, release);
					}
					string text = null;
					try
					{
						text = SerializeDelegates.Load<string>((string)(path));
					}
					catch (Exception ex2)
					{
						Log.Warning((string)(ZString.Format((string)("资源加载异常，已跳过: {0}, 原因: {1}"), (string)(path), (string)(ex2.Message))));
						return default;
					}
					if (text == null)
					{
						Log.Warning((string)(ZString.Format((string)("资源未加载，可能尚未准备好: {0}"), (string)(path))));
						return default;
					}
					return JSONSerializer.Deserialize<T>(text);
				}
			}
			catch (Exception ex3)
			{
				Log.Error((Exception)(ex3));
				Log.Error((string)(ZString.Format((string)("反序列化失败: {0}"), (string)(path))));
				return default;
			}
		}

		public static T DeserializeDeferred<T>(string path, List<object> pendingGraphs, bool release = true)
		{
			try
			{
				using SerializationContext.SerializationFrame serializationFrame = SerializationContext.BeginFrame((((byte)(0))) != 0);
				serializationFrame.DeferGraphPostDeserialize = (byte)(1) != 0;
				if (UseBinary)
				{
					byte[] array;
					try
					{
						array = SerializeDelegates.Load<byte[]>((string)(path));
					}
					catch (Exception ex)
					{
						Log.Warning((string)(ZString.Format((string)("资源加载异常，已跳过: {0}, 原因: {1}"), (string)(path), (string)(ex.Message))));
						return default;
					}
					if (array == null)
					{
						Log.Warning((string)(ZString.Format((string)("资源未加载，可能尚未准备好: {0}"), (string)(path))));
						return default;
					}
					T result = MemoryPackSerializeHelper.DeserializeFromBytes<T>(array, release);
					pendingGraphs.AddRange(serializationFrame.DeferredGraphs);
					return result;
				}
				string text;
				try
				{
					text = SerializeDelegates.Load<string>((string)(path));
				}
				catch (Exception ex2)
				{
					Log.Warning((string)(ZString.Format((string)("资源加载异常，已跳过: {0}, 原因: {1}"), (string)(path), (string)(ex2.Message))));
					return default;
				}
				if (text == null)
				{
					Log.Warning((string)(ZString.Format((string)("资源未加载，可能尚未准备好: {0}"), (string)(path))));
					return default;
				}
				T result2 = JSONSerializer.Deserialize<T>(text);
				pendingGraphs.AddRange(serializationFrame.DeferredGraphs);
				return result2;
			}
			catch (Exception ex3)
			{
				Log.Error((Exception)(ex3));
				Log.Error((string)(ZString.Format((string)("反序列化失败: {0}"), (string)(path))));
				return default;
			}
		}
	}
}
