using UnityEngine;

public class ONFHPDDOIPC : AHFGENBAAEC
{
	private float FMEOGDFHNPM;

	private bool NNBEOIKNBFN(global::HNKLHDJFJJL<KCKFAOPPOGK> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		LAMDHKACOKG lAMDHKACOKG = (LAMDHKACOKG)KADMGCKFHND;
		if (OGMLIHDGKGH)
		{
			FMEOGDFHNPM = Vector2.Distance(lAMDHKACOKG.AAOPHNMCDBF, lAMDHKACOKG.MLBGGGPCBLM);
			OGMLIHDGKGH = false;
		}
		switch (GEINJMNMNKP(lAMDHKACOKG, MKALIHHEECO.Scale))
		{
		case MKALIHHEECO.Drag:
			FFFGAJGEOLP.OBOONDNMPED<IELCLEDKMPG>(PAGOHPJDHHE);
			break;
		case MKALIHHEECO.Rotate:
			FFFGAJGEOLP.OBOONDNMPED<PADAAPGDMCD>(PAGOHPJDHHE);
			break;
		default:
		{
			float num = Vector2.Distance(lAMDHKACOKG.AAOPHNMCDBF, lAMDHKACOKG.MLBGGGPCBLM);
			float eIKCADFNADP = (num - FMEOGDFHNPM) / FMEOGDFHNPM;
			FFFGAJGEOLP.GIHKAGKCKEL.EHDPOBBHDML(eIKCADFNADP);
			FMEOGDFHNPM = num;
			PAGOHPJDHHE = lAMDHKACOKG;
			break;
		}
		}
		return true;
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<KCKFAOPPOGK> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		POKNMPLHGLK(4u, NNBEOIKNBFN);
	}

	public ONFHPDDOIPC()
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

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KCKFAOPPOGK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		PAGOHPJDHHE = (LAMDHKACOKG)LCHDHKPOFMB;
		float fMEOGDFHNPM = Vector2.Distance(PAGOHPJDHHE.AAOPHNMCDBF, PAGOHPJDHHE.MLBGGGPCBLM);
		FMEOGDFHNPM = fMEOGDFHNPM;
	}
}
