using UnityEngine;

public class IBPCFIHNLKF : NAJPGFAPCFK
{
	private float HANPKNHMLMP;

	public bool CHBHOPHEGHL()
	{
		return HANPKNHMLMP <= 0f;
	}

	public void Update()
	{
		HANPKNHMLMP -= Time.deltaTime;
	}

	public IBPCFIHNLKF()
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

	public void Start(MLGCBFDMNPA LBAGFFMFJLC, GCENHIFKCIF NOKEFCCMOLA)
	{
		HANPKNHMLMP = 0f;
		IKLOPGBMBPM.OONAGIBANIC(NOKEFCCMOLA);
		GCENHIFKCIF.LOMKAGNKDEP lOMKAGNKDEP = NOKEFCCMOLA.BMNIEEOHEIA;
		if (lOMKAGNKDEP == GCENHIFKCIF.LOMKAGNKDEP.AddSummonedRole && LBAGFFMFJLC.DKOAFMOOAJI.EPNMLFLMPJF(NOKEFCCMOLA.EPILMNNGJLF.EMELMHEJHPF.GPNEDNDNELJ) is BALGKLDJEIK bALGKLDJEIK)
		{
			int num = (int)bALGKLDJEIK.HNOBDDMAMNP.BPFJLKNCMDP;
			HANPKNHMLMP = (float)num / 60f;
			LBAGFFMFJLC.DBKDFKOEEIF.SendMessage(221032u, bALGKLDJEIK.BHHDFGNPJGE.DNDDFBCEICN, HANPKNHMLMP);
		}
	}
}
