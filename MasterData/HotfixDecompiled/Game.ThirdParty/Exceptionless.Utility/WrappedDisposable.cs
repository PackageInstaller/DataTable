namespace Exceptionless.Utility
{
	public class WrappedDisposable<T> : IDisposable
	{
		private readonly Action _disposeAction;

		public T Value { get; private set; }

		public WrappedDisposable(T inner, Action disposeAction = null)
		{
			Value = inner;
			_disposeAction = disposeAction;
		}

		void IDisposable.Dispose()
		{
			if (Value is IDisposable disposable)
			{
				disposable.Dispose();
			}
			if (_disposeAction != null)
			{
				_disposeAction();
			}
		}
	}
}
