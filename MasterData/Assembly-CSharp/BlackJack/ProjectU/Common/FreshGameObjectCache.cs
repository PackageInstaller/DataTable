using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class FreshGameObjectCache<T> where T : CacheGameObject, new()
{
	private LinkedList<T> _0024mx;

	private Dictionary<string, LinkedListNode<T>> _0024Mx = new Dictionary<string, LinkedListNode<T>>();

	private int _0024nx;

	public FreshGameObjectCache(int _1)
	{
		_0024mx = new LinkedList<T>();
		_0024nx = _1;
	}

	public void _0024Ncb(T _1)
	{
		lock (_0024mx)
		{
			if (_0024Mx.TryGetValue(_1._0024wGd(), out var value))
			{
				value.Value = _1;
				return;
			}
			if (_0024mx.Count >= _0024nx)
			{
				LinkedListNode<T> first = _0024mx.First;
				_0024mx.RemoveFirst();
				_0024Mx.Remove(first.Value._0024wGd());
			}
			LinkedListNode<T> linkedListNode = new LinkedListNode<T>(_1);
			_0024mx.AddLast(linkedListNode);
			_0024Mx.Add(_1._0024wGd(), linkedListNode);
		}
	}

	public T _0024ocb(string _1)
	{
		lock (_0024mx)
		{
			if (_0024Mx.TryGetValue(_1, out var value))
			{
				_0024mx.Remove(value);
				_0024mx.AddLast(value);
				return value.Value;
			}
			return default;
		}
	}
}
