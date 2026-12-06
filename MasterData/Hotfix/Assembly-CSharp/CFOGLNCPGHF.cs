using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

public class CFOGLNCPGHF
{
	[CompilerGenerated]
	private uint OLJJJHBFKGM__BackingField;

	[CompilerGenerated]
	private int PAOGEEEIEJL__BackingField = -1;

	[CompilerGenerated]
	private Dictionary<uint, ulong> AGHEJPMOFAN__BackingField = new Dictionary<uint, ulong>();

	public int LNCLHBOGGNB = -1;

	public int AJNJNPDAJOE = -1;

	public uint DMHCKOJOPNN
	{
		[CompilerGenerated]
		get
		{
			return OLJJJHBFKGM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OLJJJHBFKGM__BackingField = value;
		}
	}

	public int BNGMEMKFBKJ
	{
		[CompilerGenerated]
		get
		{
			return PAOGEEEIEJL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PAOGEEEIEJL__BackingField = value;
		}
	}

	public Dictionary<uint, ulong> PNMKGBPCOEM
	{
		[CompilerGenerated]
		get
		{
			return AGHEJPMOFAN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AGHEJPMOFAN__BackingField = value;
		}
	}

	public CFOGLNCPGHF(uint KANBFHACCCK)
	{
		DMHCKOJOPNN = KANBFHACCCK;
	}

	public void BPICDOLIBMF(int JLBKHLLEEBD)
	{
		BNGMEMKFBKJ = JLBKHLLEEBD;
	}

	public void OINCPAGPICM(uint DKJHDGLMLME, Dictionary<uint, ulong> DNPFGDDMAEJ)
	{
		if (DNPFGDDMAEJ == null)
		{
			return;
		}
		PNMKGBPCOEM = DNPFGDDMAEJ;
		LNCLHBOGGNB = (int)((IEnumerable<KeyValuePair<uint, ulong>>)PNMKGBPCOEM).OrderByDescending((Func<KeyValuePair<uint, ulong>, ulong>)((KeyValuePair<uint, ulong> pair) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Invalid branch target*/;
		})).First().Key;
		AJNJNPDAJOE = (int)DKJHDGLMLME;
	}
}
