using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

public sealed class LJKDKJLMENA<T> : ICollection<T>, IEnumerable<T>, IEnumerable, ICollection
{
	[StructLayout(LayoutKind.Auto)]
	public struct FNNIBMPKKIH : IEnumerator<T>, IEnumerator, IDisposable
	{
		private LinkedList<T>.Enumerator IHIPJNNIDMM;

		public T CPBCCELOMJJ => IHIPJNNIDMM.Current;

		object IEnumerator.Current => IHIPJNNIDMM.Current;

		internal FNNIBMPKKIH(LinkedList<T> NCBGDDJGMPI)
		{
			if (NCBGDDJGMPI == null)
			{
				throw new Exception("Linked list is invalid.");
			}
			IHIPJNNIDMM = NCBGDDJGMPI.GetEnumerator();
		}

		public void Dispose()
		{
			IHIPJNNIDMM.Dispose();
		}

		public bool MoveNext()
		{
			return IHIPJNNIDMM.MoveNext();
		}

		void IEnumerator.Reset()
		{
			((IEnumerator)IHIPJNNIDMM).Reset();
		}
	}

	private readonly LinkedList<T> BOPOPPGGNDM;

	private readonly Queue<LinkedListNode<T>> CGAEJBMLFMI;

	public int PLOJGEPEHHL => BOPOPPGGNDM.Count;

	public int DMKFKEAHACG => CGAEJBMLFMI.Count;

	public LinkedListNode<T> AMIMBJODCHH => BOPOPPGGNDM.First;

	public LinkedListNode<T> PLMDONKADHH => BOPOPPGGNDM.Last;

	public bool EDGDNELDKML => ((ICollection<T>)BOPOPPGGNDM).IsReadOnly;

	public object HDGOOGKEFAH => ((ICollection)BOPOPPGGNDM).SyncRoot;

	public bool IHPLCHPDIGF => ((ICollection)BOPOPPGGNDM).IsSynchronized;

	public LinkedListNode<T> GBEKFBAHKJH(LinkedListNode<T> NMHIDLMLBHE, T IMBDBDFDNLH)
	{
		LinkedListNode<T> linkedListNode = DNBCIHGHPEL(IMBDBDFDNLH);
		BOPOPPGGNDM.AddAfter(NMHIDLMLBHE, linkedListNode);
		return linkedListNode;
	}

	private void NKPJGCLDJPC(LinkedListNode<T> NMHIDLMLBHE)
	{
		NMHIDLMLBHE.Value = default;
		CGAEJBMLFMI.Enqueue(NMHIDLMLBHE);
	}

	private LinkedListNode<T> DNBCIHGHPEL(T IMBDBDFDNLH)
	{
		LinkedListNode<T> linkedListNode = null;
		if (CGAEJBMLFMI.Count > 0)
		{
			linkedListNode = CGAEJBMLFMI.Dequeue();
			linkedListNode.Value = IMBDBDFDNLH;
		}
		else
		{
			linkedListNode = new LinkedListNode<T>(IMBDBDFDNLH);
		}
		return linkedListNode;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF0*/;
	}

	public void CopyTo(Array GNCIPBELLEF, int JFDBEBMJNEE)
	{
		((ICollection)BOPOPPGGNDM).CopyTo(GNCIPBELLEF, JFDBEBMJNEE);
	}

	public void FKPMEJDGPIH(LinkedListNode<T> NMHIDLMLBHE)
	{
		BOPOPPGGNDM.AddLast(NMHIDLMLBHE);
	}

	public void Clear()
	{
		for (LinkedListNode<T> linkedListNode = BOPOPPGGNDM.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			NKPJGCLDJPC(linkedListNode);
		}
		BOPOPPGGNDM.Clear();
	}

	public void CopyTo(T[] GNCIPBELLEF, int JFDBEBMJNEE)
	{
		BOPOPPGGNDM.CopyTo(GNCIPBELLEF, JFDBEBMJNEE);
	}

	void ICollection<T>.Add(T IMBDBDFDNLH)
	{
		FKPMEJDGPIH(IMBDBDFDNLH);
	}

	public LinkedListNode<T> HCKPJJHBOCF(T IMBDBDFDNLH)
	{
		LinkedListNode<T> linkedListNode = DNBCIHGHPEL(IMBDBDFDNLH);
		BOPOPPGGNDM.AddFirst(linkedListNode);
		return linkedListNode;
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF0*/;
	}

	public void EGPBIHMKMNJ()
	{
		LinkedListNode<T> first = BOPOPPGGNDM.First;
		if (first == null)
		{
			throw new Exception("First is invalid.");
		}
		BOPOPPGGNDM.RemoveFirst();
		NKPJGCLDJPC(first);
	}

	public void BPHECINOEEH(LinkedListNode<T> NMHIDLMLBHE)
	{
		BOPOPPGGNDM.Remove(NMHIDLMLBHE);
		NKPJGCLDJPC(NMHIDLMLBHE);
	}

	public void AAKHLKGHFNL()
	{
		LinkedListNode<T> last = BOPOPPGGNDM.Last;
		if (last == null)
		{
			throw new Exception("Last is invalid.");
		}
		BOPOPPGGNDM.RemoveLast();
		NKPJGCLDJPC(last);
	}

	public bool Contains(T IMBDBDFDNLH)
	{
		return BOPOPPGGNDM.Contains(IMBDBDFDNLH);
	}

	public LinkedListNode<T> FKPMEJDGPIH(T IMBDBDFDNLH)
	{
		LinkedListNode<T> linkedListNode = DNBCIHGHPEL(IMBDBDFDNLH);
		BOPOPPGGNDM.AddLast(linkedListNode);
		return linkedListNode;
	}

	public LinkedListNode<T> DLABEGDDOPL(T IMBDBDFDNLH)
	{
		return BOPOPPGGNDM.FindLast(IMBDBDFDNLH);
	}

	public bool Remove(T IMBDBDFDNLH)
	{
		LinkedListNode<T> linkedListNode = BOPOPPGGNDM.Find(IMBDBDFDNLH);
		if (linkedListNode != null)
		{
			BOPOPPGGNDM.Remove(linkedListNode);
			NKPJGCLDJPC(linkedListNode);
			return true;
		}
		return false;
	}

	public void KHIBJJHPDAI()
	{
		CGAEJBMLFMI.Clear();
	}

	public LJKDKJLMENA()
	{
		BOPOPPGGNDM = new LinkedList<T>();
		CGAEJBMLFMI = new Queue<LinkedListNode<T>>();
	}

	public void GBEKFBAHKJH(LinkedListNode<T> NMHIDLMLBHE, LinkedListNode<T> GCJOMJMGKKF)
	{
		BOPOPPGGNDM.AddAfter(NMHIDLMLBHE, GCJOMJMGKKF);
	}

	public LinkedListNode<T> JICBBPKPFFC(T IMBDBDFDNLH)
	{
		return BOPOPPGGNDM.Find(IMBDBDFDNLH);
	}

	public void EEKPHCDBJPG(LinkedListNode<T> NMHIDLMLBHE, LinkedListNode<T> GCJOMJMGKKF)
	{
		BOPOPPGGNDM.AddBefore(NMHIDLMLBHE, GCJOMJMGKKF);
	}

	public LinkedListNode<T> EEKPHCDBJPG(LinkedListNode<T> NMHIDLMLBHE, T IMBDBDFDNLH)
	{
		LinkedListNode<T> linkedListNode = DNBCIHGHPEL(IMBDBDFDNLH);
		BOPOPPGGNDM.AddBefore(NMHIDLMLBHE, linkedListNode);
		return linkedListNode;
	}

	public FNNIBMPKKIH GGGLCIHLBOA()
	{
		return new FNNIBMPKKIH(BOPOPPGGNDM);
	}

	public void HCKPJJHBOCF(LinkedListNode<T> NMHIDLMLBHE)
	{
		BOPOPPGGNDM.AddFirst(NMHIDLMLBHE);
	}
}
