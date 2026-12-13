using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ObjectPool<T> where T : PooledObject, new()
{
	private readonly Queue<T> _0024yx;

	public ObjectPool(int _1)
	{
		_0024yx = new Queue<T>(_1);
	}

	public T _0024Rdb()
	{
		if (_0024yx.Count > 0)
		{
			return _0024yx.Dequeue();
		}
		return new T();
	}

	public void _0024sdb(T _1)
	{
		_1._0024RMC();
		_0024yx.Enqueue(_1);
	}
}
