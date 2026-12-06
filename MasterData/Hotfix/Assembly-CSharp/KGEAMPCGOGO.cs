using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KGEAMPCGOGO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class EIPGFBIBOKP
	{
		public NBKACKMEIMB PAPJDGEPNMB;

		public uint JJBCLCOGGMF;

		public EIPGFBIBOKP()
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

	private NBKACKMEIMB PIGIPOPPKLD;

	private uint BKJBDCGPOKM;

	private JJOMLLLFHJG CFHADEJEMDE;

	private List<JJOMLLLFHJG> KNCOMHDPHMF = new List<JJOMLLLFHJG>();

	private JGCIEFGEANI IOHEJDFGKAE;

	private NKCPKFJBFDA LPILLAFFHJF;

	private FNJGPOAGMAJ DKHGJJLLMFO;

	private CIFEDDAPNJP MHIAOKMAGEO;

	private HOIEBIFBNAK ENHMEGAEANJ;

	private bool IFKDBHHPEMA;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Button NLHEFBAELJH;

	private ScrollListChild ACFMFOBCFFI;

	private ScrollListChild APICMEGEKCA;

	private ScrollListChild KOAOKFEEHHA;

	private ScrollListChild KGKHFOIPFGN;

	private ScrollListChild GNJCJBCINLK;

	private ScrollListChild HHODPJANCCB;

	private void PEONLLAKCAF()
	{
		foreach (JJOMLLLFHJG item in KNCOMHDPHMF)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		string[] array = new string[6]
		{
			HOMJKCMHFCE.OEFJKLGKDEC(2014007),
			HOMJKCMHFCE.OEFJKLGKDEC(2014008),
			HOMJKCMHFCE.OEFJKLGKDEC(2024001),
			HOMJKCMHFCE.OEFJKLGKDEC(2014009),
			HOMJKCMHFCE.OEFJKLGKDEC(2014010),
			HOMJKCMHFCE.OEFJKLGKDEC(2027003)
		};
		for (int i = 0; i < 6; i++)
		{
			JJOMLLLFHJG jJOMLLLFHJG;
			if (i < KNCOMHDPHMF.Count)
			{
				jJOMLLLFHJG = KNCOMHDPHMF.get_Item(i);
			}
			else
			{
				jJOMLLLFHJG = new JJOMLLLFHJG(ACFMFOBCFFI.GHHMGPGKEBD());
				KNCOMHDPHMF.Add(jJOMLLLFHJG);
			}
			jJOMLLLFHJG.PKBKGFGNFBL(i, array[i], "", MDJJONHMPOL);
			jJOMLLLFHJG.IIOABMACGMK.SetAsFirstSibling();
			jJOMLLLFHJG.AGHHMENBCAK(i != 4);
			if (PIGIPOPPKLD == (NBKACKMEIMB)i)
			{
				MDJJONHMPOL(jJOMLLLFHJG);
			}
			switch (i)
			{
			case 0:
				UIRedPointWatcher.FNHOIPPPNIL(jJOMLLLFHJG.PHKKBFFGJKH(), "ESMainPanelRedRoot/ESHandbookRedRoot/ESHandbook_Map_Root");
				break;
			case 3:
				UIRedPointWatcher.FNHOIPPPNIL(jJOMLLLFHJG.PHKKBFFGJKH(), "ESHandbookInternalRedRoot/ESHandbook_Items_Root");
				break;
			case 1:
				UIRedPointWatcher.FNHOIPPPNIL(jJOMLLLFHJG.PHKKBFFGJKH(), "ESHandbookInternalRedRoot/ESHandbook_Quest_Root");
				break;
			case 5:
				UIRedPointWatcher.FNHOIPPPNIL(jJOMLLLFHJG.PHKKBFFGJKH(), "ESHandbookInternalRedRoot/ESHandbook_Skin_Root");
				break;
			case 2:
				UIRedPointWatcher.FNHOIPPPNIL(jJOMLLLFHJG.PHKKBFFGJKH(), "ESHandbookInternalRedRoot/ESHandbook_Gun_Root");
				break;
			}
		}
	}

	public KGEAMPCGOGO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is EIPGFBIBOKP eIPGFBIBOKP)
		{
			PIGIPOPPKLD = eIPGFBIBOKP.PAPJDGEPNMB;
			BKJBDCGPOKM = eIPGFBIBOKP.JJBCLCOGGMF;
		}
		else if (BLBAOLKJKLI.CEGOMBCLFEM is NBKACKMEIMB pIGIPOPPKLD)
		{
			PIGIPOPPKLD = pIGIPOPPKLD;
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		IFKDBHHPEMA = false;
		MHIAOKMAGEO?.NGFLGLHOMDG();
	}

	private void IOAHPGBIFOF()
	{
		IOHEJDFGKAE = new JGCIEFGEANI(APICMEGEKCA.GHHMGPGKEBD());
		LPILLAFFHJF = new NKCPKFJBFDA(KOAOKFEEHHA.GHHMGPGKEBD());
		DKHGJJLLMFO = new FNJGPOAGMAJ(KGKHFOIPFGN.GHHMGPGKEBD());
		MHIAOKMAGEO = new CIFEDDAPNJP(GNJCJBCINLK.GHHMGPGKEBD());
		ENHMEGAEANJ = new HOIEBIFBNAK(HHODPJANCCB.GHHMGPGKEBD());
		DKBEAICPIBB(IOHEJDFGKAE.IIOABMACGMK);
		DKBEAICPIBB(LPILLAFFHJF.IIOABMACGMK);
		DKBEAICPIBB(DKHGJJLLMFO.IIOABMACGMK);
		DKBEAICPIBB(MHIAOKMAGEO.IIOABMACGMK);
		DKBEAICPIBB(ENHMEGAEANJ.IIOABMACGMK);
	}

	private void DBBPPHOCLEC()
	{
		IOHEJDFGKAE.AGHHMENBCAK(PIGIPOPPKLD == NBKACKMEIMB.Map);
		LPILLAFFHJF.AGHHMENBCAK(PIGIPOPPKLD == NBKACKMEIMB.Items);
		DKHGJJLLMFO.AGHHMENBCAK(PIGIPOPPKLD == NBKACKMEIMB.Quest);
		MHIAOKMAGEO.AGHHMENBCAK(PIGIPOPPKLD == NBKACKMEIMB.Gun);
		ENHMEGAEANJ.AGHHMENBCAK(PIGIPOPPKLD == NBKACKMEIMB.Skin);
		switch (PIGIPOPPKLD)
		{
		case NBKACKMEIMB.Map:
			IOHEJDFGKAE.FOHKHIIMKMK();
			break;
		case NBKACKMEIMB.Items:
			LPILLAFFHJF.JPKGNMDPPHO();
			break;
		case NBKACKMEIMB.Quest:
			DKHGJJLLMFO.HEIOIBOCHLK();
			break;
		case NBKACKMEIMB.Gun:
			MHIAOKMAGEO.OOBMAFNFHCM(BKJBDCGPOKM);
			BKJBDCGPOKM = 0u;
			KPCDNALJHIE();
			break;
		case NBKACKMEIMB.Skin:
			ENHMEGAEANJ.OOBMAFNFHCM();
			break;
		case NBKACKMEIMB.Data:
			break;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		IOHEJDFGKAE?.MHEEICBDOEE();
		LPILLAFFHJF?.MHEEICBDOEE();
		MHIAOKMAGEO?.MHEEICBDOEE();
		ENHMEGAEANJ?.MHEEICBDOEE();
		DKHGJJLLMFO?.MHEEICBDOEE();
	}

	protected override void OIEOBHAPMEJ()
	{
		base.OIEOBHAPMEJ();
		if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIESFormationWeaponPanelV2))
		{
			IFKDBHHPEMA = false;
			MHIAOKMAGEO?.NGFLGLHOMDG();
		}
	}

	protected override void EOOJECNCONI(IMHOCDOPHBO MKNJOJLENFF, bool LNNJAJPDCIK)
	{
		base.EOOJECNCONI(MKNJOJLENFF, LNNJAJPDCIK);
		KPCDNALJHIE();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		IFKDBHHPEMA = true;
		KPCDNALJHIE();
		if (PIGIPOPPKLD == NBKACKMEIMB.Skin)
		{
			ENHMEGAEANJ?.OOBMAFNFHCM();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HJOMJBKODMC();
		IOAHPGBIFOF();
		PEONLLAKCAF();
		MHIAOKMAGEO?.NGFLGLHOMDG();
	}

	private void MDJJONHMPOL(JJOMLLLFHJG OIAPNLFMIFI)
	{
		NBKACKMEIMB pIGIPOPPKLD = PIGIPOPPKLD;
		CFHADEJEMDE?.NKKEJDKGIKJ(GFDABLKFBKG: false);
		CFHADEJEMDE = OIAPNLFMIFI;
		CFHADEJEMDE?.NKKEJDKGIKJ(GFDABLKFBKG: true);
		PIGIPOPPKLD = (NBKACKMEIMB)OIAPNLFMIFI.IHGDNGKAEBP;
		if (PIGIPOPPKLD == NBKACKMEIMB.Skin && pIGIPOPPKLD != NBKACKMEIMB.Skin)
		{
			ENHMEGAEANJ?.PCBDLJPKMLO();
		}
		DBBPPHOCLEC();
	}

	private void KPCDNALJHIE()
	{
		if (PIGIPOPPKLD == NBKACKMEIMB.Gun && IFKDBHHPEMA && !Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIESFormationWeaponPanelV2))
		{
			MHIAOKMAGEO?.OOHAOLOIPKE();
		}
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		ACFMFOBCFFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTopTab");
		APICMEGEKCA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpMap");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		KGKHFOIPFGN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpQuest");
		GNJCJBCINLK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpGun");
		HHODPJANCCB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSkin");
	}

	private void HJOMJBKODMC()
	{
		NLHEFBAELJH.HNHNMLLJGOI(PMFPKGHKKNI);
	}
}
