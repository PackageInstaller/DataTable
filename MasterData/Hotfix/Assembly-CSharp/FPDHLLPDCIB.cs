using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FPDHLLPDCIB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class HNDAONHBICF
	{
		public uint MJBLFKOOPJB;

		public bool MDBPGKKLLEG;

		public HNDAONHBICF(uint PKKBGPMCCOA, bool EDBGJOMPJKN = false)
		{
			MJBLFKOOPJB = PKKBGPMCCOA;
			MDBPGKKLLEG = EDBGJOMPJKN;
		}
	}

	private HNDAONHBICF EJFHMMNEHPP;

	private uint PKKBGPMCCOA;

	private uint KANBFHACCCK;

	private PGHHLLCJJJH DBFNPPNBMAB;

	private List<uint> AEIHGCBBNFL = new List<uint>();

	private int HJMJGOEMFKD;

	private OJDEJMLFBJN HOHEDLMABCJ;

	private bool KNFHBMKMKGJ;

	private string LAHNGIBLOEF = "";

	private AJKNCHEJGEA PIGOEBAJFGD;

	private CFOGLNCPGHF GNBGNKJJAKF;

	public int JLBKHLLEEBD = -1;

	private Dictionary<uint, ulong> DNPFGDDMAEJ = new Dictionary<uint, ulong>();

	private int FCGIGPNKEEJ = -1;

	private LuaBindingNew EBPOFLJGDIC;

	private Text FJMEFBAEIMG;

	private Button GDAFPBPJKPG;

	private GFButton NDHJMEADGPD;

	private GFButton NMLPJKFKOEG;

	private GFButton GGMOOAPGDEF;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button JAILEGEKDNG;

	private Button CDEPHLPOLII;

	private ScrollListChild JFALBBIFJFL;

	private ScrollListChild ECAPHDJCGPI;

	private RectTransform BJKBHEIMILC;

	private RectTransform IJNIAOKIPBM;

	private Text ALECGJNLLNK;

	private Text HFCPOHEIDBI;

	private Text LMBHCBGDEGI;

	private RectTransform FDBBDKJBPDD;

	private Text JNMHJFNCEKP;

	private RectTransform JHMAABNFFJK;

	private void CIBJEGBFBLC()
	{
		INFPEFNEJMB jCOMFDOMCBJ = Singleton<ELCLECKEIGP>.Instance.JCOMFDOMCBJ;
		if (jCOMFDOMCBJ != null)
		{
			LAHNGIBLOEF = NJLJGIPKOMP.DPNHHMCGAOC(jCOMFDOMCBJ.OILMIAFPGAC);
			LMBHCBGDEGI.text = string.Format(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(802031L).NHIJNFCHPLL.EFBNCCHMFCE, LAHNGIBLOEF);
		}
		else if (DBFNPPNBMAB != null)
		{
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(DBFNPPNBMAB.OBEPKIONOOC);
			LAHNGIBLOEF = NJLJGIPKOMP.DPNHHMCGAOC(dataById.DPNEGCDHJHI);
			LMBHCBGDEGI.text = string.Format(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(802031L).NHIJNFCHPLL.EFBNCCHMFCE, LAHNGIBLOEF);
		}
		else
		{
			LMBHCBGDEGI.text = "";
		}
		MHCKECCEIAH.DCCGIKDBLPO(GGMOOAPGDEF).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (KNFHBMKMKGJ)
			{
				CFEJKMMBNJO();
			}
			else
			{
				GFPJPCOMKPA.ACOPMFPINLN lCHDHKPOFMB = new GFPJPCOMKPA.ACOPMFPINLN(PKKBGPMCCOA, EJFHMMNEHPP.MDBPGKKLLEG);
				KOOODOBOGBA.OFPKOLFGBEM ePCAPMFKLCA = KOOODOBOGBA.OFPKOLFGBEM.Default;
				if (EJFHMMNEHPP != null && EJFHMMNEHPP.MDBPGKKLLEG)
				{
					ePCAPMFKLCA = KOOODOBOGBA.OFPKOLFGBEM.BattleUI;
				}
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPartySelRewardDialog, lCHDHKPOFMB, 0u, ePCAPMFKLCA);
			}
		};
	}

	private void PLHDDJFKPGC()
	{
		if (DBFNPPNBMAB != null && HJMJGOEMFKD < AEIHGCBBNFL.Count)
		{
			KANBFHACCCK = AEIHGCBBNFL.get_Item(HJMJGOEMFKD);
		}
		LKPKEOCIFAI.OMFGPANNOFJ.ForcePreLoadAll();
		HOHEDLMABCJ = LKPKEOCIFAI.OMFGPANNOFJ.GetDataById(KANBFHACCCK);
		GNBGNKJJAKF = Singleton<NFEBLKDCHJI>.Instance.EHCCFMPBLHH(PKKBGPMCCOA, KANBFHACCCK);
		JLBKHLLEEBD = -1;
		if (GNBGNKJJAKF.BNGMEMKFBKJ != -1 && HOHEDLMABCJ.HDDDFMNPHDD.Contains((uint)GNBGNKJJAKF.BNGMEMKFBKJ))
		{
			JLBKHLLEEBD = HOHEDLMABCJ.HDDDFMNPHDD.IndexOf((uint)GNBGNKJJAKF.BNGMEMKFBKJ);
		}
		DNPFGDDMAEJ = GNBGNKJJAKF.PNMKGBPCOEM;
		FCGIGPNKEEJ = GNBGNKJJAKF.AJNJNPDAJOE;
	}

	[CompilerGenerated]
	private void IHPHNEOIPDD(GameObject PJIBLJBPEAO)
	{
		PEAINFKGKIK(CGEKJDDLHOL: false);
	}

	[CompilerGenerated]
	private void IAPNPBEJPEM(GameObject PJIBLJBPEAO)
	{
		PEAINFKGKIK(CGEKJDDLHOL: true);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		MKFMPMFFOLA.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void LLDCBMDGKEF()
	{
		PIGOEBAJFGD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			INFPEFNEJMB jCOMFDOMCBJ = Singleton<ELCLECKEIGP>.Instance.JCOMFDOMCBJ;
			if (jCOMFDOMCBJ == null && DBFNPPNBMAB == null)
			{
				if (PIGOEBAJFGD != null)
				{
					PIGOEBAJFGD?.OFCHJEBIIKP();
				}
				PIGOEBAJFGD = null;
				LMBHCBGDEGI.text = "";
				KNFHBMKMKGJ = true;
			}
			else
			{
				string text = "";
				if (jCOMFDOMCBJ != null)
				{
					text = NJLJGIPKOMP.DPNHHMCGAOC(jCOMFDOMCBJ.OILMIAFPGAC);
				}
				else if (DBFNPPNBMAB != null)
				{
					text = NJLJGIPKOMP.DPNHHMCGAOC(LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(DBFNPPNBMAB.OBEPKIONOOC).DPNEGCDHJHI);
				}
				if (!(LAHNGIBLOEF == text))
				{
					LAHNGIBLOEF = text;
					if (text == string.Empty)
					{
						if (PIGOEBAJFGD != null)
						{
							PIGOEBAJFGD?.OFCHJEBIIKP();
						}
						PIGOEBAJFGD = null;
						LMBHCBGDEGI.text = string.Format(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(802031L).NHIJNFCHPLL.EFBNCCHMFCE, string.Format(0 + HOMJKCMHFCE.OEFJKLGKDEC(50)));
						KNFHBMKMKGJ = true;
					}
					else
					{
						LMBHCBGDEGI.text = string.Format(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(802031L).NHIJNFCHPLL.EFBNCCHMFCE, LAHNGIBLOEF);
					}
				}
			}
		}, null, -1);
	}

	private void DFLMMCBALJK()
	{
		if (HOHEDLMABCJ != null)
		{
			if (HOHEDLMABCJ.HDDDFMNPHDD.Count == 2)
			{
				HFNAIMNLGPO(JFALBBIFJFL, 2u);
			}
			else if (HOHEDLMABCJ.HDDDFMNPHDD.Count == 3)
			{
				HFNAIMNLGPO(ECAPHDJCGPI, 3u);
			}
		}
	}

	private void HFNAIMNLGPO(ScrollListChild IIIGFPNFLEF, uint CCFNJIAIHMB)
	{
		Transform transform = IIIGFPNFLEF.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num = 0;
		List<GLNFAJLEPKB> list = new List<GLNFAJLEPKB>();
		for (int j = 0; j < CCFNJIAIHMB; j++)
		{
			Transform transform2 = null;
			transform2 = ((transform.childCount <= j) ? IIIGFPNFLEF.GHHMGPGKEBD() : transform.GetChild(j));
			GLNFAJLEPKB gLNFAJLEPKB = new GLNFAJLEPKB(transform2);
			ulong aIJFCOCOIDE = 0uL;
			if (DNPFGDDMAEJ.ContainsKey(HOHEDLMABCJ.HDDDFMNPHDD[j]))
			{
				aIJFCOCOIDE = DNPFGDDMAEJ.get_Item(HOHEDLMABCJ.HDDDFMNPHDD[j]);
				if (FCGIGPNKEEJ == HOHEDLMABCJ.HDDDFMNPHDD[j])
				{
					num = j;
				}
			}
			GLNFAJLEPKB.MAMBCHEPAPO bLBAOLKJKLI = null;
			switch (j)
			{
			case 0:
				bLBAOLKJKLI = new GLNFAJLEPKB.MAMBCHEPAPO(DBFNPPNBMAB, JLBKHLLEEBD, j, JPKBLHJDOAI.MEKONCAOKFG(HOHEDLMABCJ.NLJEEHNANGG), HOHEDLMABCJ.ECNLFDHHFPE, aIJFCOCOIDE);
				break;
			case 1:
				bLBAOLKJKLI = new GLNFAJLEPKB.MAMBCHEPAPO(DBFNPPNBMAB, JLBKHLLEEBD, j, JPKBLHJDOAI.MEKONCAOKFG(HOHEDLMABCJ.COCNGDAPMIE), HOHEDLMABCJ.LKPALHIIGDK, aIJFCOCOIDE);
				break;
			case 2:
				bLBAOLKJKLI = new GLNFAJLEPKB.MAMBCHEPAPO(DBFNPPNBMAB, JLBKHLLEEBD, j, JPKBLHJDOAI.MEKONCAOKFG(HOHEDLMABCJ.MPBFONEHHAM), HOHEDLMABCJ.HKHMAIDDLFL, aIJFCOCOIDE);
				break;
			}
			gLNFAJLEPKB.PKBKGFGNFBL(bLBAOLKJKLI);
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			list.Add(gLNFAJLEPKB);
		}
		for (int k = 0; k < list.Count; k++)
		{
			if (k == num)
			{
				list.get_Item(k).DMHEMJAENAE(KGHPEMADGFE: true);
			}
			else
			{
				list.get_Item(k).DMHEMJAENAE(KGHPEMADGFE: false);
			}
		}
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FJMEFBAEIMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Question");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		NDHJMEADGPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Left");
		NMLPJKFKOEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Right");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reward");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		JAILEGEKDNG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RedPointLeft");
		CDEPHLPOLII = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RedPointRight");
		JFALBBIFJFL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTwoList");
		ECAPHDJCGPI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpThreeList");
		BJKBHEIMILC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTwoList");
		IJNIAOKIPBM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpThreeList");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		HFCPOHEIDBI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_QuestionTips");
		LMBHCBGDEGI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardText");
		FDBBDKJBPDD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextSel");
		JNMHJFNCEKP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextSel");
		JHMAABNFFJK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Text");
	}

	private void CFEJKMMBNJO()
	{
		if (KNFHBMKMKGJ)
		{
			KOOODOBOGBA.OFPKOLFGBEM nCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default;
			if (EJFHMMNEHPP != null && EJFHMMNEHPP.MDBPGKKLLEG)
			{
				nCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.BattleUI;
			}
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(810073), HOMJKCMHFCE.OEFJKLGKDEC(802042), null, (object BPNAMLNEDMJ) =>
			{
				_ = 7uL;
				/*Error near IL_0002: Invalid field token*/;
			}, ONFDAMPJGNA: true, nCIOMIIICEK);
		}
	}

	private void OEKLNOHJAIE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NDHJMEADGPD).onClick = (GameObject PJIBLJBPEAO) =>
		{
			PEAINFKGKIK(CGEKJDDLHOL: false);
		};
		GPMDKAFPLBH();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (EJFHMMNEHPP != null)
		{
			PKKBGPMCCOA = EJFHMMNEHPP.MJBLFKOOPJB;
			DBFNPPNBMAB = LKPKEOCIFAI.EBBBJOHEIII.GetDataById(PKKBGPMCCOA);
			List<uint> list = new List<uint>();
			foreach (KeyValuePair<uint, CFOGLNCPGHF> item in Singleton<NFEBLKDCHJI>.Instance.OAEIBMFIPKK(PKKBGPMCCOA))
			{
				list.Add(item.Value.DMHCKOJOPNN);
			}
			uint num = 0u;
			foreach (uint item2 in DBFNPPNBMAB.MHPJKALLJHA)
			{
				if (num == 0)
				{
					num = item2;
				}
				if (list.Contains(item2))
				{
					AEIHGCBBNFL.Add(item2);
				}
				if (!AEIHGCBBNFL.Contains(item2) && Singleton<NFEBLKDCHJI>.Instance.OMPKAGDNAEG(item2))
				{
					AEIHGCBBNFL.Add(item2);
				}
			}
			if (AEIHGCBBNFL.Count == 0)
			{
				AEIHGCBBNFL.Add(num);
			}
		}
		PLHDDJFKPGC();
		LNMNPDDOKOJ();
		CIBHKKGJLFC();
		DFLMMCBALJK();
		OEKLNOHJAIE();
		IEEIBIBHDPM();
		CIBJEGBFBLC();
		LLDCBMDGKEF();
	}

	private void PNFEFKJCNBC()
	{
		NMLPJKFKOEG.KJKHOEOBEPE(HJMJGOEMFKD < AEIHGCBBNFL.Count - 1);
	}

	private void LNMNPDDOKOJ()
	{
		if (HOHEDLMABCJ != null)
		{
			FJMEFBAEIMG.text = JPKBLHJDOAI.MEKONCAOKFG(HOHEDLMABCJ.HACGLEBJOAL);
			ALECGJNLLNK.text = (HJMJGOEMFKD + 1).ToString("D2");
			if (JLBKHLLEEBD == -1)
			{
				JHMAABNFFJK.KJKHOEOBEPE(JLDANEKNAAH: true);
				FDBBDKJBPDD.KJKHOEOBEPE(JLDANEKNAAH: false);
				HFCPOHEIDBI.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(802030L).EIMFKKINHMG.EFBNCCHMFCE;
			}
			else
			{
				JHMAABNFFJK.KJKHOEOBEPE(JLDANEKNAAH: false);
				FDBBDKJBPDD.KJKHOEOBEPE(JLDANEKNAAH: true);
				JNMHJFNCEKP.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(802029L).EIMFKKINHMG.EFBNCCHMFCE;
			}
		}
	}

	[CompilerGenerated]
	private void BPKGDMGJEED(object BPHHALPPCME)
	{
		INFPEFNEJMB jCOMFDOMCBJ = Singleton<ELCLECKEIGP>.Instance.JCOMFDOMCBJ;
		if (jCOMFDOMCBJ == null && DBFNPPNBMAB == null)
		{
			if (PIGOEBAJFGD != null)
			{
				PIGOEBAJFGD?.OFCHJEBIIKP();
			}
			PIGOEBAJFGD = null;
			LMBHCBGDEGI.text = "";
			KNFHBMKMKGJ = true;
			return;
		}
		string text = "";
		if (jCOMFDOMCBJ != null)
		{
			text = NJLJGIPKOMP.DPNHHMCGAOC(jCOMFDOMCBJ.OILMIAFPGAC);
		}
		else if (DBFNPPNBMAB != null)
		{
			text = NJLJGIPKOMP.DPNHHMCGAOC(LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(DBFNPPNBMAB.OBEPKIONOOC).DPNEGCDHJHI);
		}
		if (LAHNGIBLOEF == text)
		{
			return;
		}
		LAHNGIBLOEF = text;
		if (text == string.Empty)
		{
			if (PIGOEBAJFGD != null)
			{
				PIGOEBAJFGD?.OFCHJEBIIKP();
			}
			PIGOEBAJFGD = null;
			LMBHCBGDEGI.text = string.Format(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(802031L).NHIJNFCHPLL.EFBNCCHMFCE, string.Format(0 + HOMJKCMHFCE.OEFJKLGKDEC(50)));
			KNFHBMKMKGJ = true;
		}
		else
		{
			LMBHCBGDEGI.text = string.Format(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(802031L).NHIJNFCHPLL.EFBNCCHMFCE, LAHNGIBLOEF);
		}
	}

	private void PEAINFKGKIK(bool CGEKJDDLHOL)
	{
		if (KNFHBMKMKGJ)
		{
			CFEJKMMBNJO();
		}
		else if ((HJMJGOEMFKD != 0 || CGEKJDDLHOL) && !((HJMJGOEMFKD == AEIHGCBBNFL.Count - 1) & CGEKJDDLHOL))
		{
			HJMJGOEMFKD += (CGEKJDDLHOL ? 1 : (-1));
			PLHDDJFKPGC();
			LNMNPDDOKOJ();
			CIBHKKGJLFC();
			DFLMMCBALJK();
			GPMDKAFPLBH();
			PNFEFKJCNBC();
		}
	}

	private void IEEIBIBHDPM()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NMLPJKFKOEG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			PEAINFKGKIK(CGEKJDDLHOL: true);
		};
		PNFEFKJCNBC();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (PIGOEBAJFGD != null)
		{
			PIGOEBAJFGD?.OFCHJEBIIKP();
		}
		PIGOEBAJFGD = null;
		KNFHBMKMKGJ = false;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void JBIGHLGEAPP(GameObject PJIBLJBPEAO)
	{
		if (KNFHBMKMKGJ)
		{
			CFEJKMMBNJO();
			return;
		}
		GFPJPCOMKPA.ACOPMFPINLN lCHDHKPOFMB = new GFPJPCOMKPA.ACOPMFPINLN(PKKBGPMCCOA, EJFHMMNEHPP.MDBPGKKLLEG);
		KOOODOBOGBA.OFPKOLFGBEM ePCAPMFKLCA = KOOODOBOGBA.OFPKOLFGBEM.Default;
		if (EJFHMMNEHPP != null && EJFHMMNEHPP.MDBPGKKLLEG)
		{
			ePCAPMFKLCA = KOOODOBOGBA.OFPKOLFGBEM.BattleUI;
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPartySelRewardDialog, lCHDHKPOFMB, 0u, ePCAPMFKLCA);
	}

	private void CIBHKKGJLFC()
	{
		if (HOHEDLMABCJ != null)
		{
			if (HOHEDLMABCJ.HDDDFMNPHDD.Count == 3)
			{
				BJKBHEIMILC.KJKHOEOBEPE(JLDANEKNAAH: false);
				IJNIAOKIPBM.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				BJKBHEIMILC.KJKHOEOBEPE(JLDANEKNAAH: true);
				IJNIAOKIPBM.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (KNFHBMKMKGJ)
		{
			CFEJKMMBNJO();
		}
		else
		{
			OBBAHOMKLNP();
		}
	}

	[CompilerGenerated]
	private void LLIJLJONIHO(object BPNAMLNEDMJ)
	{
		_ = 7uL;
		/*Error near IL_0002: Invalid field token*/;
	}

	public FPDHLLPDCIB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			EJFHMMNEHPP = BLBAOLKJKLI.CEGOMBCLFEM as HNDAONHBICF;
		}
	}

	private void GPMDKAFPLBH()
	{
		NDHJMEADGPD.KJKHOEOBEPE(HJMJGOEMFKD > 0);
	}
}
