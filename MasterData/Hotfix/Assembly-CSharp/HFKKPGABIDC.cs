using System;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HFKKPGABIDC
{
	private uint NAJIIMOICOE;

	private uint BOMMPOGHGMC;

	private Action DALNIJFAHFB;

	private JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP EGMLJPAGJED = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.TpsShoot;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KBADMONMIGD;

	private Text DCLHIBHKHKB;

	private GFButton FFMKONOGMHJ;

	private RectTransform HCCCMKBBEIF;

	private RectTransform PJDDKBPFDHA;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KBADMONMIGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextNum");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		PJDDKBPFDHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFinish");
	}

	public HFKKPGABIDC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = CJCNLDHHCFA;
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(uint NAJIIMOICOE, uint BOMMPOGHGMC, bool GFDABLKFBKG, Action DALNIJFAHFB)
	{
		this.NAJIIMOICOE = NAJIIMOICOE;
		this.BOMMPOGHGMC = BOMMPOGHGMC;
		this.DALNIJFAHFB = DALNIJFAHFB;
		ECBFEHIABAI dataById = LKPKEOCIFAI.DJGPGMNNKOB.GetDataById(NAJIIMOICOE);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.GFMKHIGMOAG);
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
		NJKKMLMHDIL();
	}

	public void GGLDDBIDDID(int OIALAHJEHLH, Action DALNIJFAHFB)
	{
		this.DALNIJFAHFB = DALNIJFAHFB;
		switch (OIALAHJEHLH)
		{
		case 0:
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(410506);
			break;
		case 1:
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(410507);
			break;
		}
		HCCCMKBBEIF.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void KMFLKEDKBHN()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCD*/;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private bool NGMFFOIFELE(uint HNPMAKOFEGO)
	{
		if (LKPKEOCIFAI.MJJKMLOKKGN.GetDataById(HNPMAKOFEGO).JBNHCMFEPCG == NAJIIMOICOE)
		{
			return Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(EGMLJPAGJED, HNPMAKOFEGO) == PNJFNFMIEAA.NotComplete;
		}
		return false;
	}

	[CompilerGenerated]
	private bool PLKLIBGBPBD(uint HNPMAKOFEGO)
	{
		if (LKPKEOCIFAI.MJJKMLOKKGN.GetDataById(HNPMAKOFEGO).JBNHCMFEPCG == NAJIIMOICOE)
		{
			return Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(EGMLJPAGJED, HNPMAKOFEGO) == PNJFNFMIEAA.CanReceive;
		}
		return false;
	}

	private void CJCNLDHHCFA(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCD*/;
	}

	private void NJKKMLMHDIL()
	{
		FNGNEGKDHFF dataById = LKPKEOCIFAI.DFFIBKLMPDK.GetDataById(BOMMPOGHGMC);
		uint num = dataById.BJHIGAPDGBP.FirstOrDefault((uint HNPMAKOFEGO) => LKPKEOCIFAI.MJJKMLOKKGN.GetDataById(HNPMAKOFEGO).JBNHCMFEPCG == NAJIIMOICOE && Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(EGMLJPAGJED, HNPMAKOFEGO) == PNJFNFMIEAA.CanReceive);
		HCCCMKBBEIF.KJKHOEOBEPE(num != 0);
		uint num2 = dataById.BJHIGAPDGBP.FirstOrDefault((uint HNPMAKOFEGO) => LKPKEOCIFAI.MJJKMLOKKGN.GetDataById(HNPMAKOFEGO).JBNHCMFEPCG == NAJIIMOICOE && Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(EGMLJPAGJED, HNPMAKOFEGO) == PNJFNFMIEAA.NotComplete);
		PJDDKBPFDHA.KJKHOEOBEPE(num2 == 0 && num == 0);
	}
}
