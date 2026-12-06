using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class JJLOOIDOAOA
{
	private readonly DIEHIGIJJBF AJEIKDPGGEK;

	private readonly HashSet<int> PJELHEOLONO = new HashSet<int>();

	[CompilerGenerated]
	private bool MJNILAFIKDP__BackingField;

	private bool DKJJIPDKHBF;

	public bool EOBIJJJGPPG
	{
		[CompilerGenerated]
		get
		{
			return MJNILAFIKDP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MJNILAFIKDP__BackingField = value;
		}
	}

	private bool BPNPJLJNCJM(int MFKPKHGPOCK)
	{
		IFKGKJIPCAB iFKGKJIPCAB = JCFBEKBMEJI.AFHDFIAFOOI?.NIPCPBBNHPI();
		if (iFKGKJIPCAB == null || MFKPKHGPOCK < 0 || MFKPKHGPOCK >= iFKGKJIPCAB.EDCLJKGNOLE.Count)
		{
			return false;
		}
		return iFKGKJIPCAB.EDCLJKGNOLE.get_Item(MFKPKHGPOCK).OCPCPAPOHFG;
	}

	private void LFLBOIDFCDD(List<int> CECAGPIBIFK, List<int> MKNAFGBHCAH)
	{
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		if (eFCOCGGDIFI != null)
		{
			if (CECAGPIBIFK != null && CECAGPIBIFK.Count > 0)
			{
				eFCOCGGDIFI.AHEAFAHJIJJ(CECAGPIBIFK, MDGMOALONOI: true);
			}
			if (MKNAFGBHCAH != null && MKNAFGBHCAH.Count > 0)
			{
				eFCOCGGDIFI.AHEAFAHJIJJ(MKNAFGBHCAH, MDGMOALONOI: false);
			}
		}
	}

	private void PNKIEPJHDHD(out List<int> CECAGPIBIFK, out List<int> MKNAFGBHCAH)
	{
		CECAGPIBIFK = new List<int>();
		MKNAFGBHCAH = new List<int>();
		IFKGKJIPCAB iFKGKJIPCAB = JCFBEKBMEJI.AFHDFIAFOOI?.NIPCPBBNHPI();
		if (iFKGKJIPCAB == null || PJELHEOLONO.Count == 0)
		{
			return;
		}
		foreach (int item in PJELHEOLONO)
		{
			if (item >= 0 && item < iFKGKJIPCAB.EDCLJKGNOLE.Count)
			{
				if (iFKGKJIPCAB.EDCLJKGNOLE.get_Item(item).OCPCPAPOHFG)
				{
					MKNAFGBHCAH.Add(item);
				}
				else
				{
					CECAGPIBIFK.Add(item);
				}
			}
		}
	}

	private void IBPDCPJCJML()
	{
		if (EOBIJJJGPPG)
		{
			EBOAIFHGNCL();
		}
		else
		{
			OALDFGABMCP();
		}
	}

	private bool CIMFAHNGIKN(int MFKPKHGPOCK)
	{
		bool flag = BPNPJLJNCJM(MFKPKHGPOCK);
		if (!PJELHEOLONO.Contains(MFKPKHGPOCK))
		{
			return flag;
		}
		return !flag;
	}

	public void PJCGMAEDPAH()
	{
		if (EOBIJJJGPPG)
		{
			EBOAIFHGNCL();
		}
	}

	private void JOLABLNNLPK()
	{
		EBOAIFHGNCL();
	}

	private void OALDFGABMCP()
	{
		EOBIJJJGPPG = true;
		PJELHEOLONO.Clear();
		AJEIKDPGGEK?.GKHCMHEPIKF(IKMKPKJLMMA: true);
		AJEIKDPGGEK?.EOJFJHNFGMC(IKMKPKJLMMA: true, AFHHMDBNCFO, CIMFAHNGIKN);
	}

	public JJLOOIDOAOA(DIEHIGIJJBF MPAEEPBKAFK, bool GMKDNANOIEK)
	{
		AJEIKDPGGEK = MPAEEPBKAFK;
		DKJJIPDKHBF = GMKDNANOIEK;
		AJEIKDPGGEK?.JIHELODOIIP(IBPDCPJCJML, HOLNGGADBOO, JOLABLNNLPK, DKJJIPDKHBF);
	}

	private void EBOAIFHGNCL()
	{
		EOBIJJJGPPG = false;
		PJELHEOLONO.Clear();
		AJEIKDPGGEK?.GKHCMHEPIKF(IKMKPKJLMMA: false);
		AJEIKDPGGEK?.EOJFJHNFGMC(IKMKPKJLMMA: false, null);
	}

	private void HOLNGGADBOO()
	{
		PNKIEPJHDHD(out var CECAGPIBIFK, out var MKNAFGBHCAH);
		LFLBOIDFCDD(CECAGPIBIFK, MKNAFGBHCAH);
		EBOAIFHGNCL();
	}

	private void AFHHMDBNCFO(int MFKPKHGPOCK)
	{
		if (MFKPKHGPOCK >= 0)
		{
			if (!PJELHEOLONO.Remove(MFKPKHGPOCK))
			{
				PJELHEOLONO.Add(MFKPKHGPOCK);
			}
			AJEIKDPGGEK?.DLEHFIMONOH(MFKPKHGPOCK, CIMFAHNGIKN(MFKPKHGPOCK));
		}
	}
}
