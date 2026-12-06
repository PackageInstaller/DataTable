using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class GIAFIJKGNLF
{
	public string OBHOIMFBJLO;

	public List<GameObject> GJADODNENDL;

	private bool LIGNEHLDCCF;

	public static float CCBOOPMKCKD;

	public static float MIJDDALKKNN;

	public static float LLLNEHEEFCM;

	public static float HEEDANLIAIP;

	public void JIKJPMLPDOH()
	{
		LIGNEHLDCCF = true;
		for (int i = 0; i < GJADODNENDL.Count; i++)
		{
			Singleton<IMMEAJFCEDG>.Instance.KFOIOMMGMCH(GJADODNENDL.get_Item(i), CCBOOPMKCKD, MIJDDALKKNN, DLKCFCPAFPC.linear, 1f, LLLNEHEEFCM, 1f, HEEDANLIAIP);
		}
	}

	public void ECPGEMHPOIE(GameObject HFMHOGEBCMI)
	{
		GJADODNENDL.Remove(HFMHOGEBCMI);
	}

	public void BJAJKNKDBCK()
	{
		LIGNEHLDCCF = false;
		for (int i = 0; i < GJADODNENDL.Count; i++)
		{
			Singleton<IMMEAJFCEDG>.Instance.KFOIOMMGMCH(GJADODNENDL.get_Item(i), 1f, MIJDDALKKNN, DLKCFCPAFPC.linear, 0f, LLLNEHEEFCM, 0f, HEEDANLIAIP);
		}
	}

	public void GKJAFNGKAPM(GameObject HFMHOGEBCMI)
	{
		if (LIGNEHLDCCF)
		{
			Singleton<IMMEAJFCEDG>.Instance.KFOIOMMGMCH(HFMHOGEBCMI, CCBOOPMKCKD, MIJDDALKKNN, DLKCFCPAFPC.linear, 1f, LLLNEHEEFCM, 1f, HEEDANLIAIP);
		}
		if (!GJADODNENDL.Contains(HFMHOGEBCMI))
		{
			GJADODNENDL.Add(HFMHOGEBCMI);
		}
	}

	public GIAFIJKGNLF(string LJOKKHADJFE)
	{
		LIGNEHLDCCF = false;
		OBHOIMFBJLO = LJOKKHADJFE;
		GJADODNENDL = new List<GameObject>();
		CCBOOPMKCKD = (float)LKPKEOCIFAI.CAHFMCNKGKL.OOKPEGLAMKA;
		MIJDDALKKNN = (float)LKPKEOCIFAI.CAHFMCNKGKL.BOHAMLFGPBP;
		LLLNEHEEFCM = (float)LKPKEOCIFAI.CAHFMCNKGKL.LHBNFLBKEIB;
		HEEDANLIAIP = (float)LKPKEOCIFAI.CAHFMCNKGKL.AEMBPKOGNNK;
	}
}
