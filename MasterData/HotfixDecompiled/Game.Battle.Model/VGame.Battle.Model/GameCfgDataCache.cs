namespace VGame.Battle.Model
{
	public class GameCfgDataCache : Singleton<GameCfgDataCache>
	{
		public ConcurrentDictionary<string, object> ResourceMappingDataDict { get; } = new ConcurrentDictionary<string, object>();

		public T GetOrDeserialize<T>(string path)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((175529361));
			}
			if (((GameCfgDataCache)(this)).ResourceMappingDataDict.TryGetValue(path, out var value))
			{
				return (T)value;
			}
			T val = SerializeHelper.Deserialize<T>(path, (byte)(1) != 0);
			if (val != null)
			{
				ConcurrentDictionary<string, object> concurrentDictionary = ((GameCfgDataCache)(this)).ResourceMappingDataDict;
				object value2 = val;
				if (TraceRt.On)
				{
					TraceRt.WS((0x7DCA3016 ^ 2071206363));
				}
				concurrentDictionary[path] = value2;
			}
			return val;
		}

		public object DeserializeData<T>(string path)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((93352146));
			}
			return GetOrDeserialize<T>(path);
		}

		public void Remove(string path)
		{
			((GameCfgDataCache)(this)).ResourceMappingDataDict.TryRemove(path, out var _);
		}

		public void Clear()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			ConcurrentDictionary<string, object> concurrentDictionary = default;
			while (true)
			{
				ConcurrentDictionary<string, object> concurrentDictionary2;
				switch (num)
				{
				case 0:
					concurrentDictionary2 = concurrentDictionary;
					TraceRt.WS((462231207));
					goto IL_0080;
				case 3:
					concurrentDictionary2 = ((GameCfgDataCache)(this)).ResourceMappingDataDict;
					if (TraceRt.On)
					{
						concurrentDictionary = concurrentDictionary2;
						num = 0;
						continue;
					}
					goto IL_0080;
				case 1:
					{
						concurrentDictionary.Clear();
						return;
					}
					IL_0080:
					concurrentDictionary = concurrentDictionary2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((421119509));
			goto IL_0020;
		}

		[LogTrackIgnore]
		public static T Load<T>(string path)
		{
			if (Singleton<GameCfgDataCache>.Instance != null)
			{
				return Singleton<GameCfgDataCache>.Instance.GetOrDeserialize<T>(path);
			}
			return GraphFactory.CreateGraph<T>(path);
		}

		[LogTrackIgnore]
		public static T Load<T>(string path, ref bool loaded) where T : class
		{
			T val = Load<T>(path);
			loaded = ((Singleton<GameCfgDataCache>.Instance == null) ? ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0) : (val != null));
			return val;
		}
	}
}
