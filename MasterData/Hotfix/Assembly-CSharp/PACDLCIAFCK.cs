using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using GF2.Data;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PACDLCIAFCK
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct GJLEOCEIFMP
	{
		public Text text;

		public Image iconImg;

		public CanvasGroup canvasGroup;

		public float grayAlpha;
	}

	private KJJMGKGAOAK AODHMFGGAJN;

	private BKJPKCHIDKA LIBJHDKCLGM;

	public JNMCHPJEOPN JPDDHGOBJKP;

	public uint JJDBINEHHEK = 1u;

	public uint GOLBJICPKEE;

	private ulong PPLMBJFOKKL;

	public bool FAAJGMJLNHN;

	private OIJFLKHENML JGPHHHLKGFI;

	private KBCKLPHADDL IOIPCONOKBA;

	private CENFLCBEMEH GILBLBNDOPE;

	private MNBCNOONEKO MIBLFMDCFPJ;

	public List<KeyValuePair<uint, uint>> HCOIKGDMMGP;

	private HOOKCBGHHLC PGFMLBJDFII;

	private DFCCBHAKAFM KKNPKIBPLBI;

	private HOOKCBGHHLC BKILFCFNHED;

	private KOJGIONEDJJ FKCKJPANPCB;

	public List<NFBPGEOLJGP> BMOMCACGELK;

	private LHMONKOIFJC APPFDAEGLMA;

	public List<PPBLPOHELCD> NPFPOGHDAFD;

	public List<PPBLPOHELCD> FILHAICHNNC;

	private PACDLCIAFCK IIHKJLGGLFO;

	private int[] DLIPOAFPMBL;

	private int[] IDBOIKLODIO;

	private uint FFEKBIMOLKK;

	private uint JOJFGNGDBCJ;

	private static Dictionary<uint, uint> EGLLNHCJDMO;

	private uint HDAAMKCKBBI;

	private MapField<DOJMNCEFIOO, uint> KFFLBPJKACP;

	private string EMLJHBBNMBC;

	private EEEDIEHKNPC JGJMBALAEIA;

	public const string NGJAADCEEDL = "_ModRefine_";

	public bool ENMAPBCHELL;

	public KJJMGKGAOAK EELAGPJBHLE => AODHMFGGAJN;

	public uint CCHKHABFNNM
	{
		get
		{
			if (AODHMFGGAJN == null)
			{
				return LIBJHDKCLGM.IHCHOJFOAAJ;
			}
			return AODHMFGGAJN.MCGAGLHLLPG;
		}
	}

	public string LOFOELMBDBM => JGPHHHLKGFI.LOFOELMBDBM.EFBNCCHMFCE;

	public string BFMLOLHOLPC => JGPHHHLKGFI.JNKJGPLPKNN;

	public string HJANMMINPGN => JGPHHHLKGFI.HJANMMINPGN;

	public uint LLHOLOLDGHL => LIBJHDKCLGM.LLHOLOLDGHL;

	public uint PAPJDGEPNMB => JPDDHGOBJKP.IHCHOJFOAAJ;

	public uint PLHAIPPGEFE => JPDDHGOBJKP.JELGIDBEOBM;

	public uint LOCPFFJHBNF => LIBJHDKCLGM.BNMOFKOHMOO;

	public uint MIAAIKLHMGA => GOLBJICPKEE + BMOMCACGELK.get_Item((int)(JJDBINEHHEK - 1)).ONBLICFNFEA;

	public uint INOOHKKLAAB => MIBLFMDCFPJ?.IHCHOJFOAAJ ?? 0;

	public bool ODLNLKOMFGH => LIBJHDKCLGM.PNBHIDKOPIL;

	public RepeatedField<uint> BPAIBKEMPFI => new RepeatedField<uint> { 0u };

	public RepeatedField<uint> OKFJNFIJHDJ
	{
		get
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	public string KGDCHCJLDLC => JPKBLHJDOAI.MEKONCAOKFG(JPDDHGOBJKP.LOFOELMBDBM);

	public string EONDMPNPNCE
	{
		get
		{
			if (NPFPOGHDAFD != null && NPFPOGHDAFD.Count > 0)
			{
				return NPFPOGHDAFD.get_Item(0).MAGEJNCFCBP;
			}
			return null;
		}
	}

	public DOJMNCEFIOO ELAINMHONIH
	{
		get
		{
			if (NPFPOGHDAFD != null && NPFPOGHDAFD.Count > 0)
			{
				return NPFPOGHDAFD.get_Item(0).HOPJAANEKAM;
			}
			return HOMJKCMHFCE.JPIJOIMLAHE(EONDMPNPNCE);
		}
	}

	public int GNEGDADBBGL
	{
		get
		{
			if (NPFPOGHDAFD != null && NPFPOGHDAFD.Count > 0)
			{
				return NPFPOGHDAFD.get_Item(0).POBKJLPPEFL;
			}
			return 0;
		}
	}

	public int JOBAINAIBNC
	{
		get
		{
			if (NPFPOGHDAFD == null || NPFPOGHDAFD.Count < 1)
			{
				return 0;
			}
			if (string.IsNullOrEmpty(EONDMPNPNCE))
			{
				return 0;
			}
			if (!EONDMPNPNCE.FOAONKGEGFK(out var _))
			{
				return 0;
			}
			return NPFPOGHDAFD.get_Item(0).POBKJLPPEFL;
		}
	}

	public ulong OHGOENDCKKI
	{
		get
		{
			if (PPLMBJFOKKL != 0L)
			{
				return PPLMBJFOKKL;
			}
			return Singleton<IDIKFEAIMIJ>.Instance.MNIEDIFINLO(IHCHOJFOAAJ);
		}
		set
		{
			PPLMBJFOKKL = value;
		}
	}

	public bool BFLCGMOAKKP
	{
		get
		{
			if (IHCHOJFOAAJ == 0)
			{
				return false;
			}
			return DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ?.BBIIHNEJOEK(IHCHOJFOAAJ) ?? false;
		}
	}

	public long LODIDHFFFIH
	{
		get
		{
			ulong iHCHOJFOAAJ = Singleton<IDIKFEAIMIJ>.Instance.MNIEDIFINLO(IHCHOJFOAAJ);
			if (AODHMFGGAJN != null)
			{
				CCLIEPEBJPB cCLIEPEBJPB = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(iHCHOJFOAAJ);
				if (cCLIEPEBJPB != null)
				{
					return cCLIEPEBJPB.KOPEKKOAHAD;
				}
			}
			return 0L;
		}
	}

	public uint FIAKBCDEJAB
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool OCPCPAPOHFG
	{
		get
		{
			return HCOPEFAKIHL(0);
		}
		set
		{
			BHNNJKNINPM(0, value);
		}
	}

	public bool MBGBDDJIKJC
	{
		get
		{
			return HCOPEFAKIHL(1);
		}
		set
		{
			BHNNJKNINPM(1, value);
		}
	}

	public bool CPGJMDCNAEA
	{
		get
		{
			if (OHGOENDCKKI == 0)
			{
				return !BFLCGMOAKKP;
			}
			return false;
		}
	}

	public uint LCLEKFKEBPD
	{
		get
		{
			if (OHGOENDCKKI != 0L)
			{
				return Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(OHGOENDCKKI).JMDCKKCNPPE(INOOHKKLAAB);
			}
			return 0u;
		}
	}

	public OIJFLKHENML HLBEMDFFEFE => JGPHHHLKGFI;

	public bool NFDCIHDLHFI
	{
		get
		{
			if (AODHMFGGAJN != null)
			{
				return AODHMFGGAJN.IELALKMFKPN != 0;
			}
			return false;
		}
	}

	public BKJPKCHIDKA JBEFJPCGBIH => LIBJHDKCLGM;

	public JNMCHPJEOPN OFFLEKMMNJB => JPDDHGOBJKP;

	public KBCKLPHADDL NJHNENBKMKG => IOIPCONOKBA;

	public CENFLCBEMEH FNFKJJCHCLM => GILBLBNDOPE;

	public MNBCNOONEKO CDLJAPOLIKM => MIBLFMDCFPJ;

	public HOOKCBGHHLC FBDCIPCPDJB => PGFMLBJDFII;

	public DFCCBHAKAFM DLBIDGIGDLJ => KKNPKIBPLBI;

	public HOOKCBGHHLC BMFNAGIGJPI => BKILFCFNHED;

	public uint BCLIPMKNJDP
	{
		get
		{
			if (BMOMCACGELK == null || BMOMCACGELK.Count == 0)
			{
				return 0u;
			}
			return BMOMCACGELK.get_Item(BMOMCACGELK.Count - 1).ONBLICFNFEA;
		}
	}

	public LHMONKOIFJC AGCBELNGGNE => APPFDAEGLMA;

	public uint MLGBGILCCMN
	{
		get
		{
			if (AGCBELNGGNE == null)
			{
				return 0u;
			}
			return AGCBELNGGNE.GOLBJICPKEE;
		}
	}

	public uint IGMMJGIAPCA => LIBJHDKCLGM.MFMILBNKCPM;

	public string LOKLIAGOKCL => "";

	public uint OIONPMGFGGK
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public uint BLAFKKOIBNC
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public uint DBJAPJGPCKD
	{
		get
		{
			if (!NFDCIHDLHFI)
			{
				return 0u;
			}
			return 1u;
		}
	}

	public bool AJNDDJCCPAL => LIBJHDKCLGM.POKBKLGPNLN;

	public uint OCDBEMKEIPD
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public PACDLCIAFCK IHJHMBEOMGH => IIHKJLGGLFO;

	public int[] APIGJNKPBLN => DLIPOAFPMBL;

	public int[] KKDPKKJAADO => IDBOIKLODIO;

	public uint IHCHOJFOAAJ
	{
		get
		{
			return FFEKBIMOLKK;
		}
		set
		{
			FFEKBIMOLKK = value;
			EMLJHBBNMBC = "ModRedPoint" + FFEKBIMOLKK;
		}
	}

	public uint AIDPJEAJFIO => AODHMFGGAJN?.AIDPJEAJFIO ?? 0;

	public bool KEEKFHNNPDB
	{
		get
		{
			KJJMGKGAOAK aODHMFGGAJN = AODHMFGGAJN;
			if (aODHMFGGAJN == null)
			{
				return false;
			}
			return aODHMFGGAJN.AIDPJEAJFIO != 0;
		}
	}

	public uint MBDPPAICIIA
	{
		get
		{
			if (JOJFGNGDBCJ == 0)
			{
				foreach (KeyValuePair<uint, uint> item in LKPKEOCIFAI.HJEOEEHIBHG.MBDPPAICIIA)
				{
					if (item.Key == LLHOLOLDGHL)
					{
						JOJFGNGDBCJ = item.Value;
						break;
					}
				}
			}
			return JOJFGNGDBCJ;
		}
	}

	public uint KOGFCKLPDMK
	{
		get
		{
			if (EGLLNHCJDMO == null)
			{
				EGLLNHCJDMO = new Dictionary<uint, uint>();
			}
			if (HDAAMKCKBBI != 0)
			{
				return HDAAMKCKBBI;
			}
			if (EGLLNHCJDMO.TryGetValue(IOIPCONOKBA.AOILIMPLLND, out var value))
			{
				HDAAMKCKBBI = (uint)Mathf.Min(value, NPFPOGHDAFD.Count);
				return HDAAMKCKBBI;
			}
			MapField<uint, uint> mapField = LKPKEOCIFAI.HJEOEEHIBHG.KOGFCKLPDMK;
			List<AEOHJKHDFFI> list = LKPKEOCIFAI.ODIHBEBHHNG.GetList();
			for (int i = 0; i < list.Count; i++)
			{
				foreach (uint item in list.get_Item(i).ICMBLMOGINJ)
				{
					if (item == NJHNENBKMKG.AOILIMPLLND)
					{
						uint num = mapField[(uint)(i + 1)];
						HDAAMKCKBBI = (uint)Mathf.Min(num, NPFPOGHDAFD.Count);
						EGLLNHCJDMO.set_Item(IOIPCONOKBA.AOILIMPLLND, num);
						return HDAAMKCKBBI;
					}
				}
			}
			return HDAAMKCKBBI;
		}
	}

	public static bool MJLJHNANJEM => LKPKEOCIFAI.HJEOEEHIBHG.MJLJHNANJEM;

	public static bool LAFOFGEJCJH => LKPKEOCIFAI.HJEOEEHIBHG.LAFOFGEJCJH;

	public MapField<DOJMNCEFIOO, uint> NMJNBDMCNEF
	{
		get
		{
			if (KFFLBPJKACP == null)
			{
				OJEDENNGGGC();
			}
			return KFFLBPJKACP;
		}
	}

	private string LLKCHMAFBGB => EMLJHBBNMBC;

	public bool EKBEBABJKKH
	{
		get
		{
			if (JJDBINEHHEK == LOCPFFJHBNF)
			{
				return LOCPFFJHBNF != 1;
			}
			return true;
		}
	}

	private EEEDIEHKNPC EEEDIEHKNPC
	{
		get
		{
			if (JGJMBALAEIA == null)
			{
				LMAOLOGNHKC();
			}
			return JGJMBALAEIA;
		}
	}

	public static void EGPALPACCIF(Image LMNGODIPKEP, PACDLCIAFCK JJMOIGJDDKD, bool JMPDKDGPGGJ = true)
	{
		if (!(null == LMNGODIPKEP) && JJMOIGJDDKD != null)
		{
			string fMEGPAFPPMG;
			if (JJMOIGJDDKD.AIDPJEAJFIO != 0)
			{
				fMEGPAFPPMG = (JMPDKDGPGGJ ? "Icon_BulletHit_PolarityPlus_S" : "Icon_BulletHit_PolarityPlus");
			}
			else
			{
				fMEGPAFPPMG = (JMPDKDGPGGJ ? "Icon_BulletHit_S" : "Icon_BulletHit");
			}
			LMNGODIPKEP.sprite = APCFNMEIDEM.NBGFBKGKBJN(fMEGPAFPPMG);
		}
	}

	public void IAHPAHJFDDG()
	{
		if (LIBJHDKCLGM.AOILIMPLLND != 3)
		{
			DLIPOAFPMBL = Array.Empty<int>();
			IDBOIKLODIO = Array.Empty<int>();
		}
		DLIPOAFPMBL = CCLIEPEBJPB.CMBEMEGEMOG(DLBIDGIGDLJ);
		IDBOIKLODIO = CCLIEPEBJPB.BGDMKCCPGHP(null);
	}

	private void LMAOLOGNHKC()
	{
		JGJMBALAEIA = new EEEDIEHKNPC(0u, null, StageSide.Player1, 0L);
	}

	public static void NMAIPHLIJBE(PACDLCIAFCK JJMOIGJDDKD, Transform OJEBGDAMEPG, int JGGKGOKJCNL = 0)
	{
		List<PPBLPOHELCD> list = JJMOIGJDDKD.NPFPOGHDAFD ?? new List<PPBLPOHELCD>();
		if (list.Count == 0)
		{
			return;
		}
		foreach (PPBLPOHELCD item in list)
		{
			item.IMLFNDFEDFB(OJEBGDAMEPG);
		}
	}

	public static void CLCGBLAJAFC(Text EFAOABPGIJN, Image OKACGMPKJJC, PACDLCIAFCK JJMOIGJDDKD, CanvasGroup DOBGCNIGHBB = null, float AFBOLGNPLBG = 0.2f)
	{
		GJLEOCEIFMP gJLEOCEIFMP = default;
		gJLEOCEIFMP.text = EFAOABPGIJN;
		gJLEOCEIFMP.iconImg = OKACGMPKJJC;
		gJLEOCEIFMP.canvasGroup = DOBGCNIGHBB;
		gJLEOCEIFMP.grayAlpha = AFBOLGNPLBG;
		HCGCBMGNGOC(true, ref gJLEOCEIFMP);
		if (!JJMOIGJDDKD.ODLNLKOMFGH)
		{
			gJLEOCEIFMP.text.text = HOMJKCMHFCE.OEFJKLGKDEC(250037);
			HCGCBMGNGOC(true, ref gJLEOCEIFMP);
			gJLEOCEIFMP.iconImg.gameObject.SetActive(value: false);
			return;
		}
		if (null != gJLEOCEIFMP.iconImg)
		{
			gJLEOCEIFMP.iconImg.gameObject.SetActive(value: true);
			EGPALPACCIF(gJLEOCEIFMP.iconImg, JJMOIGJDDKD, JMPDKDGPGGJ: false);
		}
		if (JJMOIGJDDKD.BOIEIEKGAAP())
		{
			if (null != gJLEOCEIFMP.text)
			{
				gJLEOCEIFMP.text.text = HOMJKCMHFCE.OEFJKLGKDEC(250036);
			}
			HCGCBMGNGOC(false, ref gJLEOCEIFMP);
		}
		else
		{
			if (null != gJLEOCEIFMP.text)
			{
				gJLEOCEIFMP.text.text = HOMJKCMHFCE.OEFJKLGKDEC(220049);
			}
			HCGCBMGNGOC(true, ref gJLEOCEIFMP);
		}
	}

	[CompilerGenerated]
	internal static void HCGCBMGNGOC(bool FMKLDLMEPEO, ref GJLEOCEIFMP P_1)
	{
		if (null != P_1.text)
		{
			UIGray.HANLDOKMLNO(P_1.text.transform, FMKLDLMEPEO);
		}
		if (null != P_1.iconImg)
		{
			UIGray.HANLDOKMLNO(P_1.iconImg.transform, FMKLDLMEPEO);
		}
		if (FMKLDLMEPEO)
		{
			if (null != P_1.text)
			{
				P_1.text.color = BJELBPNBMGF.JPDCCPKBBJJ("EFEFEF");
			}
			if (null != P_1.canvasGroup)
			{
				P_1.canvasGroup.alpha = P_1.grayAlpha;
			}
		}
		else
		{
			if (null != P_1.text)
			{
				P_1.text.color = BJELBPNBMGF.JPDCCPKBBJJ("E0CEA9");
			}
			if (null != P_1.canvasGroup)
			{
				P_1.canvasGroup.alpha = 1f;
			}
		}
	}

	public static void GFECFPOBBLA(bool CCJKCGGPKNO, MaskableGraphic ABHPJFFAHPI = null)
	{
		Color color = BJELBPNBMGF.JPDCCPKBBJJ("98ff8c");
		Color color2 = BJELBPNBMGF.JPDCCPKBBJJ("EFEFEF");
		if (CCJKCGGPKNO)
		{
			color2 = color;
		}
		if (null != ABHPJFFAHPI)
		{
			Color color3 = new Color(color2.r, color2.g, color2.b, ABHPJFFAHPI.color.a);
			ABHPJFFAHPI.color = color3;
		}
	}

	public static List<MIJLJPAACOI> FGLCMLIOPLN(PACDLCIAFCK JJMOIGJDDKD, Transform AHDBNNHMJFD, Transform GNDLFGENHPB, uint BCKJAFJBHIA = 0u, bool CKGHPECNAFJ = false, int AOEPKEMEKID = 0, bool OLIIJIHNFLE = true, bool LMAEGJBAANM = true, uint JBBFGKLGKFG = 0u)
	{
		List<MIJLJPAACOI> list = ((!(null != GNDLFGENHPB)) ? new List<MIJLJPAACOI>() : FGLCMLIOPLN(JJMOIGJDDKD, GNDLFGENHPB, BCKJAFJBHIA, CKGHPECNAFJ, 0, OLIIJIHNFLE, NMDMANBKPAN: false));
		List<MIJLJPAACOI> collection = FGLCMLIOPLN(JJMOIGJDDKD, AHDBNNHMJFD, BCKJAFJBHIA, CKGHPECNAFJ, AOEPKEMEKID, OLIIJIHNFLE, NMDMANBKPAN: true, LMAEGJBAANM, JBBFGKLGKFG);
		list.AddRange(collection);
		return list;
	}

	public void ANHBOOFBFNA(PACDLCIAFCK OBKBCOOHGPJ)
	{
		IIHKJLGGLFO = OBKBCOOHGPJ;
	}

	public List<PPBLPOHELCD> JNILIIFEFMG(List<PPBLPOHELCD> GDFKNGDGPMK)
	{
		return ((IEnumerable<PPBLPOHELCD>)GDFKNGDGPMK).OrderBy((Func<PPBLPOHELCD, uint>)((PPBLPOHELCD d) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEC*/;
		})).ToList();
	}

	public bool BOIEIEKGAAP()
	{
		return NFDCIHDLHFI;
	}

	private void BNKLBBOHALA()
	{
		NPFPOGHDAFD = new List<PPBLPOHELCD>();
	}

	public void OLBIFFCFHFD()
	{
		BMOMCACGELK = new List<NFBPGEOLJGP>();
		for (int i = 0; i < LIBJHDKCLGM.BNMOFKOHMOO; i++)
		{
			long id = LLHOLOLDGHL * 1000 + IGMMJGIAPCA * 100 + i + 1;
			NFBPGEOLJGP dataById = LKPKEOCIFAI.FJMKNPLLHHE.GetDataById(id);
			BMOMCACGELK.Add(dataById);
		}
		if (LIBJHDKCLGM.PNBHIDKOPIL)
		{
			uint num = LIBJHDKCLGM.AOILIMPLLND * 1000 + LLHOLOLDGHL * 100 + IGMMJGIAPCA;
			APPFDAEGLMA = LKPKEOCIFAI.KDOIGBLJIOE.GetDataById(num);
		}
	}

	public void MKBLHKKBIPA()
	{
		if (IIHKJLGGLFO != null)
		{
			NPFPOGHDAFD = new List<PPBLPOHELCD>(IIHKJLGGLFO.NPFPOGHDAFD);
			FILHAICHNNC = new List<PPBLPOHELCD>(IIHKJLGGLFO.FILHAICHNNC);
			IIHKJLGGLFO = null;
		}
	}

	public static bool CLNNJKDBMJN(MOGJEBODPLF DODEOFABLNK, CCLIEPEBJPB GCJKPDLBMCJ, List<PACDLCIAFCK> MHFAMHJOIEO, bool JADECLLKJHL = true)
	{
		PACDLCIAFCK pACDLCIAFCK = MHFAMHJOIEO.get_Item(0);
		MNBCNOONEKO mNBCNOONEKO = pACDLCIAFCK.CDLJAPOLIKM;
		_ = pACDLCIAFCK.DLBIDGIGDLJ;
		HOOKCBGHHLC hOOKCBGHHLC = pACDLCIAFCK.FBDCIPCPDJB;
		uint num = 0u;
		using (IEnumerator<KeyValuePair<uint, uint>> enumerator = mNBCNOONEKO.APBCANINJON.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				num = enumerator.Current.Key;
			}
		}
		CCLIEPEBJPB.DKGCGHDLDOM(DODEOFABLNK.MPAEEPBKAFK.BNNDBLPMKPB, mNBCNOONEKO, GCJKPDLBMCJ, DEGIKJNDPNE: true);
		DODEOFABLNK.MPAEEPBKAFK.ALECGJNLLNK.text = MHFAMHJOIEO.Count + "/" + num;
		bool flag = MHFAMHJOIEO.Count >= num;
		if (JADECLLKJHL)
		{
			if (flag)
			{
				DODEOFABLNK.MPAEEPBKAFK.CGHCMPMGBIL.alpha = 1f;
			}
			else
			{
				DODEOFABLNK.MPAEEPBKAFK.CGHCMPMGBIL.alpha = MOGJEBODPLF.FEKIOIICLNI;
			}
			DODEOFABLNK.EOCACPPHCIK(flag);
		}
		DODEOFABLNK.MPAEEPBKAFK.NKJJAEKHBPJ.sprite = APCFNMEIDEM.FBMOGCADFJD(mNBCNOONEKO.HOLIGFLIEDK, LEMLBJJJKHP: false);
		string text = GCJKPDLBMCJ.AGIJELEGHFM(hOOKCBGHHLC.BJHIGAPDGBP);
		DODEOFABLNK.MPAEEPBKAFK.LEFLHILHEOH.text = text;
		return flag;
	}

	public bool NLDLOIGPKAB()
	{
		if (JJDBINEHHEK == 1)
		{
			return BOIEIEKGAAP();
		}
		return true;
	}

	public string AGIJELEGHFM(uint CMIJCFHPPEM = 0u, string AHNGDJFGGCL = null, EEEDIEHKNPC HEPFGNFKAMD = null)
	{
		if (PGFMLBJDFII == null)
		{
			return null;
		}
		if (CMIJCFHPPEM == 0)
		{
			CMIJCFHPPEM = PGFMLBJDFII.IHCHOJFOAAJ;
		}
		if (HEPFGNFKAMD == null)
		{
			HEPFGNFKAMD = EEEDIEHKNPC;
		}
		return EOICOPLMKAL.JGDNDCLHBNO(CMIJCFHPPEM, AHNGDJFGGCL, HEPFGNFKAMD);
	}

	public bool IELKGEIHPDH()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public PACDLCIAFCK(KJJMGKGAOAK DMLAAAJAFLL)
	{
		AODHMFGGAJN = DMLAAAJAFLL;
		IHCHOJFOAAJ = DMLAAAJAFLL.BJHIGAPDGBP;
		LIBJHDKCLGM = LKPKEOCIFAI.MHDHLOHPKGO.GetDataById(DMLAAAJAFLL.MCGAGLHLLPG);
		FKCKJPANPCB = LKPKEOCIFAI.KNBKFEHBNCA.GetDataById(LIBJHDKCLGM.OCKCHDNPAEP);
		JPDDHGOBJKP = LKPKEOCIFAI.PDEIPPJCCJH.GetDataById(FKCKJPANPCB.PAPJDGEPNMB);
		JGPHHHLKGFI = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(DMLAAAJAFLL.MCGAGLHLLPG);
		IOIPCONOKBA = LKPKEOCIFAI.ENFADLEPONC.GetDataById(LIBJHDKCLGM.AOILIMPLLND);
		if (DMLAAAJAFLL.GPBJEJBJEGD != 0)
		{
			GILBLBNDOPE = LKPKEOCIFAI.BHEBNFEPJCF.GetDataById(DMLAAAJAFLL.GPBJEJBJEGD);
			MIBLFMDCFPJ = LKPKEOCIFAI.NIGAIOEHJCM.GetDataById(DMLAAAJAFLL.GPBJEJBJEGD);
		}
		if (MIBLFMDCFPJ != null && LIBJHDKCLGM.AOILIMPLLND == 3)
		{
			HCOIKGDMMGP = MIBLFMDCFPJ.HGDDJAGKGOF.ToList();
			if (MIBLFMDCFPJ.HGDDJAGKGOF.Count == 0)
			{
				HCOIKGDMMGP = new List<KeyValuePair<uint, uint>>();
				HCOIKGDMMGP.Add(new KeyValuePair<uint, uint>(0u, 0u));
			}
			HCOIKGDMMGP.AddRange(MIBLFMDCFPJ.APBCANINJON.ToList());
			uint num = HCOIKGDMMGP.get_Item(1).Value * 100 + LLHOLOLDGHL;
			KKNPKIBPLBI = LKPKEOCIFAI.DNBMFFEAHPA.GetDataById(num);
			uint num2 = KKNPKIBPLBI.APBCANINJON;
			PGFMLBJDFII = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(num2);
		}
		JCNCLFBEMBI();
		OLBIFFCFHFD();
		IAHPAHJFDDG();
	}

	public PACDLCIAFCK(uint CCHKHABFNNM, uint BAFHKGPCHFD = 0u)
	{
		FAAJGMJLNHN = true;
		AODHMFGGAJN = null;
		LIBJHDKCLGM = LKPKEOCIFAI.MHDHLOHPKGO.GetDataById(CCHKHABFNNM);
		FKCKJPANPCB = LKPKEOCIFAI.KNBKFEHBNCA.GetDataById(LIBJHDKCLGM.OCKCHDNPAEP);
		JPDDHGOBJKP = LKPKEOCIFAI.PDEIPPJCCJH.GetDataById(FKCKJPANPCB.PAPJDGEPNMB);
		JGPHHHLKGFI = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CCHKHABFNNM);
		IOIPCONOKBA = LKPKEOCIFAI.ENFADLEPONC.GetDataById(LIBJHDKCLGM.AOILIMPLLND);
		OLBIFFCFHFD();
		IAHPAHJFDDG();
		PGFMLBJDFII = null;
		if (BAFHKGPCHFD != 0)
		{
			GILBLBNDOPE = LKPKEOCIFAI.BHEBNFEPJCF.GetDataById(BAFHKGPCHFD);
			MIBLFMDCFPJ = LKPKEOCIFAI.NIGAIOEHJCM.GetDataById(BAFHKGPCHFD);
			if (MIBLFMDCFPJ != null && LIBJHDKCLGM.AOILIMPLLND == 3)
			{
				HCOIKGDMMGP = MIBLFMDCFPJ.HGDDJAGKGOF.ToList();
				if (MIBLFMDCFPJ.HGDDJAGKGOF.Count == 0)
				{
					HCOIKGDMMGP = new List<KeyValuePair<uint, uint>>();
					HCOIKGDMMGP.Add(new KeyValuePair<uint, uint>(0u, 0u));
				}
				HCOIKGDMMGP.AddRange(MIBLFMDCFPJ.APBCANINJON.ToList());
				uint num = HCOIKGDMMGP.get_Item(1).Value * 100 + LLHOLOLDGHL;
				KKNPKIBPLBI = LKPKEOCIFAI.DNBMFFEAHPA.GetDataById(num);
				uint num2 = KKNPKIBPLBI.APBCANINJON;
				PGFMLBJDFII = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(num2);
			}
		}
		BKILFCFNHED = null;
		BNKLBBOHALA();
	}

	public void KJFDNLNKDMJ()
	{
		PGCDLFJOLEL.JLMFMPLFJFL("_ModRefine_", 1);
	}

	public static void BGEHIMEFAKL(PACDLCIAFCK DMLAAAJAFLL, KOHOOBALENF.FAHGDFJGEMD IEILGMKCPBD)
	{
		DLHJNNKEMKE dLHJNNKEMKE = new DLHJNNKEMKE();
		dLHJNNKEMKE.DMLAAAJAFLL = DMLAAAJAFLL;
		dLHJNNKEMKE.IEILGMKCPBD = IEILGMKCPBD;
		BGEHIMEFAKL(dLHJNNKEMKE.DMLAAAJAFLL, dLHJNNKEMKE);
	}

	public uint FAHFOACJENL(uint MPLFCIFJOIB)
	{
		LHMONKOIFJC lHMONKOIFJC = AGCBELNGGNE;
		MPLFCIFJOIB = Math.Min(MPLFCIFJOIB, MLGBGILCCMN);
		uint num = MPLFCIFJOIB;
		return lHMONKOIFJC.CDMOOCHMMLE * num;
	}

	public void LKHDAAFABBO()
	{
		foreach (PPBLPOHELCD item in NPFPOGHDAFD)
		{
			item.KCOGNGCBPNE();
		}
	}

	public int GHLCEBEECEN()
	{
		uint num = LIBJHDKCLGM.GOLBJICPKEE;
		double num2 = (double)(GOLBJICPKEE + BMOMCACGELK.get_Item((int)(JJDBINEHHEK - 1)).ONBLICFNFEA) * LKPKEOCIFAI.HJEOEEHIBHG.EIKLMGDBHKA;
		double num3 = 0.0;
		if (APPFDAEGLMA != null)
		{
			num3 = ((DBJAPJGPCKD == 0) ? 0.0 : ((double)APPFDAEGLMA.GOLBJICPKEE * LKPKEOCIFAI.HJEOEEHIBHG.NAIPKLGMOGH));
		}
		return GFMath.CeilToInt((float)((double)num + num2 + num3));
	}

	public static void BGEHIMEFAKL(PACDLCIAFCK JJMOIGJDDKD, DLHJNNKEMKE BLBAOLKJKLI = null)
	{
		if (JJMOIGJDDKD == null)
		{
			return;
		}
		if (JJMOIGJDDKD.KEEKFHNNPDB)
		{
			BBKOAABPNCL.NEPFKNMLOHG nEPFKNMLOHG = new BBKOAABPNCL.NEPFKNMLOHG();
			nEPFKNMLOHG.JJMOIGJDDKD = JJMOIGJDDKD;
			if (Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE(OPAIOHOAACK.Barrack) != null)
			{
				Singleton<KOOODOBOGBA>.Instance.PINECCAMBFG(30010).NPFPMHCCFCH = OPAIOHOAACK.Barrack;
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.PINECCAMBFG(30010).NPFPMHCCFCH = OPAIOHOAACK.LobbyWeaponDetail;
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrWeaponPartsPolarityPlusPanel, nEPFKNMLOHG);
		}
		else
		{
			if (Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE(OPAIOHOAACK.Barrack) != null)
			{
				Singleton<KOOODOBOGBA>.Instance.PINECCAMBFG(1803).NPFPMHCCFCH = OPAIOHOAACK.Barrack;
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.PINECCAMBFG(1803).NPFPMHCCFCH = OPAIOHOAACK.LobbyWeaponDetail;
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrWeaponPartsPowerUpPanelV4, BLBAOLKJKLI);
		}
	}

	public List<PPBLPOHELCD> NEAGCEMNBGG(ulong EBBDFJIBJKH)
	{
		List<PPBLPOHELCD> list = new List<PPBLPOHELCD>();
		byte[] array = new byte[8];
		for (int i = 0; i < 8; i++)
		{
			array[i] = (byte)(AODHMFGGAJN.MGCIMBFOPEC >> i * 8);
		}
		int[] array2 = new int[4];
		int[] array3 = new int[4];
		bool[] array4 = new bool[4];
		int[] array5 = new int[4];
		for (int j = 0; j < 4; j++)
		{
			ulong num = AODHMFGGAJN.MGCIMBFOPEC >> j * 16;
			array2[j] = (int)((num >> 8) & 0xFF);
			array3[j] = (int)(num & 0xFF);
			ulong num2 = EBBDFJIBJKH >> j * 16;
			array5[j] = (int)(num2 & 0xFFF);
			array4[j] = ((num2 >> 12) & 1) == 1;
		}
		for (int k = 0; k < 4; k++)
		{
			if (array[k * 2] != 0)
			{
				PPBLPOHELCD pPBLPOHELCD = new PPBLPOHELCD(LIBJHDKCLGM.HPICMCINAHB, NMDMANBKPAN: true, CCHKHABFNNM, k, array2[k], array3[k], array4[k], array5[k]);
				list.Add(pPBLPOHELCD);
				pPBLPOHELCD.GONMKLJGFHI();
			}
		}
		return list;
	}

	public static List<MIJLJPAACOI> AIAHPNGFCCB(PACDLCIAFCK JJMOIGJDDKD, Transform OJEBGDAMEPG)
	{
		OJEBGDAMEPG = OJEBGDAMEPG.transform;
		for (int i = 0; i < OJEBGDAMEPG.childCount; i++)
		{
			OJEBGDAMEPG.GetChild(i).gameObject.SetActive(value: false);
		}
		OJEBGDAMEPG.gameObject.SetActive(value: true);
		List<MIJLJPAACOI> list = new List<MIJLJPAACOI>();
		List<PPBLPOHELCD> list2 = JJMOIGJDDKD.NPFPOGHDAFD ?? new List<PPBLPOHELCD>();
		if (list2.Count == 0)
		{
			OJEBGDAMEPG.gameObject.SetActive(value: false);
			return list;
		}
		OJEBGDAMEPG.gameObject.SetActive(value: true);
		for (int j = 0; j < list2.Count; j++)
		{
			GameObject gameObject = null;
			if (j < OJEBGDAMEPG.childCount)
			{
				gameObject = OJEBGDAMEPG.GetChild(j).gameObject;
			}
			if (null == gameObject)
			{
				ScrollListChild component = OJEBGDAMEPG.gameObject.GetComponent<ScrollListChild>();
				gameObject = ((!(null == component) || 0 >= OJEBGDAMEPG.childCount) ? UnityEngine.Object.Instantiate(component.childItem, OJEBGDAMEPG).gameObject : UnityEngine.Object.Instantiate(OJEBGDAMEPG.GetChild(0), OJEBGDAMEPG).gameObject);
			}
			MIJLJPAACOI mIJLJPAACOI = new MIJLJPAACOI();
			mIJLJPAACOI.BIPHEMFGAFD(OJEBGDAMEPG, gameObject);
			list.Add(mIJLJPAACOI);
			PPBLPOHELCD pPBLPOHELCD = JJMOIGJDDKD.NPFPOGHDAFD.get_Item(j);
			PPBLPOHELCD pPBLPOHELCD2 = JJMOIGJDDKD.IHJHMBEOMGH.NPFPOGHDAFD.get_Item(j);
			if (pPBLPOHELCD.GJJGCKBCJKC != pPBLPOHELCD2.GJJGCKBCJKC)
			{
				mIJLJPAACOI.LEKHGCFPMCD(pPBLPOHELCD.HOPJAANEKAM, (int)(pPBLPOHELCD2.FKPMFGNHDPJ + pPBLPOHELCD2.AMBMFDHBHGO), (int)(pPBLPOHELCD.FKPMFGNHDPJ + pPBLPOHELCD.AMBMFDHBHGO), pPBLPOHELCD.POBKJLPPEFL, pPBLPOHELCD.JEBIGLEKIAE);
				gameObject.SetActive(value: true);
				pPBLPOHELCD.IMLFNDFEDFB(gameObject.transform);
			}
			else
			{
				gameObject.SetActive(value: false);
				list.Remove(mIJLJPAACOI);
			}
			mIJLJPAACOI.FPEFBOPOHJM(DOPNDNCHIAB: true);
		}
		if (list.Count > 0)
		{
			list.get_Item(list.Count - 1).FPEFBOPOHJM(DOPNDNCHIAB: false);
		}
		return list;
	}

	public static List<MIJLJPAACOI> FGLCMLIOPLN(PACDLCIAFCK JJMOIGJDDKD, Transform OJEBGDAMEPG, uint BCKJAFJBHIA = 0u, bool CKGHPECNAFJ = false, int AOEPKEMEKID = 0, bool OLIIJIHNFLE = true, bool NMDMANBKPAN = true, bool LMAEGJBAANM = true, uint JBBFGKLGKFG = 0u)
	{
		OJEBGDAMEPG = OJEBGDAMEPG.transform;
		for (int i = 0; i < OJEBGDAMEPG.childCount; i++)
		{
			OJEBGDAMEPG.GetChild(i).gameObject.SetActive(value: false);
		}
		OJEBGDAMEPG.gameObject.SetActive(value: true);
		List<MIJLJPAACOI> list = new List<MIJLJPAACOI>();
		List<PPBLPOHELCD> list2 = JJMOIGJDDKD.NPFPOGHDAFD ?? new List<PPBLPOHELCD>();
		List<PPBLPOHELCD> list3 = new List<PPBLPOHELCD>();
		foreach (PPBLPOHELCD item in list2)
		{
			if (item.LHJEPBOFADJ == NMDMANBKPAN)
			{
				list3.Add(item);
			}
		}
		if (list3.Count == 0)
		{
			OJEBGDAMEPG.gameObject.SetActive(value: false);
			return list;
		}
		OJEBGDAMEPG.gameObject.SetActive(value: true);
		List<int> list4 = null;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(JBBFGKLGKFG, ignoreEmpty: true)?.CAKLKCDIPOC.Clone();
		HashSet<string> hashSet = new HashSet<string>();
		if (repeatedField != null)
		{
			foreach (uint item2 in repeatedField)
			{
				DOJMNCEFIOO dataById = LKPKEOCIFAI.GFJAIFMDLKN.GetDataById(item2);
				dataById.MGAHHAMNLIM.FOAONKGEGFK(out var EFKLPICPEEE);
				hashSet.Add(EFKLPICPEEE.ToString());
				hashSet.Add(HOMJKCMHFCE.NJFDELLOGCM(dataById.MGAHHAMNLIM).ToString());
			}
		}
		for (int j = 0; j < list3.Count; j++)
		{
			PPBLPOHELCD pPBLPOHELCD = list3.get_Item(j);
			GameObject gameObject = null;
			if (j < OJEBGDAMEPG.childCount)
			{
				gameObject = OJEBGDAMEPG.GetChild(j).gameObject;
			}
			if (null == gameObject)
			{
				ScrollListChild component = OJEBGDAMEPG.gameObject.GetComponent<ScrollListChild>();
				gameObject = ((!(null == component) || AOEPKEMEKID >= OJEBGDAMEPG.childCount) ? UnityEngine.Object.Instantiate(component.childItem, OJEBGDAMEPG).gameObject : UnityEngine.Object.Instantiate(OJEBGDAMEPG.GetChild(AOEPKEMEKID), OJEBGDAMEPG).gameObject);
			}
			MIJLJPAACOI mIJLJPAACOI = new MIJLJPAACOI();
			mIJLJPAACOI.HDMBDJDDCOB(OLIIJIHNFLE);
			mIJLJPAACOI.BIPHEMFGAFD(OJEBGDAMEPG, gameObject);
			list.Add(mIJLJPAACOI);
			pPBLPOHELCD.IMLFNDFEDFB(gameObject.transform);
			pPBLPOHELCD.HOPJAANEKAM.MGAHHAMNLIM.FOAONKGEGFK(out var EFKLPICPEEE2);
			bool fFMEFDAAKMN = hashSet.Contains(EFKLPICPEEE2.ToString());
			if (CKGHPECNAFJ)
			{
				mIJLJPAACOI.PKBKGFGNFBL(pPBLPOHELCD.HOPJAANEKAM, pPBLPOHELCD.FKPMFGNHDPJ + (int)pPBLPOHELCD.AMBMFDHBHGO, JGLEKOCCPPE: true, pPBLPOHELCD.OCDBEMKEIPD != 0, fFMEFDAAKMN);
			}
			else
			{
				mIJLJPAACOI.PKBKGFGNFBL(pPBLPOHELCD.HOPJAANEKAM, pPBLPOHELCD.POBKJLPPEFL, JGLEKOCCPPE: true, pPBLPOHELCD.OCDBEMKEIPD != 0, fFMEFDAAKMN);
				pPBLPOHELCD.IMLFNDFEDFB(gameObject.transform);
			}
			if (list4 != null)
			{
				mIJLJPAACOI.MKCADCKOKLK(list4.get_Item(j));
			}
			else if (CKGHPECNAFJ)
			{
				int nBCOEEOEEIA = 0;
				if (JJMOIGJDDKD.IHJHMBEOMGH != null)
				{
					PPBLPOHELCD pPBLPOHELCD2 = JJMOIGJDDKD.IHJHMBEOMGH.OGNDOILIJIK(pPBLPOHELCD.NJAPFKJDJBP);
					if (pPBLPOHELCD2 != null)
					{
						nBCOEEOEEIA = pPBLPOHELCD2.POBKJLPPEFL;
					}
				}
				mIJLJPAACOI.MKCADCKOKLK(pPBLPOHELCD.POBKJLPPEFL, BLMAOJBOADE: false, nBCOEEOEEIA);
			}
			else
			{
				mIJLJPAACOI.GOCLCJCDHBE();
			}
			mIJLJPAACOI.FPEFBOPOHJM(DOPNDNCHIAB: true);
		}
		if (list.Count > 0)
		{
			list.get_Item(list.Count - 1).FPEFBOPOHJM(DOPNDNCHIAB: false);
		}
		if (LMAEGJBAANM)
		{
			for (int k = 0; k < list.Count; k++)
			{
				list.get_Item(k).FPEFBOPOHJM(DOPNDNCHIAB: false);
				MIJLJPAACOI mIJLJPAACOI2 = list.get_Item(k);
				PPBLPOHELCD pPBLPOHELCD3 = list3.get_Item(k);
				mIJLJPAACOI2.CNJDKGFHHFD(pPBLPOHELCD3.BNGMNIGLNOB(), pPBLPOHELCD3.DBPENCIJMMP(), pPBLPOHELCD3.KJDEIFPNBIJ());
			}
		}
		return list;
	}

	public static void JIICLDIDBJN(Text KDCANMGFCDG, PACDLCIAFCK JJMOIGJDDKD, Text DIDJCFEIICP = null, bool PBLAKEMPMCJ = true, CanvasGroup DOBGCNIGHBB = null, float AFBOLGNPLBG = 0.2f)
	{
		if (null != KDCANMGFCDG)
		{
			KDCANMGFCDG.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (null != DIDJCFEIICP)
		{
			DIDJCFEIICP.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (null != DOBGCNIGHBB)
		{
			DOBGCNIGHBB.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public static uint KOIOLDADPKJ(MNBCNOONEKO BANJPIKAJNF)
	{
		if (BANJPIKAJNF == null)
		{
			return 0u;
		}
		uint result = 0u;
		using (IEnumerator<KeyValuePair<uint, uint>> enumerator = BANJPIKAJNF.APBCANINJON.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				result = enumerator.Current.Key;
			}
		}
		return result;
	}

	public bool CGEIJHJAHCG()
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.WeaponModPolarization))
		{
			return false;
		}
		if (KNIPKDEBKHL())
		{
			return true;
		}
		if (!GMJKEHIAFJO())
		{
			return false;
		}
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.GundetailWeaponpartPolarity))
		{
			return false;
		}
		if (JJDBINEHHEK < LOCPFFJHBNF)
		{
			return false;
		}
		if (!ODLNLKOMFGH)
		{
			return false;
		}
		List<PACDLCIAFCK> list = Singleton<IDIKFEAIMIJ>.Instance.HPOFIPHPHCM(IHCHOJFOAAJ);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		int mPLFCIFJOIB = Singleton<IDIKFEAIMIJ>.Instance.OINHNKJAOGC(list).LastOrDefault().GHLCEBEECEN();
		uint num = FAHFOACJENL((uint)mPLFCIFJOIB);
		bool flag = Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(2u, KAFGHMIAFED: true, 0L) > num;
		return (LIBJHDKCLGM.PNBHIDKOPIL && !NFDCIHDLHFI) & flag;
	}

	public uint APBIONMDHON(uint MPLFCIFJOIB)
	{
		List<NFBPGEOLJGP> bMOMCACGELK = BMOMCACGELK;
		uint num = 1u;
		uint num2 = 0u;
		uint num3 = JJDBINEHHEK;
		MPLFCIFJOIB = Math.Min(MPLFCIFJOIB, BCLIPMKNJDP);
		uint num4 = MPLFCIFJOIB - (bMOMCACGELK.get_Item((int)(num3 - 1)).ONBLICFNFEA + GOLBJICPKEE);
		while (num4 != 0 && num3 <= LOCPFFJHBNF)
		{
			NFBPGEOLJGP nFBPGEOLJGP = bMOMCACGELK.get_Item((int)(num3 - 1));
			num = nFBPGEOLJGP.CDMOOCHMMLE;
			if (num4 >= nFBPGEOLJGP.GOLBJICPKEE)
			{
				num2 += num * nFBPGEOLJGP.GOLBJICPKEE;
				num4 -= nFBPGEOLJGP.GOLBJICPKEE;
				num3++;
				continue;
			}
			num2 += num * num4;
			break;
		}
		return num2;
	}

	public static void LCPAPHBJNND(Transform OIAPNLFMIFI, string MKFDCACOKJK, uint JJDBINEHHEK = 0u)
	{
		LuaBindingNew component = OIAPNLFMIFI.GetComponent<LuaBindingNew>();
		if (null == component)
		{
			Transform transform = OIAPNLFMIFI.Find("Text_ProficiencyDescribe");
			if (!(null == transform))
			{
				TextFit component2 = transform.GetComponent<TextFit>();
				if (!(null == component2))
				{
					component2.text = MKFDCACOKJK;
				}
			}
			return;
		}
		Text text = component.JOKJKBCBJAG("mText_Num") as Text;
		Text text2 = component.JOKJKBCBJAG("mTextFit_ProficiencyDescribe") as Text;
		Transform transform2 = component.JOKJKBCBJAG("mTrans_VolumeIcon") as Transform;
		Transform transform3 = component.JOKJKBCBJAG("mTrans_Lv") as Transform;
		if (transform2 != null)
		{
			transform2.gameObject.SetActive(JJDBINEHHEK == 0);
		}
		if (transform3 != null)
		{
			transform3.gameObject.SetActive(JJDBINEHHEK != 0);
			if (JJDBINEHHEK != 0 && text != null)
			{
				text.text = JJDBINEHHEK.ToString();
			}
		}
		if (text2 != null)
		{
			text2.text = MKFDCACOKJK;
		}
	}

	public static void DKGCGHDLDOM(Text EFAOABPGIJN, MNBCNOONEKO BANJPIKAJNF, PACDLCIAFCK JJMOIGJDDKD)
	{
		int iPHIGCPAMGO = 250042;
		DFCCBHAKAFM dFCCBHAKAFM = JJMOIGJDDKD.DLBIDGIGDLJ;
		uint num = JJMOIGJDDKD.OCDBEMKEIPD;
		if (num != 0)
		{
			iPHIGCPAMGO = 250061;
		}
		uint num2 = dFCCBHAKAFM.JJDBINEHHEK;
		string text = "";
		text = ((num == 0) ? string.Format(HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO), BANJPIKAJNF.MOLMKCBPIAH.EFBNCCHMFCE, num2) : string.Format(HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO), BANJPIKAJNF.MOLMKCBPIAH.EFBNCCHMFCE, num2, num));
		EFAOABPGIJN.text = text;
	}

	public PPBLPOHELCD OGNDOILIJIK(uint DJNFPLOFLIE)
	{
		for (int i = 0; i < NPFPOGHDAFD.Count; i++)
		{
			PPBLPOHELCD pPBLPOHELCD = NPFPOGHDAFD.get_Item(i);
			if (pPBLPOHELCD.NJAPFKJDJBP == DJNFPLOFLIE)
			{
				return pPBLPOHELCD;
			}
		}
		return null;
	}

	public bool JNMHCDPBFNM()
	{
		return IIHKJLGGLFO != null;
	}

	public string LNABHCKBNJK()
	{
		if (PGFMLBJDFII != null)
		{
			if (PGFMLBJDFII.JNKJGPLPKNN != null)
			{
				_ = PGFMLBJDFII.JNKJGPLPKNN.EFBNCCHMFCE;
			}
			_ = PGFMLBJDFII.BJHIGAPDGBP;
		}
		return AGIJELEGHFM(PGFMLBJDFII.BJHIGAPDGBP);
	}

	public bool HCOPEFAKIHL(int DNPIFDNNCFN)
	{
		if (AODHMFGGAJN == null)
		{
			return false;
		}
		return CCLIEPEBJPB.HCOPEFAKIHL(AODHMFGGAJN.NOIONHMEMJM, DNPIFDNNCFN);
	}

	public int GFOIEGPOKOJ()
	{
		if (OHGOENDCKKI == 0L)
		{
			return -1;
		}
		CCLIEPEBJPB cCLIEPEBJPB = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(OHGOENDCKKI);
		for (int i = 0; i < cCLIEPEBJPB.BNNAFAOJJNA.Count; i++)
		{
			PACDLCIAFCK pACDLCIAFCK = cCLIEPEBJPB.BNNAFAOJJNA.get_Item(i);
			if (pACDLCIAFCK == null)
			{
				return -1;
			}
			if (pACDLCIAFCK.IHCHOJFOAAJ == IHCHOJFOAAJ)
			{
				return i;
			}
		}
		return -1;
	}

	public void BHNNJKNINPM(int DNPIFDNNCFN, bool FMDHHEJLPML)
	{
		if (AODHMFGGAJN != null)
		{
			AODHMFGGAJN.NOIONHMEMJM = CCLIEPEBJPB.BHNNJKNINPM(AODHMFGGAJN.NOIONHMEMJM, DNPIFDNNCFN, FMDHHEJLPML);
		}
	}

	public bool GMJKEHIAFJO()
	{
		if (!ODLNLKOMFGH)
		{
			return false;
		}
		return MBGBDDJIKJC;
	}

	public static bool FAAAIHNJPFF(Text EFAOABPGIJN, Text FMJJMJLKOPC, MNBCNOONEKO BANJPIKAJNF, PACDLCIAFCK JJMOIGJDDKD, CCLIEPEBJPB GCJKPDLBMCJ = null)
	{
		string arg = BANJPIKAJNF.MOLMKCBPIAH.EFBNCCHMFCE;
		int num = (int)JJMOIGJDDKD.KOIOLDADPKJ();
		int num2 = 1;
		if (GCJKPDLBMCJ != null)
		{
			num2 = GCJKPDLBMCJ.JPIBJKEFJNL(JJMOIGJDDKD.CDLJAPOLIKM);
		}
		else if (JJMOIGJDDKD.OHGOENDCKKI != 0L)
		{
			GCJKPDLBMCJ = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(JJMOIGJDDKD.OHGOENDCKKI);
			num2 = GCJKPDLBMCJ.JPIBJKEFJNL(JJMOIGJDDKD.CDLJAPOLIKM);
		}
		string text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(220080), arg, num);
		string text2 = num2 + "/" + num;
		if (null != FMJJMJLKOPC)
		{
			FMJJMJLKOPC.text = text2;
		}
		EFAOABPGIJN.text = text;
		return num2 >= num;
	}

	public bool KNIPKDEBKHL()
	{
		if (!NADDEBBNLNK())
		{
			return false;
		}
		return PGCDLFJOLEL.OOCOIBFDPPE("_ModRefine_") == 0;
	}

	public uint KOIOLDADPKJ()
	{
		if (LIBJHDKCLGM.AOILIMPLLND != 3)
		{
			return 0u;
		}
		return KOIOLDADPKJ(MIBLFMDCFPJ);
	}

	public int KGHKBDAGJMG()
	{
		if (OHGOENDCKKI == 0L)
		{
			return 0;
		}
		CCLIEPEBJPB cCLIEPEBJPB = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(OHGOENDCKKI);
		for (int i = 0; i < cCLIEPEBJPB.BNNAFAOJJNA.Count; i++)
		{
			PACDLCIAFCK pACDLCIAFCK = cCLIEPEBJPB.BNNAFAOJJNA.get_Item(i);
			if (pACDLCIAFCK != null && IHCHOJFOAAJ == pACDLCIAFCK.IHCHOJFOAAJ)
			{
				return i + 1;
			}
		}
		return 0;
	}

	public bool NADDEBBNLNK()
	{
		return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.ModRefine);
	}

	private void OJEDENNGGGC()
	{
		GCDKFAMOEHC dataById = LKPKEOCIFAI.IPCNMANOBCN.GetDataById(LLHOLOLDGHL);
		KFFLBPJKACP = new MapField<DOJMNCEFIOO, uint>();
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			JABCDJKIELN dataById2 = LKPKEOCIFAI.DCMMHACCECN.GetDataById(item);
			DOJMNCEFIOO key = HOMJKCMHFCE.JPIJOIMLAHE(((DevelopProperty)Enum.ToObject(value: dataById2.IBMBLHCKKJI, enumType: typeof(DevelopProperty))).OCIGKCMKFJN());
			foreach (KeyValuePair<uint, uint> item2 in dataById2.IMBDBDFDNLH)
			{
				if (item2.Key == MBDPPAICIIA)
				{
					uint value = item2.Value;
					KFFLBPJKACP.Add(key, value);
					break;
				}
			}
		}
	}

	public bool GOGAFHBGGAO()
	{
		if (!NADDEBBNLNK())
		{
			return false;
		}
		if (DBJAPJGPCKD == 0)
		{
			return false;
		}
		if (NPFPOGHDAFD.Count == 0)
		{
			return false;
		}
		foreach (PPBLPOHELCD item in NPFPOGHDAFD)
		{
			if (item.BJCIDJFDBED < 1000)
			{
				return false;
			}
		}
		return true;
	}

	public static int BIHDDJBJOEM(PACDLCIAFCK JJMOIGJDDKD, Transform OJEBGDAMEPG, Transform DDOPNAPOLMD = null)
	{
		if (null == DDOPNAPOLMD)
		{
			DDOPNAPOLMD = OJEBGDAMEPG.GetChild(0);
		}
		HOOKCBGHHLC hOOKCBGHHLC = JJMOIGJDDKD.BMFNAGIGJPI;
		_ = JJMOIGJDDKD.FILHAICHNNC;
		uint num = JJMOIGJDDKD.BLAFKKOIBNC;
		bool num2 = hOOKCBGHHLC != null;
		int num3 = ((num != 0) ? 1 : 0);
		int num4 = (num2 ? 1 : 0) + num3;
		if (num4 == 0)
		{
			OJEBGDAMEPG.gameObject.SetActive(value: false);
		}
		else
		{
			OJEBGDAMEPG.gameObject.SetActive(value: true);
			for (int i = 0; i < OJEBGDAMEPG.childCount; i++)
			{
				OJEBGDAMEPG.GetChild(i).gameObject.SetActive(value: false);
			}
			int num5 = 0;
			if (num != 0)
			{
				Transform transform = null;
				transform = ((num5 >= OJEBGDAMEPG.childCount + num5) ? UnityEngine.Object.Instantiate(DDOPNAPOLMD, OJEBGDAMEPG, worldPositionStays: false) : OJEBGDAMEPG.GetChild(num5));
				transform.gameObject.SetActive(value: true);
				string format = HOMJKCMHFCE.OEFJKLGKDEC(250056);
				LCPAPHBJNND(transform, string.Format(format, num));
				num5++;
			}
			if (hOOKCBGHHLC != null)
			{
				Transform transform2 = null;
				transform2 = ((num5 >= OJEBGDAMEPG.childCount) ? UnityEngine.Object.Instantiate(DDOPNAPOLMD, OJEBGDAMEPG, worldPositionStays: false) : OJEBGDAMEPG.GetChild(num5));
				transform2.gameObject.SetActive(value: true);
				LCPAPHBJNND(transform2, JPKBLHJDOAI.MEKONCAOKFG(hOOKCBGHHLC.JNKJGPLPKNN), hOOKCBGHHLC.JJDBINEHHEK);
				num5++;
			}
		}
		return num4;
	}

	public void JCNCLFBEMBI()
	{
		BNKLBBOHALA();
		List<PPBLPOHELCD> list = new List<PPBLPOHELCD>();
		byte[] array = new byte[8];
		for (int i = 0; i < 8; i++)
		{
			array[i] = (byte)(AODHMFGGAJN.MGCIMBFOPEC >> i * 8);
		}
		int[] array2 = new int[4];
		int[] array3 = new int[4];
		bool[] array4 = new bool[4];
		int[] array5 = new int[4];
		for (int j = 0; j < 4; j++)
		{
			ulong num = AODHMFGGAJN.MGCIMBFOPEC >> j * 16;
			array2[j] = (int)((num >> 8) & 0xFF);
			array3[j] = (int)(num & 0xFF);
			if (NFDCIHDLHFI)
			{
				ulong num2 = AODHMFGGAJN.IELALKMFKPN >> j * 16;
				array5[j] = (int)(num2 & 0xFFF);
				array4[j] = ((num2 >> 12) & 1) == 1;
			}
			else
			{
				array5[j] = 0;
				array4[j] = false;
			}
		}
		FILHAICHNNC = new List<PPBLPOHELCD>();
		for (int k = 0; k < 4; k++)
		{
			if (array[k * 2] == 0)
			{
				continue;
			}
			PPBLPOHELCD pPBLPOHELCD = new PPBLPOHELCD(LIBJHDKCLGM.HPICMCINAHB, NMDMANBKPAN: true, CCHKHABFNNM, k, array2[k], array3[k], array4[k], array5[k]);
			list.Add(pPBLPOHELCD);
			pPBLPOHELCD.GONMKLJGFHI();
			if (NFDCIHDLHFI)
			{
				PPBLPOHELCD pPBLPOHELCD2 = pPBLPOHELCD.HKDNAMMGMDH();
				if (pPBLPOHELCD2 != null)
				{
					FILHAICHNNC.Add(pPBLPOHELCD2);
				}
			}
		}
		FILHAICHNNC = ((IEnumerable<PPBLPOHELCD>)FILHAICHNNC).OrderBy((Func<PPBLPOHELCD, uint>)((PPBLPOHELCD d) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEC*/;
		})).ToList();
		list = JNILIIFEFMG(list);
		NPFPOGHDAFD.AddRange(list);
		ENMAPBCHELL = true;
		foreach (PPBLPOHELCD item in NPFPOGHDAFD)
		{
			if (!item.PGDDEDIDEAF)
			{
				ENMAPBCHELL = false;
				break;
			}
		}
	}

	public static void LENPMNLPDAK(Transform OIAPNLFMIFI, PPBLPOHELCD EFGGJLCAEDO, PACDLCIAFCK JJMOIGJDDKD = null)
	{
		LuaBindingNew component = OIAPNLFMIFI.GetComponent<LuaBindingNew>();
		Text aAKDAINNPBB = component.JOKJKBCBJAG("mTextFit_ProficiencyDescribe") as Text;
		Transform transform = component.JOKJKBCBJAG("mTrans_VolumeIcon") as Transform;
		Transform aAKDAINNPBB2 = component.JOKJKBCBJAG("mTrans_NumRight") as Transform;
		Text text = component.JOKJKBCBJAG("mText_NumBefore") as Text;
		Text text2 = component.JOKJKBCBJAG("mText_NumNow") as Text;
		Transform aAKDAINNPBB3 = component.JOKJKBCBJAG("mTrans_Down") as Transform;
		Transform aAKDAINNPBB4 = component.JOKJKBCBJAG("mTrans_Up") as Transform;
		Image image = component.JOKJKBCBJAG("mImg_Arrow") as Image;
		string format = HOMJKCMHFCE.OEFJKLGKDEC(220079);
		PPBLPOHELCD pPBLPOHELCD = null;
		int num = 0;
		if (JJMOIGJDDKD != null)
		{
			pPBLPOHELCD = JJMOIGJDDKD.OGNDOILIJIK(EFGGJLCAEDO.NJAPFKJDJBP);
			if (pPBLPOHELCD != null)
			{
				num = pPBLPOHELCD.BJCIDJFDBED;
			}
		}
		aAKDAINNPBB.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (num != 0)
		{
			aAKDAINNPBB2.KJKHOEOBEPE(JLDANEKNAAH: true);
			aAKDAINNPBB3.KJKHOEOBEPE(JLDANEKNAAH: true);
			aAKDAINNPBB4.KJKHOEOBEPE(JLDANEKNAAH: true);
			text.KJKHOEOBEPE(JLDANEKNAAH: true);
			text2.KJKHOEOBEPE(JLDANEKNAAH: true);
			image.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (pPBLPOHELCD != null)
			{
				if (text != null)
				{
					text.text = string.Format(format, EFGGJLCAEDO.HOPJAANEKAM.JNBNDPLPCHO.EFBNCCHMFCE, pPBLPOHELCD.BJCIDJFDBED / 10);
				}
				string fIKLEEAPNAC;
				if (pPBLPOHELCD.BJCIDJFDBED < EFGGJLCAEDO.BJCIDJFDBED)
				{
					fIKLEEAPNAC = "00b77d";
				}
				else
				{
					fIKLEEAPNAC = ((pPBLPOHELCD.BJCIDJFDBED != EFGGJLCAEDO.BJCIDJFDBED) ? "cf473e" : "efefef");
				}
				Color color = BJELBPNBMGF.JPDCCPKBBJJ(fIKLEEAPNAC);
				if (EFGGJLCAEDO.IKFFICPOOHM)
				{
					if (text2 != null)
					{
						text2.text = HOMJKCMHFCE.OEFJKLGKDEC(310100, EFGGJLCAEDO.BJCIDJFDBED / 10);
					}
				}
				else if (text2 != null)
				{
					text2.text = EFGGJLCAEDO.BJCIDJFDBED / 10 + "%";
				}
				if (text2 != null)
				{
					text2.color = color;
				}
				if (image != null)
				{
					image.color = color;
				}
				aAKDAINNPBB3.KJKHOEOBEPE(pPBLPOHELCD.BJCIDJFDBED > EFGGJLCAEDO.BJCIDJFDBED);
				aAKDAINNPBB4.KJKHOEOBEPE(pPBLPOHELCD.BJCIDJFDBED < EFGGJLCAEDO.BJCIDJFDBED);
			}
		}
		else
		{
			text.KJKHOEOBEPE(JLDANEKNAAH: true);
			text2.KJKHOEOBEPE(JLDANEKNAAH: false);
			image.KJKHOEOBEPE(JLDANEKNAAH: false);
			aAKDAINNPBB2.KJKHOEOBEPE(JLDANEKNAAH: true);
			aAKDAINNPBB3.KJKHOEOBEPE(JLDANEKNAAH: false);
			aAKDAINNPBB4.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (EFGGJLCAEDO.IKFFICPOOHM && MJLJHNANJEM)
			{
				format = HOMJKCMHFCE.OEFJKLGKDEC(310082);
			}
			string text3 = string.Format(format, EFGGJLCAEDO.HOPJAANEKAM.JNBNDPLPCHO.EFBNCCHMFCE, EFGGJLCAEDO.BJCIDJFDBED / 10);
			if (text != null)
			{
				text.text = text3;
			}
		}
		if (transform != null)
		{
			transform.parent.gameObject.SetActive(value: false);
		}
	}

	public bool KHPKFLGFBFA()
	{
		if ((JJDBINEHHEK < LOCPFFJHBNF || LOCPFFJHBNF <= 1) && GOLBJICPKEE == 0 && !OCPCPAPOHFG)
		{
			return DBJAPJGPCKD == 0;
		}
		return false;
	}

	public uint LHOGHHCIHGC()
	{
		return LIBJHDKCLGM.GOLBJICPKEE;
	}
}
