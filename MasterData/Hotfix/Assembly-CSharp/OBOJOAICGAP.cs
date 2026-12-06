using System;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OBOJOAICGAP
{
	private LuaBindingNew CHGDHFKLIFB;

	private Image GPCAEFFCAME;

	private GFButton CIFANPMKBKP;

	private GameObject EHINKEJEODJ;

	private Transform CIAGALJFFCJ;

	private Transform IPHPGJDMHCO;

	private RectTransform BLDJJFDKDJN;

	public HOOKCBGHHLC JAJDCPHMGPC;

	private Tuple<uint, int> JGONMKHPPDD;

	public int LEBLNKIAIOG;

	private bool LHMJEHIHHMP;

	private void GDFIIIIBNKO(GameObject BPNAMLNEDMJ)
	{
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC && EHINKEJEODJ.activeSelf)
		{
			NKKEJDKGIKJ(LIGNLLAANKI: true);
			Singleton<MessageSystemEx>.Instance.SendMessage(101134u, JGONMKHPPDD, true);
		}
	}

	public void NKKEJDKGIKJ(bool LIGNLLAANKI)
	{
		if (GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			LHMJEHIHHMP = LIGNLLAANKI;
			if (LIGNLLAANKI)
			{
				CIFANPMKBKP.Select();
			}
			else
			{
				CIFANPMKBKP.interactable = true;
			}
			BLDJJFDKDJN.gameObject.SetActive(LIGNLLAANKI);
		}
	}

	public void CDKPFJILDNC()
	{
		FPNPPHIPMGF(JLDANEKNAAH: true);
		HGEAEKIEAMJ(AJNJHLJLDPI: false);
		OJMJFDIHBOD(AJNJHLJLDPI: false);
		GPCAEFFCAME.gameObject.SetActive(value: false);
	}

	public void FPNPPHIPMGF(bool JLDANEKNAAH)
	{
		EHINKEJEODJ.gameObject.SetActive(JLDANEKNAAH);
	}

	public void PKBKGFGNFBL(HOOKCBGHHLC LKALAAJENMF, int JFDBEBMJNEE)
	{
		if (LKALAAJENMF != null)
		{
			LEBLNKIAIOG = JFDBEBMJNEE;
			JAJDCPHMGPC = LKALAAJENMF;
			if (!string.IsNullOrEmpty(LKALAAJENMF.HJANMMINPGN))
			{
				GPCAEFFCAME.sprite = APCFNMEIDEM.FJJMIHIFIEA(LKALAAJENMF.HJANMMINPGN);
				GPCAEFFCAME.gameObject.SetActive(value: true);
				FPNPPHIPMGF(JLDANEKNAAH: true);
			}
			else
			{
				FPNPPHIPMGF(JLDANEKNAAH: false);
			}
			HGEAEKIEAMJ(AJNJHLJLDPI: false);
			OJMJFDIHBOD(AJNJHLJLDPI: false);
			JGONMKHPPDD = Tuple.Create(JAJDCPHMGPC.IHCHOJFOAAJ, JFDBEBMJNEE);
		}
	}

	private void FBDBFEKKMLF(GameObject BPNAMLNEDMJ)
	{
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC && EHINKEJEODJ.activeSelf)
		{
			NKKEJDKGIKJ(LIGNLLAANKI: false);
			Singleton<MessageSystemEx>.Instance.SendMessage(101134u, JGONMKHPPDD, false);
		}
	}

	public void GHFBIPNAGJM(bool LIGNLLAANKI)
	{
		CIFANPMKBKP.interactable = LIGNLLAANKI;
	}

	public void HGEAEKIEAMJ(bool AJNJHLJLDPI)
	{
		CIAGALJFFCJ.gameObject.SetActive(AJNJHLJLDPI);
	}

	public void LFOBCGNGCPB()
	{
		if (GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			LHMJEHIHHMP = !LHMJEHIHHMP;
			if (LHMJEHIHHMP)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101134u, JGONMKHPPDD, true);
				return;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(101134u, JGONMKHPPDD, false);
			NKKEJDKGIKJ(LIGNLLAANKI: false);
		}
	}

	public OBOJOAICGAP(Transform NMMILDIJDLE)
	{
		EHINKEJEODJ = UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Btn_ComBatSkillItem.prefab", MOAEJIFDJCF: false), NMMILDIJDLE, worldPositionStays: false);
		CHGDHFKLIFB = EHINKEJEODJ.transform.GetComponent<LuaBindingNew>();
		GPCAEFFCAME = CHGDHFKLIFB.JOKJKBCBJAG("mIcon").GetComponent<Image>();
		CIAGALJFFCJ = CHGDHFKLIFB.JOKJKBCBJAG("mTranUsed").GetComponent<RectTransform>();
		IPHPGJDMHCO = CHGDHFKLIFB.JOKJKBCBJAG("mTranUsing").GetComponent<RectTransform>();
		CIFANPMKBKP = CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Root").GetComponent<GFButton>();
		BLDJJFDKDJN = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_Sel").GetComponent<RectTransform>();
		CIFANPMKBKP.onClick.AddListener(LFOBCGNGCPB);
		EventTriggerListener.GMBACJEEACH(EHINKEJEODJ).onEnter = GDFIIIIBNKO;
		EventTriggerListener.GMBACJEEACH(EHINKEJEODJ).onExit = FBDBFEKKMLF;
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(EHINKEJEODJ);
	}

	public void OJMJFDIHBOD(bool AJNJHLJLDPI)
	{
		IPHPGJDMHCO.gameObject.SetActive(AJNJHLJLDPI);
	}
}
