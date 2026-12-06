using System.Runtime.CompilerServices;
using UnityEngine;

public abstract class DBDLPOGKNHK
{
	[CompilerGenerated]
	private MLGCBFDMNPA FCFGOENMHAC__BackingField;

	[CompilerGenerated]
	private GAPFLBNHGHO ANDBLOIPHIB__BackingField;

	protected JBFGOCFCIDC IAMNDCLKDIB;

	private bool HIIKPFLCGLO;

	protected MLGCBFDMNPA PEIMNEINELE
	{
		[CompilerGenerated]
		get
		{
			return FCFGOENMHAC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FCFGOENMHAC__BackingField = value;
		}
	}

	protected GAPFLBNHGHO NAIGENLJBLE
	{
		[CompilerGenerated]
		get
		{
			return ANDBLOIPHIB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ANDBLOIPHIB__BackingField = value;
		}
	}

	protected abstract void NCKDOOGFGHJ();

	protected void HHJFKIFEALP()
	{
		IAMNDCLKDIB.EJDNGDNKGOK = true;
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableDirectorLog))
		{
			AHIHNDPHAFC.ONGEBMFMDIK.BNPBOAHPEJA(false, "[BattleDirector] {0} isComplete  frameCount = {1}", GetType(), Time.frameCount);
		}
	}

	public void LPGHBBNLIFA(MLGCBFDMNPA LBAGFFMFJLC, GAPFLBNHGHO PADGDNLDBBF, JBFGOCFCIDC IHIJNGMLPPK)
	{
		PEIMNEINELE = LBAGFFMFJLC;
		IAMNDCLKDIB = IHIJNGMLPPK;
		NAIGENLJBLE = PADGDNLDBBF;
		IAMNDCLKDIB.EJDNGDNKGOK = false;
		HIIKPFLCGLO = false;
	}

	public bool Update()
	{
		if (!HIIKPFLCGLO)
		{
			HIIKPFLCGLO = true;
			NCKDOOGFGHJ();
		}
		INKIBAGGHGI();
		return IAMNDCLKDIB.EJDNGDNKGOK;
	}

	protected virtual void INKIBAGGHGI()
	{
	}

	protected DBDLPOGKNHK()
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
}
