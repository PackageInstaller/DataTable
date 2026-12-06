using System;
using System.Collections.Generic;

public static class LCOMBKEKGLE
{
	public static MPHIDDEJKGE AGNLAMEMGOB(uint KPFLPOFNGKO, IEnumerable<MPHIDDEJKGE> IEFIBAAOFJA)
	{
		if (IEFIBAAOFJA == null)
		{
			return null;
		}
		MPHIDDEJKGE mPHIDDEJKGE = null;
		foreach (MPHIDDEJKGE item in IEFIBAAOFJA)
		{
			if (item != null && KPFLPOFNGKO >= item.DEKOOBFMHFD && (mPHIDDEJKGE == null || item.DEKOOBFMHFD > mPHIDDEJKGE.DEKOOBFMHFD))
			{
				mPHIDDEJKGE = item;
			}
		}
		return mPHIDDEJKGE;
	}

	public static uint PDOLDKLAPJK(IList<uint> ECAOPDBAOJN, uint IGHCJCMJNLC)
	{
		if (ECAOPDBAOJN == null || ECAOPDBAOJN.Count == 0)
		{
			return 0u;
		}
		uint num = 0u;
		for (int i = 0; i < ECAOPDBAOJN.Count; i++)
		{
			uint num2 = ECAOPDBAOJN.get_Item(i);
			if (num2 != 0)
			{
				if (num == 0)
				{
					num = num2;
				}
				if (num2 == IGHCJCMJNLC)
				{
					return IGHCJCMJNLC;
				}
			}
		}
		return num;
	}

	public static List<NLMBNNKCAJH> LBFMGEAPNDF(IEnumerable<NLMBNNKCAJH> IMCOPKMBICI, long AJFDAILEEDK, out long NPGNEPCLDJB)
	{
		List<NLMBNNKCAJH> list = new List<NLMBNNKCAJH>();
		NPGNEPCLDJB = 0L;
		if (IMCOPKMBICI == null)
		{
			return list;
		}
		foreach (NLMBNNKCAJH item in IMCOPKMBICI)
		{
			if (item == null)
			{
				continue;
			}
			if (item.MLAEDLJIODF > 0 && item.MLAEDLJIODF > AJFDAILEEDK)
			{
				if (NPGNEPCLDJB == 0L || item.MLAEDLJIODF < NPGNEPCLDJB)
				{
					NPGNEPCLDJB = item.MLAEDLJIODF;
				}
			}
			else
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static List<ESEndgameProtocolSelectionData> LHGJKIFJPPG(IEnumerable<ESEndgameProtocolSelectionData> KIBAJBJAOOC)
	{
		Dictionary<uint, ESEndgameProtocolSelectionData> dictionary = new Dictionary<uint, ESEndgameProtocolSelectionData>();
		if (KIBAJBJAOOC != null)
		{
			foreach (ESEndgameProtocolSelectionData item in KIBAJBJAOOC)
			{
				if (item != null && item.ProtocolId != 0)
				{
					dictionary.set_Item(item.ProtocolId, item.MIAONEDPMMA());
				}
			}
		}
		List<uint> list = new List<uint>(dictionary.Keys);
		list.Sort();
		List<ESEndgameProtocolSelectionData> list2 = new List<ESEndgameProtocolSelectionData>(list.Count);
		foreach (uint item2 in list)
		{
			list2.Add(dictionary.get_Item(item2));
		}
		return list2;
	}

	public static uint JCMKFHABCOP(IEnumerable<MKGFCAGOKMA> MNELBAHNGIM)
	{
		if (MNELBAHNGIM == null)
		{
			return 0u;
		}
		ulong num = 0uL;
		foreach (MKGFCAGOKMA item in MNELBAHNGIM)
		{
			if (item != null)
			{
				num += item.OOPCDMFNNIE;
				if (num >= uint.MaxValue)
				{
					return uint.MaxValue;
				}
			}
		}
		return (uint)num;
	}

	public static void MEJLEPDGOOD(List<PHOLGLFPJLJ> KKFIKCIJABG)
	{
		if (KKFIKCIJABG == null)
		{
			return;
		}
		KKFIKCIJABG.RemoveAll((PHOLGLFPJLJ action) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		});
		KKFIKCIJABG.Sort((PHOLGLFPJLJ left, PHOLGLFPJLJ right) =>
		{
			int num = left.MMDABBJGEAC.CompareTo(right.MMDABBJGEAC);
			if (num != 0)
			{
				return num;
			}
			int num2 = left.IEHIOEDNFAH.CompareTo(right.IEHIOEDNFAH);
			return (num2 == 0) ? left.PLICOCCGIGE.CompareTo(right.PLICOCCGIGE) : num2;
		});
	}

	public static bool NFJNLKMNHOM(uint GJGAFAIKJLF, out IDFNHLFDEMO CNIAKPFKFJF)
	{
		switch (GJGAFAIKJLF)
		{
		case 1u:
			CNIAKPFKFJF = IDFNHLFDEMO.Normal;
			return true;
		case 2u:
			CNIAKPFKFJF = IDFNHLFDEMO.Hard;
			return true;
		default:
			CNIAKPFKFJF = IDFNHLFDEMO.Normal;
			return false;
		}
	}

	public static long JFCJMNHCIMO(long LOOMBAEDCBE, long CEOEEOMAHOJ)
	{
		if (CEOEEOMAHOJ <= 0)
		{
			return LOOMBAEDCBE;
		}
		return Math.Max(LOOMBAEDCBE, CEOEEOMAHOJ);
	}

	public static AHGIHHILPEG PBLFMCBOOGB(PHOLGLFPJLJ EKKHGACDHMG, long AJFDAILEEDK, uint GDOOOFKJKEC)
	{
		if (EKKHGACDHMG == null)
		{
			return new AHGIHHILPEG
			{
				FNLGCMJABCJ = false,
				LJAKCLDKIHD = ILKNMIKHMLA.Time,
				MLAEDLJIODF = 0L
			};
		}
		long num = EKKHGACDHMG.MLAEDLJIODF;
		if (AJFDAILEEDK < num)
		{
			return new AHGIHHILPEG
			{
				FNLGCMJABCJ = false,
				LJAKCLDKIHD = ILKNMIKHMLA.Time,
				MLAEDLJIODF = num
			};
		}
		if (GDOOOFKJKEC < EKKHGACDHMG.NENHDKGDBID)
		{
			return new AHGIHHILPEG
			{
				FNLGCMJABCJ = false,
				LJAKCLDKIHD = ILKNMIKHMLA.WorldLevel,
				MLAEDLJIODF = num
			};
		}
		return new AHGIHHILPEG
		{
			FNLGCMJABCJ = true,
			LJAKCLDKIHD = ILKNMIKHMLA.None,
			MLAEDLJIODF = num
		};
	}
}
