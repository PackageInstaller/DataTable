using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HDFPBJPOIEO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private enum NDGFANONICO
	{
		None,
		Skill,
		Talent,
		Weapon,
		WeaponParts,
		Pattern,
		PatternData
	}

	[CompilerGenerated]
	private sealed class BHNHFJOENIM
	{
		public int i;

		public HDFPBJPOIEO _003C_003E4__this;

		internal void MCFGJCPDPEH()
		{
			_003C_003E4__this.MJCEGMDHBFN(i);
		}

		public BHNHFJOENIM()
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
	private sealed class GDHOBKDDOOK
	{
		public HDFPBJPOIEO _003C_003E4__this;

		public EOICOPLMKAL gunCmdData;

		public CCLIEPEBJPB weaponCmdData;

		internal void FLNHDLDPCLF()
		{
			if (gunCmdData.DKNLBJLDEBP != null)
			{
				_003C_003E4__this.DIIKGCEKDLK.ELENPDOMPDI(gunCmdData.DKNLBJLDEBP, _003C_003E4__this.KMLOMNGMDDG, _003C_003E4__this.MIFBNKMEBDL);
				_003C_003E4__this.AJEODGCDBDF(NDGFANONICO.Pattern);
			}
			else if (gunCmdData.JJDBINEHHEK >= LKPKEOCIFAI.NFHGNKKDPII.HIOMCEOGCLE)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(390459));
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(398052));
			}
		}

		internal void LBEJJBAHMAA()
		{
			_003C_003E4__this.DLHOFPKCGOE.PKBKGFGNFBL(weaponCmdData, gunCmdData);
			_003C_003E4__this.AJEODGCDBDF(NDGFANONICO.Weapon);
		}

		public GDHOBKDDOOK()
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
	private sealed class OABIGCFJGCO
	{
		public OEDHFKOHAFO.GKEFFGMGNHM skillData;

		public GDHOBKDDOOK CS_0024_003C_003E8__locals1;

		internal void MLBBCEMBLOG()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.KPBNEIKBOFI.GAFICLJDAFO(skillData, CS_0024_003C_003E8__locals1.gunCmdData);
			CS_0024_003C_003E8__locals1._003C_003E4__this.AJEODGCDBDF(NDGFANONICO.Skill);
		}

		public OABIGCFJGCO()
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
	private sealed class MNJEIKFABNB
	{
		public PACDLCIAFCK modData;

		public GDHOBKDDOOK CS_0024_003C_003E8__locals2;

		internal void NJCBKJAAKDC(uint slotId)
		{
			if (modData == null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(102219));
				return;
			}
			CS_0024_003C_003E8__locals2._003C_003E4__this.DMCLBPEPIDN.PKBKGFGNFBL(modData, CS_0024_003C_003E8__locals2.weaponCmdData);
			CS_0024_003C_003E8__locals2._003C_003E4__this.AJEODGCDBDF(NDGFANONICO.WeaponParts);
		}

		public MNJEIKFABNB()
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
	private sealed class EJNINCKGJNH
	{
		public FKLGDKPLALF chip;

		public GDHOBKDDOOK CS_0024_003C_003E8__locals3;

		public EJNINCKGJNH()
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

		internal void NCOIDOLOLAA()
		{
			if (chip == null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903469));
				return;
			}
			CS_0024_003C_003E8__locals3._003C_003E4__this.HEOHIFMAOCM.PKBKGFGNFBL(chip, CS_0024_003C_003E8__locals3._003C_003E4__this.MIFBNKMEBDL);
			CS_0024_003C_003E8__locals3._003C_003E4__this.AJEODGCDBDF(NDGFANONICO.PatternData);
		}
	}

	private List<EOICOPLMKAL> DJLFGDPMBPO;

	private int BLJNMMANHOK;

	private bool EFEFIKBLKCL;

	private bool IDAEPBDCLCB;

	private IOBBKKODLHL FFPIMIKCOJG;

	private PIGNBOCOGBL NOLNOKJGKIB;

	private NNIBKCGLBNI GNLDLBNGGJK;

	private Text CJKEPPBLBGN;

	private Transform LKIOGOLDHNA;

	private List<LHDCBCOHPPK> CLILMNCKOAG = new List<LHDCBCOHPPK>();

	private List<BEFMHOBJMMC> IACMCGPGCMK = new List<BEFMHOBJMMC>();

	private List<OEDHFKOHAFO.GKEFFGMGNHM> DHCJMIMGHOL = new List<OEDHFKOHAFO.GKEFFGMGNHM>(5);

	private List<PLAKFAMEBBO> KIEJLPFAFKE = new List<PLAKFAMEBBO>(5);

	private EJBPBECHIMK KPBNEIKBOFI;

	private MJHJCPICCOD OIDNNACODFJ;

	private HDGPBJKFKEF DLHOFPKCGOE;

	private List<LPMPFEKKBHL> KGGKJBMLEIA = new List<LPMPFEKKBHL>();

	private JENKGEPLCEK DMCLBPEPIDN;

	private KBFEKHJKMDG BJLHHGHGOOC;

	private JNCCICMMLGM EKDNBHGOJIC;

	private BGEPHIFGJBK DIIKGCEKDLK;

	private List<BFKEDBKAIHM> HMNPMJNLIKC = new List<BFKEDBKAIHM>();

	private GFEDILFDGLL HEOHIFMAOCM;

	private Dictionary<int, Dictionary<PFACLNFAHKH, bool>> HHIDELPICLO;

	private Dictionary<int, Dictionary<PFACLNFAHKH, bool>> KACHAOGCCNL;

	private Transform BBFNAOKKMHF;

	private Transform KLLCHHODJAB;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform GDAFPBPJKPG;

	private Image JLAOPHIJGLJ;

	private Text DCLHIBHKHKB;

	private Image HJJFKAAPBBD;

	private ScrollListChild FKGDJHPLEML;

	private Text GAPBBEOBNKF;

	private Image PMEOOJGIODJ;

	private Text EFOJHGKKOLG;

	private Image KBGJNDJIPAD;

	private Text DODOLEDDNPE;

	private Text ANELLKOGGIJ;

	private RectTransform DPFHDIACAME;

	private RectTransform FLKILLDNPHJ;

	private ScrollListChild LINCOKOCGJO;

	private ScrollListChild HFPLCLGLAGA;

	private RectTransform BDOFFCMGNIA;

	private RectTransform CINIKOEOAON;

	private RectTransform DKLKLOPKJOO;

	private RectTransform HDBCNNNDBEF;

	private RectTransform GBIDDBNAMDB;

	private RectTransform BNBEAEKHPIM;

	private RectTransform CLACACDMBLD;

	private Button JFKOMHJDJAM;

	private ScrollListChild NNEBODKDPCK;

	private RectTransform AJPCNMAMIHE;

	private RectTransform DDNICKOBOPN;

	private RectTransform ACBMDCAFENA;

	private SuperGridScrollerController OGDHHDBAANG;

	private RectTransform DNIBIDLIOJM;

	private Text OGLNJHOHCGP;

	private Text DAJGBKPKMLC;

	private Button KMKNOACEPCD;

	private Button GAFLGPFFFFN;

	private Button HBPFOMADFGP;

	private Button ECNOKDGDNBP;

	private Button MGFHCKNBIAI;

	private Button GGJPLBNIMOB;

	private Button PGEGACNGNPN;

	private RectTransform BIEDJBHDJHC;

	private ScrollListChild EFICHHGPKNM;

	private Button MDOKDHOMPNJ;

	private Button OJHGEGIJPDD;

	private RectTransform NDKPPENOLDB;

	private RectTransform EGHOCMDMLKG;

	private ScrollListChild KDBNCPOINHJ;

	private ScrollListChild IMAIDHGHCLG;

	private Image IPFICKHANFJ;

	private GFButton PMELELDJGKJ;

	private Button EKLHLCICAGO;

	private GFButton BEDHBGKLNDO;

	private RectTransform CFCBFMABAID;

	private GFButton DEFMALEEKFM;

	private Animator ICMMGAACLEB;

	private GFButton MOEIIDMDMFP;

	private RectTransform AKJLJFKAELO;

	private GFButton MMAGKBIJNGM;

	private RectTransform CMJHJLGKAMO;

	private GFButton OBDDOEEGPAE;

	private RectTransform JJBEMAPEOHL;

	private GFButton JPLKBKGJMOJ;

	private RectTransform LEDLPAAFMOJ;

	private RectTransform JOHKNNICLEE;

	private Animator KNLOEPNJDIK;

	private Animator IJGKCFKILGG;

	private GFButton KKDJJPLEEBL;

	private GFButton GIKFLNJJPGN;

	private GFButton BOCFMIHMMMM;

	private GFButton CKLGDOJMIFL;

	private GFButton OPNDAGGBFFB;

	private GFButton CNJCHINGCAF;

	private RectTransform NIKMKJOJMCN;

	private RectTransform KENOAKPIGME;

	private Button HNMOJHGPOHH;

	private GFPSScrollInput LKIKCJOMLOJ;

	private GFPSNavigableGrid AIFLJLAJKIO;

	private GFPSNavigableGrid GJGEMLGHLKG;

	private HIDInputBindPage HFFDLHLEPHF;

	private HIDInputBindPage LPJABFPOBBN;

	private HIDInputBindPage EIBHJDPMICD;

	private RectTransform AHOJMGLAPOA;

	private RectTransform IJMIKPAMEAB;

	private Button CPIEPMHPDBO;

	private EOICOPLMKAL EPKCNLCKBAA => DJLFGDPMBPO.get_Item(BLJNMMANHOK);

	private void LJOAMEKNJMG(GameObject PJIBLJBPEAO)
	{
		if (FFPIMIKCOJG == IOBBKKODLHL.Formation_Sync)
		{
			MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(620007), (object BPNAMLNEDMJ) =>
			{
				NOLNOKJGKIB.HOLNGGADBOO(HHIDELPICLO);
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			});
		}
		else
		{
			NOLNOKJGKIB.HOLNGGADBOO(HHIDELPICLO);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	[CompilerGenerated]
	private void NHKAJPHMAIK(object BPNAMLNEDMJ)
	{
		NOLNOKJGKIB.JBNKICFEJPB();
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void BADLKOIEBBC(GameObject PJIBLJBPEAO)
	{
		MOBNNNACNEC(0u);
	}

	[CompilerGenerated]
	private void ELLNHMEMHIN(GameObject PJIBLJBPEAO)
	{
		IBJCHHLEDHA(PFACLNFAHKH.Weapon);
	}

	[CompilerGenerated]
	private void BDKLGOIDDGP(GameObject PJIBLJBPEAO)
	{
		MOBNNNACNEC(3u);
	}

	private void IDBKHCCNLGE(bool DOPNDNCHIAB, NDGFANONICO FPOPELPHALP)
	{
		if (DOPNDNCHIAB)
		{
			switch (FPOPELPHALP)
			{
			case NDGFANONICO.Skill:
				EIBHJDPMICD.enabled = true;
				break;
			case NDGFANONICO.Talent:
				HFFDLHLEPHF.enabled = true;
				break;
			case NDGFANONICO.Weapon:
				LPJABFPOBBN.enabled = true;
				break;
			}
		}
		else
		{
			EIBHJDPMICD.enabled = false;
			HFFDLHLEPHF.enabled = false;
			LPJABFPOBBN.enabled = false;
		}
	}

	[CompilerGenerated]
	private void HEHOJNABPEJ()
	{
		BLJNMMANHOK++;
		BLJNMMANHOK %= DJLFGDPMBPO.Count;
		OGDHHDBAANG.OOBMAFNFHCM();
		HPEKGOLDKMC();
	}

	private void BOGGJGEOOJG(GameObject PJIBLJBPEAO)
	{
		if (!CKEHNAHFBLC())
		{
			BDOFFCMGNIA.gameObject.SetActive(value: false);
			GBPCBBHJFCK(DOPNDNCHIAB: true);
			IDBKHCCNLGE(DOPNDNCHIAB: false, NDGFANONICO.None);
		}
	}

	[CompilerGenerated]
	private void DEJINABABMA(GameObject PJIBLJBPEAO)
	{
		MOBNNNACNEC(6u);
	}

	private void ICJEHPKHMML(Image PAAGKCEAOCH, uint AAHKFKDDCAB)
	{
		PAAGKCEAOCH.KJKHOEOBEPE(AAHKFKDDCAB != 0);
		if (AAHKFKDDCAB != 0)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(AAHKFKDDCAB);
			PAAGKCEAOCH.sprite = APCFNMEIDEM.IDCLFCHCJHK(dataById.BOBFHGFNCKJ, dataById.HJANMMINPGN);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void GHDAJLCNOGN()
	{
		if (HHIDELPICLO == null)
		{
			MOEIIDMDMFP.KJKHOEOBEPE(JLDANEKNAAH: false);
			MMAGKBIJNGM.KJKHOEOBEPE(JLDANEKNAAH: false);
			OBDDOEEGPAE.KJKHOEOBEPE(JLDANEKNAAH: false);
			JPLKBKGJMOJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			GIKFLNJJPGN.KJKHOEOBEPE(JLDANEKNAAH: false);
			BOCFMIHMMMM.KJKHOEOBEPE(JLDANEKNAAH: false);
			CKLGDOJMIFL.KJKHOEOBEPE(JLDANEKNAAH: false);
			KKDJJPLEEBL.KJKHOEOBEPE(JLDANEKNAAH: false);
			CNJCHINGCAF.KJKHOEOBEPE(JLDANEKNAAH: false);
			NIKMKJOJMCN.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		GIKFLNJJPGN.KJKHOEOBEPE(KACHAOGCCNL.get_Item(BLJNMMANHOK).get_Item(PFACLNFAHKH.Weapon));
		BOCFMIHMMMM.KJKHOEOBEPE(KACHAOGCCNL.get_Item(BLJNMMANHOK).get_Item(PFACLNFAHKH.Talent));
		CKLGDOJMIFL.KJKHOEOBEPE(KACHAOGCCNL.get_Item(BLJNMMANHOK).get_Item(PFACLNFAHKH.Pattern));
		KKDJJPLEEBL.KJKHOEOBEPE(KACHAOGCCNL.get_Item(BLJNMMANHOK).get_Item(PFACLNFAHKH.AI));
		CNJCHINGCAF.KJKHOEOBEPE(!KACHAOGCCNL.get_Item(BLJNMMANHOK).ContainsValue(value: false));
		MOEIIDMDMFP.KJKHOEOBEPE(!KACHAOGCCNL.get_Item(BLJNMMANHOK).get_Item(PFACLNFAHKH.Weapon));
		MMAGKBIJNGM.KJKHOEOBEPE(!KACHAOGCCNL.get_Item(BLJNMMANHOK).get_Item(PFACLNFAHKH.Talent));
		OBDDOEEGPAE.KJKHOEOBEPE(!KACHAOGCCNL.get_Item(BLJNMMANHOK).get_Item(PFACLNFAHKH.Pattern));
		JPLKBKGJMOJ.KJKHOEOBEPE(!KACHAOGCCNL.get_Item(BLJNMMANHOK).get_Item(PFACLNFAHKH.AI));
		NIKMKJOJMCN.KJKHOEOBEPE(KACHAOGCCNL.get_Item(BLJNMMANHOK).ContainsValue(value: false));
		AKJLJFKAELO.KJKHOEOBEPE(HHIDELPICLO.get_Item(BLJNMMANHOK).get_Item(PFACLNFAHKH.Weapon) && !KACHAOGCCNL.get_Item(BLJNMMANHOK).get_Item(PFACLNFAHKH.Weapon));
		CMJHJLGKAMO.KJKHOEOBEPE(HHIDELPICLO.get_Item(BLJNMMANHOK).get_Item(PFACLNFAHKH.Talent) && !KACHAOGCCNL.get_Item(BLJNMMANHOK).get_Item(PFACLNFAHKH.Talent));
		JJBEMAPEOHL.KJKHOEOBEPE(HHIDELPICLO.get_Item(BLJNMMANHOK).get_Item(PFACLNFAHKH.Pattern) && !KACHAOGCCNL.get_Item(BLJNMMANHOK).get_Item(PFACLNFAHKH.Pattern));
		LEDLPAAFMOJ.KJKHOEOBEPE(HHIDELPICLO.get_Item(BLJNMMANHOK).get_Item(PFACLNFAHKH.AI) && !KACHAOGCCNL.get_Item(BLJNMMANHOK).get_Item(PFACLNFAHKH.AI));
		bool value = true;
		foreach (KeyValuePair<PFACLNFAHKH, bool> item in HHIDELPICLO.get_Item(BLJNMMANHOK))
		{
			if (!item.Value && !KACHAOGCCNL.get_Item(BLJNMMANHOK).get_Item(item.Key))
			{
				value = false;
			}
		}
		ICMMGAACLEB.SetBool("Bool", value);
		bool value2 = true;
		foreach (KeyValuePair<int, Dictionary<PFACLNFAHKH, bool>> item2 in HHIDELPICLO)
		{
			foreach (KeyValuePair<PFACLNFAHKH, bool> item3 in item2.Value)
			{
				if (!item3.Value && !KACHAOGCCNL.get_Item(item2.Key).get_Item(item3.Key))
				{
					value2 = false;
				}
			}
		}
		IJGKCFKILGG.SetBool("Bool", value2);
	}

	[CompilerGenerated]
	private void DGCEAOCLEPL(GameObject PJIBLJBPEAO)
	{
		MOBNNNACNEC(1u);
	}

	[CompilerGenerated]
	private void LLEBNNOGCIE(GameObject PJIBLJBPEAO)
	{
		MOBNNNACNEC(2u);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_Close");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HJJFKAAPBBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality");
		FKGDJHPLEML = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mGrpStage");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		PMEOOJGIODJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Element");
		EFOJHGKKOLG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Element");
		KBGJNDJIPAD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DutyIcon");
		DODOLEDDNPE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Duty");
		ANELLKOGGIJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EffectNum");
		DPFHDIACAME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeakParent");
		FLKILLDNPHJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeakItem");
		LINCOKOCGJO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Attribute");
		HFPLCLGLAGA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Skill");
		BDOFFCMGNIA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TipParent");
		CINIKOEOAON = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TipSkill");
		DKLKLOPKJOO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TipTalent");
		HDBCNNNDBEF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TipWeapon");
		GBIDDBNAMDB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TipPattern");
		BNBEAEKHPIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TipPatternData");
		CLACACDMBLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TipWeaponParts");
		JFKOMHJDJAM = EBPOFLJGDIC.GMBACJEEACH<Button>("mContrainer_Weapon");
		NNEBODKDPCK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_WeaponParts");
		AJPCNMAMIHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TitleOther");
		DDNICKOBOPN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TitleSelf");
		ACBMDCAFENA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrList");
		OGDHHDBAANG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mLoopList_ChrList");
		DNIBIDLIOJM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FormationNode");
		OGLNJHOHCGP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FormationName1");
		DAJGBKPKMLC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FormationName2");
		KMKNOACEPCD = EBPOFLJGDIC.GMBACJEEACH<Button>("mContrainer_Com1");
		GAFLGPFFFFN = EBPOFLJGDIC.GMBACJEEACH<Button>("mContrainer_Com2");
		HBPFOMADFGP = EBPOFLJGDIC.GMBACJEEACH<Button>("mContrainer_Com3");
		ECNOKDGDNBP = EBPOFLJGDIC.GMBACJEEACH<Button>("mContrainer_ComExtra");
		MGFHCKNBIAI = EBPOFLJGDIC.GMBACJEEACH<Button>("mContrainer_ComShare1");
		GGJPLBNIMOB = EBPOFLJGDIC.GMBACJEEACH<Button>("mContrainer_ComShare2");
		PGEGACNGNPN = EBPOFLJGDIC.GMBACJEEACH<Button>("mContrainer_ComShare3");
		BIEDJBHDJHC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnPattern");
		EFICHHGPKNM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_PatternData");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		OJHGEGIJPDD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseDescription");
		NDKPPENOLDB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ExtraComLine");
		EGHOCMDMLKG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ExtraCom");
		KDBNCPOINHJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_GrpPatternAttributeDetail");
		IMAIDHGHCLG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_GrpPatternProfessionalDetail");
		IPFICKHANFJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BgDescription");
		PMELELDJGKJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SyncAll");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		BEDHBGKLNDO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ToggleAll");
		CFCBFMABAID = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ToggleAllSelect");
		DEFMALEEKFM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ToggleGun");
		ICMMGAACLEB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mTrans_AnimatorGunSelect");
		MOEIIDMDMFP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ToggleWeapon");
		AKJLJFKAELO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ToggleWeaponSelect");
		MMAGKBIJNGM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ToggleTalent");
		CMJHJLGKAMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ToggleTalentSelect");
		OBDDOEEGPAE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TogglePattern");
		JJBEMAPEOHL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TogglePatternSelect");
		JPLKBKGJMOJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ToggleAI");
		LEDLPAAFMOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ToggleAISelect");
		JOHKNNICLEE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ToggleGun");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		IJGKCFKILGG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ToggleAll");
		KKDJJPLEEBL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SignAI");
		GIKFLNJJPGN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SignWeapon");
		BOCFMIHMMMM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SignTalent");
		CKLGDOJMIFL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SignPattern");
		OPNDAGGBFFB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AIPreview");
		CNJCHINGCAF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SignToggle");
		NIKMKJOJMCN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Toggle");
		KENOAKPIGME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSelect");
		HNMOJHGPOHH = EBPOFLJGDIC.GMBACJEEACH<Button>("mContrainer_ComLove");
		LKIKCJOMLOJ = EBPOFLJGDIC.GMBACJEEACH<GFPSScrollInput>("mGFPSScrollInput_AttributeList");
		AIFLJLAJKIO = EBPOFLJGDIC.GMBACJEEACH<GFPSNavigableGrid>("mGFPSNavigableGrid_GrpEnter");
		GJGEMLGHLKG = EBPOFLJGDIC.GMBACJEEACH<GFPSNavigableGrid>("mGFPSNavigableGrid_GrpSkill");
		HFFDLHLEPHF = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindPage>("mHIDInputBindPage_Trans_GrpChrTalent");
		LPJABFPOBBN = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindPage>("mHIDInputBindPage_Trans_GrpWeapon");
		EIBHJDPMICD = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindPage>("mHIDInputBindPage_Trans_GrpSkill");
		AHOJMGLAPOA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnUp_PS");
		IJMIKPAMEAB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnDown_PS");
		CPIEPMHPDBO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SkillSummoning");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void MIFBNKMEBDL(uint DONIJOKCEHD, uint JJDBINEHHEK)
	{
		DIIKGCEKDLK.HIFIAFBPDFN();
		HEOHIFMAOCM.HIFIAFBPDFN();
		IPFICKHANFJ.raycastTarget = false;
		KDBNCPOINHJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		IMAIDHGHCLG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		KDBNCPOINHJ.PNIJEOPHBEE();
		Transform transform = KDBNCPOINHJ.JBJILGPFMHJ();
		LuaBindingNew component = transform.GetComponent<LuaBindingNew>();
		Transform transform2 = component.GMBACJEEACH<Transform>("mTrans_GrpAttribute");
		transform2.KJKHOEOBEPE(JLDANEKNAAH: false);
		Transform parent = transform2.parent;
		parent.IDHJKFFKNME(JLDANEKNAAH: false);
		KNILHBPDLDO kNILHBPDLDO = Singleton<LIKELBFEHGG>.Instance.OINCPNPMFED(DONIJOKCEHD);
		int num = 0;
		foreach (KeyValuePair<uint, NKIPIDONODB> item in kNILHBPDLDO.DIMJNKMKLIN)
		{
			LuaBindingNew component2 = ((parent.childCount <= num) ? Object.Instantiate(transform2, parent) : parent.GetChild(num)).GetComponent<LuaBindingNew>();
			component2.KJKHOEOBEPE(JLDANEKNAAH: true);
			bool jLDANEKNAAH = item.Key == JJDBINEHHEK;
			component2.GMBACJEEACH<Transform>("mTrans_ImgNow").KJKHOEOBEPE(jLDANEKNAAH);
			component2.GMBACJEEACH<Transform>("mTrans_GrpNow").KJKHOEOBEPE(jLDANEKNAAH);
			component2.GMBACJEEACH<UIRichText>("mText_Describe").text = item.Value.BFMLOLHOLPC.EFBNCCHMFCE;
			string text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(55L).NHIJNFCHPLL.EFBNCCHMFCE;
			component2.GMBACJEEACH<Text>("mText_Level").text = text + item.Key;
			num++;
		}
		transform2.GetComponentInParent<ScrollRect>().JICNEMENKGI((int)(JJDBINEHHEK - 1));
		HIDInputBindMainPage component3 = transform.GetComponent<HIDInputBindMainPage>();
		HIDInputBindPage component4 = transform.GetComponent<HIDInputBindPage>();
		component.PCADGMCDCHB(component4, NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, GDAFPBPJKPG.GetComponent<Button>(), component.GMBACJEEACH<RectTransform>("mInput_Close"));
		component3.IBNJIPPNIJI(HFAKLOGEFPC);
		component3.LOBPLAJMABN();
	}

	[CompilerGenerated]
	private void APNJHDKCJHJ(GameObject PJIBLJBPEAO)
	{
		IBJCHHLEDHA(PFACLNFAHKH.Pattern);
	}

	[CompilerGenerated]
	private void OFMCKNPIPPP(int LMOJOLOLOCJ, LoopGridViewItem OIAPNLFMIFI)
	{
		BHNHFJOENIM CS_0024_003C_003E8__locals6 = new BHNHFJOENIM();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.i = LMOJOLOLOCJ;
		(OIAPNLFMIFI.DMLAAAJAFLL as FIFCEGEFLGD).PKBKGFGNFBL(DJLFGDPMBPO.get_Item(CS_0024_003C_003E8__locals6.i), CS_0024_003C_003E8__locals6.i == BLJNMMANHOK, () =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.MJCEGMDHBFN(CS_0024_003C_003E8__locals6.i);
		});
	}

	private void HPEKGOLDKMC()
	{
		GDHOBKDDOOK CS_0024_003C_003E8__locals74 = new GDHOBKDDOOK();
		CS_0024_003C_003E8__locals74._003C_003E4__this = this;
		CS_0024_003C_003E8__locals74.gunCmdData = DJLFGDPMBPO.get_Item(BLJNMMANHOK);
		long num = CS_0024_003C_003E8__locals74.gunCmdData.IHCHOJFOAAJ;
		JLAOPHIJGLJ.sprite = APCFNMEIDEM.NNFENNMHJME("Avatar", "Bust", CS_0024_003C_003E8__locals74.gunCmdData.GOPBIHCCKAD.IHCHOJFOAAJ, CS_0024_003C_003E8__locals74.gunCmdData.BOHJCMEPBHO);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(CS_0024_003C_003E8__locals74.gunCmdData.GOPBIHCCKAD.LOFOELMBDBM);
		HJJFKAAPBBD.color = HOMJKCMHFCE.BNKHNBLJLLJ(CS_0024_003C_003E8__locals74.gunCmdData.GOPBIHCCKAD.LLHOLOLDGHL);
		ushort num2 = CS_0024_003C_003E8__locals74.gunCmdData.LLAAIHEOMDD;
		CJKEPPBLBGN.text = ((num2 != 0) ? CS_0024_003C_003E8__locals74.gunCmdData.LLAAIHEOMDD.ToString() : string.Empty);
		LKIOGOLDHNA.gameObject.SetActive(num2 == 0);
		GAPBBEOBNKF.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), CS_0024_003C_003E8__locals74.gunCmdData.JJDBINEHHEK);
		CPIEPMHPDBO.KJKHOEOBEPE(BKNGDPLPPCJ.BKGMHLJLHHA(EPKCNLCKBAA));
		MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(CS_0024_003C_003E8__locals74.gunCmdData.GOPBIHCCKAD.FEEFMPNHIOM);
		PMEOOJGIODJ.sprite = APCFNMEIDEM.LOHFDBGMBJO(dataById.HJANMMINPGN + "_S");
		EFOJHGKKOLG.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
		NJEACMNLNFB dataById2 = LKPKEOCIFAI.POFLOCECNIK.GetDataById(CS_0024_003C_003E8__locals74.gunCmdData.GOPBIHCCKAD.NLICOIEBJDC);
		KBGJNDJIPAD.sprite = APCFNMEIDEM.NICJEEFJIAD(dataById2.HJANMMINPGN);
		DODOLEDDNPE.text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.LOFOELMBDBM);
		ANELLKOGGIJ.text = Singleton<JPNCPBHPNLA>.Instance.ECDCOJJMMFD(CS_0024_003C_003E8__locals74.gunCmdData).ToString();
		CLILMNCKOAG.ForEach((LHDCBCOHPPK x) =>
		{
			x.AGHHMENBCAK(IDJOLHPECMD: false);
		});
		string[] array = CS_0024_003C_003E8__locals74.gunCmdData.GOPBIHCCKAD.FCMPFBFIEEH.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		List<int> list = FKMFKJHEBJL.IPPGDILDPGC(CS_0024_003C_003E8__locals74.gunCmdData.GOPBIHCCKAD.HJIJGILHCFN);
		for (int num3 = 0; num3 < array.Length + list.Count; num3++)
		{
			if (CLILMNCKOAG.Count <= num3)
			{
				GameObject gameObject = Object.Instantiate(FLKILLDNPHJ.gameObject, DPFHDIACAME);
				CLILMNCKOAG.Add(new LHDCBCOHPPK(gameObject.transform));
			}
			CLILMNCKOAG.get_Item(num3).AGHHMENBCAK(IDJOLHPECMD: true);
			if (num3 < array.Length)
			{
				CLILMNCKOAG.get_Item(num3).PKHOAFBMKJM(int.Parse(array[num3]));
			}
			else
			{
				CLILMNCKOAG.get_Item(num3).IDLODPLOEAO(list.get_Item(num3 - array.Length));
			}
		}
		List<DOJMNCEFIOO> list2 = Singleton<BAOMMGKLFOI>.Instance.FDGHCFBLJGJ();
		for (int num4 = 0; num4 < list2.Count; num4++)
		{
			int iMBDBDFDNLH = CS_0024_003C_003E8__locals74.gunCmdData.PPABBJACPFG(list2.get_Item(num4).MGAHHAMNLIM);
			IACMCGPGCMK.get_Item(num4).PKBKGFGNFBL(list2.get_Item(num4), iMBDBDFDNLH, CS_0024_003C_003E8__locals74.gunCmdData.HFGLBPFJAHK);
		}
		DHCJMIMGHOL.Clear();
		OEDHFKOHAFO.KICEGALJALD(CS_0024_003C_003E8__locals74.gunCmdData, ref DHCJMIMGHOL);
		foreach (PLAKFAMEBBO item in KIEJLPFAFKE)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		DHCJMIMGHOL.Sort((OEDHFKOHAFO.GKEFFGMGNHM a, OEDHFKOHAFO.GKEFFGMGNHM b) => a.MDOEPDEILIN.OMFMEJFDJAP - b.MDOEPDEILIN.OMFMEJFDJAP);
		int num5 = 0;
		List<int> list3 = global::CBJBMMNFNCJ<List<int>>.BPNNBLKPKGL();
		list3.Clear();
		foreach (OEDHFKOHAFO.GKEFFGMGNHM item2 in DHCJMIMGHOL)
		{
			list3.Add((int)item2.MDOEPDEILIN.IHCHOJFOAAJ);
		}
		using (List<OEDHFKOHAFO.GKEFFGMGNHM>.Enumerator enumerator2 = DHCJMIMGHOL.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				OABIGCFJGCO CS_0024_003C_003E8__locals58 = new OABIGCFJGCO();
				CS_0024_003C_003E8__locals58.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals74;
				CS_0024_003C_003E8__locals58.skillData = enumerator2.Current;
				if (FKMFKJHEBJL.OKHOICOHOCK(list3, CS_0024_003C_003E8__locals58.skillData.MDOEPDEILIN.IHCHOJFOAAJ, null))
				{
					if (KIEJLPFAFKE.Count <= num5)
					{
						KIEJLPFAFKE.Add(new PLAKFAMEBBO(HFPLCLGLAGA.GHHMGPGKEBD()));
					}
					KIEJLPFAFKE.get_Item(num5).AGHHMENBCAK(IDJOLHPECMD: true);
					KIEJLPFAFKE.get_Item(num5).MPCNKJNKGOL(CS_0024_003C_003E8__locals58.skillData, CS_0024_003C_003E8__locals58.CS_0024_003C_003E8__locals1.gunCmdData.GOOJKACKHMK, () =>
					{
						CS_0024_003C_003E8__locals58.CS_0024_003C_003E8__locals1._003C_003E4__this.KPBNEIKBOFI.GAFICLJDAFO(CS_0024_003C_003E8__locals58.skillData, CS_0024_003C_003E8__locals58.CS_0024_003C_003E8__locals1.gunCmdData);
						CS_0024_003C_003E8__locals58.CS_0024_003C_003E8__locals1._003C_003E4__this.AJEODGCDBDF(NDGFANONICO.Skill);
					});
					num5++;
				}
			}
		}
		global::CBJBMMNFNCJ<List<int>>.ReleaseGlobal(list3);
		CS_0024_003C_003E8__locals74.weaponCmdData = CS_0024_003C_003E8__locals74.gunCmdData.GOOJKACKHMK;
		OIDNNACODFJ.HGPHAOJIIHC(CS_0024_003C_003E8__locals74.weaponCmdData, () =>
		{
			CS_0024_003C_003E8__locals74._003C_003E4__this.DLHOFPKCGOE.PKBKGFGNFBL(CS_0024_003C_003E8__locals74.weaponCmdData, CS_0024_003C_003E8__locals74.gunCmdData);
			CS_0024_003C_003E8__locals74._003C_003E4__this.AJEODGCDBDF(NDGFANONICO.Weapon);
		}, NCJKIJFDPJD: false, null, BPJAJECNJPL: false, HNJIBCAJCLP: true);
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(CS_0024_003C_003E8__locals74.weaponCmdData.CMJCEJMNODO).CMNJFIHAGBM;
		for (int num6 = 0; num6 < 4; num6++)
		{
			MNJEIKFABNB CS_0024_003C_003E8__locals67 = new MNJEIKFABNB();
			CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals2 = CS_0024_003C_003E8__locals74;
			CS_0024_003C_003E8__locals67.modData = CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals2.weaponCmdData.JLMDPNLJOCM(num6);
			KGGKJBMLEIA.get_Item(num6).PKBKGFGNFBL(CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals2.weaponCmdData, CS_0024_003C_003E8__locals67.modData, repeatedField[num6], (uint)(num6 + 1));
			KGGKJBMLEIA.get_Item(num6).JMBIMIDECAE((uint slotId) =>
			{
				if (CS_0024_003C_003E8__locals67.modData == null)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(102219));
				}
				else
				{
					CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals2._003C_003E4__this.DMCLBPEPIDN.PKBKGFGNFBL(CS_0024_003C_003E8__locals67.modData, CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals2.weaponCmdData);
					CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals2._003C_003E4__this.AJEODGCDBDF(NDGFANONICO.WeaponParts);
				}
			});
		}
		RepeatedField<uint> repeatedField2 = CS_0024_003C_003E8__locals74.gunCmdData.DHANAGEHHOM.IPBAKPFEIOL;
		ICJEHPKHMML(KMKNOACEPCD.transform.Find("Img_Icon").GetComponent<Image>(), (repeatedField2.Count >= 1) ? repeatedField2[0] : 0u);
		ICJEHPKHMML(GAFLGPFFFFN.transform.Find("Img_Icon").GetComponent<Image>(), (repeatedField2.Count >= 2) ? repeatedField2[1] : 0u);
		ICJEHPKHMML(HBPFOMADFGP.transform.Find("Img_Icon").GetComponent<Image>(), (repeatedField2.Count >= 3) ? repeatedField2[2] : 0u);
		uint num7 = ((CS_0024_003C_003E8__locals74.gunCmdData.DHANAGEHHOM.FMJKKLNJBLA.Count > 0) ? CS_0024_003C_003E8__locals74.gunCmdData.DHANAGEHHOM.FMJKKLNJBLA[0] : 0u);
		ICJEHPKHMML(ECNOKDGDNBP.transform.Find("Img_Icon").GetComponent<Image>(), num7);
		uint num8 = ((CS_0024_003C_003E8__locals74.gunCmdData.DHANAGEHHOM.NEBNEDNGIJN.Count > 0) ? CS_0024_003C_003E8__locals74.gunCmdData.DHANAGEHHOM.NEBNEDNGIJN[0] : 0u);
		ICJEHPKHMML(HNMOJHGPOHH.transform.Find("Img_Icon").GetComponent<Image>(), num8);
		RepeatedField<uint> repeatedField3 = CS_0024_003C_003E8__locals74.gunCmdData.DHANAGEHHOM.FIBMEDLEBAH;
		ICJEHPKHMML(MGFHCKNBIAI.transform.Find("Img_Icon").GetComponent<Image>(), (repeatedField3.Count >= 1) ? repeatedField3[0] : 0u);
		ICJEHPKHMML(GGJPLBNIMOB.transform.Find("Img_Icon").GetComponent<Image>(), (repeatedField3.Count >= 2) ? repeatedField3[1] : 0u);
		ICJEHPKHMML(PGEGACNGNPN.transform.Find("Img_Icon").GetComponent<Image>(), (repeatedField3.Count >= 3) ? repeatedField3[2] : 0u);
		uint num9 = Singleton<IPOOJMGOLIE>.Instance.ENAENGCPDAH((uint)num);
		EGHOCMDMLKG.gameObject.JMHGAPHAOEO(num9 != 0);
		if (num7 != 0 && Singleton<IPOOJMGOLIE>.Instance.KDCDMMDJDBH(num7))
		{
			BBFNAOKKMHF.KJKHOEOBEPE(JLDANEKNAAH: true);
			BBFNAOKKMHF.Find("Text_Lv").GetComponent<Text>().text = ((CS_0024_003C_003E8__locals74.gunCmdData?.DHANAGEHHOM?.LPFHIBEHGEA ?? 0) + 1).ToString();
		}
		else
		{
			BBFNAOKKMHF.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (num8 != 0 && IPOOJMGOLIE.BJDADCIAGOI(num8, (uint)CS_0024_003C_003E8__locals74.gunCmdData.CMJCEJMNODO))
		{
			KLLCHHODJAB.KJKHOEOBEPE(JLDANEKNAAH: true);
			KLLCHHODJAB.Find("Text_Num").GetComponent<Text>().text = CS_0024_003C_003E8__locals74.gunCmdData.OCKHIGMCDLE.ToString();
		}
		else
		{
			KLLCHHODJAB.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		DKNLBJLDEBP dKNLBJLDEBP = CS_0024_003C_003E8__locals74.gunCmdData.DKNLBJLDEBP;
		EKDNBHGOJIC.PKBKGFGNFBL(CS_0024_003C_003E8__locals74.gunCmdData.OMPKIALFHKL, CS_0024_003C_003E8__locals74.gunCmdData.DKNLBJLDEBP, () =>
		{
			if (CS_0024_003C_003E8__locals74.gunCmdData.DKNLBJLDEBP != null)
			{
				CS_0024_003C_003E8__locals74._003C_003E4__this.DIIKGCEKDLK.ELENPDOMPDI(CS_0024_003C_003E8__locals74.gunCmdData.DKNLBJLDEBP, CS_0024_003C_003E8__locals74._003C_003E4__this.KMLOMNGMDDG, CS_0024_003C_003E8__locals74._003C_003E4__this.MIFBNKMEBDL);
				CS_0024_003C_003E8__locals74._003C_003E4__this.AJEODGCDBDF(NDGFANONICO.Pattern);
			}
			else if (CS_0024_003C_003E8__locals74.gunCmdData.JJDBINEHHEK >= LKPKEOCIFAI.NFHGNKKDPII.HIOMCEOGCLE)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(390459));
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(398052));
			}
		});
		uint gMNBFGOKNLO = CS_0024_003C_003E8__locals74.gunCmdData.GOPBIHCCKAD.BCFPNALHMNP.First();
		for (int num10 = 0; num10 < 6; num10++)
		{
			EJNINCKGJNH CS_0024_003C_003E8__locals79 = new EJNINCKGJNH();
			CS_0024_003C_003E8__locals79.CS_0024_003C_003E8__locals3 = CS_0024_003C_003E8__locals74;
			HMNPMJNLIKC.get_Item(num10).AGHHMENBCAK(IDJOLHPECMD: true);
			CS_0024_003C_003E8__locals79.chip = dKNLBJLDEBP?.GLDHNLKHKCN(num10);
			HMNPMJNLIKC.get_Item(num10).PKBKGFGNFBL(gMNBFGOKNLO, CS_0024_003C_003E8__locals79.chip, num10, () =>
			{
				if (CS_0024_003C_003E8__locals79.chip == null)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903469));
				}
				else
				{
					CS_0024_003C_003E8__locals79.CS_0024_003C_003E8__locals3._003C_003E4__this.HEOHIFMAOCM.PKBKGFGNFBL(CS_0024_003C_003E8__locals79.chip, CS_0024_003C_003E8__locals79.CS_0024_003C_003E8__locals3._003C_003E4__this.MIFBNKMEBDL);
					CS_0024_003C_003E8__locals79.CS_0024_003C_003E8__locals3._003C_003E4__this.AJEODGCDBDF(NDGFANONICO.PatternData);
				}
			});
		}
		GHDAJLCNOGN();
	}

	private void DEPJACCOLGJ(GameObject PJIBLJBPEAO)
	{
		PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(620008));
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void PDGBHCIKLPC(GameObject PJIBLJBPEAO)
	{
		if (BLJNMMANHOK >= 0 && BLJNMMANHOK < DJLFGDPMBPO.Count && DJLFGDPMBPO.get_Item(BLJNMMANHOK) != null)
		{
			MGBILBPFPJF.FBBFMHEKEAN(DJLFGDPMBPO.get_Item(BLJNMMANHOK));
		}
	}

	[CompilerGenerated]
	private void ECOMJJLDKII(object BPNAMLNEDMJ)
	{
		NOLNOKJGKIB.HOLNGGADBOO(HHIDELPICLO);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void GIGBENLGJCL(GameObject PJIBLJBPEAO)
	{
		MOBNNNACNEC(5u);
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

	private void MOBNNNACNEC(uint JFDBEBMJNEE)
	{
		AJEODGCDBDF(NDGFANONICO.Talent);
		BJLHHGHGOOC.PKBKGFGNFBL(DJLFGDPMBPO.get_Item(BLJNMMANHOK), JFDBEBMJNEE);
	}

	[CompilerGenerated]
	private void HAKLBFIONNF(GameObject PJIBLJBPEAO)
	{
		IBJCHHLEDHA(PFACLNFAHKH.Talent);
	}

	private bool CKEHNAHFBLC()
	{
		DIIKGCEKDLK.HIFIAFBPDFN();
		HEOHIFMAOCM.HIFIAFBPDFN();
		if (KDBNCPOINHJ.gameObject.activeSelf)
		{
			KDBNCPOINHJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			IPFICKHANFJ.raycastTarget = true;
			EIDPDFOLFJB();
			return true;
		}
		if (IMAIDHGHCLG.gameObject.activeSelf)
		{
			IMAIDHGHCLG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			IPFICKHANFJ.raycastTarget = true;
			EIDPDFOLFJB();
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	private void DOJBCAMDFED(GameObject PJIBLJBPEAO)
	{
		MOBNNNACNEC(7u);
	}

	private void IBJCHHLEDHA(PFACLNFAHKH PAPJDGEPNMB)
	{
		if (HHIDELPICLO != null)
		{
			HHIDELPICLO.get_Item(BLJNMMANHOK).set_Item(PAPJDGEPNMB, NOLNOKJGKIB.HECKMDLFCKI(BLJNMMANHOK, PAPJDGEPNMB, !HHIDELPICLO.get_Item(BLJNMMANHOK).get_Item(PAPJDGEPNMB)));
			GHDAJLCNOGN();
		}
	}

	private void OOAGAGGOLHN()
	{
		bool flag = FFPIMIKCOJG != IOBBKKODLHL.None && NOLNOKJGKIB != null;
		if (GNLDLBNGGJK.OLHHOHBGCGP != null)
		{
			HHIDELPICLO = GNLDLBNGGJK.OLHHOHBGCGP;
		}
		KENOAKPIGME.KJKHOEOBEPE(flag);
		EKLHLCICAGO.KJKHOEOBEPE(flag);
		JOHKNNICLEE.KJKHOEOBEPE(flag);
		BEDHBGKLNDO.KJKHOEOBEPE(flag && FFPIMIKCOJG != IOBBKKODLHL.Formation_Sync);
		PMELELDJGKJ.KJKHOEOBEPE(FFPIMIKCOJG == IOBBKKODLHL.Formation_Sync);
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = LJOAMEKNJMG;
		MHCKECCEIAH.DCCGIKDBLPO(PMELELDJGKJ).onClick = CGAIICAKJHI;
		MHCKECCEIAH.DCCGIKDBLPO(MOEIIDMDMFP).onClick = (GameObject PJIBLJBPEAO) =>
		{
			IBJCHHLEDHA(PFACLNFAHKH.Weapon);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MMAGKBIJNGM).onClick = (GameObject PJIBLJBPEAO) =>
		{
			IBJCHHLEDHA(PFACLNFAHKH.Talent);
		};
		MHCKECCEIAH.DCCGIKDBLPO(OBDDOEEGPAE).onClick = (GameObject PJIBLJBPEAO) =>
		{
			IBJCHHLEDHA(PFACLNFAHKH.Pattern);
		};
		MHCKECCEIAH.DCCGIKDBLPO(JPLKBKGJMOJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			IBJCHHLEDHA(PFACLNFAHKH.AI);
		};
		MHCKECCEIAH.DCCGIKDBLPO(DEFMALEEKFM).onClick = LDEHCBJNFBJ;
		MHCKECCEIAH.DCCGIKDBLPO(BEDHBGKLNDO).onClick = OCIBDFAIKEJ;
	}

	private void KMLOMNGMDDG(uint KCNFEPHPKNN)
	{
		DIIKGCEKDLK.HIFIAFBPDFN();
		HEOHIFMAOCM.HIFIAFBPDFN();
		IPFICKHANFJ.raycastTarget = false;
		IMAIDHGHCLG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		KDBNCPOINHJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		IMAIDHGHCLG.PNIJEOPHBEE();
		LKABKKBJFDM dataById = LKPKEOCIFAI.EBDOKMLDHDE.GetDataById(KCNFEPHPKNN);
		Transform transform = IMAIDHGHCLG.JBJILGPFMHJ();
		LuaBindingNew component = transform.GetComponent<LuaBindingNew>();
		component.GMBACJEEACH<UIRichText>("mText_MasterEntryDetail").text = dataById.BFMLOLHOLPC.EFBNCCHMFCE;
		component.GMBACJEEACH<Text>("mText_Name").text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		HIDInputBindMainPage component2 = transform.GetComponent<HIDInputBindMainPage>();
		HIDInputBindPage component3 = transform.GetComponent<HIDInputBindPage>();
		component.PCADGMCDCHB(component3, NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, GDAFPBPJKPG.GetComponent<Button>(), component.GMBACJEEACH<GFButton>("mBtn_PS").transform.parent.GetComponent<RectTransform>());
		component2.IBNJIPPNIJI(HFAKLOGEFPC);
		component2.LOBPLAJMABN();
	}

	private void GBPCBBHJFCK(bool DOPNDNCHIAB)
	{
		if (DOPNDNCHIAB)
		{
			LKIKCJOMLOJ.JHPBPHNNDNB();
			AIFLJLAJKIO.enabled = true;
			GJGEMLGHLKG.enabled = true;
			EBPOFLJGDIC.LOBPLAJMABN(MLLNNPOCEDM.transform);
		}
		else
		{
			LKIKCJOMLOJ.ILLIIPANEOH();
			AIFLJLAJKIO.enabled = false;
			GJGEMLGHLKG.enabled = false;
			EBPOFLJGDIC.IJHDOHIDJAF(MLLNNPOCEDM.transform);
		}
	}

	[CompilerGenerated]
	private void MAFEBDPEJNH()
	{
		BLJNMMANHOK--;
		if (BLJNMMANHOK < 0)
		{
			BLJNMMANHOK = DJLFGDPMBPO.Count - 1;
		}
		OGDHHDBAANG.OOBMAFNFHCM();
		HPEKGOLDKMC();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		Transform transform = FKGDJHPLEML.GHHMGPGKEBD();
		CJKEPPBLBGN = transform.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Num");
		LKIOGOLDHNA = transform.GetComponent<LuaBindingNew>().GMBACJEEACH<Transform>("mTrans_None");
		if (FFPIMIKCOJG == IOBBKKODLHL.None)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = NLDOADIGHNG;
		}
		MHCKECCEIAH.DCCGIKDBLPO(KMKNOACEPCD).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MOBNNNACNEC(0u);
		};
		MHCKECCEIAH.DCCGIKDBLPO(GAFLGPFFFFN).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MOBNNNACNEC(1u);
		};
		MHCKECCEIAH.DCCGIKDBLPO(HBPFOMADFGP).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MOBNNNACNEC(2u);
		};
		MHCKECCEIAH.DCCGIKDBLPO(ECNOKDGDNBP).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MOBNNNACNEC(3u);
		};
		MHCKECCEIAH.DCCGIKDBLPO(HNMOJHGPOHH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MOBNNNACNEC(4u);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MGFHCKNBIAI).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MOBNNNACNEC(5u);
		};
		MHCKECCEIAH.DCCGIKDBLPO(GGJPLBNIMOB).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MOBNNNACNEC(6u);
		};
		MHCKECCEIAH.DCCGIKDBLPO(PGEGACNGNPN).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MOBNNNACNEC(7u);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = NLDOADIGHNG;
		MHCKECCEIAH.DCCGIKDBLPO(GIKFLNJJPGN).onClick = DEPJACCOLGJ;
		MHCKECCEIAH.DCCGIKDBLPO(BOCFMIHMMMM).onClick = DEPJACCOLGJ;
		MHCKECCEIAH.DCCGIKDBLPO(CKLGDOJMIFL).onClick = DEPJACCOLGJ;
		MHCKECCEIAH.DCCGIKDBLPO(KKDJJPLEEBL).onClick = DEPJACCOLGJ;
		MHCKECCEIAH.DCCGIKDBLPO(CNJCHINGCAF).onClick = (GameObject go) =>
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(620081));
		};
		MHCKECCEIAH.DCCGIKDBLPO(OPNDAGGBFFB).onClick = PDGBHCIKLPC;
		MHCKECCEIAH.DCCGIKDBLPO(CPIEPMHPDBO.gameObject).onClick = (GameObject BPHHALPPCME) =>
		{
			BKNGDPLPPCJ.MPOBCNOBMGC(EPKCNLCKBAA);
		};
		List<DOJMNCEFIOO> list = Singleton<BAOMMGKLFOI>.Instance.FDGHCFBLJGJ();
		for (int num = 0; num < list.Count; num++)
		{
			Transform iIHMKDNGOAA = LINCOKOCGJO.GHHMGPGKEBD();
			IACMCGPGCMK.Add(new BEFMHOBJMMC(iIHMKDNGOAA));
		}
		MHCKECCEIAH.DCCGIKDBLPO(OJHGEGIJPDD).onClick = BOGGJGEOOJG;
		BDOFFCMGNIA.gameObject.SetActive(value: false);
		FLKILLDNPHJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		GBPCBBHJFCK(DOPNDNCHIAB: true);
		IDBKHCCNLGE(DOPNDNCHIAB: false, NDGFANONICO.None);
		KPBNEIKBOFI = new EJBPBECHIMK(CINIKOEOAON);
		OIDNNACODFJ = new MJHJCPICCOD(JFKOMHJDJAM.transform);
		DLHOFPKCGOE = new HDGPBJKFKEF(HDBCNNNDBEF);
		for (int num2 = 0; num2 < 4; num2++)
		{
			KGGKJBMLEIA.Add(new LPMPFEKKBHL(NNEBODKDPCK.GHHMGPGKEBD(), null));
		}
		DMCLBPEPIDN = new JENKGEPLCEK(CLACACDMBLD);
		BJLHHGHGOOC = new KBFEKHJKMDG(DKLKLOPKJOO);
		EKDNBHGOJIC = new JNCCICMMLGM(BIEDJBHDJHC);
		DIIKGCEKDLK = new BGEPHIFGJBK(GBIDDBNAMDB);
		for (int num3 = 0; num3 < 6; num3++)
		{
			HMNPMJNLIKC.Add(new BFKEDBKAIHM(EFICHHGPKNM.GHHMGPGKEBD()));
		}
		HEOHIFMAOCM = new GFEDILFDGLL(BNBEAEKHPIM);
		KDBNCPOINHJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		IMAIDHGHCLG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		BBFNAOKKMHF = ECNOKDGDNBP.transform.Find("Trans_GrpLv").GetComponent<ScrollListChild>().GHHMGPGKEBD();
		KLLCHHODJAB = HNMOJHGPOHH.transform.Find("Trans_GrpLv").GetComponent<ScrollListChild>().GHHMGPGKEBD();
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LT, AHOJMGLAPOA, () =>
		{
			BLJNMMANHOK--;
			if (BLJNMMANHOK < 0)
			{
				BLJNMMANHOK = DJLFGDPMBPO.Count - 1;
			}
			OGDHHDBAANG.OOBMAFNFHCM();
			HPEKGOLDKMC();
		});
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RT, IJMIKPAMEAB, () =>
		{
			BLJNMMANHOK++;
			BLJNMMANHOK %= DJLFGDPMBPO.Count;
			OGDHHDBAANG.OOBMAFNFHCM();
			HPEKGOLDKMC();
		});
		OOAGAGGOLHN();
		ENCCEMFBGEI();
		HPEKGOLDKMC();
	}

	[CompilerGenerated]
	private void FOBELLOOLEE(GameObject PJIBLJBPEAO)
	{
		MOBNNNACNEC(4u);
	}

	[CompilerGenerated]
	private void NEMEDJFNDNI(GameObject BPHHALPPCME)
	{
		BKNGDPLPPCJ.MPOBCNOBMGC(EPKCNLCKBAA);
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

	[CompilerGenerated]
	private void HEGIANMMIDA(GameObject PJIBLJBPEAO)
	{
		IBJCHHLEDHA(PFACLNFAHKH.AI);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void OCIBDFAIKEJ(GameObject PJIBLJBPEAO)
	{
		if (HHIDELPICLO == null)
		{
			return;
		}
		bool flag = true;
		foreach (KeyValuePair<int, Dictionary<PFACLNFAHKH, bool>> item in HHIDELPICLO)
		{
			if (item.Value.ContainsValue(value: false))
			{
				flag = false;
			}
		}
		HHIDELPICLO = NOLNOKJGKIB.NBEEPNENBCM(!flag, HHIDELPICLO);
		GHDAJLCNOGN();
	}

	private void CGAIICAKJHI(GameObject PJIBLJBPEAO)
	{
		MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(620007), (object BPNAMLNEDMJ) =>
		{
			NOLNOKJGKIB.JBNKICFEJPB();
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		});
	}

	private void ENCCEMFBGEI()
	{
		AJPCNMAMIHE.gameObject.SetActive(!EFEFIKBLKCL && IDAEPBDCLCB && FFPIMIKCOJG == IOBBKKODLHL.None);
		DDNICKOBOPN.gameObject.SetActive(EFEFIKBLKCL && IDAEPBDCLCB && FFPIMIKCOJG == IOBBKKODLHL.None);
		ACBMDCAFENA.gameObject.SetActive(IDAEPBDCLCB);
		DNIBIDLIOJM.gameObject.SetActive(IDAEPBDCLCB && FFPIMIKCOJG == IOBBKKODLHL.None);
		if (string.IsNullOrEmpty(GNLDLBNGGJK.JLOCIPFFCOB))
		{
			GNLDLBNGGJK.JLOCIPFFCOB = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(390455).NHIJNFCHPLL);
		}
		string text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(390454).NHIJNFCHPLL), GNLDLBNGGJK.LIFLGPHCNNJ, GNLDLBNGGJK.JLOCIPFFCOB);
		OGLNJHOHCGP.text = text;
		DAJGBKPKMLC.text = text;
		if (!IDAEPBDCLCB)
		{
			return;
		}
		OGDHHDBAANG.FNDPOPNPFMI = (LoopGridViewItem item) =>
		{
			item.DMLAAAJAFLL = new FIFCEGEFLGD(item.transform);
		};
		List<uint> list = new List<uint>();
		for (uint num = 0u; num < DJLFGDPMBPO.Count; num++)
		{
			list.Add(num);
		}
		OGDHHDBAANG.EIIEDBELKHI(list);
		OGDHHDBAANG.NDHGHLJMJKB = DJLFGDPMBPO.Count;
		OGDHHDBAANG.PLPAJEHLGFB = (int LMOJOLOLOCJ, LoopGridViewItem OIAPNLFMIFI) =>
		{
			BHNHFJOENIM CS_0024_003C_003E8__locals6 = new BHNHFJOENIM();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			CS_0024_003C_003E8__locals6.i = LMOJOLOLOCJ;
			(OIAPNLFMIFI.DMLAAAJAFLL as FIFCEGEFLGD).PKBKGFGNFBL(DJLFGDPMBPO.get_Item(CS_0024_003C_003E8__locals6.i), CS_0024_003C_003E8__locals6.i == BLJNMMANHOK, () =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.MJCEGMDHBFN(CS_0024_003C_003E8__locals6.i);
			});
		};
		OGDHHDBAANG.OOBMAFNFHCM();
	}

	private void NLDOADIGHNG(GameObject PJIBLJBPEAO)
	{
		if (!CKEHNAHFBLC())
		{
			if (BDOFFCMGNIA.gameObject.activeSelf)
			{
				BDOFFCMGNIA.gameObject.SetActive(value: false);
				GBPCBBHJFCK(DOPNDNCHIAB: true);
				IDBKHCCNLGE(DOPNDNCHIAB: false, NDGFANONICO.None);
			}
			else
			{
				NOLNOKJGKIB?.FALCDMCOLAO();
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
		}
	}

	private void AJEODGCDBDF(NDGFANONICO FPOPELPHALP)
	{
		BDOFFCMGNIA.gameObject.SetActive(value: true);
		CINIKOEOAON.gameObject.SetActive(FPOPELPHALP == NDGFANONICO.Skill);
		DKLKLOPKJOO.gameObject.SetActive(FPOPELPHALP == NDGFANONICO.Talent);
		HDBCNNNDBEF.gameObject.SetActive(FPOPELPHALP == NDGFANONICO.Weapon);
		GBIDDBNAMDB.gameObject.SetActive(FPOPELPHALP == NDGFANONICO.Pattern);
		BNBEAEKHPIM.gameObject.SetActive(FPOPELPHALP == NDGFANONICO.PatternData);
		CLACACDMBLD.gameObject.SetActive(FPOPELPHALP == NDGFANONICO.WeaponParts);
		GBPCBBHJFCK(DOPNDNCHIAB: false);
		IDBKHCCNLGE(DOPNDNCHIAB: true, FPOPELPHALP);
	}

	public HDFPBJPOIEO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		NNIBKCGLBNI nNIBKCGLBNI = (GNLDLBNGGJK = BLBAOLKJKLI.CEGOMBCLFEM as NNIBKCGLBNI);
		DJLFGDPMBPO = nNIBKCGLBNI.PENBKGDBKDB;
		BLJNMMANHOK = nNIBKCGLBNI.PLNDEKDFFBJ;
		EFEFIKBLKCL = nNIBKCGLBNI.EDCKDNHNMFD;
		IDAEPBDCLCB = nNIBKCGLBNI.MDDGHKKLDJJ;
		FFPIMIKCOJG = GNLDLBNGGJK.JBHFIPKAPJJ;
		NOLNOKJGKIB = GNLDLBNGGJK.GDGDPCIHBOI;
		if (GNLDLBNGGJK.OLHHOHBGCGP == null)
		{
			return;
		}
		KACHAOGCCNL = new Dictionary<int, Dictionary<PFACLNFAHKH, bool>>();
		foreach (KeyValuePair<int, Dictionary<PFACLNFAHKH, bool>> item in GNLDLBNGGJK.OLHHOHBGCGP)
		{
			KACHAOGCCNL.Add(item.Key, new Dictionary<PFACLNFAHKH, bool>());
			foreach (KeyValuePair<PFACLNFAHKH, bool> item2 in item.Value)
			{
				KACHAOGCCNL.get_Item(item.Key).set_Item(item2.Key, item2.Value);
			}
		}
	}

	private void MJCEGMDHBFN(int JFDBEBMJNEE)
	{
		KNLOEPNJDIK.SetTrigger("Switch");
		BLJNMMANHOK = JFDBEBMJNEE;
		OGDHHDBAANG.OOBMAFNFHCM();
		HPEKGOLDKMC();
	}

	private void LDEHCBJNFBJ(GameObject PJIBLJBPEAO)
	{
		if (HHIDELPICLO != null)
		{
			HHIDELPICLO.set_Item(BLJNMMANHOK, NOLNOKJGKIB.OLBLINKDLFJ(BLJNMMANHOK, HHIDELPICLO.get_Item(BLJNMMANHOK).ContainsValue(value: false), HHIDELPICLO.get_Item(BLJNMMANHOK)));
			GHDAJLCNOGN();
		}
	}
}
