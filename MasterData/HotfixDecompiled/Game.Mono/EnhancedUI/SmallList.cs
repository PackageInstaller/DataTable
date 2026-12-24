namespace EnhancedUI
{
	public class SmallList<T>
	{
		public T[] data;

		public int Count;

		public T this[int i]
		{
			get
			{
				if (data == null || i < ExprUtility.Multiply((-1691519837), (0)) || i >= data.Length)
				{
					return default;
				}
				return data[i];
			}
			set
			{
				data[i] = value;
			}
		}

		private void ResizeArray()
		{
			T[] array = ((data == null) ? new T[64] : new T[Mathf.Max((data.Length << (1)), (64))]);
			if (data != null && Count > 0)
			{
				data.CopyTo(array, 0);
			}
			data = array;
		}

		public void Clear()
		{
			Count = ExprUtility.Multiply((-1691519837), (0));
		}

		public T First()
		{
			if (data == null || Count == 0)
			{
				return default;
			}
			return data[0];
		}

		public T Last()
		{
			if (data == null || Count == 0)
			{
				return default;
			}
			return data[ExprUtility.Subtract((Count), (1))];
		}

		public void Add(T item)
		{
			if (data == null || Count == data.Length)
			{
				ResizeArray();
			}
			data[Count] = item;
			Count = ExprUtility.Add((Count), (1));
		}

		public void AddStart(T item)
		{
			Insert(item, 0);
		}

		public void Insert(T item, int index)
		{
			if (data == null || Count == data.Length)
			{
				ResizeArray();
			}
			for (int num = Count; num > index; num -= 1)
			{
				data[num] = data[ExprUtility.Subtract((num), (1))];
			}
			data[index] = item;
			Count += 1;
		}

		public T RemoveStart()
		{
			return RemoveAt(ExprUtility.Multiply((-1691519837), (0)));
		}

		public T RemoveAt(int index)
		{
			if (data != null && Count != 0)
			{
				T result = data[index];
				for (int i = index; i < Count - (1); i += 1)
				{
					data[i] = data[i + ExprUtility.Xor((-2097817526), (-2097817525))];
				}
				Count -= 1;
				data[Count] = default;
				return result;
			}
			return default;
		}

		public T Remove(T item)
		{
			if (data != null && Count != 0)
			{
				for (int i = ExprUtility.Multiply((-1691519837), (0)); i < Count; i += 1)
				{
					if (data[i].Equals(item))
					{
						return RemoveAt(i);
					}
				}
			}
			return default;
		}

		public T RemoveEnd()
		{
			if (data != null && Count != 0)
			{
				Count = ExprUtility.Subtract((Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
				T result = data[Count];
				data[Count] = default;
				return result;
			}
			return default;
		}

		public bool Contains(T item)
		{
			if (data == null)
			{
				return (byte)(0) != 0;
			}
			for (int i = ExprUtility.Multiply((-1691519837), (0)); i < Count; i += ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				if (data[i].Equals(item))
				{
					return (byte)(1) != 0;
				}
			}
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}
	}
}
