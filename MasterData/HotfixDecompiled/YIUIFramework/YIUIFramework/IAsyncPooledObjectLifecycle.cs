namespace YIUIFramework
{
	public interface IAsyncPooledObjectLifecycle<T> where T : class
	{
		ValueTask<T> CreateAsync();

		void OnAcquire(T instance);

		bool OnRelease(T instance);

		void Destroy(T instance);
	}
}
