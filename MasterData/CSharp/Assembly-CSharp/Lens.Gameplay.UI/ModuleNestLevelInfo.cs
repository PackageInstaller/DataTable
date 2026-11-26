using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleNestLevelInfo : UIModule
{
	private TableComponent<CellRecElement> m_RecElementTable;

	private int[] recElem;

	private int m_LevelId;

	private readonly Dictionary<int, string> m_DifficultyIconDict = new Dictionary<int, string>
	{
		{ 1, "UI/Icon/Explore/tex_explore_word_tipsrewards01.png" },
		{ 2, "UI/Icon/Explore/tex_explore_word_tipsrewards02.png" },
		{ 3, "UI/Icon/Explore/tex_explore_word_tipsrewards03.png" }
	};

	private readonly Dictionary<int, string> m_DifficultyBgDict = new Dictionary<int, string>
	{
		{ 1, "UI/Icon/Nest/tex_nestcoop_bg_level_01.png" },
		{ 2, "UI/Icon/Nest/tex_nestcoop_bg_level_02.png" },
		{ 3, "UI/Icon/Nest/tex_nestcoop_bg_level_03.png" }
	};

	private LList m_StarList;

	private LList m_RecElementList;

	private LTextMeshProUGUI m_TxtBossName;

	private LTextMeshProUGUI m_TxtRecLevel;

	private LTextMeshProUGUI m_TxtTime;

	private LTextMeshProUGUI m_TxtNum;

	private LButton m_BtnBossDetail;

	private LImage m_ImgLevelDif;

	private LImage m_ImgLevelDifBg;

	private LTextMeshProUGUI m_TxtLevelDif;

	private GameObject m_GoTips;

	private LTextMeshProUGUI m_TxtTips;

	private LTextMeshProUGUI m_TxtConfigTime;

	private LTextMeshProUGUI m_TxtConfigNum;

	private List<GameObject> m_SignList = new List<GameObject>();

	public override void Created()
	{
		InitStaticUI();
		m_RecElementTable = AddComponent<TableComponent<CellRecElement>>();
		SetBtnBossDetailListener(OpenBossDetail);
		EventAdapter<ENestStoreEvent>.instance.Listen(ENestStoreEvent.refreshDailyCatchPetTimes, RefreshDailyCatchPetTimes);
	}

	public override void Destroy()
	{
		ClearStaticUI();
		EventAdapter<ENestStoreEvent>.instance.Cancel(ENestStoreEvent.refreshDailyCatchPetTimes, RefreshDailyCatchPetTimes);
	}

	public void Init(int levelId)
	{
		TDNestcoopLevel data = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(levelId);
		m_LevelId = levelId;
		SetRecLevel("Lv." + data.recommendLv);
		SetLevelTimeLimit(data.time / 60 + "min");
		TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data.enemyID);
		SetBossName(data2.name.value);
		m_StarList.totalCount = data.starTier;
		m_StarList.ReloadData();
		List<int> element = data2.element;
		SetRecElement(element);
		string levelDiffImg = m_DifficultyIconDict.get_Item(data.difficulty);
		SetLevelDiffImg(levelDiffImg);
		string levelDiffBgImg = m_DifficultyBgDict.get_Item(data.difficulty);
		SetLevelDiffBgImg(levelDiffBgImg);
		SetLevelDiffTxt(TDBaseTable<TDNestcoopDifficultShowTable, TDNestcoopDifficultShow, int>.GetData(data.difficulty).name2.value);
		SetShowTips(data.environmentShow != 0);
		SetTipsTxt(data.environmentTips.value);
		RefreshDailyCatchPetTimes(ENestStoreEvent.refreshDailyCatchPetTimes, null);
		SetConfigTimeLimit(TDWordsTable.GetValue("nestcoop_team_ui_level_time"));
		SetConfigNum(TDWordsTable.GetValue("nestcoop_team_ui_starlink_limit"));
	}

	private void SetRecElement(List<int> enemyEleList)
	{
		List<int> recElementList = StoreManager.GetStore<NestCoopStore>().GetRecElementList(enemyEleList);
		recElem = new int[2];
		recElem[0] = recElementList.get_Item(0);
		recElem[1] = recElementList.get_Item(1);
		m_RecElementList.onAddHandler = OnRecElementAddCell;
		m_RecElementList.totalCount = 2;
		m_RecElementList.ReloadData();
	}

	private void OnRecElementAddCell(GameObject go, int index, bool isAnim)
	{
		m_RecElementTable.Spawn(go, index).Refresh(recElem[index]);
	}

	private void OpenBossDetail()
	{
		UIManager.Open<PageNestEnemyDetail>(new NestEnemyDetailData
		{
			LevelId = m_LevelId
		});
	}

	private void RefreshDailyCatchPetTimes(ENestStoreEvent id, VarList args)
	{
		int intVal = TDGameTable.GetData("NESTCOOP_CATCH_DAILY_LIMIT").intVal;
		uint dailyCatchPetTimes = StoreManager.GetStore<NestCoopStore>().GetDailyCatchPetTimes();
		string arg = "#77FFF1";
		if (dailyCatchPetTimes == 0)
		{
			arg = "#FF7E6D";
		}
		SetRemainChanceNum($"<color={arg}>{dailyCatchPetTimes}</color>/{intVal}");
	}

	private void InitStaticUI()
	{
		m_StarList = bind.GetComponent<LList>("list_star");
		m_RecElementList = bind.GetComponent<LList>("list_element");
		m_TxtBossName = bind.GetComponent<LTextMeshProUGUI>("txt_bossName");
		m_TxtRecLevel = bind.GetComponent<LTextMeshProUGUI>("txt_recLv");
		m_TxtTime = bind.GetComponent<LTextMeshProUGUI>("txt_time");
		m_TxtNum = bind.GetComponent<LTextMeshProUGUI>("txt_num");
		m_BtnBossDetail = bind.GetComponent<LButton>("btn_bossDetail");
		m_TxtLevelDif = bind.GetComponent<LTextMeshProUGUI>("txt_lv");
		m_ImgLevelDif = bind.GetComponent<LImage>("img_lv");
		m_ImgLevelDifBg = bind.GetComponent<LImage>("img_bg");
		m_GoTips = bind.GetComponent<RectTransform>("go_tips").gameObject;
		m_TxtTips = bind.GetComponent<LTextMeshProUGUI>("txt_tips");
		m_TxtConfigTime = bind.GetComponent<LTextMeshProUGUI>("txt_levelTime");
		m_TxtConfigNum = bind.GetComponent<LTextMeshProUGUI>("txt_remainChance");
		if (m_StarList == null)
		{
			LogError("m_StarList");
		}
		if (m_RecElementList == null)
		{
			LogError("m_RecElementList");
		}
		if (m_TxtBossName == null)
		{
			LogError("m_TxtBossName");
		}
		if (m_TxtRecLevel == null)
		{
			LogError("m_TxtRecLevel");
		}
		if (m_TxtTime == null)
		{
			LogError("m_TxtTime");
		}
		if (m_TxtNum == null)
		{
			LogError("m_TxtNum");
		}
		if (m_BtnBossDetail == null)
		{
			LogError("m_BtnBossDetail");
		}
		if (m_TxtLevelDif == null)
		{
			LogError("m_TxtLevelDif");
		}
		if (m_ImgLevelDif == null)
		{
			LogError("m_ImgLevelDif");
		}
		if (m_ImgLevelDifBg == null)
		{
			LogError("m_ImgLevelDifBg");
		}
		if (m_GoTips == null)
		{
			LogError("m_GoTips");
		}
		if (m_TxtTips == null)
		{
			LogError("m_TxtTips");
		}
		if (m_TxtConfigTime == null)
		{
			LogError("m_TxtConfigTime");
		}
		if (m_TxtConfigNum == null)
		{
			LogError("m_TxtConfigNum");
		}
	}

	private void ClearStaticUI()
	{
		m_StarList = null;
		m_RecElementList = null;
		m_TxtBossName = null;
		m_TxtRecLevel = null;
		m_TxtTime = null;
		m_TxtNum = null;
		m_BtnBossDetail = null;
		m_TxtLevelDif = null;
		m_ImgLevelDif = null;
		m_ImgLevelDifBg = null;
		m_GoTips = null;
		m_TxtTips = null;
		m_TxtConfigTime = null;
		m_TxtConfigNum = null;
	}

	private void SetBtnBossDetailListener(UnityAction action)
	{
		m_BtnBossDetail?.onClick.AddListener(action);
	}

	private void SetBossName(string name)
	{
		if (m_TxtBossName != null)
		{
			m_TxtBossName.text = name;
		}
	}

	private void SetRecLevel(string name)
	{
		if (m_TxtRecLevel != null)
		{
			m_TxtRecLevel.text = name;
		}
	}

	private void SetLevelTimeLimit(string name)
	{
		if (m_TxtTime != null)
		{
			m_TxtTime.text = name;
		}
	}

	private void SetRemainChanceNum(string name)
	{
		if (m_TxtNum != null)
		{
			m_TxtNum.text = name;
		}
	}

	private void SetLevelDiffImg(string path)
	{
		if (path != null)
		{
			m_ImgLevelDif.LoadSprite(path);
		}
	}

	private void SetLevelDiffBgImg(string path)
	{
		if (path != null)
		{
			m_ImgLevelDifBg.LoadSprite(path);
		}
	}

	private void SetLevelDiffTxt(string _text)
	{
		if (m_TxtLevelDif != null)
		{
			m_TxtLevelDif.text = _text;
		}
	}

	private void SetShowTips(bool active)
	{
		m_GoTips?.SetActive(active);
	}

	private void SetTipsTxt(string tip)
	{
		if (m_TxtTips != null)
		{
			m_TxtTips.text = tip;
		}
	}

	private void SetConfigTimeLimit(string _text)
	{
		if (m_TxtConfigTime != null)
		{
			m_TxtConfigTime.text = _text;
		}
	}

	private void SetConfigNum(string _text)
	{
		if (m_TxtConfigNum != null)
		{
			m_TxtConfigNum.text = _text;
		}
	}

	private void LogError(string message)
	{
		MJLog.LogError("UI，初始化 {0} UI bind失败，UI总节点名字 {1}", message, gameObject.name);
	}
}
