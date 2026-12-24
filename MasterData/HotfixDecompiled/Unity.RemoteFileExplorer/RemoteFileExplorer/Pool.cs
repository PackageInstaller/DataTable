namespace RemoteFileExplorer
{
	public class Pool<T> where T : new()
	{
		private Stack<T> m_Stack = new Stack<T>();

		public int CountAll { get; private set; }

		public int CountActive => CountAll - m_Stack.Count;

		public int CountInactive => m_Stack.Count;

		public virtual T Get()
		{
			lock (m_Stack)
			{
				T result;
				if (m_Stack.Count == 0)
				{
					result = new T();
					CountAll++;
				}
				else
				{
					result = m_Stack.Pop();
				}
				return result;
			}
		}

		public virtual void Release(T element)
		{
			lock (m_Stack)
			{
				if (m_Stack.Count <= 0 || (object)m_Stack.Peek() != (object)element)
				{
					m_Stack.Push(element);
				}
			}
		}
	}
}
