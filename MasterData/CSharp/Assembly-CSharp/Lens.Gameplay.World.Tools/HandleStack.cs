using System;
using System.Collections.Generic;

namespace Lens.Gameplay.World.Tools;

[Serializable]
public class HandleStack<T> : LinkedList<T>
{
	private const int _size = 10;

	public T Peek()
	{
		return Last.Value;
	}

	public T Pop()
	{
		LinkedListNode<T> last = Last;
		if (last != null)
		{
			RemoveLast();
			return last.Value;
		}
		return default;
	}

	public void Push(T value)
	{
		LinkedListNode<T> node = new LinkedListNode<T>(value);
		AddLast(node);
		if (Count > 10)
		{
			RemoveFirst();
		}
	}
}
