using System;
using System.Runtime.CompilerServices;
using HT.Framework;
using UnityEngine;

public sealed class DNOAOGHMHLE : FKPHFGDMIKM, EBBKKBJBCFD
{
	private Gf2DebugManager LLHKHJLGIGO;

	private MCKDKOLAOEB MCKOKDKGBAF;

	private bool NAJFPLLIJFB;

	private string EDJIPLCCGPE;

	private float NOCBBMDNOLG;

	private long EGOFKAHPCMB;

	private int ODDNPADDMIG;

	[CompilerGenerated]
	private HGPKPAFPJKJ OJNLLELLEHM__BackingField;

	public HGPKPAFPJKJ EGFPHNGPKHJ
	{
		[CompilerGenerated]
		get
		{
			return OJNLLELLEHM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OJNLLELLEHM__BackingField = value;
		}
	}

	public int NBHAONPHDKD
	{
		get
		{
			if (LLHKHJLGIGO.LGIEMJHPDII && MCKOKDKGBAF != null)
			{
				return MCKOKDKGBAF.NBHAONPHDKD;
			}
			return (int)(1f / Time.deltaTime);
		}
	}

	public void JNGEEGEOFCI()
	{
	}

	public void BAPHLNLAKKL()
	{
	}

	public DNOAOGHMHLE()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void HEAHGBMBIPL()
	{
	}

	public void HOIKCAGFOLD(string LOFOELMBDBM = null)
	{
		EDJIPLCCGPE = LOFOELMBDBM;
		NOCBBMDNOLG = Time.realtimeSinceStartup;
		EGOFKAHPCMB = GC.GetTotalMemory(forceFullCollection: false);
		ODDNPADDMIG = GC.CollectionCount(0);
	}

	public void LKOLLIOIEBI()
	{
		if (MCKOKDKGBAF != null)
		{
			MCKOKDKGBAF.ABCJHFGDICD();
			if (NAJFPLLIJFB != LLHKHJLGIGO.LGIEMJHPDII)
			{
				NAJFPLLIJFB = LLHKHJLGIGO.LGIEMJHPDII;
				MCKOKDKGBAF.GHJHAHDHLDE();
			}
		}
	}

	public FPGCICMEIBN ABNBNJCBBGN(Action EPCOOECJFFH, string LOFOELMBDBM = null)
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		long totalMemory = GC.GetTotalMemory(forceFullCollection: false);
		int num = GC.CollectionCount(0);
		EPCOOECJFFH();
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		long totalMemory2 = GC.GetTotalMemory(forceFullCollection: false);
		int num2 = GC.CollectionCount(0);
		return new FPGCICMEIBN
		{
			MOLMKCBPIAH = (string.IsNullOrEmpty(LOFOELMBDBM) ? EPCOOECJFFH.Method.Name : LOFOELMBDBM),
			BPOANGDNLAK = realtimeSinceStartup2 - realtimeSinceStartup,
			BDAJMKAMBDL = totalMemory2 - totalMemory,
			DEHMKFFNMPP = num2 - num
		};
	}

	public FPGCICMEIBN FJEPMDBMOJE()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		long totalMemory = GC.GetTotalMemory(forceFullCollection: false);
		int num = GC.CollectionCount(0);
		return new FPGCICMEIBN
		{
			MOLMKCBPIAH = EDJIPLCCGPE,
			BPOANGDNLAK = realtimeSinceStartup - NOCBBMDNOLG,
			BDAJMKAMBDL = totalMemory - EGOFKAHPCMB,
			DEHMKFFNMPP = num - ODDNPADDMIG
		};
	}

	public void BEGKLNCAFOL()
	{
		if (LLHKHJLGIGO.LGIEMJHPDII && MCKOKDKGBAF != null)
		{
			MCKOKDKGBAF.BEGKLNCAFOL();
		}
	}

	public void BINIAANHKLG()
	{
		if (MCKOKDKGBAF != null)
		{
			MCKOKDKGBAF.BINIAANHKLG();
			MCKOKDKGBAF = null;
		}
	}

	public void FAGHHFMMNLH()
	{
		LLHKHJLGIGO = EGFPHNGPKHJ as Gf2DebugManager;
	}

	public void LNFPOAAIHMH(GUISkin APIGEFILJDM, bool OKKPOFJAMFP)
	{
		if (LLHKHJLGIGO.LGIEMJHPDII)
		{
			MCKOKDKGBAF = new MCKDKOLAOEB();
			MCKOKDKGBAF.FAGHHFMMNLH(APIGEFILJDM, OKKPOFJAMFP);
		}
	}
}
