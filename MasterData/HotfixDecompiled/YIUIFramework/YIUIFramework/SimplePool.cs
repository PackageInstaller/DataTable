namespace YIUIFramework
{
	public class SimplePool<T> : ObjCache<T> where T : new()
	{
		public SimplePool(int capacity = 0)
			: base((Func<T>)null, capacity)
		{
			m_createCallback = Create;
		}

		private T Create()
		{
			return new T();
		}
	}
}
