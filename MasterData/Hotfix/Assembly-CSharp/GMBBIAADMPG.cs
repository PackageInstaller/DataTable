using System.Collections.Generic;

public class GMBBIAADMPG<T> where T : class
{
	public delegate bool CGPIIJJMLKN(T AANCOLACKNB, object LCHDHKPOFMB);

	private LinkedList<T> KLAPBPDELBA = new LinkedList<T>();

	private Dictionary<T, LinkedListNode<T>> KMFDOCEBILB = new Dictionary<T, LinkedListNode<T>>();

	public CGPIIJJMLKN HPJDGJNBLML;

	public LinkedList<T> DNOBFGNPIDL => KLAPBPDELBA;

	public int PLOJGEPEHHL => KLAPBPDELBA.Count;

	public void DKFGGMGIDHM(T JDHGKBKLNCB)
	{
		if (JDHGKBKLNCB != null)
		{
			if (KMFDOCEBILB.TryGetValue(JDHGKBKLNCB, out var value))
			{
				KLAPBPDELBA.Remove(value);
				KLAPBPDELBA.AddLast(value);
			}
			else
			{
				KMFDOCEBILB.Add(JDHGKBKLNCB, KLAPBPDELBA.AddLast(JDHGKBKLNCB));
			}
		}
	}

	public void BPHECINOEEH(T JDHGKBKLNCB)
	{
		if (JDHGKBKLNCB != null && KMFDOCEBILB.TryGetValue(JDHGKBKLNCB, out var value))
		{
			KLAPBPDELBA.Remove(value);
			KMFDOCEBILB.Remove(JDHGKBKLNCB);
		}
	}

	public T OEAKDHDOBMI()
	{
		if (KLAPBPDELBA.Count == 0)
		{
			return null;
		}
		T value = KLAPBPDELBA.Last.Value;
		KLAPBPDELBA.RemoveLast();
		KMFDOCEBILB.Remove(value);
		return value;
	}

	public bool IFJABGMAMOB(T IEELGIJIDAL)
	{
		return KMFDOCEBILB.ContainsKey(IEELGIJIDAL);
	}

	public T ABAGPCLKKKO()
	{
		if (KLAPBPDELBA.Count == 0)
		{
			return null;
		}
		return KLAPBPDELBA.Last.Value;
	}

	public T KPIMCCLFJDD(object LCHDHKPOFMB)
	{
		if (KLAPBPDELBA.Count == 0)
		{
			return null;
		}
		LinkedListNode<T> linkedListNode = KLAPBPDELBA.Last;
		while (!HPJDGJNBLML(linkedListNode.Value, LCHDHKPOFMB))
		{
			linkedListNode = linkedListNode.Previous;
			if (linkedListNode == null)
			{
				return null;
			}
		}
		return linkedListNode.Value;
	}

	public void NPPKKCPLLEN(T JDHGKBKLNCB)
	{
		if (JDHGKBKLNCB != null)
		{
			if (KMFDOCEBILB.TryGetValue(JDHGKBKLNCB, out var value))
			{
				KLAPBPDELBA.Remove(value);
				KLAPBPDELBA.AddFirst(value);
			}
			else
			{
				KMFDOCEBILB.Add(JDHGKBKLNCB, KLAPBPDELBA.AddFirst(JDHGKBKLNCB));
			}
		}
	}
}
