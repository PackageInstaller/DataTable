using System;
using CommonFrameWork;
using LogEngine;
using UnityEngine.SceneManagement;

public class FIKOHACPJGB : APHFKCMIALK
{
	protected override void EANFJGHKCNK()
	{
	}

	public FIKOHACPJGB()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/> -1)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void HPEMFOAJBLD()
	{
		if (OAFPJILGJFG.KKOJCGCFJPP == null)
		{
			HHJFKIFEALP();
			return;
		}
		OPAIOHOAACK oPAIOHOAACK = Singleton<FBMILMFLJFI>.Instance.KDPEOLDOFIM;
		if (OAFPJILGJFG.KGFGNHMJGBP == LoadSceneMode.Single && OAFPJILGJFG.ILCBHCICCNI != oPAIOHOAACK)
		{
			LoggerHelper.Info($"Loading End, LoadedScene.EnumSceneType:{OAFPJILGJFG.ILCBHCICCNI}, CurrentSceneType:{oPAIOHOAACK}, Skip Process Loading End.");
			HHJFKIFEALP();
			return;
		}
		try
		{
			OAFPJILGJFG.KKOJCGCFJPP.OGOCLLGKOKB();
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(string.Concat(new object[4] { "Loading ", OAFPJILGJFG.ILCBHCICCNI, " Exception: ", ex }));
		}
		Singleton<AHLDGDCHIPA>.Instance.CGIHIPMLBFG();
		HHJFKIFEALP();
	}

	protected override float PCJJKIHNMGO()
	{
		return 1f;
	}
}
