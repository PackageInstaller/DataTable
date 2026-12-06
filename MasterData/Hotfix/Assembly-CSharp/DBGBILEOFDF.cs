using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DBGBILEOFDF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class KEMMMEJEIFG
	{
		public uint JBNLGMDCFFI;

		public bool GMGKDDKOFMC;

		public KEMMMEJEIFG()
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

	private uint JBNLGMDCFFI;

	private bool GMGKDDKOFMC;

	private AAINJJBBNDM IAODALOHIHI;

	private List<MPAENJGLFDK> EPBKKELNHHL;

	private static readonly int DPEBNNNHNMB = Animator.StringToHash("Bool");

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private GFButton ABJMCEJEJDP;

	private Button MDOKDHOMPNJ;

	private ScrollListChild FAALMOIFKAC;

	private Text AFJBHFDBAPF;

	private AutoScrollFade CCPNLHKDDHE;

	private Animator MFMGIBHCKHG;

	private Animator IIELBLPBLKC;

	private RectTransform CDJGOMODJAB;

	private Transform HNNFGPNJIAD;

	public DBGBILEOFDF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is KEMMMEJEIFG kEMMMEJEIFG)
		{
			JBNLGMDCFFI = kEMMMEJEIFG.JBNLGMDCFFI;
			GMGKDDKOFMC = kEMMMEJEIFG.GMGKDDKOFMC;
		}
		else
		{
			JBNLGMDCFFI = Singleton<MGAKAMGODCN>.Instance.GCEFELMEABG;
		}
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(ABJMCEJEJDP).onClick = null;
	}

	private void MPCNKJNKGOL()
	{
		IAODALOHIHI = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI);
	}

	private void OFDAMGPAIAG(int JFDBEBMJNEE, MPAENJGLFDK OIAPNLFMIFI)
	{
		NFAJOHLIDOJ dataById = LKPKEOCIFAI.HFEBJCHEMEO.GetDataById(IAODALOHIHI.GKNKONNLLKB[JFDBEBMJNEE]);
		if (dataById != null)
		{
			OIAPNLFMIFI.NEKNJFDNGGJ(dataById.OLNCLMIIDAK);
			OIAPNLFMIFI.AEPOKHAIAAI(dataById.IEELGIJIDAL == 2);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		ABJMCEJEJDP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SwitchMode");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		AFJBHFDBAPF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_HeroProgress");
		CCPNLHKDDHE = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAutoFade_BuffFade");
		MFMGIBHCKHG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_HeroMode");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		CDJGOMODJAB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tip");
		HNNFGPNJIAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransBottom");
	}

	private void JDCDBANLCCB(GameObject PJIBLJBPEAO)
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

	private void ODGDGGOKNED(GameObject PJIBLJBPEAO)
	{
		Singleton<ANLAMDLLMCM>.Instance.NCONGCKJHDI(JBNLGMDCFFI, !Singleton<ANLAMDLLMCM>.Instance.IPBECCCBJOO(JBNLGMDCFFI), (int JENJHNLHGFO) =>
		{
			if (JENJHNLHGFO == -1000001)
			{
				if (Singleton<ANLAMDLLMCM>.Instance.IPBECCCBJOO(JBNLGMDCFFI))
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(654012));
				}
				else
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(654013));
				}
				LNBCLFCJFDD();
			}
		});
	}

	[CompilerGenerated]
	private void FCPMCOOENKL(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO == -1000001)
		{
			if (Singleton<ANLAMDLLMCM>.Instance.IPBECCCBJOO(JBNLGMDCFFI))
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(654012));
			}
			else
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(654013));
			}
			LNBCLFCJFDD();
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		LNBCLFCJFDD();
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		base.FALCDMCOLAO();
	}

	private void LNBCLFCJFDD()
	{
		bool value = Singleton<ANLAMDLLMCM>.Instance.IPBECCCBJOO(JBNLGMDCFFI);
		if (MFMGIBHCKHG != null)
		{
			MFMGIBHCKHG.SetBool(DPEBNNNHNMB, value);
		}
		if (IIELBLPBLKC != null)
		{
			IIELBLPBLKC.SetBool(DPEBNNNHNMB, value);
		}
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(ABJMCEJEJDP).onClick = ODGDGGOKNED;
	}

	private void BECGLGNGOJH()
	{
		EPBKKELNHHL = new List<MPAENJGLFDK>();
		for (int i = 0; i < IAODALOHIHI.GKNKONNLLKB.Count; i++)
		{
			MPAENJGLFDK mPAENJGLFDK = new MPAENJGLFDK(FAALMOIFKAC.JBJILGPFMHJ());
			EPBKKELNHHL.Add(mPAENJGLFDK);
			OFDAMGPAIAG(i, mPAENJGLFDK);
		}
		bool flag = IAODALOHIHI.PAPJDGEPNMB == 4;
		CDJGOMODJAB.KJKHOEOBEPE(flag);
		if (flag)
		{
			AFJBHFDBAPF.text = HOMJKCMHFCE.OEFJKLGKDEC(654008, Singleton<ANLAMDLLMCM>.Instance.HHACCOOMFLK(JBNLGMDCFFI));
		}
		HNNFGPNJIAD.KJKHOEOBEPE(!GMGKDDKOFMC);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MPCNKJNKGOL();
		BECGLGNGOJH();
		BAPLPIKFMKH();
	}
}
