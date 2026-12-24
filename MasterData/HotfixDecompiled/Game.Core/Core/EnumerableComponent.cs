namespace Core
{
	public class EnumerableComponent<TSource, TResult> : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IEnumerator, IDisposable where TSource : class where TResult : class
	{
		public delegate bool CheckHandler(TResult item);

		public delegate TResult ConvertHandler(TSource item);

		private IEnumerator<TSource> _sourceListEnumerator;

		private CheckHandler _func;

		private ConvertHandler _ConvertFunc;

		private static ConvertHandler defaultConvertFunc = defaultConvert;

		public TResult Current => _ConvertFunc(_sourceListEnumerator.Current);

		object IEnumerator.Current => Current;

		private static TResult defaultConvert(TSource source)
		{
			return source as TResult;
		}

		public static EnumerableComponent<TSource, TResult> Create(IEnumerable<TSource> sourceList, CheckHandler checkFunc, ConvertHandler convertFunc = null)
		{
			EnumerableComponent<TSource, TResult> obj = Singleton<Pools>.Instance.Fetch(typeof(EnumerableComponent<TSource, TResult>)) as EnumerableComponent<TSource, TResult>;
			obj._sourceListEnumerator = sourceList.GetEnumerator();
			obj._func = checkFunc;
			obj._ConvertFunc = ((convertFunc != null) ? convertFunc : defaultConvertFunc);
			return obj;
		}

		public void Dispose()
		{
			Reset();
			Singleton<Pools>.Instance.Recycle(this);
		}

		public IEnumerator<TResult> GetEnumerator()
		{
			return this;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public bool MoveNext()
		{
			while (_sourceListEnumerator.MoveNext())
			{
				TResult item = _ConvertFunc(_sourceListEnumerator.Current);
				if (_func(item))
				{
					return true;
				}
			}
			return false;
		}

		public void Reset()
		{
			_sourceListEnumerator.Reset();
		}
	}
}
