using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MFFMJGLGHIJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class IBHLKHJJCAC
	{
		public OOCBCCJJJHD FEEJEHECLHL;

		public object LCHDHKPOFMB;

		public IBHLKHJJCAC()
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

	private OOCBCCJJJHD PIGIPOPPKLD;

	private object GADOOBILDBI;

	private EEPGJNANANP CFHADEJEMDE;

	private List<EEPGJNANANP> KNCOMHDPHMF = new List<EEPGJNANANP>();

	private LBACGOAAOEC HJMCMOCHFFK;

	private BODOBFGJBBE AIEJDGHCKFK;

	private BOKDKJNFIFL DKHGJJLLMFO;

	private IDBDLDKLBBB CGMLBKKBGKE;

	private GameObject CMMPEEFMFND;

	private bool EAHLCAEEPHF;

	private long PKNDCABOKPJ;

	private bool JBFIBFDMALB;

	private bool NPKJHDFJPCP;

	private bool HGBCPHIMOGH;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Button NLHEFBAELJH;

	private ScrollListChild ACFMFOBCFFI;

	private ScrollListChild EDCMGFONHFB;

	private ScrollListChild LJOJEAOHHAK;

	private ScrollListChild AKFOGLMBABD;

	private ScrollListChild GNJCJBCINLK;

	private RectTransform EDOGGLLBNCF;

	private void EPDJKIOAHHH(MHJIIPMGNOD.CGMHHCMEOLI MOCNOCHBIGD, int PFNPEEJGDCC)
	{
		if (MOCNOCHBIGD != MHJIIPMGNOD.CGMHHCMEOLI.None)
		{
			List<MHJIIPMGNOD.BGLFKCHOBNP> list = Singleton<MHJIIPMGNOD>.Instance.HPEKGLGNNMO();
			if (PFNPEEJGDCC >= 0 && PFNPEEJGDCC < list.Count)
			{
				PDOCNHDPILG.BAHICLJABFD(HOMJKCMHFCE.OEFJKLGKDEC(2019062));
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		bool flag = Singleton<MHJIIPMGNOD>.Instance.KGDONFEDDCM;
		if (JBFIBFDMALB != flag)
		{
			JBFIBFDMALB = flag;
			if (PIGIPOPPKLD == OOCBCCJJJHD.Season)
			{
				NPKJHDFJPCP = true;
			}
		}
		if (PIGIPOPPKLD == OOCBCCJJJHD.Season && !Singleton<KOOODOBOGBA>.Instance.ECPGODOFKHP)
		{
			long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (NPKJHDFJPCP || num >= PKNDCABOKPJ)
			{
				PKNDCABOKPJ = num + 1;
				if (Singleton<MHJIIPMGNOD>.Instance.JGFMGPFLJJI(out var PFNPEEJGDCC, out var MOCNOCHBIGD))
				{
					EPDJKIOAHHH(MOCNOCHBIGD, PFNPEEJGDCC);
					NPKJHDFJPCP = true;
				}
			}
		}
		if (NPKJHDFJPCP && !Singleton<KOOODOBOGBA>.Instance.ECPGODOFKHP)
		{
			NPKJHDFJPCP = false;
			if (PIGIPOPPKLD == OOCBCCJJJHD.Week)
			{
				HJMCMOCHFFK?.OOBMAFNFHCM(!HGBCPHIMOGH);
			}
			else if (PIGIPOPPKLD == OOCBCCJJJHD.Season)
			{
				AIEJDGHCKFK?.OOBMAFNFHCM();
			}
			HGBCPHIMOGH = false;
		}
	}

	private void CHBIBOFDLFE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.PGLIFEADPLM is uint num && num == 76)
		{
			HGBCPHIMOGH = false;
			NPKJHDFJPCP = true;
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		switch (PIGIPOPPKLD)
		{
		case OOCBCCJJJHD.Week:
			HJMCMOCHFFK?.GPCKJLMLJMF(MJNHLHOIFMD);
			break;
		case OOCBCCJJJHD.Season:
			AIEJDGHCKFK?.GPCKJLMLJMF(MJNHLHOIFMD);
			break;
		case OOCBCCJJJHD.Story:
			DKHGJJLLMFO?.GPCKJLMLJMF(MJNHLHOIFMD);
			break;
		case OOCBCCJJJHD.Gun:
			CGMLBKKBGKE?.GPCKJLMLJMF(MJNHLHOIFMD);
			break;
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		switch (PIGIPOPPKLD)
		{
		case OOCBCCJJJHD.Week:
			HJMCMOCHFFK.GPCKJLMLJMF(MJNHLHOIFMD);
			break;
		case OOCBCCJJJHD.Season:
			AIEJDGHCKFK.GPCKJLMLJMF(MJNHLHOIFMD);
			break;
		case OOCBCCJJJHD.Story:
			DKHGJJLLMFO.GPCKJLMLJMF(MJNHLHOIFMD);
			break;
		case OOCBCCJJJHD.Gun:
			CGMLBKKBGKE.GPCKJLMLJMF(MJNHLHOIFMD);
			break;
		}
	}

	private void NPOHMPCLOBC()
	{
		if (CMMPEEFMFND == null)
		{
			CMMPEEFMFND = Singleton<MHJIIPMGNOD>.Instance.FMAMLBCNBHD(EDOGGLLBNCF);
		}
	}

	private void HJOMJBKODMC()
	{
		NLHEFBAELJH.HNHNMLLJGOI(PMFPKGHKKNI);
		MLMKNPCIAIB(GKOJEFOGDGD.OnQuestUpdate, MJPPFADPNGD);
		MLMKNPCIAIB(6001u, MJPPFADPNGD);
		MLMKNPCIAIB(6009u, MJPPFADPNGD);
		MLMKNPCIAIB(6012u, MJPPFADPNGD);
		MLMKNPCIAIB(6002u, CHBIBOFDLFE);
		MLMKNPCIAIB(6003u, CHBIBOFDLFE);
		MLMKNPCIAIB(6007u, CHBIBOFDLFE);
		MLMKNPCIAIB(6004u, CHBIBOFDLFE);
		MLMKNPCIAIB(6005u, CHBIBOFDLFE);
		MLMKNPCIAIB(1152u, FGIGFEIJEMG);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		HJMCMOCHFFK?.MHEEICBDOEE();
		CGMLBKKBGKE?.FALCDMCOLAO();
		DKHGJJLLMFO?.FALCDMCOLAO();
		if (CMMPEEFMFND != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CMMPEEFMFND);
			CMMPEEFMFND = null;
		}
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		HGBCPHIMOGH = false;
		NPKJHDFJPCP = true;
		if (CEHPAIFMFEJ && PIGIPOPPKLD == OOCBCCJJJHD.Week && !Singleton<MHJIIPMGNOD>.Instance.GJCPNPKHDFI)
		{
			HJMCMOCHFFK?.NNIIEKJKBAJ();
		}
	}

	private void MJPPFADPNGD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HGBCPHIMOGH = false;
		if (DKMPBDOFJNA.GPNEDNDNELJ == 3000602 && DKMPBDOFJNA.PGLIFEADPLM is uint iCLIEMBNOEI && DKMPBDOFJNA.NGKDJOAJPGD is MHJIIPMGNOD.OOLIBLJFHCB mEIJIEBGNFE)
		{
			HGBCPHIMOGH = true;
			HJMCMOCHFFK?.MBENJHCLPDG(iCLIEMBNOEI, mEIJIEBGNFE);
		}
		NPKJHDFJPCP = true;
	}

	private void PEONLLAKCAF()
	{
		foreach (EEPGJNANANP item in KNCOMHDPHMF)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		string[] array = new string[4]
		{
			HOMJKCMHFCE.OEFJKLGKDEC(2019043),
			HOMJKCMHFCE.OEFJKLGKDEC(2019044),
			HOMJKCMHFCE.OEFJKLGKDEC(2019045),
			HOMJKCMHFCE.OEFJKLGKDEC(2019046)
		};
		EEPGJNANANP eEPGJNANANP = null;
		for (int i = 0; i < 4; i++)
		{
			bool flag = i != 0 || Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.DarkovWeeklyTask);
			if (i == 2)
			{
				flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.DarkovSeasonTask);
			}
			if (i == 3)
			{
				flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.DarkovWeaponUpgrade) && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.DarkovWeaponTask);
			}
			EEPGJNANANP eEPGJNANANP2;
			if (i < KNCOMHDPHMF.Count)
			{
				eEPGJNANANP2 = KNCOMHDPHMF.get_Item(i);
			}
			else
			{
				eEPGJNANANP2 = new EEPGJNANANP(ACFMFOBCFFI.GHHMGPGKEBD());
				KNCOMHDPHMF.Add(eEPGJNANANP2);
			}
			eEPGJNANANP2.PKBKGFGNFBL(i, array[i], MIMNDAAKJEE);
			eEPGJNANANP2.IIOABMACGMK.SetAsFirstSibling();
			eEPGJNANANP2.AGHHMENBCAK(flag);
			if (flag)
			{
				if (eEPGJNANANP == null)
				{
					eEPGJNANANP = eEPGJNANANP2;
				}
				eEPGJNANANP2.MDMEDCFCNJN();
				if (PIGIPOPPKLD == (OOCBCCJJJHD)i)
				{
					MIMNDAAKJEE(eEPGJNANANP2);
				}
				switch (i)
				{
				case 0:
					UIRedPointWatcher.FNHOIPPPNIL(eEPGJNANANP2.PHKKBFFGJKH(), "ESMainPanelRedRoot/ESSeasonQuestRedRoot/ESSeasonQuestWeeklyTab");
					break;
				case 2:
					UIRedPointWatcher.FNHOIPPPNIL(eEPGJNANANP2.PHKKBFFGJKH(), "ESMainPanelRedRoot/ESSeasonQuestRedRoot/ESSeasonQuestSeasonTab");
					break;
				case 1:
					UIRedPointWatcher.FNHOIPPPNIL(eEPGJNANANP2.PHKKBFFGJKH(), "ESMainPanelRedRoot/ESSeasonQuestRedRoot/ESSeasonQuestStoryTab");
					break;
				case 3:
					UIRedPointWatcher.FNHOIPPPNIL(eEPGJNANANP2.PHKKBFFGJKH(), "ESMainPanelRedRoot/ESSeasonQuestRedRoot/ESSeasonQuestGunTab");
					break;
				}
			}
		}
		if (CFHADEJEMDE == null && eEPGJNANANP != null)
		{
			MIMNDAAKJEE(eEPGJNANANP);
		}
	}

	private string OFAKABBCAPN()
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(Singleton<MHJIIPMGNOD>.Instance.ENDEDDLALGD());
		return $"ESSeasonQuest_WeeklyRefreshPopup_{dateTime.Year}_{dateTime.Month}_{dateTime.Day}";
	}

	public MFFMJGLGHIJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is IBHLKHJJCAC iBHLKHJJCAC)
		{
			PIGIPOPPKLD = iBHLKHJJCAC.FEEJEHECLHL;
			GADOOBILDBI = iBHLKHJJCAC.LCHDHKPOFMB;
		}
		else
		{
			PIGIPOPPKLD = OOCBCCJJJHD.Story;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HJOMJBKODMC();
		JBFIBFDMALB = Singleton<MHJIIPMGNOD>.Instance.KGDONFEDDCM;
		IOAHPGBIFOF();
		PEONLLAKCAF();
		NPOHMPCLOBC();
	}

	private void FGIGFEIJEMG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((OLOPEGPBALI.JIIHPOBAENM)DKMPBDOFJNA.PGLIFEADPLM == OLOPEGPBALI.JIIHPOBAENM.Main && Singleton<OLOPEGPBALI>.Instance.AAGNOLEPHPC(OLOPEGPBALI.JIIHPOBAENM.Main))
		{
			HJMCMOCHFFK?.NNIIEKJKBAJ(KOIOGLNOFPH: true);
			HGBCPHIMOGH = false;
			NPKJHDFJPCP = true;
			if (PIGIPOPPKLD == OOCBCCJJJHD.Story)
			{
				DKHGJJLLMFO?.ALOHINJCNFG(null);
			}
		}
	}

	private void IOAHPGBIFOF()
	{
		HJMCMOCHFFK = new LBACGOAAOEC(LJOJEAOHHAK.GHHMGPGKEBD());
		AIEJDGHCKFK = new BODOBFGJBBE(AKFOGLMBABD.GHHMGPGKEBD());
		DKHGJJLLMFO = new BOKDKJNFIFL(EDCMGFONHFB.GHHMGPGKEBD());
		CGMLBKKBGKE = new IDBDLDKLBBB(GNJCJBCINLK.GHHMGPGKEBD());
		DKBEAICPIBB(HJMCMOCHFFK.IIOABMACGMK);
		DKBEAICPIBB(AIEJDGHCKFK.IIOABMACGMK);
		DKBEAICPIBB(DKHGJJLLMFO.IIOABMACGMK);
		DKBEAICPIBB(CGMLBKKBGKE.IIOABMACGMK);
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

	private void NINCODHFDBO()
	{
		if (PGCDLFJOLEL.OOCOIBFDPPE(OFAKABBCAPN()) == 0)
		{
			PGCDLFJOLEL.JLMFMPLFJFL(OFAKABBCAPN(), 1);
			PDOCNHDPILG.BAHICLJABFD(HOMJKCMHFCE.OEFJKLGKDEC(2019056));
		}
	}

	private void DBBPPHOCLEC()
	{
		HJMCMOCHFFK.AGHHMENBCAK(PIGIPOPPKLD == OOCBCCJJJHD.Week);
		AIEJDGHCKFK.AGHHMENBCAK(PIGIPOPPKLD == OOCBCCJJJHD.Season);
		DKHGJJLLMFO.AGHHMENBCAK(PIGIPOPPKLD == OOCBCCJJJHD.Story);
		CGMLBKKBGKE.AGHHMENBCAK(PIGIPOPPKLD == OOCBCCJJJHD.Gun);
		switch (PIGIPOPPKLD)
		{
		case OOCBCCJJJHD.Week:
			NINCODHFDBO();
			HJMCMOCHFFK.GPCKJLMLJMF(MJNHLHOIFMD);
			HJMCMOCHFFK.OOBMAFNFHCM();
			break;
		case OOCBCCJJJHD.Season:
		{
			int PFNPEEJGDCC;
			MHJIIPMGNOD.CGMHHCMEOLI MOCNOCHBIGD2;
			if (!EAHLCAEEPHF)
			{
				int pFNPEEJGDCC = Singleton<MHJIIPMGNOD>.Instance.HCIEEBMHHDD(out var MOCNOCHBIGD);
				EAHLCAEEPHF = true;
				EPDJKIOAHHH(MOCNOCHBIGD, pFNPEEJGDCC);
			}
			else if (Singleton<MHJIIPMGNOD>.Instance.JGFMGPFLJJI(out PFNPEEJGDCC, out MOCNOCHBIGD2))
			{
				EPDJKIOAHHH(MOCNOCHBIGD2, PFNPEEJGDCC);
			}
			AIEJDGHCKFK.GPCKJLMLJMF(MJNHLHOIFMD);
			AIEJDGHCKFK.OOBMAFNFHCM();
			break;
		}
		case OOCBCCJJJHD.Story:
			DKHGJJLLMFO.GPCKJLMLJMF(MJNHLHOIFMD);
			DKHGJJLLMFO.ALOHINJCNFG(GADOOBILDBI);
			break;
		case OOCBCCJJJHD.Gun:
			CGMLBKKBGKE.GPCKJLMLJMF(MJNHLHOIFMD);
			CGMLBKKBGKE.OOBMAFNFHCM();
			break;
		}
	}

	private void MIMNDAAKJEE(EEPGJNANANP OIAPNLFMIFI)
	{
		CFHADEJEMDE?.NKKEJDKGIKJ(GFDABLKFBKG: false);
		CFHADEJEMDE = OIAPNLFMIFI;
		CFHADEJEMDE?.NKKEJDKGIKJ(GFDABLKFBKG: true);
		PIGIPOPPKLD = (OOCBCCJJJHD)OIAPNLFMIFI.IHGDNGKAEBP;
		DBBPPHOCLEC();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		ACFMFOBCFFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTopTab");
		EDCMGFONHFB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpStory");
		LJOJEAOHHAK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpWeek");
		AKFOGLMBABD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSeason");
		GNJCJBCINLK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpGun");
		EDOGGLLBNCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBg");
	}
}
