using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KHGMBJADFOE : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	public sealed class KDMLDNILJPO
	{
		[CompilerGenerated]
		private int FDAGANGHDHD__BackingField;

		[CompilerGenerated]
		private List<NCFCOIONJIO> PFEHOCMLMHN__BackingField;

		public Action EPBNMMAHFHB;

		public Action<bool, List<int>> DMMDHLCMGFG;

		public Action<bool, List<int>, int> CFECKEBJJDC;

		public bool MFCDDHHAEFD;

		public int BLJIOGBOKNK
		{
			[CompilerGenerated]
			get
			{
				return FDAGANGHDHD__BackingField;
			}
			[CompilerGenerated]
			set
			{
				FDAGANGHDHD__BackingField = value;
			}
		}

		public List<NCFCOIONJIO> AIHNOHMJAKL
		{
			[CompilerGenerated]
			get
			{
				return PFEHOCMLMHN__BackingField;
			}
			[CompilerGenerated]
			set
			{
				PFEHOCMLMHN__BackingField = value;
			}
		}

		private KDMLDNILJPO()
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

		public static KDMLDNILJPO GEDKHLAGLBO(int NNCCABNHDEN, List<NCFCOIONJIO> DGENDJHBAOM)
		{
			return new KDMLDNILJPO
			{
				AIHNOHMJAKL = DGENDJHBAOM,
				BLJIOGBOKNK = NNCCABNHDEN,
				EPBNMMAHFHB = null,
				CFECKEBJJDC = (bool isChange, List<int> guns, int supportIndex) =>
				{
					if (isChange)
					{
						PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(82012));
						Singleton<MessageSystemEx>.Instance.SendMessage(101169u, guns, supportIndex);
					}
				},
				MFCDDHHAEFD = true
			};
		}

		public static KDMLDNILJPO CJBGJGGBFHM(int NNCCABNHDEN, List<NCFCOIONJIO> DGENDJHBAOM, Action<bool, List<int>, int> DMMDHLCMGFG)
		{
			return new KDMLDNILJPO
			{
				AIHNOHMJAKL = DGENDJHBAOM,
				BLJIOGBOKNK = NNCCABNHDEN,
				EPBNMMAHFHB = null,
				CFECKEBJJDC = DMMDHLCMGFG
			};
		}

		public static KDMLDNILJPO ONHEIDJKOBF(int NNCCABNHDEN, List<NCFCOIONJIO> DGENDJHBAOM, Action<bool, List<int>> DMMDHLCMGFG)
		{
			return new KDMLDNILJPO
			{
				AIHNOHMJAKL = DGENDJHBAOM,
				BLJIOGBOKNK = NNCCABNHDEN,
				EPBNMMAHFHB = null,
				DMMDHLCMGFG = DMMDHLCMGFG
			};
		}
	}

	public class NBAMADGPGFK
	{
		public int OMPKIALFHKL;

		public bool JOEHCBDOCIB;

		public NBAMADGPGFK()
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

	public enum HCAJJLCEHKN
	{
		none,
		choose,
		change
	}

	private List<EAAGCAELMAD> DDHGDDPBEAC = new List<EAAGCAELMAD>();

	private List<NCFCOIONJIO> DGENDJHBAOM;

	private Transform KCIIGJHBDDH;

	private Transform OCFABNOLEAG;

	private Transform JGJNBODLOPJ;

	private Transform JEBKBJIINBA;

	private Transform DEMIDKLDEJO;

	private Transform FOGOCKPLCDL;

	private Transform DIFPEKBPJMA;

	private Transform IBFFEPHKNBC;

	private Transform HNJLNIFCIND;

	private Transform LKAALGCBMIN;

	private Transform GFMHNPOEAGE;

	private Transform ODGJBOMODHA;

	public new HCAJJLCEHKN BFNMHCFDELN;

	public NBAMADGPGFK BPPBKMMECAM;

	private Button COMBGIBNKBE;

	private Button LIGEHFNLKNJ;

	private Button JKGGJCIMDII;

	public List<NBAMADGPGFK> BIFKEEBFHJH = new List<NBAMADGPGFK>();

	public List<NBAMADGPGFK> ILPKHKPMOOC = new List<NBAMADGPGFK>();

	private GFButton CGJKEFNAAEH;

	private Text OMGIJHDNBGN;

	private int ANCAKOPJDHG;

	private Action EPBNMMAHFHB;

	private Action<bool, List<int>> DMMDHLCMGFG;

	private Action<bool, List<int>, int> CFECKEBJJDC;

	public bool MFCDDHHAEFD;

	private HIDInputBindPage MGPKEEIADCF;

	public RectTransform EILNJNIFNFC;

	public RectTransform OJIONKNLLFK;

	public RectTransform OIKINHCANAE;

	public GFPSNavigableGrid BEMAJENILMI;

	protected override void INBCAKGPCNG()
	{
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		COMBGIBNKBE.onClick.RemoveListener(JPOPGGKOJNF);
		LIGEHFNLKNJ.onClick.RemoveListener(JPOPGGKOJNF);
		CGJKEFNAAEH.onClick.RemoveListener(JPOPGGKOJNF);
		JKGGJCIMDII.onClick.RemoveListener(GAKNKCNCDBA);
		foreach (EAAGCAELMAD item in DDHGDDPBEAC)
		{
			item.KCICKABIJBJ();
		}
		BIFKEEBFHJH.Clear();
		BPPBKMMECAM = null;
		ILPKHKPMOOC.Clear();
	}

	public KHGMBJADFOE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void MHEEICBDOEE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ ^ /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void NACEDOMCGAA(NBAMADGPGFK IHCHOJFOAAJ)
	{
		if (BFNMHCFDELN == HCAJJLCEHKN.none)
		{
			BPPBKMMECAM = IHCHOJFOAAJ;
			BFNMHCFDELN = HCAJJLCEHKN.choose;
			MGPKEEIADCF?.IJHDOHIDJAF();
		}
		else if (BFNMHCFDELN == HCAJJLCEHKN.choose)
		{
			MGPKEEIADCF?.LOBPLAJMABN();
			if (BPPBKMMECAM != null && IHCHOJFOAAJ != null && (BPPBKMMECAM.OMPKIALFHKL != IHCHOJFOAAJ.OMPKIALFHKL || (BPPBKMMECAM.OMPKIALFHKL == IHCHOJFOAAJ.OMPKIALFHKL && BPPBKMMECAM.JOEHCBDOCIB != IHCHOJFOAAJ.JOEHCBDOCIB)))
			{
				BFNMHCFDELN = HCAJJLCEHKN.none;
				int num = AMBMAOOHJKJ(BIFKEEBFHJH, IHCHOJFOAAJ);
				int num2 = AMBMAOOHJKJ(BIFKEEBFHJH, BPPBKMMECAM);
				DDHGDDPBEAC.get_Item(num2).OHLLHOPBMBI(DGENDJHBAOM.get_Item(num));
				DDHGDDPBEAC.get_Item(num).OHLLHOPBMBI(DGENDJHBAOM.get_Item(num2));
				List<NBAMADGPGFK> bIFKEEBFHJH = BIFKEEBFHJH;
				int index = num;
				List<NBAMADGPGFK> bIFKEEBFHJH2 = BIFKEEBFHJH;
				int index2 = num2;
				NBAMADGPGFK nBAMADGPGFK = BIFKEEBFHJH.get_Item(num2);
				NBAMADGPGFK nBAMADGPGFK2 = BIFKEEBFHJH.get_Item(num);
				NBAMADGPGFK nBAMADGPGFK3;
				bIFKEEBFHJH.set_Item(index, nBAMADGPGFK3 = nBAMADGPGFK);
				bIFKEEBFHJH2.set_Item(index2, nBAMADGPGFK3 = nBAMADGPGFK2);
				List<NCFCOIONJIO> dGENDJHBAOM = DGENDJHBAOM;
				index2 = num;
				List<NCFCOIONJIO> dGENDJHBAOM2 = DGENDJHBAOM;
				index = num2;
				NCFCOIONJIO nCFCOIONJIO = DGENDJHBAOM.get_Item(num2);
				NCFCOIONJIO nCFCOIONJIO2 = DGENDJHBAOM.get_Item(num);
				NCFCOIONJIO nCFCOIONJIO3;
				dGENDJHBAOM.set_Item(index2, nCFCOIONJIO3 = nCFCOIONJIO);
				dGENDJHBAOM2.set_Item(index, nCFCOIONJIO3 = nCFCOIONJIO2);
				BPPBKMMECAM = IHCHOJFOAAJ;
			}
			else
			{
				BFNMHCFDELN = HCAJJLCEHKN.none;
				BPPBKMMECAM = null;
			}
		}
		foreach (EAAGCAELMAD item in DDHGDDPBEAC)
		{
			item.OHLLHOPBMBI();
		}
	}

	private int AMBMAOOHJKJ(List<NBAMADGPGFK> CJNGNFKPNBF, NBAMADGPGFK IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ == null)
		{
			return -1;
		}
		for (int i = 0; i < CJNGNFKPNBF.Count; i++)
		{
			if (CJNGNFKPNBF.get_Item(i).OMPKIALFHKL == IHCHOJFOAAJ.OMPKIALFHKL && CJNGNFKPNBF.get_Item(i).JOEHCBDOCIB == IHCHOJFOAAJ.JOEHCBDOCIB)
			{
				return i;
			}
		}
		return -1;
	}

	private void GAKNKCNCDBA()
	{
		bool arg = false;
		for (int i = 0; i < BIFKEEBFHJH.Count; i++)
		{
			if (BIFKEEBFHJH.get_Item(i).OMPKIALFHKL != ILPKHKPMOOC.get_Item(i).OMPKIALFHKL)
			{
				arg = true;
				break;
			}
			if (BIFKEEBFHJH.get_Item(i).JOEHCBDOCIB != ILPKHKPMOOC.get_Item(i).JOEHCBDOCIB)
			{
				arg = true;
				break;
			}
		}
		List<int> list = new List<int>();
		int arg2 = 0;
		for (int j = 0; j < BIFKEEBFHJH.Count; j++)
		{
			if (!BIFKEEBFHJH.get_Item(j).JOEHCBDOCIB)
			{
				list.Add(BIFKEEBFHJH.get_Item(j).OMPKIALFHKL);
			}
			else
			{
				arg2 = j;
			}
		}
		DMMDHLCMGFG?.Invoke(arg, list);
		CFECKEBJJDC?.Invoke(arg, list, arg2);
		int nHKPCEKHMKG = LLODOHKONNJ.NHKPCEKHMKG;
		KOOODOBOGBA.OFPKOLFGBEM ePCAPMFKLCA = HFAKLOGEFPC;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(nHKPCEKHMKG, OJMOIPJBCCA: true, CIMKLHIOGBO: true, ePCAPMFKLCA);
	}

	public void GDODPDOILKC()
	{
		MGPKEEIADCF?.LOBPLAJMABN();
		BFNMHCFDELN = HCAJJLCEHKN.none;
		BPPBKMMECAM = null;
		foreach (EAAGCAELMAD item in DDHGDDPBEAC)
		{
			item.OHLLHOPBMBI();
		}
	}

	private void JPOPGGKOJNF()
	{
		EPBNMMAHFHB?.Invoke();
		int nHKPCEKHMKG = LLODOHKONNJ.NHKPCEKHMKG;
		KOOODOBOGBA.OFPKOLFGBEM ePCAPMFKLCA = HFAKLOGEFPC;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(nHKPCEKHMKG, OJMOIPJBCCA: true, CIMKLHIOGBO: true, ePCAPMFKLCA);
	}

	protected override void FAGHHFMMNLH()
	{
		base.INBCAKGPCNG();
		KDMLDNILJPO kDMLDNILJPO = MDOEPDEILIN as KDMLDNILJPO;
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		MGPKEEIADCF = KMJIHGABOMM.GetComponent<HIDInputBindPage>();
		KCIIGJHBDDH = component.GMBACJEEACH<Transform>("mGrpChr1");
		OCFABNOLEAG = component.GMBACJEEACH<Transform>("mGrpChr2");
		JGJNBODLOPJ = component.GMBACJEEACH<Transform>("mGrpChr3");
		JEBKBJIINBA = component.GMBACJEEACH<Transform>("mGrpChr4");
		DEMIDKLDEJO = component.GMBACJEEACH<Transform>("mGrpChr5");
		FOGOCKPLCDL = component.GMBACJEEACH<Transform>("mGrpChr6");
		DIFPEKBPJMA = component.GMBACJEEACH<Transform>("mGrpAI1");
		IBFFEPHKNBC = component.GMBACJEEACH<Transform>("mGrpAI2");
		HNJLNIFCIND = component.GMBACJEEACH<Transform>("mGrpAI3");
		LKAALGCBMIN = component.GMBACJEEACH<Transform>("mGrpAI4");
		GFMHNPOEAGE = component.GMBACJEEACH<Transform>("mGrpAI5");
		ODGJBOMODHA = component.GMBACJEEACH<Transform>("mGrpAI6");
		COMBGIBNKBE = component.GMBACJEEACH<Button>("Btn_Close");
		LIGEHFNLKNJ = component.GMBACJEEACH<Button>("Btn_Cancel");
		JKGGJCIMDII = component.GMBACJEEACH<Button>("Btn_Confirm");
		OMGIJHDNBGN = component.GMBACJEEACH<Text>("mLineText");
		CGJKEFNAAEH = component.GMBACJEEACH<GFButton>("m_GrpClose");
		EILNJNIFNFC = component.GMBACJEEACH<RectTransform>("PS_Sort");
		OJIONKNLLFK = component.GMBACJEEACH<RectTransform>("PS_Replace");
		OIKINHCANAE = component.GMBACJEEACH<RectTransform>("PS_Back");
		BEMAJENILMI = KMJIHGABOMM.GetComponentInChildren<GFPSNavigableGrid>(includeInactive: true);
		COMBGIBNKBE.onClick.AddListener(JPOPGGKOJNF);
		LIGEHFNLKNJ.onClick.AddListener(JPOPGGKOJNF);
		CGJKEFNAAEH.onClick.AddListener(JPOPGGKOJNF);
		JKGGJCIMDII.onClick.AddListener(GAKNKCNCDBA);
		MFCDDHHAEFD = kDMLDNILJPO.MFCDDHHAEFD;
		GameObject gameObject = UnityEngine.Object.Instantiate(KCIIGJHBDDH.GetComponent<ScrollListChild>().childItem.gameObject, KCIIGJHBDDH);
		GameObject gameObject2 = UnityEngine.Object.Instantiate(OCFABNOLEAG.GetComponent<ScrollListChild>().childItem.gameObject, OCFABNOLEAG);
		GameObject gameObject3 = UnityEngine.Object.Instantiate(JGJNBODLOPJ.GetComponent<ScrollListChild>().childItem.gameObject, JGJNBODLOPJ);
		GameObject gameObject4 = UnityEngine.Object.Instantiate(JEBKBJIINBA.GetComponent<ScrollListChild>().childItem.gameObject, JEBKBJIINBA);
		GameObject gameObject5 = UnityEngine.Object.Instantiate(DEMIDKLDEJO.GetComponent<ScrollListChild>().childItem.gameObject, DEMIDKLDEJO);
		GameObject gameObject6 = UnityEngine.Object.Instantiate(FOGOCKPLCDL.GetComponent<ScrollListChild>().childItem.gameObject, FOGOCKPLCDL);
		DDHGDDPBEAC.Clear();
		ScrollListChild component2 = DIFPEKBPJMA.GetComponent<ScrollListChild>();
		Transform transform = component2.GHHMGPGKEBD(DIFPEKBPJMA);
		Transform transform2 = component2.GHHMGPGKEBD(IBFFEPHKNBC);
		Transform transform3 = component2.GHHMGPGKEBD(HNJLNIFCIND);
		Transform transform4 = component2.GHHMGPGKEBD(LKAALGCBMIN);
		Transform transform5 = component2.GHHMGPGKEBD(GFMHNPOEAGE);
		Transform transform6 = component2.GHHMGPGKEBD(ODGJBOMODHA);
		DDHGDDPBEAC.Add(new EAAGCAELMAD(gameObject.transform, this, 1, transform.gameObject));
		DDHGDDPBEAC.Add(new EAAGCAELMAD(gameObject2.transform, this, 2, transform2.gameObject));
		DDHGDDPBEAC.Add(new EAAGCAELMAD(gameObject3.transform, this, 3, transform3.gameObject));
		DDHGDDPBEAC.Add(new EAAGCAELMAD(gameObject4.transform, this, 4, transform4.gameObject));
		DDHGDDPBEAC.Add(new EAAGCAELMAD(gameObject5.transform, this, 5, transform5.gameObject));
		DDHGDDPBEAC.Add(new EAAGCAELMAD(gameObject6.transform, this, 6, transform6.gameObject));
		OMGIJHDNBGN.gameObject.SetActive(value: false);
		DGENDJHBAOM = kDMLDNILJPO.AIHNOHMJAKL;
		ANCAKOPJDHG = kDMLDNILJPO.BLJIOGBOKNK;
		EPBNMMAHFHB = kDMLDNILJPO.EPBNMMAHFHB;
		DMMDHLCMGFG = kDMLDNILJPO.DMMDHLCMGFG;
		CFECKEBJJDC = kDMLDNILJPO.CFECKEBJJDC;
		for (int i = 0; i < DDHGDDPBEAC.Count; i++)
		{
			DDHGDDPBEAC.get_Item(i).FPNPPHIPMGF(i < ANCAKOPJDHG);
			if (i < ANCAKOPJDHG)
			{
				DDHGDDPBEAC.get_Item(i).LPGHBBNLIFA();
			}
		}
		BIFKEEBFHJH.Clear();
		BPPBKMMECAM = null;
		ILPKHKPMOOC.Clear();
		for (int j = 0; j < DGENDJHBAOM.Count; j++)
		{
			BIFKEEBFHJH.Add(new NBAMADGPGFK
			{
				OMPKIALFHKL = DGENDJHBAOM.get_Item(j).OMPKIALFHKL,
				JOEHCBDOCIB = DGENDJHBAOM.get_Item(j).JOEHCBDOCIB
			});
			ILPKHKPMOOC.Add(new NBAMADGPGFK
			{
				OMPKIALFHKL = DGENDJHBAOM.get_Item(j).OMPKIALFHKL,
				JOEHCBDOCIB = DGENDJHBAOM.get_Item(j).JOEHCBDOCIB
			});
			DDHGDDPBEAC.get_Item(j).OHLLHOPBMBI(DGENDJHBAOM.get_Item(j));
		}
	}

	protected override void HEIOIBOCHLK()
	{
	}
}
