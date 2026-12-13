using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class FreshGameObjectCache<T> where T : CacheGameObject, new()
{
	private LinkedList<T> _0024jx;

	private Dictionary<string, LinkedListNode<T>> _0024Jx = new Dictionary<string, LinkedListNode<T>>();

	private int _0024kx;

	public FreshGameObjectCache(int _1)
	{
		_0024jx = new LinkedList<T>();
		_0024kx = _1;
	}

	public void _0024mcb(T _1)
	{
		lock (_0024jx)
		{
			if (_0024Jx.TryGetValue(_1._0024ucd(), out var value))
			{
				value.Value = _1;
				return;
			}
			if (_0024jx.Count >= _0024kx)
			{
				LinkedListNode<T> first = _0024jx.First;
				_0024jx.RemoveFirst();
				_0024Jx.Remove(first.Value._0024ucd());
			}
			LinkedListNode<T> linkedListNode = new LinkedListNode<T>(_1);
			_0024jx.AddLast(linkedListNode);
			_0024Jx.Add(_1._0024ucd(), linkedListNode);
		}
	}

	public T _0024Mcb(string _1)
	{
		lock (_0024jx)
		{
			if (_0024Jx.TryGetValue(_1, out var value))
			{
				_0024jx.Remove(value);
				_0024jx.AddLast(value);
				return value.Value;
			}
			return default;
		}
	}
}
