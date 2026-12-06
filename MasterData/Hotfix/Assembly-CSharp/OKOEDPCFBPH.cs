using System.Runtime.CompilerServices;
using GF2.FixedMath;

internal sealed class OKOEDPCFBPH
{
	private const float BDFMJFALPIJ = 12f;

	private readonly EECGILIAIAN CDKFHHIKFJF;

	private fixV3 LAGCOJCCFCH;

	private fixV3 KHKJNEGFOOG;

	private float HLJJNDMAMKN;

	private bool KCAFBGNKOEJ;

	private bool NKCDDGHDPHB;

	[CompilerGenerated]
	private bool KKNKJEEGDHI__BackingField;

	[CompilerGenerated]
	private OIJGMCILIDE ANCMNCGGHAP__BackingField;

	public bool MFFKCLHGHJH
	{
		[CompilerGenerated]
		get
		{
			return KKNKJEEGDHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KKNKJEEGDHI__BackingField = value;
		}
	}

	public OIJGMCILIDE LHGGJCBBHBA
	{
		[CompilerGenerated]
		get
		{
			return ANCMNCGGHAP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ANCMNCGGHAP__BackingField = value;
		}
	}

	public KJDPLLNIBGE OKLKJLAPMGP(float NPCCFMGCDCI)
	{
		if (!MFFKCLHGHJH)
		{
			return KJDPLLNIBGE.FAIL;
		}
		LHGGJCBBHBA = CDKFHHIKFJF.JKPDLFCAGII(KHKJNEGFOOG).BFNMHCFDELN;
		if (LHGGJCBBHBA == OIJGMCILIDE.Aligned)
		{
			fixV3 lAGCOJCCFCH = LAGCOJCCFCH;
			CMDIPCEEPHO();
			if (!CDKFHHIKFJF.HCDHNKEKEDC(lAGCOJCCFCH, NKCDDGHDPHB))
			{
				return KJDPLLNIBGE.FAIL;
			}
			return KJDPLLNIBGE.SUCC;
		}
		if (NPCCFMGCDCI >= HLJJNDMAMKN || LHGGJCBBHBA == OIJGMCILIDE.Blocked || LHGGJCBBHBA == OIJGMCILIDE.Stalled || LHGGJCBBHBA == OIJGMCILIDE.Unavailable)
		{
			CMDIPCEEPHO();
			return KJDPLLNIBGE.FAIL;
		}
		if (LHGGJCBBHBA == OIJGMCILIDE.Ready)
		{
			if (!KCAFBGNKOEJ)
			{
				CDKFHHIKFJF.OABCBFGNLNM();
			}
			KCAFBGNKOEJ = true;
			CDKFHHIKFJF.FECMGFHCEGF(KHKJNEGFOOG);
		}
		else if (LHGGJCBBHBA == OIJGMCILIDE.Turning && KCAFBGNKOEJ)
		{
			CDKFHHIKFJF.FECMGFHCEGF(KHKJNEGFOOG);
		}
		return KJDPLLNIBGE.RUNNING;
	}

	public void DPKIFEBIKEK(fixV3 AIKBEILBMJH, fixV3 GCKDFENFHBL, float NPCCFMGCDCI, bool EPFGMBGFDMK = true)
	{
		CMDIPCEEPHO();
		LAGCOJCCFCH = AIKBEILBMJH;
		KHKJNEGFOOG = GCKDFENFHBL;
		HLJJNDMAMKN = NPCCFMGCDCI + 12f;
		NKCDDGHDPHB = EPFGMBGFDMK;
		MFFKCLHGHJH = true;
		CDKFHHIKFJF.GHLECOCMHFL();
	}

	public OKOEDPCFBPH(EECGILIAIAN FBDAJJHBKAD)
	{
		CDKFHHIKFJF = FBDAJJHBKAD;
	}

	public void CMDIPCEEPHO()
	{
		if (KCAFBGNKOEJ)
		{
			CDKFHHIKFJF.OABCBFGNLNM();
		}
		KCAFBGNKOEJ = false;
		MFFKCLHGHJH = false;
	}
}
