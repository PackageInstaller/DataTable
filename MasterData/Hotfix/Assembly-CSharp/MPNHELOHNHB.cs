using System.Collections.Generic;

public class MPNHELOHNHB : FCLKCDJPPHF
{
	private ANKKIJJJMLD OMHKNCEOJCI;

	private List<FCLKCDJPPHF> BLPPMOENDDC = new List<FCLKCDJPPHF>();

	public override void Update(float PHLIBECGKMO)
	{
		bool flag = true;
		for (int i = 0; i < BLPPMOENDDC.Count; i++)
		{
			FCLKCDJPPHF fCLKCDJPPHF = BLPPMOENDDC.get_Item(i);
			fCLKCDJPPHF.OLJACLNGNHB(PHLIBECGKMO);
			if (!fCLKCDJPPHF.KELAGKMBLLE())
			{
				flag = false;
			}
		}
		if (flag)
		{
			HHJFKIFEALP();
		}
	}

	public override void MHEEICBDOEE()
	{
		FHKMEAKOLMH fHKMEAKOLMH = DOICEOFMLPP.JFLHDOOOPHJ();
		for (int i = 0; i < BLPPMOENDDC.Count; i++)
		{
			fHKMEAKOLMH.NDJJMMKBONO(BLPPMOENDDC.get_Item(i));
		}
		BLPPMOENDDC.Clear();
	}

	public override void DGFCIHCNDKP()
	{
		FHKMEAKOLMH fHKMEAKOLMH = DOICEOFMLPP.JFLHDOOOPHJ();
		for (int i = 0; i < OMHKNCEOJCI.LOCJHIDHKLI.Count; i++)
		{
			NHBONKELLDN dMLAAAJAFLL = OMHKNCEOJCI.LOCJHIDHKLI.get_Item(i);
			FCLKCDJPPHF fCLKCDJPPHF = fHKMEAKOLMH.IKMNEAFHKNE(dMLAAAJAFLL);
			if (fCLKCDJPPHF != null)
			{
				fCLKCDJPPHF.LPGHBBNLIFA(DOOKDDOEPED, DOICEOFMLPP, i);
				fCLKCDJPPHF.PKBKGFGNFBL(dMLAAAJAFLL);
				BLPPMOENDDC.Add(fCLKCDJPPHF);
			}
		}
		for (int j = 0; j < BLPPMOENDDC.Count; j++)
		{
			BLPPMOENDDC.get_Item(j).DGFCIHCNDKP();
		}
	}

	protected override void LFKEJNDEGJI(NHBONKELLDN DMLAAAJAFLL)
	{
		OMHKNCEOJCI = DMLAAAJAFLL as ANKKIJJJMLD;
	}

	protected override void FAGHHFMMNLH()
	{
	}
}
