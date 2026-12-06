using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FNIJIECDFFO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private int MMABMKNFHBL;

	private List<KFFHFBDADEM> LKLIPELCHAP;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text LDIMAGLOLCN;

	private Text NNEEANDHHMG;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController COBDOFNIJFN;

	private Image LMOJAIEHJMC;

	private Animator KNLOEPNJDIK;

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void DNBBEIKFFEO()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		COBDOFNIJFN.FNDPOPNPFMI = OBOCMMHNPEF;
		COBDOFNIJFN.PLPAJEHLGFB = FJNIHCNCDCF;
	}

	private void AADJEAOHGKA(int JFDBEBMJNEE, CEJMNIIBLGD DMLAAAJAFLL)
	{
		LoopGridViewItem loopGridViewItem = COBDOFNIJFN.LKJODPPBHEN(MMABMKNFHBL);
		if (loopGridViewItem != null)
		{
			(loopGridViewItem.DMLAAAJAFLL as CEJMNIIBLGD).NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		MMABMKNFHBL = JFDBEBMJNEE;
		DMLAAAJAFLL.NKKEJDKGIKJ(GFDABLKFBKG: true);
		KNLOEPNJDIK.SetTrigger("Switch");
		BKFLFIKNFCG();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DNBBEIKFFEO();
		LKLIPELCHAP = Singleton<IKLGPGLPCHM>.Instance.PLOIDMEDILC();
		MMABMKNFHBL = 0;
	}

	private void FJNIHCNCDCF(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is CEJMNIIBLGD cEJMNIIBLGD)
		{
			KFFHFBDADEM dMLAAAJAFLL = LKLIPELCHAP.get_Item(JFDBEBMJNEE);
			cEJMNIIBLGD.PKBKGFGNFBL(JFDBEBMJNEE, dMLAAAJAFLL, AADJEAOHGKA);
			cEJMNIIBLGD.NKKEJDKGIKJ(JFDBEBMJNEE == MMABMKNFHBL);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		NNEEANDHHMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextInfo");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		COBDOFNIJFN = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpFunctionList");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BKFLFIKNFCG();
		COBDOFNIJFN.NDHGHLJMJKB = LKLIPELCHAP.Count;
		COBDOFNIJFN.OOBMAFNFHCM();
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void OBOCMMHNPEF(LoopGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DMLAAAJAFLL = new CEJMNIIBLGD(OIAPNLFMIFI.HEBBAPGFALO);
	}

	public FNIJIECDFFO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private void BKFLFIKNFCG()
	{
		KFFHFBDADEM kFFHFBDADEM = LKLIPELCHAP.get_Item(MMABMKNFHBL);
		if (kFFHFBDADEM != null)
		{
			AIDOIOPOLOD dataById = LKPKEOCIFAI.FJHDBJPCAKL.GetDataById(kFFHFBDADEM.LLKLNEIEIJE);
			LDIMAGLOLCN.text = dataById.EDNDKJEHOFC.EFBNCCHMFCE;
			NNEEANDHHMG.text = dataById.BFMLOLHOLPC.EFBNCCHMFCE;
			LMOJAIEHJMC.sprite = APCFNMEIDEM.HKAOKHNKAIE(dataById.PAAGKCEAOCH);
		}
	}
}
