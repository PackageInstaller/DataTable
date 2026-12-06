using UnityEngine;

public class MDLOGLCNEJN : AHFGENBAAEC
{
	private const float OEOIDBBFHIH = 6f;

	private float OHGOMFLPHNL;

	private LAMDHKACOKG CLOPLHEEMGA;

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KCKFAOPPOGK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		CLOPLHEEMGA = (LAMDHKACOKG)LCHDHKPOFMB;
		PAGOHPJDHHE = CLOPLHEEMGA;
		OHGOMFLPHNL = 0f;
	}

	private bool NNBEOIKNBFN(global::HNKLHDJFJJL<KCKFAOPPOGK> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		LAMDHKACOKG pAGOHPJDHHE = (LAMDHKACOKG)KADMGCKFHND;
		float num = Vector2.Distance(PAGOHPJDHHE.AAOPHNMCDBF, pAGOHPJDHHE.AAOPHNMCDBF) + Vector2.Distance(PAGOHPJDHHE.MLBGGGPCBLM, pAGOHPJDHHE.MLBGGGPCBLM);
		OHGOMFLPHNL += num;
		if (OHGOMFLPHNL > 6f)
		{
			switch (PEIMJNEMAMA(CLOPLHEEMGA.AAOPHNMCDBF, pAGOHPJDHHE.AAOPHNMCDBF, CLOPLHEEMGA.MLBGGGPCBLM, pAGOHPJDHHE.MLBGGGPCBLM, MKALIHHEECO.None))
			{
			case MKALIHHEECO.Drag:
				FFFGAJGEOLP.OBOONDNMPED<IELCLEDKMPG>(PAGOHPJDHHE);
				break;
			case MKALIHHEECO.Scale:
				FFFGAJGEOLP.OBOONDNMPED<ONFHPDDOIPC>(PAGOHPJDHHE);
				break;
			case MKALIHHEECO.Rotate:
				FFFGAJGEOLP.OBOONDNMPED<PADAAPGDMCD>(PAGOHPJDHHE);
				break;
			}
		}
		PAGOHPJDHHE = pAGOHPJDHHE;
		return true;
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<KCKFAOPPOGK> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		POKNMPLHGLK(4u, NNBEOIKNBFN);
	}

	public MDLOGLCNEJN()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xAD*/;
		}
	}
}
