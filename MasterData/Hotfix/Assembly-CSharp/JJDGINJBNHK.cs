using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JJDGINJBNHK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public const uint AEHOAHALODO = 25u;

	public const uint EKIIACNJKHG = 2u;

	private uint GLMHFKJLMDP;

	private EOICOPLMKAL HFFBNOLPGEK;

	private bool ANFCKNEGCKE;

	private ECNEDKABFBK KJHPONFOLKO;

	private MDOAIMLBOHO BKHCDPDIDHA;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DOHKOIPADPK;

	private Text IIGHIFGANLL;

	private Text NEGBCJDOLOE;

	private Button NLHEFBAELJH;

	private RectTransform LPEKGKCAJMB;

	private RectTransform MHHJPDOKIHI;

	private Button DBBKKHGINEH;

	private Button DCKPLANBEOG;

	private SmoothMask LGPCELBHFMK;

	private Button MKFMPMFFOLA;

	private RectTransform DDKJEHBNIIB;

	private CanvasGroup PAFEGIPLCBN;

	private Animator EOBHELMIIEL;

	private Button BCLCMAONDHL;

	private Button CIFELFPGJHH;

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		FPOPEBHMMBM();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DOHKOIPADPK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextChrName");
		IIGHIFGANLL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextNow");
		NEGBCJDOLOE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextMax");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		LPEKGKCAJMB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTrain");
		MHHJPDOKIHI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBreak");
		DBBKKHGINEH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_LeftArrow");
		DCKPLANBEOG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RightArrow");
		LGPCELBHFMK = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSmoothMask_Exp");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		PAFEGIPLCBN = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Root");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		BCLCMAONDHL = EBPOFLJGDIC.GMBACJEEACH<Button>("mPs_LeftArrow");
		CIFELFPGJHH = EBPOFLJGDIC.GMBACJEEACH<Button>("mPsRightArrow");
	}

	protected override void HEKGDJBHLCE()
	{
		if (HFFBNOLPGEK != null && HFFBNOLPGEK.JJDBINEHHEK == HFFBNOLPGEK.LNAPAONAFNB)
		{
			BKHCDPDIDHA.NICECAHCJLA();
		}
		else
		{
			KJHPONFOLKO.JBGBFBDDKBI();
		}
	}

	protected override void CGECMKLPJAO()
	{
		if (Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD)
		{
			if (KJHPONFOLKO.NFPCBJLKFBL())
			{
				KJHPONFOLKO.JBGBFBDDKBI();
			}
			else if (BKHCDPDIDHA.NFPCBJLKFBL())
			{
				BKHCDPDIDHA.NICECAHCJLA();
			}
		}
	}

	[CompilerGenerated]
	private void JHFGNHAKHEN()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (47 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		FPOPEBHMMBM();
	}

	protected override float JOAAKFCOFED()
	{
		if (LHDBHFGNLEJ == BJKMCPFBHCH.None)
		{
			return BarrackHelper.JPLAOKPLEJF.KLFHBMENDAD(BKKAJGFFAHG.OverviewToUpgrade);
		}
		return 0.01f;
	}

	private void NNHIIEKMBGE(GameObject PJIBLJBPEAO)
	{
		if (!KJHPONFOLKO.NCHMMOFLNFG() && !BKHCDPDIDHA.NCHMMOFLNFG() && !ANFCKNEGCKE)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrRangePanelV3);
			BarrackHelper.JNODPEICECO.BCFEMHBMJDO("BarrackIdle");
			BarrackHelper.JPLAOKPLEJF.DECCGFMOFKA(BKKAJGFFAHG.UpgradeToOverview);
		}
	}

	[CompilerGenerated]
	private void JMFCFKMFEAK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (47 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	private void PKBKGFGNFBL(uint IHCHOJFOAAJ)
	{
		GLMHFKJLMDP = IHCHOJFOAAJ;
		HFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		KJHPONFOLKO.PKBKGFGNFBL(HFFBNOLPGEK);
		BKHCDPDIDHA.PKBKGFGNFBL(HFFBNOLPGEK);
	}

	private void LCNCNAFCIDF()
	{
		HKOLINKKINI.FGCNFDHGHBN(EANLGNOHIBE, () =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (47 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		});
	}

	public JJDGINJBNHK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			GLMHFKJLMDP = Convert.ToUInt32(BLBAOLKJKLI.CEGOMBCLFEM);
		}
	}

	private void OKMHCNGJLJA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB2*/;
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		ANFCKNEGCKE = true;
		BarrackHelper.JNODPEICECO.BCFEMHBMJDO("BarrackIdle");
		Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
	}

	public void EDLGKFPBLLK()
	{
		PANFNJKLBMM(KGLHBNLBMMA: true);
	}

	protected override float GOHGCLHMAKJ()
	{
		if (ANFCKNEGCKE)
		{
			return 0f;
		}
		return BarrackHelper.JPLAOKPLEJF.KLFHBMENDAD(BKKAJGFFAHG.UpgradeToOverview);
	}

	private void AJNMOEOAKHG()
	{
		if (HFFBNOLPGEK != null)
		{
			DOHKOIPADPK.text = HFFBNOLPGEK.KHPNDKKKENF.LOFOELMBDBM.EFBNCCHMFCE;
			IIGHIFGANLL.text = HFFBNOLPGEK.CBLHHMLLKCE.ToString();
			NEGBCJDOLOE.text = "/" + HFFBNOLPGEK.LNAPAONAFNB;
		}
	}

	private void FPOPEBHMMBM()
	{
		PJOKPBJCEIJ.AGLCFCFLHEA();
		ANFCKNEGCKE = false;
		BKHCDPDIDHA.FCHGPGONDMM(KGLHBNLBMMA: false);
		KJHPONFOLKO.FCHGPGONDMM(KGLHBNLBMMA: false);
		if (HFFBNOLPGEK.JJDBINEHHEK == HFFBNOLPGEK.LNAPAONAFNB)
		{
			BKHCDPDIDHA.FCHGPGONDMM(KGLHBNLBMMA: true);
		}
		else
		{
			KJHPONFOLKO.FCHGPGONDMM(KGLHBNLBMMA: true);
		}
		if (HFFBNOLPGEK.JJDBINEHHEK == HFFBNOLPGEK.LNAPAONAFNB)
		{
			DNBMAADLBOI dataById = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(HFFBNOLPGEK.JJDBINEHHEK);
			LGPCELBHFMK.FillAmount = (float)HFFBNOLPGEK.LDGIGHCJCIM / (float)dataById.LDGIGHCJCIM;
		}
		else
		{
			DNBMAADLBOI dataById2 = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(HFFBNOLPGEK.JJDBINEHHEK + 1);
			LGPCELBHFMK.FillAmount = (float)HFFBNOLPGEK.LDGIGHCJCIM / (float)dataById2.LDGIGHCJCIM;
		}
		AJNMOEOAKHG();
		DPPHFHNAHEE();
	}

	private void PANFNJKLBMM(bool KGLHBNLBMMA)
	{
		PAFEGIPLCBN.alpha = (KGLHBNLBMMA ? 1 : 0);
		PAFEGIPLCBN.blocksRaycasts = KGLHBNLBMMA;
		FCHGPGONDMM(KGLHBNLBMMA);
	}

	private void ABKMCNNFGFD(PAKFDMOIIFN BPHHALPPCME)
	{
		BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.FJCKNDEFDKB(KGLHBNLBMMA: true);
		BarrackHelper.JNODPEICECO.BCFEMHBMJDO("BarrackIdle");
		BarrackHelper.JNODPEICECO.OMKLOEPJDKP();
	}

	private void CCPAPKGJGFM(GameObject PJIBLJBPEAO)
	{
		if (Singleton<JPNCPBHPNLA>.Instance.BPOOIOBJPLL > 1)
		{
			EOICOPLMKAL eOICOPLMKAL = EMLDMEGCMJF(GLMHFKJLMDP, GNNMPHMIFFF: false, 1, Singleton<JPNCPBHPNLA>.Instance.BPOOIOBJPLL);
			if (eOICOPLMKAL != null && eOICOPLMKAL.OMPKIALFHKL != GLMHFKJLMDP)
			{
				EOBHELMIIEL.SetTrigger("Previous");
				Singleton<KPAPOJAFCEN>.Instance.CCJIGFFJDJF = false;
				BarrackHelper.JNODPEICECO.CDODJDILIDJ(eOICOPLMKAL, ABKMCNNFGFD);
				PKBKGFGNFBL(eOICOPLMKAL.OMPKIALFHKL);
				FPOPEBHMMBM();
			}
		}
	}

	private void JGOBEBNKAGB()
	{
		HKOLINKKINI.FGCNFDHGHBN(EANLGNOHIBE, () =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (47 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		});
	}

	private EOICOPLMKAL EMLDMEGCMJF(uint BEPJLBIHMAF, bool GNNMPHMIFFF, int PKCIHENFAAB, int DPCOBHGEEII)
	{
		if (PKCIHENFAAB > DPCOBHGEEII)
		{
			return null;
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.DFGCLCEBKAC(BEPJLBIHMAF, GNNMPHMIFFF);
		if (Singleton<JPNCPBHPNLA>.Instance.OCPCPAPOHFG(eOICOPLMKAL) || eOICOPLMKAL.JDIGKDIDPMG)
		{
			return EMLDMEGCMJF(eOICOPLMKAL.OMPKIALFHKL, GNNMPHMIFFF, PKCIHENFAAB + 1, DPCOBHGEEII);
		}
		if (eOICOPLMKAL.IHCHOJFOAAJ == GLMHFKJLMDP)
		{
			return null;
		}
		return eOICOPLMKAL;
	}

	private void DPPHFHNAHEE()
	{
		EOICOPLMKAL eOICOPLMKAL = EMLDMEGCMJF(GLMHFKJLMDP, GNNMPHMIFFF: true, 1, Singleton<JPNCPBHPNLA>.Instance.BPOOIOBJPLL);
		DCKPLANBEOG.EJIOKCJNFOL(eOICOPLMKAL != null);
		DBBKKHGINEH.EJIOKCJNFOL(eOICOPLMKAL != null);
	}

	private void CNHAJLFHDOG(GameObject PJIBLJBPEAO)
	{
		if (Singleton<JPNCPBHPNLA>.Instance.BPOOIOBJPLL > 1)
		{
			EOICOPLMKAL eOICOPLMKAL = EMLDMEGCMJF(GLMHFKJLMDP, GNNMPHMIFFF: true, 1, Singleton<JPNCPBHPNLA>.Instance.BPOOIOBJPLL);
			if (eOICOPLMKAL != null && eOICOPLMKAL.OMPKIALFHKL != GLMHFKJLMDP)
			{
				EOBHELMIIEL.SetTrigger("Next");
				Singleton<KPAPOJAFCEN>.Instance.CCJIGFFJDJF = false;
				BarrackHelper.JNODPEICECO.CDODJDILIDJ(eOICOPLMKAL, ABKMCNNFGFD);
				PKBKGFGNFBL(eOICOPLMKAL.OMPKIALFHKL);
				FPOPEBHMMBM();
			}
		}
	}

	protected override void FALCDMCOLAO()
	{
		PJOKPBJCEIJ.FIIGFMKMLMK(BBBNMHJHDJO.Base, HPMKKJHLDFO: false);
		Singleton<MessageSystemEx>.Instance.RemoveListener(5000u, OKMHCNGJLJA);
		ANFCKNEGCKE = false;
		GLMHFKJLMDP = 0u;
		HFFBNOLPGEK = null;
		KJHPONFOLKO.MHEEICBDOEE();
		BKHCDPDIDHA.MHEEICBDOEE();
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		Singleton<MessageSystemEx>.Instance.AddListener(5000u, OKMHCNGJLJA);
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = NNHIIEKMBGE;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = FFIHABJCMFF;
		MHCKECCEIAH.DCCGIKDBLPO(DBBKKHGINEH).onClick = CCPAPKGJGFM;
		MHCKECCEIAH.DCCGIKDBLPO(DCKPLANBEOG).onClick = CNHAJLFHDOG;
		KJHPONFOLKO = new ECNEDKABFBK(LPEKGKCAJMB, this);
		BKHCDPDIDHA = new MDOAIMLBOHO(MHHJPDOKIHI, this);
		KJHPONFOLKO.FCHGPGONDMM(KGLHBNLBMMA: false);
		BKHCDPDIDHA.FCHGPGONDMM(KGLHBNLBMMA: false);
		KJHPONFOLKO.OJDMFPFOFLO(JGOBEBNKAGB);
		BKHCDPDIDHA.OJDMFPFOFLO(LCNCNAFCIDF);
		PKBKGFGNFBL(GLMHFKJLMDP);
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		uint iHCHOJFOAAJ = (uint)BarrackHelper.JNODPEICECO.AOGLCINKCFP;
		PKBKGFGNFBL(iHCHOJFOAAJ);
		BarrackHelper.JPLAOKPLEJF.PKMCADKMLAF(BBBNMHJHDJO.Base);
		BarrackHelper.JPLAOKPLEJF.DECCGFMOFKA(BKKAJGFFAHG.OverviewToUpgrade, FFCKJDNJJJE: true);
		BarrackHelper.GMOEDEAPDJM.KAHFMCOGNKG(KGLHBNLBMMA: true);
	}
}
