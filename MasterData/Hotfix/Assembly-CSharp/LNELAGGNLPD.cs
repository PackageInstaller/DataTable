using UnityEngine;

public class LNELAGGNLPD(BDMBBEEBBJP IEELGIJIDAL) : BBGAIONIJMJ(IEELGIJIDAL)
{
	private bool KENBFFBEFBG = true;

	protected override void HFAGJNAICPO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	private void FBEAKENAAIC()
	{
	}

	protected override void GKNAHFEPPNH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	protected override void ANDLNKJELOC()
	{
		base.ANDLNKJELOC();
		if (!KENBFFBEFBG)
		{
			return;
		}
		ECHFBGIFGHF eCHFBGIFGHF = DMAIBPDOCDD.JOFCDBFLMNO.CMDBLAMBGPC;
		foreach (AEJCGNPMFAO item in eCHFBGIFGHF.AFGAPEGFCAB)
		{
			Vector3 vector = eCHFBGIFGHF.POHIPANFICE(item.KPNGOLPJMBL.BEGGJMADLDC);
			Vector3 vector2 = PGPDAGKFFGK.DIMLPEDMIBI.EKJFIIHOJHE();
			if (LKPKEOCIFAI.FNDKCHDODEH.IFIHINMGAEJ == 0)
			{
				KENBFFBEFBG = false;
				break;
			}
			if ((vector2 - vector).magnitude <= (float)LKPKEOCIFAI.FNDKCHDODEH.IFIHINMGAEJ)
			{
				PGPDAGKFFGK.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.CarNearEndPoint));
				KENBFFBEFBG = false;
			}
		}
	}
}
