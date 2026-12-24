namespace Game.Base.UniScript.CanvasCore
{
	public class WeakReferenceTable<TKey, TValue> where TKey : class where TValue : IDisposable
	{
		private List<WeakReference<TKey>> keys;

		private List<TValue> values;

		public int Count => keys.Count;

		public WeakReferenceTable()
		{
			keys = new List<WeakReference<TKey>>();
			values = new List<TValue>();
		}

		public void Clear()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((181435244));
			}
			List<WeakReference<TKey>> list = keys;
			if (TraceRt.On)
			{
				TraceRt.WS((414962698));
			}
			list.Clear();
			List<TValue> list2 = values;
			if (TraceRt.On)
			{
				TraceRt.WS((87094907));
			}
			list2.Clear();
		}

		public void Add(TKey key, TValue value)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Multiply((-345351237), (-1895835352))));
			}
			CheckCount();
			List<WeakReference<TKey>> list = keys;
			int index = 0;
			WeakReference<TKey> item = new WeakReference<TKey>(key);
			if (TraceRt.On)
			{
				TraceRt.WS((ExprUtility.Add((1297827791), (-797307011))));
			}
			list.Insert(index, item);
			List<TValue> list2 = values;
			int index2 = 0;
			if (TraceRt.On)
			{
				TraceRt.WS((508181551));
			}
			list2.Insert(index2, value);
		}

		public void Remove(TKey key)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((207533924));
			}
			CheckCount();
			int num = keys.Count;
			while (true)
			{
				int num2 = num;
				num = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				if (num2 <= 0)
				{
					break;
				}
				if (keys[num].TryGetTarget(out var target) && target == key)
				{
					List<WeakReference<TKey>> list = keys;
					int index = num;
					if (TraceRt.On)
					{
						TraceRt.WS((66889607));
					}
					list.RemoveAt(index);
					values[num].Dispose();
					List<TValue> list2 = values;
					int index2 = num;
					if (TraceRt.On)
					{
						TraceRt.WS((478235093));
					}
					list2.RemoveAt(index2);
				}
			}
		}

		public bool TryGetValueWithRefCheck(TKey key, out TValue value)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((138211170));
			}
			CheckCount();
			int num = keys.Count;
			while (true)
			{
				int num2 = num;
				num = num2 - ExprUtility.Xor((-2097817526), (-2097817525));
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					break;
				}
				if (!keys[num].TryGetTarget(out var target))
				{
					List<WeakReference<TKey>> list = keys;
					int index = num;
					if (TraceRt.On)
					{
						TraceRt.WS((ExprUtility.Multiply((1845774459), (-152162200))));
					}
					list.RemoveAt(index);
					values[num].Dispose();
					List<TValue> list2 = values;
					int index2 = num;
					if (TraceRt.On)
					{
						TraceRt.WS((151656826));
					}
					list2.RemoveAt(index2);
				}
				if (target == key)
				{
					value = values[num];
					return (byte)(1) != 0;
				}
			}
			value = default;
			return (byte)(0) != 0;
		}

		public void RemoveMissingReferences()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Add((-1175088244), (1614768615))));
			}
			CheckCount();
			int num = keys.Count;
			while (true)
			{
				int num2 = num;
				num = num2 - (1);
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					break;
				}
				if (!keys[num].TryGetTarget(out var _))
				{
					List<WeakReference<TKey>> list = keys;
					int index = num;
					if (TraceRt.On)
					{
						TraceRt.WS((428899598));
					}
					list.RemoveAt(index);
					values[num].Dispose();
					List<TValue> list2 = values;
					int index2 = num;
					if (TraceRt.On)
					{
						TraceRt.WS((404713740));
					}
					list2.RemoveAt(index2);
				}
			}
		}

		private void CheckCount()
		{
			if (keys.Count != values.Count)
			{
				throw new Exception("Mismatched indeces");
			}
		}
	}
}
