using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ObjectPool<T> where T : PooledObject, new()
{
	private readonly Queue<T> _0024bX;

	public ObjectPool(int _1)
	{
		_0024bX = new Queue<T>(_1);
	}

	public T _0024tdb()
	{
		if (_0024bX.Count > 0)
		{
			return _0024bX.Dequeue();
		}
		return new T();
	}

	public void _0024Tdb(T _1)
	{
		_1._0024orC();
		_0024bX.Enqueue(_1);
	}
}
