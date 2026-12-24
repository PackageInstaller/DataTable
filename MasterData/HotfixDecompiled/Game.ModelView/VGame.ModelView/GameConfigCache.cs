namespace VGame.ModelView
{
	public static class GameConfigCache
	{
		public static object DeserializeAnimBlend(string path)
		{
			switch (SerializeHelper.UseBinary ? 1 : 0)
			{
			default:
			{
				TraceRt.ViewEnter((ExprUtility.Xor((-1463498415), (-1146691441))));
				BlendConfigList result = GameCfgDataCache.Load<BlendConfigList>((string)(path));
				TraceRt.ViewExit();
				return result;
			}
			case 0:
				return GameConfigCache.LoadBlendJson<BlendConfigList>((string)(path));
			}
		}

		public static T LoadAnimBlend<T>(string path)
		{
			if (SerializeHelper.UseBinary)
			{
				TraceRt.ViewEnter((369598789));
				T result = GameCfgDataCache.Load<T>(path);
				TraceRt.ViewExit();
				return result;
			}
			return LoadBlendJson<T>(path);
		}

		private static T LoadBlendJson<T>(string path)
		{
			GameCfgDataCache gameCfgDataCache = ET.Singleton<GameCfgDataCache>.Instance;
			if (gameCfgDataCache != null)
			{
				if (((GameCfgDataCache)(gameCfgDataCache)).ResourceMappingDataDict.TryGetValue(path, out var value))
				{
					return (T)value;
				}
				string text = AssetCache.GetCachedAssetAutoLoad<string>((string)(path));
				if (text == null)
				{
					Log.Error((string)(ZString.Format((string)("资源未加载: {0}"), (string)(path))));
					return default;
				}
				T val = JsonUtility.FromJson<T>(text);
				if (val != null)
				{
					((GameCfgDataCache)(gameCfgDataCache)).ResourceMappingDataDict[path] = val;
				}
				return val;
			}
			path = GameCfgPath.Key((string)(GameCfgPath.AddExtension((string)(path), (string)(".json"))));
			string text2 = CfgManager.LoadJsonStr((string)(path));
			if (!string.IsNullOrEmpty(text2))
			{
				return JsonUtility.FromJson<T>(text2);
			}
			return default;
		}
	}
}
