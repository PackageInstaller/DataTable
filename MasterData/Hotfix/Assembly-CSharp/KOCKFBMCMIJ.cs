using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KOCKFBMCMIJ
{
	private LuaBindingNew CHGDHFKLIFB;

	private Image GPCAEFFCAME;

	public GameObject EHINKEJEODJ;

	private Transform CIAGALJFFCJ;

	private Transform IPHPGJDMHCO;

	private Transform ALAIKFPEFCP;

	public HOOKCBGHHLC JAJDCPHMGPC;

	private Tuple<uint, int> JGONMKHPPDD;

	public int LEBLNKIAIOG = -1;

	private bool LHMJEHIHHMP;

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(EHINKEJEODJ);
	}

	public void PKBKGFGNFBL(HOOKCBGHHLC LKALAAJENMF, int JFDBEBMJNEE, bool BBBHHFHPGEK = false)
	{
		if (LKALAAJENMF == null)
		{
			return;
		}
		int fHHHHHIMABG = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.NLCEOGLCJCH;
		LEBLNKIAIOG = JFDBEBMJNEE;
		JAJDCPHMGPC = LKALAAJENMF;
		if (!BBBHHFHPGEK)
		{
			if (!string.IsNullOrEmpty(LKALAAJENMF.HJANMMINPGN))
			{
				GPCAEFFCAME.sprite = APCFNMEIDEM.FJJMIHIFIEA(LKALAAJENMF.OOIALDOLBOF(new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, 0)));
				FPNPPHIPMGF(JLDANEKNAAH: true);
			}
			else
			{
				FPNPPHIPMGF(JLDANEKNAAH: false);
			}
		}
		else
		{
			string dODKGCADFJN = "Assets/_UI/UIRes/Sprites/CombatMain/Icon_CombtSkill_Speed.png";
			GPCAEFFCAME.sprite = APCFNMEIDEM.FMDKIMCMDMB(dODKGCADFJN);
			FPNPPHIPMGF(JLDANEKNAAH: true);
		}
		HGEAEKIEAMJ(AJNJHLJLDPI: false);
		OJMJFDIHBOD(AJNJHLJLDPI: false);
		JGONMKHPPDD = Tuple.Create(JAJDCPHMGPC.IHCHOJFOAAJ, JFDBEBMJNEE);
	}

	public void OJMJFDIHBOD(bool AJNJHLJLDPI)
	{
		IPHPGJDMHCO.gameObject.SetActive(AJNJHLJLDPI);
	}

	public void HGEAEKIEAMJ(bool AJNJHLJLDPI)
	{
		CIAGALJFFCJ.gameObject.SetActive(AJNJHLJLDPI);
	}

	public void CDKPFJILDNC()
	{
		LEBLNKIAIOG = -1;
		FPNPPHIPMGF(JLDANEKNAAH: false);
		HGEAEKIEAMJ(AJNJHLJLDPI: false);
		OJMJFDIHBOD(AJNJHLJLDPI: false);
	}

	public void FPNPPHIPMGF(bool JLDANEKNAAH, bool GJNONNLBMBE = false)
	{
		GPCAEFFCAME.gameObject.SetActive(JLDANEKNAAH);
		ALAIKFPEFCP.gameObject.SetActive(!JLDANEKNAAH);
		if (GJNONNLBMBE)
		{
			if (EHINKEJEODJ.gameObject.activeSelf != JLDANEKNAAH)
			{
				EHINKEJEODJ.gameObject.SetActive(JLDANEKNAAH);
			}
		}
		else
		{
			EHINKEJEODJ.gameObject.SetActive(value: true);
		}
	}

	public KOCKFBMCMIJ(Transform NMMILDIJDLE, Transform PNGFJOHJAFP)
	{
		EHINKEJEODJ = UnityEngine.Object.Instantiate(PNGFJOHJAFP.gameObject, NMMILDIJDLE, worldPositionStays: false);
		CHGDHFKLIFB = EHINKEJEODJ.transform.GetComponent<LuaBindingNew>();
		GPCAEFFCAME = CHGDHFKLIFB.JOKJKBCBJAG("mIcon").GetComponent<Image>();
		CIAGALJFFCJ = CHGDHFKLIFB.JOKJKBCBJAG("mTranUsed").GetComponent<RectTransform>();
		IPHPGJDMHCO = CHGDHFKLIFB.JOKJKBCBJAG("mTranUsing").GetComponent<RectTransform>();
		ALAIKFPEFCP = CHGDHFKLIFB.JOKJKBCBJAG("mTransNo").GetComponent<RectTransform>();
	}

	public void NKKEJDKGIKJ(bool LIGNLLAANKI)
	{
		if (GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			LHMJEHIHHMP = LIGNLLAANKI;
		}
	}

	public void GHFBIPNAGJM(bool LIGNLLAANKI)
	{
	}
}
