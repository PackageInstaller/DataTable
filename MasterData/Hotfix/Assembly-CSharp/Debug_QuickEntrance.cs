using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using Sirenix.OdinInspector;
using UnityEngine;

public class Debug_QuickEntrance : MonoBehaviour
{
	[LEOAGHJNHIB(typeof(Debug_QuickEntrance))]
	internal sealed class CEEMDADLHDI : EDGEICKCMLA
	{
		private Debug_QuickEntrance GDLEOKDBOJD;

		private static bool ICCBJLHONGE;

		public override void BEGKLNCAFOL()
		{
			GUI.contentColor = Color.white;
			GDLEOKDBOJD.inputMapID = CGDIDHIPMMN("输入地图ID", GDLEOKDBOJD.inputMapID, 120);
			GDLEOKDBOJD.inputQuestID = CGDIDHIPMMN("输入任务ID", GDLEOKDBOJD.inputQuestID, 120);
			GDLEOKDBOJD.inputQuestGroupID = CGDIDHIPMMN("输入任务组ID", GDLEOKDBOJD.inputQuestGroupID, 120);
			GDLEOKDBOJD.checkType = (NODFEJPDEFA)(object)DEMOGKPOMHH("关卡选择模式 Default无效", GDLEOKDBOJD.checkType);
			if (GUILayout.RepeatButton("快速进暗区关卡"))
			{
				GDLEOKDBOJD.CIDJJEHGMOJ();
			}
			if (GUILayout.RepeatButton("快速进暗区关卡"))
			{
				GDLEOKDBOJD.CIDJJEHGMOJ();
			}
		}

		public override void KEINKKPOJNL()
		{
			GDLEOKDBOJD = KKGEHCPMFDC as Debug_QuickEntrance;
		}
	}

	private const bool KBJJHPIEFMM = true;

	private const GBOPGKBJMFI.AFFGBMCACNC GIAOODOPPAM = GBOPGKBJMFI.AFFGBMCACNC.Online;

	private const string JOAEILPNGLN = "Assets/Config/Darkov/IobjTimeline/";

	[SerializeField]
	public uint inputMapID;

	[SerializeField]
	public uint inputQuestID;

	[SerializeField]
	public uint inputQuestGroupID;

	private const string JEJJBGMMHCJ = "暗区调试编队编辑/人形选择";

	public uint teamSlot1;

	public uint teamSlot2;

	public uint teamSlot3;

	public uint teamSlot4;

	public uint teamSlot5;

	public NODFEJPDEFA checkType = NODFEJPDEFA.DzQuest;

	public static Debug_QuickEntrance _ins;

	private const string CFCHCHACOLK = "QuickEntrance_darKovMapID";

	public uint darKovMapID = 12345u;

	public uint darKovSpawnPoint;

	public uint darKovDifficulty;

	private ACKKGDBNILK.ECOLPDOIOAG BODOHBFIMKO;

	public List<uint> gunList = new List<uint> { 1009u, 1056u, 1034u };

	public bool UseQuickEnterMap = true;

	public List<uint> forceNormalDarKovMapIds = new List<uint> { 1001u, 1002u, 9001u, 9957u };

	public GBOPGKBJMFI.AFFGBMCACNC darKovEntryMode = GBOPGKBJMFI.AFFGBMCACNC.Online;

	public static bool useHaoPlayRealPlay;

	public GMALPIDMFKE testGoodsSoldState;

	public bool useTestGoodsSoldState;

	public static bool AAHFNBKBFKG
	{
		get
		{
			if (!(_ins != null))
			{
				return true;
			}
			return _ins.UseQuickEnterMap;
		}
		set
		{
			if (_ins != null)
			{
				_ins.UseQuickEnterMap = value;
			}
		}
	}

	public static GBOPGKBJMFI.AFFGBMCACNC ANGKPCAGFAK
	{
		get
		{
			if (!(_ins != null))
			{
				return GBOPGKBJMFI.AFFGBMCACNC.Online;
			}
			return _ins.darKovEntryMode;
		}
	}

	private bool DBEBDMCPION => HEDBCDPCONK(darKovMapID);

	private bool GEHFMBCLGNE => LPJEHMGLACG(darKovMapID);

	private bool GFFLODJPHIN
	{
		get
		{
			if (checkType != NODFEJPDEFA.DzEthnic)
			{
				return checkType == NODFEJPDEFA.DzWeekly;
			}
			return true;
		}
	}

	private bool GAOLFHFCIKF => DBEBDMCPION;

	private bool EKGECHMJJLF => GEHFMBCLGNE;

	private bool LEONDHECGGF()
	{
		if (gunList == null || gunList.Count == 0)
		{
			LoggerHelper.Error("[DarKovQuickEntrance] 人形列表为空，无法快速进入 DarKov");
			return false;
		}
		if (DMAIBPDOCDD.MHLBKMBMMJI == null)
		{
			LoggerHelper.Error("[DarKovQuickEntrance] DarKovMatchManager 尚未初始化，无法快速进入 DarKov");
			return false;
		}
		uint oBABGIKACIM = LKPKEOCIFAI.DJINGMJOLJH.GetDataById(darKovMapID)?.IHCHOJFOAAJ ?? 12345;
		MLNLDKKCBGJ bLBAOLKJKLI = new MLNLDKKCBGJ
		{
			OBABGIKACIM = oBABGIKACIM,
			PJBBFJBCHIC = gunList.ToArray(),
			LHIPDFJONPK = gunList.get_Item(0),
			CNIAKPFKFJF = darKovDifficulty,
			JCBJDOENKDJ = darKovSpawnPoint
		};
		if (BODOHBFIMKO != null && !BODOHBFIMKO.ONLPMPFPNBC)
		{
			return false;
		}
		NFACIDELGCI();
		DMAIBPDOCDD.MHLBKMBMMJI.IMLKELKHNCB(bLBAOLKJKLI);
		return true;
	}

	private void Start()
	{
	}

	private void OFGLLJCGJJC()
	{
		string text = "LevaSSR01_FamousGun.prefab";
		string iPHKEPIABKB = "Assets/Config/Darkov/IobjTimeline/" + text;
		PJOIKHJECGH pJOIKHJECGH = new PJOIKHJECGH();
		pJOIKHJECGH.JEKAPBCHDAD(new EKECIPKEBGA(iPHKEPIABKB));
		DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.AGKLHECLKBL.FEFHBDAHJNK.PADJHECFOCO(pJOIKHJECGH);
	}

	public static bool HGCFKBMMNGK(uint DHIALHLNLFH)
	{
		if (!(_ins != null))
		{
			return true;
		}
		return _ins.LPJEHMGLACG(DHIALHLNLFH);
	}

	private void Awake()
	{
		checkType = NODFEJPDEFA.DzQuest;
		gameObject.GGIKAPJFCNL<DzProfilerAddressableDebug>();
		gameObject.GGIKAPJFCNL<DzProfilerResourceManagerDebug>();
		_ins = this;
		INFFKACBHOJ();
	}

	private static List<ValueDropdownItem<uint>> PDHHCAMHIAI()
	{
		List<ValueDropdownItem<uint>> list = new List<ValueDropdownItem<uint>>();
		list.Add(new ValueDropdownItem<uint>("（未选择）", 0u));
		List<EOICOPLMKAL> list2 = Singleton<JPNCPBHPNLA>.Instance?.AIHNOHMJAKL;
		if (list2 == null || list2.Count == 0)
		{
			list.Add(new ValueDropdownItem<uint>("（无可用人形）", 0u));
			return list;
		}
		foreach (EOICOPLMKAL item in list2)
		{
			if (item != null && item.KHPNDKKKENF != null)
			{
				string text = $"{item.KHPNDKKKENF.LOFOELMBDBM.EFBNCCHMFCE} (ID:{item.IHCHOJFOAAJ}) Lv.{item.JJDBINEHHEK} 战:{item.IHEAEIAIEAK}";
				list.Add(new ValueDropdownItem<uint>(text, (uint)item.IHCHOJFOAAJ));
			}
		}
		return list;
	}

	private void CIDJJEHGMOJ()
	{
		FOCAKAEDFIO(out var DGFHNPCHKJH);
		switch (checkType)
		{
		case NODFEJPDEFA.DzInfinity:
			OMDNAOFLKBF(checkType, inputMapID, inputQuestID, inputQuestGroupID, DGFHNPCHKJH);
			break;
		case NODFEJPDEFA.DzExplore:
			OMDNAOFLKBF(checkType, inputMapID, inputQuestID, inputQuestGroupID, DGFHNPCHKJH);
			break;
		case NODFEJPDEFA.DzQuest:
			if (LKPKEOCIFAI.BHEKPJEDLOH.GetDataById((int)inputMapID, ignoreEmpty: true) == null)
			{
				LoggerHelper.Error($"DzQuest 请传入正确的ID = {inputMapID} 表格 listDarkzoneMapV2");
				return;
			}
			OMDNAOFLKBF(checkType, inputMapID, inputQuestID, inputQuestGroupID, DGFHNPCHKJH);
			break;
		case NODFEJPDEFA.DzCar:
			if (LKPKEOCIFAI.BHEKPJEDLOH.GetDataById((int)inputMapID, ignoreEmpty: true) == null)
			{
				LoggerHelper.Error($"DzQuest 请传入正确的ID = {inputMapID} 表格 listDarkzoneMapV2");
				return;
			}
			if (LKPKEOCIFAI.HNGKHKHEJIF.GetDataById(inputQuestGroupID, ignoreEmpty: true) == null)
			{
				LoggerHelper.Error($"DzQuest 请传入正确的任务ID = {inputQuestGroupID} 表格 ActivityDarkzone");
				return;
			}
			if (LKPKEOCIFAI.DECNHHDKOLB.GetDataById(inputQuestID) == null)
			{
				LoggerHelper.Error($"DzQuest 请传入正确的任务组ID = {inputQuestID} 表格 DzActivityQuest");
				return;
			}
			OMDNAOFLKBF(checkType, inputMapID, inputQuestID, inputQuestGroupID, DGFHNPCHKJH);
			break;
		case NODFEJPDEFA.DzRogue:
			if (LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(inputQuestGroupID, ignoreEmpty: true) == null)
			{
				LoggerHelper.Error($"DzQuest 请传入PlanID = {inputQuestGroupID} 表格 Plan");
				return;
			}
			OMDNAOFLKBF(checkType, inputMapID, inputQuestID, inputQuestGroupID, DGFHNPCHKJH);
			break;
		case NODFEJPDEFA.DzWeekly:
			OMDNAOFLKBF(checkType, inputMapID, inputQuestID, inputQuestGroupID, DGFHNPCHKJH);
			break;
		case NODFEJPDEFA.DzEthnic:
			OMDNAOFLKBF(checkType, inputMapID, inputQuestID, inputQuestGroupID, DGFHNPCHKJH);
			break;
		}
		NFACIDELGCI();
	}

	private void INFFKACBHOJ()
	{
		if (PlayerPrefs.HasKey("QuickEntrance_inputMapID"))
		{
			inputMapID = (uint)PlayerPrefs.GetInt("QuickEntrance_inputMapID");
		}
		if (PlayerPrefs.HasKey("QuickEntrance_inputQuestID"))
		{
			inputQuestID = (uint)PlayerPrefs.GetInt("QuickEntrance_inputQuestID");
		}
		if (PlayerPrefs.HasKey("QuickEntrance_inputQuestGroupID"))
		{
			inputQuestGroupID = (uint)PlayerPrefs.GetInt("QuickEntrance_inputQuestGroupID");
		}
		if (PlayerPrefs.HasKey("QuickEntrance_checkType"))
		{
			checkType = (NODFEJPDEFA)PlayerPrefs.GetInt("QuickEntrance_checkType");
		}
		if (PlayerPrefs.HasKey("QuickEntrance_darKovMapID"))
		{
			darKovMapID = (uint)PlayerPrefs.GetInt("QuickEntrance_darKovMapID");
		}
	}

	private ValueDropdownList<uint> HJLHHGCCPPG()
	{
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		LKPKEOCIFAI.CAAJLOFAKAH.ForcePreLoadAll();
		foreach (HAGAKAADOFL item in LKPKEOCIFAI.CAAJLOFAKAH.GetList())
		{
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(item.PLGPDIPMBIF);
			if (dataById != null)
			{
				valueDropdownList.Add(JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM), item.IHCHOJFOAAJ);
			}
		}
		return valueDropdownList;
	}

	public static bool EBMMNLOLBBH(out GMALPIDMFKE DCNCKLOKFJM)
	{
		if (_ins.useTestGoodsSoldState)
		{
			DCNCKLOKFJM = _ins.testGoodsSoldState;
			return true;
		}
		DCNCKLOKFJM = GMALPIDMFKE.Default;
		return false;
	}

	private bool LPJEHMGLACG(uint DHIALHLNLFH)
	{
		if (!HEDBCDPCONK(DHIALHLNLFH))
		{
			return UseQuickEnterMap;
		}
		return false;
	}

	private bool FOCAKAEDFIO(out uint[] DGFHNPCHKJH)
	{
		DGFHNPCHKJH = null;
		if (!GFFLODJPHIN)
		{
			return false;
		}
		List<uint> list = new List<uint>();
		if (teamSlot1 != 0)
		{
			list.Add(teamSlot1);
		}
		if (teamSlot2 != 0)
		{
			list.Add(teamSlot2);
		}
		if (teamSlot3 != 0)
		{
			list.Add(teamSlot3);
		}
		if (teamSlot4 != 0)
		{
			list.Add(teamSlot4);
		}
		if (checkType == NODFEJPDEFA.DzEthnic && teamSlot5 != 0)
		{
			list.Add(teamSlot5);
		}
		if (list.Count == 0)
		{
			Debug.Log("[DebugFleet] 未设置任何人形，跳过设置，采用模式默认编队");
			return false;
		}
		DGFHNPCHKJH = list.ToArray();
		return true;
	}

	private void MHEPOGCLHEJ()
	{
		PlayerPrefs.DeleteKey(IJNGNNBCAON.PIJJJKMCLNF("UIDarkzoneFleetPanel"));
		PlayerPrefs.DeleteKey(IJNGNNBCAON.PIJJJKMCLNF("DzEthnicSaveKey"));
	}

	public static void OMDNAOFLKBF(NODFEJPDEFA HOEMBIBGEPF, uint DHIALHLNLFH = 0u, uint JIIPEPEMJPO = 0u, uint MBEJEOAELJK = 0u, uint[] DGFHNPCHKJH = null)
	{
		DMAIBPDOCDD.BNNAOFANOEO.EPLEELELCNP(EEDPOPNBKBD.NMOBNBDLBIO(HOEMBIBGEPF, JIIPEPEMJPO, DHIALHLNLFH, MBEJEOAELJK, DGFHNPCHKJH));
	}

	private void JPKEDCLNFIF()
	{
		useHaoPlayRealPlay = !useHaoPlayRealPlay;
	}

	private void NFACIDELGCI()
	{
		PlayerPrefs.SetInt("QuickEntrance_inputMapID", (int)inputMapID);
		PlayerPrefs.SetInt("QuickEntrance_inputQuestID", (int)inputQuestID);
		PlayerPrefs.SetInt("QuickEntrance_inputQuestGroupID", (int)inputQuestGroupID);
		PlayerPrefs.SetInt("QuickEntrance_checkType", (int)checkType);
		PlayerPrefs.SetInt("QuickEntrance_darKovMapID", (int)darKovMapID);
	}

	public static bool BGDKOPBDCOP()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void EFJPJMDHBGI()
	{
		LEONDHECGGF();
	}

	private bool HEDBCDPCONK(uint DHIALHLNLFH)
	{
		if (forceNormalDarKovMapIds != null)
		{
			return forceNormalDarKovMapIds.Contains(DHIALHLNLFH);
		}
		return false;
	}
}
