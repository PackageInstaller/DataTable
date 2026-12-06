using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;

[DefaultMember("Item")]
public sealed class GKAJPPMJAOM<TKey, TValue> : IEnumerable<KeyValuePair<TKey, global::IBIIKBCBDBP<TValue>>>, IEnumerable
{
	[StructLayout(LayoutKind.Auto)]
	public struct FKHHBIIMLLB : IEnumerator<KeyValuePair<TKey, global::IBIIKBCBDBP<TValue>>>, IEnumerator, IDisposable
	{
		private Dictionary<TKey, global::IBIIKBCBDBP<TValue>>.Enumerator IHIPJNNIDMM;

		public KeyValuePair<TKey, global::IBIIKBCBDBP<TValue>> CPBCCELOMJJ => IHIPJNNIDMM.Current;

		object IEnumerator.Current => IHIPJNNIDMM.Current;

		internal FKHHBIIMLLB(Dictionary<TKey, global::IBIIKBCBDBP<TValue>> CFFDCACHDKM)
		{
			if (CFFDCACHDKM == null)
			{
				throw new Exception("Dictionary is invalid.");
			}
			IHIPJNNIDMM = CFFDCACHDKM.GetEnumerator();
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

	private readonly global::LJKDKJLMENA<TValue> BOPOPPGGNDM;

	private readonly Dictionary<TKey, global::IBIIKBCBDBP<TValue>> MBLLHOPKHCD;

	public int PLOJGEPEHHL => MBLLHOPKHCD.Count;

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public global::IBIIKBCBDBP<TValue> JOKJKBCBJAG(TKey JJHIEGJDPCP)
	{
		global::IBIIKBCBDBP<TValue> value = default;
		MBLLHOPKHCD.TryGetValue(JJHIEGJDPCP, out value);
		return value;
	}

	public bool KDHBOCEPDEK(TKey JJHIEGJDPCP)
	{
		global::IBIIKBCBDBP<TValue> value = default;
		if (MBLLHOPKHCD.TryGetValue(JJHIEGJDPCP, out value))
		{
			MBLLHOPKHCD.Remove(JJHIEGJDPCP);
			LinkedListNode<TValue> linkedListNode = value.AMIMBJODCHH;
			while (linkedListNode != null)
			{
				LinkedListNode<TValue> obj = ((linkedListNode != value.DIMDHAFHFKC) ? linkedListNode.Next : null);
				BOPOPPGGNDM.BPHECINOEEH(linkedListNode);
				linkedListNode = obj;
			}
			return true;
		}
		return false;
	}

	public FKHHBIIMLLB GGGLCIHLBOA()
	{
		return new FKHHBIIMLLB(MBLLHOPKHCD);
	}

	public bool PJLPKNLMIEL(TKey JJHIEGJDPCP, out global::IBIIKBCBDBP<TValue> FMDDONDECMJ)
	{
		return MBLLHOPKHCD.TryGetValue(JJHIEGJDPCP, out FMDDONDECMJ);
	}

	IEnumerator<KeyValuePair<TKey, global::IBIIKBCBDBP<TValue>>> IEnumerable<KeyValuePair<TKey, global::IBIIKBCBDBP<TValue>>>.GetEnumerator()
	{
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarg 133 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (uint)/*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: stloc 3 (out-of-bounds)*/;
		}
		if ((int)/*Error near IL_000b: Stack underflow*/ < 7)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public void LDLOOKIHCMO(TKey JJHIEGJDPCP, TValue IMBDBDFDNLH)
	{
		global::IBIIKBCBDBP<TValue> value = default;
		if (MBLLHOPKHCD.TryGetValue(JJHIEGJDPCP, out value))
		{
			BOPOPPGGNDM.EEKPHCDBJPG(value.DIMDHAFHFKC, IMBDBDFDNLH);
			return;
		}
		LinkedListNode<TValue> lAPECPONGPF = BOPOPPGGNDM.FKPMEJDGPIH(IMBDBDFDNLH);
		LinkedListNode<TValue> dPJKPJIPPED = BOPOPPGGNDM.FKPMEJDGPIH(default(TValue));
		MBLLHOPKHCD.Add(JJHIEGJDPCP, new global::IBIIKBCBDBP<TValue>(lAPECPONGPF, dPJKPJIPPED));
	}

	public bool BPHECINOEEH(TKey JJHIEGJDPCP, TValue IMBDBDFDNLH)
	{
		global::IBIIKBCBDBP<TValue> value = default;
		if (MBLLHOPKHCD.TryGetValue(JJHIEGJDPCP, out value))
		{
			LinkedListNode<TValue> linkedListNode = value.AMIMBJODCHH;
			while (linkedListNode != null && linkedListNode != value.DIMDHAFHFKC)
			{
				if (linkedListNode.Value.Equals(IMBDBDFDNLH))
				{
					if (linkedListNode == value.AMIMBJODCHH)
					{
						LinkedListNode<TValue> next = linkedListNode.Next;
						if (next == value.DIMDHAFHFKC)
						{
							BOPOPPGGNDM.BPHECINOEEH(next);
							MBLLHOPKHCD.Remove(JJHIEGJDPCP);
						}
						else
						{
							MBLLHOPKHCD.set_Item(JJHIEGJDPCP, new global::IBIIKBCBDBP<TValue>(next, value.DIMDHAFHFKC));
						}
					}
					BOPOPPGGNDM.BPHECINOEEH(linkedListNode);
					return true;
				}
				linkedListNode = linkedListNode.Next;
			}
		}
		return false;
	}

	public GKAJPPMJAOM()
	{
		BOPOPPGGNDM = new global::LJKDKJLMENA<TValue>();
		MBLLHOPKHCD = new Dictionary<TKey, global::IBIIKBCBDBP<TValue>>();
	}

	public bool IFJABGMAMOB(TKey JJHIEGJDPCP)
	{
		return MBLLHOPKHCD.ContainsKey(JJHIEGJDPCP);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarg 133 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (uint)/*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: stloc 3 (out-of-bounds)*/;
		}
		if ((int)/*Error near IL_000b: Stack underflow*/ < 7)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public bool IFJABGMAMOB(TKey JJHIEGJDPCP, TValue IMBDBDFDNLH)
	{
		global::IBIIKBCBDBP<TValue> value = default;
		if (MBLLHOPKHCD.TryGetValue(JJHIEGJDPCP, out value))
		{
			return value.IFJABGMAMOB(IMBDBDFDNLH);
		}
		return false;
	}

	public void NIJCKENBIHJ()
	{
		MBLLHOPKHCD.Clear();
		BOPOPPGGNDM.Clear();
	}
}
