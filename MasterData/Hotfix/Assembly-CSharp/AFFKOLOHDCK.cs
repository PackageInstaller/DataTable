using UnityEngine;

public class AFFKOLOHDCK : DBHLDKICCIL
{
	protected const float EHAGGNKKLED = 0.6f;

	protected override void HEDCNIKFCDC()
	{
		base.HEDCNIKFCDC();
		BCJGEMGONAK();
	}

	public AFFKOLOHDCK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0003: Stack underflow*/* /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xF1*/;
		}
	}

	protected virtual void BCJGEMGONAK()
	{
		Vector3 vector = GFKBKBMMPCO.HODHNIDGMKD.get_Item(GFKBKBMMPCO.HODHNIDGMKD.Count - 1);
		Vector3 kJHBGFCCFCE = vector - JOPHHGNACBO.BMPKMJAHGJB;
		kJHBGFCCFCE.y = 0f;
		if (kJHBGFCCFCE.magnitude >= 0.6f)
		{
			Vector3 oPADFCOKLIM = vector - kJHBGFCCFCE.normalized * 0.6f;
			BNKCLOJIPPL.Add(new CODODIBMABP(OGAHJJLDFAI, oPADFCOKLIM, kJHBGFCCFCE, GFKBKBMMPCO.IFNOJDHHMIP, GFKBKBMMPCO));
		}
		BNKCLOJIPPL.Add(new JABCNNBCDHJ(OGAHJJLDFAI, vector, kJHBGFCCFCE, null, PCFJAGKJMBH: false, GFKBKBMMPCO));
	}
}
