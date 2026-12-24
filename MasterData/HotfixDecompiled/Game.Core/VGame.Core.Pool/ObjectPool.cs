namespace VGame.Core.Pool
{
	public class ObjectPool<T> : IDisposable, IObjectPool<T>, IObjectPool where T : class
	{
		public static ObjectPool<T> Shared = new ObjectPool<T>(null, null);

		private readonly Func<T> m_CreateFunc;

		private readonly Action<T> m_ActionOnGet;

		private readonly Action<T> m_ActionOnRelease;

		private readonly Action<T> m_ActionOnDestroy;

		private readonly Stack<T> m_Stack = new Stack<T>();

		public int CountAll { get; private set; }

		public int CountActive => CountAll - CountInactive;

		public int CountInactive
		{
			get
			{
				lock (m_Stack)
				{
					return m_Stack.Count;
				}
			}
		}

		public ObjectPool(Action<T> actionOnGet, Action<T> actionOnRelease)
		{
			m_CreateFunc = () => (T)Activator.CreateInstance(typeof(T));
			m_ActionOnGet = actionOnGet;
			m_ActionOnRelease = actionOnRelease;
			m_ActionOnDestroy = null;
		}

		public ObjectPool(Func<T> actionCreate, Action<T> actionOnGet, Action<T> actionOnRelease, Action<T> actionOnDestroy = null)
		{
			m_CreateFunc = actionCreate;
			m_ActionOnGet = actionOnGet;
			m_ActionOnRelease = actionOnRelease;
			m_ActionOnDestroy = actionOnDestroy;
		}

		public T Get()
		{
			T val;
			lock (m_Stack)
			{
				if (m_Stack.Count == 0)
				{
					val = m_CreateFunc();
					CountAll++;
				}
				else
				{
					val = m_Stack.Pop();
				}
			}
			m_ActionOnGet?.Invoke(val);
			return val;
		}

		public PooledObject<T> Get(out T v)
		{
			return new PooledObject<T>(v = Get(), this);
		}

		public void Release(T element)
		{
			lock (m_Stack)
			{
				if (m_Stack.Count > 0 && m_Stack.Peek() == element)
				{
					Log.Error("Internal error. Trying to destroy object that is already released to pool.");
				}
				m_ActionOnRelease?.Invoke(element);
				m_Stack.Push(element);
			}
		}

		public void Clear()
		{
			CountAll = 0;
			lock (m_Stack)
			{
				if (m_ActionOnDestroy != null)
				{
					foreach (T item in m_Stack)
					{
						m_ActionOnDestroy(item);
					}
				}
				m_Stack.Clear();
			}
		}

		public string GetDebugInfo()
		{
			string text = "ListPool:" + typeof(T)?.ToString() + "\n";
			text = text + "Count All: " + CountAll + ", Count Active: " + CountActive + ", Count Inactive: " + CountInactive;
			int num = -1;
			lock (m_Stack)
			{
				foreach (T item in m_Stack)
				{
					if (item is List<string>)
					{
						int capacity = (item as List<string>).Capacity;
						num = ((num > capacity) ? num : capacity);
					}
				}
			}
			if (num != -1)
			{
				text = text + ", Max Capacity: " + num;
			}
			return text;
		}

		public void Dispose()
		{
			Clear();
		}

		object IObjectPool.Fetch()
		{
			return Get();
		}

		void IObjectPool.Recycle(object obj)
		{
			Release((T)obj);
		}
	}
}
