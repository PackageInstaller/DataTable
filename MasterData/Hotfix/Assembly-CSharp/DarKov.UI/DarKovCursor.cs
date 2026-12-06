using MICASDK;
using UnityEngine;

namespace DarKov.UI;

public static class DarKovCursor
{
	public static bool JJPGKHPLPDF;

	private static bool? LPEJANLCMKC;

	public static bool OFLINBOAMAL
	{
		get
		{
			if (!Application.isEditor)
			{
				if (GameRoot.Instance != null)
				{
					return GameRoot.Instance.PlatformType == PlatformSetting.PlatformType.WIN;
				}
				return false;
			}
			return true;
		}
	}

	public static bool NFPCBJLKFBL => LPEJANLCMKC ?? false;

	private static void KHHAIAPMDAF(bool KGLHBNLBMMA)
	{
		LPEJANLCMKC = KGLHBNLBMMA;
		if (OFLINBOAMAL)
		{
			bool num = LBKIEKEGODH.KAKGOBDGHCI() | KGLHBNLBMMA;
			Cursor.lockState = ((!num) ? CursorLockMode.Confined : CursorLockMode.None);
			Cursor.visible = num;
		}
		if (JJPGKHPLPDF)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.UI);
		}
	}

	private static void ILLFEOLKPON(bool KFOLAJBBDIA)
	{
		if (!KFOLAJBBDIA || !OFLINBOAMAL || !LPEJANLCMKC.HasValue)
		{
			return;
		}
		int num;
		int lockState;
		if (!LBKIEKEGODH.KAKGOBDGHCI())
		{
			num = (LPEJANLCMKC.Value ? 1 : 0);
			if (num == 0)
			{
				lockState = 2;
				goto IL_0032;
			}
		}
		else
		{
			num = 1;
		}
		lockState = 0;
		goto IL_0032;
		IL_0032:
		Cursor.lockState = (CursorLockMode)lockState;
		Cursor.visible = (byte)num != 0;
		if (JJPGKHPLPDF)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.UI);
		}
	}

	public static void OCFCFLOIGBC(object AGFOOEIJDHF, HKELMGOHKCH DCNCKLOKFJM)
	{
		GKOADLMBFME gKOADLMBFME = PHLALMOHEID.NJDAHKKCOKB?.GNFKCACBMDO;
		if (gKOADLMBFME != null)
		{
			gKOADLMBFME.OCFCFLOIGBC(AGFOOEIJDHF, DCNCKLOKFJM);
		}
		else
		{
			GKOADLMBFME.CAMHBHIJANK(AGFOOEIJDHF, DCNCKLOKFJM);
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void HookApplicationFocus()
	{
		Application.focusChanged -= ILLFEOLKPON;
		Application.focusChanged += ILLFEOLKPON;
	}

	public static void DPFEIGDGFFM(object AGFOOEIJDHF)
	{
		GKOADLMBFME gKOADLMBFME = PHLALMOHEID.NJDAHKKCOKB?.GNFKCACBMDO;
		if (gKOADLMBFME != null)
		{
			gKOADLMBFME.DPFEIGDGFFM(AGFOOEIJDHF);
		}
		else
		{
			GKOADLMBFME.KHBAFBKBHAH(AGFOOEIJDHF);
		}
	}

	public static void BNMIMODLHDJ()
	{
		KHHAIAPMDAF(KGLHBNLBMMA: false);
	}

	public static void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		KHHAIAPMDAF(KGLHBNLBMMA);
	}

	public static void FJCKNDEFDKB()
	{
		KHHAIAPMDAF(KGLHBNLBMMA: true);
	}

	public static void KFIENJDNPJB(Vector2 HBNPAMGDNCB)
	{
		PHLALMOHEID.NJDAHKKCOKB?.GNFKCACBMDO?.IMHJOPIMPGF(HBNPAMGDNCB);
	}
}
