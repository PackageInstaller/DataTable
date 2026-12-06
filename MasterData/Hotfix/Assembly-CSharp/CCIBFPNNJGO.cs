using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using MiniGames.Chess;
using UnityEngine;

public class CCIBFPNNJGO : Singleton<CCIBFPNNJGO>
{
	public class OAIGFPLBEKE
	{
		public uint MHNEDBJJAJC;

		public uint LMPKNNDBFFF;

		public uint LJENNBJADCK;

		public OAIGFPLBEKE()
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

	public class JAEFDMOMMIK
	{
		private List<OAIGFPLBEKE> BNLAKMLGKAB = new List<OAIGFPLBEKE>();

		public uint DEGGDILNMHF;

		public OAIGFPLBEKE CPJMOMGIBNN(float DFHELIOJNOA)
		{
			for (int num = BNLAKMLGKAB.Count - 1; num >= 0; num--)
			{
				if (DFHELIOJNOA > (float)BNLAKMLGKAB.get_Item(num).LMPKNNDBFFF)
				{
					OAIGFPLBEKE result = BNLAKMLGKAB.get_Item(num);
					BNLAKMLGKAB.RemoveAt(num);
					return result;
				}
			}
			return null;
		}

		public float JINCHFDIJFM()
		{
			float num = float.MaxValue;
			foreach (OAIGFPLBEKE item in BNLAKMLGKAB)
			{
				if ((float)item.LMPKNNDBFFF < num)
				{
					num = item.LMPKNNDBFFF;
				}
			}
			return num;
		}

		public uint DJBCDMFPOMG()
		{
			return (uint)BNLAKMLGKAB.Count;
		}

		public void NKKLOJELDPA(uint DEGGDILNMHF)
		{
			this.DEGGDILNMHF = DEGGDILNMHF;
			BNLAKMLGKAB.Clear();
			APGGICGMPKM dataById = LKPKEOCIFAI.DDCDCOBBGPD.GetDataById(DEGGDILNMHF);
			for (uint num = dataById.ACFFDNHHDGH; num < dataById.EIDLLAIHCCC; num += dataById.FIKGBNBAOAI)
			{
				BNLAKMLGKAB.Add(new OAIGFPLBEKE
				{
					MHNEDBJJAJC = dataById.LMCLLHKLKJH,
					LMPKNNDBFFF = num,
					LJENNBJADCK = (uint)(dataById.HNBPEIIKILJ + dataById.DGCCOJJENLL * BNLAKMLGKAB.Count)
				});
			}
		}
	}

	[CompilerGenerated]
	private sealed class EOLIIGAJPGK
	{
		public uint configId;

		internal bool JLGCEOCFBKF(EGAEFMHBKFJ x)
		{
			return x.IMMJDDPMPDO == configId;
		}

		public EOLIIGAJPGK()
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
	private sealed class AMGOJKECGJP
	{
		public HashSet<OFDDBOLHJPB> executed;

		internal bool EDCEEPCAFDP(OFDDBOLHJPB item)
		{
			return executed.Contains(item);
		}

		public AMGOJKECGJP()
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
	private sealed class LOJILDGBGDG
	{
		public OFDDBOLHJPB args;

		public LOJILDGBGDG()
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

		internal bool LODBDEMFMGI(OFDDBOLHJPB r)
		{
			return r.BBDOHCJJNOP == args.BBDOHCJJNOP;
		}
	}

	[CompilerGenerated]
	private sealed class LCLBNLLLECN
	{
		public MIDCHPOCOAJ source;

		public KACFPMJMCIL resultData;

		public OFDDBOLHJPB args;

		public CCIBFPNNJGO _003C_003E4__this;

		public MDOOOEFIHNC mainTarget;

		internal void AKMNBKAMGEE()
		{
			_003C_003E4__this.CJDLNGMFAAJ(mainTarget, args);
		}

		public LCLBNLLLECN()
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

		internal void KHOIHMJFLDI(MDOOOEFIHNC tar, Action callback)
		{
			double num = DLPLGNHPJKE.OBMBLPHCNOB(source, tar, resultData.DJBFJOBJEHN);
			if ((double)DLPLGNHPJKE.IKGGLHFGFJJ() <= num)
			{
				if (ChessDebug.DBGPrintResult)
				{
					LoggerHelper.Info($"[ChessResult] ResultId=[{args.GDCJCGOHAHK}] <color=#ee82ee> 开始触发 </color>");
				}
				callback?.Invoke();
			}
		}
	}

	[CompilerGenerated]
	private sealed class IHDNHGECCAM
	{
		public AKJAHNFLLBL tile;

		public LCLBNLLLECN CS_0024_003C_003E8__locals1;

		public IHDNHGECCAM()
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

		internal void PEGCPINNDFI()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.OIHADPFFANH(tile, CS_0024_003C_003E8__locals1.args);
		}
	}

	[CompilerGenerated]
	private sealed class EPNKAHIJMEM
	{
		public MDOOOEFIHNC triggerEntity;

		public MIDCHPOCOAJ source;

		public EPNKAHIJMEM()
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
	private sealed class PEBOLIOKLAC
	{
		public int sortType;

		public string[] sortPara;

		public EPNKAHIJMEM CS_0024_003C_003E8__locals1;

		public PEBOLIOKLAC()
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

		internal int AGIJEMDLKLL(MIDCHPOCOAJ a, MIDCHPOCOAJ b)
		{
			if (sortType == 0)
			{
				uint fJIEFLGFHPN = 0u;
				if (CS_0024_003C_003E8__locals1.triggerEntity is AKJAHNFLLBL)
				{
					fJIEFLGFHPN = ((AKJAHNFLLBL)CS_0024_003C_003E8__locals1.triggerEntity).JJHIEGJDPCP;
				}
				if (CS_0024_003C_003E8__locals1.triggerEntity is MIDCHPOCOAJ)
				{
					fJIEFLGFHPN = ((MIDCHPOCOAJ)CS_0024_003C_003E8__locals1.triggerEntity).KPPMGLIFBPL;
				}
				uint value = DLPLGNHPJKE.NDBEAIKIAEE(fJIEFLGFHPN, a.KPPMGLIFBPL);
				uint value2 = DLPLGNHPJKE.NDBEAIKIAEE(fJIEFLGFHPN, b.KPPMGLIFBPL);
				if (int.Parse(sortPara[1]) == 0)
				{
					return value.CompareTo(value2);
				}
				return value2.CompareTo(value);
			}
			double value3 = DLPLGNHPJKE.OBMBLPHCNOB(CS_0024_003C_003E8__locals1.source, a, sortPara[1]);
			double value4 = DLPLGNHPJKE.OBMBLPHCNOB(CS_0024_003C_003E8__locals1.source, b, sortPara[1]);
			if (int.Parse(sortPara[2]) == 0)
			{
				return value3.CompareTo(value4);
			}
			return value4.CompareTo(value3);
		}
	}

	public static ALCDBCBMEFF DPHOOGGCOIN = ALCDBCBMEFF.M33;

	public static uint JBNLGMDCFFI;

	private Dictionary<string, GameObject> GLODMCDGCKJ = new Dictionary<string, GameObject>();

	public PCEKHDLEJFP GGMJLNAIFOE;

	public bool OHALDBJOACA;

	public bool BJKAKCCOLCG;

	public int BONBECKBIDB;

	public int DDPLLNAMPOL;

	[CompilerGenerated]
	private Action CPLCAJLOMPP__BackingField;

	[CompilerGenerated]
	private float HEHIFKOBGKG__BackingField;

	[CompilerGenerated]
	private uint GELLMOADHAC__BackingField;

	[CompilerGenerated]
	private uint PDGNGKOEJKM__BackingField;

	[CompilerGenerated]
	private uint DJHKFKBACFK__BackingField;

	[CompilerGenerated]
	private uint NNAHNOICDHM__BackingField;

	public Dictionary<uint, uint> BIBLGGIHNHH = new Dictionary<uint, uint>();

	public Dictionary<uint, Dictionary<IDAHHPMGNIM, float>> EGGNKFOJFPF = new Dictionary<uint, Dictionary<IDAHHPMGNIM, float>>();

	public Dictionary<uint, Dictionary<IDAHHPMGNIM, float>> JMKBIEBMPPI = new Dictionary<uint, Dictionary<IDAHHPMGNIM, float>>();

	public global::GDDADAPKHHF<(uint, int)> FKINIBCFMMI = new global::GDDADAPKHHF<(uint, int)>();

	public global::GDDADAPKHHF<(uint, bool)> HGLKJOOCJGI = new global::GDDADAPKHHF<(uint, bool)>();

	private List<NDFEELKFOCD> EMGIPNHBBBH = new List<NDFEELKFOCD>();

	private List<AKJAHNFLLBL> JDONAFKJCAF = new List<AKJAHNFLLBL>();

	private List<LAFMNFPADBK> HNPJGALEOGJ = new List<LAFMNFPADBK>();

	private List<LAFMNFPADBK> LIEILPMPFDP = new List<LAFMNFPADBK>();

	private List<EGAEFMHBKFJ> JBILEKLGBKB = new List<EGAEFMHBKFJ>();

	private List<PMOKMIMLEBF> KKLCEPLMOKJ = new List<PMOKMIMLEBF>();

	private List<MDOOOEFIHNC> DHNIOOICHPG = new List<MDOOOEFIHNC>();

	private List<uint> EIFENHKLGMD = new List<uint>();

	private Dictionary<uint, int> KDCIMFFDCAJ = new Dictionary<uint, int>();

	private const int NPMOPDPAFKG = 100;

	private const int OOJOECNHHMP = 1;

	private int JNHAKGEOAGL;

	private List<OFDDBOLHJPB> CEDHEMIENCD = new List<OFDDBOLHJPB>();

	private readonly HashSet<uint> LBLFIGOOCDH = new HashSet<uint>();

	private static uint NAKCKBEGJFC = 0u;

	public CMLHOIOJBHA PLIAKPIMEOB;

	private List<JAEFDMOMMIK> HPFANOPJIJP = new List<JAEFDMOMMIK>();

	private float GJBEAKCFGBF;

	private uint HPLKMOMLGLJ;

	public static DECNAKOAMAE IAODALOHIHI => LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(JBNLGMDCFFI);

	public Action BEOHINMAMGE
	{
		[CompilerGenerated]
		get
		{
			return CPLCAJLOMPP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CPLCAJLOMPP__BackingField = value;
		}
	}

	public float DDEDNPHENIK
	{
		[CompilerGenerated]
		get
		{
			return HEHIFKOBGKG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HEHIFKOBGKG__BackingField = value;
		}
	}

	public uint IBAIEGLONHO
	{
		[CompilerGenerated]
		get
		{
			return GELLMOADHAC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GELLMOADHAC__BackingField = value;
		}
	}

	public uint NDIFAMGPBKB
	{
		[CompilerGenerated]
		get
		{
			return PDGNGKOEJKM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PDGNGKOEJKM__BackingField = value;
		}
	}

	public uint ONAOMCJOLEL
	{
		[CompilerGenerated]
		get
		{
			return DJHKFKBACFK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DJHKFKBACFK__BackingField = value;
		}
	}

	public uint EJLAHEFIJJG
	{
		[CompilerGenerated]
		get
		{
			return NNAHNOICDHM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NNAHNOICDHM__BackingField = value;
		}
	}

	private void NMBBJDEFKGC(OFDDBOLHJPB FJOHFBDLKDH)
	{
		LOJILDGBGDG CS_0024_003C_003E8__locals8 = new LOJILDGBGDG();
		CS_0024_003C_003E8__locals8.args = FJOHFBDLKDH;
		if (CS_0024_003C_003E8__locals8.args.BBDOHCJJNOP == 0 || !LBLFIGOOCDH.Add(CS_0024_003C_003E8__locals8.args.BBDOHCJJNOP))
		{
			return;
		}
		CEDHEMIENCD.RemoveAll((OFDDBOLHJPB r) => r.BBDOHCJJNOP == CS_0024_003C_003E8__locals8.args.BBDOHCJJNOP);
		if (CS_0024_003C_003E8__locals8.args.FOGGPDJOKBP != null)
		{
			KOHBNEOHIPJ kOHBNEOHIPJ = CS_0024_003C_003E8__locals8.args.FOGGPDJOKBP.HFDJAMHIMAA<KOHBNEOHIPJ>();
			if (kOHBNEOHIPJ != null)
			{
				if (CS_0024_003C_003E8__locals8.args.FOGGPDJOKBP.BHNDPDHFOFL == MIDCHPOCOAJ.IIFMFDHDHHP.Skill)
				{
					kOHBNEOHIPJ.EGADOOBAOPG();
				}
				else
				{
					kOHBNEOHIPJ.FCODPFAGICJ();
				}
			}
		}
		if (ChessDebug.DBGPrintResult)
		{
			LoggerHelper.Info($"[ChessResult] 引导组[{CS_0024_003C_003E8__locals8.args.BBDOHCJJNOP}]被打断，同组剩余引导跳已丢弃");
		}
	}

	public uint AFPOANCIAML()
	{
		return (uint)(PLIAKPIMEOB.HNBPEIIKILJ + IAODALOHIHI.FNGFCBFJOOE + Singleton<IKLGPGLPCHM>.Instance.GGBLFGOOOJE() * IAODALOHIHI.DDPFDFCOGPG);
	}

	public bool CEMKHHGMIKL(uint JJHIEGJDPCP)
	{
		LNAFADIDGAP oHOBGIGFMNL = BINOMJMGJPN(JJHIEGJDPCP).OHOBGIGFMNL;
		if (oHOBGIGFMNL == null)
		{
			return false;
		}
		return oHOBGIGFMNL.OJBAJGOJJJA == 1;
	}

	public AKJAHNFLLBL BINOMJMGJPN(uint JJHIEGJDPCP)
	{
		int num = (int)DLPLGNHPJKE.NDOBNNCLBEG(JJHIEGJDPCP, DPHOOGGCOIN);
		if (num < 1 || num > JDONAFKJCAF.Count)
		{
			return null;
		}
		return JDONAFKJCAF.get_Item(num - 1);
	}

	public void HKDNOKPPHLM()
	{
		GGMJLNAIFOE = PCEKHDLEJFP.Preparing;
		foreach (EGAEFMHBKFJ item in JBILEKLGBKB)
		{
			item.EFOFNHDAKPN();
		}
		foreach (PMOKMIMLEBF item2 in KKLCEPLMOKJ)
		{
			item2.EFOFNHDAKPN();
		}
		foreach (AKJAHNFLLBL item3 in JDONAFKJCAF)
		{
			item3.EFOFNHDAKPN();
		}
		foreach (LAFMNFPADBK item4 in HNPJGALEOGJ)
		{
			item4.EFOFNHDAKPN();
		}
	}

	public List<EGAEFMHBKFJ> EGDAMKAAOEA()
	{
		return JBILEKLGBKB;
	}

	private void KNNKEMNNDBA(MIDCHPOCOAJ IEELGIJIDAL, OFDDBOLHJPB FJOHFBDLKDH)
	{
		MIDCHPOCOAJ fOGGPDJOKBP = FJOHFBDLKDH.FOGGPDJOKBP;
		string[] array = LKPKEOCIFAI.HGAFFOBCBML.GetDataById(FJOHFBDLKDH.GDCJCGOHAHK).MMHPGAHMLCJ.Split(',');
		if (array[0].BGEHJPHGIKO() == 0)
		{
			int jDIOPLGDMBD = array[1].BGEHJPHGIKO();
			int mOOIAKONNFG = (int)DLPLGNHPJKE.OBMBLPHCNOB(fOGGPDJOKBP, IEELGIJIDAL, array[2]);
			IEELGIJIDAL.HFDJAMHIMAA<KOLKCGIIHIP>().PBGBGPNEIGL(jDIOPLGDMBD, mOOIAKONNFG);
			return;
		}
		int lCHEENAAGGA = array[1].BGEHJPHGIKO();
		int num = (int)DLPLGNHPJKE.OBMBLPHCNOB(fOGGPDJOKBP, IEELGIJIDAL, array[2]);
		if (num > 0)
		{
			IEELGIJIDAL.HFDJAMHIMAA<KOLKCGIIHIP>().JPHMAELECHF(lCHEENAAGGA, num);
		}
	}

	private void LAPGNGKIPMI(OFDDBOLHJPB FJOHFBDLKDH)
	{
		KACFPMJMCIL dataById = LKPKEOCIFAI.HGAFFOBCBML.GetDataById(FJOHFBDLKDH.GDCJCGOHAHK);
		if (dataById == null || dataById.PLDNADKNAIA != 0)
		{
			return;
		}
		string[] array = dataById.MMHPGAHMLCJ.Split(',');
		if (array.Length < 5)
		{
			return;
		}
		float num = array[3].PEJFEFKAJNC();
		int num2 = array[4].BGEHJPHGIKO();
		if (num <= 0f || num2 <= 0)
		{
			return;
		}
		for (int i = 0; i < num2; i++)
		{
			if (DLPLGNHPJKE.IKGGLHFGFJJ() > num)
			{
				break;
			}
			MPJFKLJFAMG(FJOHFBDLKDH);
		}
	}

	private void PJGBOMNNKAJ(MIDCHPOCOAJ IEELGIJIDAL, OFDDBOLHJPB FJOHFBDLKDH)
	{
		if (IEELGIJIDAL == null)
		{
			return;
		}
		if (ChessDebug.DBGPrintResult)
		{
			LoggerHelper.Info($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#66ccff> 开始造成伤害 </color>");
		}
		MIDCHPOCOAJ fOGGPDJOKBP = FJOHFBDLKDH.FOGGPDJOKBP;
		double num = 0.0;
		string[] array = LKPKEOCIFAI.HGAFFOBCBML.GetDataById(FJOHFBDLKDH.GDCJCGOHAHK).MMHPGAHMLCJ.Split(',');
		double num2 = DLPLGNHPJKE.OBMBLPHCNOB(fOGGPDJOKBP, IEELGIJIDAL, array[0]);
		bool flag = array[1].BGEHJPHGIKO() == 1;
		int num3 = array[2].BGEHJPHGIKO();
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = FJOHFBDLKDH.FOGGPDJOKBP == IEELGIJIDAL;
		num = num2;
		fOGGPDJOKBP?.HFDJAMHIMAA<KOLKCGIIHIP>()?.KNDBDCBBPOH(16, new FDCMMMEJFPM(ICNBOCJADDK.BeforeDamage, null, new List<object> { IEELGIJIDAL }));
		IEELGIJIDAL?.HFDJAMHIMAA<KOLKCGIIHIP>()?.KNDBDCBBPOH(17);
		if (ChessDebug.DBGPrintResult)
		{
			LoggerHelper.Info($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#ee82ee> |--基础伤害值 [{num}]");
		}
		flag = flag && num3 != 3 && !flag4;
		if (ChessDebug.DBGPrintResult)
		{
			LoggerHelper.Info($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#ee82ee> |--检查是否可暴击，参数:canCrit[{flag}],");
		}
		if (flag)
		{
			float num4 = fOGGPDJOKBP.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Crit);
			float num5 = fOGGPDJOKBP.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Crit_mult);
			flag2 = DLPLGNHPJKE.MOLNBGJGIPN(num4);
			if (ChessDebug.DBGPrintResult)
			{
				LoggerHelper.Info($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#ee82ee> |--开始计算暴击，参数:暴击率[{num4}],暴击伤害[{num5}],此次是否暴击[{flag2}]");
			}
			if (flag2)
			{
				num *= (double)num5;
				Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnBuffTriggerCond, null, new FDCMMMEJFPM(ICNBOCJADDK.OnCritCount, FJOHFBDLKDH.LPLLFOCGIBE.Select((LDFCDLCBJGF e) => (int)e).ToList(), new List<object> { fOGGPDJOKBP }));
			}
		}
		if (ChessDebug.DBGPrintResult)
		{
			LoggerHelper.Info($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#ee82ee> |--暴击计算完成，当前伤害值 = [{num}]");
		}
		double num6 = 1.0;
		double num7 = 0.0;
		double num8 = 0.0;
		if (!flag4)
		{
			switch (num3)
			{
			case 0:
				num7 = ((double?)fOGGPDJOKBP?.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Basic_Damage)) ?? num7;
				break;
			case 1:
				num7 = ((double?)fOGGPDJOKBP?.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Special_Damage)) ?? num7;
				break;
			case 2:
				num7 = ((double?)fOGGPDJOKBP?.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.True_Damage)) ?? num7;
				break;
			}
			switch (num3)
			{
			case 0:
				num8 = ((double?)IEELGIJIDAL?.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Basic_BeDamaged)) ?? num8;
				break;
			case 1:
				num8 = ((double?)IEELGIJIDAL?.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Special_BeDamaged)) ?? num8;
				break;
			case 2:
				num8 = ((double?)IEELGIJIDAL?.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.True_BeDamaged)) ?? num8;
				break;
			}
			num6 += num7 + num8;
			if (num6 < 0.0)
			{
				if (ChessDebug.DBGPrintResult)
				{
					LoggerHelper.Info($"[ChessResult-ERROR] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#ee0000> |--Factor <= 0! </color>");
				}
				num6 = 0.0;
			}
			float num9 = fOGGPDJOKBP?.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.All_Damage) ?? 0f;
			float num10 = IEELGIJIDAL?.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.All_BeDamaged) ?? 0f;
			float num11 = 1f + num9 + num10;
			if (num11 < 0f)
			{
				if (ChessDebug.DBGPrintResult)
				{
					LoggerHelper.Info($"[ChessResult-ERROR] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#ee0000> |--allFactor <= 0! </color>");
				}
				num11 = 0f;
			}
			num = num * num6 * (double)num11;
			if (ChessDebug.DBGPrintResult)
			{
				LoggerHelper.Info($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#ee82ee> |--target 增伤加成[Src:{num7}][Tar:{num8}][All:(src:{num9})(tar:{num10})]");
			}
			float num12 = fOGGPDJOKBP?.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Damage_Increase) ?? 0f;
			double num13 = Singleton<IKLGPGLPCHM>.Instance.KLHCLMLMAKD(fOGGPDJOKBP?.IMMJDDPMPDO ?? 0);
			num *= (double)(1f + num12) + num13;
			if (ChessDebug.DBGPrintResult)
			{
				LoggerHelper.Info($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#ee82ee> |--target 卡牌提供的增伤加成[局内cardFactor:{num12}//局外outerFactor:{num13}] 计算完成，当前伤害值 = [{num}]");
			}
		}
		num = Math.Max(0.0, num);
		float num14 = IEELGIJIDAL?.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Hp) ?? 0f;
		float num15 = IEELGIJIDAL?.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Shield) ?? 0f;
		if (IEELGIJIDAL != null && IEELGIJIDAL.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Immune) > 0f)
		{
			num = 0.0;
			flag3 = true;
			if (ChessDebug.DBGPrintResult)
			{
				LoggerHelper.Info($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#ee82ee> |--对象无敌，伤害值 = [{num}]");
			}
		}
		double num16 = Math.Min(num, num14 + num15);
		if (num >= (double)(num14 + num15))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnBuffTriggerCond, null, new FDCMMMEJFPM(ICNBOCJADDK.OnDeadlyDamageTaking, null, new List<object> { IEELGIJIDAL }));
		}
		if (ChessDebug.DBGPrintResult)
		{
			LoggerHelper.Info($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#ee0000> 伤害 result 计算完成, [{fOGGPDJOKBP?.IIHMKDNGOAA?.name}] 将对 [{IEELGIJIDAL?.IIHMKDNGOAA?.name}] 造成 [<color=#ffff00>{num}</color>(=>{num16})] 点伤害 </color>.");
		}
		IEELGIJIDAL.HFDJAMHIMAA<CEPLGABIMLC>().IEPOHNAOPPK(0f - (float)num16, out var EKADGAJJJEE, out var DBPJDPLDJEA, fOGGPDJOKBP, FJOHFBDLKDH.GDCJCGOHAHK, FJOHFBDLKDH.LPLLFOCGIBE?.Contains(LDFCDLCBJGF.Passive) ?? false);
		if (!flag4)
		{
			fOGGPDJOKBP?.HFDJAMHIMAA<MFIAHBGKBOD>()?.NGJIFGOGMGM((float)num);
			IEELGIJIDAL?.HFDJAMHIMAA<MFIAHBGKBOD>()?.MPKHIALFCKA(EKADGAJJJEE);
			IEELGIJIDAL?.HFDJAMHIMAA<MFIAHBGKBOD>()?.MPKHIALFCKA(DBPJDPLDJEA);
		}
		if (flag3)
		{
			DLPLGNHPJKE.CEANNFDIDEK(IEELGIJIDAL, HOMJKCMHFCE.OEFJKLGKDEC(660098), OLCOOAIMEIK.Immunity);
		}
		else
		{
			OLCOOAIMEIK lACLPHACEFM = (flag2 ? OLCOOAIMEIK.Critical : (num3 switch
			{
				0 => OLCOOAIMEIK.Normal, 
				1 => OLCOOAIMEIK.Fx, 
				2 => OLCOOAIMEIK.Real, 
				_ => OLCOOAIMEIK.Normal, 
			}));
			string fCMKJABEDAA = Math.Ceiling(num).ToString();
			DLPLGNHPJKE.CEANNFDIDEK(IEELGIJIDAL, fCMKJABEDAA, lACLPHACEFM);
		}
		if (num > 0.0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnDamage, fOGGPDJOKBP, IEELGIJIDAL);
			Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnBuffTriggerCond, null, new FDCMMMEJFPM(ICNBOCJADDK.OnDamageCount, FJOHFBDLKDH.LPLLFOCGIBE.Select((LDFCDLCBJGF e) => (int)e).ToList(), new List<object> { fOGGPDJOKBP }));
			if (EKADGAJJJEE < 0f && IEELGIJIDAL.BHNDPDHFOFL == MIDCHPOCOAJ.IIFMFDHDHHP.Die)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnBuffTriggerCond, null, new FDCMMMEJFPM(ICNBOCJADDK.OnSlayEnemy, null, new List<object> { IEELGIJIDAL, fOGGPDJOKBP }));
			}
		}
	}

	public void LNIKIOFCIKN(uint PAPNJOHELJJ)
	{
		FJKLFBHGKLD();
		GGMJLNAIFOE = PCEKHDLEJFP.Init;
		DNOIKBMDEFH(FBHGKEFNKJO.OnResumeGame, null);
		CMLHOIOJBHA cMLHOIOJBHA = (PLIAKPIMEOB = LKPKEOCIFAI.FMIHJIFBKFO.GetDataById(PAPNJOHELJJ));
		PEBEHOHJLGO dataById = LKPKEOCIFAI.BHOLNJEDLHK.GetDataById(cMLHOIOJBHA.HPFIIAAENEO);
		if (DPHOOGGCOIN == ALCDBCBMEFF.M33 && dataById.BJHIGAPDGBP.Count < 33)
		{
			LoggerHelper.Error($"格子配置数量不足 stage{PAPNJOHELJJ} 使用默认的331001");
			dataById = LKPKEOCIFAI.BHOLNJEDLHK.GetDataById(331001L);
		}
		HPLKMOMLGLJ = 0u;
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			LNAFADIDGAP dataById2 = LKPKEOCIFAI.DPAPLDBFNCO.GetDataById(item);
			if (int.Parse(dataById2.HPFIIAAENEO) <= JDONAFKJCAF.Count)
			{
				JDONAFKJCAF.get_Item(int.Parse(dataById2.HPFIIAAENEO) - 1).IMPHIKGPAIN(dataById2);
			}
		}
		EGGNKFOJFPF.Clear();
		NDFEELKFOCD.FODNPEOBFHG();
		string text = cMLHOIOJBHA.JGIGLDDGCLF;
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split('|');
			List<uint> list = Singleton<IKLGPGLPCHM>.Instance.ABEHPMLHEGP().ToList();
			list.Sort();
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				if (list.Count == 0)
				{
					break;
				}
				string[] array3 = text2.Split(',');
				if (array3.Length == 1 || array3.Length == 2)
				{
					uint iHCHOJFOAAJ = uint.Parse(array3[0]);
					uint num = ((array3.Length == 2) ? uint.Parse(array3[1]) : 0u);
					if (!list.Contains(num))
					{
						num = list.Last();
					}
					list.Remove(num);
					if (Singleton<IKLGPGLPCHM>.Instance.JOOIMBDJMNJ(num) != 0)
					{
						EGAEFMHBKFJ eGAEFMHBKFJ = Singleton<LPPNLNMMMBN>.Instance.GLLIKONOBNF<EGAEFMHBKFJ>(num);
						JBILEKLGBKB.Add(eGAEFMHBKFJ);
						eGAEFMHBKFJ.IKFEKJOELCN(DLPLGNHPJKE.ENAGBDAAGFE(iHCHOJFOAAJ, DPHOOGGCOIN));
						KOHBNEOHIPJ kOHBNEOHIPJ = eGAEFMHBKFJ.HFDJAMHIMAA<KOHBNEOHIPJ>();
						PICCAADLCED pICCAADLCED = eGAEFMHBKFJ.INPCDELNIBI();
						kOHBNEOHIPJ.KLGLDCMIGNL(pICCAADLCED.EABIIIPHOIB, EEDMAIKFGPE.Attack);
						uint num2 = Singleton<IKLGPGLPCHM>.Instance.LPGKJIIEAGP(num);
						kOHBNEOHIPJ.KLGLDCMIGNL(num2, (num2 == pICCAADLCED.EDOPELMMMDO) ? EEDMAIKFGPE.Skill_1 : EEDMAIKFGPE.Skill_2);
						IJOABDLKKCG(num);
					}
				}
				else
				{
					LoggerHelper.Error($"参数个数错误:[{array3.Length}]");
				}
			}
		}
		string text3 = cMLHOIOJBHA.AAJHMPGJCEK;
		if (!string.IsNullOrEmpty(text3))
		{
			string[] array4 = text3.Split('|');
			HPLKMOMLGLJ += (uint)array4.Length;
			string[] array2 = array4;
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array5 = array2[i].Split(',');
				uint iHCHOJFOAAJ2 = uint.Parse(array5[0]);
				uint dEGGDILNMHF = uint.Parse(array5[1]);
				CJKJJNNCEBH(dEGGDILNMHF, DLPLGNHPJKE.ENAGBDAAGFE(iHCHOJFOAAJ2, DPHOOGGCOIN), AFPOANCIAML());
			}
		}
		HPFANOPJIJP.Clear();
		GJBEAKCFGBF = 0f;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.MBDNBGBMPNC.GetDataById(cMLHOIOJBHA.NGMEDAMHPFP, ignoreEmpty: true)?.BJHIGAPDGBP;
		if (repeatedField == null)
		{
			return;
		}
		foreach (uint item2 in repeatedField)
		{
			JAEFDMOMMIK jAEFDMOMMIK = new JAEFDMOMMIK();
			jAEFDMOMMIK.NKKLOJELDPA(item2);
			HPLKMOMLGLJ += jAEFDMOMMIK.DJBCDMFPOMG();
			HPFANOPJIJP.Add(jAEFDMOMMIK);
		}
	}

	public void LKOLLIOIEBI()
	{
		float deltaTime = Time.deltaTime;
		GAFIMPDDAIH(deltaTime);
		if (GGMJLNAIFOE == PCEKHDLEJFP.Gaming)
		{
			KABIGDGHNDA(deltaTime);
		}
		EKJGCKEMCAC();
		if (JNHAKGEOAGL++ >= 1)
		{
			KDCIMFFDCAJ.Clear();
			JNHAKGEOAGL = 0;
		}
	}

	private void BPMHAGAHMAJ(MDOOOEFIHNC IEELGIJIDAL, OFDDBOLHJPB FJOHFBDLKDH)
	{
		if (ChessDebug.DBGPrintResult)
		{
			LoggerHelper.Info($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#66ccff> 准备造成击飞效果 </color>");
		}
		MIDCHPOCOAJ fOGGPDJOKBP = FJOHFBDLKDH.FOGGPDJOKBP;
		string[] array = LKPKEOCIFAI.HGAFFOBCBML.GetDataById(FJOHFBDLKDH.GDCJCGOHAHK).MMHPGAHMLCJ.Split(',');
		if (array.Length < 2)
		{
			LoggerHelper.Error($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] result_parameter 参数不足！");
			return;
		}
		double num = DLPLGNHPJKE.OBMBLPHCNOB(fOGGPDJOKBP, IEELGIJIDAL, array[0]);
		double num2 = DLPLGNHPJKE.OBMBLPHCNOB(fOGGPDJOKBP, IEELGIJIDAL, array[1]);
		if (ChessDebug.DBGPrintResult)
		{
			LoggerHelper.Info($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#ee0000> 击飞参数解析完成, [{fOGGPDJOKBP?.IIHMKDNGOAA?.name}] 将对 [{IEELGIJIDAL?.IIHMKDNGOAA?.name}] 造成 初速度={num},时长={num2} 的击飞 </color>");
		}
		if (!(IEELGIJIDAL is MIDCHPOCOAJ mIDCHPOCOAJ) || !((mIDCHPOCOAJ.HFDJAMHIMAA<CEPLGABIMLC>()?.JOKJKBCBJAG(OAHBCEPFCAL.SuperArmor) ?? 0f) > 0f))
		{
			IEELGIJIDAL?.HFDJAMHIMAA<GFHPAIOHGLI>()?.IOFKJGHJKFE(num, num2);
		}
	}

	private void HEBKJDHGHKJ(MIDCHPOCOAJ IEELGIJIDAL, OFDDBOLHJPB FJOHFBDLKDH)
	{
		MIDCHPOCOAJ fOGGPDJOKBP = FJOHFBDLKDH.FOGGPDJOKBP;
		string[] array = LKPKEOCIFAI.HGAFFOBCBML.GetDataById(FJOHFBDLKDH.GDCJCGOHAHK).MMHPGAHMLCJ.Split(',');
		int num = array[0].BGEHJPHGIKO();
		int mOOIAKONNFG = (int)DLPLGNHPJKE.OBMBLPHCNOB(fOGGPDJOKBP, IEELGIJIDAL, array[1]);
		if (num == 0)
		{
			LoggerHelper.Error($"buff id = 0, 请检查配置:result id=[{FJOHFBDLKDH.GDCJCGOHAHK}]");
		}
		IEELGIJIDAL.HFDJAMHIMAA<KOLKCGIIHIP>().MGENFCLAJHM(num, fOGGPDJOKBP, mOOIAKONNFG, ENEANMHCBIP: false, FJOHFBDLKDH.BBDOHCJJNOP);
	}

	public PMOKMIMLEBF AMDONFLBBNO()
	{
		foreach (PMOKMIMLEBF item in KKLCEPLMOKJ)
		{
			if (item.INPCDELNIBI().PAPJDGEPNMB == 4)
			{
				return item;
			}
		}
		return null;
	}

	private void CJDLNGMFAAJ(MDOOOEFIHNC IEELGIJIDAL, OFDDBOLHJPB FJOHFBDLKDH)
	{
		MIDCHPOCOAJ fOGGPDJOKBP = FJOHFBDLKDH.FOGGPDJOKBP;
		string[] array = LKPKEOCIFAI.HGAFFOBCBML.GetDataById(FJOHFBDLKDH.GDCJCGOHAHK).MMHPGAHMLCJ.Split(',');
		int jDIOPLGDMBD = array[0].BGEHJPHGIKO();
		int mOOIAKONNFG = (int)DLPLGNHPJKE.OBMBLPHCNOB(fOGGPDJOKBP, IEELGIJIDAL, array[1]);
		int num = (int)DLPLGNHPJKE.OBMBLPHCNOB(fOGGPDJOKBP, IEELGIJIDAL, array[2]);
		List<AKJAHNFLLBL> list = new List<AKJAHNFLLBL>();
		AKJAHNFLLBL aKJAHNFLLBL;
		if (IEELGIJIDAL is MIDCHPOCOAJ mIDCHPOCOAJ)
		{
			aKJAHNFLLBL = mIDCHPOCOAJ.GKHFIMHFEOP;
		}
		else
		{
			if (!(IEELGIJIDAL is AKJAHNFLLBL aKJAHNFLLBL2))
			{
				if (ChessDebug.DBGPrintResult)
				{
					LoggerHelper.Info($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] 未知对象类型 Result执行失败");
				}
				return;
			}
			aKJAHNFLLBL = aKJAHNFLLBL2;
		}
		if (num == 0)
		{
			list.Add(aKJAHNFLLBL);
		}
		else
		{
			HashSet<uint> hashSet = new HashSet<uint>();
			DLPLGNHPJKE.MMCNLMIFAOE(aKJAHNFLLBL.JJHIEGJDPCP, num, hashSet);
			foreach (uint item in hashSet)
			{
				list.Add(BINOMJMGJPN(item));
			}
		}
		foreach (AKJAHNFLLBL item2 in list)
		{
			item2.HFDJAMHIMAA<KOLKCGIIHIP>().MGENFCLAJHM(jDIOPLGDMBD, fOGGPDJOKBP, mOOIAKONNFG);
		}
	}

	public List<MIDCHPOCOAJ> BPLAJCNIEDK(MIDCHPOCOAJ IMJEPJKHLDA, uint FKOKEAEMJJB, bool MNABFIDFKBC = false)
	{
		KACFPMJMCIL dataById = LKPKEOCIFAI.HGAFFOBCBML.GetDataById(FKOKEAEMJJB);
		int num = (MNABFIDFKBC ? 9999 : ((int)DLPLGNHPJKE.OBMBLPHCNOB(IMJEPJKHLDA, null, dataById?.FMDDONDECMJ)));
		if (!MNABFIDFKBC)
		{
			num = JBEAHFDLHAI(IMJEPJKHLDA, num);
		}
		List<MIDCHPOCOAJ> list = CLEKGBKPHGK(IMJEPJKHLDA, IMJEPJKHLDA, dataById?.NNFIJGJFDHF ?? 0);
		for (int num2 = list.Count - 1; num2 >= 0; num2--)
		{
			if (DLPLGNHPJKE.NDBEAIKIAEE(IMJEPJKHLDA.KPPMGLIFBPL, list.get_Item(num2).KPPMGLIFBPL) > num)
			{
				list.RemoveAt(num2);
			}
		}
		return list;
	}

	public void OJGBOMBIPDB(OFDDBOLHJPB FJOHFBDLKDH)
	{
		KACFPMJMCIL dataById = LKPKEOCIFAI.HGAFFOBCBML.GetDataById(FJOHFBDLKDH.GDCJCGOHAHK);
		if (dataById == null)
		{
			return;
		}
		if (KDCIMFFDCAJ.TryGetValue(FJOHFBDLKDH.GDCJCGOHAHK, out var value) && value >= 100)
		{
			LoggerHelper.Error($"[ChessResult] ResultId[{FJOHFBDLKDH.GDCJCGOHAHK}] [{1}]帧内执行超过 [{100}] 次！请检查配置");
			LoggerHelper.Error($"[ChessResult] ResultId[{FJOHFBDLKDH.GDCJCGOHAHK}] [{1}]帧内执行超过 [{100}] 次！请检查配置");
			LoggerHelper.Error($"[ChessResult] ResultId[{FJOHFBDLKDH.GDCJCGOHAHK}] [{1}]帧内执行超过 [{100}] 次！请检查配置");
			return;
		}
		KDCIMFFDCAJ.set_Item(FJOHFBDLKDH.GDCJCGOHAHK, value + 1);
		FJOHFBDLKDH.JFEDPPDDLGN = ((FJOHFBDLKDH.KKGEHCPMFDC is MIDCHPOCOAJ mIDCHPOCOAJ) ? mIDCHPOCOAJ.GKHFIMHFEOP : ((AKJAHNFLLBL)FJOHFBDLKDH.KKGEHCPMFDC));
		double num = dataById.FNFLKLCEFGA;
		if (num > 0.0)
		{
			FJOHFBDLKDH.MPGHBLBLGCD = (double)DDEDNPHENIK + num;
			CEDHEMIENCD.Add(FJOHFBDLKDH);
		}
		else
		{
			MPJFKLJFAMG(FJOHFBDLKDH);
			LAPGNGKIPMI(FJOHFBDLKDH);
		}
	}

	public static int JBEAHFDLHAI(MIDCHPOCOAJ IMJEPJKHLDA, int BNLFCPKNLMH)
	{
		CEPLGABIMLC cEPLGABIMLC = IMJEPJKHLDA?.HFDJAMHIMAA<CEPLGABIMLC>();
		if (cEPLGABIMLC == null)
		{
			return BNLFCPKNLMH;
		}
		float num = cEPLGABIMLC.JOKJKBCBJAG(OAHBCEPFCAL.Range_Up);
		float num2 = cEPLGABIMLC.JOKJKBCBJAG(OAHBCEPFCAL.RangeUpDelta);
		return (int)Math.Round((float)BNLFCPKNLMH * (1f + num2) + num);
	}

	public void JMLOLCBJJBI(Action JJKNCOLEFOO)
	{
		BEOHINMAMGE = JJKNCOLEFOO;
	}

	private List<MIDCHPOCOAJ> CLEKGBKPHGK(MIDCHPOCOAJ IMJEPJKHLDA, MDOOOEFIHNC EJKOKIMPEGE, int EKPOIBLAHKO)
	{
		EPNKAHIJMEM ePNKAHIJMEM = new EPNKAHIJMEM();
		ePNKAHIJMEM.triggerEntity = EJKOKIMPEGE;
		ePNKAHIJMEM.source = IMJEPJKHLDA;
		DLCIJELKEBM dataById = LKPKEOCIFAI.KKPOCABKDEG.GetDataById(EKPOIBLAHKO, ignoreEmpty: true);
		List<MIDCHPOCOAJ> list = new List<MIDCHPOCOAJ>();
		if (dataById == null || dataById.NIBPJNFAFLJ == 0)
		{
			if (ePNKAHIJMEM.triggerEntity is MIDCHPOCOAJ item)
			{
				list.Add(item);
			}
			return list;
		}
		if ((dataById.NIBPJNFAFLJ == 2 && ePNKAHIJMEM.source is PMOKMIMLEBF) || (dataById.NIBPJNFAFLJ == 1 && ePNKAHIJMEM.source is EGAEFMHBKFJ))
		{
			foreach (EGAEFMHBKFJ item2 in JBILEKLGBKB)
			{
				list.Add(item2);
			}
		}
		if ((dataById.NIBPJNFAFLJ == 1 && ePNKAHIJMEM.source is PMOKMIMLEBF) || (dataById.NIBPJNFAFLJ == 2 && ePNKAHIJMEM.source is EGAEFMHBKFJ))
		{
			foreach (PMOKMIMLEBF item3 in KKLCEPLMOKJ)
			{
				list.Add(item3);
			}
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			MIDCHPOCOAJ mIDCHPOCOAJ = list.get_Item(num);
			if (mIDCHPOCOAJ.BHNDPDHFOFL == MIDCHPOCOAJ.IIFMFDHDHHP.Die)
			{
				list.RemoveAt(num);
			}
			else
			{
				CEPLGABIMLC cEPLGABIMLC = mIDCHPOCOAJ.HFDJAMHIMAA<CEPLGABIMLC>();
				if (cEPLGABIMLC != null && cEPLGABIMLC.JOKJKBCBJAG(OAHBCEPFCAL.Hide) > 0f)
				{
					list.RemoveAt(num);
				}
			}
		}
		if (!MFOJJCADFLK.FNGCCMMKDEK(dataById.BBIDFCCAKMM))
		{
			string[] array = dataById.BBIDFCCAKMM.Split(',');
			if (array.Length >= 3)
			{
				for (int num2 = list.Count - 1; num2 >= 0; num2--)
				{
					double num3 = DLPLGNHPJKE.OBMBLPHCNOB(ePNKAHIJMEM.source, list.get_Item(num2), array[0]);
					double num4 = DLPLGNHPJKE.OBMBLPHCNOB(ePNKAHIJMEM.source, list.get_Item(num2), array[1]);
					int num5 = int.Parse(array[2]);
					if (num5 == 0 && num4 >= num3)
					{
						list.RemoveAt(num2);
					}
					if (num5 == 1 && num4 > num3)
					{
						list.RemoveAt(num2);
					}
					if (num5 == 2 && num4 != num3)
					{
						list.RemoveAt(num2);
					}
					if (num5 == 3 && num4 < num3)
					{
						list.RemoveAt(num2);
					}
					if (num5 == 4 && num4 <= num3)
					{
						list.RemoveAt(num2);
					}
				}
			}
			else
			{
				LoggerHelper.Error($"索敌配置错误 {EKPOIBLAHKO} 的select需要三个参数");
			}
		}
		if (!MFOJJCADFLK.FNGCCMMKDEK(dataById.HDLBLNMJEIF))
		{
			PEBOLIOKLAC CS_0024_003C_003E8__locals15 = new PEBOLIOKLAC();
			CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1 = ePNKAHIJMEM;
			CS_0024_003C_003E8__locals15.sortPara = dataById.HDLBLNMJEIF.Split(',');
			CS_0024_003C_003E8__locals15.sortType = int.Parse(CS_0024_003C_003E8__locals15.sortPara[0]);
			list.Sort((MIDCHPOCOAJ a, MIDCHPOCOAJ b) =>
			{
				if (CS_0024_003C_003E8__locals15.sortType == 0)
				{
					uint fJIEFLGFHPN = 0u;
					if (CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.triggerEntity is AKJAHNFLLBL)
					{
						fJIEFLGFHPN = ((AKJAHNFLLBL)CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.triggerEntity).JJHIEGJDPCP;
					}
					if (CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.triggerEntity is MIDCHPOCOAJ)
					{
						fJIEFLGFHPN = ((MIDCHPOCOAJ)CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.triggerEntity).KPPMGLIFBPL;
					}
					uint value = DLPLGNHPJKE.NDBEAIKIAEE(fJIEFLGFHPN, a.KPPMGLIFBPL);
					uint value2 = DLPLGNHPJKE.NDBEAIKIAEE(fJIEFLGFHPN, b.KPPMGLIFBPL);
					if (int.Parse(CS_0024_003C_003E8__locals15.sortPara[1]) == 0)
					{
						return value.CompareTo(value2);
					}
					return value2.CompareTo(value);
				}
				double value3 = DLPLGNHPJKE.OBMBLPHCNOB(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.source, a, CS_0024_003C_003E8__locals15.sortPara[1]);
				double value4 = DLPLGNHPJKE.OBMBLPHCNOB(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.source, b, CS_0024_003C_003E8__locals15.sortPara[1]);
				return (int.Parse(CS_0024_003C_003E8__locals15.sortPara[2]) == 0) ? value3.CompareTo(value4) : value4.CompareTo(value3);
			});
		}
		return list;
	}

	public void IJOABDLKKCG(uint GLMHFKJLMDP, bool LFOGKGMDJOH = false)
	{
		Dictionary<uint, Dictionary<IDAHHPMGNIM, float>> dictionary = (LFOGKGMDJOH ? JMKBIEBMPPI : EGGNKFOJFPF);
		if (!dictionary.ContainsKey(GLMHFKJLMDP))
		{
			Dictionary<IDAHHPMGNIM, float> dictionary2 = new Dictionary<IDAHHPMGNIM, float>();
			for (int i = 0; i < 4; i++)
			{
				dictionary2.Add((IDAHHPMGNIM)i, 0f);
			}
			dictionary.Add(GLMHFKJLMDP, dictionary2);
		}
	}

	public MIDCHPOCOAJ DDDIEPGEELJ(MIDCHPOCOAJ IMJEPJKHLDA, uint FKOKEAEMJJB, bool MNABFIDFKBC = false)
	{
		List<MIDCHPOCOAJ> list = BPLAJCNIEDK(IMJEPJKHLDA, FKOKEAEMJJB, MNABFIDFKBC);
		if (list.Count <= 0)
		{
			return null;
		}
		return list.get_Item(0);
	}

	public uint GEGBPFNBEPI()
	{
		return HPLKMOMLGLJ;
	}

	public void PGCHCGGFPGA(uint PAPJDGEPNMB, uint IMBDBDFDNLH)
	{
		EJLAHEFIJJG += IMBDBDFDNLH;
		if (!BIBLGGIHNHH.ContainsKey(PAPJDGEPNMB))
		{
			BIBLGGIHNHH.set_Item(PAPJDGEPNMB, 0u);
		}
		BIBLGGIHNHH.get_Item(PAPJDGEPNMB) += IMBDBDFDNLH;
	}

	private void AOGCDOBPAIG(MIDCHPOCOAJ IEELGIJIDAL, OFDDBOLHJPB FJOHFBDLKDH)
	{
		if (ChessDebug.DBGPrintResult)
		{
			LoggerHelper.Info($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#66ccff> 开始治疗 </color>");
		}
		MIDCHPOCOAJ fOGGPDJOKBP = FJOHFBDLKDH.FOGGPDJOKBP;
		double num = 0.0;
		string[] array = LKPKEOCIFAI.HGAFFOBCBML.GetDataById(FJOHFBDLKDH.GDCJCGOHAHK).MMHPGAHMLCJ.Split(',');
		num = DLPLGNHPJKE.OBMBLPHCNOB(fOGGPDJOKBP, IEELGIJIDAL, array[0]);
		Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnBuffTriggerCond, null, new FDCMMMEJFPM(ICNBOCJADDK.HealBefore, null, new List<object> { fOGGPDJOKBP, IEELGIJIDAL }));
		num = Math.Max(0.0, num);
		if (ChessDebug.DBGPrintResult)
		{
			LoggerHelper.Info($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#ee0000> 治疗 result 计算完成, [{fOGGPDJOKBP?.IIHMKDNGOAA?.name}] 将对 [{IEELGIJIDAL?.IIHMKDNGOAA?.name}] 造成 [<color=#ffff00>{num}</color>] 点治愈 </color>.");
		}
		IEELGIJIDAL.HFDJAMHIMAA<CEPLGABIMLC>().IEPOHNAOPPK((float)num, out var EKADGAJJJEE, out var _);
		fOGGPDJOKBP?.HFDJAMHIMAA<MFIAHBGKBOD>()?.JNKIMHMJMMN(EKADGAJJJEE);
		if (num > 0.0)
		{
			OLCOOAIMEIK lACLPHACEFM = OLCOOAIMEIK.Health;
			DLPLGNHPJKE.CEANNFDIDEK(IEELGIJIDAL, Math.Ceiling(num).ToString(), lACLPHACEFM);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnBuffTriggerCond, null, new FDCMMMEJFPM(ICNBOCJADDK.HealAfter, null, new List<object> { fOGGPDJOKBP, IEELGIJIDAL }));
	}

	public List<MIDCHPOCOAJ> DHLPJOAAGFN(MIDCHPOCOAJ IMJEPJKHLDA, MDOOOEFIHNC EJKOKIMPEGE, uint FKOKEAEMJJB)
	{
		KACFPMJMCIL dataById = LKPKEOCIFAI.HGAFFOBCBML.GetDataById(FKOKEAEMJJB);
		List<MIDCHPOCOAJ> list = CLEKGBKPHGK(IMJEPJKHLDA, EJKOKIMPEGE, (int)dataById.LMHECDBDFIA);
		double num = DLPLGNHPJKE.OBMBLPHCNOB(IMJEPJKHLDA, null, dataById.EHDNIIBHCKE);
		num = CGEMHMDNGBH.ECFJNJHLJDG((uint)num, 1f);
		if (EJKOKIMPEGE is MIDCHPOCOAJ mIDCHPOCOAJ && (mIDCHPOCOAJ.BHNDPDHFOFL == MIDCHPOCOAJ.IIFMFDHDHHP.Die || mIDCHPOCOAJ.GKHFIMHFEOP == null))
		{
			if ((double)list.Count > num)
			{
				list.RemoveRange((int)num, list.Count - (int)num);
			}
			return list;
		}
		uint num2 = (uint)DLPLGNHPJKE.OBMBLPHCNOB(IMJEPJKHLDA, EJKOKIMPEGE, dataById.KKLLNAOJDIL);
		for (int num3 = list.Count - 1; num3 >= 0; num3--)
		{
			uint lKPMNNJAEAN = 0u;
			if (EJKOKIMPEGE is AKJAHNFLLBL)
			{
				lKPMNNJAEAN = ((AKJAHNFLLBL)EJKOKIMPEGE).JJHIEGJDPCP;
			}
			if (EJKOKIMPEGE is MIDCHPOCOAJ)
			{
				lKPMNNJAEAN = ((MIDCHPOCOAJ)EJKOKIMPEGE).KPPMGLIFBPL;
			}
			if (DLPLGNHPJKE.NDBEAIKIAEE(list.get_Item(num3).KPPMGLIFBPL, lKPMNNJAEAN) > num2)
			{
				list.RemoveAt(num3);
			}
		}
		if ((double)list.Count > num)
		{
			list.RemoveRange((int)num, list.Count - (int)num);
		}
		return list;
	}

	public uint BMEBOOIKDDM()
	{
		uint num = 0u;
		foreach (PMOKMIMLEBF item in KKLCEPLMOKJ)
		{
			if (item.BHNDPDHFOFL != MIDCHPOCOAJ.IIFMFDHDHHP.Die)
			{
				num++;
			}
		}
		foreach (JAEFDMOMMIK item2 in HPFANOPJIJP)
		{
			num += item2.DJBCDMFPOMG();
		}
		return num;
	}

	public List<PMOKMIMLEBF> NNMAFAKBGFH()
	{
		return KKLCEPLMOKJ;
	}

	private void HAGNBONEENG(MDOOOEFIHNC IEELGIJIDAL, OFDDBOLHJPB FJOHFBDLKDH)
	{
		if (ChessDebug.DBGPrintResult)
		{
			LoggerHelper.Info($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#66ccff> 准备造成击退效果 </color>");
		}
		MIDCHPOCOAJ fOGGPDJOKBP = FJOHFBDLKDH.FOGGPDJOKBP;
		string[] array = LKPKEOCIFAI.HGAFFOBCBML.GetDataById(FJOHFBDLKDH.GDCJCGOHAHK).MMHPGAHMLCJ.Split(',');
		int num = (int)DLPLGNHPJKE.OBMBLPHCNOB(fOGGPDJOKBP, IEELGIJIDAL, array[0]);
		float hDONKAAPFGN = (float)DLPLGNHPJKE.OBMBLPHCNOB(fOGGPDJOKBP, IEELGIJIDAL, array[1]);
		if (ChessDebug.DBGPrintResult)
		{
			LoggerHelper.Info($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#ee0000> 击退参数解析完成, [{fOGGPDJOKBP?.IIHMKDNGOAA?.name}] 将对 [{IEELGIJIDAL?.IIHMKDNGOAA?.name}] 造成 格数={num} 的击退 </color>");
		}
		if (!(IEELGIJIDAL is MIDCHPOCOAJ mIDCHPOCOAJ) || !((mIDCHPOCOAJ.HFDJAMHIMAA<CEPLGABIMLC>()?.JOKJKBCBJAG(OAHBCEPFCAL.SuperArmor) ?? 0f) > 0f))
		{
			ABFHKOIBPPA(fOGGPDJOKBP, IEELGIJIDAL, num, hDONKAAPFGN);
		}
	}

	public void GAFIMPDDAIH(float NALKALKAPFE)
	{
		LIEILPMPFDP.Clear();
		LIEILPMPFDP.AddRange(HNPJGALEOGJ);
		foreach (EGAEFMHBKFJ item4 in JBILEKLGBKB)
		{
			item4.Update(NALKALKAPFE);
		}
		foreach (PMOKMIMLEBF item5 in KKLCEPLMOKJ)
		{
			item5.Update(NALKALKAPFE);
		}
		foreach (AKJAHNFLLBL item6 in JDONAFKJCAF)
		{
			item6.Update(NALKALKAPFE);
		}
		foreach (LAFMNFPADBK item7 in LIEILPMPFDP)
		{
			item7.Update(NALKALKAPFE);
		}
		if (DHNIOOICHPG.Count <= 0)
		{
			return;
		}
		foreach (MDOOOEFIHNC item8 in DHNIOOICHPG)
		{
			if (item8 is EGAEFMHBKFJ item)
			{
				JBILEKLGBKB.Remove(item);
			}
			if (item8 is PMOKMIMLEBF item2)
			{
				KKLCEPLMOKJ.Remove(item2);
			}
			if (item8 is LAFMNFPADBK item3)
			{
				HNPJGALEOGJ.Remove(item3);
			}
			Singleton<LPPNLNMMMBN>.Instance.JLDPLJCDHDO(item8);
		}
		DHNIOOICHPG.Clear();
	}

	public void EGIHJBJBGKO(uint IMBDBDFDNLH)
	{
		IBAIEGLONHO += IMBDBDFDNLH;
	}

	public List<AKJAHNFLLBL> LOPBDEJEINL()
	{
		return JDONAFKJCAF;
	}

	public string MDOFPOHLKAB()
	{
		StringBuilder stringBuilder = new StringBuilder(4096);
		foreach (EGAEFMHBKFJ item in JBILEKLGBKB)
		{
			if (item.BHNDPDHFOFL != MIDCHPOCOAJ.IIFMFDHDHHP.Die)
			{
				item.LFDOPFOJFNM(stringBuilder);
				stringBuilder.AppendLine();
			}
		}
		foreach (PMOKMIMLEBF item2 in KKLCEPLMOKJ)
		{
			if (item2.BHNDPDHFOFL != MIDCHPOCOAJ.IIFMFDHDHHP.Die)
			{
				item2.LFDOPFOJFNM(stringBuilder);
				stringBuilder.AppendLine();
			}
		}
		stringBuilder.AppendLine().AppendLine("子弹List:");
		foreach (LAFMNFPADBK item3 in HNPJGALEOGJ)
		{
			if (item3.BFNMHCFDELN != DOHBFCKFJLD.Die)
			{
				item3.LFDOPFOJFNM(stringBuilder);
				stringBuilder.AppendLine();
			}
		}
		stringBuilder.AppendLine().AppendLine("地格List:");
		foreach (AKJAHNFLLBL item4 in JDONAFKJCAF)
		{
			item4.LFDOPFOJFNM(stringBuilder);
			stringBuilder.AppendLine();
		}
		return stringBuilder.ToString();
	}

	public void NPPKNGBNDEH(uint BNOHMDCHBAM)
	{
		if (BNOHMDCHBAM == 0)
		{
			return;
		}
		foreach (EGAEFMHBKFJ item in JBILEKLGBKB.ToList())
		{
			item?.HFDJAMHIMAA<KOLKCGIIHIP>()?.AOKLPJNCDHD(BNOHMDCHBAM);
		}
		foreach (PMOKMIMLEBF item2 in KKLCEPLMOKJ.ToList())
		{
			item2?.HFDJAMHIMAA<KOLKCGIIHIP>()?.AOKLPJNCDHD(BNOHMDCHBAM);
		}
	}

	public bool PEMGEEGLOHD(uint JJHIEGJDPCP)
	{
		AKJAHNFLLBL aKJAHNFLLBL = BINOMJMGJPN(JJHIEGJDPCP);
		if (CEMKHHGMIKL(JJHIEGJDPCP))
		{
			return aKJAHNFLLBL.NMHPJGKAJGK == null;
		}
		return false;
	}

	private void CJKJJNNCEBH(uint DEGGDILNMHF, uint HLJFONCEDPP, uint MGGLMBMIOLE)
	{
		PMOKMIMLEBF pMOKMIMLEBF = Singleton<LPPNLNMMMBN>.Instance.GLLIKONOBNF<PMOKMIMLEBF>(DEGGDILNMHF);
		KKLCEPLMOKJ.Add(pMOKMIMLEBF);
		pMOKMIMLEBF.IKFEKJOELCN(HLJFONCEDPP);
		pMOKMIMLEBF.FHDLOCDIAHD();
		KOHBNEOHIPJ kOHBNEOHIPJ = pMOKMIMLEBF.HFDJAMHIMAA<KOHBNEOHIPJ>();
		PICCAADLCED pICCAADLCED = pMOKMIMLEBF.INPCDELNIBI();
		kOHBNEOHIPJ.KLGLDCMIGNL(pICCAADLCED.EABIIIPHOIB, EEDMAIKFGPE.Attack);
		kOHBNEOHIPJ.KLGLDCMIGNL(pICCAADLCED.EDOPELMMMDO, EEDMAIKFGPE.Skill_1);
		kOHBNEOHIPJ.KLGLDCMIGNL(pICCAADLCED.NLEDEMNNOGJ, EEDMAIKFGPE.Skill_2);
		HGMNBDLHGPF hGMNBDLHGPF = DLPLGNHPJKE.ENMFIDGAPCO(pICCAADLCED.CHBEHMCJIID, MGGLMBMIOLE);
		pMOKMIMLEBF.HFDJAMHIMAA<CEPLGABIMLC>().HHMIBAAGMKF((int)hGMNBDLHGPF.IHCHOJFOAAJ);
		if (Singleton<CCIBFPNNJGO>.Instance.GGMJLNAIFOE == PCEKHDLEJFP.Gaming)
		{
			pMOKMIMLEBF.EFOFNHDAKPN();
			pMOKMIMLEBF.CKPLAPNHCJK();
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnEnemyBorn, null, pMOKMIMLEBF);
	}

	public void HJKBGIBHMPG()
	{
		if (GGMJLNAIFOE == PCEKHDLEJFP.Gaming)
		{
			GGMJLNAIFOE = PCEKHDLEJFP.Pause;
		}
		CGBMGEDJEOK.GIHGGCIHBLK(1020882);
		DNOIKBMDEFH(FBHGKEFNKJO.OnPauseGame, null);
	}

	public EGAEFMHBKFJ PKBHFINDGGO(uint IMMJDDPMPDO)
	{
		EOLIIGAJPGK CS_0024_003C_003E8__locals2 = new EOLIIGAJPGK();
		CS_0024_003C_003E8__locals2.configId = IMMJDDPMPDO;
		return JBILEKLGBKB.Find((EGAEFMHBKFJ x) => x.IMMJDDPMPDO == CS_0024_003C_003E8__locals2.configId);
	}

	public bool ECJCHIOHMJP(out List<uint> BILMEBKBMAE, uint CONEILLICCH, uint JAHKKHCNIIK, float FPCCKMEFCAI)
	{
		bool result = AMBMGOFJCBB(out BILMEBKBMAE, CONEILLICCH, JAHKKHCNIIK, FPCCKMEFCAI);
		for (int i = 0; i < BILMEBKBMAE.Count; i++)
		{
			if (PEMGEEGLOHD(BILMEBKBMAE.get_Item(i)))
			{
				BILMEBKBMAE.RemoveRange(i + 1, BILMEBKBMAE.Count - i - 1);
				return result;
			}
		}
		return result;
	}

	public void NIJEMJABPOO()
	{
		GGMJLNAIFOE = PCEKHDLEJFP.Gaming;
		foreach (EGAEFMHBKFJ item in JBILEKLGBKB)
		{
			item.CKPLAPNHCJK();
		}
		foreach (PMOKMIMLEBF item2 in KKLCEPLMOKJ)
		{
			item2.CKPLAPNHCJK();
		}
		foreach (AKJAHNFLLBL item3 in JDONAFKJCAF)
		{
			item3.CKPLAPNHCJK();
		}
		foreach (LAFMNFPADBK item4 in HNPJGALEOGJ)
		{
			item4.CKPLAPNHCJK();
		}
	}

	private void OIHADPFFANH(MDOOOEFIHNC IEELGIJIDAL, OFDDBOLHJPB FJOHFBDLKDH)
	{
		if (ChessDebug.DBGPrintResult)
		{
			LoggerHelper.Info($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#66ccff> 开始发射投射物 </color>");
		}
		MIDCHPOCOAJ fOGGPDJOKBP = FJOHFBDLKDH.FOGGPDJOKBP;
		uint iMMJDDPMPDO = LKPKEOCIFAI.HGAFFOBCBML.GetDataById(FJOHFBDLKDH.GDCJCGOHAHK).MMHPGAHMLCJ.Split(',')[0].KBPCOLMMOPB();
		LAFMNFPADBK lAFMNFPADBK = Singleton<LPPNLNMMMBN>.Instance.HNMJBKBDHFH(iMMJDDPMPDO);
		lAFMNFPADBK.FOGGPDJOKBP = fOGGPDJOKBP;
		lAFMNFPADBK.MLCBIPNBJLE(IEELGIJIDAL);
		lAFMNFPADBK.MPDLHEOGIBK = IEELGIJIDAL.IIHMKDNGOAA.position - fOGGPDJOKBP.IIHMKDNGOAA.position;
		lAFMNFPADBK.HMOAPHHHALK = FJOHFBDLKDH.LPLLFOCGIBE;
		lAFMNFPADBK.BBDOHCJJNOP = FJOHFBDLKDH.BBDOHCJJNOP;
		lAFMNFPADBK.LPGHBBNLIFA();
		HNPJGALEOGJ.Add(lAFMNFPADBK);
		Transform transform = FJOHFBDLKDH.FOGGPDJOKBP.HFDJAMHIMAA<HPKFHINNGDB>().GNGLOGNENCG(lAFMNFPADBK.INPCDELNIBI().GIGNOPBPEEJ);
		lAFMNFPADBK.IIHMKDNGOAA.position = transform.position;
		lAFMNFPADBK.HENJBFDDFDL();
	}

	public void NNJOCDPIKMG(float NALKALKAPFE)
	{
		LIEILPMPFDP.Clear();
		LIEILPMPFDP.AddRange(HNPJGALEOGJ);
		foreach (EGAEFMHBKFJ item in JBILEKLGBKB)
		{
			item.EIKOCMPDBCG(NALKALKAPFE);
		}
		foreach (PMOKMIMLEBF item2 in KKLCEPLMOKJ)
		{
			item2.EIKOCMPDBCG(NALKALKAPFE);
		}
		foreach (AKJAHNFLLBL item3 in JDONAFKJCAF)
		{
			item3.EIKOCMPDBCG(NALKALKAPFE);
		}
		foreach (LAFMNFPADBK item4 in LIEILPMPFDP)
		{
			item4.EIKOCMPDBCG(NALKALKAPFE);
		}
	}

	public void BMLCGHNDNHE(uint IMBDBDFDNLH)
	{
		NDIFAMGPBKB += IMBDBDFDNLH;
	}

	private void HBJOAJIBLDC()
	{
		AMGOJKECGJP CS_0024_003C_003E8__locals9 = new AMGOJKECGJP();
		if (CEDHEMIENCD.Count <= 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals9.executed = null;
		foreach (OFDDBOLHJPB item in CEDHEMIENCD.ToList())
		{
			if (item.BBDOHCJJNOP != 0 && (LBLFIGOOCDH.Contains(item.BBDOHCJJNOP) || EHGIHNJOOFD(item)))
			{
				if (CS_0024_003C_003E8__locals9.executed == null)
				{
					CS_0024_003C_003E8__locals9.executed = new HashSet<OFDDBOLHJPB>();
				}
				NMBBJDEFKGC(item);
				CS_0024_003C_003E8__locals9.executed.Add(item);
			}
			else if ((double)DDEDNPHENIK >= item.MPGHBLBLGCD)
			{
				if (CS_0024_003C_003E8__locals9.executed == null)
				{
					CS_0024_003C_003E8__locals9.executed = new HashSet<OFDDBOLHJPB>();
				}
				MPJFKLJFAMG(item);
				CS_0024_003C_003E8__locals9.executed.Add(item);
			}
		}
		if (CS_0024_003C_003E8__locals9.executed != null)
		{
			CEDHEMIENCD.RemoveAll((OFDDBOLHJPB item) => CS_0024_003C_003E8__locals9.executed.Contains(item));
		}
	}

	public bool AMBMGOFJCBB(out List<uint> BILMEBKBMAE, uint CONEILLICCH, uint JAHKKHCNIIK, float FPCCKMEFCAI)
	{
		BILMEBKBMAE = EIFENHKLGMD;
		PBNPENMLDMK FJOHFBDLKDH = new PBNPENMLDMK
		{
			BOGKHOJNLCN = CONEILLICCH,
			BGFBFNJELHD = JAHKKHCNIIK,
			BALBOPDPDHC = FPCCKMEFCAI,
			KNIOHDAICNG = CEMKHHGMIKL,
			NEACKKKGDNO = PEMGEEGLOHD,
			HJJJNIPEODD = EIFENHKLGMD
		};
		return DLPLGNHPJKE.GAGNHGHLALI(in FJOHFBDLKDH);
	}

	public void DGCOGCFCDML()
	{
		if (GGMJLNAIFOE == PCEKHDLEJFP.Pause)
		{
			GGMJLNAIFOE = PCEKHDLEJFP.Gaming;
		}
		CGBMGEDJEOK.GIHGGCIHBLK(1020883);
		DNOIKBMDEFH(FBHGKEFNKJO.OnResumeGame, null);
	}

	public void GOMOEJOBOPC(MDOOOEFIHNC DKCCIKDMMLJ)
	{
		DHNIOOICHPG.Add(DKCCIKDMMLJ);
	}

	public void ILIBBEBCDEH(StringBuilder PPONOKJECGK, KOLKCGIIHIP MCLBIEJLFNF)
	{
		if (MCLBIEJLFNF == null)
		{
			return;
		}
		MCLBIEJLFNF.EEABDLONLCC(EMGIPNHBBBH);
		PPONOKJECGK.AppendLine().AppendLine("Buff:");
		if (EMGIPNHBBBH.Count == 0)
		{
			return;
		}
		foreach (NDFEELKFOCD item in EMGIPNHBBBH)
		{
			if (item.EPJLJEHHCFI)
			{
				PPONOKJECGK.Append($"Id:{item.MCECGOJNAPA} 层数:{item.MPGDGALNHOB} 已触发次数:{item.MDCDDELBKCD}").AppendLine();
			}
		}
	}

	private void KGHJLOLMKFE(MIDCHPOCOAJ IEELGIJIDAL, OFDDBOLHJPB FJOHFBDLKDH)
	{
		if (ChessDebug.DBGPrintResult)
		{
			LoggerHelper.Info($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#66ccff> 开始加护盾 </color>");
		}
		MIDCHPOCOAJ fOGGPDJOKBP = FJOHFBDLKDH.FOGGPDJOKBP;
		double num = 0.0;
		string[] array = LKPKEOCIFAI.HGAFFOBCBML.GetDataById(FJOHFBDLKDH.GDCJCGOHAHK).MMHPGAHMLCJ.Split(',');
		num = DLPLGNHPJKE.OBMBLPHCNOB(fOGGPDJOKBP, IEELGIJIDAL, array[0]);
		num = Math.Max(0.0, num);
		if (ChessDebug.DBGPrintResult)
		{
			LoggerHelper.Info($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#ee0000> 护盾 result 计算完成, [{fOGGPDJOKBP?.IIHMKDNGOAA?.name}] 将为 [{IEELGIJIDAL?.IIHMKDNGOAA?.name}] 增加 [<color=#ffff00>{num}</color>] 点护盾 </color>.");
		}
		float mKLGCENPBKL = ((array.Length > 1) ? array[1].PEJFEFKAJNC() : 0f);
		IEELGIJIDAL.HFDJAMHIMAA<CEPLGABIMLC>().ADLBGNDDGPG((float)num, mKLGCENPBKL);
	}

	public static uint HDAMPFCBLDP()
	{
		return ++NAKCKBEGJFC;
	}

	public void DNOIKBMDEFH(FBHGKEFNKJO ILCDDLDDHCM, MDOOOEFIHNC FEJNILNCPEL, object AAIHONDHEGA = null)
	{
		foreach (EGAEFMHBKFJ item in JBILEKLGBKB)
		{
			item.EIDLOJHHFPH(ILCDDLDDHCM, FEJNILNCPEL, AAIHONDHEGA);
		}
		foreach (PMOKMIMLEBF item2 in KKLCEPLMOKJ)
		{
			item2.EIDLOJHHFPH(ILCDDLDDHCM, FEJNILNCPEL, AAIHONDHEGA);
		}
		foreach (AKJAHNFLLBL item3 in JDONAFKJCAF)
		{
			item3.EIDLOJHHFPH(ILCDDLDDHCM, FEJNILNCPEL, AAIHONDHEGA);
		}
		foreach (LAFMNFPADBK item4 in HNPJGALEOGJ)
		{
			item4.EIDLOJHHFPH(ILCDDLDDHCM, FEJNILNCPEL, AAIHONDHEGA);
		}
	}

	public AKJAHNFLLBL POFFPJDOLLM()
	{
		BDMFJAJGLGN.GLKMFILFADO.Clear();
		foreach (AKJAHNFLLBL item in JDONAFKJCAF)
		{
			if (item.NMHPJGKAJGK == null)
			{
				LNAFADIDGAP oHOBGIGFMNL = item.OHOBGIGFMNL;
				if (oHOBGIGFMNL != null && oHOBGIGFMNL.AOBDLHPMONO == 1)
				{
					BDMFJAJGLGN.GLKMFILFADO.Add(item.JJHIEGJDPCP);
				}
			}
		}
		if (BDMFJAJGLGN.GLKMFILFADO.Count > 0)
		{
			uint jJHIEGJDPCP = BDMFJAJGLGN.GLKMFILFADO.get_Item(UnityEngine.Random.Range(0, BDMFJAJGLGN.GLKMFILFADO.Count));
			return BINOMJMGJPN(jJHIEGJDPCP);
		}
		return null;
	}

	public void EKJGCKEMCAC()
	{
		while (FKINIBCFMMI.Count > 0)
		{
			(uint, int) tuple = FKINIBCFMMI.Dequeue();
			PDOCNHDPILG.BILNLEGCACH(tuple.Item1, tuple.Item2);
		}
		while (HGLKJOOCJGI.Count > 0)
		{
			(uint, bool) tuple2 = HGLKJOOCJGI.Dequeue();
			PDOCNHDPILG.DPINMDLFCGE(tuple2.Item1, tuple2.Item2);
		}
	}

	private void MPJFKLJFAMG(OFDDBOLHJPB FJOHFBDLKDH)
	{
		LCLBNLLLECN CS_0024_003C_003E8__locals76 = new LCLBNLLLECN();
		CS_0024_003C_003E8__locals76.args = FJOHFBDLKDH;
		CS_0024_003C_003E8__locals76._003C_003E4__this = this;
		if (ChessDebug.DBGPrintResult)
		{
			LoggerHelper.Info($"[ChessResult] >>>>>>> 开始执行Result: ResultId=[{CS_0024_003C_003E8__locals76.args.GDCJCGOHAHK}] args=[{CS_0024_003C_003E8__locals76.args}]");
		}
		CS_0024_003C_003E8__locals76.resultData = LKPKEOCIFAI.HGAFFOBCBML.GetDataById(CS_0024_003C_003E8__locals76.args.GDCJCGOHAHK);
		CS_0024_003C_003E8__locals76.source = CS_0024_003C_003E8__locals76.args.FOGGPDJOKBP;
		if (CS_0024_003C_003E8__locals76.source == null || CS_0024_003C_003E8__locals76.source.BHNDPDHFOFL == MIDCHPOCOAJ.IIFMFDHDHHP.Die)
		{
			if (ChessDebug.DBGPrintResult)
			{
				LoggerHelper.Info($"[ChessResult-WARNING] ResultId=[{CS_0024_003C_003E8__locals76.args.GDCJCGOHAHK}] source死亡，Result不执行");
			}
			return;
		}
		if (CS_0024_003C_003E8__locals76.args.BJADPACOOND != null)
		{
			foreach (uint item in CS_0024_003C_003E8__locals76.args.BJADPACOOND)
			{
				CS_0024_003C_003E8__locals76.source.HFDJAMHIMAA<CEPLGABIMLC>().GFFOBFOAPAN((int)item, CS_0024_003C_003E8__locals76.source);
			}
		}
		CS_0024_003C_003E8__locals76.mainTarget = CS_0024_003C_003E8__locals76.args.KKGEHCPMFDC;
		if (CS_0024_003C_003E8__locals76.mainTarget == null || CS_0024_003C_003E8__locals76.mainTarget is MIDCHPOCOAJ { BHNDPDHFOFL: MIDCHPOCOAJ.IIFMFDHDHHP.Die })
		{
			if (CS_0024_003C_003E8__locals76.resultData.PLDNADKNAIA == 3 && CS_0024_003C_003E8__locals76.args.JFEDPPDDLGN != null)
			{
				CS_0024_003C_003E8__locals76.mainTarget = CS_0024_003C_003E8__locals76.args.JFEDPPDDLGN;
			}
			if (CS_0024_003C_003E8__locals76.mainTarget == null)
			{
				return;
			}
		}
		List<MIDCHPOCOAJ> list = DHLPJOAAGFN(CS_0024_003C_003E8__locals76.source, CS_0024_003C_003E8__locals76.mainTarget, CS_0024_003C_003E8__locals76.args.GDCJCGOHAHK);
		CS_0024_003C_003E8__locals76.source.HFDJAMHIMAA<EFEOGLDKDEB>()?.DJFNJEGMKCG(CS_0024_003C_003E8__locals76.resultData.ICONMDIKFJN, CS_0024_003C_003E8__locals76.args.MBJFHPPMFHA);
		if (ChessDebug.DBGPrintResult)
		{
			LoggerHelper.Info($"[ChessResult] ResultId=[{CS_0024_003C_003E8__locals76.args.GDCJCGOHAHK}] <color=#66ccff> 开始对全部目标应用 Result, count=[{list.Count}] </color>");
		}
		foreach (MIDCHPOCOAJ item2 in list)
		{
			double num = DLPLGNHPJKE.OBMBLPHCNOB(CS_0024_003C_003E8__locals76.source, item2, CS_0024_003C_003E8__locals76.resultData.DJBFJOBJEHN);
			if ((double)DLPLGNHPJKE.IKGGLHFGFJJ() > num || item2.BHNDPDHFOFL == MIDCHPOCOAJ.IIFMFDHDHHP.Die)
			{
				continue;
			}
			if (ChessDebug.DBGPrintResult)
			{
				LoggerHelper.Info($"[ChessResult] ResultId=[{CS_0024_003C_003E8__locals76.args.GDCJCGOHAHK}] <color=#ee82ee> 开始触发 </color>");
			}
			if (item2 == CS_0024_003C_003E8__locals76.mainTarget)
			{
				foreach (int item3 in CS_0024_003C_003E8__locals76.resultData.BEDLHCDPHHA)
				{
					item2.HFDJAMHIMAA<EFEOGLDKDEB>()?.GBHAOOAIMGA(item3, CS_0024_003C_003E8__locals76.source, item2);
				}
			}
			foreach (int item4 in CS_0024_003C_003E8__locals76.resultData.CJPNKKLNBNL)
			{
				item2.HFDJAMHIMAA<EFEOGLDKDEB>()?.GBHAOOAIMGA(item4, CS_0024_003C_003E8__locals76.source, item2);
			}
			switch ((KNKLGJLBNIO)CS_0024_003C_003E8__locals76.resultData.PLDNADKNAIA)
			{
			case KNKLGJLBNIO.Damage:
				PJGBOMNNKAJ(item2, CS_0024_003C_003E8__locals76.args);
				continue;
			case KNKLGJLBNIO.Heal:
				AOGCDOBPAIG(item2, CS_0024_003C_003E8__locals76.args);
				continue;
			case KNKLGJLBNIO.Shield:
				KGHJLOLMKFE(item2, CS_0024_003C_003E8__locals76.args);
				continue;
			case KNKLGJLBNIO.Projectile:
				OIHADPFFANH(item2, CS_0024_003C_003E8__locals76.args);
				continue;
			case KNKLGJLBNIO.AddBuff:
				HEBKJDHGHKJ(item2, CS_0024_003C_003E8__locals76.args);
				continue;
			case KNKLGJLBNIO.RemoveBuff:
				KNNKEMNNDBA(item2, CS_0024_003C_003E8__locals76.args);
				continue;
			case KNKLGJLBNIO.TileAddBuff:
				CJDLNGMFAAJ(item2, CS_0024_003C_003E8__locals76.args);
				continue;
			case KNKLGJLBNIO.KnockUp:
				BPMHAGAHMAJ(item2, CS_0024_003C_003E8__locals76.args);
				continue;
			case KNKLGJLBNIO.Dash:
				JNGNKNKBHPO(item2, CS_0024_003C_003E8__locals76.args);
				continue;
			case KNKLGJLBNIO.Knockback:
				HAGNBONEENG(item2, CS_0024_003C_003E8__locals76.args);
				continue;
			}
			if (ChessDebug.DBGPrintResult)
			{
				LoggerHelper.Info($"[ChessResult-ERROR] SourceResultId=[{CS_0024_003C_003E8__locals76.args.GDCJCGOHAHK}] 未处理的 result 类型, ErrorResultId=[{CS_0024_003C_003E8__locals76.resultData.PLDNADKNAIA}]");
			}
			return;
		}
		if (list.Count == 0)
		{
			if (CS_0024_003C_003E8__locals76.resultData.PLDNADKNAIA == 3 && CS_0024_003C_003E8__locals76.args.JFEDPPDDLGN != null)
			{
				IHDNHGECCAM CS_0024_003C_003E8__locals73 = new IHDNHGECCAM();
				CS_0024_003C_003E8__locals73.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals76;
				CS_0024_003C_003E8__locals73.tile = CS_0024_003C_003E8__locals73.CS_0024_003C_003E8__locals1.args.JFEDPPDDLGN;
				CS_0024_003C_003E8__locals73.CS_0024_003C_003E8__locals1.KHOIHMJFLDI(CS_0024_003C_003E8__locals73.tile, () =>
				{
					CS_0024_003C_003E8__locals73.CS_0024_003C_003E8__locals1._003C_003E4__this.OIHADPFFANH(CS_0024_003C_003E8__locals73.tile, CS_0024_003C_003E8__locals73.CS_0024_003C_003E8__locals1.args);
				});
			}
			else if (CS_0024_003C_003E8__locals76.mainTarget is AKJAHNFLLBL && CS_0024_003C_003E8__locals76.resultData.PLDNADKNAIA == 6)
			{
				CS_0024_003C_003E8__locals76.KHOIHMJFLDI(CS_0024_003C_003E8__locals76.mainTarget, () =>
				{
					CS_0024_003C_003E8__locals76._003C_003E4__this.CJDLNGMFAAJ(CS_0024_003C_003E8__locals76.mainTarget, CS_0024_003C_003E8__locals76.args);
				});
			}
		}
		if (CS_0024_003C_003E8__locals76.args.BJADPACOOND != null)
		{
			foreach (uint item5 in CS_0024_003C_003E8__locals76.args.BJADPACOOND)
			{
				CS_0024_003C_003E8__locals76.source.HFDJAMHIMAA<CEPLGABIMLC>().LNOECHGIPDM((int)item5);
			}
		}
		if (ChessDebug.DBGPrintResult)
		{
			LoggerHelper.Info($"[ChessResult] ResultId=[{CS_0024_003C_003E8__locals76.args.GDCJCGOHAHK}] <<<<<<< 结束执行Result:args=[{CS_0024_003C_003E8__locals76.args}]");
		}
	}

	public void AGBGPMPPPHH(MIDCHPOCOAJ IMJEPJKHLDA, MIDCHPOCOAJ IEELGIJIDAL, GPNBDNAILNP BLBAOLKJKLI)
	{
		IMJEPJKHLDA?.HFDJAMHIMAA<NICAAEKOAJN>()?.LAPODIFMAJB(IEELGIJIDAL, BLBAOLKJKLI);
	}

	private void JNGNKNKBHPO(MDOOOEFIHNC IEELGIJIDAL, OFDDBOLHJPB FJOHFBDLKDH)
	{
		if (ChessDebug.DBGPrintResult)
		{
			LoggerHelper.Info($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#66ccff> 准备冲撞 </color>");
		}
		MIDCHPOCOAJ fOGGPDJOKBP = FJOHFBDLKDH.FOGGPDJOKBP;
		if (fOGGPDJOKBP.BHNDPDHFOFL != MIDCHPOCOAJ.IIFMFDHDHHP.Idle && fOGGPDJOKBP.BHNDPDHFOFL != MIDCHPOCOAJ.IIFMFDHDHHP.Idle)
		{
			LoggerHelper.Info($"[ChessResult] 对象不处于可发起冲撞的状态:[{fOGGPDJOKBP?.IIHMKDNGOAA?.name}]:[{fOGGPDJOKBP.BHNDPDHFOFL}]，冲撞发起失败");
			return;
		}
		string[] array = LKPKEOCIFAI.HGAFFOBCBML.GetDataById(FJOHFBDLKDH.GDCJCGOHAHK).MMHPGAHMLCJ.Split(',');
		if (array.Length < 5)
		{
			LoggerHelper.Error($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] result_parameter 参数不足！");
			return;
		}
		float num = (float)DLPLGNHPJKE.OBMBLPHCNOB(fOGGPDJOKBP, IEELGIJIDAL, array[0]);
		uint num2 = (uint)DLPLGNHPJKE.OBMBLPHCNOB(fOGGPDJOKBP, IEELGIJIDAL, array[1]);
		int num3 = (int)DLPLGNHPJKE.OBMBLPHCNOB(fOGGPDJOKBP, IEELGIJIDAL, array[2]);
		uint num4 = (uint)DLPLGNHPJKE.OBMBLPHCNOB(fOGGPDJOKBP, IEELGIJIDAL, array[3]);
		int num5 = (int)DLPLGNHPJKE.OBMBLPHCNOB(fOGGPDJOKBP, IEELGIJIDAL, array[4]);
		if (ChessDebug.DBGPrintResult)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append($"[ChessResult] ResultId=[{FJOHFBDLKDH.GDCJCGOHAHK}] <color=#ee0000> 击飞参数解析完成, ");
			stringBuilder.Append("[" + fOGGPDJOKBP?.IIHMKDNGOAA?.name + "] 将对 [" + IEELGIJIDAL?.IIHMKDNGOAA?.name + "] 发起冲撞[");
			stringBuilder.Append($"velocityRatio:{num}, ");
			stringBuilder.Append($"targetBuffId:{num2}, targetBuffLayer:{num3}, ");
			stringBuilder.Append($"pathBuffId:{num4}, pathBuffLayer:{num5}]");
			stringBuilder.Append("</color>");
			LoggerHelper.Info(stringBuilder);
		}
		if (!(IEELGIJIDAL is MIDCHPOCOAJ iEELGIJIDAL))
		{
			LoggerHelper.Info("[ChessResult] 冲撞对象不是 AliveEntity [" + IEELGIJIDAL?.IIHMKDNGOAA?.name + "]，冲撞发起失败");
			return;
		}
		AGBGPMPPPHH(fOGGPDJOKBP, iEELGIJIDAL, new GPNBDNAILNP
		{
			HIEIONGJBHK = num,
			LPIPABBGODL = num2,
			EPNOHDDPCCO = num3,
			JCIJBMOJOCI = num4,
			NAOJHDDFNNL = num5
		});
	}

	private void KABIGDGHNDA(float NALKALKAPFE)
	{
		if ((float)PLIAKPIMEOB.MIBCGNGAJNJ < DDEDNPHENIK)
		{
			GGMJLNAIFOE = PCEKHDLEJFP.Finish;
			DNOIKBMDEFH(FBHGKEFNKJO.OnPauseGame, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnStageFinished, null, GEHGNHLMKCG.TimeOver);
		}
		if (EJLAHEFIJJG >= HPLKMOMLGLJ)
		{
			GGMJLNAIFOE = PCEKHDLEJFP.Finish;
			DNOIKBMDEFH(FBHGKEFNKJO.OnPauseGame, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnStageFinished, null, GEHGNHLMKCG.Success);
		}
		int num = 0;
		foreach (EGAEFMHBKFJ item in JBILEKLGBKB)
		{
			if (item.BHNDPDHFOFL != MIDCHPOCOAJ.IIFMFDHDHHP.Die)
			{
				num++;
			}
		}
		if (num <= 0)
		{
			GGMJLNAIFOE = PCEKHDLEJFP.Finish;
			DNOIKBMDEFH(FBHGKEFNKJO.OnPauseGame, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnStageFinished, null, GEHGNHLMKCG.Failed);
		}
		KGNNPHCHGCP(NALKALKAPFE);
		NNJOCDPIKMG(NALKALKAPFE);
		global::FOPNFGLPHPP<FOBFIBAIDJM>.IMEHFOJFKKB.ODMOPHHJKIN();
		HBJOAJIBLDC();
		DDEDNPHENIK += NALKALKAPFE;
	}

	public void KGNNPHCHGCP(float PHLIBECGKMO)
	{
		float num = float.MaxValue;
		foreach (JAEFDMOMMIK item in HPFANOPJIJP)
		{
			float num2 = item.JINCHFDIJFM();
			if (num2 < num)
			{
				num = num2;
			}
		}
		uint num3 = 0u;
		foreach (PMOKMIMLEBF item2 in KKLCEPLMOKJ)
		{
			if (item2.BHNDPDHFOFL != MIDCHPOCOAJ.IIFMFDHDHHP.Die)
			{
				num3++;
			}
		}
		if (num3 < PLIAKPIMEOB.PEFPLIHPGOD)
		{
			GJBEAKCFGBF = num;
		}
		if (num > PHLIBECGKMO + GJBEAKCFGBF)
		{
			GJBEAKCFGBF += PHLIBECGKMO;
			return;
		}
		foreach (JAEFDMOMMIK item3 in HPFANOPJIJP)
		{
			if (item3.JINCHFDIJFM() <= PHLIBECGKMO + GJBEAKCFGBF)
			{
				AKJAHNFLLBL aKJAHNFLLBL = POFFPJDOLLM();
				if (aKJAHNFLLBL == null)
				{
					return;
				}
				OAIGFPLBEKE oAIGFPLBEKE = item3.CPJMOMGIBNN(PHLIBECGKMO + GJBEAKCFGBF);
				if (oAIGFPLBEKE != null)
				{
					CJKJJNNCEBH(oAIGFPLBEKE.MHNEDBJJAJC, aKJAHNFLLBL.JJHIEGJDPCP, AFPOANCIAML() + oAIGFPLBEKE.LJENNBJADCK);
					LoggerHelper.Info($"生成Enemy 生成器{item3.DEGGDILNMHF} 敌方:{oAIGFPLBEKE.MHNEDBJJAJC} 地格:{aKJAHNFLLBL.JJHIEGJDPCP} 等级:{AFPOANCIAML() + oAIGFPLBEKE.LJENNBJADCK}");
				}
			}
		}
		GJBEAKCFGBF += PHLIBECGKMO;
	}

	public void HKDEFAIIBDA()
	{
		FJKLFBHGKLD();
		foreach (AKJAHNFLLBL item in JDONAFKJCAF)
		{
			Singleton<LPPNLNMMMBN>.Instance.JLDPLJCDHDO(item);
		}
		JDONAFKJCAF.Clear();
		foreach (KeyValuePair<string, GameObject> item2 in GLODMCDGCKJ)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item2.Value);
		}
		GLODMCDGCKJ.Clear();
		Singleton<LPPNLNMMMBN>.Instance.GCOIBHGFMOC();
		global::FOPNFGLPHPP<FOBFIBAIDJM>.IMEHFOJFKKB.GCOIBHGFMOC();
	}

	public void ABFHKOIBPPA(MIDCHPOCOAJ IMJEPJKHLDA, MDOOOEFIHNC IEELGIJIDAL, int BNGMCPJOAFE, float HDONKAAPFGN)
	{
		if (IMJEPJKHLDA == null || IMJEPJKHLDA.IIHMKDNGOAA == null)
		{
			if (ChessDebug.DBGPrintResult)
			{
				LoggerHelper.Info("[ChessResult] Source 为空，目标未被击退");
			}
			return;
		}
		if (IEELGIJIDAL == null || IEELGIJIDAL.IIHMKDNGOAA == null)
		{
			if (ChessDebug.DBGPrintResult)
			{
				LoggerHelper.Info("[ChessResult] target 为空，目标未被击退");
			}
			return;
		}
		if (!(IEELGIJIDAL is MIDCHPOCOAJ mIDCHPOCOAJ))
		{
			if (ChessDebug.DBGPrintResult)
			{
				LoggerHelper.Info("[ChessResult] target 并非 AliveEntity，目标未被击退");
			}
			return;
		}
		Vector3 position = IMJEPJKHLDA.IIHMKDNGOAA.position;
		position.y = IEELGIJIDAL.IIHMKDNGOAA.position.y;
		Vector3 vector = IEELGIJIDAL.IIHMKDNGOAA.position - position;
		List<uint> list = new List<uint>();
		DLPLGNHPJKE.JPMOODENECM(mIDCHPOCOAJ.KPPMGLIFBPL, vector, list);
		if (list.Count <= 0)
		{
			if (ChessDebug.DBGPrintResult)
			{
				LoggerHelper.Info($"[ChessResult] 沿路未找到有效地格, tileKey[{mIDCHPOCOAJ.KPPMGLIFBPL}] dir[{vector}]");
			}
			return;
		}
		uint num = mIDCHPOCOAJ.KPPMGLIFBPL;
		for (int i = 0; i < list.Count && i + 1 <= BNGMCPJOAFE && PEMGEEGLOHD(list.get_Item(i)); i++)
		{
			num = list.get_Item(i);
		}
		if (num == mIDCHPOCOAJ.KPPMGLIFBPL)
		{
			if (ChessDebug.DBGPrintResult)
			{
				LoggerHelper.Info("[ChessResult] 沿途最近地格上有障碍，击退失败");
			}
		}
		else
		{
			mIDCHPOCOAJ?.HFDJAMHIMAA<HNGKMMECGEF>()?.LJJBGPCFDIH(num, HDONKAAPFGN);
		}
	}

	private bool EHGIHNJOOFD(OFDDBOLHJPB FJOHFBDLKDH)
	{
		if (FJOHFBDLKDH.FOGGPDJOKBP == null || FJOHFBDLKDH.FOGGPDJOKBP.BHNDPDHFOFL == MIDCHPOCOAJ.IIFMFDHDHHP.Die)
		{
			return true;
		}
		if (FJOHFBDLKDH.FOGGPDJOKBP.BHNDPDHFOFL != MIDCHPOCOAJ.IIFMFDHDHHP.Skill)
		{
			return true;
		}
		GFHPAIOHGLI gFHPAIOHGLI = FJOHFBDLKDH.FOGGPDJOKBP.HFDJAMHIMAA<GFHPAIOHGLI>();
		if (gFHPAIOHGLI != null && gFHPAIOHGLI.DHKGMLKDHDE)
		{
			return true;
		}
		if (FJOHFBDLKDH.KKGEHCPMFDC is MIDCHPOCOAJ mIDCHPOCOAJ && (mIDCHPOCOAJ.BHNDPDHFOFL == MIDCHPOCOAJ.IIFMFDHDHHP.Die || mIDCHPOCOAJ.GKHFIMHFEOP == null))
		{
			return true;
		}
		return false;
	}

	public void FJKLFBHGKLD()
	{
		DDEDNPHENIK = 0f;
		IBAIEGLONHO = 0u;
		NDIFAMGPBKB = 0u;
		EJLAHEFIJJG = 0u;
		BIBLGGIHNHH.Clear();
		foreach (EGAEFMHBKFJ item in JBILEKLGBKB)
		{
			Singleton<LPPNLNMMMBN>.Instance.JLDPLJCDHDO(item);
		}
		foreach (PMOKMIMLEBF item2 in KKLCEPLMOKJ)
		{
			Singleton<LPPNLNMMMBN>.Instance.JLDPLJCDHDO(item2);
		}
		foreach (LAFMNFPADBK item3 in HNPJGALEOGJ)
		{
			Singleton<LPPNLNMMMBN>.Instance.JLDPLJCDHDO(item3);
		}
		CEDHEMIENCD.Clear();
		LBLFIGOOCDH.Clear();
		JBILEKLGBKB.Clear();
		KKLCEPLMOKJ.Clear();
		HNPJGALEOGJ.Clear();
		HPFANOPJIJP.Clear();
		DHNIOOICHPG.Clear();
		foreach (AKJAHNFLLBL item4 in JDONAFKJCAF)
		{
			item4.GGMBBFPLMHH();
		}
	}

	public void PPAFONANJCM()
	{
		Singleton<LPPNLNMMMBN>.Instance.NPDMGKJOMDO();
		global::FOPNFGLPHPP<FOBFIBAIDJM>.IMEHFOJFKKB.NPDMGKJOMDO();
		int num = ((DPHOOGGCOIN == ALCDBCBMEFF.M33) ? 33 : 28);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			JDONAFKJCAF.Add(Singleton<LPPNLNMMMBN>.Instance.PDBAEFGFGNI(num2 + 1));
		}
	}
}
