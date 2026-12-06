using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using Newtonsoft.Json;
using UnityEngine;

public static class ODCOIAKIDED
{
	public enum GFOINMHDAKN
	{
		Empty,
		CD,
		MinLevel,
		Element
	}

	public struct MPCAJCHHCDK
	{
		public GFOINMHDAKN NJGKLIMANLD;

		public int DDFILLABJKL;

		public static MPCAJCHHCDK OADDBOKFHNE(int CNIAKPFKFJF)
		{
			return new MPCAJCHHCDK
			{
				NJGKLIMANLD = GFOINMHDAKN.MinLevel,
				DDFILLABJKL = CNIAKPFKFJF
			};
		}

		public static MPCAJCHHCDK IINHBNFPJIN(int FEEFMPNHIOM)
		{
			return new MPCAJCHHCDK
			{
				NJGKLIMANLD = GFOINMHDAKN.Element,
				DDFILLABJKL = FEEFMPNHIOM
			};
		}

		public static MPCAJCHHCDK KNPEFBKLONE()
		{
			return new MPCAJCHHCDK
			{
				NJGKLIMANLD = GFOINMHDAKN.CD
			};
		}
	}

	public interface FJDBEEKLGCG
	{
		void AFIIEOFOINC(MPCAJCHHCDK BLBAOLKJKLI);

		bool HJGEEPHJFBJ(EOICOPLMKAL AHIMLLJCLLP);
	}

	public class BBNLDEGBIDA : FJDBEEKLGCG
	{
		private Dictionary<uint, long> CMJJDMGJCPO;

		public void AFIIEOFOINC(MPCAJCHHCDK BLBAOLKJKLI)
		{
			CMJJDMGJCPO = MKKDINCHEDO();
		}

		public bool HJGEEPHJFBJ(EOICOPLMKAL AHIMLLJCLLP)
		{
			uint gLMHFKJLMDP = (uint)AHIMLLJCLLP.IHCHOJFOAAJ;
			foreach (uint item in Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(gLMHFKJLMDP))
			{
				if (CMJJDMGJCPO.TryGetValue(item, out var value) && value - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > 0)
				{
					return false;
				}
			}
			return true;
		}

		public BBNLDEGBIDA()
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

	public class APKEIMGHHBE : FJDBEEKLGCG
	{
		private int OHHPHDBIPDO;

		public bool HJGEEPHJFBJ(EOICOPLMKAL AHIMLLJCLLP)
		{
			return AHIMLLJCLLP.JJDBINEHHEK >= OHHPHDBIPDO;
		}

		public void AFIIEOFOINC(MPCAJCHHCDK BLBAOLKJKLI)
		{
			int dDFILLABJKL = BLBAOLKJKLI.DDFILLABJKL;
			OHHPHDBIPDO = ADAJBPBOHOJ(dDFILLABJKL);
		}

		public APKEIMGHHBE()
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

	public class GMIJLOPPFBH : FJDBEEKLGCG
	{
		private int FEEFMPNHIOM;

		public GMIJLOPPFBH()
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

		public bool HJGEEPHJFBJ(EOICOPLMKAL AHIMLLJCLLP)
		{
			return EOICOPLMKAL.OMGACANCKJM(AHIMLLJCLLP.KHPNDKKKENF.FEEFMPNHIOM, (uint)FEEFMPNHIOM);
		}

		public void AFIIEOFOINC(MPCAJCHHCDK BLBAOLKJKLI)
		{
			FEEFMPNHIOM = BLBAOLKJKLI.DDFILLABJKL;
		}
	}

	[CompilerGenerated]
	private sealed class DGAOMLMKPBK
	{
		public int dutyID;

		internal bool HFKCCHKJLIO(PCODPEIDJAH gunData)
		{
			if (dutyID != 0)
			{
				return gunData.NLICOIEBJDC == dutyID;
			}
			return true;
		}

		public DGAOMLMKPBK()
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
	private sealed class KKAINGGDPPD
	{
		public int element;

		public KKAINGGDPPD()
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

		internal bool BMMHPNFJAHM(PCODPEIDJAH gunData)
		{
			if (element != -1)
			{
				return gunData.FEEFMPNHIOM == element;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class DECCDGGBDBJ
	{
		public KCFANEKNEHK teamData;

		public int element;

		public int difficulty;

		public bool judgeCd;

		internal int FOCCPFKPANF(EOICOPLMKAL left, EOICOPLMKAL right)
		{
			uint dIKGEGCBPNH = (uint)left.IHCHOJFOAAJ;
			uint iKPJFAAONCM = (uint)right.IHCHOJFOAAJ;
			int num = HCODMONAJAA(teamData, dIKGEGCBPNH, iKPJFAAONCM);
			if (num != 0)
			{
				return num;
			}
			if (element >= 0)
			{
				return FFBBJACFLJK((uint)element, left.KHPNDKKKENF.FEEFMPNHIOM, right.KHPNDKKKENF.FEEFMPNHIOM);
			}
			int num2 = APCHGDNDPFE(difficulty, left.JJDBINEHHEK, right.JJDBINEHHEK);
			if (num2 != 0)
			{
				return num2;
			}
			if (judgeCd)
			{
				int num3 = MOMNIGLIBHI(dIKGEGCBPNH, iKPJFAAONCM);
				if (num3 != 0)
				{
					return num3;
				}
			}
			bool flag = Singleton<LOFJLNJOJHC>.Instance.ADHJDFPKIGK(left);
			bool flag2 = Singleton<LOFJLNJOJHC>.Instance.ADHJDFPKIGK(right);
			if (flag != flag2)
			{
				if (flag && !flag2)
				{
					return 1;
				}
				if (!flag & flag2)
				{
					return -1;
				}
			}
			return 0;
		}

		internal int LKIKJFIDFAO((EOICOPLMKAL Item, int OriginalIndex) x, (EOICOPLMKAL Item, int OriginalIndex) y)
		{
			int num = FOCCPFKPANF(x.Item, y.Item);
			if (num == 0)
			{
				return x.OriginalIndex.CompareTo(y.OriginalIndex);
			}
			return num;
		}

		public DECCDGGBDBJ()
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

	public const int KMKOAMAMEGE = 4;

	public const int FDBKGJEOEDH = 5;

	private static List<LCMODEIGHAC> PNMNLPJHEFC = null;

	private static Dictionary<GFOINMHDAKN, FJDBEEKLGCG> AAPDKAEPCMK = new Dictionary<GFOINMHDAKN, FJDBEEKLGCG>
	{
		{
			GFOINMHDAKN.CD,
			new BBNLDEGBIDA()
		},
		{
			GFOINMHDAKN.MinLevel,
			new APKEIMGHHBE()
		},
		{
			GFOINMHDAKN.Element,
			new GMIJLOPPFBH()
		}
	};

	public const int OIPHADGOJIM = 0;

	public const int BHOJGADEJEL = -1;

	private static readonly string IBEAMBAAIAC = "gunsKey";

	private static readonly string CPLCELPHCPN = "EthnicGunsKey";

	private static Dictionary<int, int> IMDFONFBIIK = new Dictionary<int, int>
	{
		{ 3, 107035 },
		{ 4, 107036 },
		{ 5, 107037 }
	};

	public static void PLGNNAEIJIL(int BHPBMJDECFP, ref List<EOICOPLMKAL> PLDNADKNAIA)
	{
		DGAOMLMKPBK dGAOMLMKPBK = new DGAOMLMKPBK();
		dGAOMLMKPBK.dutyID = BHPBMJDECFP;
		ODFJGJAIDGE((PCODPEIDJAH gunData) => dGAOMLMKPBK.dutyID == 0 || gunData.NLICOIEBJDC == dGAOMLMKPBK.dutyID, ref PLDNADKNAIA);
	}

	public static string KCDFELMIFOO(long MGDKBABICII)
	{
		return NJLJGIPKOMP.KCDFELMIFOO(MGDKBABICII);
	}

	public static bool OJHOOIICCAJ(ref uint[] PJBBFJBCHIC)
	{
		int num = 4;
		string value = PlayerPrefs.GetString(IBEAMBAAIAC, string.Empty);
		if (string.IsNullOrWhiteSpace(value))
		{
			return OALCIHKKNIO(num, ref PJBBFJBCHIC);
		}
		List<uint> list = JsonConvert.DeserializeObject<List<uint>>(value);
		if (list == null || list.Count < num)
		{
			return OALCIHKKNIO(num, ref PJBBFJBCHIC);
		}
		PJBBFJBCHIC = list.GetRange(0, num).ToArray();
		return true;
	}

	public static List<EOICOPLMKAL> MCKFLLBPBFH(int DFOJMJKMFLP, bool EPMFBMJHMEA, params MPCAJCHHCDK[] NPAMEBBOBLJ)
	{
		List<EOICOPLMKAL> list = (from x in Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK()
			orderby x.IHEAEIAIEAK descending
			select x).ThenBy((Func<EOICOPLMKAL, long>)((EOICOPLMKAL x) =>
		{
			//IL_0004: Expected Obj, but got I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0003: Read out of bounds.*/;
		})).ToList();
		List<EOICOPLMKAL> list2 = new List<EOICOPLMKAL>();
		MPCAJCHHCDK[] array = NPAMEBBOBLJ;
		for (int num = 0; num < array.Length; num++)
		{
			MPCAJCHHCDK bLBAOLKJKLI = array[num];
			GFOINMHDAKN nJGKLIMANLD = bLBAOLKJKLI.NJGKLIMANLD;
			if (nJGKLIMANLD != GFOINMHDAKN.Empty)
			{
				if (AAPDKAEPCMK.TryGetValue(nJGKLIMANLD, out var value))
				{
					value.AFIIEOFOINC(bLBAOLKJKLI);
				}
				else
				{
					ICGIBJMKKJL.HCACLDKOOCC("没有此筛选器, type:{0}", nJGKLIMANLD);
				}
			}
		}
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			EOICOPLMKAL eOICOPLMKAL = list.get_Item(num2);
			bool flag = true;
			array = NPAMEBBOBLJ;
			for (int num = 0; num < array.Length; num++)
			{
				GFOINMHDAKN nJGKLIMANLD2 = array[num].NJGKLIMANLD;
				if (nJGKLIMANLD2 == GFOINMHDAKN.Empty)
				{
					continue;
				}
				if (AAPDKAEPCMK.TryGetValue(nJGKLIMANLD2, out var value2))
				{
					flag = value2.HJGEEPHJFBJ(eOICOPLMKAL);
					if (!flag)
					{
						break;
					}
				}
				else
				{
					ICGIBJMKKJL.HCACLDKOOCC("没有此筛选器, type:{0}", nJGKLIMANLD2);
				}
			}
			if (flag)
			{
				list2.Add(eOICOPLMKAL);
				if (list2.Count == DFOJMJKMFLP)
				{
					break;
				}
			}
		}
		int num3 = DFOJMJKMFLP - list2.Count;
		if (num3 == 0 || !EPMFBMJHMEA)
		{
			return list2;
		}
		for (int num4 = 0; num4 < num3; num4++)
		{
			list2.Add(null);
		}
		return list2;
	}

	public static bool FFJCPKDOHKF(uint DHIALHLNLFH, out int APJEAGOCGHJ)
	{
		foreach (CACGJCOJEBI item in DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>().MIILBLCEIFN)
		{
			if (item.OBABGIKACIM == DHIALHLNLFH)
			{
				APJEAGOCGHJ = item.JPHLHPBOONC;
				return true;
			}
		}
		APJEAGOCGHJ = 0;
		return false;
	}

	public static Dictionary<uint, long> MKKDINCHEDO()
	{
		EJJKNHGDALD eJJKNHGDALD = DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>();
		Dictionary<uint, long> dictionary = new Dictionary<uint, long>();
		foreach (KeyValuePair<uint, long> item in eJJKNHGDALD.MHDJJFBJMPM)
		{
			long value = item.Value;
			if (value > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
			{
				dictionary.Add(item.Key, value);
			}
		}
		return dictionary;
	}

	public static void HBACHCIMDGN(int FEEFMPNHIOM, ref List<EOICOPLMKAL> PLDNADKNAIA)
	{
		KKAINGGDPPD kKAINGGDPPD = new KKAINGGDPPD();
		kKAINGGDPPD.element = FEEFMPNHIOM;
		ODFJGJAIDGE((PCODPEIDJAH gunData) => kKAINGGDPPD.element == -1 || gunData.FEEFMPNHIOM == kKAINGGDPPD.element, ref PLDNADKNAIA);
	}

	public static void MHCJCHNHKKM(KCFANEKNEHK AOOMDAPOHIG, int CNIAKPFKFJF, bool PBGHLEEGPKM, int FEEFMPNHIOM, List<EOICOPLMKAL> MNHLILFDAFE, ref List<EOICOPLMKAL> NCBOKLFHHEB)
	{
		DECCDGGBDBJ CS_0024_003C_003E8__locals6 = new DECCDGGBDBJ();
		CS_0024_003C_003E8__locals6.teamData = AOOMDAPOHIG;
		CS_0024_003C_003E8__locals6.element = FEEFMPNHIOM;
		CS_0024_003C_003E8__locals6.difficulty = CNIAKPFKFJF;
		CS_0024_003C_003E8__locals6.judgeCd = PBGHLEEGPKM;
		NCBOKLFHHEB.Clear();
		if (CS_0024_003C_003E8__locals6.teamData.BDFCKFKNCJN)
		{
			NCBOKLFHHEB.AddRange(MNHLILFDAFE);
			return;
		}
		NCBOKLFHHEB.AddRange(MNHLILFDAFE);
		List<(EOICOPLMKAL, int)> list = NCBOKLFHHEB.Select((EOICOPLMKAL item, int index) => (Item: item, OriginalIndex: index)).ToList();
		list.Sort(((EOICOPLMKAL Item, int OriginalIndex) x, (EOICOPLMKAL Item, int OriginalIndex) y) =>
		{
			int num2 = CS_0024_003C_003E8__locals6.FOCCPFKPANF(x.Item, y.Item);
			return (num2 == 0) ? x.OriginalIndex.CompareTo(y.OriginalIndex) : num2;
		});
		for (int num = 0; num < NCBOKLFHHEB.Count; num++)
		{
			NCBOKLFHHEB.set_Item(num, list.get_Item(num).Item1);
		}
	}

	private static void KAHCLJJMLKL(NODFEJPDEFA HOEMBIBGEPF, RepeatedField<uint> MJBCLIGOCKL)
	{
		string value = ((object)MJBCLIGOCKL.ToList()).NGIDNAJGJGE();
		switch (HOEMBIBGEPF)
		{
		case NODFEJPDEFA.DzWeekly:
			PlayerPrefs.SetString(IBEAMBAAIAC, value);
			break;
		case NODFEJPDEFA.DzEthnic:
			PlayerPrefs.SetString(CPLCELPHCPN, value);
			break;
		}
	}

	private static void GNHNEIEHKFC()
	{
		PNMNLPJHEFC = new List<LCMODEIGHAC>();
		string[] array = LKPKEOCIFAI.FNDKCHDODEH.LKOFAKIIFLN.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			LCMODEIGHAC lCMODEIGHAC = LCMODEIGHAC.DHNJGOJFJMN(array[i], i);
			if (lCMODEIGHAC != null)
			{
				PNMNLPJHEFC.Add(lCMODEIGHAC);
			}
		}
	}

	public static int ADAJBPBOHOJ(int CNIAKPFKFJF)
	{
		if (CNIAKPFKFJF == 0)
		{
			return 0;
		}
		return (int)(LKPKEOCIFAI.NOMDPEKBLPH.GetDataById(CNIAKPFKFJF)?.GAAMDLMPNJA ?? 0);
	}

	public static bool BAOHNOOFGJG(int ENPGNJGALOD, out KCFANEKNEHK IKHILIFMKHL, out uint DHIALHLNLFH)
	{
		if (PNMNLPJHEFC == null)
		{
			GNHNEIEHKFC();
		}
		DHIALHLNLFH = 0u;
		IKHILIFMKHL = null;
		LCMODEIGHAC lCMODEIGHAC = null;
		for (int i = 0; i < PNMNLPJHEFC.Count; i++)
		{
			lCMODEIGHAC = PNMNLPJHEFC.get_Item(i);
			uint oBABGIKACIM = lCMODEIGHAC.OBABGIKACIM;
			FFJCPKDOHKF(oBABGIKACIM, out var APJEAGOCGHJ);
			if (APJEAGOCGHJ == 0)
			{
				DHIALHLNLFH = oBABGIKACIM;
				break;
			}
		}
		if (DHIALHLNLFH == 0)
		{
			return false;
		}
		PHLIBJFBCGE(DHIALHLNLFH, out var APJEAGOCGHJ2);
		if (lCMODEIGHAC.DCCEHPDGNOM <= APJEAGOCGHJ2)
		{
			return false;
		}
		List<uint> fOGDIGADEFL = lCMODEIGHAC.FOGDIGADEFL;
		if (fOGDIGADEFL == null)
		{
			return false;
		}
		List<EOICOPLMKAL> list = new List<EOICOPLMKAL>();
		for (int j = 0; j < fOGDIGADEFL.Count; j++)
		{
			uint num = fOGDIGADEFL.get_Item(j);
			if (LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(num) != null)
			{
				EOICOPLMKAL item = EOICOPLMKAL.PGNLCLGAJCO(num);
				list.Add(item);
			}
		}
		if (list.Count < ENPGNJGALOD)
		{
			LoggerHelper.ErrorFormat("配置数量少于需要人形数量");
			return false;
		}
		IKHILIFMKHL = KCFANEKNEHK.KEOHCGODJBM(list, GEKEBBMFKJH: true);
		return true;
	}

	public static void CEHJNHDMMMJ(KCFANEKNEHK AOOMDAPOHIG, int BHPBMJDECFP, ref List<EOICOPLMKAL> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		List<EOICOPLMKAL> list = null;
		list = ((!AOOMDAPOHIG.BDFCKFKNCJN) ? Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK() : AOOMDAPOHIG.FJJCGMPCCFB);
		for (int i = 0; i < list.Count; i++)
		{
			PCODPEIDJAH pCODPEIDJAH = list.get_Item(i).GOPBIHCCKAD;
			if (BHPBMJDECFP == 0 || pCODPEIDJAH.NLICOIEBJDC == BHPBMJDECFP)
			{
				PLDNADKNAIA.Add(list.get_Item(i));
			}
		}
	}

	public static bool DPJILBEGDKF(uint JADCMPDGHGH, out long LMPKNNDBFFF)
	{
		Dictionary<uint, long> dictionary = MKKDINCHEDO();
		foreach (uint item in Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(JADCMPDGHGH))
		{
			if (dictionary.TryGetValue(item, out LMPKNNDBFFF) && LMPKNNDBFFF - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > 0)
			{
				return true;
			}
		}
		LMPKNNDBFFF = 0L;
		return false;
	}

	public static uint IPLHBCDKACG()
	{
		return 1001u;
	}

	private static int MOMNIGLIBHI(uint DIKGEGCBPNH, uint IKPJFAAONCM)
	{
		bool flag = DPJILBEGDKF(DIKGEGCBPNH, out var LMPKNNDBFFF);
		bool flag2 = DPJILBEGDKF(IKPJFAAONCM, out var LMPKNNDBFFF2);
		if (flag & flag2)
		{
			if (LMPKNNDBFFF2 < LMPKNNDBFFF)
			{
				return 1;
			}
			if (LMPKNNDBFFF2 > LMPKNNDBFFF)
			{
				return -1;
			}
			return 1;
		}
		if (flag && !flag2)
		{
			return 1;
		}
		if (!flag & flag2)
		{
			return -1;
		}
		return 0;
	}

	public static bool PHLIBJFBCGE(uint DHIALHLNLFH, out int APJEAGOCGHJ)
	{
		foreach (CACGJCOJEBI item in DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>().MIILBLCEIFN)
		{
			if (item.OBABGIKACIM == DHIALHLNLFH)
			{
				APJEAGOCGHJ = item.DLNMMODBIIJ;
				return true;
			}
		}
		APJEAGOCGHJ = 0;
		return false;
	}

	public static bool FPGOIBFEEHA(uint DHIALHLNLFH)
	{
		if (PNMNLPJHEFC == null)
		{
			GNHNEIEHKFC();
		}
		foreach (LCMODEIGHAC item in PNMNLPJHEFC)
		{
			if (item.OBABGIKACIM == DHIALHLNLFH)
			{
				return true;
			}
		}
		return false;
	}

	public static long OHLMGCHHGKF(int CNIAKPFKFJF, int ENPGNJGALOD)
	{
		List<EOICOPLMKAL> list = MCKFLLBPBFH(ENPGNJGALOD, false, MPCAJCHHCDK.KNPEFBKLONE(), MPCAJCHHCDK.OADDBOKFHNE(CNIAKPFKFJF));
		int num = ENPGNJGALOD - list.Count;
		if (num == 0)
		{
			return 0L;
		}
		return EMDJNCONAFP(num, CNIAKPFKFJF);
	}

	public static long EMDJNCONAFP(int LGBKMADJNPD, int CNIAKPFKFJF)
	{
		DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>();
		Dictionary<uint, long> dictionary = MKKDINCHEDO();
		if (LGBKMADJNPD < 0 || LGBKMADJNPD > dictionary.Count)
		{
			LoggerHelper.InfoFormat("需要获取的倒数第{0}个cd人形超出所有cd人形的范围", LGBKMADJNPD);
			return 0L;
		}
		int num = ADAJBPBOHOJ(CNIAKPFKFJF);
		List<long> list = new List<long>();
		foreach (KeyValuePair<uint, long> item in dictionary)
		{
			uint key = item.Key;
			long value = item.Value;
			if (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(key)?.JJDBINEHHEK >= num)
			{
				list.Add(value);
			}
		}
		if (list.Count < LGBKMADJNPD)
		{
			LoggerHelper.InfoFormat("需要获取的倒数第{0}个cd人形超出所有满足等级的cd人形的范围", LGBKMADJNPD);
			return 0L;
		}
		list.Sort();
		return list.get_Item(LGBKMADJNPD - 1);
	}

	public static List<EOICOPLMKAL> NFDDMIOFKJB(IList<uint> EGEPAPIPAOE, int ENPGNJGALOD, uint JCHOMONDHAK)
	{
		if (EGEPAPIPAOE == null)
		{
			return null;
		}
		List<EOICOPLMKAL> list = null;
		foreach (uint item in EGEPAPIPAOE)
		{
			EOICOPLMKAL eOICOPLMKAL = null;
			if (JCHOMONDHAK == 0)
			{
				uint num = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(item);
				eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
			}
			else
			{
				if (!DMAIBPDOCDD.PLFEPCEOJHB.BAOHNOOFGJG((int)(JCHOMONDHAK - 1), out var GBBGJIHLGHK) || item == 0)
				{
					continue;
				}
				JABKANNGELA jABKANNGELA = GBBGJIHLGHK.DEHPDKDDMCN(item);
				if (jABKANNGELA == null)
				{
					continue;
				}
				eOICOPLMKAL = EOICOPLMKAL.HDKOLHJFODF(jABKANNGELA);
			}
			if (eOICOPLMKAL != null)
			{
				if (list == null)
				{
					list = new List<EOICOPLMKAL>();
				}
				list.Add(eOICOPLMKAL);
				if (list.Count == ENPGNJGALOD)
				{
					break;
				}
			}
		}
		if (list == null)
		{
			if (JCHOMONDHAK == 0)
			{
				return list;
			}
			list = new List<EOICOPLMKAL>();
		}
		for (int i = list.Count; i < ENPGNJGALOD; i++)
		{
			list.Add(null);
		}
		return list;
	}

	public static bool ANEHJMLGDEG(int CNIAKPFKFJF, int JJDBINEHHEK)
	{
		return JJDBINEHHEK >= ADAJBPBOHOJ(CNIAKPFKFJF);
	}

	public static void KAHCLJJMLKL(NODFEJPDEFA HOEMBIBGEPF, KCFANEKNEHK GBBGJIHLGHK)
	{
		if (GBBGJIHLGHK.LOGFDMFPNFI() >= GBBGJIHLGHK.GBDOJHNLANF)
		{
			KAHCLJJMLKL(HOEMBIBGEPF, GBBGJIHLGHK.NNLNCDFHMCM);
		}
	}

	private static int FFBBJACFLJK(uint FEEFMPNHIOM, uint ICNHGIOIJOK, uint JKHGNOGEDHG)
	{
		bool flag = EOICOPLMKAL.OMGACANCKJM(ICNHGIOIJOK, FEEFMPNHIOM);
		bool flag2 = EOICOPLMKAL.OMGACANCKJM(JKHGNOGEDHG, FEEFMPNHIOM);
		if (flag == flag2)
		{
			return 0;
		}
		if (!flag)
		{
			return 1;
		}
		return -1;
	}

	private static bool OALCIHKKNIO(int ENPGNJGALOD, ref uint[] PJBBFJBCHIC)
	{
		List<EOICOPLMKAL> list = (from x in Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK()
			orderby x.IHEAEIAIEAK descending
			select x).ThenBy((Func<EOICOPLMKAL, long>)((EOICOPLMKAL x) =>
		{
			//IL_0004: Expected Obj, but got I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0003: Read out of bounds.*/;
		})).ToList();
		if (list.Count == 0)
		{
			PJBBFJBCHIC = null;
			return false;
		}
		int num = Mathf.Min(ENPGNJGALOD, list.Count);
		list = list.GetRange(0, num);
		PJBBFJBCHIC = new uint[num];
		for (int num2 = 0; num2 < num; num2++)
		{
			PJBBFJBCHIC[num2] = (uint)list.get_Item(num2).IHCHOJFOAAJ;
		}
		return true;
	}

	public static void PKDIMBMDDDC(KCFANEKNEHK AOOMDAPOHIG, int FEEFMPNHIOM, ref List<EOICOPLMKAL> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		List<EOICOPLMKAL> list = null;
		list = ((!AOOMDAPOHIG.BDFCKFKNCJN) ? Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK() : AOOMDAPOHIG.FJJCGMPCCFB);
		for (int i = 0; i < list.Count; i++)
		{
			PCODPEIDJAH pCODPEIDJAH = list.get_Item(i).GOPBIHCCKAD;
			if (FEEFMPNHIOM == -1 || EOICOPLMKAL.OMGACANCKJM(pCODPEIDJAH.FEEFMPNHIOM, (uint)FEEFMPNHIOM))
			{
				PLDNADKNAIA.Add(list.get_Item(i));
			}
		}
	}

	private static int APCHGDNDPFE(int CNIAKPFKFJF, int EIBKKKCFBLG, int MDPFPIKLGKD)
	{
		bool flag = ANEHJMLGDEG(CNIAKPFKFJF, EIBKKKCFBLG);
		bool flag2 = ANEHJMLGDEG(CNIAKPFKFJF, MDPFPIKLGKD);
		if (flag ^ flag2)
		{
			if (flag2)
			{
				return 1;
			}
			return -1;
		}
		return 0;
	}

	public static bool KBNENIPIEPK(ref uint[] PJBBFJBCHIC)
	{
		int num = 5;
		string value = PlayerPrefs.GetString(CPLCELPHCPN, string.Empty);
		if (string.IsNullOrWhiteSpace(value))
		{
			return OALCIHKKNIO(num, ref PJBBFJBCHIC);
		}
		List<uint> list = JsonConvert.DeserializeObject<List<uint>>(value);
		if (list == null || list.Count < num)
		{
			return OALCIHKKNIO(num, ref PJBBFJBCHIC);
		}
		PJBBFJBCHIC = list.ToArray();
		return true;
	}

	private static int HCODMONAJAA(KCFANEKNEHK AOOMDAPOHIG, uint DIKGEGCBPNH, uint IKPJFAAONCM)
	{
		(bool, int) tuple = AOOMDAPOHIG.NFFFPGENLKB(DIKGEGCBPNH);
		(bool, int) tuple2 = AOOMDAPOHIG.NFFFPGENLKB(IKPJFAAONCM);
		if (tuple.Item1 || tuple2.Item1)
		{
			if (tuple.Item1 && tuple2.Item1 && tuple2.Item2 < tuple.Item2)
			{
				return 1;
			}
			if (!tuple.Item1 && tuple2.Item1)
			{
				return 1;
			}
			return -1;
		}
		return 0;
	}

	private static void ODFJGJAIDGE(Func<PCODPEIDJAH, bool> MODJLNFBHEH, ref List<EOICOPLMKAL> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		LKPKEOCIFAI.GEMJPDLAIME.ForcePreLoadAll();
		LKPKEOCIFAI.PEDBKAPFHAB.ForcePreLoadAll();
		foreach (LKMMKJBBGOL item in LKPKEOCIFAI.GEMJPDLAIME.GetList())
		{
			if (item == null)
			{
				continue;
			}
			uint num = item.IHCHOJFOAAJ;
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num, ignoreEmpty: true);
			if (dataById != null && (MODJLNFBHEH == null || MODJLNFBHEH(dataById)))
			{
				uint eICKOKPLAJM = ((item.JLIBOCHGJIE != 0) ? item.JLIBOCHGJIE : item.AOPGIGPCOOF);
				EOICOPLMKAL eOICOPLMKAL = EOICOPLMKAL.LKGMMCOEACJ(num, eICKOKPLAJM);
				if (eOICOPLMKAL != null && eOICOPLMKAL.GOPBIHCCKAD != null)
				{
					PLDNADKNAIA.Add(eOICOPLMKAL);
				}
			}
		}
	}

	public static string LMPOEEDIBPD(int LLHOLOLDGHL)
	{
		if (!IMDFONFBIIK.TryGetValue(LLHOLOLDGHL, out var value))
		{
			ICGIBJMKKJL.HCACLDKOOCC("意外的rank值:{0}", LLHOLOLDGHL);
			return string.Empty;
		}
		RepeatedField<string> repeatedField = LKPKEOCIFAI.NFHGNKKDPII.IKCKCEMHCDB;
		if (LLHOLOLDGHL < 1 || LLHOLOLDGHL > repeatedField.Length)
		{
			ICGIBJMKKJL.HCACLDKOOCC("意外的rank值:{0}", LLHOLOLDGHL);
			return string.Empty;
		}
		string text = repeatedField[LLHOLOLDGHL - 1];
		string text2 = HOMJKCMHFCE.OEFJKLGKDEC(value);
		return "<color=#" + text + ">" + text2 + "</color>";
	}
}
