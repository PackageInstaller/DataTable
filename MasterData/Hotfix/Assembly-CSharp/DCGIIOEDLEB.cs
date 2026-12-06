using System;
using Activities.ActivityKittyCafe;
using UnityEngine;

public class DCGIIOEDLEB : EEMKIBJFPHI
{
	private string BMGOHMNKBJI = "click";

	private bool EDHEEHNALPM = true;

	private Type AGJFLBMADJA;

	private object DIHAGIGMPHL;

	private float JHPJEGPBKPL;

	private float KMFNIOKKHED;

	public override MMFACILJIJO CCIFEBJNJCJ
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool CNBDHNELMMC()
	{
		return EDHEEHNALPM;
	}

	private void HFNEOBMFCPE()
	{
		if (AGJFLBMADJA == null)
		{
			INEKKKBCCKI.OBOONDNMPED<OLIFFJEBDCC>();
		}
		else
		{
			INEKKKBCCKI.OBOONDNMPED(AGJFLBMADJA, DIHAGIGMPHL);
		}
		EDHEEHNALPM = true;
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<ActivityKittyCafeModel> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		KMFNIOKKHED += Time.deltaTime;
		if (KMFNIOKKHED >= JHPJEGPBKPL)
		{
			HFNEOBMFCPE();
		}
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<ActivityKittyCafeModel> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		if (FFFGAJGEOLP.LHGGJCBBHBA is EEMKIBJFPHI eEMKIBJFPHI)
		{
			AGJFLBMADJA = eEMKIBJFPHI.GetType();
			DIHAGIGMPHL = eEMKIBJFPHI.AGGDPKJDGKM();
		}
		JHPJEGPBKPL = KAPLDNKJLPK.MKJLIHJPIJI(BMGOHMNKBJI);
		KAPLDNKJLPK.LHNPGDNLIDG();
		KAPLDNKJLPK.LFLKIPPACEA();
		KAPLDNKJLPK.DDKKDEEKJDC();
		KAPLDNKJLPK.JCAGGFOAOOJ(BMGOHMNKBJI, ABIFNFEAIOP: false);
		KMFNIOKKHED = 0f;
	}
}
