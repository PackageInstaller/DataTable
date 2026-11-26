using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Common;
using Gameplay.UI.Page.Map.BigMap.Module;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.UI.worldExplore;
using Lens.Gameplay.UI.worldExplore.ServerData;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleMapExplorePanel : UIModule
{
	private readonly struct ExploreGroupDefinition(string moduleName, string wordKey)
	{
		public string ModuleName { get; } = moduleName;

		public string WordKey { get; } = wordKey;
	}

	private struct ExploreMapInfoData
	{
		public int mapId;

		public int lv;

		public int exp;

		public int time;
	}

	private const string ACTIVE_FINISH_IMG = "active_finishImg";

	private const string TXT_EXPLORE_NAME = "txt_exploreName";

	private const string LIST_FINISH_TEXT = "list_finishText";

	private const string REWARD_PROCESS = "rewardProcess";

	private const string TOGGLE_HAVE_REWARD = "toggleHaveReward";

	private const string LIST_EXPLORE_GROUP = "list_exploreGroup";

	private const string ON_CLICK_RECEIVE_REWARD = "onClick_receiveReward";

	private const string ON_CLICK_REWARD_DETAIL = "onClick_rewardDetail";

	private const string TXT_TIPS = "txt_tips";

	private const string ACTIVE_DEC_IMG = "active_decImg";

	private const string TXT_FLY_REWARD = "txt_fly_reward";

	private const string GO_FLY_REWARD = "go_fly_reward";

	private GameObjectBinderWrapBool m_activeFinishImg;

	private LTextMeshProUGUIBinderWrap<string> m_txtExploreName;

	private LListBinderModuleWrap<CellExploreTxt> m_listFinishText;

	private LImageBinderWrapFloat m_rewardProcess;

	private LToggleBinderWrapBool m_toggleHaveReward;

	private LTableViewBinderWrapTable m_listExploreGroup;

	private LButtonBinderWrap<UnityAction> m_onClickReceiveReward;

	private LButtonBinderWrap<UnityAction> m_onClickRewardDetail;

	private LTextMeshProUGUIBinderWrap<string> m_txtTips;

	private GameObjectBinderWrapBool m_activeDecImg;

	private LTextMeshProUGUIBinderWrap<string> m_txtFlyReward;

	private GameObjectBinderWrapBool m_goFlyReward;

	private UnityAction<GameObject, int, bool, CellExploreGroupContent> m_list_exploreGroup_CellExploreGroupContent_action;

	private TableComponent<CellExploreGroupContent> m_list_exploreGroupCellExploreGroupContentTable;

	private const string REWARD_ANIM = "rewardAnim";

	private Animation m_rewardAnim;

	private static readonly Dictionary<int, ExploreGroupDefinition> s_exploreCategoryMap = new Dictionary<int, ExploreGroupDefinition>
	{
		[1] = new ExploreGroupDefinition("moduleExploreGroup_play", "ui_moduleMapExplorePanel_01"),
		[2] = new ExploreGroupDefinition("moduleExploreGroup_play", "ui_moduleMapExplorePanel_02"),
		[3] = new ExploreGroupDefinition("moduleExploreGroup_boss", "ui_moduleMapExplorePanel_03"),
		[4] = new ExploreGroupDefinition("moduleExploreGroup_sight", "ui_moduleMapExplorePanel_04")
	};

	private static readonly Dictionary<int, string> s_levelTextMap = new Dictionary<int, string>
	{
		[0] = "0",
		[1] = "I",
		[2] = "II",
		[3] = "III",
		[4] = "IV",
		[5] = "V"
	};

	private readonly List<ExploreGroupContentData> m_groupItems = new List<ExploreGroupContentData>();

	private readonly List<ExploreTxtCellData> m_finishTextItems = new List<ExploreTxtCellData>();

	private WorldExploreStore m_worldExploreStore;

	private ExploreMapInfoData m_exploreInfo;

	private int m_sceneId;

	private void AddlistExploreGroupAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellExploreGroupContent")
		{
			CellExploreGroupContent arg = m_list_exploreGroupCellExploreGroupContentTable.Spawn(go, index);
			m_list_exploreGroup_CellExploreGroupContent_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_rewardAnim = bind.GetComponent<Animation>("rewardAnim");
		m_activeFinishImg = new GameObjectBinderWrapBool("active_finishImg", bind);
		m_txtExploreName = new LTextMeshProUGUIBinderWrap<string>("txt_exploreName", bind);
		m_listFinishText = new LListBinderModuleWrap<CellExploreTxt>("list_finishText", bind, this);
		m_rewardProcess = new LImageBinderWrapFloat("rewardProcess", bind);
		m_toggleHaveReward = new LToggleBinderWrapBool("toggleHaveReward", bind);
		m_listExploreGroup = new LTableViewBinderWrapTable("list_exploreGroup", bind);
		m_onClickReceiveReward = new LButtonBinderWrap<UnityAction>("onClick_receiveReward", bind);
		m_onClickRewardDetail = new LButtonBinderWrap<UnityAction>("onClick_rewardDetail", bind);
		m_txtTips = new LTextMeshProUGUIBinderWrap<string>("txt_tips", bind);
		m_activeDecImg = new GameObjectBinderWrapBool("active_decImg", bind);
		m_txtFlyReward = new LTextMeshProUGUIBinderWrap<string>("txt_fly_reward", bind);
		m_goFlyReward = new GameObjectBinderWrapBool("go_fly_reward", bind);
		m_list_exploreGroupCellExploreGroupContentTable = AddComponent<TableComponent<CellExploreGroupContent>>();
		m_listExploreGroup.SetOnAddAction(AddlistExploreGroupAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listFinishText.Dispose();
		m_listExploreGroup.Dispose();
	}

	public override void Created()
	{
		m_worldExploreStore = StoreManager.GetStore<WorldExploreStore>();
		m_list_exploreGroup_CellExploreGroupContent_action = OnAddExploreGroup;
		m_onClickReceiveReward.Add = OnClickReceiveReward;
		m_onClickRewardDetail.Add = OnClickRewardDetail;
		m_listFinishText.SetOnAddAction(OnAddFinishText);
		ResetPanelState();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RefreshExploreStoreListener(listen: true);
	}

	public override void OnClose()
	{
		RefreshExploreStoreListener(listen: false);
		ResetPanelState();
		base.OnClose();
	}

	public override void Destroy()
	{
		RefreshExploreStoreListener(listen: false);
		base.Destroy();
	}

	public void SetMapExploreData(int sceneId)
	{
		m_sceneId = sceneId;
		m_exploreInfo = GetExploreInfo(sceneId);
		List<TDExplore> exploreTplByMapId = TDExploreTable.GetExploreTplByMapId(m_exploreInfo.mapId);
		if (exploreTplByMapId == null || exploreTplByMapId.Count == 0)
		{
			ResetPanelState();
			return;
		}
		List<TDExploreLevel> exploreRewardTplByMapId = TDExploreLevelTable.GetExploreRewardTplByMapId(sceneId);
		bool flag = m_exploreInfo.time > 0;
		m_activeFinishImg.Value = flag;
		m_activeDecImg.Value = !flag;
		RefreshExploreName(flag);
		RefreshRewardState(exploreRewardTplByMapId);
		RefreshRewardProgress(exploreRewardTplByMapId);
		RefreshGroupList(exploreTplByMapId);
		RefreshFinishTime();
		RefreshFlyReward(exploreRewardTplByMapId);
	}

	private void OnClickReceiveReward()
	{
		if (m_sceneId <= 0)
		{
			return;
		}
		List<TDExploreLevel> exploreRewardTplByMapId = TDExploreLevelTable.GetExploreRewardTplByMapId(m_sceneId);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (TDExploreLevel item in exploreRewardTplByMapId)
		{
			if (m_exploreInfo.lv >= item.lv)
			{
				dictionary.set_Item(item.id, item.id);
			}
		}
		if (HasExploreRewards(dictionary, m_sceneId))
		{
			m_worldExploreStore?.ReqWorldExploreReward(m_sceneId);
		}
		else
		{
			OpenRewardPreview();
		}
	}

	private void OnClickRewardDetail()
	{
		OpenRewardPreview();
	}

	private void OnExploreDataChanged(EWorldExploreStoreEvent eventId, VarList args)
	{
		if (m_sceneId > 0)
		{
			SetMapExploreData(m_sceneId);
		}
	}

	private void RefreshExploreStoreListener(bool listen)
	{
		if (m_worldExploreStore != null)
		{
			m_worldExploreStore.UnListen(EWorldExploreStoreEvent.ExplorationSync, OnExploreDataChanged);
			m_worldExploreStore.UnListen(EWorldExploreStoreEvent.MapExploreReward, OnExploreDataChanged);
			if (listen)
			{
				m_worldExploreStore.Listen(EWorldExploreStoreEvent.ExplorationSync, OnExploreDataChanged);
				m_worldExploreStore.Listen(EWorldExploreStoreEvent.MapExploreReward, OnExploreDataChanged);
			}
		}
	}

	private void ResetPanelState()
	{
		m_exploreInfo = new ExploreMapInfoData
		{
			lv = 0
		};
		m_groupItems.Clear();
		m_finishTextItems.Clear();
		m_activeFinishImg.Value = false;
		m_activeDecImg.Value = false;
		m_txtExploreName.Value = string.Empty;
		m_rewardProcess.Value = 0f;
		m_toggleHaveReward.Value = true;
		m_txtTips.Value = string.Empty;
		m_txtFlyReward.Value = string.Empty;
		m_goFlyReward.Value = false;
		m_listExploreGroup.Count = 0;
		m_listFinishText.Count = 0;
		if (m_rewardAnim != null)
		{
			m_rewardAnim.enabled = false;
		}
	}

	private ExploreMapInfoData GetExploreInfo(int sceneId)
	{
		ExploreMapInfoData result = new ExploreMapInfoData
		{
			mapId = sceneId,
			lv = 0,
			exp = 0,
			time = 0
		};
		ExplorationMapInfoData explorationMapInfoData = m_worldExploreStore?.GetExploreInfo(sceneId);
		if (explorationMapInfoData == null)
		{
			return result;
		}
		result.mapId = ((explorationMapInfoData.mapId > 0) ? explorationMapInfoData.mapId : sceneId);
		result.lv = Mathf.Max(0, explorationMapInfoData.lv);
		result.exp = Mathf.Max(0, explorationMapInfoData.exp);
		result.time = Mathf.Max(0, explorationMapInfoData.time);
		return result;
	}

	private void RefreshExploreName(bool isAllFinish)
	{
		string text = (isAllFinish ? TDWordsTable.GetValue("ui_moduleMapExplorePanel_05") : TDWordsTable.Get("notice_pageBigMap_03", GetLevelText(m_exploreInfo.lv)));
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(m_exploreInfo.mapId);
		m_txtExploreName.Value = ((data.rowOffset != 0) ? (data.city.value + text) : string.Empty);
	}

	private void RefreshRewardState(List<TDExploreLevel> allRewardLevels)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		foreach (TDExploreLevel allRewardLevel in allRewardLevels)
		{
			dictionary.set_Item(allRewardLevel.id, allRewardLevel.id);
			if (m_exploreInfo.lv >= allRewardLevel.lv)
			{
				dictionary2.set_Item(allRewardLevel.id, allRewardLevel.id);
			}
		}
		bool flag = HasExploreRewards(dictionary, m_sceneId);
		bool enabled = HasExploreRewards(dictionary2, m_sceneId);
		m_toggleHaveReward.Value = flag || m_exploreInfo.lv < allRewardLevels.Count;
		if (m_rewardAnim != null)
		{
			m_rewardAnim.enabled = enabled;
		}
	}

	private void RefreshRewardProgress(List<TDExploreLevel> allRewardLevels)
	{
		if (allRewardLevels == null || allRewardLevels.Count == 0)
		{
			m_rewardProcess.Value = 0f;
			m_txtTips.Value = string.Empty;
			return;
		}
		if (m_exploreInfo.lv >= allRewardLevels.Count)
		{
			m_rewardProcess.Value = 1f;
			m_txtTips.Value = TDWordsTable.GetValue("explore_reward_complete");
			return;
		}
		TDExploreLevel? exploreRewardByMapIdAndLevel = TDExploreLevelTable.GetExploreRewardByMapIdAndLevel(m_sceneId, m_exploreInfo.lv + 1);
		if (!exploreRewardByMapIdAndLevel.HasValue || exploreRewardByMapIdAndLevel.Value.exp <= 0)
		{
			m_rewardProcess.Value = 0f;
			m_txtTips.Value = string.Empty;
		}
		else
		{
			int arg = Mathf.Max(exploreRewardByMapIdAndLevel.Value.exp - m_exploreInfo.exp, 0);
			m_rewardProcess.Value = Mathf.Clamp01((float)m_exploreInfo.exp / (float)exploreRewardByMapIdAndLevel.Value.exp);
			m_txtTips.Value = TDWordsTable.Get("explore_reward_on", arg);
		}
	}

	private void RefreshGroupList(List<TDExplore> exploreData)
	{
		Dictionary<int, List<TDExplore>> dictionary = new Dictionary<int, List<TDExplore>>();
		foreach (TDExplore exploreDatum in exploreData)
		{
			if (!dictionary.TryGetValue(exploreDatum.category, out var value))
			{
				value = new List<TDExplore>();
				dictionary.Add(exploreDatum.category, value);
			}
			value.Add(exploreDatum);
		}
		m_groupItems.Clear();
		for (int i = 1; i <= s_exploreCategoryMap.Count; i++)
		{
			if (dictionary.TryGetValue(i, out var value2) && value2 != null && value2.Count != 0)
			{
				ExploreGroupDefinition exploreGroupDefinition = s_exploreCategoryMap.get_Item(i);
				m_groupItems.Add(new ExploreGroupContentData
				{
					category = i,
					sceneId = m_exploreInfo.mapId,
					name = TDWordsTable.GetValue(exploreGroupDefinition.WordKey),
					module = exploreGroupDefinition.ModuleName,
					groupData = value2
				});
			}
		}
		m_listExploreGroup.Count = m_groupItems.Count;
	}

	private void RefreshFinishTime()
	{
		m_finishTextItems.Clear();
		if (m_exploreInfo.time > 0)
		{
			string timeStringWithFormat = TimeUtility.GetTimeStringWithFormat(Mathf.CeilToInt(m_exploreInfo.time), "yyyy.MM.dd");
			for (int i = 0; i < timeStringWithFormat.Length; i++)
			{
				m_finishTextItems.Add(new ExploreTxtCellData
				{
					txt = timeStringWithFormat.get_Chars(i).ToString(),
					index = i + 1
				});
			}
		}
		m_listFinishText.Count = m_finishTextItems.Count;
	}

	private void RefreshFlyReward(List<TDExploreLevel> allRewardLevels)
	{
		int flyUnlockLevel = GetFlyUnlockLevel(allRewardLevels);
		if (m_exploreInfo.lv >= flyUnlockLevel)
		{
			m_goFlyReward.Value = false;
			m_txtFlyReward.Value = string.Empty;
			return;
		}
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(m_exploreInfo.mapId);
		string arg = ((data.rowOffset != 0) ? data.city.value : string.Empty);
		m_goFlyReward.Value = true;
		m_txtFlyReward.Value = TDWordsTable.Get("notice_ui_fly_forbidden", flyUnlockLevel, arg);
	}

	private void OpenRewardPreview()
	{
		BuildRewardPreviewData(out var rewardModules, out var focusIndex);
		if (rewardModules.Count > 0)
		{
			UIManager.Open("pageCommonRewardsTip", new PageCommonRewardsTipOptions
			{
				title = TDWordsTable.GetValue("ui_common_rewardlist_title_explore"),
				moduleList = rewardModules,
				selectIndex = focusIndex
			});
		}
	}

	private void BuildRewardPreviewData(out List<CommonRewardsItemData> rewardModules, out int focusIndex)
	{
		rewardModules = new List<CommonRewardsItemData>();
		focusIndex = 0;
		List<TDExploreLevel> exploreRewardTplByMapId = TDExploreLevelTable.GetExploreRewardTplByMapId(m_exploreInfo.mapId);
		exploreRewardTplByMapId.Sort((TDExploreLevel a, TDExploreLevel b) => a.lv.CompareTo(b.lv));
		int num = 0;
		foreach (TDExploreLevel item in exploreRewardTplByMapId)
		{
			if (!string.IsNullOrEmpty(item.reward))
			{
				num++;
				bool received = IsRewardReceived(item.id, m_exploreInfo.mapId);
				List<CellEntrustRewardData> list = new List<CellEntrustRewardData>();
				List<RewardData> list2 = DataUtil.ParseRewardConfig(item.reward);
				for (int num2 = 0; num2 < list2.Count; num2++)
				{
					RewardData rewardData = list2.get_Item(num2);
					list.Add(new CellEntrustRewardData
					{
						itemType = rewardData.itemType,
						itemId = rewardData.itemId,
						num = rewardData.itemNum,
						received = received
					});
				}
				bool flag = m_exploreInfo.lv + 1 == item.lv;
				if (flag)
				{
					focusIndex = num;
				}
				string reward_tips = ((item.ifFly == m_exploreInfo.lv) ? TDWordsTable.GetValue("residual_code_modulemapexplorepanel_01") : string.Empty);
				rewardModules.Add(new CommonRewardsItemData
				{
					isStar = false,
					reward_icon = ExploreLuaHelper.GetFirstResource(item.exploreLevel),
					rewardList = list,
					isSelect = flag,
					reward_tips = reward_tips,
					txt_content = TDWordsTable.GetValue("ui_common_rewardlist_desc_explore")
				});
			}
		}
	}

	private bool HasExploreRewards(Dictionary<int, int> rewardIds, int sceneId)
	{
		if (m_worldExploreStore == null || rewardIds == null || rewardIds.Count == 0)
		{
			return false;
		}
		return m_worldExploreStore.GetExploreHaveRewards(rewardIds.Keys, sceneId);
	}

	private bool IsRewardReceived(int rewardId, int sceneId)
	{
		if (m_worldExploreStore != null)
		{
			return m_worldExploreStore.GetExploreGotId(rewardId, sceneId);
		}
		return false;
	}

	private int GetFlyUnlockLevel(List<TDExploreLevel> rewardLevels)
	{
		if (rewardLevels == null)
		{
			return 1;
		}
		foreach (TDExploreLevel rewardLevel in rewardLevels)
		{
			if (rewardLevel.ifFly == 1)
			{
				return rewardLevel.lv;
			}
		}
		return 1;
	}

	private string GetLevelText(int level)
	{
		if (!s_levelTextMap.TryGetValue(level, out var value))
		{
			return s_levelTextMap.get_Item(0);
		}
		return value;
	}

	private void OnAddExploreGroup(GameObject go, int index, bool isAnim, CellExploreGroupContent cell)
	{
		if (cell != null && index >= 0 && index < m_groupItems.Count)
		{
			cell.SetDataContent(m_groupItems.get_Item(index), index);
		}
	}

	private void OnAddFinishText(GameObject go, int index, bool isAnim, CellExploreTxt cell)
	{
		if (cell != null && index >= 0 && index < m_finishTextItems.Count)
		{
			cell.SetDataContent(m_finishTextItems.get_Item(index), index);
		}
	}
}
