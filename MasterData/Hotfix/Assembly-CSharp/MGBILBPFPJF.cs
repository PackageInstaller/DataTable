using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;

public static class MGBILBPFPJF
{
	[CompilerGenerated]
	private sealed class PMMKLCGBBHF
	{
		public Action<IICHMKNFKGC> callback;

		internal void EEDMNIDNFBL(bool dirty, uint gun_id, IICHMKNFKGC preset)
		{
			callback?.Invoke(preset);
		}

		public PMMKLCGBBHF()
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

	private const int DGAFKAPCFHJ = 16777215;

	private static Dictionary<uint, uint[]> FLNPFBDCNPC;

	public static readonly Dictionary<int, string> PMHDKDJEANK = new Dictionary<int, string>
	{
		{
			0,
			HOMJKCMHFCE.OEFJKLGKDEC(580075)
		},
		{
			1,
			HOMJKCMHFCE.OEFJKLGKDEC(580074)
		}
	};

	private static Dictionary<uint, Dictionary<uint, List<DHNPOBCKALI>>> HNHHLIJEJPJ;

	public static Dictionary<uint, uint[]> IMFAIAIAPDK
	{
		get
		{
			if (FLNPFBDCNPC == null)
			{
				List<PMONILPBMEA> list = LKPKEOCIFAI.OHBDIPIBKBI.GetList();
				FLNPFBDCNPC = new Dictionary<uint, uint[]>(list.Count);
				list.Sort((PMONILPBMEA x, PMONILPBMEA y) => x.IHCHOJFOAAJ.CompareTo(y.IHCHOJFOAAJ));
				foreach (PMONILPBMEA item in list)
				{
					FLNPFBDCNPC.Add(item.IHCHOJFOAAJ, item.PIDPCOGGPBA.ToArray());
				}
			}
			return FLNPFBDCNPC;
		}
	}

	public static uint GBLJBBBJGDH(this MLMMPABNOGP NNCOHMGCOJD)
	{
		return (NNCOHMGCOJD.HHDMKNODOHB & 0xFFFFFF) >> 1;
	}

	public static void EPMAMHFFCJB(this IICHMKNFKGC LHLNGPHLMOB, uint ONJABLODIBF, uint EEIIDNHPNJB)
	{
		LHLNGPHLMOB.NLMMHHLJCED = (ONJABLODIBF << 8) | EEIIDNHPNJB;
	}

	public static void OPNJBDHJNAB(int JONOLPJOCKG, uint GLMHFKJLMDP, uint MIGNINMBJFH, List<uint> FGJIMDMJBCA, IICHMKNFKGC LHLNGPHLMOB, Action<bool, uint, IICHMKNFKGC> JJKNCOLEFOO, Action<uint, List<uint>, List<uint>> MGGOBIMHNBB = null)
	{
		JLAGCKLLMEN(new HCDKBDPHELP.MNKPJEOGJJE
		{
			OMPKIALFHKL = GLMHFKJLMDP,
			OCIDOHDCKOC = MIGNINMBJFH,
			DNDNKIGPCDN = FGJIMDMJBCA,
			LBPJFICJPJO = LHLNGPHLMOB,
			BOFNDDFNGMD = JONOLPJOCKG,
			FEFEIAODBJD = JJKNCOLEFOO,
			CHFCMMOKHBF = MGGOBIMHNBB,
			BFPDEPBEOAK = HCDKBDPHELP.FJIGECJHBBE.Formation
		});
	}

	public static uint DJBOAIKMGDC(this MLMMPABNOGP NNCOHMGCOJD)
	{
		return NNCOHMGCOJD.HHDMKNODOHB >> 24;
	}

	public static bool PPCOPKPBGPJ(EOICOPLMKAL HFFBNOLPGEK, IICHMKNFKGC LHLNGPHLMOB)
	{
		List<uint> list = new List<uint>();
		foreach (uint item in HFFBNOLPGEK.DHANAGEHHOM.IPBAKPFEIOL)
		{
			list.Add(item);
		}
		foreach (uint item2 in HFFBNOLPGEK.DHANAGEHHOM.FMJKKLNJBLA)
		{
			list.Add(item2);
		}
		List<uint> list2 = PKJJFFIGDBB(HFFBNOLPGEK.OMPKIALFHKL, HFFBNOLPGEK.KKEKLOFIBOE, list);
		foreach (KBKDCPKCMCA value in LHLNGPHLMOB.EOGOGNBFFAG.Values)
		{
			foreach (MLMMPABNOGP item3 in value.PCADMFCELAG)
			{
				if (!list2.Contains(BOEJKPDMCBH(item3)))
				{
					return false;
				}
			}
		}
		return true;
	}

	public static void NJANGIBCLGM(this IICHMKNFKGC LHLNGPHLMOB, uint IMBDBDFDNLH)
	{
		LHLNGPHLMOB.NLMMHHLJCED |= IMBDBDFDNLH << 8;
	}

	public static uint BOEJKPDMCBH(this MLMMPABNOGP NNCOHMGCOJD)
	{
		return NNCOHMGCOJD.BOEJKPDMCBH;
	}

	public static int IEIHDHPJCHB(HOOKCBGHHLC AIKBJPMLPEI)
	{
		foreach (KeyValuePair<uint, uint[]> item in IMFAIAIAPDK)
		{
			for (int i = 0; i < item.Value.Length; i++)
			{
				uint num = item.Value[i];
				if ((AIKBJPMLPEI.PIDPCOGGPBA & num) == num)
				{
					return (int)item.Key;
				}
			}
		}
		return 1;
	}

	public static void PNEEKJLPBCF(EOICOPLMKAL HFFBNOLPGEK, IICHMKNFKGC LHLNGPHLMOB, int JONOLPJOCKG, Action<IICHMKNFKGC> JJKNCOLEFOO, Action PEBLCKPHGOJ, Action KAAICMNMDKP)
	{
		PMMKLCGBBHF CS_0024_003C_003E8__locals2 = new PMMKLCGBBHF();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		List<uint> list = new List<uint>(6);
		for (int i = 0; i < 3; i++)
		{
			if (i < HFFBNOLPGEK.DHANAGEHHOM.IPBAKPFEIOL.Count)
			{
				list.Add(HFFBNOLPGEK.DHANAGEHHOM.IPBAKPFEIOL[i]);
			}
			else
			{
				list.Add(0u);
			}
		}
		for (int j = 0; j < 3; j++)
		{
			if (j < HFFBNOLPGEK.DHANAGEHHOM.FMJKKLNJBLA.Count)
			{
				list.Add(HFFBNOLPGEK.DHANAGEHHOM.FMJKKLNJBLA[j]);
			}
			else
			{
				list.Add(0u);
			}
		}
		JLAGCKLLMEN(new HCDKBDPHELP.MNKPJEOGJJE
		{
			OMPKIALFHKL = (uint)HFFBNOLPGEK.ABJMLBBDLJF,
			OCIDOHDCKOC = HFFBNOLPGEK.KKEKLOFIBOE,
			DNDNKIGPCDN = list,
			LBPJFICJPJO = LHLNGPHLMOB,
			FEFEIAODBJD = (bool dirty, uint gun_id, IICHMKNFKGC preset) =>
			{
				CS_0024_003C_003E8__locals2.callback?.Invoke(preset);
			},
			DNCCFPAPMGL = KAAICMNMDKP,
			BFPDEPBEOAK = HCDKBDPHELP.FJIGECJHBBE.Battle,
			BOFNDDFNGMD = JONOLPJOCKG
		}, PEBLCKPHGOJ);
	}

	public static bool LPCOIPPACDF(this IICHMKNFKGC LHLNGPHLMOB)
	{
		if (LHLNGPHLMOB.EOGOGNBFFAG != null)
		{
			foreach (KBKDCPKCMCA value in LHLNGPHLMOB.EOGOGNBFFAG.Values)
			{
				foreach (MLMMPABNOGP item in value.PCADMFCELAG)
				{
					if (!item.LPCOIPPACDF())
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public static void IOCIJGEPBOH(EOICOPLMKAL HFFBNOLPGEK, ref IICHMKNFKGC LHLNGPHLMOB, bool MMDMDCHOPDJ = true, bool GMHLEHJJKHF = true)
	{
		List<uint> list = new List<uint>();
		foreach (uint item in HFFBNOLPGEK.DHANAGEHHOM.IPBAKPFEIOL)
		{
			list.Add(item);
		}
		foreach (uint item2 in HFFBNOLPGEK.DHANAGEHHOM.FMJKKLNJBLA)
		{
			list.Add(item2);
		}
		IOCIJGEPBOH(HFFBNOLPGEK.OMPKIALFHKL, HFFBNOLPGEK.KKEKLOFIBOE, list, ref LHLNGPHLMOB, MMDMDCHOPDJ, GMHLEHJJKHF);
	}

	public static void AEICKLGAAHM(this MLMMPABNOGP NNCOHMGCOJD, uint FJNMJHHEEME)
	{
		if (FJNMJHHEEME == 0)
		{
			NNCOHMGCOJD.HHDMKNODOHB &= 16777215u;
		}
		else
		{
			NNCOHMGCOJD.HHDMKNODOHB |= FJNMJHHEEME << 24;
		}
	}

	public static bool DPLHANJFICF(this IICHMKNFKGC LHLNGPHLMOB)
	{
		if (LHLNGPHLMOB == null)
		{
			return true;
		}
		if (LHLNGPHLMOB.NLMMHHLJCED == 257 && (LHLNGPHLMOB.EOGOGNBFFAG == null || LHLNGPHLMOB.EOGOGNBFFAG.Count == 0))
		{
			return true;
		}
		return false;
	}

	private static void JLAGCKLLMEN(HCDKBDPHELP.MNKPJEOGJJE BLBAOLKJKLI, Action LEGMGDPOEME = null)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(BLBAOLKJKLI.OMPKIALFHKL);
		if (dataById == null)
		{
			LoggerHelper.Error($"GunData {BLBAOLKJKLI.OMPKIALFHKL} is null, can not open UIAiPresetPanel");
		}
		else if (dataById.HALJECHLBOP)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(580080));
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAiPresetPanel, BLBAOLKJKLI, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, LEGMGDPOEME);
		}
	}

	public static void HPAGBEDHIPK(JAHFLAFPBBB.CDGBIGLCLLK.FNLNHAEKLPB LHLNGPHLMOB, string NMOHHOIOHNE, bool NKGGHPAMPLD)
	{
		List<uint> list = new List<uint>(6);
		for (int i = 0; i < 3; i++)
		{
			if (i < LHLNGPHLMOB.LHLENCIEOID.Count)
			{
				list.Add(LHLNGPHLMOB.LHLENCIEOID[i]);
			}
			else
			{
				list.Add(0u);
			}
		}
		for (int j = 0; j < 3; j++)
		{
			if (j < LHLNGPHLMOB.BLJGKJMFDLC.Count)
			{
				list.Add(LHLNGPHLMOB.BLJGKJMFDLC[j]);
			}
			else
			{
				list.Add(0u);
			}
		}
		uint oCIDOHDCKOC = MLDAFJNLOII(LHLNGPHLMOB.OMPKIALFHKL, LHLNGPHLMOB.EEFPHMEGNJB);
		JLAGCKLLMEN(new HCDKBDPHELP.MNKPJEOGJJE
		{
			OMPKIALFHKL = LHLNGPHLMOB.OMPKIALFHKL,
			OCIDOHDCKOC = oCIDOHDCKOC,
			DNDNKIGPCDN = list,
			BOFNDDFNGMD = -1,
			LBPJFICJPJO = LHLNGPHLMOB.CPBDPOOOANG,
			BFPDEPBEOAK = (NKGGHPAMPLD ? HCDKBDPHELP.FJIGECJHBBE.Preview : HCDKBDPHELP.FJIGECJHBBE.Share),
			CKMEDHEBFNJ = NMOHHOIOHNE
		});
	}

	public static void FBBFMHEKEAN(EOICOPLMKAL HFFBNOLPGEK)
	{
		List<uint> list = new List<uint>(6);
		for (int i = 0; i < 3; i++)
		{
			if (i < HFFBNOLPGEK.DHANAGEHHOM.IPBAKPFEIOL.Count)
			{
				list.Add(HFFBNOLPGEK.DHANAGEHHOM.IPBAKPFEIOL[i]);
			}
			else
			{
				list.Add(0u);
			}
		}
		for (int j = 0; j < 3; j++)
		{
			if (j < HFFBNOLPGEK.DHANAGEHHOM.FMJKKLNJBLA.Count)
			{
				list.Add(HFFBNOLPGEK.DHANAGEHHOM.FMJKKLNJBLA[j]);
			}
			else
			{
				list.Add(0u);
			}
		}
		JLAGCKLLMEN(new HCDKBDPHELP.MNKPJEOGJJE
		{
			OMPKIALFHKL = (uint)HFFBNOLPGEK.ABJMLBBDLJF,
			OCIDOHDCKOC = HFFBNOLPGEK.KKEKLOFIBOE,
			DNDNKIGPCDN = list,
			LBPJFICJPJO = HFFBNOLPGEK.DHANAGEHHOM.HEBPKOOKFJM,
			BFPDEPBEOAK = HCDKBDPHELP.FJIGECJHBBE.Preview
		});
	}

	public static Dictionary<uint, uint> GHIGJKCOOIO(uint GLMHFKJLMDP, uint MFEDIPDEJIO, List<uint> FGJIMDMJBCA, Dictionary<uint, int> ALIOJGHMKND)
	{
		uint mIGNINMBJFH = MLDAFJNLOII(GLMHFKJLMDP, MFEDIPDEJIO);
		List<uint> list = PKJJFFIGDBB(GLMHFKJLMDP, mIGNINMBJFH, FGJIMDMJBCA, ALIOJGHMKND, LLFAEKFBIAJ: true);
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>(8);
		foreach (uint item in list)
		{
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item);
			dictionary.Add(dataById.IHCHOJFOAAJ, (uint)dataById.CJKKIJMKKHP);
		}
		return dictionary;
	}

	public static uint GDDIBLBPLFH(this IICHMKNFKGC LHLNGPHLMOB)
	{
		uint num = 255u;
		uint num2 = LHLNGPHLMOB.NLMMHHLJCED & num;
		if (num2 != 0)
		{
			return num2;
		}
		return 1u;
	}

	public static bool ALEKEKJPOOO(uint GLMHFKJLMDP)
	{
		foreach (DKPMHDFGJFF item in LKPKEOCIFAI.GJMLDODEODO.GetList())
		{
			if (item.IHCHOJFOAAJ == GLMHFKJLMDP)
			{
				return true;
			}
		}
		return false;
	}

	private static void JMJKPGIOKGC(ref MLMMPABNOGP NNCOHMGCOJD, List<uint> DPEPHAICLOO, bool KLMKJHHOHJJ = false, bool GBNHAPMNNAC = false)
	{
		if (KLMKJHHOHJJ)
		{
			if (!DPEPHAICLOO.Contains(BOEJKPDMCBH(NNCOHMGCOJD)))
			{
				Dictionary<int, uint> dictionary = new Dictionary<int, uint>();
				foreach (uint item in DPEPHAICLOO)
				{
					HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item);
					if (dataById != null)
					{
						dictionary.set_Item(dataById.CJKKIJMKKHP, item);
					}
				}
				HOOKCBGHHLC dataById2 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(BOEJKPDMCBH(NNCOHMGCOJD));
				if (dataById2 != null && dictionary.TryGetValue(dataById2.CJKKIJMKKHP, out var value))
				{
					NNCOHMGCOJD.KJGEAFMDCND(value);
					if (NNCOHMGCOJD.GBLJBBBJGDH() != 0)
					{
						uint num = IEIHDHPJCHB(value);
						DHNPOBCKALI dataById3 = LKPKEOCIFAI.MDHNJHFBAIP.GetDataById(NNCOHMGCOJD.GBLJBBBJGDH());
						if (dataById3 != null && dataById3.HHGHHPFJCGJ == num)
						{
							if (dataById3.AJPHGLNLHEO == 1)
							{
								uint iHCHOJFOAAJ = OABLIEKNCKH(num);
								NNCOHMGCOJD.DAMFPKKIEJC(iHCHOJFOAAJ);
							}
							NNCOHMGCOJD.HKLJHEHMBNB(PPPEAFMFOCE: true);
							return;
						}
					}
					if (GBNHAPMNNAC)
					{
						uint num2 = OABLIEKNCKH(IEIHDHPJCHB(value));
						NNCOHMGCOJD.DAMFPKKIEJC(num2);
						if (num2 == 0)
						{
							NNCOHMGCOJD.HKLJHEHMBNB(PPPEAFMFOCE: false);
						}
						return;
					}
				}
				NNCOHMGCOJD.HKLJHEHMBNB(PPPEAFMFOCE: false);
			}
		}
		else
		{
			NNCOHMGCOJD.HKLJHEHMBNB(DPEPHAICLOO.Contains(BOEJKPDMCBH(NNCOHMGCOJD)));
		}
		if (BOEJKPDMCBH(NNCOHMGCOJD) != 0 && NNCOHMGCOJD.GBLJBBBJGDH() != 0)
		{
			DHNPOBCKALI dataById4 = LKPKEOCIFAI.MDHNJHFBAIP.GetDataById(NNCOHMGCOJD.GBLJBBBJGDH());
			if (dataById4 == null || dataById4.AJPHGLNLHEO == 1)
			{
				uint iHCHOJFOAAJ2 = OABLIEKNCKH(IEIHDHPJCHB(BOEJKPDMCBH(NNCOHMGCOJD)));
				NNCOHMGCOJD.DAMFPKKIEJC(iHCHOJFOAAJ2);
			}
		}
	}

	public static void NJLLILHGBCI(uint GLMHFKJLMDP, List<uint> AIPBNCBECFK, List<uint> CPGMFBDALFG)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		List<uint> list = eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL.ToList();
		List<uint> list2 = eOICOPLMKAL.DHANAGEHHOM.FMJKKLNJBLA.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != 0 && list.get_Item(i) != AIPBNCBECFK.get_Item(i))
			{
				Singleton<IPOOJMGOLIE>.Instance.IADFFFCLAFA(GLMHFKJLMDP, (uint)i, list.get_Item(i));
			}
		}
		for (int j = 0; j < list2.Count; j++)
		{
			if (list2.get_Item(j) != 0 && list2.get_Item(j) != CPGMFBDALFG.get_Item(j))
			{
				Singleton<IPOOJMGOLIE>.Instance.IADFFFCLAFA(GLMHFKJLMDP, (uint)j, list2.get_Item(j));
			}
		}
		for (int k = 0; k < AIPBNCBECFK.Count; k++)
		{
			if (AIPBNCBECFK.get_Item(k) != 0 && list.get_Item(k) != AIPBNCBECFK.get_Item(k))
			{
				Singleton<IPOOJMGOLIE>.Instance.IADFFFCLAFA(GLMHFKJLMDP, (uint)k, AIPBNCBECFK.get_Item(k));
			}
		}
		for (int l = 0; l < CPGMFBDALFG.Count; l++)
		{
			if (CPGMFBDALFG.get_Item(l) != 0 && list2.get_Item(l) != CPGMFBDALFG.get_Item(l))
			{
				Singleton<IPOOJMGOLIE>.Instance.IADFFFCLAFA(GLMHFKJLMDP, (uint)l, CPGMFBDALFG.get_Item(l));
			}
		}
	}

	public static uint OABLIEKNCKH(uint MKADKIIGJDF)
	{
		if (HNHHLIJEJPJ == null)
		{
			HMHKKDDANLE();
		}
		if (HNHHLIJEJPJ.TryGetValue(MKADKIIGJDF, out var value))
		{
			uint num = uint.MaxValue;
			foreach (uint key in value.Keys)
			{
				if (key < num)
				{
					num = key;
				}
			}
			if (value.get_Item(num).Count > 0)
			{
				return value.get_Item(num).get_Item(0).IHCHOJFOAAJ;
			}
		}
		return 0u;
	}

	public static void PKJJFFIGDBB(ref List<uint> DMNKHLMCFBD, uint GLMHFKJLMDP, uint MIGNINMBJFH, List<uint> FGJIMDMJBCA, Dictionary<uint, int> ALIOJGHMKND = null, bool LLFAEKFBIAJ = false)
	{
		DMNKHLMCFBD.Clear();
		Dictionary<uint, uint[]> dictionary = null;
		if (MIGNINMBJFH != 0)
		{
			INANBOKMMBD dataById = LKPKEOCIFAI.FGIBHMGMGCN.GetDataById(MIGNINMBJFH);
			if (dataById != null)
			{
				if (string.IsNullOrEmpty(dataById.GIHEBPNAADI))
				{
					LoggerHelper.Error($"gun_grade表格中{GLMHFKJLMDP}没有配置skill_cancustom");
				}
				else
				{
					DMNKHLMCFBD = dataById.GIHEBPNAADI.EFBKMCNFOGB<uint>();
				}
				if (!LLFAEKFBIAJ && dataById.CPDKKCOMAMD != 0 && BKNGDPLPPCJ.EPACCFGHBMA(dataById.IHCHOJFOAAJ))
				{
					DMNKHLMCFBD.Add(dataById.CPDKKCOMAMD);
				}
				if (!string.IsNullOrEmpty(dataById.ANDBJIDMFFP))
				{
					dictionary = dataById.ANDBJIDMFFP.CHOJEAHLGBF();
				}
			}
			else
			{
				LoggerHelper.Error("grade_id出错");
			}
		}
		else
		{
			LoggerHelper.Error("grade_id出错");
		}
		IEnumerable<uint> enumerable = FGJIMDMJBCA;
		if (!LLFAEKFBIAJ)
		{
			enumerable = from id in FGJIMDMJBCA.Distinct()
				orderby id
				select id;
		}
		foreach (uint item2 in enumerable)
		{
			if (item2 == 0)
			{
				continue;
			}
			if (dictionary != null && dictionary.TryGetValue(item2, out var value))
			{
				uint[] array = value;
				foreach (uint item in array)
				{
					DMNKHLMCFBD.Add(item);
				}
			}
			NDODIDCKCDK dataById2 = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(item2);
			if (dataById2 != null && dataById2.NKICGHKAPFF == 1)
			{
				DEHPPKFGHFD dataById3 = LKPKEOCIFAI.IIPFHIKAMBB.GetDataById(dataById2.NDCKBDPDMNL);
				if (dataById3 != null)
				{
					KFDONAFFGKL(ref DMNKHLMCFBD, dataById3.CBBBOANKEJM, dataById3.BMELCJGLLJJ, !LLFAEKFBIAJ);
					KFDONAFFGKL(ref DMNKHLMCFBD, dataById3.BOMHCDPMJLP, dataById3.BLINAFAIFGH, !LLFAEKFBIAJ);
					KFDONAFFGKL(ref DMNKHLMCFBD, dataById3.INACFAIKMOG, dataById3.PLNOIHCLDIL, !LLFAEKFBIAJ);
					KFDONAFFGKL(ref DMNKHLMCFBD, dataById3.NAGELPLIGDI, dataById3.FAHOCGENOMC, !LLFAEKFBIAJ);
				}
			}
		}
		DMNKHLMCFBD.Sort((uint a, uint b) =>
		{
			HOOKCBGHHLC dataById4 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(a);
			HOOKCBGHHLC dataById5 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(b);
			int num2 = (dataById4?.CJKKIJMKKHP ?? int.MaxValue).CompareTo(dataById5?.CJKKIJMKKHP ?? int.MaxValue);
			return (num2 != 0) ? num2 : a.CompareTo(b);
		});
	}

	public static List<EJLEAEDAMNJ.COMLNNHHBFH> PKNGBLGCNKC(int MKADKIIGJDF)
	{
		if (HNHHLIJEJPJ == null)
		{
			HMHKKDDANLE();
		}
		List<EJLEAEDAMNJ.COMLNNHHBFH> list = new List<EJLEAEDAMNJ.COMLNNHHBFH>();
		if (HNHHLIJEJPJ.TryGetValue((uint)MKADKIIGJDF, out var value))
		{
			List<uint> list2 = new List<uint>();
			foreach (uint key in value.Keys)
			{
				list2.Add(key);
			}
			list2.Sort((uint a, uint b) => a.CompareTo(b));
			foreach (uint item in list2)
			{
				JJADICCIFIC dataById = LKPKEOCIFAI.HJKADOIKNMP.GetDataById(item);
				list.Add(new EJLEAEDAMNJ.COMLNNHHBFH
				{
					DNKINNAGKKE = (int)dataById.IHCHOJFOAAJ,
					MOLMKCBPIAH = dataById.CKDEHPPKOEB.EFBNCCHMFCE
				});
			}
		}
		return list;
	}

	public static void IOCIJGEPBOH(uint PAKJNBLLJEJ, uint MIGNINMBJFH, IList<uint> CDPBPDHCNGH, IList<uint> BHOPKDLGAGF, ref IICHMKNFKGC LHLNGPHLMOB, bool MMDMDCHOPDJ = true, bool GMHLEHJJKHF = true)
	{
		List<uint> list = new List<uint>();
		foreach (uint item in CDPBPDHCNGH)
		{
			list.Add(item);
		}
		foreach (uint item2 in BHOPKDLGAGF)
		{
			list.Add(item2);
		}
		IOCIJGEPBOH(PAKJNBLLJEJ, MIGNINMBJFH, list, ref LHLNGPHLMOB, MMDMDCHOPDJ, GMHLEHJJKHF);
	}

	public static List<uint> PKJJFFIGDBB(uint GLMHFKJLMDP, uint MIGNINMBJFH, List<uint> FGJIMDMJBCA, Dictionary<uint, int> ALIOJGHMKND = null, bool LLFAEKFBIAJ = false)
	{
		List<uint> DMNKHLMCFBD = new List<uint>();
		PKJJFFIGDBB(ref DMNKHLMCFBD, GLMHFKJLMDP, MIGNINMBJFH, FGJIMDMJBCA, ALIOJGHMKND, LLFAEKFBIAJ);
		return DMNKHLMCFBD;
	}

	public static void KJGEAFMDCND(this MLMMPABNOGP NNCOHMGCOJD, uint CMIJCFHPPEM)
	{
		NNCOHMGCOJD.BOEJKPDMCBH = CMIJCFHPPEM;
	}

	public static uint IEIHDHPJCHB(uint CMIJCFHPPEM)
	{
		HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CMIJCFHPPEM);
		if (dataById == null)
		{
			return 1u;
		}
		return (uint)IEIHDHPJCHB(dataById);
	}

	public static void HPAGBEDHIPK(PKGAMGGALAG.JANPAGKLBHA.ENCPOFFNACO LHLNGPHLMOB, string NMOHHOIOHNE, bool NKGGHPAMPLD)
	{
		List<uint> list = new List<uint>(6);
		for (int i = 0; i < 3; i++)
		{
			if (i < LHLNGPHLMOB.LHLENCIEOID.Count)
			{
				list.Add(LHLNGPHLMOB.LHLENCIEOID[i]);
			}
			else
			{
				list.Add(0u);
			}
		}
		for (int j = 0; j < 3; j++)
		{
			if (j < LHLNGPHLMOB.BLJGKJMFDLC.Count)
			{
				list.Add(LHLNGPHLMOB.BLJGKJMFDLC[j]);
			}
			else
			{
				list.Add(0u);
			}
		}
		uint oCIDOHDCKOC = MLDAFJNLOII(LHLNGPHLMOB.OMPKIALFHKL, LHLNGPHLMOB.EEFPHMEGNJB);
		JLAGCKLLMEN(new HCDKBDPHELP.MNKPJEOGJJE
		{
			OMPKIALFHKL = LHLNGPHLMOB.OMPKIALFHKL,
			OCIDOHDCKOC = oCIDOHDCKOC,
			DNDNKIGPCDN = list,
			BOFNDDFNGMD = -1,
			LBPJFICJPJO = LHLNGPHLMOB.CPBDPOOOANG,
			BFPDEPBEOAK = (NKGGHPAMPLD ? HCDKBDPHELP.FJIGECJHBBE.Preview : HCDKBDPHELP.FJIGECJHBBE.Share),
			CKMEDHEBFNJ = NMOHHOIOHNE
		});
	}

	private static void HMHKKDDANLE()
	{
		HNHHLIJEJPJ = new Dictionary<uint, Dictionary<uint, List<DHNPOBCKALI>>>();
		LKPKEOCIFAI.MDHNJHFBAIP.ForcePreLoadAll();
		foreach (DHNPOBCKALI item in LKPKEOCIFAI.MDHNJHFBAIP.GetList())
		{
			if (item.AJPHGLNLHEO != 1)
			{
				if (!HNHHLIJEJPJ.TryGetValue(item.HHGHHPFJCGJ, out var value))
				{
					value = new Dictionary<uint, List<DHNPOBCKALI>>();
					HNHHLIJEJPJ.Add(item.HHGHHPFJCGJ, value);
				}
				if (!value.TryGetValue(item.EPMDHMPOLAN, out var value2))
				{
					value2 = new List<DHNPOBCKALI>();
					value.Add(item.EPMDHMPOLAN, value2);
				}
				value2.Add(item);
			}
		}
		foreach (Dictionary<uint, List<DHNPOBCKALI>> value3 in HNHHLIJEJPJ.Values)
		{
			foreach (List<DHNPOBCKALI> value4 in value3.Values)
			{
				value4.Sort((DHNPOBCKALI a, DHNPOBCKALI b) =>
				{
					//IL_0004: Expected Obj, but got I4
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = ((Array)checked((int)/*Error near IL_0003: Stack underflow*/)).LongLength;
					/*Error near IL_0004: Invalid branch target*/;
				});
			}
		}
	}

	public static uint[] GKCNNICEGGN(uint GLMHFKJLMDP)
	{
		List<NDODIDCKCDK> list = new List<NDODIDCKCDK>(9);
		LKPKEOCIFAI.CLCFGMBMCLP.ForcePreLoadAll();
		foreach (NDODIDCKCDK item in LKPKEOCIFAI.CLCFGMBMCLP.GetList())
		{
			if (item.OMPKIALFHKL.Contains(GLMHFKJLMDP) && (item.KJIHEGPIOPH == 1 || item.KJIHEGPIOPH == 3))
			{
				list.Add(item);
			}
		}
		list.Sort((NDODIDCKCDK a, NDODIDCKCDK b) => (a.KJIHEGPIOPH == b.KJIHEGPIOPH) ? a.GNHLOGBGEIM.CompareTo(b.GNHLOGBGEIM) : a.KJIHEGPIOPH.CompareTo(b.KJIHEGPIOPH));
		uint[] array = new uint[8];
		for (int num = 0; num < array.Length; num++)
		{
			if (num < list.Count)
			{
				array[num] = list.get_Item(num).GNHLOGBGEIM;
			}
		}
		return array;
	}

	public static void HKLJHEHMBNB(this MLMMPABNOGP NNCOHMGCOJD, bool PPPEAFMFOCE)
	{
		uint num = ((!PPPEAFMFOCE) ? 1u : 0u);
		NNCOHMGCOJD.HHDMKNODOHB = (NNCOHMGCOJD.HHDMKNODOHB >> 1 << 1) + num;
	}

	public static HashSet<uint> BJGKIJJOOGL(uint GLMHFKJLMDP)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return hashSet;
		}
		foreach (uint item in eOICOPLMKAL.KJGNOBCAPLE())
		{
			if (item != 0)
			{
				hashSet.Add(item);
			}
		}
		foreach (uint item2 in (IEnumerable<uint>)eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL)
		{
			if (item2 != 0)
			{
				hashSet.Add(item2);
			}
		}
		foreach (uint item3 in eOICOPLMKAL.PCAKOLLKIBN())
		{
			if (item3 != 0)
			{
				hashSet.Add(item3);
			}
		}
		foreach (uint item4 in (IEnumerable<uint>)eOICOPLMKAL.DHANAGEHHOM.FMJKKLNJBLA)
		{
			if (item4 != 0)
			{
				hashSet.Add(item4);
			}
		}
		return hashSet;
	}

	public static void IOCIJGEPBOH(uint GLMHFKJLMDP, uint MIGNINMBJFH, List<uint> FGJIMDMJBCA, ref IICHMKNFKGC LHLNGPHLMOB, bool MMDMDCHOPDJ = true, bool GMHLEHJJKHF = true)
	{
		MIGNINMBJFH = MLDAFJNLOII(GLMHFKJLMDP, MIGNINMBJFH);
		List<uint> dPEPHAICLOO = PKJJFFIGDBB(GLMHFKJLMDP, MIGNINMBJFH, FGJIMDMJBCA);
		List<MLMMPABNOGP> list = new List<MLMMPABNOGP>();
		foreach (KBKDCPKCMCA value in LHLNGPHLMOB.EOGOGNBFFAG.Values)
		{
			for (int i = 0; i < value.PCADMFCELAG.Count; i++)
			{
				MLMMPABNOGP NNCOHMGCOJD = value.PCADMFCELAG[i];
				if (BOEJKPDMCBH(NNCOHMGCOJD) == 0)
				{
					list.Add(NNCOHMGCOJD);
				}
				else
				{
					JMJKPGIOKGC(ref NNCOHMGCOJD, dPEPHAICLOO, MMDMDCHOPDJ, GMHLEHJJKHF);
				}
			}
			foreach (MLMMPABNOGP item in list)
			{
				value.PCADMFCELAG.Remove(item);
			}
			list.Clear();
		}
	}

	public static uint LIKDJGDGJOL(uint MKADKIIGJDF, uint KMOEEMLKOPC, uint OMDMFKJLGDO)
	{
		if (HNHHLIJEJPJ == null)
		{
			HMHKKDDANLE();
		}
		if (HNHHLIJEJPJ.TryGetValue(MKADKIIGJDF, out var value) && value.TryGetValue(KMOEEMLKOPC, out var value2))
		{
			foreach (DHNPOBCKALI item in value2)
			{
				if (item.JIJNMMNECHP == OMDMFKJLGDO)
				{
					return item.IHCHOJFOAAJ;
				}
			}
		}
		return 0u;
	}

	public static void KCNCPFDINGA(EOICOPLMKAL HFFBNOLPGEK)
	{
		List<uint> list = new List<uint>(6);
		for (int i = 0; i < 3; i++)
		{
			if (i < HFFBNOLPGEK.DHANAGEHHOM.IPBAKPFEIOL.Count)
			{
				list.Add(HFFBNOLPGEK.DHANAGEHHOM.IPBAKPFEIOL[i]);
			}
			else
			{
				list.Add(0u);
			}
		}
		for (int j = 0; j < 3; j++)
		{
			if (j < HFFBNOLPGEK.DHANAGEHHOM.FMJKKLNJBLA.Count)
			{
				list.Add(HFFBNOLPGEK.DHANAGEHHOM.FMJKKLNJBLA[j]);
			}
			else
			{
				list.Add(0u);
			}
		}
		JLAGCKLLMEN(new HCDKBDPHELP.MNKPJEOGJJE
		{
			OMPKIALFHKL = (uint)HFFBNOLPGEK.ABJMLBBDLJF,
			OCIDOHDCKOC = HFFBNOLPGEK.KKEKLOFIBOE,
			DNDNKIGPCDN = list,
			LBPJFICJPJO = HFFBNOLPGEK.DHANAGEHHOM.HEBPKOOKFJM,
			BFPDEPBEOAK = HCDKBDPHELP.FJIGECJHBBE.Modify,
			FEFEIAODBJD = (bool dirty, uint gunId, IICHMKNFKGC preset) =>
			{
				if (dirty)
				{
					PNBBIMJBKJJ.EDCPJFIFHFJ(0u, gunId, preset, (int code) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							((int[])/*Error near IL_0014: Stack underflow*/)[/*Error near IL_0014: Stack underflow*/] = (int)/*Error near IL_0014: Stack underflow*/;
							if (/*Error near IL_0015: Stack underflow*/ <= /*Error near IL_0015: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							if (/*Error near IL_0017: Stack underflow*/ > /*Error near IL_0017: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							_ = 2;
							/*Error: End of method reached without returning.*/;
						}
						/*Error near IL_0002: Not a type handle*/;
					});
				}
			},
			CHFCMMOKHBF = NJLLILHGBCI
		});
	}

	public static List<EJLEAEDAMNJ.COMLNNHHBFH> IDFIJFMALNO(int MKADKIIGJDF, int KMOEEMLKOPC)
	{
		if (HNHHLIJEJPJ == null)
		{
			HMHKKDDANLE();
		}
		List<EJLEAEDAMNJ.COMLNNHHBFH> list = new List<EJLEAEDAMNJ.COMLNNHHBFH>();
		if (HNHHLIJEJPJ.TryGetValue((uint)MKADKIIGJDF, out var value) && value.TryGetValue((uint)KMOEEMLKOPC, out var value2))
		{
			foreach (DHNPOBCKALI item in value2)
			{
				list.Add(new EJLEAEDAMNJ.COMLNNHHBFH
				{
					DNKINNAGKKE = (int)item.IHCHOJFOAAJ,
					MOLMKCBPIAH = item.MBCAPBIBGGG.EFBNCCHMFCE
				});
			}
		}
		return list;
	}

	public static bool INDCBEGOEJB(IICHMKNFKGC MDANKFBCFDK, IICHMKNFKGC KOKKONFAHHP)
	{
		if (MDANKFBCFDK == null && KOKKONFAHHP == null)
		{
			return false;
		}
		if (MDANKFBCFDK == null || KOKKONFAHHP == null)
		{
			if (MDANKFBCFDK == null && KOKKONFAHHP.DPLHANJFICF())
			{
				return false;
			}
			if (KOKKONFAHHP == null && MDANKFBCFDK.DPLHANJFICF())
			{
				return false;
			}
			return true;
		}
		if (MDANKFBCFDK.NLMMHHLJCED != KOKKONFAHHP.NLMMHHLJCED)
		{
			return true;
		}
		if (MDANKFBCFDK.EOGOGNBFFAG.Count != KOKKONFAHHP.EOGOGNBFFAG.Count)
		{
			return true;
		}
		foreach (KeyValuePair<uint, KBKDCPKCMCA> item in MDANKFBCFDK.EOGOGNBFFAG)
		{
			uint key = item.Key;
			if (!KOKKONFAHHP.EOGOGNBFFAG.TryGetValue(key, out var value))
			{
				return true;
			}
			KBKDCPKCMCA value2 = item.Value;
			if (value2.PCADMFCELAG.Count != value.PCADMFCELAG.Count)
			{
				return true;
			}
			for (int i = 0; i < value2.PCADMFCELAG.Count; i++)
			{
				MLMMPABNOGP mLMMPABNOGP = value2.PCADMFCELAG[i];
				MLMMPABNOGP mLMMPABNOGP2 = value.PCADMFCELAG[i];
				if (BOEJKPDMCBH(mLMMPABNOGP) != BOEJKPDMCBH(mLMMPABNOGP2))
				{
					return true;
				}
				if (mLMMPABNOGP.HHDMKNODOHB != mLMMPABNOGP2.HHDMKNODOHB)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static AiPresetShareData GPLELEIFILO(uint GLMHFKJLMDP, uint JONOLPJOCKG, uint MDPKIOPJKDA)
	{
		AiPresetShareData result = null;
		try
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
			uint mIGNINMBJFH = eOICOPLMKAL.MIGNINMBJFH;
			List<uint> list = new List<uint>();
			Dictionary<uint, int> aLIOJGHMKND = null;
			IICHMKNFKGC iICHMKNFKGC = null;
			NDHMMAOAIGH GBBGJIHLGHK;
			if (JONOLPJOCKG == 0)
			{
				foreach (uint item in eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL)
				{
					if (item != 0)
					{
						list.Add(item);
					}
				}
				foreach (uint item2 in eOICOPLMKAL.DHANAGEHHOM.FMJKKLNJBLA)
				{
					if (item2 != 0)
					{
						list.Add(item2);
					}
				}
				iICHMKNFKGC = eOICOPLMKAL.DHANAGEHHOM.HEBPKOOKFJM;
			}
			else if (DMAIBPDOCDD.PLFEPCEOJHB.BAOHNOOFGJG((int)(JONOLPJOCKG - 1), out GBBGJIHLGHK))
			{
				JABKANNGELA jABKANNGELA = GBBGJIHLGHK.DEHPDKDDMCN(GLMHFKJLMDP);
				foreach (uint item3 in jABKANNGELA.FEMLALMNGBI)
				{
					if (item3 != 0)
					{
						list.Add(item3);
					}
				}
				foreach (uint item4 in jABKANNGELA.KJBPEPEKGFL)
				{
					if (item4 != 0)
					{
						list.Add(item4);
					}
				}
				iICHMKNFKGC = jABKANNGELA.GCIOIBPMONH;
			}
			result = ((iICHMKNFKGC == null || !iICHMKNFKGC.EOGOGNBFFAG.TryGetValue(MDPKIOPJKDA, out var value)) ? new AiPresetShareData(GLMHFKJLMDP, mIGNINMBJFH, list, aLIOJGHMKND, 0u, 0u, null) : new AiPresetShareData(GLMHFKJLMDP, mIGNINMBJFH, list, aLIOJGHMKND, iICHMKNFKGC.FKMMFJLPCFD(), iICHMKNFKGC.GDDIBLBPLFH(), value));
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
		return result;
	}

	public static string IJEECDPHEPD(this IICHMKNFKGC LHLNGPHLMOB)
	{
		uint num = LHLNGPHLMOB.FKMMFJLPCFD();
		uint num2 = LHLNGPHLMOB.GDDIBLBPLFH();
		string arg = "xx";
		string arg2 = "xx";
		KADMGIAPDJK dataById = LKPKEOCIFAI.CIICLIOOAGF.GetDataById(num);
		if (dataById != null)
		{
			arg = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		}
		IPABNGOBNKF dataById2 = LKPKEOCIFAI.GDKMMHNOMKM.GetDataById(num2);
		if (dataById2 != null)
		{
			arg2 = dataById2.CKDEHPPKOEB.EFBNCCHMFCE;
		}
		return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(580032), arg, arg2);
	}

	public static void IOCIJGEPBOH(JABKANNGELA HPAIIEKCBNN, uint MIGNINMBJFH, ref IICHMKNFKGC LHLNGPHLMOB, int MDPKIOPJKDA = -1)
	{
		List<uint> list = new List<uint>();
		foreach (uint item in HPAIIEKCBNN.FEMLALMNGBI)
		{
			list.Add(item);
		}
		foreach (uint item2 in HPAIIEKCBNN.KJBPEPEKGFL)
		{
			list.Add(item2);
		}
		List<uint> dPEPHAICLOO = PKJJFFIGDBB(HPAIIEKCBNN.OMPKIALFHKL, MIGNINMBJFH, list);
		if (MDPKIOPJKDA < 0)
		{
			foreach (KBKDCPKCMCA value2 in LHLNGPHLMOB.EOGOGNBFFAG.Values)
			{
				for (int i = 0; i < value2.PCADMFCELAG.Count; i++)
				{
					MLMMPABNOGP NNCOHMGCOJD = value2.PCADMFCELAG[i];
					JMJKPGIOKGC(ref NNCOHMGCOJD, dPEPHAICLOO, KLMKJHHOHJJ: true, GBNHAPMNNAC: true);
				}
			}
			return;
		}
		if (LHLNGPHLMOB.EOGOGNBFFAG.TryGetValue((uint)MDPKIOPJKDA, out var value))
		{
			for (int j = 0; j < value.PCADMFCELAG.Count; j++)
			{
				MLMMPABNOGP NNCOHMGCOJD2 = value.PCADMFCELAG[j];
				JMJKPGIOKGC(ref NNCOHMGCOJD2, dPEPHAICLOO, KLMKJHHOHJJ: true, GBNHAPMNNAC: true);
			}
		}
	}

	private static bool KFDONAFFGKL(ref List<uint> DPEPHAICLOO, RepeatedField<uint> LEMAOACPFLG, RepeatedField<uint> AONJIOIEOGI, bool GDEDBFCBFNO)
	{
		if (GDEDBFCBFNO)
		{
			int[] array = new int[LEMAOACPFLG.Count];
			bool flag = false;
			bool flag2 = false;
			for (int i = 0; i < LEMAOACPFLG.Count; i++)
			{
				flag |= LEMAOACPFLG[i] != 0;
				array[i] = ((LEMAOACPFLG[i] == 0) ? (-1) : DPEPHAICLOO.IndexOf(LEMAOACPFLG[i]));
				flag2 |= array[i] >= 0;
			}
			if (flag && !flag2)
			{
				return false;
			}
			List<int> list = new List<int>();
			List<uint> list2 = new List<uint>();
			bool result = false;
			int num = Math.Max(LEMAOACPFLG.Count, AONJIOIEOGI.Count);
			for (int j = 0; j < num; j++)
			{
				uint num2 = ((j < LEMAOACPFLG.Count) ? LEMAOACPFLG[j] : 0u);
				int num3 = ((j < array.Length) ? array[j] : (-1));
				if (num3 < 0 && num2 != 0)
				{
					continue;
				}
				uint num4 = ((j < AONJIOIEOGI.Count) ? AONJIOIEOGI[j] : 0u);
				HOOKCBGHHLC hOOKCBGHHLC = ((num4 == 0) ? null : LKPKEOCIFAI.LIHJCAMGELB.GetDataById(num4));
				bool flag3 = hOOKCBGHHLC != null && hOOKCBGHHLC.CJKKIJMKKHP >= 2 && hOOKCBGHHLC.CJKKIJMKKHP <= 10;
				if (num3 >= 0)
				{
					if (flag3)
					{
						DPEPHAICLOO.set_Item(num3, num4);
					}
					else if (!list.Contains(num3))
					{
						list.Add(num3);
					}
					result = true;
				}
				else if (flag3)
				{
					list2.Add(num4);
					result = true;
				}
			}
			list.Sort();
			for (int num5 = list.Count - 1; num5 >= 0; num5--)
			{
				DPEPHAICLOO.RemoveAt(list.get_Item(num5));
			}
			DPEPHAICLOO.AddRange(list2);
			return result;
		}
		bool flag4 = false;
		foreach (uint item in LEMAOACPFLG)
		{
			if (DPEPHAICLOO.Contains(item))
			{
				flag4 = true;
				DPEPHAICLOO.Remove(item);
			}
		}
		if (flag4)
		{
			foreach (uint item2 in AONJIOIEOGI)
			{
				HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item2);
				if (dataById.CJKKIJMKKHP >= 2 && dataById.CJKKIJMKKHP <= 10)
				{
					DPEPHAICLOO.Add(item2);
				}
			}
		}
		return flag4;
	}

	public static void GICFFNFJKCM(this IICHMKNFKGC LHLNGPHLMOB, uint IMBDBDFDNLH)
	{
		LHLNGPHLMOB.NLMMHHLJCED |= IMBDBDFDNLH;
	}

	public static bool LPCOIPPACDF(this MLMMPABNOGP NNCOHMGCOJD)
	{
		int num = 1;
		return (NNCOHMGCOJD.HHDMKNODOHB & num) == 0;
	}

	public static uint MLDAFJNLOII(uint GLMHFKJLMDP, uint MFEDIPDEJIO)
	{
		if (MFEDIPDEJIO <= 10)
		{
			return GLMHFKJLMDP * 100 + MFEDIPDEJIO + 1;
		}
		return MFEDIPDEJIO;
	}

	public static Dictionary<uint, uint> OFPIDEFDFDA(uint GLMHFKJLMDP, uint MFEDIPDEJIO, List<uint> FGJIMDMJBCA, Dictionary<uint, int> ALIOJGHMKND)
	{
		uint mIGNINMBJFH = MLDAFJNLOII(GLMHFKJLMDP, MFEDIPDEJIO);
		List<uint> list = PKJJFFIGDBB(GLMHFKJLMDP, mIGNINMBJFH, FGJIMDMJBCA, ALIOJGHMKND, LLFAEKFBIAJ: true);
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>(8);
		foreach (uint item in list)
		{
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item);
			dictionary.Add((uint)dataById.CJKKIJMKKHP, dataById.IHCHOJFOAAJ);
		}
		return dictionary;
	}

	public static uint FKMMFJLPCFD(this IICHMKNFKGC LHLNGPHLMOB)
	{
		uint num = LHLNGPHLMOB.NLMMHHLJCED >> 8;
		if (num != 0)
		{
			return num;
		}
		return 1u;
	}

	public static IICHMKNFKGC JGPMMKLIEBK()
	{
		IICHMKNFKGC iICHMKNFKGC = new IICHMKNFKGC();
		iICHMKNFKGC.NJANGIBCLGM(1u);
		iICHMKNFKGC.GICFFNFJKCM(1u);
		return iICHMKNFKGC;
	}

	public static void DAMFPKKIEJC(this MLMMPABNOGP NNCOHMGCOJD, uint IHCHOJFOAAJ)
	{
		NNCOHMGCOJD.HHDMKNODOHB = (IHCHOJFOAAJ << 1) | (NNCOHMGCOJD.HHDMKNODOHB & 0xFF000000u);
	}
}
