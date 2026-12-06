using CommonFrameWork;
using UnityEngine;

public class PMOKMIMLEBF : MIDCHPOCOAJ
{
	public override void EEOPEAFLOCC()
	{
		base.EEOPEAFLOCC();
		KDKIIMDDIBM<PKLKKMONNPM>();
		KDKIIMDDIBM<OMLOAEKHLEJ>();
	}

	public void FHDLOCDIAHD()
	{
		DLPLGNHPJKE.FNMGCMJEDGE(KPPMGLIFBPL, out var MDLJCPCEJCM, out var _);
		bool flag = false;
		foreach (AKJAHNFLLBL item in Singleton<CCIBFPNNJGO>.Instance.LOPBDEJEINL())
		{
			if (item.OHOBGIGFMNL.GAIPDBJLKGI == 1)
			{
				DLPLGNHPJKE.FNMGCMJEDGE(item.JJHIEGJDPCP, out var MDLJCPCEJCM2, out var _);
				if (MDLJCPCEJCM < MDLJCPCEJCM2)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			IIHMKDNGOAA.rotation = Quaternion.LookRotation(Vector3.right);
		}
	}

	public override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		IIHMKDNGOAA.rotation = Quaternion.LookRotation(Vector3.left);
	}

	public PMOKMIMLEBF()
	{
		//IL_0004: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0006: Stack underflow*/ < ((double[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0002: ldarg 2 (out-of-bounds)*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
