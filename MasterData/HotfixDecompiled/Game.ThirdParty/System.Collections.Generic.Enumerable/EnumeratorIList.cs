namespace System.Collections.Generic.Enumerable
{
	internal struct EnumeratorIList<T>(IList<T> list) : IEnumerator<T>, IEnumerator, IDisposable
	{
		private readonly IList<T> _list = list;

		private int _index = -1;

		public T Current => _list[_index];

		object? IEnumerator.Current => Current;

		public bool MoveNext()
		{
			_index++;
			return _index < (_list?.Count ?? 0);
		}

		public void Dispose()
		{
		}

		public void Reset()
		{
			_index = -1;
		}
	}
}
