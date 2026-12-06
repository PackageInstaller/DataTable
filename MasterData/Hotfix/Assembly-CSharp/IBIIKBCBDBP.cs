using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Auto)]
public struct IBIIKBCBDBP<T> : IEnumerable<T>, IEnumerable
{
	[StructLayout(LayoutKind.Auto)]
	public struct GHPKHINNDGD : IEnumerator<T>, IEnumerator, IDisposable
	{
		private readonly global::IBIIKBCBDBP<T> CKCJKPBAHMH;

		private LinkedListNode<T> NNBDKLODACN;

		private T IBFNNGDJOBD;

		public T CPBCCELOMJJ => IBFNNGDJOBD;

		object IEnumerator.Current => IBFNNGDJOBD;

		internal GHPKHINNDGD(global::IBIIKBCBDBP<T> FMDDONDECMJ)
		{
			if (!FMDDONDECMJ.AFFJPPPMDLD)
			{
				throw new Exception("Range is invalid.");
			}
			CKCJKPBAHMH = FMDDONDECMJ;
			NNBDKLODACN = CKCJKPBAHMH.GHEOMPOLEJP;
			IBFNNGDJOBD = default;
		}

		public void Dispose()
		{
		}

		public bool MoveNext()
		{
			if (NNBDKLODACN == null || NNBDKLODACN == CKCJKPBAHMH.KOCEOPGPCDE)
			{
				return false;
			}
			IBFNNGDJOBD = NNBDKLODACN.Value;
			NNBDKLODACN = NNBDKLODACN.Next;
			return true;
		}

		void IEnumerator.Reset()
		{
			NNBDKLODACN = CKCJKPBAHMH.GHEOMPOLEJP;
			IBFNNGDJOBD = default;
		}
	}

	private readonly LinkedListNode<T> GHEOMPOLEJP;

	private readonly LinkedListNode<T> KOCEOPGPCDE;

	public bool AFFJPPPMDLD
	{
		get
		{
			if (GHEOMPOLEJP != null && KOCEOPGPCDE != null)
			{
				return GHEOMPOLEJP != KOCEOPGPCDE;
			}
			return false;
		}
	}

	public LinkedListNode<T> AMIMBJODCHH => GHEOMPOLEJP;

	public LinkedListNode<T> DIMDHAFHFKC => KOCEOPGPCDE;

	public int PLOJGEPEHHL
	{
		get
		{
			if (!AFFJPPPMDLD)
			{
				return 0;
			}
			int num = 0;
			LinkedListNode<T> linkedListNode = GHEOMPOLEJP;
			while (linkedListNode != null && linkedListNode != KOCEOPGPCDE)
			{
				num++;
				linkedListNode = linkedListNode.Next;
			}
			return num;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEB*/;
	}

	public GHPKHINNDGD GGGLCIHLBOA()
	{
		return new GHPKHINNDGD(this);
	}

	public IBIIKBCBDBP(LinkedListNode<T> LAPECPONGPF, LinkedListNode<T> DPJKPJIPPED)
	{
		if (LAPECPONGPF == null || DPJKPJIPPED == null || LAPECPONGPF == DPJKPJIPPED)
		{
			throw new Exception("Range is invalid.");
		}
		GHEOMPOLEJP = LAPECPONGPF;
		KOCEOPGPCDE = DPJKPJIPPED;
	}

	public bool IFJABGMAMOB(T IMBDBDFDNLH)
	{
		LinkedListNode<T> linkedListNode = GHEOMPOLEJP;
		while (linkedListNode != null && linkedListNode != KOCEOPGPCDE)
		{
			if (linkedListNode.Value.Equals(IMBDBDFDNLH))
			{
				return true;
			}
			linkedListNode = linkedListNode.Next;
		}
		return false;
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEB*/;
	}
}
