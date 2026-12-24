namespace VGame.Battle.Model.UniScript.CanvasCore.Serialization.FullSerializer
{
	public static class GraphFactory
	{
		public static T TryGetCacheData<T>(string path)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((17477583));
			}
			return default;
		}

		public static T CreateGraph<T>(string path)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((303222974));
			}
			T val = TryGetCacheData<T>(path);
			if (val != null)
			{
				return val;
			}
			return SerializeHelper.Deserialize<T>(path, (byte)(1) != 0);
		}

		public unsafe static T CreateGraphDeferred<T>(string path, List<Graph> pendingGraphs)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((346382992));
			}
			T val = TryGetCacheData<T>(path);
			if (val != null)
			{
				return val;
			}
			List<object> list = default;
			using (ListPool<object>.Get(out list))
			{
				T result = SerializeHelper.DeserializeDeferred<T>(path, list, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
				foreach (object item2 in list)
				{
					Graph item = (Graph)item2;
					if (TraceRt.On)
					{
						TraceRt.WS((492822484));
					}
					pendingGraphs.Add(item);
				}
				return result;
			}
		}
	}
}
