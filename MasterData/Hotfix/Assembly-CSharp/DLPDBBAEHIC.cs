using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class DLPDBBAEHIC : LNMLCPEBJMB
{
	private bool BNFDGKMILPG;

	public override void GCOIBHGFMOC(bool HBBIHLOGEDB = false)
	{
		foreach (GameObject item in AKEBICOHFDP)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.NCIIIHOMKHO.BKKGOGKJHKD(item) <= 0)
			{
				item.KJKHOEOBEPE(!BNFDGKMILPG);
			}
		}
	}

	public DLPDBBAEHIC(FEAOJHGABFL OLIOHPIGCIM, int KHHMKPDJKPG, List<GameObject> OLMPEHCNEPD, int MOOIAKONNFG, bool FNGABBONPCG)
		: base(OLIOHPIGCIM, KHHMKPDJKPG)
	{
		BNFDGKMILPG = FNGABBONPCG;
		AKEBICOHFDP = OLMPEHCNEPD;
		MBGAGEAOCBB = MHLDCAEMOMJ.Independent;
		foreach (GameObject item in OLMPEHCNEPD)
		{
			if (MOOIAKONNFG != 0)
			{
				item.layer = MOOIAKONNFG;
			}
			item.KJKHOEOBEPE(BNFDGKMILPG);
		}
	}

	public override void FHLHFDAOHPE()
	{
		MMNMNCIDEPN(BNFDGKMILPG);
	}
}
