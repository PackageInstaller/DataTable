using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ObjectPool<T> where T : PooledObject, new()
{
	private readonly Queue<T> _0024RX;

	public ObjectPool(int p1)
	{
		_0024RX = new Queue<T>(p1);
	}

	public T _0024YDb()
	{
		if (_0024RX.Count > 0)
		{
			return _0024RX.Dequeue();
		}
		return new T();
	}

	public void _0024zDb(T p1)
	{
		p1._0024MsC();
		_0024RX.Enqueue(p1);
	}
}
