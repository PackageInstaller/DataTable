using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BMPCFFFHKGM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum GPEFLADAKEG
	{
		Weight,
		Prop,
		NormalText
	}

	public struct KKECCGJAMHI
	{
		public GPEFLADAKEG FPOPELPHALP;

		public string EFBNCCHMFCE;

		public bool JJGCJDLBELD;
	}

	[CompilerGenerated]
	private sealed class EFPHEELEBKD
	{
		public GOHMINAOAOF VARIABLE;

		public BMPCFFFHKGM _003C_003E4__this;

		internal void EEFJBGBMDBB()
		{
			_003C_003E4__this.CLIJNLNACLC(VARIABLE.IHCHOJFOAAJ);
		}

		public EFPHEELEBKD()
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

	private uint EMNEDDHKECL;

	private int DDHPONJGIIJ;

	private uint ONODIDLKOBJ;

	private APKOMJLHMKI HMOECOMBMPA;

	private AHMNLNECPJL DDEJPFDLGCM;

	private List<FOAFPJAKBOK> JKLDNGDCEBM = new List<FOAFPJAKBOK>();

	private List<KFDKMFCMOEI> NMHJDEGGDDH = new List<KFDKMFCMOEI>();

	private List<LHAPCBNJHDJ> DCHNOBHMJLI = new List<LHAPCBNJHDJ>();

	private int LGOFFFKGDDA = -1;

	private int PEBPKOBBJBE = -1;

	private FAKLFNODMFK LODCKJGCBLB;

	private JNNOEKFIHEB BIGDFGEPDKK;

	private List<IOKLOFLNFLC> ONGBNHEIIGH = new List<IOKLOFLNFLC>();

	private Dictionary<HJIDLMLOJGF, AMLJHEGFDKH> PCAJBMPJPOH = new Dictionary<HJIDLMLOJGF, AMLJHEGFDKH>();

	private KDBAGPGEFNN IEPHCLOBEMD;

	private AOKOBMBDGFN LMDFGLFELON;

	private IPEKOPMDOLM IIDCEBOFIKF = new IPEKOPMDOLM();

	private IPEKOPMDOLM INHDMPMEKIL = new IPEKOPMDOLM();

	private Transform CEJMCGJJEIE;

	public static HJIDLMLOJGF AENCNGNBDID = HJIDLMLOJGF.None;

	public static int DJJGJLEOABH = -1;

	public static int APLACHMAGIA = -1;

	public static int CIOKNKKFCLI = -1;

	public static bool CFNBIAMEIEB = false;

	public static bool MFIMCODOLFO = false;

	private static bool AAFFJDNKDDD = false;

	private bool GEPKJIKNBOI;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform PEMPEKPKOLC;

	private RectTransform EIHOHGNGDDH;

	private ScrollListChild NCNPOGMOHKK;

	private ScrollListChild BKEJGAAHHCP;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private ScrollListChild BIJEGFPKCGO;

	private ScrollListChild JGFHKAIIBFH;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Button HLKMGIMCGGN;

	private ScrollListChild AABKHJJJHIK;

	private ScrollListChild EMJJKHPFHLE;

	private RectTransform LINOHNKIHBF;

	private Image OMIDEAJLIKJ;

	private ScrollListChild JCADIJLPACL;

	private RectTransform CCENOOGMDCL;

	private ScrollListChild CHGOMILKPLF;

	private Button HNKCBFJHELO;

	private PCKeyComponent ILCMGPGPMPH;

	private PCKeyComponent LGPNECMCPOC;

	private RectTransform CFAHIOIGPGL;

	private RectTransform BBCBHIGABKK;

	private ScrollListChild LAIJKDKNMCH;

	private ScrollRect ODDKEKFADEO;

	private RectTransform KCIMILPGFHK;

	private ScrollListChild PIGFLILDAKP;

	private RectTransform AIHPJBOIGGE;

	private RectTransform CBEAKPCOAEB;

	private RectTransform AKGLBGHHEOK;

	private RectTransform FLNABNBHHMF;

	private RectTransform EFIAFLGFEBN;

	private RectTransform DKOGEODBCFM;

	private Animator CBCPOAIPMLD;

	private RectTransform LGEAAGCKEPI;

	private ScrollListChild FCGKCNLIIMD;

	private Text EHFBCKKOBMN;

	private Button EEIPKFBENPK;

	private Button BMGOBHODECO;

	private RectTransform HNEGGJEAFFL;

	private RectTransform KOKOFJDLLLA;

	private ScrollRect BLAFBEHELEO;

	private GFButton ANPAJAGFBAG;

	private RectTransform PPOBKCBPMHH;

	private Text KABOOJECGIG;

	private Image FDKDHFHCMEI;

	private ScrollListChild PAFEOJICCLC;

	private ScrollListChild EAMKCIMGEFB;

	private GFButton KIIAFINBHCF;

	private GFButton EKMLBNGBHKM;

	private RectTransform PHDFMHIEGMD;

	private Button FKGNOOJLCNP;

	private RectTransform PJIMIONEGGE;

	private ScrollListChild GKNPPDECEFB;

	private RectTransform GNFHEGJOLAO;

	private RectTransform OBOEPKHJEBJ;

	private Text POLLHGLNHMB;

	private RectTransform GAJNMMIBOMI;

	private ScrollListChild MOAGABGOBMH;

	private RectTransform PLEOELFLJOO;

	private JLAOALIBKFD MHEILDAKNGF;

	private JLAOALIBKFD DBHCAGDMCNI;

	public static bool BALFHKCEIBG = false;

	private static List<KKECCGJAMHI> ODBDBHEEMJD = new List<KKECCGJAMHI>();

	private static HashSet<int> GGGOMHBIMHG = new HashSet<int>();

	private List<FANCILIMKFE> ODPNANEJGJE = new List<FANCILIMKFE>();

	private bool ONCHHGICJAE
	{
		get
		{
			//IL_0001: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0003: Stack underflow*/ <= 4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000c: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ != /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private RectTransform AGEFAGLAHBB
	{
		get
		{
			if (!ONCHHGICJAE)
			{
				return PHDFMHIEGMD;
			}
			return PJIMIONEGGE;
		}
	}

	private ScrollListChild AANJBGGKKLO
	{
		get
		{
			if (!ONCHHGICJAE)
			{
				return EAMKCIMGEFB;
			}
			return GKNPPDECEFB;
		}
	}

	[CompilerGenerated]
	private void PBLIBBDINFN(GameObject PJIBLJBPEAO)
	{
		AAFFJDNKDDD = !AAFFJDNKDDD;
		CBCPOAIPMLD.SetBool("Open", AAFFJDNKDDD);
		CBCPOAIPMLD.Update(0f);
		LayoutRebuilder.ForceRebuildLayoutImmediate(GNFHEGJOLAO);
		OIOFFJODHEC(JBPNKNFBNEJ: true);
		HMOECOMBMPA.CCCBFPKFLOI();
	}

	[CompilerGenerated]
	private void OBHIEFDJMLN(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void BHJMMCHHNIN(GameObject PJIBLJBPEAO)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (object)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/% /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void GADGNPOFIGG(object BPHHALPPCME)
	{
		DDEJPFDLGCM.HKDFMBIALHO();
		HMOECOMBMPA.DDNBMOOBJPP();
	}

	private void KBLAFMOPOGA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		foreach (KeyValuePair<HJIDLMLOJGF, AMLJHEGFDKH> item in PCAJBMPJPOH)
		{
			item.Value.POHPJCMBLBN();
		}
		LODCKJGCBLB?.POHPJCMBLBN();
		BIGDFGEPDKK?.POHPJCMBLBN();
	}

	private void MKEEGDFKBLB()
	{
		if (BALFHKCEIBG || !ONCHHGICJAE)
		{
			return;
		}
		if (OMNKJEGBDFA.MCNIPAJHLGL != null)
		{
			AIHPJBOIGGE.KJKHOEOBEPE(JLDANEKNAAH: false);
			CBEAKPCOAEB.KJKHOEOBEPE(JLDANEKNAAH: false);
			FLNABNBHHMF.KJKHOEOBEPE(JLDANEKNAAH: false);
			DKOGEODBCFM.KJKHOEOBEPE(JLDANEKNAAH: false);
			EFIAFLGFEBN.KJKHOEOBEPE(JLDANEKNAAH: false);
			AKGLBGHHEOK.KJKHOEOBEPE(JLDANEKNAAH: false);
			MHEILDAKNGF.AGHHMENBCAK(IDJOLHPECMD: false);
			DBHCAGDMCNI.AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		int num = JKLDNGDCEBM.FindIndex((FOAFPJAKBOK IEILGMKCPBD) => IEILGMKCPBD.IMOJDBGBFMP == EMNEDDHKECL);
		DBHCAGDMCNI.AGHHMENBCAK(DDHPONJGIIJ == 0 && num > 0);
		MHEILDAKNGF.AGHHMENBCAK(DDHPONJGIIJ == 0 && num >= 0 && num < JKLDNGDCEBM.Count - 1);
		CKCFMAAMCKC cKCFMAAMCKC = OMNKJEGBDFA.LAHPNPALPDP as CKCFMAAMCKC;
		if (cKCFMAAMCKC != null && (cKCFMAAMCKC.KMGKMBGJOCK == HJIDLMLOJGF.Repo || cKCFMAAMCKC.KMGKMBGJOCK == HJIDLMLOJGF.Bag || cKCFMAAMCKC.KMGKMBGJOCK == HJIDLMLOJGF.Season || cKCFMAAMCKC.KMGKMBGJOCK == HJIDLMLOJGF.AttachmentRepo))
		{
			FLNABNBHHMF.KJKHOEOBEPE(cKCFMAAMCKC.KMGKMBGJOCK == HJIDLMLOJGF.Bag);
			NJEDNGHNLKB fEGHKMHMHPE = cKCFMAAMCKC.FEGHKMHMHPE;
			HJIDLMLOJGF kMGKMBGJOCK = ((cKCFMAAMCKC.KMGKMBGJOCK == HJIDLMLOJGF.Bag && fEGHKMHMHPE != null) ? MHJIIPMGNOD.KKCOHOJLAKF(fEGHKMHMHPE.LPPNHNIELOA) : HJIDLMLOJGF.Bag);
			AIHPJBOIGGE.KJKHOEOBEPE(fEGHKMHMHPE != null && fEGHKMHMHPE.MEGFONCMLPG != 0L && OMNKJEGBDFA.PLDFIPDGECC(fEGHKMHMHPE, kMGKMBGJOCK));
			DKOGEODBCFM.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (cKCFMAAMCKC.FEGHKMHMHPE != null && cKCFMAAMCKC.FEGHKMHMHPE.MEGFONCMLPG != 0L)
			{
				GPJHOIEDJGH dataById = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(cKCFMAAMCKC.FEGHKMHMHPE.DGCLFFFHGPI().NLCEOGLCJCH);
				CBEAKPCOAEB.KJKHOEOBEPE(dataById != null && dataById.KHBIBKFEMNE != 0 && cKCFMAAMCKC.FEGHKMHMHPE.PLOJGEPEHHL > 1);
			}
			else
			{
				CBEAKPCOAEB.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		else
		{
			AIHPJBOIGGE.KJKHOEOBEPE(JLDANEKNAAH: false);
			CBEAKPCOAEB.KJKHOEOBEPE(JLDANEKNAAH: false);
			FLNABNBHHMF.KJKHOEOBEPE(JLDANEKNAAH: false);
			DKOGEODBCFM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		EFIAFLGFEBN.KJKHOEOBEPE(cKCFMAAMCKC == null || !cKCFMAAMCKC.FEGHKMHMHPE.ACICCCDGLIF());
		AKGLBGHHEOK.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))
		{
			if (Input.GetKeyUp(KeyCode.F) && EFIAFLGFEBN.gameObject.activeSelf)
			{
				ANKHKMGHHOB.ONCMPCMKHKE();
				CGBMGEDJEOK.GIHGGCIHBLK(9700003);
				BALFHKCEIBG = true;
				Singleton<MHJIIPMGNOD>.Instance.NIMDFIGOHKG((int o) =>
				{
					BALFHKCEIBG = false;
				});
				return;
			}
			if (Input.GetKeyUp(KeyCode.L) && AKGLBGHHEOK.gameObject.activeSelf)
			{
				PFOEHPGCBIO();
				return;
			}
		}
		if (Input.GetKeyUp(KeyCode.F) && AIHPJBOIGGE.gameObject.activeSelf)
		{
			ANKHKMGHHOB.MLBDIJOEAFN(cKCFMAAMCKC.FEGHKMHMHPE.LPPNHNIELOA);
			BALFHKCEIBG = true;
			Singleton<MHJIIPMGNOD>.Instance.KBCCIBLDPNP(cKCFMAAMCKC.FEGHKMHMHPE, (uint)cKCFMAAMCKC.MFKPKHGPOCK, cKCFMAAMCKC.KMGKMBGJOCK, (int no) =>
			{
				BALFHKCEIBG = false;
				ANKHKMGHHOB.ONCMPCMKHKE();
			}, 0uL);
		}
		else if (Input.GetKeyUp(KeyCode.L) && FLNABNBHHMF.gameObject.activeSelf)
		{
			OMNKJEGBDFA.DBFOLCPHKGI.Add(cKCFMAAMCKC.MFKPKHGPOCK);
			Singleton<MHJIIPMGNOD>.Instance.NPMDDBAIDMP();
			OMNKJEGBDFA.DBFOLCPHKGI.Clear();
		}
		else if (Input.GetKeyUp(KeyCode.Q) && DDHPONJGIIJ == 0)
		{
			ANKHKMGHHOB.ONCMPCMKHKE();
			if (num > 0)
			{
				CLIJNLNACLC(JKLDNGDCEBM.get_Item(num - 1).IMOJDBGBFMP);
			}
		}
		else if (Input.GetKeyUp(KeyCode.E) && DDHPONJGIIJ == 0)
		{
			ANKHKMGHHOB.ONCMPCMKHKE();
			if (num >= 0 && num < JKLDNGDCEBM.Count - 1)
			{
				CLIJNLNACLC(JKLDNGDCEBM.get_Item(num + 1).IMOJDBGBFMP);
			}
		}
		else if (Input.GetKeyUp(KeyCode.W))
		{
			ANKHKMGHHOB.ONCMPCMKHKE();
			if (HMOECOMBMPA.ELCPKFHEGDH() > 0)
			{
				LPGIGAPADOL(HMOECOMBMPA.ELCPKFHEGDH() - 1);
			}
		}
		else if (Input.GetKeyUp(KeyCode.S))
		{
			ANKHKMGHHOB.ONCMPCMKHKE();
			if (HMOECOMBMPA.ELCPKFHEGDH() < HMOECOMBMPA.AAELMJEPBID() - 1)
			{
				LPGIGAPADOL(HMOECOMBMPA.ELCPKFHEGDH() + 1);
			}
		}
	}

	public void AAENMDDOBLK(NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null)
		{
			IIDJHBLGNAF((MHJIIPMGNOD.KKCOHOJLAKF(OIAPNLFMIFI.LPPNHNIELOA) == HJIDLMLOJGF.AttachmentRepo) ? 1 : 0);
		}
	}

	public void PFOEHPGCBIO()
	{
		OMNKJEGBDFA.NKJMJDLDEKP(!OMNKJEGBDFA.IKMKPKJLMMA);
		HNKCBFJHELO.EJIOKCJNFOL(!OMNKJEGBDFA.IKMKPKJLMMA);
		FKGNOOJLCNP.EJIOKCJNFOL(!OMNKJEGBDFA.IKMKPKJLMMA);
		LODCKJGCBLB?.FIPBOLJNDOL();
		HMOECOMBMPA.FIPBOLJNDOL();
		DDEJPFDLGCM.FIPBOLJNDOL();
		foreach (KeyValuePair<HJIDLMLOJGF, AMLJHEGFDKH> item in PCAJBMPJPOH)
		{
			item.Value.FIPBOLJNDOL();
		}
		IEPHCLOBEMD.AGHHMENBCAK(OMNKJEGBDFA.IKMKPKJLMMA);
	}

	public static void EGPAGFFCFKB(NJEDNGHNLKB OPGCFJOHEFO, NJEDNGHNLKB NELMLHEJKBA, uint GLMHFKJLMDP, HJIDLMLOJGF KMGKMBGJOCK)
	{
		if (KMGKMBGJOCK == HJIDLMLOJGF.Equip)
		{
			KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(OPGCFJOHEFO.LPPNHNIELOA);
			MMADDGJMDOH mMADDGJMDOH = ((dataById == null) ? null : LKPKEOCIFAI.CDHEJEEJLFM.GetDataById(dataById.ABPPMKJLBDD));
			uint num = dataById?.KCHBNAKPMJI ?? 0;
			KNAOGKHFFAI dataById2 = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(NELMLHEJKBA.LPPNHNIELOA);
			MMADDGJMDOH mMADDGJMDOH2 = ((dataById2 == null) ? null : LKPKEOCIFAI.CDHEJEEJLFM.GetDataById(dataById2.ABPPMKJLBDD));
			uint num2 = dataById2?.KCHBNAKPMJI ?? 0;
			GGGOMHBIMHG.Clear();
			LNMKPLPEMGN lNMKPLPEMGN = null;
			LNMKPLPEMGN lNMKPLPEMGN2 = null;
			if (NELMLHEJKBA.NMKNFHAPBBA != null && NELMLHEJKBA.NMKNFHAPBBA.PNJDHEGNJDL.Count > 0 && NELMLHEJKBA.NMKNFHAPBBA.PNJDHEGNJDL[0] != 0)
			{
				PIFPDLFAIHL dataById3 = LKPKEOCIFAI.AIJEAGOAKEF.GetDataById(NELMLHEJKBA.NMKNFHAPBBA.PNJDHEGNJDL[0]);
				lNMKPLPEMGN = LKPKEOCIFAI.BKLMFAHACEH.GetDataById(dataById3.NCOHJEOJKMJ);
			}
			if (OPGCFJOHEFO.NMKNFHAPBBA != null && OPGCFJOHEFO.NMKNFHAPBBA.PNJDHEGNJDL.Count > 0 && OPGCFJOHEFO.NMKNFHAPBBA.PNJDHEGNJDL[0] != 0)
			{
				PIFPDLFAIHL dataById4 = LKPKEOCIFAI.AIJEAGOAKEF.GetDataById(OPGCFJOHEFO.NMKNFHAPBBA.PNJDHEGNJDL[0]);
				lNMKPLPEMGN2 = LKPKEOCIFAI.BKLMFAHACEH.GetDataById(dataById4.NCOHJEOJKMJ);
			}
			if (mMADDGJMDOH != null)
			{
				foreach (int item in mMADDGJMDOH.MNHPMADHOGL.OMLJOLDNBOE)
				{
					GGGOMHBIMHG.Add(item);
				}
			}
			if (mMADDGJMDOH2 != null)
			{
				foreach (int item2 in mMADDGJMDOH2.MNHPMADHOGL.OMLJOLDNBOE)
				{
					GGGOMHBIMHG.Add(item2);
				}
			}
			if (lNMKPLPEMGN != null)
			{
				foreach (int item3 in lNMKPLPEMGN.MNHPMADHOGL.OMLJOLDNBOE)
				{
					GGGOMHBIMHG.Add(item3);
				}
			}
			if (lNMKPLPEMGN2 != null)
			{
				foreach (int item4 in lNMKPLPEMGN2.MNHPMADHOGL.OMLJOLDNBOE)
				{
					GGGOMHBIMHG.Add(item4);
				}
			}
			foreach (int item5 in GGGOMHBIMHG)
			{
				int num3 = 0;
				if (mMADDGJMDOH2 != null && mMADDGJMDOH2.IBCKNHDOMOB.ContainsKey(item5))
				{
					num3 = MHJIIPMGNOD.OMPHPKNLEAE(NELMLHEJKBA, item5, mMADDGJMDOH2.IBCKNHDOMOB[item5]);
				}
				if (lNMKPLPEMGN != null && lNMKPLPEMGN.IBCKNHDOMOB.ContainsKey(item5))
				{
					num3 += lNMKPLPEMGN.IBCKNHDOMOB[item5];
				}
				int num4 = 0;
				if (mMADDGJMDOH != null && mMADDGJMDOH.IBCKNHDOMOB.ContainsKey(item5))
				{
					num4 = MHJIIPMGNOD.OMPHPKNLEAE(OPGCFJOHEFO, item5, mMADDGJMDOH.IBCKNHDOMOB[item5]);
				}
				if (lNMKPLPEMGN2 != null && lNMKPLPEMGN2.IBCKNHDOMOB.ContainsKey(item5))
				{
					num4 += lNMKPLPEMGN2.IBCKNHDOMOB[item5];
				}
				if (num4 == num3)
				{
					continue;
				}
				HEOKCNMKBJH dataById5 = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(item5);
				if (dataById5 != null && dataById5.KKPPGNAGBME == 1)
				{
					string text = MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)item5, num4 - num3);
					bool flag = num4 > num3;
					if (dataById5.KKCIBOBBMCL)
					{
						flag = !flag;
					}
					string text2 = (flag ? "#21D65C" : "#EB3A3A");
					text = ((num4 <= num3) ? (dataById5.NALBOGJHKLA.EFBNCCHMFCE + " <color=" + text2 + ">" + text + "</color>") : (dataById5.NALBOGJHKLA.EFBNCCHMFCE + " <color=" + text2 + ">+" + text + "</color>"));
					ACMHJPFHBAC(GPEFLADAKEG.Prop, text, flag);
				}
			}
			if (num != num2)
			{
				if (num2 != 0)
				{
					string eFBNCCHMFCE = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2015002), GLINJICJJAE(NELMLHEJKBA.DGCLFFFHGPI()));
					ACMHJPFHBAC(GPEFLADAKEG.NormalText, eFBNCCHMFCE);
				}
				if (num != 0)
				{
					string eFBNCCHMFCE2 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2015001), GLINJICJJAE(OPGCFJOHEFO.DGCLFFFHGPI()));
					ACMHJPFHBAC(GPEFLADAKEG.NormalText, eFBNCCHMFCE2);
				}
			}
		}
		if (KMGKMBGJOCK == HJIDLMLOJGF.WeaponMod)
		{
			IJJCGHOAMOD dataById6 = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(OPGCFJOHEFO.LPPNHNIELOA, ignoreEmpty: true);
			FEFLNFPDAKK fEFLNFPDAKK = ((dataById6 == null) ? null : LKPKEOCIFAI.DFHEMHCEMCP.GetDataById(dataById6.ABPPMKJLBDD));
			uint num5 = dataById6?.KCHBNAKPMJI ?? 0;
			IJJCGHOAMOD dataById7 = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(NELMLHEJKBA.LPPNHNIELOA);
			FEFLNFPDAKK fEFLNFPDAKK2 = ((dataById7 == null) ? null : LKPKEOCIFAI.DFHEMHCEMCP.GetDataById(dataById7.ABPPMKJLBDD));
			uint num6 = dataById7?.KCHBNAKPMJI ?? 0;
			GGGOMHBIMHG.Clear();
			if (fEFLNFPDAKK != null)
			{
				foreach (int item6 in fEFLNFPDAKK.MNHPMADHOGL.OMLJOLDNBOE)
				{
					GGGOMHBIMHG.Add(item6);
				}
			}
			if (fEFLNFPDAKK2 != null)
			{
				foreach (int item7 in fEFLNFPDAKK2.MNHPMADHOGL.OMLJOLDNBOE)
				{
					GGGOMHBIMHG.Add(item7);
				}
			}
			PCODPEIDJAH dataById8 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
			foreach (int item8 in GGGOMHBIMHG)
			{
				int hPIPLBANFCC = 0;
				if (fEFLNFPDAKK2 != null && fEFLNFPDAKK2.IBCKNHDOMOB.ContainsKey(item8))
				{
					hPIPLBANFCC = fEFLNFPDAKK2.IBCKNHDOMOB[item8];
				}
				int hPIPLBANFCC2 = 0;
				if (fEFLNFPDAKK != null && fEFLNFPDAKK.IBCKNHDOMOB.ContainsKey(item8))
				{
					hPIPLBANFCC2 = fEFLNFPDAKK.IBCKNHDOMOB[item8];
				}
				hPIPLBANFCC = MHJIIPMGNOD.OMPHPKNLEAE(NELMLHEJKBA, item8, hPIPLBANFCC);
				hPIPLBANFCC2 = MHJIIPMGNOD.OMPHPKNLEAE(OPGCFJOHEFO, item8, hPIPLBANFCC2);
				if (hPIPLBANFCC2 == hPIPLBANFCC)
				{
					continue;
				}
				HEOKCNMKBJH dataById9 = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(item8);
				if (dataById9 != null && dataById9.KKPPGNAGBME == 1)
				{
					string text3 = MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)item8, hPIPLBANFCC2 - hPIPLBANFCC);
					bool flag2 = hPIPLBANFCC2 > hPIPLBANFCC;
					if (dataById9.KKCIBOBBMCL)
					{
						flag2 = !flag2;
					}
					string text4 = (flag2 ? "#21D65C" : "#EB3A3A");
					text3 = string.Concat(str2: (hPIPLBANFCC2 <= hPIPLBANFCC) ? (dataById9.NALBOGJHKLA.EFBNCCHMFCE + " <color=" + text4 + ">" + text3 + "</color>") : (dataById9.NALBOGJHKLA.EFBNCCHMFCE + " <color=" + text4 + ">+" + text3 + "</color>"), str0: KFDLNMLBILN(dataById8), str1: " ");
					ACMHJPFHBAC(GPEFLADAKEG.Prop, text3, flag2);
				}
			}
			if (num5 != num6)
			{
				if (num6 != 0)
				{
					string text5 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2015002), GLINJICJJAE(NELMLHEJKBA.DGCLFFFHGPI()));
					text5 = KFDLNMLBILN(dataById8) + " " + text5;
					ACMHJPFHBAC(GPEFLADAKEG.NormalText, text5);
				}
				if (num5 != 0)
				{
					string text6 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2015001), GLINJICJJAE(OPGCFJOHEFO.DGCLFFFHGPI()));
					text6 = KFDLNMLBILN(dataById8) + " " + text6;
					ACMHJPFHBAC(GPEFLADAKEG.NormalText, text6);
				}
			}
		}
		if (KMGKMBGJOCK == HJIDLMLOJGF.ExclusiveWeapon)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
			Dictionary<uint, uint> dictionary3 = new Dictionary<uint, uint>();
			Dictionary<uint, uint> dictionary4 = new Dictionary<uint, uint>();
			BKGOIGGCGIM(OPGCFJOHEFO, dictionary, dictionary3);
			BKGOIGGCGIM(NELMLHEJKBA, dictionary2, dictionary4);
			PCODPEIDJAH dataById10 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
			GGGOMHBIMHG.Clear();
			foreach (int key in dictionary.Keys)
			{
				GGGOMHBIMHG.Add(key);
			}
			foreach (int key2 in dictionary2.Keys)
			{
				GGGOMHBIMHG.Add(key2);
			}
			foreach (int item9 in GGGOMHBIMHG)
			{
				dictionary2.TryGetValue(item9, out var value);
				dictionary.TryGetValue(item9, out var value2);
				if (value2 == value)
				{
					continue;
				}
				HEOKCNMKBJH dataById11 = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(item9);
				if (dataById11 != null && dataById11.KKPPGNAGBME == 1)
				{
					string text7 = MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)item9, value2 - value);
					bool flag3 = value2 > value;
					if (dataById11.KKCIBOBBMCL)
					{
						flag3 = !flag3;
					}
					string text8 = (flag3 ? "#21D65C" : "#EB3A3A");
					text7 = ((value2 <= value) ? (dataById11.NALBOGJHKLA.EFBNCCHMFCE + " <color=" + text8 + ">" + text7 + "</color>") : (dataById11.NALBOGJHKLA.EFBNCCHMFCE + " <color=" + text8 + ">+" + text7 + "</color>"));
					if (dataById10 != null)
					{
						text7 = KFDLNMLBILN(dataById10) + " " + text7;
					}
					ACMHJPFHBAC(GPEFLADAKEG.Prop, text7, flag3);
				}
			}
			foreach (KeyValuePair<uint, uint> item10 in dictionary4)
			{
				if (!dictionary3.ContainsKey(item10.Key))
				{
					string text9 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2015002), GLINJICJJAE(HOMJKCMHFCE.OMFPOKKFHHO(item10.Value)));
					if (dataById10 != null)
					{
						text9 = KFDLNMLBILN(dataById10) + " " + text9;
					}
					ACMHJPFHBAC(GPEFLADAKEG.NormalText, text9);
				}
			}
			foreach (KeyValuePair<uint, uint> item11 in dictionary3)
			{
				if (!dictionary4.ContainsKey(item11.Key))
				{
					string text10 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2015001), GLINJICJJAE(HOMJKCMHFCE.OMFPOKKFHHO(item11.Value)));
					if (dataById10 != null)
					{
						text10 = KFDLNMLBILN(dataById10) + " " + text10;
					}
					ACMHJPFHBAC(GPEFLADAKEG.NormalText, text10);
				}
			}
		}
		if (!ODBDBHEEMJD.Exists((KKECCGJAMHI p) => p.FPOPELPHALP == GPEFLADAKEG.Prop))
		{
			ACMHJPFHBAC(GPEFLADAKEG.NormalText, HOMJKCMHFCE.OEFJKLGKDEC(2002059));
		}
	}

	private FANCILIMKFE KBAMJKLOGAF()
	{
		foreach (FANCILIMKFE item in ODPNANEJGJE)
		{
			if (!item.IIOABMACGMK.gameObject.activeSelf)
			{
				return item;
			}
		}
		return null;
	}

	private static string KFDLNMLBILN(PCODPEIDJAH KHPNDKKKENF)
	{
		if (KHPNDKKKENF == null)
		{
			return "";
		}
		string text = ColorUtility.ToHtmlStringRGB(HOMJKCMHFCE.BNKHNBLJLLJ(KHPNDKKKENF.LLHOLOLDGHL));
		return "<color=#" + text + ">" + KHPNDKKKENF.MOLMKCBPIAH.EFBNCCHMFCE + "</color>";
	}

	private void GBLFKPIJDCB()
	{
		ANKHKMGHHOB.ONCMPCMKHKE();
		Singleton<MHJIIPMGNOD>.Instance.KDLLEBNGFLN((DDHPONJGIIJ == 1) ? IIMIJKPMDCF.PlayerAttachmentStorage : IIMIJKPMDCF.PlayerStorage);
		Singleton<MHJIIPMGNOD>.Instance.KDLLEBNGFLN(IIMIJKPMDCF.SeasonRepository);
	}

	public static void KALNDCABCFF(HJIDLMLOJGF PAPJDGEPNMB, int JFDBEBMJNEE)
	{
		switch (PAPJDGEPNMB)
		{
		case HJIDLMLOJGF.Repo:
			APLACHMAGIA = JFDBEBMJNEE;
			break;
		case HJIDLMLOJGF.Season:
			CIOKNKKFCLI = JFDBEBMJNEE;
			break;
		default:
			AENCNGNBDID = PAPJDGEPNMB;
			DJJGJLEOABH = JFDBEBMJNEE;
			break;
		}
	}

	private void IIDJHBLGNAF(int PAPJDGEPNMB)
	{
		if (DDHPONJGIIJ != PAPJDGEPNMB)
		{
			DDHPONJGIIJ = PAPJDGEPNMB;
			MLIBBNMKIOE();
			LKDKJGOJEFD();
			CLIJNLNACLC((DDHPONJGIIJ == 1) ? ONODIDLKOBJ : 0u);
			OIOFFJODHEC(JBPNKNFBNEJ: true);
			LayoutRebuilder.ForceRebuildLayoutImmediate(GNFHEGJOLAO);
			HMOECOMBMPA.CCCBFPKFLOI();
		}
	}

	private void BEBHLJEDKMH(bool JBPNKNFBNEJ = false)
	{
		HJIDLMLOJGF kMGKMBGJOCK = ((DDHPONJGIIJ != 1) ? HJIDLMLOJGF.Repo : HJIDLMLOJGF.AttachmentRepo);
		if (JBPNKNFBNEJ)
		{
			HMOECOMBMPA.DDNBMOOBJPP();
		}
		else
		{
			HMOECOMBMPA.PKBKGFGNFBL(kMGKMBGJOCK, EMNEDDHKECL);
		}
		KEDGJNAMFCM();
		int num = 0;
		foreach (JIBNNNKHFIB item in Singleton<MHJIIPMGNOD>.Instance.HPEGFJANGJD)
		{
			if (item.BBIPLPPPFFN != null && item.BBIPLPPPFFN.LPPNHNIELOA != 0)
			{
				num++;
			}
		}
		int num2 = 0;
		foreach (JIBNNNKHFIB item2 in Singleton<MHJIIPMGNOD>.Instance.BHKAGMELBKC)
		{
			if (item2.BBIPLPPPFFN != null && item2.BBIPLPPPFFN.LPPNHNIELOA != 0)
			{
				num2++;
			}
		}
		NMHJDEGGDDH.get_Item(0).CBHNBBGNINH(num, Singleton<MHJIIPMGNOD>.Instance.HPEGFJANGJD.Count);
		NMHJDEGGDDH.get_Item(1).CBHNBBGNINH(num2, Singleton<MHJIIPMGNOD>.Instance.BHKAGMELBKC.Count);
		RepeatedField<JIBNNNKHFIB> repeatedField = ((DDHPONJGIIJ == 1) ? Singleton<MHJIIPMGNOD>.Instance.BHKAGMELBKC : Singleton<MHJIIPMGNOD>.Instance.HPEGFJANGJD);
		int num3 = ((DDHPONJGIIJ == 1) ? num2 : num);
		int count = repeatedField.Count;
		ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2019035), num3, count);
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC((DDHPONJGIIJ == 1) ? 2021015 : 2002022);
		if (DDHPONJGIIJ == 1)
		{
			GOHMINAOAOF dataById = LKPKEOCIFAI.KBEKDFCICLP.GetDataById(ONODIDLKOBJ, ignoreEmpty: true);
			POLLHGLNHMB.text = ((dataById != null) ? dataById.LOFOELMBDBM.EFBNCCHMFCE : HOMJKCMHFCE.OEFJKLGKDEC(2021015));
		}
		else if (EMNEDDHKECL == 0)
		{
			POLLHGLNHMB.text = HOMJKCMHFCE.OEFJKLGKDEC(2016004);
		}
		else
		{
			GOHMINAOAOF dataById2 = LKPKEOCIFAI.KBEKDFCICLP.GetDataById(EMNEDDHKECL);
			POLLHGLNHMB.text = ((dataById2 != null) ? dataById2.LOFOELMBDBM.EFBNCCHMFCE : HOMJKCMHFCE.OEFJKLGKDEC(2016004));
		}
		OBOEPKHJEBJ.KJKHOEOBEPE(HMOECOMBMPA.AEPKHONEOHD() == 0);
	}

	private static void BKGOIGGCGIM(NJEDNGHNLKB JFAPFGPBLIB, Dictionary<int, int> AKDMIOOJIHJ, Dictionary<uint, uint> FLDJKGEENIJ)
	{
		if (JFAPFGPBLIB == null)
		{
			return;
		}
		MHJIIPMGNOD.CGKPFLCJPNO(JFAPFGPBLIB, AKDMIOOJIHJ);
		int num = MHJIIPMGNOD.GMLIHOJGGNB(JFAPFGPBLIB);
		for (int i = 0; i < num; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = MHJIIPMGNOD.FLMOFCJKOJJ(JFAPFGPBLIB, i);
			if (nJEDNGHNLKB == null || nJEDNGHNLKB.LPPNHNIELOA == 0)
			{
				continue;
			}
			CLCJGFIDCEL dataById = LKPKEOCIFAI.HAKGEHAHPBD.GetDataById(nJEDNGHNLKB.LPPNHNIELOA, ignoreEmpty: true);
			if (dataById?.JECGNLBOHDK == null)
			{
				continue;
			}
			for (int j = 0; j < dataById.JECGNLBOHDK.Count; j++)
			{
				uint num2 = dataById.JECGNLBOHDK[j];
				if (num2 != 0 && !FLDJKGEENIJ.ContainsKey(num2))
				{
					FLDJKGEENIJ.set_Item(num2, nJEDNGHNLKB.LPPNHNIELOA);
				}
			}
		}
	}

	protected override void HEIOIBOCHLK()
	{
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
		{
			DDEJPFDLGCM.HKDFMBIALHO();
			HMOECOMBMPA.DDNBMOOBJPP();
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		PEMPEKPKOLC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MobileTab");
		EIHOHGNGDDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PCTab");
		NCNPOGMOHKK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_MobileTab");
		BKEJGAAHHCP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_PCTab");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		BIJEGFPKCGO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_PC");
		JGFHKAIIBFH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Mobile");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		HLKMGIMCGGN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SelTip");
		AABKHJJJHIK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpWeaponProps");
		EMJJKHPFHLE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItemPropsBrief");
		LINOHNKIHBF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DragItem");
		OMIDEAJLIKJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DragIcon");
		JCADIJLPACL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TransLock");
		CCENOOGMDCL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpESPlayerUseItem");
		CHGOMILKPLF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpUseItem");
		HNKCBFJHELO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Sort");
		ILCMGPGPMPH = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCKeyComponent_BtnTabL_PC");
		LGPNECMCPOC = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCKeyComponent_BtnTabR_PC");
		CFAHIOIGPGL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_ScrollbarTip1");
		BBCBHIGABKK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_ScrollbarTip2");
		LAIJKDKNMCH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ESItemInfoS");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
		KCIMILPGFHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRefreshTip");
		PIGFLILDAKP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ESComTip");
		AIHPJBOIGGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnTransfer_PC");
		CBEAKPCOAEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnSplit_PC");
		AKGLBGHHEOK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnAllLock_PC");
		FLNABNBHHMF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnLock_PC");
		EFIAFLGFEBN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnAllTransfer_PC");
		DKOGEODBCFM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnTransfer1_PC");
		CBCPOAIPMLD = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpSeason");
		LGEAAGCKEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSeasonRefresh");
		FCGKCNLIIMD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpListSeason");
		EHFBCKKOBMN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumSeason");
		EEIPKFBENPK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_InfoSeason");
		BMGOBHODECO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SelTipSeason");
		HNEGGJEAFFL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_ScrollbarTipSeason1");
		KOKOFJDLLLA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_ScrollbarTipSeason2");
		BLAFBEHELEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpListSeason");
		ANPAJAGFBAG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ArrowSeason");
		PPOBKCBPMHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSeason");
		KABOOJECGIG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameSeason");
		FDKDHFHCMEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LogoIconSeason");
		PAFEOJICCLC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_RedPointSeason");
		EAMKCIMGEFB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TabNum");
		KIIAFINBHCF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_NumArrowL");
		EKMLBNGBHKM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_NumArrowR");
		PHDFMHIEGMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTabNumList");
		FKGNOOJLCNP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SortMobile");
		PJIMIONEGGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTabNumListPC");
		GKNPPDECEFB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TabNumPC");
		GNFHEGJOLAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLeft");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		GAJNMMIBOMI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpType");
		MOAGABGOBMH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpType");
		PLEOELFLJOO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpName");
	}

	public bool FGKFABLJJCJ(HJIDLMLOJGF KMGKMBGJOCK)
	{
		if (KMGKMBGJOCK == HJIDLMLOJGF.AttachmentRepo)
		{
			KMGKMBGJOCK = HJIDLMLOJGF.Repo;
		}
		if (PCAJBMPJPOH.TryGetValue(KMGKMBGJOCK, out var value))
		{
			return value.BDHCINAJDOI();
		}
		return false;
	}

	[CompilerGenerated]
	private void DEDOBDBCFJE()
	{
		EIFOALFKIIE(0);
	}

	private void NOCPOIOFHPH()
	{
		NMHJDEGGDDH.Add(new KFDKMFCMOEI(MOAGABGOBMH.GHHMGPGKEBD()));
		NMHJDEGGDDH.get_Item(0).PKBKGFGNFBL(2016003u, () =>
		{
			EIFOALFKIIE(0);
		});
		NMHJDEGGDDH.Add(new KFDKMFCMOEI(MOAGABGOBMH.GHHMGPGKEBD()));
		NMHJDEGGDDH.get_Item(1).PKBKGFGNFBL(2021015u, () =>
		{
			EIFOALFKIIE(1);
		});
		MLIBBNMKIOE();
	}

	[CompilerGenerated]
	private void EIIPHJHPNOC(GameObject PJIBLJBPEAO)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (object)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/% /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public static void ACMHJPFHBAC(GPEFLADAKEG FPOPELPHALP, string EFBNCCHMFCE = "", bool JJGCJDLBELD = true)
	{
		KKECCGJAMHI item = new KKECCGJAMHI
		{
			FPOPELPHALP = FPOPELPHALP,
			EFBNCCHMFCE = EFBNCCHMFCE,
			JJGCJDLBELD = JJGCJDLBELD
		};
		ODBDBHEEMJD.Add(item);
	}

	[CompilerGenerated]
	private void OKDAMKAFODH(GameObject PJIBLJBPEAO)
	{
		LPGIGAPADOL(HMOECOMBMPA.ELCPKFHEGDH() - 1);
	}

	public void CBLCCEDDMLN(INLPKIPKCJI IEILGMKCPBD)
	{
		if (ONCHHGICJAE)
		{
			BIGDFGEPDKK?.CBLCCEDDMLN(IEILGMKCPBD);
		}
		else
		{
			LODCKJGCBLB?.CBLCCEDDMLN(IEILGMKCPBD);
		}
	}

	protected override void ALOHINJCNFG()
	{
		EGEIFBBKPLP();
	}

	private void LHKMJLKNAGP()
	{
		ODBDBHEEMJD.Clear();
	}

	private void JNGOKOKKDJP()
	{
		if (PEBPKOBBJBE >= 0)
		{
			int pEBPKOBBJBE = PEBPKOBBJBE;
			PEBPKOBBJBE = -1;
			CKCFMAAMCKC.CNPOILEOFHF.Add(new CKCFMAAMCKC.KGMDDFGJPPG
			{
				KMGKMBGJOCK = HJIDLMLOJGF.AttachmentRepo,
				MFKPKHGPOCK = (uint)pEBPKOBBJBE
			});
			Singleton<MessageSystemEx>.Instance.SendMessage(43012u, null);
			CKCFMAAMCKC.CNPOILEOFHF.Clear();
		}
	}

	private void LKDKJGOJEFD()
	{
		bool flag = GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC;
		bool flag2 = DDHPONJGIIJ == 0;
		EIHOHGNGDDH.KJKHOEOBEPE(flag & flag2);
		PEMPEKPKOLC.KJKHOEOBEPE(!flag & flag2);
		PLEOELFLJOO.KJKHOEOBEPE(flag2);
		foreach (FOAFPJAKBOK item in JKLDNGDCEBM)
		{
			Object.Destroy(item.IIOABMACGMK.gameObject);
		}
		JKLDNGDCEBM.Clear();
		ScrollListChild scrollListChild = (flag ? BKEJGAAHHCP : NCNPOGMOHKK);
		if (!flag2)
		{
			ONODIDLKOBJ = GGLPNGDPKFO();
			return;
		}
		JKLDNGDCEBM.Add(new FOAFPJAKBOK(scrollListChild.GHHMGPGKEBD()));
		JKLDNGDCEBM.get_Item(0).PKBKGFGNFBL(0u, () =>
		{
			CLIJNLNACLC(0u);
		});
		using (IEnumerator<GOHMINAOAOF> enumerator2 = (from category in LKPKEOCIFAI.KBEKDFCICLP.GetList()
			orderby category.IHCHOJFOAAJ
			select category).GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				EFPHEELEBKD CS_0024_003C_003E8__locals5 = new EFPHEELEBKD();
				CS_0024_003C_003E8__locals5._003C_003E4__this = this;
				CS_0024_003C_003E8__locals5.VARIABLE = enumerator2.Current;
				FOAFPJAKBOK fOAFPJAKBOK = new FOAFPJAKBOK(scrollListChild.GHHMGPGKEBD());
				JKLDNGDCEBM.Add(fOAFPJAKBOK);
				fOAFPJAKBOK.PKBKGFGNFBL(CS_0024_003C_003E8__locals5.VARIABLE.IHCHOJFOAAJ, () =>
				{
					CS_0024_003C_003E8__locals5._003C_003E4__this.CLIJNLNACLC(CS_0024_003C_003E8__locals5.VARIABLE.IHCHOJFOAAJ);
				});
			}
		}
		JKLDNGDCEBM.get_Item(JKLDNGDCEBM.Count - 1).HIBKCJLJIOC(IDJOLHPECMD: false);
	}

	private void PDALDDPMGBN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PCAJBMPJPOH.get_Item(HJIDLMLOJGF.Bag).PKBKGFGNFBL(HJIDLMLOJGF.Bag);
	}

	private void MLIBBNMKIOE()
	{
		for (int i = 0; i < NMHJDEGGDDH.Count; i++)
		{
			NMHJDEGGDDH.get_Item(i).NKKEJDKGIKJ(i == DDHPONJGIIJ);
		}
	}

	private void LPGIGAPADOL(int LHKIBIICEFP)
	{
		HMOECOMBMPA.DCADCAGIIPB(LHKIBIICEFP);
		IPMCGHJLOLH();
	}

	private void GADPOOLHFDJ()
	{
		ODBDBHEEMJD.Clear();
		for (int i = 0; i < 3; i++)
		{
			ODPNANEJGJE.Add(new FANCILIMKFE(PIGFLILDAKP.GHHMGPGKEBD()));
			ODPNANEJGJE.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	public void ILAPEGLENKM(AMLJHEGFDKH NPOONBKCEDO, HJIDLMLOJGF KMGKMBGJOCK)
	{
		PCAJBMPJPOH.Add(KMGKMBGJOCK, NPOONBKCEDO);
	}

	protected override void FAGHHFMMNLH()
	{
		MFIMCODOLFO = false;
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		CEJMCGJJEIE = PAFEOJICCLC.GHHMGPGKEBD();
		OMNKJEGBDFA.IKMKPKJLMMA = false;
		HMOECOMBMPA = new APKOMJLHMKI(CMKMNMPAKDE, HLKMGIMCGGN.GetComponent<RectTransform>());
		HMOECOMBMPA.FELPMKDFPDL((int)LKPKEOCIFAI.PBKDJDIEMAG.EAEAEKBBABF);
		PCAJBMPJPOH.Add(HJIDLMLOJGF.Repo, HMOECOMBMPA);
		DDEJPFDLGCM = new AHMNLNECPJL(FCGKCNLIIMD, BMGOBHODECO.GetComponent<RectTransform>());
		PCAJBMPJPOH.Add(HJIDLMLOJGF.Season, DDEJPFDLGCM);
		MHCKECCEIAH.DCCGIKDBLPO(KIIAFINBHCF).onClick = (GameObject PJIBLJBPEAO) =>
		{
			LPGIGAPADOL(HMOECOMBMPA.ELCPKFHEGDH() - 1);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EKMLBNGBHKM).onClick = (GameObject PJIBLJBPEAO) =>
		{
			LPGIGAPADOL(HMOECOMBMPA.ELCPKFHEGDH() + 1);
		};
		IIDCEBOFIKF.LOKOOMCIEGI(ODDKEKFADEO);
		IIDCEBOFIKF.GBAHFMJDMEJ(CFAHIOIGPGL.gameObject, BBCBHIGABKK.gameObject);
		INHDMPMEKIL.LOKOOMCIEGI(BLAFBEHELEO);
		INHDMPMEKIL.GBAHFMJDMEJ(HNEGGJEAFFL.gameObject, KOKOFJDLLLA.gameObject);
		EGEIFBBKPLP();
		NOCPOIOFHPH();
		LKDKJGOJEFD();
		CLIJNLNACLC(0u);
		DOBELLMBOMG();
		CMLKDCLHHDE();
		OIOFFJODHEC();
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(EEIPKFBENPK).onClick = (GameObject go) =>
		{
			MessageBox.GDIJNFPJOMH(HOMJKCMHFCE.OEFJKLGKDEC(2019036), HOMJKCMHFCE.OEFJKLGKDEC(2019037), KOOODOBOGBA.OFPKOLFGBEM.Default, GAMGJNIMBJF: true);
		};
		MHCKECCEIAH.DCCGIKDBLPO(HNKCBFJHELO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (object)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/% /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(FKGNOOJLCNP).onClick = (GameObject PJIBLJBPEAO) =>
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (object)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/% /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(ANPAJAGFBAG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			AAFFJDNKDDD = !AAFFJDNKDDD;
			CBCPOAIPMLD.SetBool("Open", AAFFJDNKDDD);
			CBCPOAIPMLD.Update(0f);
			LayoutRebuilder.ForceRebuildLayoutImmediate(GNFHEGJOLAO);
			OIOFFJODHEC(JBPNKNFBNEJ: true);
			HMOECOMBMPA.CCCBFPKFLOI();
		};
		Singleton<MessageSystemEx>.Instance.AddListener(43002u, PPNGIIACLLF);
		Singleton<MessageSystemEx>.Instance.AddListener(43003u, MLKHMIDPGEH);
		Singleton<MessageSystemEx>.Instance.AddListener(43001u, MLKHMIDPGEH);
		Singleton<MessageSystemEx>.Instance.AddListener(43012u, KBLAFMOPOGA);
		Singleton<MessageSystemEx>.Instance.AddListener(43004u, PDALDDPMGBN);
		OMNKJEGBDFA.BBPGBPPNOFI = LINOHNKIHBF;
		IEPHCLOBEMD = new KDBAGPGEFNN(JCADIJLPACL.GHHMGPGKEBD(), this);
		IEPHCLOBEMD.AGHHMENBCAK(IDJOLHPECMD: false);
		if (ONCHHGICJAE)
		{
			LAIJKDKNMCH.KJKHOEOBEPE(JLDANEKNAAH: true);
			LMDFGLFELON = new AOKOBMBDGFN(LAIJKDKNMCH.GHHMGPGKEBD());
			LMDFGLFELON.AGHHMENBCAK(IDJOLHPECMD: false);
			CFAHIOIGPGL.KJKHOEOBEPE(JLDANEKNAAH: false);
			BBCBHIGABKK.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		CGFACABLENL();
		GADPOOLHFDJ();
		Singleton<FFCPJMPJBKK>.Instance.FPKMFAAEKIN();
		Singleton<FFCPJMPJBKK>.Instance.DCDNJLKAIBC = false;
	}

	private void OIOFFJODHEC(bool JBPNKNFBNEJ = false)
	{
		NBKJEELCDOO nBKJEELCDOO = Singleton<MHJIIPMGNOD>.Instance.NEEMGEAACGF;
		ODNPKGAOBJL oDNPKGAOBJL = ((nBKJEELCDOO == null) ? null : LKPKEOCIFAI.DMBIJIJNKBF.GetDataById(nBKJEELCDOO.FAICCHNDOPN));
		if (oDNPKGAOBJL == null)
		{
			PPOBKCBPMHH.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		PPOBKCBPMHH.KJKHOEOBEPE(DDHPONJGIIJ == 0 && oDNPKGAOBJL.AONOBFFFPFK < DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		CBCPOAIPMLD.SetBool("Open", AAFFJDNKDDD);
		string text = nBKJEELCDOO.HJANMMINPGN;
		FDKDHFHCMEI.KJKHOEOBEPE(!string.IsNullOrEmpty(text));
		if (!string.IsNullOrEmpty(text))
		{
			FDKDHFHCMEI.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(text));
		}
		if (JBPNKNFBNEJ)
		{
			DDEJPFDLGCM.HKDFMBIALHO();
		}
		else
		{
			DDEJPFDLGCM.PKBKGFGNFBL(HJIDLMLOJGF.Season, EMNEDDHKECL);
		}
		int num = 0;
		int count = Singleton<MHJIIPMGNOD>.Instance.CMDEEDLMOKE.Count;
		foreach (JIBNNNKHFIB item in Singleton<MHJIIPMGNOD>.Instance.CMDEEDLMOKE)
		{
			if (item.BBIPLPPPFFN != null)
			{
				num++;
			}
		}
		string arg = ((num < count) ? $"<color=#FF5E41>{num}</color>" : num.ToString());
		EHFBCKKOBMN.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2019035), arg, count);
		KABOOJECGIG.text = HOMJKCMHFCE.OEFJKLGKDEC(2019034);
		CEJMCGJJEIE.KJKHOEOBEPE(!AAFFJDNKDDD && num < count);
	}

	[CompilerGenerated]
	private void CNFECJNGEKA(GameObject PJIBLJBPEAO)
	{
		LPGIGAPADOL(HMOECOMBMPA.ELCPKFHEGDH() + 1);
	}

	private void DOBELLMBOMG()
	{
		BIJEGFPKCGO.KJKHOEOBEPE(ONCHHGICJAE);
		JGFHKAIIBFH.KJKHOEOBEPE(!ONCHHGICJAE);
		if (!ONCHHGICJAE)
		{
			LODCKJGCBLB = new FAKLFNODMFK(JGFHKAIIBFH.GHHMGPGKEBD(), this);
		}
		else
		{
			BIGDFGEPDKK = new JNNOEKFIHEB(BIJEGFPKCGO.GHHMGPGKEBD(), this);
		}
		if (ONCHHGICJAE)
		{
			CCENOOGMDCL.KJKHOEOBEPE(JLDANEKNAAH: true);
			for (uint num = 0u; num < Singleton<MHJIIPMGNOD>.Instance.FPGCLNKFNBB.Count; num++)
			{
				ONGBNHEIIGH.Add(new IOKLOFLNFLC(CHGOMILKPLF.GHHMGPGKEBD()));
			}
		}
	}

	[CompilerGenerated]
	private void CIMAKHOHCAB()
	{
		CLIJNLNACLC(0u);
	}

	private void IPMCGHJLOLH()
	{
		if (AGEFAGLAHBB.gameObject.activeSelf)
		{
			int num = HMOECOMBMPA.ELCPKFHEGDH();
			int num2 = HMOECOMBMPA.AAELMJEPBID();
			for (int i = 0; i < DCHNOBHMJLI.Count; i++)
			{
				DCHNOBHMJLI.get_Item(i).NKKEJDKGIKJ(i == num);
			}
			KIIAFINBHCF.interactable = num > 0;
			EKMLBNGBHKM.interactable = num < num2 - 1;
		}
	}

	private static string GLINJICJJAE(OIJFLKHENML OEDJAIAEONJ)
	{
		if (OEDJAIAEONJ == null)
		{
			return "";
		}
		string text = ColorUtility.ToHtmlStringRGB(HOMJKCMHFCE.BNKHNBLJLLJ(OEDJAIAEONJ.LLHOLOLDGHL));
		return "<color=#" + text + ">" + OEDJAIAEONJ.LOFOELMBDBM.EFBNCCHMFCE + "</color>";
	}

	private uint GGLPNGDPKFO()
	{
		LKPKEOCIFAI.KBEKDFCICLP.ForcePreLoadAll();
		uint result = 0u;
		int num = int.MaxValue;
		foreach (GOHMINAOAOF item in LKPKEOCIFAI.KBEKDFCICLP.GetList())
		{
			if (item.CEEACGCKKCI != null && item.CEEACGCKKCI.Contains(318u) && item.CEEACGCKKCI.Count < num)
			{
				num = item.CEEACGCKKCI.Count;
				result = item.IHCHOJFOAAJ;
			}
		}
		return result;
	}

	private void GNCLOIGPEFC()
	{
		if (ODBDBHEEMJD.Count <= 0)
		{
			return;
		}
		foreach (FANCILIMKFE item in ODPNANEJGJE)
		{
			if (item.IIOABMACGMK.gameObject.activeSelf)
			{
				item.AGHHMENBCAK(IDJOLHPECMD: false);
			}
		}
		for (int i = 0; i < ODBDBHEEMJD.Count; i++)
		{
			FANCILIMKFE fANCILIMKFE = KBAMJKLOGAF();
			if (fANCILIMKFE == null)
			{
				fANCILIMKFE = new FANCILIMKFE(PIGFLILDAKP.GHHMGPGKEBD());
				ODPNANEJGJE.Add(fANCILIMKFE);
			}
			fANCILIMKFE.NDKIIECELIC(ODBDBHEEMJD.get_Item(i));
		}
		ODBDBHEEMJD.Clear();
	}

	private void CMLKDCLHHDE()
	{
		BIGDFGEPDKK?.IPPHGLHMOEI();
		LODCKJGCBLB?.IPPHGLHMOEI();
		if (ONCHHGICJAE)
		{
			CCENOOGMDCL.KJKHOEOBEPE(JLDANEKNAAH: true);
			for (int i = 0; i < Singleton<MHJIIPMGNOD>.Instance.FPGCLNKFNBB.Count; i++)
			{
				ONGBNHEIIGH.get_Item(i).PKBKGFGNFBL(i);
			}
		}
	}

	private void KEDGJNAMFCM()
	{
		int num = HMOECOMBMPA.AAELMJEPBID();
		PHDFMHIEGMD.KJKHOEOBEPE(!ONCHHGICJAE && num > 1);
		PJIMIONEGGE.KJKHOEOBEPE(ONCHHGICJAE && num > 1);
		if (num > 1)
		{
			while (DCHNOBHMJLI.Count < num)
			{
				int count = DCHNOBHMJLI.Count;
				LHAPCBNJHDJ lHAPCBNJHDJ = new LHAPCBNJHDJ(AANJBGGKKLO.GHHMGPGKEBD());
				lHAPCBNJHDJ.PKBKGFGNFBL(count, LPGIGAPADOL);
				DCHNOBHMJLI.Add(lHAPCBNJHDJ);
			}
			for (int i = 0; i < DCHNOBHMJLI.Count; i++)
			{
				DCHNOBHMJLI.get_Item(i).AGHHMENBCAK(i < num);
			}
			LGOFFFKGDDA = HMOECOMBMPA.ELCPKFHEGDH();
			IPMCGHJLOLH();
		}
	}

	private void EIFOALFKIIE(int PAPJDGEPNMB)
	{
		if (OMNKJEGBDFA.MCNIPAJHLGL == null)
		{
			IIDJHBLGNAF(PAPJDGEPNMB);
		}
	}

	private void CLIJNLNACLC(uint LMOJOLOLOCJ)
	{
		EMNEDDHKECL = LMOJOLOLOCJ;
		foreach (FOAFPJAKBOK item in JKLDNGDCEBM)
		{
			item.NKKEJDKGIKJ(LMOJOLOLOCJ);
		}
		BEBHLJEDKMH();
	}

	public BMPCFFFHKGM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	protected override void LKOLLIOIEBI()
	{
		if (AENCNGNBDID == HJIDLMLOJGF.AttachmentRepo)
		{
			PEBPKOBBJBE = DJJGJLEOABH;
			AENCNGNBDID = HJIDLMLOJGF.None;
			DJJGJLEOABH = -1;
			if (DDHPONJGIIJ != 1)
			{
				IIDJHBLGNAF(1);
			}
		}
		if (OMNKJEGBDFA.PHNMAOGFKKM != null && OMNKJEGBDFA.PHNMAOGFKKM.FEGHKMHMHPE.ACICCCDGLIF())
		{
			OMNKJEGBDFA.PHNMAOGFKKM = null;
		}
		if (OMNKJEGBDFA.HMHCELGBGIL != null && OMNKJEGBDFA.HMHCELGBGIL.FEGHKMHMHPE.ACICCCDGLIF())
		{
			OMNKJEGBDFA.HMHCELGBGIL = null;
		}
		if (Input.GetMouseButtonDown(0))
		{
			GEPKJIKNBOI = true;
		}
		if (Input.GetMouseButtonUp(0))
		{
			GEPKJIKNBOI = false;
			if (KCIMILPGFHK.gameObject.activeSelf || LGEAAGCKEPI.gameObject.activeSelf)
			{
				ANKHKMGHHOB.ONCMPCMKHKE();
			}
			if (KCIMILPGFHK.gameObject.activeSelf)
			{
				Singleton<MHJIIPMGNOD>.Instance.KDLLEBNGFLN((DDHPONJGIIJ == 1) ? IIMIJKPMDCF.PlayerAttachmentStorage : IIMIJKPMDCF.PlayerStorage);
			}
			if (LGEAAGCKEPI.gameObject.activeSelf)
			{
				Singleton<MHJIIPMGNOD>.Instance.KDLLEBNGFLN(IIMIJKPMDCF.SeasonRepository);
			}
		}
		OMNKJEGBDFA.CHELGOBCGEP();
		BIGDFGEPDKK?.LKOLLIOIEBI();
		LODCKJGCBLB?.LKOLLIOIEBI();
		foreach (KeyValuePair<HJIDLMLOJGF, AMLJHEGFDKH> item in PCAJBMPJPOH)
		{
			item.Value.LKOLLIOIEBI();
		}
		IIDCEBOFIKF.FONGNAIAEPN();
		KCIMILPGFHK.KJKHOEOBEPE(!ONCHHGICJAE && GEPKJIKNBOI && ODDKEKFADEO.content.GetComponent<RectTransform>().anchoredPosition.y < -40f);
		if (DDHPONJGIIJ == 0)
		{
			INHDMPMEKIL.FONGNAIAEPN();
			LGEAAGCKEPI.KJKHOEOBEPE((!ONCHHGICJAE & GEPKJIKNBOI) && BLAFBEHELEO.content.GetComponent<RectTransform>().anchoredPosition.y < -40f);
		}
		else
		{
			LGEAAGCKEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (LGOFFFKGDDA != HMOECOMBMPA.ELCPKFHEGDH())
		{
			LGOFFFKGDDA = HMOECOMBMPA.ELCPKFHEGDH();
			IPMCGHJLOLH();
		}
		if (ONCHHGICJAE)
		{
			NJEDNGHNLKB nJEDNGHNLKB = OMNKJEGBDFA.LAHPNPALPDP?.HECIANNKDEB();
			bool flag = nJEDNGHNLKB != null && OMNKJEGBDFA.MCNIPAJHLGL == null && ANKHKMGHHOB.LNEOFMABEAM == null && nJEDNGHNLKB.LPPNHNIELOA != 0;
			if (flag && OMNKJEGBDFA.LAHPNPALPDP is CKCFMAAMCKC { KMGKMBGJOCK: HJIDLMLOJGF.Repo })
			{
				flag = ANKHKMGHHOB.BDHCINAJDOI(ODDKEKFADEO.GetComponent<RectTransform>());
			}
			if (flag && OMNKJEGBDFA.LAHPNPALPDP is CKCFMAAMCKC { KMGKMBGJOCK: HJIDLMLOJGF.Season })
			{
				flag = ANKHKMGHHOB.BDHCINAJDOI(BLAFBEHELEO.GetComponent<RectTransform>());
			}
			LMDFGLFELON.AGHHMENBCAK(flag);
			if (flag)
			{
				LMDFGLFELON.PKBKGFGNFBL(nJEDNGHNLKB);
			}
			if (RectTransformUtility.ScreenPointToWorldPointInRectangle(EANLGNOHIBE.GetComponent<RectTransform>(), Input.mousePosition, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var worldPoint))
			{
				LMDFGLFELON.IIOABMACGMK.position = worldPoint;
				if (LMDFGLFELON.IIOABMACGMK.localPosition.x < 0f)
				{
					LMDFGLFELON.IIOABMACGMK.localPosition += new Vector3(210f, 0f, 0f);
				}
				else
				{
					LMDFGLFELON.IIOABMACGMK.localPosition += new Vector3(-160f, 0f, 0f);
				}
				if (LMDFGLFELON.IIOABMACGMK.localPosition.y < 0f)
				{
					LMDFGLFELON.IIOABMACGMK.localPosition += new Vector3(0f, 60f, 0f);
				}
				else
				{
					LMDFGLFELON.IIOABMACGMK.localPosition += new Vector3(0f, -40f, 0f);
				}
			}
		}
		if (LINOHNKIHBF.gameObject.activeSelf)
		{
			if (!ONCHHGICJAE)
			{
				HJIDLMLOJGF hJIDLMLOJGF = HJIDLMLOJGF.None;
				bool flag2 = false;
				AMLJHEGFDKH aMLJHEGFDKH = null;
				foreach (KeyValuePair<HJIDLMLOJGF, AMLJHEGFDKH> item2 in PCAJBMPJPOH)
				{
					AMLJHEGFDKH value = item2.Value;
					HJIDLMLOJGF hJIDLMLOJGF2 = value.MHKODMDMAPH;
					if (value.GCJMNMPOMBB() && hJIDLMLOJGF2 > hJIDLMLOJGF && hJIDLMLOJGF2 != OMNKJEGBDFA.MCNIPAJHLGL.KMGKMBGJOCK)
					{
						hJIDLMLOJGF = hJIDLMLOJGF2;
						aMLJHEGFDKH = value;
						flag2 = flag2 || value.BDHCINAJDOI();
					}
				}
				bool flag3 = flag2 && OMNKJEGBDFA.LAHPNPALPDP != null;
				OMNKJEGBDFA.PLIBONANGDE = (flag3 ? null : aMLJHEGFDKH);
				foreach (KeyValuePair<HJIDLMLOJGF, AMLJHEGFDKH> item3 in PCAJBMPJPOH)
				{
					item3.Value.BOKHEDJKKFB((!flag3) ? hJIDLMLOJGF : HJIDLMLOJGF.None);
				}
			}
			if (RectTransformUtility.ScreenPointToWorldPointInRectangle(EANLGNOHIBE.GetComponent<RectTransform>(), Input.mousePosition, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var worldPoint2))
			{
				LINOHNKIHBF.position = worldPoint2;
			}
		}
		else
		{
			LINOHNKIHBF.localPosition = new Vector3(-9999f, -9999f, 0f);
			OMNKJEGBDFA.PLIBONANGDE = null;
			foreach (KeyValuePair<HJIDLMLOJGF, AMLJHEGFDKH> item4 in PCAJBMPJPOH)
			{
				item4.Value.BOKHEDJKKFB(HJIDLMLOJGF.None);
			}
		}
		foreach (IOKLOFLNFLC item5 in ONGBNHEIIGH)
		{
			item5.LKOLLIOIEBI();
		}
		MKEEGDFKBLB();
		GNCLOIGPEFC();
	}

	private void PPNGIIACLLF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LoggerHelper.Info("拖拽消息");
		LINOHNKIHBF.KJKHOEOBEPE(OMNKJEGBDFA.MCNIPAJHLGL != null);
		if (!ONCHHGICJAE)
		{
			CMKMNMPAKDE.GetComponent<ScrollRect>().enabled = OMNKJEGBDFA.MCNIPAJHLGL == null;
			BLAFBEHELEO.enabled = OMNKJEGBDFA.MCNIPAJHLGL == null;
		}
		if (OMNKJEGBDFA.MCNIPAJHLGL != null)
		{
			OIJFLKHENML oIJFLKHENML = OMNKJEGBDFA.MCNIPAJHLGL.FEGHKMHMHPE.DGCLFFFHGPI();
			OMIDEAJLIKJ.sprite = APCFNMEIDEM.NKNPPPJIJLH(oIJFLKHENML.IHCHOJFOAAJ);
		}
	}

	private void EGEIFBBKPLP()
	{
		ANKHKMGHHOB.INOHKOKCDFB(MJNHLHOIFMD, ANKHKMGHHOB.JJPPFNCJNIA.Storage, EMJJKHPFHLE);
	}

	[CompilerGenerated]
	private void ANHPGDKEOGF()
	{
		EIFOALFKIIE(1);
	}

	private void MLKHMIDPGEH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BEBHLJEDKMH(JBPNKNFBNEJ: true);
		OIOFFJODHEC(JBPNKNFBNEJ: true);
		CMLKDCLHHDE();
		if (OMNKJEGBDFA.IKMKPKJLMMA)
		{
			PFOEHPGCBIO();
		}
		JNGOKOKKDJP();
	}

	private void CGFACABLENL()
	{
		if (ONCHHGICJAE)
		{
			MHEILDAKNGF = new JLAOALIBKFD(LGPNECMCPOC.GPJCOMGOKNB().transform);
			MHEILDAKNGF.MHCBHMHCEJC("E");
			DBHCAGDMCNI = new JLAOALIBKFD(ILCMGPGPMPH.GPJCOMGOKNB().transform);
			DBHCAGDMCNI.MHCBHMHCEJC("Q");
		}
	}

	[CompilerGenerated]
	private bool KFAPPIOPLOB(FOAFPJAKBOK IEILGMKCPBD)
	{
		return IEILGMKCPBD.IMOJDBGBFMP == EMNEDDHKECL;
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(43001u, MLKHMIDPGEH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(43003u, MLKHMIDPGEH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(43002u, PPNGIIACLLF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(43004u, PDALDDPMGBN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(43012u, KBLAFMOPOGA);
		LHKMJLKNAGP();
		MFIMCODOLFO = false;
		ANKHKMGHHOB.ONCMPCMKHKE();
		OMNKJEGBDFA.PHNMAOGFKKM = null;
		OMNKJEGBDFA.HMHCELGBGIL = null;
	}
}
