namespace ET
{
	public abstract class IndexTag<T, TKey>
	{
		public abstract TKey GetKey(T item);
	}
}
