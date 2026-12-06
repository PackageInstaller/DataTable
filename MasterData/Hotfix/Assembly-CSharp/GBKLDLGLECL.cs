using System;
using LogEngine;
using UnityEngine;

public class GBKLDLGLECL : NNMDFGDHBIO
{
	private BCJCHKGBMGH ANGPGCKJFIB;

	private Action<float> HIJPAEOBNGH;

	public BCJCHKGBMGH CCGGEBOOMEB => ANGPGCKJFIB;

	public void HAFENBDBILN(GameObject GCMJDPMOHGA, string[] CKGOMDHOBGK, Vector3[] NGGJIPMKALB, Camera NKAPEHMHMDB)
	{
		if (CKGOMDHOBGK == null || CKGOMDHOBGK.Length == 0 || CKGOMDHOBGK.Length != NGGJIPMKALB?.Length)
		{
			LoggerHelper.Error("[DarKovMapLoader] LoadDarkZoneWorld failed. Invalid sub scene paths or start positions.");
			return;
		}
		BNCJLICMPKG();
		ANGPGCKJFIB = new BCJCHKGBMGH(PCHOFADHCDA.CAPOIBMIJAF);
		if (HIJPAEOBNGH != null)
		{
			ANGPGCKJFIB.KLBCMLBEECL += HIJPAEOBNGH;
		}
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Scene))
		{
			LoggerHelper.Info("[DarKovMapLoader] Load dynamic world (streaming).");
		}
		ANGPGCKJFIB.JMBKNGKJEBM(GCMJDPMOHGA, CKGOMDHOBGK, NGGJIPMKALB, NKAPEHMHMDB);
	}

	private void BNCJLICMPKG()
	{
		if (ANGPGCKJFIB != null)
		{
			if (HIJPAEOBNGH != null)
			{
				ANGPGCKJFIB.KLBCMLBEECL -= HIJPAEOBNGH;
			}
			ANGPGCKJFIB.GCOIBHGFMOC();
			ANGPGCKJFIB = null;
		}
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		ANGPGCKJFIB?.Update(PHLIBECGKMO);
	}

	public void PMIFEKHMPAD(Action<float> JJKNCOLEFOO)
	{
		HIJPAEOBNGH = (Action<float>)Delegate.Combine(HIJPAEOBNGH, JJKNCOLEFOO);
		if (ANGPGCKJFIB != null)
		{
			ANGPGCKJFIB.KLBCMLBEECL += JJKNCOLEFOO;
		}
	}

	public void BDHNNFEOILM(Action<float> JJKNCOLEFOO)
	{
		HIJPAEOBNGH = (Action<float>)Delegate.Remove(HIJPAEOBNGH, JJKNCOLEFOO);
		if (ANGPGCKJFIB != null)
		{
			ANGPGCKJFIB.KLBCMLBEECL -= JJKNCOLEFOO;
		}
	}

	public override void BIAFEHHDHEF()
	{
		GMHFHBKNDKN();
	}

	private void GMHFHBKNDKN()
	{
		PCHOFADHCDA.CAPOIBMIJAF.BDOIKGFFFLP();
	}

	public override void HFDIIEGCJFF()
	{
		BNCJLICMPKG();
		HIJPAEOBNGH = null;
	}

	public override void DMACILDKJIL()
	{
	}
}
