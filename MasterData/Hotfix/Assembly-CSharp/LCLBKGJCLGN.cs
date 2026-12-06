using System;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LCLBKGJCLGN
{
	private LuaBindingNew CHGDHFKLIFB;

	private Image GPCAEFFCAME;

	private GFButton CIFANPMKBKP;

	private GameObject AAFLPOEJELP;

	private Transform CIAGALJFFCJ;

	private Transform IPHPGJDMHCO;

	private RectTransform BLDJJFDKDJN;

	public HOOKCBGHHLC JAJDCPHMGPC;

	private Tuple<uint, int> JGONMKHPPDD;

	public int LEBLNKIAIOG;

	private bool LHMJEHIHHMP;

	public GameObject EHINKEJEODJ => AAFLPOEJELP;

	public void LFOBCGNGCPB()
	{
		if (GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			LHMJEHIHHMP = !LHMJEHIHHMP;
			if (LHMJEHIHHMP)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101146u, JGONMKHPPDD, true);
				return;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(101146u, JGONMKHPPDD, false);
			NKKEJDKGIKJ(LIGNLLAANKI: false);
		}
	}

	public void MHEEICBDOEE()
	{
		CIFANPMKBKP.onClick.RemoveListener(LFOBCGNGCPB);
		UnityEngine.Object.Destroy(AAFLPOEJELP);
	}

	public void PKBKGFGNFBL(HOOKCBGHHLC LKALAAJENMF, int JFDBEBMJNEE)
	{
		if (LKALAAJENMF != null)
		{
			LEBLNKIAIOG = JFDBEBMJNEE;
			JAJDCPHMGPC = LKALAAJENMF;
			FPNPPHIPMGF(JLDANEKNAAH: true);
			HGEAEKIEAMJ(AJNJHLJLDPI: false);
			OJMJFDIHBOD(AJNJHLJLDPI: false);
			JGONMKHPPDD = Tuple.Create(JAJDCPHMGPC.IHCHOJFOAAJ, JFDBEBMJNEE);
			LHMJEHIHHMP = false;
		}
	}

	public void HGEAEKIEAMJ(bool AJNJHLJLDPI)
	{
		CIAGALJFFCJ.gameObject.SetActive(AJNJHLJLDPI);
	}

	public void FPNPPHIPMGF(bool JLDANEKNAAH)
	{
		AAFLPOEJELP.gameObject.SetActive(JLDANEKNAAH);
	}

	public void OJMJFDIHBOD(bool AJNJHLJLDPI)
	{
		IPHPGJDMHCO.gameObject.SetActive(AJNJHLJLDPI);
	}

	private void FBDBFEKKMLF(GameObject BPNAMLNEDMJ)
	{
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC && AAFLPOEJELP.activeSelf)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101146u, JGONMKHPPDD, false);
		}
	}

	public void GHFBIPNAGJM(bool LIGNLLAANKI)
	{
		CIFANPMKBKP.interactable = LIGNLLAANKI;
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

	private void GDFIIIIBNKO(GameObject BPNAMLNEDMJ)
	{
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC && AAFLPOEJELP.activeSelf)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101146u, JGONMKHPPDD, true);
		}
	}

	public LCLBKGJCLGN(Transform NMMILDIJDLE)
	{
		AAFLPOEJELP = UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Btn_ComBatSkillItem_S.prefab", MOAEJIFDJCF: false), NMMILDIJDLE, worldPositionStays: false);
		CHGDHFKLIFB = AAFLPOEJELP.transform.GetComponent<LuaBindingNew>();
		CIAGALJFFCJ = CHGDHFKLIFB.JOKJKBCBJAG("mTranUsed").GetComponent<RectTransform>();
		IPHPGJDMHCO = CHGDHFKLIFB.JOKJKBCBJAG("mTranUsing").GetComponent<RectTransform>();
		CIFANPMKBKP = CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Root").GetComponent<GFButton>();
		BLDJJFDKDJN = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_Sel").GetComponent<RectTransform>();
		CIFANPMKBKP.onClick.AddListener(LFOBCGNGCPB);
		EventTriggerListener.GMBACJEEACH(AAFLPOEJELP).onEnter = GDFIIIIBNKO;
		EventTriggerListener.GMBACJEEACH(AAFLPOEJELP).onExit = FBDBFEKKMLF;
	}
}
