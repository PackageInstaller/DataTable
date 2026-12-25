using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class FreshGameObjectCache<T> where T : CacheGameObject, new()
{
	private LinkedList<T> _0024CX;

	private Dictionary<string, LinkedListNode<T>> _0024dX = new Dictionary<string, LinkedListNode<T>>();

	private int _0024DX;

	public FreshGameObjectCache(int p1)
	{
		_0024CX = new LinkedList<T>();
		_0024DX = p1;
	}

	public void _0024SCb(T p1)
	{
		lock (_0024CX)
		{
			if (_0024dX.TryGetValue(p1._0024yHd(), out var value))
			{
				value.Value = p1;
				return;
			}
			if (_0024CX.Count >= _0024DX)
			{
				LinkedListNode<T> first = _0024CX.First;
				_0024CX.RemoveFirst();
				_0024dX.Remove(first.Value._0024yHd());
			}
			LinkedListNode<T> linkedListNode = new LinkedListNode<T>(p1);
			_0024CX.AddLast(linkedListNode);
			_0024dX.Add(p1._0024yHd(), linkedListNode);
		}
	}

	public T _0024tCb(string p1)
	{
		lock (_0024CX)
		{
			if (_0024dX.TryGetValue(p1, out var value))
			{
				_0024CX.Remove(value);
				_0024CX.AddLast(value);
				return value.Value;
			}
			return default;
		}
	}
}
