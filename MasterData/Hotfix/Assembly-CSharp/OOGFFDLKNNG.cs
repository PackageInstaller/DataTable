using GF.DarKov.Cutscene;

internal sealed class OOGFFDLKNNG : KNOADMABPCE
{
	private uint NGBEEPBMILL;

	private bool CCKIMLEGLLK;

	private void EDBMAJGACDN()
	{
		if (CCKIMLEGLLK)
		{
			CCKIMLEGLLK = false;
			if (CAPOIBMIJAF != null)
			{
				CAPOIBMIJAF.GAHMCNPJAPG();
			}
		}
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		NACICFNIJMH nACICFNIJMH = ((CAPOIBMIJAF != null) ? CAPOIBMIJAF.PEGMPOECNFA : null);
		if (nACICFNIJMH == null || nACICFNIJMH.LFCDCINBILJ)
		{
			EDBMAJGACDN();
			HJHNNCMCBGH();
		}
	}

	protected override void JHLEKMLBHEP()
	{
		((CAPOIBMIJAF != null) ? CAPOIBMIJAF.PEGMPOECNFA : null)?.OOAKAOGIKNM();
		EDBMAJGACDN();
	}

	protected override void HEDCNIKFCDC()
	{
		if (CAPOIBMIJAF == null || NGBEEPBMILL == 0)
		{
			HJHNNCMCBGH();
			return;
		}
		NACICFNIJMH nACICFNIJMH = CAPOIBMIJAF.PEGMPOECNFA;
		string PGJKIKKCAPJ;
		if (nACICFNIJMH == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] avg awaiter missing, id={NGBEEPBMILL}");
			HJHNNCMCBGH();
		}
		else if (!nACICFNIJMH.PMEANKAEGJI(NGBEEPBMILL, out PGJKIKKCAPJ))
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] avg preflight failed id={NGBEEPBMILL} err={PGJKIKKCAPJ}");
			HJHNNCMCBGH();
		}
		else
		{
			CAPOIBMIJAF.APFLKGPIMOB();
			CCKIMLEGLLK = true;
			nACICFNIJMH.PADJHECFOCO(NGBEEPBMILL, CAPOIBMIJAF.GAOCGIAIMNH);
		}
	}

	protected override void CDONLEGFDCP(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		NGBEEPBMILL = BLBAOLKJKLI.avgId;
	}

	protected override void MHEEICBDOEE()
	{
		EDBMAJGACDN();
	}
}
