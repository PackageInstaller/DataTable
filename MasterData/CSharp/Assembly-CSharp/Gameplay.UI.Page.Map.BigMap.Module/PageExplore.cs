using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Common;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.UI.worldExplore;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Gameplay.UI.Page.Map.BigMap.Module;

[CSPage("pageExplore")]
public class PageExplore : Azur.Gameplay.UI.Page
{
	protected const string ON_CLICK_CLOSE = "onClick_close";

	protected const string MODULE_EXPLORE_REWARD = "moduleExploreReward";

	protected const string MODULE_EXPLORE_BOSS = "moduleExploreBoss";

	protected const string TOGGLE_BOSS_EXPLORE = "toggle_bossExplore";

	protected const string TXT_BOSS_NAME = "txt_boss_name";

	protected const string TXT_BOSS_DESCRIBE = "txt_boss_describe";

	protected const string TOGGLE_SIGHT_EXPLORE = "toggle_sightExplore";

	protected const string TXT_SIGHT_NAME = "txt_sight_name";

	protected const string TXT_SIGHT_DESCRIBE = "txt_sight_describe";

	protected const string LIST_REWARD = "list_reward";

	protected const string FOCUS_INDEX_ITEM = "focusIndexItem";

	protected const string MODULE_EXPLORE_SIGHT = "moduleExploreSight";

	protected const string TXT_BOSS_OFF = "txt_bossOff";

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected GameObjectBinderWrapBool m_moduleExploreReward;

	protected GameObjectBinderWrapBool m_moduleExploreBoss;

	protected LToggleBinderWrapBool m_toggleBossExplore;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBossName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBossDescribe;

	protected LToggleBinderWrapBool m_toggleSightExplore;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSightName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSightDescribe;

	protected LTableViewBinderWrapTable m_listReward;

	protected LTableViewBinderWrapInt m_focusIndexItem;

	protected GameObjectBinderWrapBool m_moduleExploreSight;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBossOff;

	private UnityAction<GameObject, int, bool, CellExploreReward> m_list_reward_CellExploreReward_action;

	private TableComponent<CellExploreReward> m_list_rewardCellExploreRewardTable;

	protected const string IMG_BOSS_ON = "img_bossOn";

	protected const string IMG_BOSS_OFF = "img_bossOff";

	protected const string IMG_SIGHT_ON = "img_sightOn";

	protected const string IMG_SIGHT_OFF = "img_sightOff";

	protected LImage m_imgBossOn;

	protected LImage m_imgBossOff;

	protected LImage m_imgSightOn;

	protected LImage m_imgSightOff;

	private readonly List<ExploreRewardCellData> m_rewardItems = new List<ExploreRewardCellData>();

	private MapExploreDetailType m_detailType;

	private ExploreBossSightCellData m_detailData;

	private ModuleMapExplorePanelRewardInfo m_rewardInfo;

	private int m_focusIndex;

	private void AddlistRewardAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellExploreReward")
		{
			CellExploreReward arg = m_list_rewardCellExploreRewardTable.Spawn(go);
			m_list_reward_CellExploreReward_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgBossOn = bind.GetComponent<LImage>("img_bossOn");
		m_imgBossOff = bind.GetComponent<LImage>("img_bossOff");
		m_imgSightOn = bind.GetComponent<LImage>("img_sightOn");
		m_imgSightOff = bind.GetComponent<LImage>("img_sightOff");
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_moduleExploreReward = new GameObjectBinderWrapBool("moduleExploreReward", bind);
		m_moduleExploreBoss = new GameObjectBinderWrapBool("moduleExploreBoss", bind);
		m_toggleBossExplore = new LToggleBinderWrapBool("toggle_bossExplore", bind);
		m_txtBossName = new LTextMeshProUGUIBinderWrap<string>("txt_boss_name", bind);
		m_txtBossDescribe = new LTextMeshProUGUIBinderWrap<string>("txt_boss_describe", bind);
		m_toggleSightExplore = new LToggleBinderWrapBool("toggle_sightExplore", bind);
		m_txtSightName = new LTextMeshProUGUIBinderWrap<string>("txt_sight_name", bind);
		m_txtSightDescribe = new LTextMeshProUGUIBinderWrap<string>("txt_sight_describe", bind);
		m_listReward = new LTableViewBinderWrapTable("list_reward", bind);
		m_focusIndexItem = new LTableViewBinderWrapInt("focusIndexItem", bind);
		m_moduleExploreSight = new GameObjectBinderWrapBool("moduleExploreSight", bind);
		m_txtBossOff = new LTextMeshProUGUIBinderWrap<string>("txt_bossOff", bind);
		m_list_rewardCellExploreRewardTable = AddComponent<TableComponent<CellExploreReward>>();
		m_listReward.SetOnAddAction(AddlistRewardAction);
	}

	public override void Created()
	{
		m_onClickClose.Add = OnClickClose;
		m_list_reward_CellExploreReward_action = OnAddRewardCell;
		ResetPageState();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		ApplyOptions(options);
		RefreshPage();
	}

	public override void OnClose()
	{
		ResetPageState();
		base.OnClose();
	}

	private void ApplyOptions(UIOptions openOptions)
	{
		ResetPageState();
		if (!(openOptions is LuaUIOptions { table: not null } luaUIOptions))
		{
			return;
		}
		m_detailType = (MapExploreDetailType)GetInt(luaUIOptions.table, "type", 1);
		if (luaUIOptions.table.ContainsKey("data"))
		{
			LuaTable table = luaUIOptions.table.Get<LuaTable>("data");
			if (m_detailType == MapExploreDetailType.Reward)
			{
				m_rewardInfo = ParseRewardInfo(table);
			}
			else
			{
				m_detailData = ParseDetailData(table, m_detailType);
			}
		}
	}

	private void RefreshPage()
	{
		m_moduleExploreBoss.Value = m_detailType == MapExploreDetailType.Boss;
		m_moduleExploreSight.Value = m_detailType == MapExploreDetailType.Sight;
		m_moduleExploreReward.Value = m_detailType == MapExploreDetailType.Reward;
		switch (m_detailType)
		{
		case MapExploreDetailType.Boss:
			RefreshBossPanel();
			break;
		case MapExploreDetailType.Sight:
			RefreshSightPanel();
			break;
		default:
			RefreshRewardPanel();
			break;
		}
	}

	private void RefreshBossPanel()
	{
		m_toggleBossExplore.Value = m_detailData != null && m_detailData.toggle_finish;
		ExploreBossSightCellData detailData = m_detailData;
		string path = ((detailData != null && detailData.data.rowOffset > 0) ? ExploreLuaHelper.GetFirstResource(m_detailData.data.exploreTexture) : string.Empty);
		if (m_imgBossOn != null)
		{
			m_imgBossOn.LoadSprite(path, isAtlas: false);
		}
		if (m_imgBossOff != null)
		{
			m_imgBossOff.LoadSprite(path, isAtlas: false);
		}
		m_txtBossName.Value = m_detailData?.data.exploreName?.value ?? string.Empty;
		m_txtBossDescribe.Value = m_detailData?.data.introducetext?.value ?? string.Empty;
		ref LTextMeshProUGUIBinderWrap<string> txtBossOff = ref m_txtBossOff;
		ExploreBossSightCellData detailData2 = m_detailData;
		txtBossOff.Value = ((detailData2 == null || detailData2.data.rowOffset <= 0) ? string.Empty : (m_detailData.data.unlocktext?.value ?? string.Empty));
	}

	private void RefreshSightPanel()
	{
		m_toggleSightExplore.Value = m_detailData != null && m_detailData.toggle_finish;
		ExploreBossSightCellData detailData = m_detailData;
		string path = ((detailData != null && detailData.data.rowOffset > 0) ? ExploreLuaHelper.GetFirstResource(m_detailData.data.exploreTexture) : string.Empty);
		if (m_imgSightOn != null)
		{
			m_imgSightOn.LoadSprite(path, isAtlas: false);
		}
		if (m_imgSightOff != null)
		{
			m_imgSightOff.LoadSprite(path, isAtlas: false);
		}
		m_txtSightName.Value = m_detailData?.data.exploreName?.value ?? string.Empty;
		m_txtSightDescribe.Value = m_detailData?.data.introducetext?.value ?? string.Empty;
	}

	private void RefreshRewardPanel()
	{
		m_rewardItems.Clear();
		if (m_rewardInfo.mapId > 0)
		{
			List<TDExploreLevel> exploreRewardTplByMapId = TDExploreLevelTable.GetExploreRewardTplByMapId(m_rewardInfo.mapId);
			exploreRewardTplByMapId.Sort((TDExploreLevel a, TDExploreLevel b) => a.lv.CompareTo(b.lv));
			int num = 0;
			foreach (TDExploreLevel item in exploreRewardTplByMapId)
			{
				if (!string.IsNullOrEmpty(item.reward) || item.ifFly == 1)
				{
					num++;
					m_rewardItems.Add(new ExploreRewardCellData
					{
						go_curLevel = (m_rewardInfo.lv == item.lv),
						levelIcon = ExploreLuaHelper.GetFirstResource(item.exploreLevel),
						rewardList = ConvertRewards(item.reward, item.id, m_rewardInfo.mapId),
						ifFly = (item.ifFly == 1)
					});
					if (m_rewardInfo.lv == item.lv)
					{
						m_focusIndex = num - 1;
					}
				}
			}
		}
		m_listReward.Count = m_rewardItems.Count;
		m_focusIndexItem.Value = m_focusIndex;
	}

	private void ResetPageState()
	{
		m_detailType = MapExploreDetailType.Reward;
		m_detailData = null;
		m_rewardInfo = default;
		m_focusIndex = 0;
		m_rewardItems.Clear();
		m_moduleExploreBoss.Value = false;
		m_moduleExploreSight.Value = false;
		m_moduleExploreReward.Value = false;
		m_toggleBossExplore.Value = false;
		m_toggleSightExplore.Value = false;
		m_txtBossName.Value = string.Empty;
		m_txtBossDescribe.Value = string.Empty;
		m_txtBossOff.Value = string.Empty;
		m_txtSightName.Value = string.Empty;
		m_txtSightDescribe.Value = string.Empty;
		m_listReward.Count = 0;
		m_focusIndexItem.Value = 0;
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}

	private void OnAddRewardCell(GameObject go, int index, bool isAnim, CellExploreReward cell)
	{
		if (cell != null && index >= 0 && index < m_rewardItems.Count)
		{
			cell.SetDataContent(m_rewardItems.get_Item(index), index);
		}
	}

	private static ExploreBossSightCellData ParseDetailData(LuaTable table, MapExploreDetailType detailType)
	{
		if (table == null)
		{
			return null;
		}
		TDExplore data = default;
		if (table.ContainsKey("data"))
		{
			int num = GetInt(table.Get<LuaTable>("data"), "id");
			if (num > 0)
			{
				data = TDBaseTable<TDExploreTable, TDExplore, int>.GetData(num);
			}
		}
		return new ExploreBossSightCellData
		{
			id = GetInt(table, "id"),
			toggle_finish = GetBool(table, "toggle_finish"),
			data = data,
			detailType = detailType
		};
	}

	private static ModuleMapExplorePanelRewardInfo ParseRewardInfo(LuaTable table)
	{
		return new ModuleMapExplorePanelRewardInfo
		{
			mapId = GetInt(table, "map_id"),
			lv = GetInt(table, "lv", 1)
		};
	}

	private static List<CellEntrustRewardData> ConvertRewards(string rewardConfig, int rewardId, int sceneId)
	{
		List<CellEntrustRewardData> list = new List<CellEntrustRewardData>();
		if (!string.IsNullOrEmpty(rewardConfig))
		{
			bool received = StoreManager.GetStore<WorldExploreStore>()?.GetExploreGotId(rewardId, sceneId) ?? false;
			List<RewardData> list2 = DataUtil.ParseRewardConfig(rewardConfig);
			for (int i = 0; i < list2.Count; i++)
			{
				RewardData rewardData = list2.get_Item(i);
				list.Add(new CellEntrustRewardData
				{
					itemType = rewardData.itemType,
					itemId = rewardData.itemId,
					num = rewardData.itemNum,
					received = received
				});
			}
		}
		return list;
	}

	private static int GetInt(LuaTable table, string key, int defaultValue = 0)
	{
		if (table == null || !table.ContainsKey(key))
		{
			return defaultValue;
		}
		object obj = table.Get<object>(key);
		if (obj != null)
		{
			return Convert.ToInt32(obj);
		}
		return defaultValue;
	}

	private static bool GetBool(LuaTable table, string key)
	{
		if (table == null || !table.ContainsKey(key))
		{
			return false;
		}
		object obj = table.Get<object>(key);
		if (obj != null)
		{
			return Convert.ToBoolean(obj);
		}
		return false;
	}
}
