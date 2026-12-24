namespace Game.Base.UniScript.CanvasCore
{
	public class WeakReferenceList<T> where T : class
	{
		private List<WeakReference<T>> list;

		public int Count => list.Count;

		public T this[int i]
		{
			get
			{
				list[i].TryGetTarget(out var target);
				return target;
			}
			set
			{
				list[i].SetTarget(value);
			}
		}

		public WeakReferenceList()
		{
			list = new List<WeakReference<T>>();
		}

		public WeakReferenceList(int capacity)
		{
			list = new List<WeakReference<T>>(capacity);
		}

		public void Add(T item)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((139398713));
			}
			List<WeakReference<T>> list = this.list;
			WeakReference<T> item2 = new WeakReference<T>(item);
			if (TraceRt.On)
			{
				TraceRt.WS((466067759));
			}
			list.Add(item2);
		}

		public void Remove(T item)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((268722990));
			}
			int num = this.list.Count;
			while (true)
			{
				int num2 = num;
				num = ExprUtility.Subtract((num2), (1));
				if (num2 <= 0)
				{
					break;
				}
				WeakReference<T> weakReference = this.list[num];
				if (weakReference.TryGetTarget(out var target) && target == item)
				{
					List<WeakReference<T>> list = this.list;
					if (TraceRt.On)
					{
						TraceRt.WS((477394977));
					}
					list.Remove(weakReference);
				}
			}
		}

		public bool Contains(T item, out int index)
		{
			for (int i = 0; i < list.Count; i += 1)
			{
				if (list[i].TryGetTarget(out var target) && target == item)
				{
					index = i;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
			index = -1;
			return (byte)(0) != 0;
		}

		public void Clear()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((516828463));
			}
			List<WeakReference<T>> list = this.list;
			if (TraceRt.On)
			{
				TraceRt.WS((34008385));
			}
			list.Clear();
		}

		public List<T> ToReferenceList()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((0x76FD9D4E ^ 1642462251));
			}
			List<T> list = new List<T>();
			for (int i = 0; i < this.list.Count; i += 1)
			{
				if (this.list[i].TryGetTarget(out var target))
				{
					T item = target;
					if (TraceRt.On)
					{
						TraceRt.WS((ExprUtility.Xor((-867614643), (-931881001))));
					}
					list.Add(item);
				}
			}
			return list;
		}

		public static implicit operator WeakReferenceList<T>(List<T> value)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((120753277));
			}
			WeakReferenceList<T> weakReferenceList = new WeakReferenceList<T>(value.Count);
			for (int i = 0; i < value.Count; i += 1)
			{
				weakReferenceList.Add(value[i]);
			}
			return weakReferenceList;
		}
	}
}
