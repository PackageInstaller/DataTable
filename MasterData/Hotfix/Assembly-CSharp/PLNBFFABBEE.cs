using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class PLNBFFABBEE : Singleton<PLNBFFABBEE>
{
	private uint PGFGJLGMJJJ;

	private uint KFAHADBNJMD;

	private uint BGKDGCMOJJI;

	public List<uint> DHCFBLFLIEH = new List<uint>();

	private MapField<uint, GFGHHIANIGG> ONPGDKBGFLG = new MapField<uint, GFGHHIANIGG>();

	public const string LBFMMNLBNDI = "DarkZoneNewQuestGroupUnlock";

	public const string EDOECLFNBLL = "DarkZoneNewQuestBtnUnlock_";

	public const string NJILPNLFDDG = "DarkZoneNewQuestGroupPopupUnlock_";

	public const string EINNNGEDNOI = "_EndlessItemRedPointKey_";

	public const string PDOCIPEEBDJ = "_MakeTableRedPointKey_";

	public const string MGGOBEILKIA = "_NewExploreRedPointKey_";

	public const string CFIIFBNAGEJ = "_NewExploreRedPointKeyHasSet_";

	private uint MPNDOHKKLBE;

	private uint BMNHOJFJDGK;

	public MapField<uint, RepeatedField<uint>> EBGENEBFHKC = new MapField<uint, RepeatedField<uint>>();

	public MapField<uint, RepeatedField<uint>> FHKGMHCJPLG = new MapField<uint, RepeatedField<uint>>();

	public Dictionary<uint, RepeatedField<uint>> AHAAKICBACC = new Dictionary<uint, RepeatedField<uint>>();

	public RepeatedField<uint> LPHJNFEFKGD = new RepeatedField<uint>();

	public RepeatedField<uint> MMCGBJOMJAJ = new RepeatedField<uint>();

	public Dictionary<uint, RepeatedField<uint>> KLJGPEFGABN = new Dictionary<uint, RepeatedField<uint>>();

	public Dictionary<uint, RepeatedField<uint>> NPOOFAJACEM = new Dictionary<uint, RepeatedField<uint>>();

	public uint BBGKDPMGJDL;

	public uint LGKNIJHNIII;

	public uint CHAEHMFOMFH => PGFGJLGMJJJ;

	public uint JMAOEJJALBE => KFAHADBNJMD;

	public uint AAHADIKHBAH
	{
		get
		{
			return BMNHOJFJDGK;
		}
		set
		{
			BMNHOJFJDGK = value;
		}
	}

	public uint JJJKDLDOBHA
	{
		get
		{
			return MPNDOHKKLBE;
		}
		set
		{
			MPNDOHKKLBE = value;
		}
	}

	public bool MNKIFCNHMNI(int OHIMDGMPGPH, uint GHOANJEJADK)
	{
		bool result = false;
		switch (OHIMDGMPGPH)
		{
		case 1:
			result = JIOPJLCHHJH(GHOANJEJADK);
			break;
		default:
			LoggerHelper.Error("尝试获取暗区没定义类型的通关状态!");
			break;
		case 2:
		case 3:
			break;
		}
		return result;
	}

	public int BMLCKBAOLAM(uint KLCIINKJCKA)
	{
		int num = 0;
		AHAAKICBACC.TryGetValue(KLCIINKJCKA, out var value);
		if (value == null)
		{
			return num;
		}
		for (int i = 0; i < value.Count; i++)
		{
			for (int j = 0; j < EBGENEBFHKC[value[i]].Count; j++)
			{
				uint num2 = EBGENEBFHKC[value[i]][j];
				GHNJMHJJFPA dataById = LKPKEOCIFAI.DICCIMEAJGF.GetDataById(num2);
				string key = Singleton<AccountNetCmdHandler>.Instance.GetUID() + "DarkZoneNewQuestGroupUnlock" + dataById.DADJNKCPEJC;
				if (!PlayerPrefs.HasKey(key))
				{
					PlayerPrefs.SetInt(key, 0);
				}
				if (PlayerPrefs.GetInt(key) != 1 && KNKJBCBNCEG(num2))
				{
					num++;
				}
			}
		}
		return num;
	}

	public int PMOCKIFHFJP()
	{
		int num = 0;
		foreach (KeyValuePair<uint, RepeatedField<uint>> item in FHKGMHCJPLG)
		{
			GHNJMHJJFPA dataById = LKPKEOCIFAI.DICCIMEAJGF.GetDataById(item.Key);
			string key = Singleton<AccountNetCmdHandler>.Instance.GetUID() + "DarkZoneNewQuestGroupUnlock" + dataById.DADJNKCPEJC;
			if (!PlayerPrefs.HasKey(key))
			{
				PlayerPrefs.SetInt(key, 0);
			}
			if (PlayerPrefs.GetInt(key) != 1 && KNKJBCBNCEG(item.Key))
			{
				num++;
			}
		}
		return num;
	}

	public bool ODJHFMGLOHC(uint FJGOPDGHPHJ)
	{
		PKOEILPGBFO dataById = LKPKEOCIFAI.HCAJCEKLMPL.GetDataById(FJGOPDGHPHJ);
		bool flag = true;
		for (int i = 0; i < dataById.AMGOCKEDBDE.Count; i++)
		{
			bool flag2 = false;
			if (Singleton<MHKKEJFMAOI>.Instance.HOMHAIGKDNA != null)
			{
				foreach (KeyValuePair<uint, MDBPMDKGCIF> item in Singleton<MHKKEJFMAOI>.Instance.HOMHAIGKDNA.HJLODMHFGIA)
				{
					if (item.Value.AILLJFKNAEJ.Contains(dataById.AMGOCKEDBDE[i]))
					{
						flag2 = true;
					}
				}
				flag &= flag2;
			}
			else
			{
				flag = false;
			}
		}
		return flag;
	}

	public bool KNKJBCBNCEG(uint FPFGDLHHJLN)
	{
		uint level = Singleton<AccountNetCmdHandler>.Instance.GetLevel();
		bool flag = false;
		for (int i = 0; i < FHKGMHCJPLG[FPFGDLHHJLN].Count; i++)
		{
			uint num = FHKGMHCJPLG[FPFGDLHHJLN][i];
			PKOEILPGBFO dataById = LKPKEOCIFAI.HCAJCEKLMPL.GetDataById(num);
			bool flag2 = level >= dataById.MENOJKPEIKI;
			bool flag3 = ODJHFMGLOHC(dataById.BJHIGAPDGBP);
			flag = flag || (flag2 & flag3);
		}
		return flag;
	}

	public void AANCLOGKAAO(uint IHCHOJFOAAJ)
	{
		PGFGJLGMJJJ = IHCHOJFOAAJ;
		OGNLIGBOJNM();
	}

	public float KHGHMACNKKK(BNJEOLEENIB DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.CJEEBPIAIHK == 0)
		{
			return Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.DarkZonePermanent, DMLAAAJAFLL.IHCHOJFOAAJ);
		}
		if (DMLAAAJAFLL.CJEEBPIAIHK == 1)
		{
			return Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.DarkZoneCycle, DMLAAAJAFLL.IHCHOJFOAAJ);
		}
		return 0f;
	}

	public void OGNLIGBOJNM()
	{
		string key = Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_NewExploreRedPointKey_" + Singleton<PLNBFFABBEE>.Instance.CHAEHMFOMFH.ToString() + "_" + Singleton<MHKKEJFMAOI>.Instance.BCDCKBCAAEM.ToString();
		string key2 = Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_NewExploreRedPointKeyHasSet_" + Singleton<PLNBFFABBEE>.Instance.CHAEHMFOMFH.ToString() + "_" + Singleton<MHKKEJFMAOI>.Instance.BCDCKBCAAEM.ToString();
		if (PlayerPrefs.GetInt(key2) == 0)
		{
			PlayerPrefs.SetInt(key, 1);
			PlayerPrefs.SetInt(key2, 1);
		}
	}

	public void DACBMJGCAPK()
	{
	}

	public bool FHJAMNBBDGB(int EHBBAOJDFEC, uint BEPPOPHGNEA)
	{
		bool result = false;
		switch (EHBBAOJDFEC)
		{
		case 1:
			result = JFDJPDIBFBN(BEPPOPHGNEA) == 1;
			break;
		case 2:
			result = CLLMHGLGNCG(BEPPOPHGNEA);
			break;
		case 3:
			result = OLLFOPDKPAM(BEPPOPHGNEA);
			break;
		}
		return result;
	}

	public bool CLLMHGLGNCG(uint FJGOPDGHPHJ)
	{
		bool flag = true;
		LBDHNDFDMIG dataById = LKPKEOCIFAI.PBIPEICHMBH.GetDataById(FJGOPDGHPHJ);
		if (dataById == null)
		{
			return false;
		}
		foreach (uint item in dataById.AKJFLNJEBCF)
		{
			if (!Singleton<MHKKEJFMAOI>.Instance.AONLLADBCJL(item))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			uint level = Singleton<AccountNetCmdHandler>.Instance.GetLevel();
			foreach (KeyValuePair<uint, uint> item2 in dataById.EPLGFLLACCI)
			{
				if (item2.Key == 1)
				{
					if (level < item2.Value)
					{
						flag = false;
						break;
					}
				}
				else if (item2.Key == 2 && !JIOPJLCHHJH(item2.Value))
				{
					flag = false;
					break;
				}
			}
		}
		return flag;
	}

	public List<uint> IEHGGJPILJJ()
	{
		List<uint> list = new List<uint> { 0u, 0u };
		foreach (KeyValuePair<uint, RepeatedField<uint>> item in KLJGPEFGABN)
		{
			RepeatedField<uint> value = item.Value;
			int num = 0;
			string key = Singleton<AccountNetCmdHandler>.Instance.GetUID() + "DarkZoneNewQuestBtnUnlock_" + item.Key;
			if (!PlayerPrefs.HasKey(key))
			{
				PlayerPrefs.SetInt(key, 0);
			}
			if (PlayerPrefs.GetInt(key) == 1)
			{
				continue;
			}
			for (int num2 = value.Count - 1; num2 >= 0; num2--)
			{
				if (KNKJBCBNCEG(value[num2]))
				{
					list.set_Item(0, item.Key);
					list.set_Item(1, value[num2]);
					num++;
				}
			}
		}
		if (list.get_Item(0) != 0 && list.get_Item(1) != 0)
		{
			return list;
		}
		return null;
	}

	public void LBJAEIMJHJF()
	{
		LPHJNFEFKGD.Clear();
		EBGENEBFHKC.Clear();
		FHKGMHCJPLG.Clear();
		AHAAKICBACC.Clear();
		MFNCLMHDINI dataById = LKPKEOCIFAI.JGMGPBCDEMM.GetDataById(0L);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			KOBPNDINKPM dataById2 = LKPKEOCIFAI.GCDAELJBFOJ.GetDataById(dataById.BJHIGAPDGBP[i]);
			AHAAKICBACC.Add(dataById.BJHIGAPDGBP[i], dataById2.EABLNAMPHNJ);
			LPHJNFEFKGD.Add(dataById2.EABLNAMPHNJ);
		}
		for (int j = 0; j < LPHJNFEFKGD.Count; j++)
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.DCBMECMIJED.GetDataById(LPHJNFEFKGD[j]).OFKMGJCHFII;
			if (EBGENEBFHKC.ContainsKey(LPHJNFEFKGD[j]))
			{
				EBGENEBFHKC[LPHJNFEFKGD[j]] = repeatedField;
			}
			else
			{
				EBGENEBFHKC.Add(LPHJNFEFKGD[j], repeatedField);
			}
			for (int k = 0; k < repeatedField.Count; k++)
			{
				RepeatedField<uint> value = LKPKEOCIFAI.DICCIMEAJGF.GetDataById(repeatedField[k]).CMGAMLEHGHL;
				if (FHKGMHCJPLG.ContainsKey(repeatedField[k]))
				{
					FHKGMHCJPLG[repeatedField[k]] = value;
				}
				else
				{
					FHKGMHCJPLG.Add(repeatedField[k], value);
				}
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1384u, null);
	}

	public void HIEEPMPIBJD()
	{
		PGFGJLGMJJJ = 0u;
		KFAHADBNJMD = 0u;
		DHCFBLFLIEH.Clear();
	}

	public int FOJJIBABEEL()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool PIAKKBOCNGO(uint MDBIIPGLDGK)
	{
		HKKPHCPLLJM dataById = LKPKEOCIFAI.DCBMECMIJED.GetDataById(MDBIIPGLDGK);
		bool flag = true;
		for (int i = 0; i < dataById.GIMNIJDMLAA.Count; i++)
		{
			GHNJMHJJFPA dataById2 = LKPKEOCIFAI.DICCIMEAJGF.GetDataById(dataById.GIMNIJDMLAA[i]);
			for (int j = 0; j < dataById2.LGCEFMNGCIL.Count; j++)
			{
				flag = flag && JIOPJLCHHJH(dataById2.LGCEFMNGCIL[j]);
			}
		}
		return flag;
	}

	public bool FLOEKLBJCEI()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool BECEMLJJFOB()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public List<uint> GMAMCJFAELE()
	{
		List<uint> list = new List<uint> { 0u, 0u };
		int num = 0;
		foreach (KeyValuePair<uint, RepeatedField<uint>> item in KLJGPEFGABN.Reverse())
		{
			RepeatedField<uint> value = item.Value;
			for (int num2 = value.Count - 1; num2 >= 0; num2--)
			{
				string key = Singleton<AccountNetCmdHandler>.Instance.GetUID() + "DarkZoneNewQuestGroupPopupUnlock_" + value[num2];
				if (!PlayerPrefs.HasKey(key))
				{
					PlayerPrefs.SetInt(key, 0);
				}
				if (PlayerPrefs.GetInt(key) != 1 && KNKJBCBNCEG(value[num2]))
				{
					if (list.get_Item(1) == 0)
					{
						list.set_Item(1, value[num2]);
					}
					if (list.get_Item(0) == 0)
					{
						list.set_Item(0, item.Key);
					}
					num++;
					PlayerPrefs.SetInt(key, 1);
				}
			}
		}
		if (num > 0)
		{
			return list;
		}
		return null;
	}

	public int KEODDDEIGMI()
	{
		int num = 0;
		for (int i = 0; i < LKPKEOCIFAI.ENDHFHJCKOB.Count; i++)
		{
			KCDPLCECJLL dataByIndex = LKPKEOCIFAI.ENDHFHJCKOB.GetDataByIndex(i);
			JIPGEIIMFKB dataById = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(dataByIndex.KEAADGMADJC);
			if (dataById != null)
			{
				string[] array = dataById.FJOHFBDLKDH.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
				int.TryParse(array[1], out var result);
				int.TryParse(array[0], out var _);
				string key = Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_MakeTableRedPointKey_" + result;
				if (!PlayerPrefs.HasKey(key))
				{
					PlayerPrefs.SetInt(key, 0);
				}
				if (PlayerPrefs.GetInt(key) == 1)
				{
					num++;
				}
			}
		}
		return num;
	}

	public uint HINNDKOAJNO(uint FJGOPDGHPHJ)
	{
		List<GHNJMHJJFPA> list = LKPKEOCIFAI.DICCIMEAJGF.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).LGCEFMNGCIL.Contains(FJGOPDGHPHJ))
			{
				return list.get_Item(i).DADJNKCPEJC;
			}
		}
		return 0u;
	}

	public void LPGHBBNLIFA()
	{
	}

	public IDOBABLBILM FEFOJAFBFNB(uint JJDBINEHHEK)
	{
		uint num = CHAEHMFOMFH;
		long count = LKPKEOCIFAI.JDPAMODCECP.Count;
		for (int i = 0; i < count; i++)
		{
			IDOBABLBILM dataByIndex = LKPKEOCIFAI.JDPAMODCECP.GetDataByIndex(i);
			if (dataByIndex.JLBPPCKLMMJ == num && dataByIndex.CEJFBIBPCAE == JJDBINEHHEK)
			{
				return dataByIndex;
			}
		}
		return null;
	}

	public int CAALHPIDHDA()
	{
		if (!FLOEKLBJCEI())
		{
			return 0;
		}
		MapField<uint, RepeatedField<uint>> fHKGMHCJPLG = FHKGMHCJPLG;
		int num = 0;
		foreach (KeyValuePair<uint, RepeatedField<uint>> item in fHKGMHCJPLG)
		{
			GHNJMHJJFPA dataById = LKPKEOCIFAI.DICCIMEAJGF.GetDataById(item.Key);
			for (int i = 0; i < dataById.CMGAMLEHGHL.Count; i++)
			{
				string key = Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_EndlessItemRedPointKey_" + dataById.CMGAMLEHGHL[i];
				if (!PlayerPrefs.HasKey(key))
				{
					PlayerPrefs.SetInt(key, 0);
				}
				if (PlayerPrefs.GetInt(key) == 1 && CLLMHGLGNCG(dataById.CMGAMLEHGHL[i]))
				{
					num++;
				}
			}
		}
		return num;
	}

	public Dictionary<uint, RepeatedField<uint>> JMJMGGALAPP(uint BHGIIOLFMDH)
	{
		RepeatedField<uint> repeatedField = Singleton<PLNBFFABBEE>.Instance.AHAAKICBACC.get_Item(BHGIIOLFMDH);
		Dictionary<uint, RepeatedField<uint>> dictionary = new Dictionary<uint, RepeatedField<uint>>();
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (EBGENEBFHKC.TryGetValue(repeatedField[i], out var value))
			{
				dictionary.Add(repeatedField[i], value);
			}
		}
		return dictionary;
	}

	public void BAMEAAPKCLJ()
	{
		KFAHADBNJMD = 0u;
	}

	public bool JIOPJLCHHJH(uint FJGOPDGHPHJ)
	{
		if (Singleton<MHKKEJFMAOI>.Instance.HOMHAIGKDNA != null)
		{
			foreach (KeyValuePair<uint, MDBPMDKGCIF> item in Singleton<MHKKEJFMAOI>.Instance.HOMHAIGKDNA.HJLODMHFGIA)
			{
				if (item.Value.AILLJFKNAEJ.Contains(FJGOPDGHPHJ))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool OLLFOPDKPAM(uint JJDBINEHHEK)
	{
		IDOBABLBILM iDOBABLBILM = FEFOJAFBFNB(JJDBINEHHEK);
		if (iDOBABLBILM == null)
		{
			return false;
		}
		bool result = true;
		for (int i = 0; i < iDOBABLBILM.AKJFLNJEBCF.Count; i++)
		{
			if (!Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(iDOBABLBILM.AKJFLNJEBCF[i]))
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public uint JFDJPDIBFBN(uint FJGOPDGHPHJ)
	{
		PKOEILPGBFO dataById = LKPKEOCIFAI.HCAJCEKLMPL.GetDataById(FJGOPDGHPHJ);
		if (Singleton<AccountNetCmdHandler>.Instance.GetLevel() < dataById.MENOJKPEIKI)
		{
			return 2u;
		}
		if (!ODJHFMGLOHC(FJGOPDGHPHJ))
		{
			return 3u;
		}
		return 1u;
	}

	public bool CCNEOHBFBLO(BNJEOLEENIB DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.CJEEBPIAIHK == 0)
		{
			return Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.DarkZonePermanent, DMLAAAJAFLL.IHCHOJFOAAJ);
		}
		if (DMLAAAJAFLL.CJEEBPIAIHK == 1)
		{
			return Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.DarkZoneCycle, DMLAAAJAFLL.IHCHOJFOAAJ);
		}
		return false;
	}

	public Dictionary<uint, RepeatedField<uint>> GCDNDBIBGGN(Dictionary<uint, RepeatedField<uint>> NJEPEDIKENE)
	{
		Dictionary<uint, RepeatedField<uint>> dictionary = new Dictionary<uint, RepeatedField<uint>>();
		foreach (KeyValuePair<uint, RepeatedField<uint>> item in NJEPEDIKENE)
		{
			RepeatedField<uint> value = item.Value;
			for (int i = 0; i < value.Count; i++)
			{
				if (FHKGMHCJPLG.TryGetValue(value[i], out var value2))
				{
					dictionary.Add(value[i], value2);
				}
			}
		}
		return dictionary;
	}
}
