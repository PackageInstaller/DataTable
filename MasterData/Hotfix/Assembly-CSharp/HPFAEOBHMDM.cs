using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal sealed class HPFAEOBHMDM<T> : IEnumerable<KeyValuePair<JOECGLAHBAP, T>>, IEnumerable
{
	private sealed class LJMHKLEMNEP
	{
		public readonly ulong[] HFLPIJFNKEB = new ulong[4];

		public readonly ulong[] LOILLEENKPO = new ulong[4];

		public Dictionary<int, T> MHJJIJFELHB;

		public int CCFNJIAIHMB;

		public int NGELDDNCPKI;
	}

	public const int KBGFJFPOOBP = 192;

	private Dictionary<JOECGLAHBAP, LJMHKLEMNEP> BAFNECLGNJO = new Dictionary<JOECGLAHBAP, LJMHKLEMNEP>();

	private int BDECEKHFCPK;

	[CompilerGenerated]
	private int FNDDKMCFKFH__BackingField;

	public int PLOJGEPEHHL
	{
		[CompilerGenerated]
		get
		{
			return FNDDKMCFKFH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FNDDKMCFKFH__BackingField = value;
		}
	}

	public long INKPDMNODOG
	{
		get
		{
			long num = (long)BDECEKHFCPK * 64L;
			foreach (LJMHKLEMNEP value in BAFNECLGNJO.Values)
			{
				num += 448 + (long)value.NGELDDNCPKI * 192L;
			}
			return num;
		}
	}

	public IEnumerable<JOECGLAHBAP> FIEDCPEEAPO
	{
		get
		{
			using IEnumerator<KeyValuePair<JOECGLAHBAP, T>> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				yield return enumerator.Current.Key;
			}
		}
	}

	public void NIJCKENBIHJ()
	{
		BAFNECLGNJO = new Dictionary<JOECGLAHBAP, LJMHKLEMNEP>();
		PLOJGEPEHHL = (BDECEKHFCPK = 0);
	}

	public bool PJLPKNLMIEL(JOECGLAHBAP JJHIEGJDPCP, out T IMBDBDFDNLH)
	{
		IMBDBDFDNLH = default;
		if (!BAFNECLGNJO.TryGetValue(LCEHPLFPCIF(JJHIEGJDPCP, out var AMKCLACEABL), out var value))
		{
			return false;
		}
		ulong num = (ulong)(1L << AMKCLACEABL);
		int num2 = AMKCLACEABL >> 6;
		if ((value.HFLPIJFNKEB[num2] & num) == 0L)
		{
			return false;
		}
		if ((value.LOILLEENKPO[num2] & num) != 0L)
		{
			IMBDBDFDNLH = value.MHJJIJFELHB.get_Item(AMKCLACEABL);
		}
		return true;
	}

	private static int IHEMPOJJHIA(ulong IMBDBDFDNLH)
	{
		int num = 0;
		if ((IMBDBDFDNLH & 0xFFFFFFFFu) == 0L)
		{
			num += 32;
			IMBDBDFDNLH >>= 32;
		}
		if ((IMBDBDFDNLH & 0xFFFF) == 0L)
		{
			num += 16;
			IMBDBDFDNLH >>= 16;
		}
		if ((IMBDBDFDNLH & 0xFF) == 0L)
		{
			num += 8;
			IMBDBDFDNLH >>= 8;
		}
		if ((IMBDBDFDNLH & 0xF) == 0L)
		{
			num += 4;
			IMBDBDFDNLH >>= 4;
		}
		if ((IMBDBDFDNLH & 3) == 0L)
		{
			num += 2;
			IMBDBDFDNLH >>= 2;
		}
		if ((IMBDBDFDNLH & 1) == 0L)
		{
			num++;
		}
		return num;
	}

	public IEnumerator<KeyValuePair<JOECGLAHBAP, T>> GetEnumerator()
	{
		foreach (KeyValuePair<JOECGLAHBAP, LJMHKLEMNEP> pair in BAFNECLGNJO)
		{
			for (int word = 0; word < 4; word++)
			{
				ulong remaining = pair.Value.HFLPIJFNKEB[word];
				while (remaining != 0L)
				{
					int num = IHEMPOJJHIA(remaining);
					int num2 = word * 64 + num;
					ulong num3 = (ulong)(1L << num);
					remaining &= remaining - 1;
					JOECGLAHBAP key = pair.Key;
					key.MKDADJAHLFC = key.MKDADJAHLFC * 16 + num2 % 16;
					key.CMDHCAPOEDJ = key.CMDHCAPOEDJ * 16 + num2 / 16;
					T value = (((pair.Value.LOILLEENKPO[word] & num3) == 0L) ? default(T) : pair.Value.MHJJIJFELHB.get_Item(num2));
					yield return new KeyValuePair<JOECGLAHBAP, T>(key, value);
				}
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public long LPKBNGGFJKN(JOECGLAHBAP JJHIEGJDPCP, bool LOILLEENKPO)
	{
		if (!BAFNECLGNJO.TryGetValue(LCEHPLFPCIF(JJHIEGJDPCP, out var AMKCLACEABL), out var value))
		{
			return 512 + (LOILLEENKPO ? 192 : 0);
		}
		return (LOILLEENKPO && (value.MHJJIJFELHB == null || !value.MHJJIJFELHB.ContainsKey(AMKCLACEABL))) ? 192 : 0;
	}

	public void FEFCMDCNIAL(JOECGLAHBAP JJHIEGJDPCP, T IMBDBDFDNLH, bool LOILLEENKPO)
	{
		JOECGLAHBAP key = LCEHPLFPCIF(JJHIEGJDPCP, out var AMKCLACEABL);
		if (!BAFNECLGNJO.TryGetValue(key, out var value))
		{
			value = new LJMHKLEMNEP();
			BAFNECLGNJO.Add(key, value);
			BDECEKHFCPK = Math.Max(BDECEKHFCPK, BAFNECLGNJO.Count);
		}
		int num = AMKCLACEABL >> 6;
		ulong num2 = (ulong)(1L << AMKCLACEABL);
		if ((value.HFLPIJFNKEB[num] & num2) == 0L)
		{
			value.HFLPIJFNKEB[num] |= num2;
			value.CCFNJIAIHMB++;
			PLOJGEPEHHL++;
		}
		if (LOILLEENKPO)
		{
			if (value.MHJJIJFELHB == null)
			{
				value.MHJJIJFELHB = new Dictionary<int, T>();
			}
			value.MHJJIJFELHB.set_Item(AMKCLACEABL, IMBDBDFDNLH);
			value.NGELDDNCPKI = Math.Max(value.NGELDDNCPKI, value.MHJJIJFELHB.Count);
			value.LOILLEENKPO[num] |= num2;
		}
		else
		{
			value.LOILLEENKPO[num] &= ~num2;
			if (value.MHJJIJFELHB != null)
			{
				value.MHJJIJFELHB.Remove(AMKCLACEABL);
			}
		}
	}

	public void BPHECINOEEH(JOECGLAHBAP JJHIEGJDPCP)
	{
		JOECGLAHBAP key = LCEHPLFPCIF(JJHIEGJDPCP, out var AMKCLACEABL);
		if (!BAFNECLGNJO.TryGetValue(key, out var value))
		{
			return;
		}
		int num = AMKCLACEABL >> 6;
		ulong num2 = (ulong)(1L << (AMKCLACEABL & 0x3F));
		if ((value.HFLPIJFNKEB[num] & num2) != 0L)
		{
			value.HFLPIJFNKEB[num] &= ~num2;
			value.LOILLEENKPO[num] &= ~num2;
			if (value.MHJJIJFELHB != null)
			{
				value.MHJJIJFELHB.Remove(AMKCLACEABL);
			}
			PLOJGEPEHHL--;
			if (--value.CCFNJIAIHMB == 0)
			{
				BAFNECLGNJO.Remove(key);
			}
		}
	}

	public bool HJIKLJHBBCE(JOECGLAHBAP JJHIEGJDPCP)
	{
		T IMBDBDFDNLH;
		return PJLPKNLMIEL(JJHIEGJDPCP, out IMBDBDFDNLH);
	}

	private static JOECGLAHBAP LCEHPLFPCIF(JOECGLAHBAP JJHIEGJDPCP, out int AMKCLACEABL)
	{
		int num = NNGKAHNNNLD.LHMLLPNMHED(JJHIEGJDPCP.MKDADJAHLFC, 16);
		int num2 = NNGKAHNNNLD.LHMLLPNMHED(JJHIEGJDPCP.CMDHCAPOEDJ, 16);
		AMKCLACEABL = (JJHIEGJDPCP.CMDHCAPOEDJ - num2 * 16) * 16 + JJHIEGJDPCP.MKDADJAHLFC - num * 16;
		JJHIEGJDPCP.MKDADJAHLFC = num;
		JJHIEGJDPCP.CMDHCAPOEDJ = num2;
		return JJHIEGJDPCP;
	}
}
