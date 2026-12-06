using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CCCLAPKGJFN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public int NFPLENHMGFK = 5;

	private DPIGNLIHNPN OCGDJKHNEEP;

	private List<EOICOPLMKAL> CCIHMFCHFHP = new List<EOICOPLMKAL>();

	private List<KDDAAFEOACL> KOPPIJJNKKG = new List<KDDAAFEOACL>();

	private ComScreenItemV2 BLHKGHIELEL;

	private List<uint> OICPEEMKOGH = new List<uint>();

	private KBAJCNAFAIA LGOAGAMPKKG;

	private DBAOLJCDGPE IEHJGDFOIFB;

	public static Color FLPJGEBEKOJ = new Color(0.94f, 0.686f, 0.078f, 1f);

	public static Color AHGNJMADLGL = new Color(1f, 1f, 1f, 1f);

	public Dictionary<uint, DJPFBGFCPHG.GLFENGBPAEA> DEPMAAHEDEO = new Dictionary<uint, DJPFBGFCPHG.GLFENGBPAEA>();

	private IEHOIOBKIHB EHBKDALBEJE;

	private uint PHGLEGNIEAB;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Button CNIINIAEBBJ;

	private ScrollListChild AELNFFINKIM;

	private RectTransform IFFKPHHMPPN;

	private ScrollListChild BDJGFCCJHMF;

	private ScrollListChild FPENNOGGDOF;

	private RectTransform OBOEPKHJEBJ;

	private SuperGridScrollerController KPOGNDKECED;

	private ScrollListChild KKNFAEHGLGF;

	private RectTransform FHGIIILBCKC;

	private RectTransform HGIPJNNHALH;

	private ScrollListChild FAALMOIFKAC;

	private void PFOBCKJMDPN(EOICOPLMKAL AHIMLLJCLLP, MFGDPCEMNDN OIAPNLFMIFI)
	{
		EHONBEPNAOA eHONBEPNAOA = OIAPNLFMIFI as EHONBEPNAOA;
		for (int i = 0; i < KOPPIJJNKKG.Count; i++)
		{
			if (KOPPIJJNKKG.get_Item(i) != null && KOPPIJJNKKG.get_Item(i).BJHIGAPDGBP == AHIMLLJCLLP.BJHIGAPDGBP)
			{
				KOPPIJJNKKG.set_Item(i, (KDDAAFEOACL)null);
				OICPEEMKOGH.set_Item(i, 0u);
			}
		}
		EDHAGIKDPNP();
		for (int j = 0; j < CCIHMFCHFHP.Count; j++)
		{
			if (CCIHMFCHFHP.get_Item(j).OMPKIALFHKL == eHONBEPNAOA.KDDAAFEOACL.BJHIGAPDGBP)
			{
				BEGCLNMDGJJ(j);
				break;
			}
		}
	}

	private void GHIJHNBBEBK()
	{
		FIBMDLIFGEI(0u, CCIHMFCHFHP);
		BCKJLEFFNKM(CCIHMFCHFHP);
		OBOEPKHJEBJ.KJKHOEOBEPE(CCIHMFCHFHP.Count == 0);
		BLHKGHIELEL = Singleton<NNHAJKKJGGJ>.Instance.COCFMGCKMAF(KKNFAEHGLGF.gameObject, CCIHMFCHFHP, GEKCNFGGLHH, null, MJFOEKIIKNI: true);
		GEKCNFGGLHH();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		CNIINIAEBBJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Description");
		AELNFFINKIM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Currency");
		IFFKPHHMPPN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Left");
		BDJGFCCJHMF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_FormationScreen");
		FPENNOGGDOF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_FormationScreenList");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		KPOGNDKECED = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuper_GrpChrList");
		KKNFAEHGLGF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnScreen");
		FHGIIILBCKC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Explore");
		HGIPJNNHALH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Punish");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	protected override bool ADOODEMNNML()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void EDEHJLBAELB(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= CCIHMFCHFHP.Count)
		{
			return;
		}
		EHONBEPNAOA eHONBEPNAOA = FJBGLHBOJJI.DMLAAAJAFLL as EHONBEPNAOA;
		eHONBEPNAOA.MACBMMFILFM(CCIHMFCHFHP.get_Item(JFDBEBMJNEE), IDNDAAELNGP, JFDBEBMJNEE, CALJLOFNMCJ: true);
		uint num = (uint)CCIHMFCHFHP.get_Item(JFDBEBMJNEE).BJHIGAPDGBP;
		eHONBEPNAOA.ICAFCNMNPOP(JMIBAFKJDJF: false);
		eHONBEPNAOA.MJECGMAMCOB(JMIBAFKJDJF: false);
		eHONBEPNAOA.HGPHDADPPGC(LGOAGAMPKKG.LODKEAKEJKN((uint)CCIHMFCHFHP.get_Item(JFDBEBMJNEE).ABJMLBBDLJF));
		bool flag = LDCGGOLOJND(num);
		for (int i = 0; i < OICPEEMKOGH.Count; i++)
		{
			if (CCIHMFCHFHP.get_Item(JFDBEBMJNEE).IHCHOJFOAAJ == OICPEEMKOGH.get_Item(i) && !flag)
			{
				IDNDAAELNGP(CCIHMFCHFHP.get_Item(JFDBEBMJNEE), eHONBEPNAOA);
			}
		}
		bool lHAKAMMMCHM = LDCGGOLOJND(num);
		eHONBEPNAOA.FDCCAGAIPBJ(lHAKAMMMCHM);
		eHONBEPNAOA.ELFBCDHENMN(lHAKAMMMCHM);
		eHONBEPNAOA.OKODODIHFCF(JMIBAFKJDJF: false);
		if (IEHJGDFOIFB.CJDNFHLNMFP == MMKFFMBNHMK.Explore)
		{
			PHECHOFHFIP pHECHOFHFIP = Singleton<EJNANJKMKOA>.Instance.OHIHBOAOKAO(num);
			eHONBEPNAOA.OKODODIHFCF(pHECHOFHFIP == PHECHOFHFIP.Repair || pHECHOFHFIP == PHECHOFHFIP.InFight);
			switch (pHECHOFHFIP)
			{
			case PHECHOFHFIP.Repair:
				eHONBEPNAOA.FBACLELAHMH(HOMJKCMHFCE.OEFJKLGKDEC(399361));
				break;
			case PHECHOFHFIP.InFight:
				eHONBEPNAOA.FBACLELAHMH(HOMJKCMHFCE.OEFJKLGKDEC(399362));
				break;
			}
			if (Singleton<DJPFBGFCPHG>.Instance.IKCNKGCEEBC())
			{
				int num2 = CCIHMFCHFHP.get_Item(JFDBEBMJNEE).IHEAEIAIEAK;
				DJPFBGFCPHG.GLFENGBPAEA gLFENGBPAEA = Singleton<DJPFBGFCPHG>.Instance.MHKCBBMCFLA(DJPFBGFCPHG.EILEBCMJJEJ.CombatEfficiency, (uint)CCIHMFCHFHP.get_Item(JFDBEBMJNEE).ABJMLBBDLJF);
				num2 = Mathf.CeilToInt((float)num2 + (float)num2 * gLFENGBPAEA.DPGBJOENADJ + gLFENGBPAEA.KOHENAGFNJB);
				if (DEPMAAHEDEO.TryGetValue(CCIHMFCHFHP.get_Item(JFDBEBMJNEE).KHPNDKKKENF.FEEFMPNHIOM, out var _))
				{
					eHONBEPNAOA.GNPFJIPOHNB(num2, FLPJGEBEKOJ);
				}
				else
				{
					eHONBEPNAOA.GNPFJIPOHNB(num2, AHGNJMADLGL);
				}
			}
			else
			{
				eHONBEPNAOA.FDIGKDLFMDD(AHGNJMADLGL);
			}
		}
		else
		{
			bool flag2 = Singleton<DJPFBGFCPHG>.Instance.OHIHBOAOKAO(num);
			eHONBEPNAOA.OKODODIHFCF(flag2);
			if (flag2)
			{
				eHONBEPNAOA.FBACLELAHMH(HOMJKCMHFCE.OEFJKLGKDEC(399361));
			}
		}
	}

	private void OCCHFPGJFDH(LoopGridViewItem FJBGLHBOJJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	public void CPDNINKBJAG()
	{
		for (int i = 0; i < KOPPIJJNKKG.Count; i++)
		{
			KOPPIJJNKKG.set_Item(i, (KDDAAFEOACL)null);
		}
		for (int j = 0; j < CCIHMFCHFHP.Count && j < KOPPIJJNKKG.Count; j++)
		{
			KOPPIJJNKKG.set_Item(j, new KDDAAFEOACL
			{
				JGHOMMNALCB = j,
				HFFBNOLPGEK = CCIHMFCHFHP.get_Item(j)
			});
		}
		EDHAGIKDPNP();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JLJCALAECFH();
		KPOGNDKECED.FNDPOPNPFMI = OCCHFPGJFDH;
		KPOGNDKECED.PLPAJEHLGFB = EDEHJLBAELB;
		for (int i = 0; i < NFPLENHMGFK; i++)
		{
			KOPPIJJNKKG.Add(null);
			OICPEEMKOGH.Add(0u);
		}
		if (IEHJGDFOIFB.CJDNFHLNMFP == MMKFFMBNHMK.Explore)
		{
			DEPMAAHEDEO = Singleton<DJPFBGFCPHG>.Instance.AJBJKDJKELC(IEHJGDFOIFB.OBABGIKACIM);
		}
		GHIJHNBBEBK();
		EBACBLOJHKD();
		IIJMHKGLMBP();
	}

	private void JLJCALAECFH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FNPEFJKOMKG;
	}

	private bool LDCGGOLOJND(uint PAKJNBLLJEJ)
	{
		bool result = false;
		for (int i = 0; i < KOPPIJJNKKG.Count; i++)
		{
			if (KOPPIJJNKKG.get_Item(i) != null && KOPPIJJNKKG.get_Item(i).BJHIGAPDGBP == PAKJNBLLJEJ)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private void EBACBLOJHKD()
	{
		bool flag = false;
		EKLJLHLAIFM eKLJLHLAIFM = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ;
		flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Formation) && eKLJLHLAIFM != null;
		if (IEHJGDFOIFB.CJDNFHLNMFP == MMKFFMBNHMK.Explore)
		{
			KFKOHHDIAKG dataById = LKPKEOCIFAI.BKEBIMINHNF.GetDataById(IEHJGDFOIFB.OBABGIKACIM);
			if (dataById != null && dataById.PAPJDGEPNMB == 9)
			{
				flag = false;
			}
		}
		if (flag)
		{
			OCGDJKHNEEP = new DPIGNLIHNPN(BDJGFCCJHMF.GHHMGPGKEBD(), BBEGHJDADEJ);
			uint iHCHOJFOAAJ = Singleton<AccountNetCmdHandler>.Instance.OCNJHHBHGKN();
			EOOFMNPJJBD(iHCHOJFOAAJ);
			FPENNOGGDOF.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			EHBKDALBEJE = new IEHOIOBKIHB(FPENNOGGDOF.GHHMGPGKEBD());
			EHBKDALBEJE.PPCLPDHBEPJ(EOOFMNPJJBD);
			EHBKDALBEJE.LJMIBEAMKKG(iHCHOJFOAAJ);
			FPENNOGGDOF.GetComponent<UIBlockHepler>().MGPCJJANMAI(FPENNOGGDOF.GetComponent<RectTransform>(), MLLNNPOCEDM.GetComponent<RectTransform>(), CEDMBJEDOJC);
		}
		else
		{
			BDJGFCCJHMF.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
	}

	private void CEDMBJEDOJC()
	{
		OCGDJKHNEEP.DAIPNOIIEED();
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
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

	public CCCLAPKGJFN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as DBAOLJCDGPE;
	}

	private void EOOFMNPJJBD(uint IHCHOJFOAAJ)
	{
		EOOFMNPJJBD(IHCHOJFOAAJ, GBDIEGOIIHH: true);
	}

	private void BEGCLNMDGJJ(int JFDBEBMJNEE)
	{
		KPOGNDKECED.GDHKJHHKLAN(JFDBEBMJNEE);
	}

	private void EOOFMNPJJBD(uint IHCHOJFOAAJ, bool GBDIEGOIIHH, List<uint> FGMGCGCNMFP = null)
	{
		Singleton<AccountNetCmdHandler>.Instance.HEAIKAEBFFH(IHCHOJFOAAJ);
		FPENNOGGDOF.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		OCGDJKHNEEP.ODGIHIMLGOH(IHCHOJFOAAJ);
		PHGLEGNIEAB = IHCHOJFOAAJ;
		CCIHMFCHFHP.Clear();
		FIBMDLIFGEI(IHCHOJFOAAJ, CCIHMFCHFHP);
		if (GBDIEGOIIHH)
		{
			for (int i = 0; i < KOPPIJJNKKG.Count; i++)
			{
				KOPPIJJNKKG.set_Item(i, (KDDAAFEOACL)null);
			}
		}
		BCKJLEFFNKM(CCIHMFCHFHP);
		OBOEPKHJEBJ.KJKHOEOBEPE(CCIHMFCHFHP.Count == 0);
		BLHKGHIELEL.ELJBEGGFCNM(CCIHMFCHFHP);
		BLHKGHIELEL.ADAEDOPGKGA();
		if (FGMGCGCNMFP != null && FGMGCGCNMFP.Count > 0)
		{
			for (int j = 0; j < KOPPIJJNKKG.Count; j++)
			{
				KOPPIJJNKKG.set_Item(j, (KDDAAFEOACL)null);
			}
			for (int k = 0; k < FGMGCGCNMFP.Count; k++)
			{
				for (int l = 0; l < CCIHMFCHFHP.Count; l++)
				{
					if (CCIHMFCHFHP.get_Item(l).OMPKIALFHKL == FGMGCGCNMFP.get_Item(k))
					{
						KOPPIJJNKKG.set_Item(k, new KDDAAFEOACL
						{
							JGHOMMNALCB = l,
							HFFBNOLPGEK = CCIHMFCHFHP.get_Item(l)
						});
					}
				}
			}
		}
		EDHAGIKDPNP();
		AGKEILBEEGA();
	}

	private void BCKJLEFFNKM(List<EOICOPLMKAL> GEHCNAAFFDM)
	{
		List<EOICOPLMKAL> list = new List<EOICOPLMKAL>();
		for (int i = 0; i < OICPEEMKOGH.Count; i++)
		{
			for (int j = 0; j < GEHCNAAFFDM.Count; j++)
			{
				if (GEHCNAAFFDM.get_Item(j).IHCHOJFOAAJ == OICPEEMKOGH.get_Item(i))
				{
					list.Add(GEHCNAAFFDM.get_Item(j));
					break;
				}
			}
		}
		for (int k = 0; k < GEHCNAAFFDM.Count; k++)
		{
			if (!OICPEEMKOGH.Contains((uint)GEHCNAAFFDM.get_Item(k).BJHIGAPDGBP))
			{
				list.Add(GEHCNAAFFDM.get_Item(k));
			}
		}
		CCIHMFCHFHP = list;
		if (IEHJGDFOIFB.CJDNFHLNMFP == MMKFFMBNHMK.Explore)
		{
			CCIHMFCHFHP = CCIHMFCHFHP.OrderBy((EOICOPLMKAL o) => Singleton<EJNANJKMKOA>.Instance.OHIHBOAOKAO(o.OMPKIALFHKL) switch
			{
				PHECHOFHFIP.InFight => 1, 
				PHECHOFHFIP.Repair => 2, 
				_ => 0, 
			}).ToList();
		}
		else if (IEHJGDFOIFB.CJDNFHLNMFP == MMKFFMBNHMK.RebukeBoos)
		{
			CCIHMFCHFHP = CCIHMFCHFHP.OrderBy((EOICOPLMKAL o) => Singleton<DJPFBGFCPHG>.Instance.OHIHBOAOKAO(o.OMPKIALFHKL) ? 1 : 0).ToList();
		}
	}

	private void EDHAGIKDPNP()
	{
		LGOAGAMPKKG?.EDHAGIKDPNP(KOPPIJJNKKG);
	}

	public uint GMAAJDPGHCK()
	{
		return PHGLEGNIEAB;
	}

	public void JAIFPKODHHJ(uint GLMHFKJLMDP, KDDAAFEOACL AHIMLLJCLLP)
	{
		bool flag = false;
		for (int i = 0; i < KOPPIJJNKKG.Count; i++)
		{
			if (KOPPIJJNKKG.get_Item(i) == null || GLMHFKJLMDP != KOPPIJJNKKG.get_Item(i).BJHIGAPDGBP)
			{
				continue;
			}
			for (int j = 0; j < OICPEEMKOGH.Count; j++)
			{
				if (OICPEEMKOGH.get_Item(j) == GLMHFKJLMDP)
				{
					OICPEEMKOGH.set_Item(j, 0u);
				}
			}
			KOPPIJJNKKG.set_Item(i, (KDDAAFEOACL)null);
			flag = true;
			break;
		}
		bool flag2 = false;
		if (!flag)
		{
			for (int k = 0; k < KOPPIJJNKKG.Count; k++)
			{
				if (KOPPIJJNKKG.get_Item(k) == null)
				{
					KDDAAFEOACL kDDAAFEOACL = new KDDAAFEOACL();
					kDDAAFEOACL.JGHOMMNALCB = AHIMLLJCLLP.JGHOMMNALCB;
					kDDAAFEOACL.HFFBNOLPGEK = AHIMLLJCLLP.HFFBNOLPGEK;
					KOPPIJJNKKG.set_Item(k, kDDAAFEOACL);
					flag2 = true;
					break;
				}
			}
		}
		if (flag2 | flag)
		{
			EDHAGIKDPNP();
		}
	}

	public void AGKEILBEEGA()
	{
		OBOEPKHJEBJ.KJKHOEOBEPE(CCIHMFCHFHP.Count == 0);
		KPOGNDKECED.NDHGHLJMJKB = CCIHMFCHFHP.Count;
		KPOGNDKECED.OOBMAFNFHCM();
	}

	private void IIJMHKGLMBP()
	{
		FHGIIILBCKC.KJKHOEOBEPE(IEHJGDFOIFB.CJDNFHLNMFP == MMKFFMBNHMK.Explore);
		HGIPJNNHALH.KJKHOEOBEPE(IEHJGDFOIFB.CJDNFHLNMFP == MMKFFMBNHMK.RebukeBoos);
		if (LGOAGAMPKKG == null)
		{
			if (IEHJGDFOIFB.CJDNFHLNMFP == MMKFFMBNHMK.Explore)
			{
				LGOAGAMPKKG = new GMOFIEPBCOD(FHGIIILBCKC, this);
			}
			else
			{
				LGOAGAMPKKG = new HBPOLOJBOGG(HGIPJNNHALH, this);
			}
			if (LGOAGAMPKKG == null)
			{
				LoggerHelper.Error("没有对应的类型");
				return;
			}
			LGOAGAMPKKG.KNJIBLECEHO(PFOBCKJMDPN);
		}
		LGOAGAMPKKG.IPPHGLHMOEI(IEHJGDFOIFB);
		EDHAGIKDPNP();
	}

	private void FIBMDLIFGEI(uint GPDKJOOIBEF, List<EOICOPLMKAL> JPFCMHEDDEJ)
	{
		JPFCMHEDDEJ.Clear();
		if (IEHJGDFOIFB.CJDNFHLNMFP == MMKFFMBNHMK.Explore)
		{
			KFKOHHDIAKG dataById = LKPKEOCIFAI.BKEBIMINHNF.GetDataById(IEHJGDFOIFB.OBABGIKACIM);
			if (dataById != null && dataById.PAPJDGEPNMB == 9)
			{
				for (int i = 0; i < dataById.HIDCBDEPNCM.Count; i++)
				{
					EOICOPLMKAL item = EOICOPLMKAL.PGNLCLGAJCO(dataById.HIDCBDEPNCM[i]);
					JPFCMHEDDEJ.Add(item);
				}
				return;
			}
		}
		if (GPDKJOOIBEF == 0)
		{
			List<EOICOPLMKAL> collection = Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK();
			JPFCMHEDDEJ.AddRange(collection);
			return;
		}
		NDHMMAOAIGH nDHMMAOAIGH = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.BFDCKDFPLCC((int)(GPDKJOOIBEF - 1));
		for (int j = 0; j < nDHMMAOAIGH.HKBCLHLLPBK(); j++)
		{
			JABKANNGELA jABKANNGELA = nDHMMAOAIGH.POAEDOKBCBL(j);
			if (jABKANNGELA.OMPKIALFHKL != 0)
			{
				JPFCMHEDDEJ.Add(EOICOPLMKAL.HDKOLHJFODF(jABKANNGELA));
			}
		}
	}

	private void GEKCNFGGLHH()
	{
		if (!(BLHKGHIELEL == null))
		{
			CCIHMFCHFHP.Clear();
			List<EOICOPLMKAL> gEHCNAAFFDM = BLHKGHIELEL.FNOOFEDENDP() as List<EOICOPLMKAL>;
			BCKJLEFFNKM(gEHCNAAFFDM);
			AGKEILBEEGA();
			EDHAGIKDPNP();
		}
	}

	private int BHDJEGBCLNP()
	{
		int num = 0;
		for (int i = 0; i < KOPPIJJNKKG.Count; i++)
		{
			if (KOPPIJJNKKG.get_Item(i) != null)
			{
				num++;
			}
		}
		return num;
	}

	private void BBEGHJDADEJ(bool ALBOBPKHLJH)
	{
		if (ALBOBPKHLJH)
		{
			FPENNOGGDOF.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		else
		{
			FPENNOGGDOF.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
	}

	private void IDNDAAELNGP(EOICOPLMKAL AHIMLLJCLLP, MFGDPCEMNDN OIAPNLFMIFI)
	{
		if (IEHJGDFOIFB.CJDNFHLNMFP == MMKFFMBNHMK.Explore)
		{
			switch (Singleton<EJNANJKMKOA>.Instance.OHIHBOAOKAO(AHIMLLJCLLP.OMPKIALFHKL))
			{
			case PHECHOFHFIP.Repair:
			{
				string arg = DKPKAKAEJLO.JEMMALGLOMD((uint)DKPKAKAEJLO.EIJPPNMLCKK((int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(), 5, 0) - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399364), arg));
				return;
			}
			case PHECHOFHFIP.InFight:
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(399365));
				return;
			}
		}
		else if (Singleton<DJPFBGFCPHG>.Instance.OHIHBOAOKAO(AHIMLLJCLLP.OMPKIALFHKL))
		{
			string arg2 = DKPKAKAEJLO.JEMMALGLOMD((uint)DKPKAKAEJLO.EIJPPNMLCKK((int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(), 5, 0) - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399366), arg2));
			return;
		}
		EHONBEPNAOA eHONBEPNAOA = OIAPNLFMIFI as EHONBEPNAOA;
		bool flag = LDCGGOLOJND((uint)AHIMLLJCLLP.IHCHOJFOAAJ);
		if (BHDJEGBCLNP() != NFPLENHMGFK || flag)
		{
			JAIFPKODHHJ((uint)AHIMLLJCLLP.BJHIGAPDGBP, eHONBEPNAOA.KDDAAFEOACL);
			OIAPNLFMIFI.FDCCAGAIPBJ(!flag);
			OIAPNLFMIFI.ELFBCDHENMN(!flag);
		}
	}
}
