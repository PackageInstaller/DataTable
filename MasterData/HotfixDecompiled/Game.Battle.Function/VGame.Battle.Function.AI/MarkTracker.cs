namespace VGame.Battle.Function.AI
{
	public class MarkTracker<T>
	{
		public Dictionary<T, Unit> Map = new Dictionary<T, Unit>();

		public void Taken(T item, Unit who)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Xor((186047646), (254825099))));
			}
			Dictionary<T, Unit> map = Map;
			if (TraceRt.On)
			{
				TraceRt.WS((494625706));
			}
			map[item] = who;
		}

		public bool IsTaken(T site)
		{
			return Map.ContainsKey(site);
		}

		public bool IsTakenByOther(T site, Unit me)
		{
			if (Map.TryGetValue(site, out var value))
			{
				return ((value == me) ? 1 : 0) == 0;
			}
			return (byte)(0) != 0;
		}

		public bool Release(T site)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((272113546));
			}
			Dictionary<T, Unit> map = Map;
			if (TraceRt.On)
			{
				TraceRt.WS((308076700));
			}
			return map.Remove(site);
		}

		public bool ReleaseHolder(Unit holder)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((288698807));
			}
			List<T> v;
			using (ListPool<T>.Get(out v))
			{
				foreach (var (item, unit2) in Map)
				{
					if (unit2 == holder)
					{
						List<T> list = v;
						if (TraceRt.On)
						{
							TraceRt.WS((452629280));
						}
						list.Add(item);
					}
				}
				foreach (T item2 in v)
				{
					Dictionary<T, Unit> map = Map;
					if (TraceRt.On)
					{
						TraceRt.WS((457286738));
					}
					map.Remove(item2);
				}
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
		}
	}
}
