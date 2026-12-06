using CommonFrameWork;
using UnityEngine;

public class LLHOOJMNGHL : NAJPGFAPCFK
{
	private float HANPKNHMLMP;

	private uint DIKCGECBKMO;

	public LLHOOJMNGHL()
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

	public bool CHBHOPHEGHL()
	{
		return HANPKNHMLMP <= 0f;
	}

	public void Update()
	{
		HANPKNHMLMP -= Time.deltaTime;
	}

	public void Start(MLGCBFDMNPA LBAGFFMFJLC, GCENHIFKCIF NOKEFCCMOLA)
	{
		IKLOPGBMBPM.OONAGIBANIC(NOKEFCCMOLA);
		if (Singleton<OGNDAJIEOHA>.Instance.JJBEPKGGLCI == JEDDCELOEPH.JEEDBIGHHOM.Auto && Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
		{
			return;
		}
		GCENHIFKCIF.LOMKAGNKDEP lOMKAGNKDEP = NOKEFCCMOLA.BMNIEEOHEIA;
		if (lOMKAGNKDEP == GCENHIFKCIF.LOMKAGNKDEP.SwitchCoverState)
		{
			HANPKNHMLMP = NOKEFCCMOLA.EAAHNCGCNHL.AOIMEDNJOKN;
			DIKCGECBKMO = NOKEFCCMOLA.EAAHNCGCNHL.LCEHLMPDAAI;
			PJMCJFAEDFP pJMCJFAEDFP = LBAGFFMFJLC.JINMJKMEGOE.ICELANLPIMM(DIKCGECBKMO);
			NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(DIKCGECBKMO);
			if (pJMCJFAEDFP.NDINPIDCIKK(nCNLJOAEJGK))
			{
				LBAGFFMFJLC.DBKDFKOEEIF.SendMessage(221037u, nCNLJOAEJGK.DNDDFBCEICN, HANPKNHMLMP);
			}
		}
	}
}
