using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleMainEntrustCollectStarReward : UIModule
{
	protected const string BTN_CLICK = "btn_click";

	protected const string TXT_STAR = "txt_star";

	protected const string RECT_RED_DOT = "rect_red_dot";

	protected const string RECT_SELECT = "rect_select";

	protected const string RECT_NORMAL = "rect_normal";

	protected const string CTRL_NUM = "ctrl_num";

	protected const string IMG_BOX = "img_box";

	protected const string IMG_REWARD_TIP = "img_rewardTip";

	protected LButton m_btnClick;

	protected LTextMeshProUGUI m_txtStar;

	protected RectTransform m_rectRedDot;

	protected RectTransform m_rectSelect;

	protected RectTransform m_rectNormal;

	protected LStatusCtrl m_ctrlNum;

	protected LImage m_imgBox;

	protected LButton m_imgRewardTip;

	private EDungeonEntrustEntranceType m_type = EDungeonEntrustEntranceType.MainEntrust;

	private int m_selectGroup = 1;

	private string m_redDotName;

	private EntrustTaskNewStore m_taskStore;

	private List<int> m_pendingRewardIds;

	private bool m_rewardRequestCompleted;

	private bool m_rewardNetEventsRegistered;

	private const int _selectState = 1;

	private const int _normalState = 0;

	private const string RewardBoxHasReward = "UI/Atlas/EntrustTask/tex_dungeonentrust_icon_bx_box_01.png";

	private const string RewardBoxNoReward = "UI/Atlas/EntrustTask/tex_dungeonentrust_icon_bx_box_02.png";

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClick = bind.GetComponent<LButton>("btn_click");
		m_txtStar = bind.GetComponent<LTextMeshProUGUI>("txt_star");
		m_rectRedDot = bind.GetComponent<RectTransform>("rect_red_dot");
		m_rectSelect = bind.GetComponent<RectTransform>("rect_select");
		m_rectNormal = bind.GetComponent<RectTransform>("rect_normal");
		m_ctrlNum = bind.GetComponent<LStatusCtrl>("ctrl_num");
		m_imgBox = bind.GetComponent<LImage>("img_box");
		m_imgRewardTip = bind.GetComponent<LButton>("img_rewardTip");
	}

	public override void Created()
	{
		ResetRewardRequest();
		if (m_ctrlNum != null)
		{
			m_ctrlNum.Bind(bind);
		}
		m_taskStore = StoreManager.GetStore<EntrustTaskNewStore>();
		m_btnClick.onClick.AddListener(OnBtnClick);
		m_imgRewardTip.onClick.AddListener(OnBtnClick);
		if (m_taskStore != null)
		{
			m_taskStore.OnEntrustRewardRefresh += OnRewardStateRefresh;
		}
		NetManager.RegisterGameNetStateEvent(EGameNetEvent.Recovery, OnRewardRequestNetReset);
		NetManager.RegisterGameNetStateEvent(EGameNetEvent.None, OnRewardRequestNetReset);
		m_rewardNetEventsRegistered = true;
	}

	public override void OnClose()
	{
		ClearRewardRequest();
		base.OnClose();
		m_btnClick.onClick.RemoveListener(OnBtnClick);
		m_imgRewardTip.onClick.RemoveListener(OnBtnClick);
		if (m_taskStore != null)
		{
			m_taskStore.OnEntrustRewardRefresh -= OnRewardStateRefresh;
		}
		if (AzurWorld.RedDotMgr != null && !string.IsNullOrEmpty(m_redDotName))
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_redDotName);
		}
	}

	private void OnBtnClick()
	{
		if (m_pendingRewardIds == null)
		{
			OpenCommonRewardsTipPanel(m_type, m_selectGroup);
		}
	}

	private List<int> GetRewardListByType(EDungeonEntrustEntranceType type, int group)
	{
		List<int> result = new List<int>();
		switch (type)
		{
		case EDungeonEntrustEntranceType.MainEntrust:
			AzurWorld.DungeonEntrustManager.GetMainStoryEntrustCanReceiveRewardIdList(group, result);
			break;
		case EDungeonEntrustEntranceType.IntroductoryTraining:
			AzurWorld.DungeonEntrustManager.GetIntroductoryTrainingCanReceiveRewardIdList(group, result);
			break;
		}
		return result;
	}

	private bool ReqGetDungeonEntrustReward(List<int> rewardIdList)
	{
		if (m_pendingRewardIds != null)
		{
			return true;
		}
		if (rewardIdList == null || rewardIdList.Count == 0 || m_taskStore == null)
		{
			return false;
		}
		m_pendingRewardIds = rewardIdList;
		m_rewardRequestCompleted = false;
		try
		{
			m_taskStore.req_getEntrustReward(rewardIdList, null, (int errorCode) =>
			{
				OnRewardRequestCompleted(rewardIdList, errorCode);
			});
		}
		catch
		{
			if (m_pendingRewardIds == rewardIdList)
			{
				ResetRewardRequest();
			}
			throw;
		}
		return true;
	}

	private void OnRewardRequestCompleted(List<int> rewardIdList, int errorCode)
	{
		if (m_pendingRewardIds == rewardIdList)
		{
			if (errorCode != 0)
			{
				ResetRewardRequest();
				return;
			}
			m_rewardRequestCompleted = true;
			TryCompleteRewardRequest();
		}
	}

	private void TryCompleteRewardRequest()
	{
		if (m_pendingRewardIds == null || !m_rewardRequestCompleted || m_taskStore == null)
		{
			return;
		}
		for (int i = 0; i < m_pendingRewardIds.Count; i++)
		{
			if (!m_taskStore.CheckEntrustRewardReceived(m_pendingRewardIds.get_Item(i)))
			{
				return;
			}
		}
		ResetRewardRequest();
	}

	private void OnRewardRequestNetReset(EGameNetEvent id, VarList args)
	{
		ResetRewardRequest();
	}

	private void ResetRewardRequest()
	{
		m_pendingRewardIds = null;
		m_rewardRequestCompleted = false;
	}

	private void ClearRewardRequest()
	{
		if (m_rewardNetEventsRegistered)
		{
			NetManager.UnregisterGameNetStateEvent(EGameNetEvent.Recovery, OnRewardRequestNetReset);
			NetManager.UnregisterGameNetStateEvent(EGameNetEvent.None, OnRewardRequestNetReset);
			m_rewardNetEventsRegistered = false;
		}
		ResetRewardRequest();
	}

	private int GetEntrustFirstNoReceiveRewardId(EDungeonEntrustEntranceType type, int group)
	{
		int result = -1;
		if (m_taskStore == null)
		{
			return result;
		}
		foreach (TDDungeonEntrustReward item in TDDungeonEntrustRewardTable.GetInfoByTypeAndGroup((int)type, group))
		{
			if (!m_taskStore.EntrustReward.ContainsKey(item.id))
			{
				return item.id;
			}
		}
		return result;
	}

	private void OpenCommonRewardsTipPanel(EDungeonEntrustEntranceType type, int group)
	{
		List<int> rewardListByType = GetRewardListByType(type, group);
		if (!ReqGetDungeonEntrustReward(rewardListByType))
		{
			List<TDDungeonEntrustReward> infoByTypeAndGroup = TDDungeonEntrustRewardTable.GetInfoByTypeAndGroup((int)type, group);
			if (infoByTypeAndGroup != null && infoByTypeAndGroup.Count != 0)
			{
				long canReceiveRewardId = GetEntrustFirstNoReceiveRewardId(type, group);
				OpenCommonRewardsTip(infoByTypeAndGroup, canReceiveRewardId);
			}
		}
	}

	private void OpenCommonRewardsTip(List<TDDungeonEntrustReward> modeInfo, long canReceiveRewardId)
	{
		EntrustTaskNewStore store = StoreManager.GetStore<EntrustTaskNewStore>();
		LuaTable table = LuaShitManager.GetTable("L_UI");
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		string value = TDWordsTable.GetData("ui_common_rewardlist_title_entrust").words.value;
		luaTable.Set("title", value);
		LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
		int value2 = 0;
		int num = 1;
		foreach (TDDungeonEntrustReward item in modeInfo)
		{
			if (GameUtil.GetTimelimitById(item.timelimit, out var startTime, out var _) && TimeUtility.NowServer < startTime)
			{
				continue;
			}
			LuaTable luaTable3 = LuaManager.GetLuaEnv().NewTable();
			luaTable3.Set("isStar", value: true);
			luaTable3.Set("number", item.starNum);
			LuaTable luaTable4 = LuaManager.GetLuaEnv().NewTable();
			int num2 = 1;
			bool value3 = store.CheckEntrustRewardReceived(item.id);
			foreach (RewardData item2 in DataUtil.ParseRewardConfig(item.reward))
			{
				LuaTable luaTable5 = LuaManager.GetLuaEnv().NewTable();
				luaTable5.Set("itemType", item2.itemType);
				luaTable5.Set("itemId", item2.itemId);
				luaTable5.Set("num", item2.itemNum);
				luaTable5.Set("received", value3);
				luaTable4.Set(num2, luaTable5);
				num2++;
			}
			luaTable3.Set("rewardList", luaTable4);
			bool flag = item.id == canReceiveRewardId;
			luaTable3.Set("isSelect", flag);
			luaTable2.Set(num, luaTable3);
			if (flag)
			{
				value2 = num;
			}
			num++;
		}
		luaTable.Set("module_list", luaTable2);
		luaTable.Set("selectIndex", value2);
		table.DoAction("open", "pageCommonRewardsTip", luaTable);
	}

	public void Init(EDungeonEntrustEntranceType type, int groupId)
	{
		m_type = type;
		m_selectGroup = groupId;
		BindRedDot(type, groupId);
		RefreshState();
	}

	private void BindRedDot(EDungeonEntrustEntranceType type, int groupId)
	{
		if (AzurWorld.RedDotMgr != null)
		{
			if (!string.IsNullOrEmpty(m_redDotName))
			{
				AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_redDotName);
			}
			switch (type)
			{
			case EDungeonEntrustEntranceType.MainEntrust:
				m_redDotName = AzurWorld.DungeonEntrustManager.GetMainStoryEntranceRedName(groupId);
				break;
			case EDungeonEntrustEntranceType.IntroductoryTraining:
				m_redDotName = AzurWorld.DungeonEntrustManager.GetIntroductoryTrainingGroupRedName(groupId);
				break;
			}
			AzurWorld.RedDotMgr.BindRedDotRenderer(m_redDotName, m_rectRedDot.gameObject);
		}
	}

	private void RefreshShow(EDungeonEntrustEntranceType type, int selectGroup)
	{
		int num = 0;
		int num2 = 0;
		int entrustFirstNoReceiveRewardId = GetEntrustFirstNoReceiveRewardId(type, selectGroup);
		num2 = ((entrustFirstNoReceiveRewardId <= 0) ? TDDungeonEntrustRewardTable.GeEntrustMaxStarByGroupId(type, selectGroup) : TDBaseTable<TDDungeonEntrustRewardTable, TDDungeonEntrustReward, int>.GetData(entrustFirstNoReceiveRewardId).starNum);
		switch (type)
		{
		case EDungeonEntrustEntranceType.MainEntrust:
			num = AzurWorld.DungeonEntrustManager.GetMainStoryCurrentStarByGroup(selectGroup);
			break;
		case EDungeonEntrustEntranceType.IntroductoryTraining:
			num = m_taskStore.GetIntroductoryTrainingPassLevelByGroup(selectGroup);
			break;
		}
		m_txtStar.text = $"{num}/{num2}";
	}

	private void OnRewardStateRefresh(object pram = null)
	{
		TryCompleteRewardRequest();
		RefreshState();
	}

	public override void Destroy()
	{
		ClearRewardRequest();
		if (m_taskStore != null)
		{
			m_taskStore.OnEntrustRewardRefresh -= OnRewardStateRefresh;
		}
		if (AzurWorld.RedDotMgr != null && !string.IsNullOrEmpty(m_redDotName))
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_redDotName);
		}
		base.Destroy();
	}

	private void RefreshState()
	{
		if (!(m_rectNormal == null) && !(m_ctrlNum == null))
		{
			List<int> rewardListByType = GetRewardListByType(m_type, m_selectGroup);
			bool flag = rewardListByType != null && rewardListByType.Count > 0;
			m_rectNormal.SetActive(!flag);
			m_ctrlNum.ChangeStatus(flag ? 1 : 0);
			m_imgBox.LoadSprite(flag ? "UI/Atlas/EntrustTask/tex_dungeonentrust_icon_bx_box_01.png" : "UI/Atlas/EntrustTask/tex_dungeonentrust_icon_bx_box_02.png");
			m_imgRewardTip.legacyAnimationTriggers.normalTrigger = (flag ? "anim_entrust_normal_full" : "anim_entrust_normal");
			m_imgRewardTip.legacyAnimationTriggers.highlightedTrigger = (flag ? "anim_entrust_hover_full" : "anim_entrust_hover");
			m_imgRewardTip.legacyAnimationTriggers.selectedTrigger = (flag ? "anim_entrust_Selected_full" : "anim_entrust_Selected");
			RefreshShow(m_type, m_selectGroup);
		}
	}

	public void TrySetActive(bool enable)
	{
		bool isActive = TDDungeonEntrustTypeTable.CheckShowStarReward((int)m_type) & enable;
		SetActive(isActive).Forget();
	}
}
