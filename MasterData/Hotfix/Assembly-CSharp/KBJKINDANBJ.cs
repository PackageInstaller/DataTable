using System;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KBJKINDANBJ
{
	private uint NAJIIMOICOE;

	private uint BOMMPOGHGMC;

	private Action DALNIJFAHFB;

	private JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP EGMLJPAGJED = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Motorcycle;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	private RectTransform HDNOCBKKKCH;

	private void CJCNLDHHCFA(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_0006: ldloca 26 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: stloc 89 (out-of-bounds)*/;
		if (checked((ulong)/*Error near IL_000d: Stack underflow*/) == 0L)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	[CompilerGenerated]
	private bool PLKLIBGBPBD(uint HNPMAKOFEGO)
	{
		if (LKPKEOCIFAI.OFJBAELPLDF.GetDataById(HNPMAKOFEGO).JBNHCMFEPCG == NAJIIMOICOE)
		{
			return Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(EGMLJPAGJED, HNPMAKOFEGO) == PNJFNFMIEAA.CanReceive;
		}
		return false;
	}

	public void PKBKGFGNFBL(uint NAJIIMOICOE, uint BOMMPOGHGMC, bool GFDABLKFBKG, Action DALNIJFAHFB)
	{
		this.NAJIIMOICOE = NAJIIMOICOE;
		this.BOMMPOGHGMC = BOMMPOGHGMC;
		this.DALNIJFAHFB = DALNIJFAHFB;
		PLJKGHBCCNC dataById = LKPKEOCIFAI.JJHGCBJDOEL.GetDataById(NAJIIMOICOE);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.GFMKHIGMOAG);
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
		NJKKMLMHDIL();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public KBJKINDANBJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = CJCNLDHHCFA;
	}

	[CompilerGenerated]
	private bool NGMFFOIFELE(uint HNPMAKOFEGO)
	{
		if (LKPKEOCIFAI.OFJBAELPLDF.GetDataById(HNPMAKOFEGO).JBNHCMFEPCG == NAJIIMOICOE)
		{
			return Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(EGMLJPAGJED, HNPMAKOFEGO) == PNJFNFMIEAA.NotComplete;
		}
		return false;
	}

	private void NJKKMLMHDIL()
	{
		JEMBNDDLNME dataById = LKPKEOCIFAI.NLNNLDNOOAC.GetDataById(BOMMPOGHGMC);
		if (dataById != null)
		{
			uint num = dataById.BJHIGAPDGBP.FirstOrDefault((uint HNPMAKOFEGO) => LKPKEOCIFAI.OFJBAELPLDF.GetDataById(HNPMAKOFEGO).JBNHCMFEPCG == NAJIIMOICOE && Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(EGMLJPAGJED, HNPMAKOFEGO) == PNJFNFMIEAA.CanReceive);
			HDNOCBKKKCH.KJKHOEOBEPE(num != 0);
			uint num2 = dataById.BJHIGAPDGBP.FirstOrDefault((uint HNPMAKOFEGO) => LKPKEOCIFAI.OFJBAELPLDF.GetDataById(HNPMAKOFEGO).JBNHCMFEPCG == NAJIIMOICOE && Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(EGMLJPAGJED, HNPMAKOFEGO) == PNJFNFMIEAA.NotComplete);
			KNLOEPNJDIK.SetBool("Finished", num2 == 0 && num == 0);
		}
	}

	public void GGLDDBIDDID(uint OIALAHJEHLH, bool GFDABLKFBKG, Action DALNIJFAHFB)
	{
		this.DALNIJFAHFB = DALNIJFAHFB;
		switch (OIALAHJEHLH)
		{
		case 0u:
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(530013);
			break;
		case 1u:
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(530014);
			break;
		}
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
		HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void KMFLKEDKBHN()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_0006: ldloca 26 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: stloc 89 (out-of-bounds)*/;
		if (checked((ulong)/*Error near IL_000d: Stack underflow*/) == 0L)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}
}
