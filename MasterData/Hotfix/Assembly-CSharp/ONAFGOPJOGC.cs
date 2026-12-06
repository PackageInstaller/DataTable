using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class ONAFGOPJOGC
{
	[CompilerGenerated]
	private uint KCAIDGBGHJA__BackingField;

	[CompilerGenerated]
	private List<uint> CDCGNJFAIIL__BackingField;

	[CompilerGenerated]
	private List<uint> FLMIOKBELBK__BackingField;

	public uint HAPGIMCMEOO
	{
		[CompilerGenerated]
		get
		{
			return KCAIDGBGHJA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KCAIDGBGHJA__BackingField = value;
		}
	}

	public List<uint> FGACGPHLKOD
	{
		[CompilerGenerated]
		get
		{
			return CDCGNJFAIIL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CDCGNJFAIIL__BackingField = value;
		}
	}

	public List<uint> CPEGMHICFBN
	{
		[CompilerGenerated]
		get
		{
			return FLMIOKBELBK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FLMIOKBELBK__BackingField = value;
		}
	}

	public ONAFGOPJOGC(ONAFGOPJOGC MKAOPMHFNKE)
	{
		HAPGIMCMEOO = MKAOPMHFNKE.HAPGIMCMEOO;
		FGACGPHLKOD = new List<uint>(MKAOPMHFNKE.FGACGPHLKOD);
		CPEGMHICFBN = new List<uint>(MKAOPMHFNKE.CPEGMHICFBN);
	}

	public bool NOCAOMBINEE(ONAFGOPJOGC NFGFONLAGDN)
	{
		if (NFGFONLAGDN == null)
		{
			return false;
		}
		if (NFGFONLAGDN.HAPGIMCMEOO != HAPGIMCMEOO)
		{
			return false;
		}
		if (NFGFONLAGDN.FGACGPHLKOD.Count != FGACGPHLKOD.Count)
		{
			return false;
		}
		foreach (uint item in NFGFONLAGDN.FGACGPHLKOD)
		{
			if (!FGACGPHLKOD.Contains(item))
			{
				return false;
			}
		}
		if (NFGFONLAGDN.CPEGMHICFBN.Count != CPEGMHICFBN.Count)
		{
			return false;
		}
		foreach (uint item2 in NFGFONLAGDN.CPEGMHICFBN)
		{
			if (!CPEGMHICFBN.Contains(item2))
			{
				return false;
			}
		}
		return true;
	}

	public ONAFGOPJOGC()
	{
		FGACGPHLKOD = new List<uint>();
		CPEGMHICFBN = new List<uint>();
		HAPGIMCMEOO = 1u;
	}

	public bool ELHPLKABHIO(FKLGDKPLALF AMHNIIGKHFH)
	{
		int num = 0;
		bool flag = true;
		for (int i = 0; i < AMHNIIGKHFH.IPOLIIDKOEJ.Count; i++)
		{
			if (i == 0)
			{
				uint item = AMHNIIGKHFH.HMCLILKCIGG();
				flag = flag && FGACGPHLKOD.Contains(item);
				continue;
			}
			uint item2 = AMHNIIGKHFH.BDMGDBJOIGB(i);
			if (CPEGMHICFBN.Contains(item2))
			{
				num++;
			}
		}
		if (flag)
		{
			return num >= HAPGIMCMEOO;
		}
		return false;
	}

	public ONAFGOPJOGC(uint NLICOIEBJDC, CLCENBPJDCN AMOGDNHLOMK)
	{
		FGACGPHLKOD = new List<uint>();
		CPEGMHICFBN = new List<uint>();
		FGACGPHLKOD.AddRange(AMOGDNHLOMK.DIBGGMDKABI);
		CPEGMHICFBN.AddRange(AMOGDNHLOMK.IBMDJBHLJBM);
		HAPGIMCMEOO = AMOGDNHLOMK.FPKMLNMLAIN;
	}
}
