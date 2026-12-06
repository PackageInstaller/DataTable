using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OHDAEFOCFGE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class APGPHHAGMLC
	{
		public uint BBADBPKMNDA;

		public APGPHHAGMLC()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private uint BBADBPKMNDA;

	private uint PPCFMAFEPEE;

	private List<uint> KIGHOBJFKFG;

	private List<MAGAKHNIOLB> ILGGFPCLDGM = new List<MAGAKHNIOLB>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private SuperGridScrollerController IAKBAKAEOPC;

	private Button ILNKDMJMHFB;

	private RectTransform PFBDMEEJCDN;

	private UIReplaceSkin PHCECPODPJA;

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		MAGAKHNIOLB mAGAKHNIOLB = (MAGAKHNIOLB)(OIAPNLFMIFI.DMLAAAJAFLL = new MAGAKHNIOLB(OIAPNLFMIFI.HEBBAPGFALO));
		mAGAKHNIOLB.KOLPEEPJBNM(OKAIAODDICC);
		ILGGFPCLDGM.Add(mAGAKHNIOLB);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		MHJLIKCPLAK mHJLIKCPLAK = HFKAEGCLGKO.HBECPFFJHJI(BBADBPKMNDA);
		if (mHJLIKCPLAK != null)
		{
			IAEKPLNJEON dataById = LKPKEOCIFAI.DDKOIKDFMCK.GetDataById(mHJLIKCPLAK.OGNPBBFEPAF);
			if (dataById != null)
			{
				KIGHOBJFKFG = new List<uint>(dataById.BJHIGAPDGBP);
				IAKBAKAEOPC.FHFAPLPACHG(KIGHOBJFKFG.Count);
			}
			PPCFMAFEPEE = Singleton<BNDNAEHHCIL>.Instance.CIFKMJHNDMN(BBADBPKMNDA);
			PFBDMEEJCDN.KJKHOEOBEPE(Singleton<BNDNAEHHCIL>.Instance.AKJKJJNNGBA(BBADBPKMNDA));
			HFKAEGCLGKO.MOAOHJCDAOD(mHJLIKCPLAK.IHCHOJFOAAJ, PHCECPODPJA);
		}
	}

	private void IPPHGLHMOEI()
	{
		for (int i = 0; i < ILGGFPCLDGM.Count; i++)
		{
			MAGAKHNIOLB mAGAKHNIOLB = ILGGFPCLDGM.get_Item(i);
			ILGGFPCLDGM.get_Item(i).HHJFKIFEALP(Singleton<BNDNAEHHCIL>.Instance.KJFPMCDKKFP(BBADBPKMNDA, mAGAKHNIOLB.IHCHOJFOAAJ));
		}
		PFBDMEEJCDN.KJKHOEOBEPE(Singleton<BNDNAEHHCIL>.Instance.AKJKJJNNGBA(BBADBPKMNDA));
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (KIGHOBJFKFG == null)
		{
			OBBAHOMKLNP();
		}
		else
		{
			IAKBAKAEOPC.OOBMAFNFHCM();
		}
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(ILNKDMJMHFB).onClick = HBGJHDLBNOI;
		IAKBAKAEOPC.FNDPOPNPFMI = GMEFNBIMCGK;
		IAKBAKAEOPC.PLPAJEHLGFB = LHHHPBKIBJF;
	}

	private void AIMJNFHFIIJ(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO == -1000001)
		{
			HFKAEGCLGKO.ECGBIBIKJPB(BBADBPKMNDA, KGKLCFEOLPC.ReasonSub2Voucher);
			IPPHGLHMOEI();
		}
	}

	public OHDAEFOCFGE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is APGPHHAGMLC aPGPHHAGMLC)
		{
			BBADBPKMNDA = aPGPHHAGMLC.BBADBPKMNDA;
		}
	}

	private void HBGJHDLBNOI(GameObject ILBHDFODPJI)
	{
		Singleton<BNDNAEHHCIL>.Instance.JFLJLBBHHOA(BBADBPKMNDA, AIMJNFHFIIJ);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		IAKBAKAEOPC = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_Rewards");
		ILNKDMJMHFB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_AllReceive");
		PFBDMEEJCDN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AllReceive");
		PHCECPODPJA = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mSkin_Theme");
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(ILNKDMJMHFB).onClick = null;
		IAKBAKAEOPC.FNDPOPNPFMI = null;
		IAKBAKAEOPC.PLPAJEHLGFB = null;
	}

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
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

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is MAGAKHNIOLB mAGAKHNIOLB)
		{
			mAGAKHNIOLB.PKBKGFGNFBL(KIGHOBJFKFG.get_Item(JFDBEBMJNEE), PPCFMAFEPEE);
			mAGAKHNIOLB.HHJFKIFEALP(Singleton<BNDNAEHHCIL>.Instance.KJFPMCDKKFP(BBADBPKMNDA, KIGHOBJFKFG.get_Item(JFDBEBMJNEE)));
		}
	}

	private void OKAIAODDICC(uint IHCHOJFOAAJ)
	{
		Singleton<BNDNAEHHCIL>.Instance.CPGCPLAPIEP(BBADBPKMNDA, IHCHOJFOAAJ, AIMJNFHFIIJ);
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		for (int i = 0; i < ILGGFPCLDGM.Count; i++)
		{
			ILGGFPCLDGM.get_Item(i).MHEEICBDOEE();
		}
		ILGGFPCLDGM.Clear();
		base.FALCDMCOLAO();
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
