using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PDEAFPOPEHD
{
	public uint DLLNHEHNJLO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform HDNOCBKKKCH;

	private Text DCLHIBHKHKB;

	private GFButton PKGGHELKPNM;

	private RectTransform DLKGNKNFGEA;

	private RectTransform NGAHDLCHJLE;

	private GFButton BHMBNPHKLKN;

	private Animator EOBHELMIIEL;

	public string IKGGLHFGFJJ()
	{
		System.Random random = new System.Random();
		int num = random.Next(100, 999);
		int num2 = random.Next(100, 999);
		return string.Format("%d-%d", num, num2);
	}

	public void MHCBHMHCEJC(uint IHCHOJFOAAJ, string LOFOELMBDBM)
	{
		if (!string.IsNullOrEmpty(LOFOELMBDBM))
		{
			DLLNHEHNJLO = IHCHOJFOAAJ;
			DCLHIBHKHKB.text = LOFOELMBDBM;
			HNPDKPBBNJF.BOCNBCKMHOI(IIOABMACGMK, ECACABAAFDJ: true);
		}
		else
		{
			HNPDKPBBNJF.BOCNBCKMHOI(IIOABMACGMK, ECACABAAFDJ: false);
		}
	}

	public void GJAAJCJAKJJ(int IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ > 0)
		{
			HNPDKPBBNJF.BOCNBCKMHOI(DLKGNKNFGEA, !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB((uint)IHCHOJFOAAJ));
		}
	}

	public void APHONHMEMJG(bool JJBLGHEKMCD)
	{
		BHMBNPHKLKN.interactable = !JJBLGHEKMCD;
		EOBHELMIIEL.ResetTrigger("Highlighted");
		EOBHELMIIEL.ResetTrigger("Normal");
		if (!JJBLGHEKMCD && EOBHELMIIEL != null)
		{
			EOBHELMIIEL.SetTrigger("Normal");
		}
	}

	public void JOPOBCPDHCB(ButtonEventTriggerListener.KLCLKGNOJHB LBMGENDDBAI)
	{
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = LBMGENDDBAI;
	}

	public void MHEEICBDOEE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = null;
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void LIECKMJFODD(bool KNFEIEGADEF)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(HDNOCBKKKCH, KNFEIEGADEF);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		PKGGHELKPNM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ComTab1ItemV2");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
	}

	public PDEAFPOPEHD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
