using CriWare;
using UnityEngine;

public class ECFJENIIFGJ : KCOENLLBIBO
{
	private string OBIJGDDDMMD = string.Empty;

	private byte[] GDLELFAGKOH;

	private string FPECNJCADCG = string.Empty;

	private byte[] FEEHLLCCLFE;

	public string FFOMOJHLKPD;

	public bool APENNEFJABG => HGDKPACLMKN.player.IsFading();

	protected override void DHIMNALIMOA(string LOFOELMBDBM)
	{
		if (!(FPECNJCADCG == LOFOELMBDBM))
		{
			base.DHIMNALIMOA(LOFOELMBDBM);
			if (OBIJGDDDMMD == LOFOELMBDBM && GDLELFAGKOH != null)
			{
				byte[] gDLELFAGKOH = GDLELFAGKOH;
				GDLELFAGKOH = FEEHLLCCLFE;
				OBIJGDDDMMD = FPECNJCADCG;
				FEEHLLCCLFE = gDLELFAGKOH;
				FPECNJCADCG = LOFOELMBDBM;
				gDLELFAGKOH = null;
			}
		}
	}

	protected override void DHIMNALIMOA(string LOFOELMBDBM, byte[] GNOBKCPGPKN, string HKENJMAADJK, CriFsBinder GGHPDKPHNIJ = null)
	{
		if (OBIJGDDDMMD.Length > 0 && GDLELFAGKOH != null)
		{
			GANLPKHNMAA();
		}
		base.DHIMNALIMOA(LOFOELMBDBM, GNOBKCPGPKN, HKENJMAADJK, GGHPDKPHNIJ);
		if (GNOBKCPGPKN != FEEHLLCCLFE)
		{
			GDLELFAGKOH = FEEHLLCCLFE;
			OBIJGDDDMMD = FPECNJCADCG;
			FEEHLLCCLFE = GNOBKCPGPKN;
			FPECNJCADCG = LOFOELMBDBM;
		}
	}

	public ECFJENIIFGJ(GameObject IIHMKDNGOAA, string GHOCLKEHJFJ = null)
		: base(IIHMKDNGOAA, GHOCLKEHJFJ)
	{
	}

	public void MKNEMLFEFFC()
	{
		HGDKPACLMKN.player.AttachFader();
	}

	public void FHMKDEKOAHM(int EDMOGIMDFGK)
	{
		HGDKPACLMKN.player.SetFadeOutTime(EDMOGIMDFGK);
	}

	public void COEJKGIBNFI()
	{
		HGDKPACLMKN.player.DetachFader();
	}

	private void GANLPKHNMAA()
	{
		if (OBIJGDDDMMD.Length > 0)
		{
			OFCHJEBIIKP();
			CriAtom.RemoveCueSheet(OBIJGDDDMMD);
			OBIJGDDDMMD = string.Empty;
			GDLELFAGKOH = null;
		}
	}

	public void EDGAHLPFDBJ(int EDMOGIMDFGK)
	{
		HGDKPACLMKN.player.SetFadeInTime(EDMOGIMDFGK);
	}

	public void LAHGDIAPFMF()
	{
		HGDKPACLMKN.player.ResetFaderParameters();
	}

	public ECFJENIIFGJ(GameObject IIHMKDNGOAA, string BDIEBJOKKBI, string GAOLLCBEAPP, string GHOCLKEHJFJ = null)
		: base(IIHMKDNGOAA, GHOCLKEHJFJ)
	{
		FFOMOJHLKPD = BDIEBJOKKBI + "#" + GAOLLCBEAPP;
	}
}
