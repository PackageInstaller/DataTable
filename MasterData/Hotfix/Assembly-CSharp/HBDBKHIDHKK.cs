using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HBDBKHIDHKK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class LJBFHJDBMON
	{
		public uint GLMHFKJLMDP;

		public LJBFHJDBMON()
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

	[CompilerGenerated]
	private sealed class MKJEKICOLAE
	{
		public uint equippedSkinId;

		internal int MMECLANJEJP(uint a, uint b)
		{
			if (a == 0 && b == 0)
			{
				return 0;
			}
			if (a == 0)
			{
				return -1;
			}
			if (b == 0)
			{
				return 1;
			}
			int num = HDHAFBCMOAM(a, equippedSkinId);
			int num2 = HDHAFBCMOAM(b, equippedSkinId);
			if (num != num2)
			{
				return num.CompareTo(num2);
			}
			uint value = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(a, ignoreEmpty: true)?.CJNEODFGAGP ?? 0;
			return (LKPKEOCIFAI.HOPDEKKEICI.GetDataById(b, ignoreEmpty: true)?.CJNEODFGAGP ?? 0).CompareTo(value);
		}

		public MKJEKICOLAE()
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

	private uint FPFOLIDNJCA;

	private uint BDDOIBNAPPN;

	private readonly List<uint> OGIGFOPFBFJ = new List<uint>();

	private UIWeaponModelParameters ADLKMGNCJNE;

	private Image FIPOBKMHLGI;

	private GameObject PPFFIPNIGAE;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Button NLHEFBAELJH;

	private Image GBAMFAAOPBD;

	private Text BFHCDDBABKH;

	private Image DAAFDIPNBBK;

	private Text NGCELIHOJCI;

	private RectTransform CFCEFBJPPAE;

	private GFButton PFICCGLGOPF;

	private Image FMEHMGFGOMO;

	private Text BPDEAKALPEC;

	private Text DAMDBKGGHLJ;

	private Image PKNCDJPOCAL;

	private GFButton HACJHOFGBCN;

	private SuperGridScrollerController FJEHBKJBKCM;

	private RectTransform NCHPDJBFEPD;

	private RectTransform BIADDINIJDP;

	private RectTransform BKIDOOJCIDP;

	private Button IKEPEGMNMKD;

	private RectTransform DPNHKBFFPDN;

	private RectTransform JPGINGOGKDN;

	private Text PNMKMEOGFPN;

	private GFButton GEIJIKDLDPO;

	private TextImgColorList NLCOJDICEGB;

	private RectTransform BHNFPHEOOOF;

	private RectTransform JFABOIMIEPG;

	private HFGECEDBIFI IADCFBGBEMO => Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE(OPAIOHOAACK.DarKovTeamShow) as HFGECEDBIFI;

	private void BJCBPJDFKNI(DAFEOHMFIMB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return;
		}
		bool flag = EGBOLLLNLNK(OIAPNLFMIFI.PELAELOMLDL) && NGIDAHAONBI(OIAPNLFMIFI.PELAELOMLDL);
		if (flag)
		{
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("ESHandbookInternalRedRoot/ESHandbook_Skin_Root");
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("ESMainPanelRedRoot/ESMainPanel_Formation");
		}
		if (OIAPNLFMIFI.PELAELOMLDL == BDDOIBNAPPN)
		{
			if (flag)
			{
				BAPPOIICHEK();
				FJEHBKJBKCM?.OOBMAFNFHCM();
			}
			return;
		}
		BDDOIBNAPPN = OIAPNLFMIFI.PELAELOMLDL;
		if (flag)
		{
			BAPPOIICHEK();
		}
		FJEHBKJBKCM?.OOBMAFNFHCM();
		KFGLJNIIOII();
		AIFJJKOPINP();
		CGBMGEDJEOK.GIHGGCIHBLK(1020027);
	}

	private static bool NGIDAHAONBI(uint JCLIANGLPBP)
	{
		if (JCLIANGLPBP == 0 || !EGBOLLLNLNK(JCLIANGLPBP) || !EEFLOMGHFBJ(JCLIANGLPBP))
		{
			return false;
		}
		uint num = MHJIIPMGNOD.HNMIJFMKPCO(JCLIANGLPBP);
		if (num == 0)
		{
			return false;
		}
		Singleton<BJMKLHLNMJL>.Instance.KMNODLGBOFE(335u, num);
		return true;
	}

	protected override void EOOJECNCONI(IMHOCDOPHBO MKNJOJLENFF, bool LNNJAJPDCIK)
	{
		base.EOOJECNCONI(MKNJOJLENFF, LNNJAJPDCIK);
		ICAMHLAKDGH();
	}

	[CompilerGenerated]
	private void OHCHGODGHHP(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			IGFFADOCADG();
			PDOCNHDPILG.MEHAAEBGLAJ(2027011);
		}
	}

	private void MJCEGMDHBFN(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponSkinChrChangeDialog, new NBDOLFOBKKP.KNOKMELACEA
		{
			GLMHFKJLMDP = FPFOLIDNJCA,
			FLLFACFFEFA = MGOPHNFALDN
		});
	}

	private void CDFIJMLHHGD()
	{
		if (!(ADLKMGNCJNE == null))
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ADLKMGNCJNE);
			ADLKMGNCJNE = null;
		}
	}

	private static bool GPJKMPCAANA(uint GLMHFKJLMDP)
	{
		return Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(GLMHFKJLMDP)?.PCPFALMGEFF ?? false;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FPLICBKKEGM();
	}

	private void KFGLJNIIOII()
	{
		bool flag = BDDOIBNAPPN == 0;
		KMNNAKMEPGJ kMNNAKMEPGJ = (flag ? null : LKPKEOCIFAI.MGADKEJCHOL.GetDataById(BDDOIBNAPPN, ignoreEmpty: true));
		MKMOGDHAEGO mKMOGDHAEGO = (flag ? null : LKPKEOCIFAI.HOPDEKKEICI.GetDataById(BDDOIBNAPPN, ignoreEmpty: true));
		uint num = mKMOGDHAEGO?.FABHGKBLCDP ?? 0;
		OIJFLKHENML oIJFLKHENML = ((num == 0) ? null : LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num, ignoreEmpty: true));
		bool flag2 = EGBOLLLNLNK(BDDOIBNAPPN);
		bool flag3 = BDDOIBNAPPN == KAAFCJGEMDK(FPFOLIDNJCA);
		bool flag4 = GPJKMPCAANA(FPFOLIDNJCA);
		bool flag5 = flag2 && !flag3 && !flag4;
		bool jLDANEKNAAH = kMNNAKMEPGJ?.GCIAFDBOAMP != null && kMNNAKMEPGJ.GCIAFDBOAMP.Count > 0;
		CFCEFBJPPAE.KJKHOEOBEPE(jLDANEKNAAH);
		BHNFPHEOOOF.KJKHOEOBEPE(flag5);
		BIADDINIJDP.KJKHOEOBEPE(!flag2);
		BKIDOOJCIDP.KJKHOEOBEPE((flag2 && !flag3) & flag4);
		DPNHKBFFPDN.KJKHOEOBEPE(flag2 & flag3);
		JPGINGOGKDN.KJKHOEOBEPE(!flag2);
		GBAMFAAOPBD.KJKHOEOBEPE(!flag);
		GEIJIKDLDPO.KJKHOEOBEPE(!flag);
		NCHPDJBFEPD.KJKHOEOBEPE(!flag && !flag5);
		bool flag6 = mKMOGDHAEGO?.IICELMMHJHB ?? false;
		if (!flag && GBAMFAAOPBD != null)
		{
			string oICLNGFHCKK = (flag6 ? "UIRes/Sprites/GeneralUI/Icon_WeaponSkin_Effect" : "UIRes/Sprites/GeneralUI/Icon_WeaponSkin");
			GBAMFAAOPBD.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(oICLNGFHCKK));
			List<Color> list = ((NLCOJDICEGB != null) ? NLCOJDICEGB.ImageColor : null);
			int num2 = (flag6 ? 1 : 0);
			if (list != null && num2 < list.Count)
			{
				GBAMFAAOPBD.color = list.get_Item(num2);
			}
		}
		if (BFHCDDBABKH != null)
		{
			Text bFHCDDBABKH = BFHCDDBABKH;
			string text;
			if (flag)
			{
				text = HOMJKCMHFCE.OEFJKLGKDEC(2027013);
			}
			else
			{
				text = ((oIJFLKHENML != null && oIJFLKHENML.LOFOELMBDBM != null) ? oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE : string.Empty);
			}
			bFHCDDBABKH.text = text;
		}
		int lLHOLOLDGHL = oIJFLKHENML?.LLHOLOLDGHL ?? 1;
		if (DAAFDIPNBBK != null)
		{
			DAAFDIPNBBK.color = HOMJKCMHFCE.BNKHNBLJLLJ(lLHOLOLDGHL, DAAFDIPNBBK.color.a);
		}
		if (NGCELIHOJCI != null)
		{
			NGCELIHOJCI.text = ((oIJFLKHENML != null && oIJFLKHENML.HPIFBBHAPHL != null) ? oIJFLKHENML.HPIFBBHAPHL.EFBNCCHMFCE : string.Empty);
		}
		if (PNMKMEOGFPN != null)
		{
			PNMKMEOGFPN.text = ((!flag2 && mKMOGDHAEGO != null && mKMOGDHAEGO.GIJJAKIBKHF != null) ? mKMOGDHAEGO.GIJJAKIBKHF.EFBNCCHMFCE : string.Empty);
		}
	}

	private void MJMELLBEMEI(GameObject PJIBLJBPEAO)
	{
		if (BDDOIBNAPPN != 0)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESHandbookKillEffectVideoDialog, new CAMJOBJEOLF.BGPIPNMKCNC
			{
				JCLIANGLPBP = BDDOIBNAPPN
			});
		}
	}

	private void MFOEHOFKJFL()
	{
		OGIGFOPFBFJ.Clear();
		OGIGFOPFBFJ.Add(0u);
		IEDPEDKKNKN dataById = LKPKEOCIFAI.OMGIPFGHBNP.GetDataById(FPFOLIDNJCA, ignoreEmpty: true);
		if (dataById?.BJHIGAPDGBP != null)
		{
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				uint num = dataById.BJHIGAPDGBP[i];
				if (LKPKEOCIFAI.MGADKEJCHOL.GetDataById(num, ignoreEmpty: true) != null)
				{
					OGIGFOPFBFJ.Add(num);
				}
			}
		}
		uint num2 = KAAFCJGEMDK(FPFOLIDNJCA);
		BDDOIBNAPPN = (OGIGFOPFBFJ.Contains(num2) ? num2 : 0u);
		BAPPOIICHEK();
		if (!(FJEHBKJBKCM == null))
		{
			FJEHBKJBKCM.FNDPOPNPFMI = HPIPDJHBLHP;
			FJEHBKJBKCM.PLPAJEHLGFB = EEOGGIKLOHI;
			FJEHBKJBKCM.NDHGHLJMJKB = OGIGFOPFBFJ.Count;
			FJEHBKJBKCM.OOBMAFNFHCM();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (NLHEFBAELJH != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject BPHHALPPCME) =>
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
			};
		}
		if (IKEPEGMNMKD != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(IKEPEGMNMKD).onClick = BFEBKHCDNNO;
		}
		if (HACJHOFGBCN != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HACJHOFGBCN).onClick = MJCEGMDHBFN;
		}
		if (GEIJIKDLDPO != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GEIJIKDLDPO).onClick = KCEGLDGAOAN;
		}
		if (PFICCGLGOPF != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(PFICCGLGOPF).onClick = MJMELLBEMEI;
		}
		MFOEHOFKJFL();
		OBOPBKDKHHB();
		KFGLJNIIOII();
	}

	private uint EPJBDIMNCBN()
	{
		NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.EBHGMHPHHAE(FPFOLIDNJCA, out var _);
		if (nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA != 0)
		{
			return nJEDNGHNLKB.LPPNHNIELOA;
		}
		return LKPKEOCIFAI.GEMJPDLAIME.GetDataById(FPFOLIDNJCA, ignoreEmpty: true)?.JLIBOCHGJIE ?? 0;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		GBAMFAAOPBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SkinIcon");
		BFHCDDBABKH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkinName");
		DAAFDIPNBBK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgQualityLine");
		NGCELIHOJCI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextDesc");
		CFCEFBJPPAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Exclusive");
		PFICCGLGOPF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Exclusive");
		FMEHMGFGOMO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrAvatar1");
		BPDEAKALPEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrName1");
		DAMDBKGGHLJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrName2");
		PKNCDJPOCAL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrAvatar2");
		HACJHOFGBCN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Chr");
		FJEHBKJBKCM = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpSkinsList");
		NCHPDJBFEPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Desc");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		BKIDOOJCIDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Use");
		IKEPEGMNMKD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Use");
		DPNHKBFFPDN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Ing");
		JPGINGOGKDN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RightBottomLock");
		PNMKMEOGFPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LockDes");
		GEIJIKDLDPO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnSkin");
		NLCOJDICEGB = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Icon");
		BHNFPHEOOOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Have");
		JFABOIMIEPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChange");
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		ICAMHLAKDGH();
		AIFJJKOPINP();
	}

	private static bool EEFLOMGHFBJ(uint JCLIANGLPBP)
	{
		if (JCLIANGLPBP == 0 || !EGBOLLLNLNK(JCLIANGLPBP))
		{
			return false;
		}
		uint num = MHJIIPMGNOD.HNMIJFMKPCO(JCLIANGLPBP);
		if (num == 0)
		{
			return false;
		}
		return Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(335u, num);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		IDGNHGEMOJN(NMBFAHLNFFF: false, OOHHLECCPLB: false);
	}

	public HBDBKHIDHKK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is LJBFHJDBMON lJBFHJDBMON)
		{
			FPFOLIDNJCA = lJBFHJDBMON.GLMHFKJLMDP;
		}
	}

	private void KCEGLDGAOAN(GameObject PJIBLJBPEAO)
	{
		MKMOGDHAEGO mKMOGDHAEGO = ((BDDOIBNAPPN == 0) ? null : LKPKEOCIFAI.HOPDEKKEICI.GetDataById(BDDOIBNAPPN, ignoreEmpty: true));
		GNHHLMOFCEC.LIDIICAHPEO nIBPJNFAFLJ = ((mKMOGDHAEGO != null && mKMOGDHAEGO.IICELMMHJHB) ? GNHHLMOFCEC.LIDIICAHPEO.WeaponSkinEffect : GNHHLMOFCEC.LIDIICAHPEO.WeaponSkinNormal);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkinDescriptionDialog, new GNHHLMOFCEC.GNHFFGNCPFF(null, nIBPJNFAFLJ));
	}

	private void ICAMHLAKDGH()
	{
		IADCFBGBEMO?.FCHGPGONDMM(KGLHBNLBMMA: true);
		IADCFBGBEMO?.PFICLEPBOCG();
		DGBOGOPLBBG();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		ICAMHLAKDGH();
	}

	public void MGOPHNFALDN(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP != 0 && GLMHFKJLMDP != FPFOLIDNJCA)
		{
			FPFOLIDNJCA = GLMHFKJLMDP;
			MFOEHOFKJFL();
			OBOPBKDKHHB();
			KFGLJNIIOII();
			AIFJJKOPINP();
		}
	}

	private void BAPPOIICHEK()
	{
		MKJEKICOLAE CS_0024_003C_003E8__locals3 = new MKJEKICOLAE();
		CS_0024_003C_003E8__locals3.equippedSkinId = KAAFCJGEMDK(FPFOLIDNJCA);
		OGIGFOPFBFJ.Sort((uint a, uint b) =>
		{
			if (a == 0 && b == 0)
			{
				return 0;
			}
			if (a == 0)
			{
				return -1;
			}
			if (b == 0)
			{
				return 1;
			}
			int num = HDHAFBCMOAM(a, CS_0024_003C_003E8__locals3.equippedSkinId);
			int num2 = HDHAFBCMOAM(b, CS_0024_003C_003E8__locals3.equippedSkinId);
			if (num != num2)
			{
				return num.CompareTo(num2);
			}
			uint value = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(a, ignoreEmpty: true)?.CJNEODFGAGP ?? 0;
			return (LKPKEOCIFAI.HOPDEKKEICI.GetDataById(b, ignoreEmpty: true)?.CJNEODFGAGP ?? 0).CompareTo(value);
		});
	}

	private void LBFEKKAGJNJ()
	{
		PPFFIPNIGAE?.SetActive(value: false);
		FIPOBKMHLGI = null;
		PPFFIPNIGAE = null;
		IADCFBGBEMO?.NODKDPDFPGD(ECACABAAFDJ: false);
	}

	private unsafe static CCLIEPEBJPB HKBNEAIHIGM(uint EICKOKPLAJM, uint JCLIANGLPBP = 0u)
	{
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected I8, but got Unknown
		//IL_000e: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0004: Stack underflow*/ > -32)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((long[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/] = /*Error near IL_0007: Stack underflow*/% /*Error near IL_0007: Stack underflow*/;
		if ((int)/*Error near IL_000d: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ >= 4)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0011: Stack underflow*/;
		/*Error near IL_0011: Unknown opcode: 0x24*/;
	}

	private UIWeaponModelParameters JFLACFJJPJJ(CCLIEPEBJPB GCJKPDLBMCJ)
	{
		UIWeaponModelParametersController.FDCLJMGBONH fDCLJMGBONH = (UIWeaponModelParametersController.FDCLJMGBONH)GCJKPDLBMCJ.NLCEOGLCJCH;
		uint num = GCJKPDLBMCJ.HGMCBKNLAEM.LIAKJDDNDCD();
		string lJOKKHADJFE = string.Concat(UIWeaponModelParametersController.parametersSavePath, fDCLJMGBONH, "_", num, ".asset");
		if (ADLKMGNCJNE != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ADLKMGNCJNE);
		}
		ADLKMGNCJNE = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<UIWeaponModelParameters>(lJOKKHADJFE);
		return ADLKMGNCJNE;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		AIFJJKOPINP();
	}

	[CompilerGenerated]
	private void GLDBONHCHJN(GameObject BPHHALPPCME)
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

	private void FPLICBKKEGM()
	{
		IDGNHGEMOJN(NMBFAHLNFFF: false, OOHHLECCPLB: false);
		IADCFBGBEMO?.LDKOOJIPNPH();
		LBFEKKAGJNJ();
		CDFIJMLHHGD();
	}

	private void DGBOGOPLBBG()
	{
		GameObject gameObject = IADCFBGBEMO?.CMPJKPJFDBN;
		if (gameObject == null)
		{
			return;
		}
		PPFFIPNIGAE = gameObject.transform.Find("UICharacterCamera/3DCanvas")?.gameObject;
		if (!(PPFFIPNIGAE == null))
		{
			FIPOBKMHLGI = PPFFIPNIGAE.transform.Find("Panel")?.GetComponent<Image>();
			if (!(FIPOBKMHLGI == null))
			{
				FIPOBKMHLGI.transform.Find("Mask").KJKHOEOBEPE(JLDANEKNAAH: false);
				FIPOBKMHLGI.sprite = Singleton<JIHMNDGPNMF>.Instance.CMOFDBMNOHJ("Img_ESWeapon_Bg");
				KBEBLHEANKM.CKHENGIOEJI(PPFFIPNIGAE.transform, KBEBLHEANKM.HFBHJCMDEBI);
				PPFFIPNIGAE.SetActive(value: true);
				IADCFBGBEMO?.NODKDPDFPGD(ECACABAAFDJ: true);
			}
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		ICAMHLAKDGH();
		AIFJJKOPINP();
	}

	private void BFEBKHCDNNO(GameObject PJIBLJBPEAO)
	{
		if (FPFOLIDNJCA == 0 || !EGBOLLLNLNK(BDDOIBNAPPN) || !GPJKMPCAANA(FPFOLIDNJCA) || BDDOIBNAPPN == KAAFCJGEMDK(FPFOLIDNJCA))
		{
			return;
		}
		Singleton<MHJIIPMGNOD>.Instance.KNHAGJBONPO(FPFOLIDNJCA, BDDOIBNAPPN, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				IGFFADOCADG();
				PDOCNHDPILG.MEHAAEBGLAJ(2027011);
			}
		});
	}

	private void BMCFIAHOJCJ()
	{
		IGPABLEBJFG(KGLHBNLBMMA: true);
	}

	private void OBOPBKDKHHB()
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(FPFOLIDNJCA, ignoreEmpty: true);
		string text = ((dataById != null && dataById.LOFOELMBDBM != null) ? dataById.LOFOELMBDBM.EFBNCCHMFCE : string.Empty);
		Sprite iFECOKPIPNB = APCFNMEIDEM.CDALNEDOMKA(FPFOLIDNJCA);
		if (FMEHMGFGOMO != null)
		{
			FMEHMGFGOMO.NOKAKOLECDM(iFECOKPIPNB);
		}
		if (PKNCDJPOCAL != null)
		{
			PKNCDJPOCAL.NOKAKOLECDM(iFECOKPIPNB);
		}
		if (BPDEAKALPEC != null)
		{
			BPDEAKALPEC.text = text;
		}
		if (DAMDBKGGHLJ != null)
		{
			DAMDBKGGHLJ.text = text;
		}
		KMBAJPMLOEA();
	}

	private void AIFJJKOPINP()
	{
		uint num = EPJBDIMNCBN();
		if (num == 0)
		{
			return;
		}
		AFNLIALJFKH dataById = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(num, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		uint num2 = BDDOIBNAPPN;
		if (num2 == 0)
		{
			CKDBDGAELKE dataById2 = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(num, ignoreEmpty: true);
			if (dataById2 != null)
			{
				num2 = dataById2.HPCACJFFBEO;
			}
		}
		CCLIEPEBJPB gCJKPDLBMCJ = HKBNEAIHIGM(dataById.HPHLNJKNOOL, num2);
		UIWeaponModelParameters oIPNMIIEPGM = JFLACFJJPJJ(gCJKPDLBMCJ);
		IADCFBGBEMO?.AIFJJKOPINP(gCJKPDLBMCJ, oIPNMIIEPGM, HOOEMEJEBBK: false, HJLGCBDDHKM: false, DMDLDAAANGE: false, BDPDMJCOIMM: true);
		bool nMBFAHLNFFF = EGBOLLLNLNK(BDDOIBNAPPN);
		IDGNHGEMOJN(nMBFAHLNFFF);
	}

	private static uint KAAFCJGEMDK(uint GLMHFKJLMDP)
	{
		return Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(GLMHFKJLMDP)?.CMNLKANEFNO ?? 0;
	}

	private void IDGNHGEMOJN(bool NMBFAHLNFFF, bool OOHHLECCPLB = true)
	{
		if (NMBFAHLNFFF)
		{
			Singleton<KCKFAOPPOGK>.Instance.DEMGDPBGADO();
			IADCFBGBEMO?.CBMCAILKABF();
			IADCFBGBEMO?.GCHNGCCDNDI(IHHNICELKCL, BMCFIAHOJCJ);
			return;
		}
		IADCFBGBEMO?.GCHNGCCDNDI(null, null);
		IADCFBGBEMO?.IFPPPPHFMBE();
		Singleton<KCKFAOPPOGK>.Instance.ACBMPDLGHJG();
		if (OOHHLECCPLB)
		{
			IGPABLEBJFG(KGLHBNLBMMA: true);
		}
	}

	private void IGFFADOCADG()
	{
		FJEHBKJBKCM?.OOBMAFNFHCM();
		KFGLJNIIOII();
	}

	private void KMBAJPMLOEA()
	{
		List<uint> list = new List<uint>();
		MHJIIPMGNOD.KOIDBCIOKCD(list);
		bool flag = list.Count > 1;
		JFABOIMIEPG.KJKHOEOBEPE(flag);
		if (HACJHOFGBCN != null)
		{
			HACJHOFGBCN.interactable = flag;
		}
	}

	private void HPIPDJHBLHP(LoopGridViewItem FJBGLHBOJJI)
	{
		FJBGLHBOJJI.DMLAAAJAFLL = new DAFEOHMFIMB(FJBGLHBOJJI.HEBBAPGFALO);
	}

	private void IGPABLEBJFG(bool KGLHBNLBMMA)
	{
		if (!(KNLOEPNJDIK == null))
		{
			KNLOEPNJDIK.ResetTrigger("FadeIn");
			KNLOEPNJDIK.ResetTrigger("FadeOut");
			KNLOEPNJDIK.SetTrigger(KGLHBNLBMMA ? "FadeIn" : "FadeOut");
		}
	}

	private static bool EGBOLLLNLNK(uint JCLIANGLPBP)
	{
		return MHJIIPMGNOD.DMNLNFKPPFN(JCLIANGLPBP);
	}

	private static int HDHAFBCMOAM(uint JCLIANGLPBP, uint AEDHGDHMLHI)
	{
		if (JCLIANGLPBP == AEDHGDHMLHI)
		{
			return 0;
		}
		if (!EGBOLLLNLNK(JCLIANGLPBP))
		{
			return 3;
		}
		if (!EEFLOMGHFBJ(JCLIANGLPBP))
		{
			return 2;
		}
		return 1;
	}

	private void EEOGGIKLOHI(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is DAFEOHMFIMB dAFEOHMFIMB && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < OGIGFOPFBFJ.Count)
		{
			uint num = OGIGFOPFBFJ.get_Item(JFDBEBMJNEE);
			dAFEOHMFIMB.PKBKGFGNFBL(num, JFDBEBMJNEE, num == KAAFCJGEMDK(FPFOLIDNJCA), num == BDDOIBNAPPN, EEFLOMGHFBJ(num), BJCBPJDFKNI);
		}
	}

	private void IHHNICELKCL()
	{
		IGPABLEBJFG(KGLHBNLBMMA: false);
	}
}
