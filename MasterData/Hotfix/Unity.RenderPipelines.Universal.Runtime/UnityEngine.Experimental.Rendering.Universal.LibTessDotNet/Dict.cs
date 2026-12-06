namespace UnityEngine.Experimental.Rendering.Universal.LibTessDotNet;

internal class Dict<TValue> where TValue : class
{
	public class Node
	{
		internal TValue _key;

		internal Node _prev;

		internal Node _next;

		public TValue Key => _key;

		public Node Prev => _prev;

		public Node Next => _next;

		public Node()
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ < 7)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public delegate bool LessOrEqual(TValue lhs, TValue rhs);

	private LessOrEqual _leq;

	private Node _head;

	public Dict(LessOrEqual leq)
	{
		_leq = leq;
		_head = new Node
		{
			_key = null
		};
		_head._prev = _head;
		_head._next = _head;
	}

	public Node Insert(TValue key)
	{
		return InsertBefore(_head, key);
	}

	public Node InsertBefore(Node node, TValue key)
	{
		do
		{
			node = node._prev;
		}
		while (node._key != null && !_leq(node._key, key));
		Node node2 = new Node
		{
			_key = key
		};
		node2._next = node._next;
		node._next._prev = node2;
		node2._prev = node;
		node._next = node2;
		return node2;
	}

	public Node Find(TValue key)
	{
		Node node = _head;
		do
		{
			node = node._next;
		}
		while (node._key != null && !_leq(key, node._key));
		return node;
	}

	public Node Min()
	{
		return _head._next;
	}

	public void Remove(Node node)
	{
		node._next._prev = node._prev;
		node._prev._next = node._next;
	}
}
