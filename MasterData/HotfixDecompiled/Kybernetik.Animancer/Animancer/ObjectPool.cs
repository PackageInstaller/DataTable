namespace Animancer
{
	public class ObjectPool<T> where T : class
	{
		public readonly struct Disposable(ObjectPool<T> pool, out T item) : IDisposable
		{
			public readonly ObjectPool<T> Pool = pool;

			public readonly T Item = (item = pool.Acquire());

			public void Dispose()
			{
				Pool.Release(Item);
			}
		}

		public const string NotResetError = " It must be reset to its default values before being released to the pool and not modified after that.";

		private readonly List<T> Items = new List<T>();

		public static ObjectPool<T> DefaultInstance => Static<ObjectPool<T>>.Instance;

		public int Count
		{
			get
			{
				return Items.Count;
			}
			set
			{
				int num = Items.Count;
				if (num < value)
				{
					if (Items.Capacity < value)
					{
						Items.Capacity = Mathf.NextPowerOfTwo(value);
					}
					do
					{
						Items.Add(New());
						num++;
					}
					while (num < value);
				}
				else if (num > value)
				{
					Items.RemoveRange(value, num - value);
				}
			}
		}

		public int Capacity
		{
			get
			{
				return Items.Capacity;
			}
			set
			{
				if (Items.Count > value)
				{
					Items.RemoveRange(value, Items.Count - value);
				}
				Items.Capacity = value;
			}
		}

		public void IncreaseCountTo(int count)
		{
			if (Count < count)
			{
				Count = count;
			}
		}

		public void IncreaseCapacityTo(int capacity)
		{
			if (Capacity < capacity)
			{
				Capacity = capacity;
			}
		}

		protected virtual T New()
		{
			return Activator.CreateInstance<T>();
		}

		public virtual T Acquire()
		{
			int count = Items.Count;
			if (count == 0)
			{
				return New();
			}
			count--;
			T result = Items[count];
			Items.RemoveAt(count);
			return result;
		}

		public virtual void Release(T item)
		{
			Items.Add(item);
		}

		public void Release(ref T item)
		{
			Release(item);
			item = null;
		}

		public override string ToString()
		{
			return "ObjectPool<" + typeof(T).FullName + ">" + string.Format("({0} = {1}", "Count", Items.Count) + string.Format(", {0} = {1}", "Capacity", Items.Capacity) + ")";
		}

		public Disposable Acquire(out T item)
		{
			return new Disposable(this, out item);
		}
	}
}
