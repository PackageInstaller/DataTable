using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleGameEvent_StarLevel : ModuleGameEvent_Base
{
	protected const string TXT_LEVEL = "txt_level";

	protected const string SCROLL_TO = "scroll_to";

	protected const string REWARD_LIST = "reward_list";

	protected const string ON_CLICK_HELP = "onClick_help";

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	protected LGridViewBinderWrapInt m_scrollTo;

	protected LGridViewBinderModuleWrap<CellGameEvent_StarLevelReward> m_rewardList;

	protected LButtonBinderWrap<UnityAction> m_onClickHelp;

	protected const string VIEWPORT = "Viewport";

	protected const string CELL_LOCK_CONDITION = "cellLockCondition";

	protected const string GRID_LOCK_CONDITION = "grid_lockCondition";

	protected const string GRID_VIEW_REWARD_LIST = "gridView_rewardList";

	protected RectTransform m_viewport;

	protected RectTransform m_cellLockCondition;

	protected RectTransform m_gridLockCondition;

	protected LGridView m_gridViewRewardList;

	private const string StarLevelMoveToTag = "starlevelMoveto";

	private int m_actId;

	private bool m_isInit;

	private TDGameEvents m_eventCfg;

	private GameEventData m_gameEventData;

	private TableComponent<CellGameEvent_StarLevelReward> m_cellBasicItems;

	private Dictionary<int, CellGameEvent_StarLevelReward> m_cellDic;

	private List<GameEventRewardState> rewardStateList;

	private List<uint> canRewardList;

	private uint[] canRewardArray;

	private bool isInitAnim;

	private bool m_isActivityRewardGet;

	public override void BindComponent()
	{
		base.BindComponent();
		m_viewport = bind.GetComponent<RectTransform>("Viewport");
		m_cellLockCondition = bind.GetComponent<RectTransform>("cellLockCondition");
		m_gridLockCondition = bind.GetComponent<RectTransform>("grid_lockCondition");
		m_gridViewRewardList = bind.GetComponent<LGridView>("gridView_rewardList");
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_scrollTo = new LGridViewBinderWrapInt("scroll_to", bind);
		m_rewardList = new LGridViewBinderModuleWrap<CellGameEvent_StarLevelReward>("reward_list", bind, this);
		m_onClickHelp = new LButtonBinderWrap<UnityAction>("onClick_help", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_rewardList.Dispose();
	}

	public override void Created()
	{
		base.Created();
		RegistEvent();
		m_cellDic = new Dictionary<int, CellGameEvent_StarLevelReward>();
		m_gridViewRewardList.Padding.top = 14;
		m_gridViewRewardList.Padding.bottom = 14;
	}

	public override void OnClose()
	{
		m_isInit = false;
		m_cellDic.Clear();
		UnregistEvent();
		base.OnClose();
	}

	private void RegistEvent()
	{
		m_onClickHelp.Add = OnClickHelp;
		m_cellBasicItems = AddComponent<TableComponent<CellGameEvent_StarLevelReward>>();
		LGridView gridViewRewardList = m_gridViewRewardList;
		gridViewRewardList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(gridViewRewardList.cellOnUseDelegate, new CellOnUseDelegate(OnRewardListAdd));
		LGridView gridViewRewardList2 = m_gridViewRewardList;
		gridViewRewardList2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(gridViewRewardList2.refreshCellsFinish, new RefreshCellsFinish(OnRewardListFinish));
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerBaseDataEvent, OnEventPlayerLevelChange);
	}

	private void UnregistEvent()
	{
		m_onClickHelp.Remove = OnClickHelp;
		LGridView gridViewRewardList = m_gridViewRewardList;
		gridViewRewardList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(gridViewRewardList.cellOnUseDelegate, new CellOnUseDelegate(OnRewardListAdd));
		LGridView gridViewRewardList2 = m_gridViewRewardList;
		gridViewRewardList2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(gridViewRewardList2.refreshCellsFinish, new RefreshCellsFinish(OnRewardListFinish));
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerBaseDataEvent, OnEventPlayerLevelChange);
	}

	public override void SetActId(int actId, bool isRefresh)
	{
		m_actId = actId;
		m_scrollTo.Value = 1;
		m_eventCfg = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		RefreshLevelUI();
		m_gameEventData = StoreManager.GetStore<GameEventStore>().GetHistoryGameEventData(m_actId);
		if (m_gameEventData == null)
		{
			return;
		}
		rewardStateList = m_gameEventData.GetAllRewardStates();
		if (canRewardList != null)
		{
			canRewardList.Clear();
		}
		else
		{
			canRewardList = new List<uint>();
		}
		for (int i = 0; i < rewardStateList.Count; i++)
		{
			if (rewardStateList.get_Item(i).reward_state == ActivityRewardState.ArsFinish)
			{
				canRewardList.Add((uint)rewardStateList.get_Item(i).reward_id);
			}
		}
		canRewardArray = canRewardList.ToArray();
		if (m_isInit & isRefresh)
		{
			foreach (KeyValuePair<int, CellGameEvent_StarLevelReward> item in m_cellDic)
			{
				item.Value.OnRefreshUI(rewardStateList.get_Item(item.Key), isRefresh);
			}
		}
		else
		{
			int num = -1;
			for (int j = 0; j < rewardStateList.Count; j++)
			{
				if (rewardStateList.get_Item(j).reward_state == ActivityRewardState.ArsFinish || rewardStateList.get_Item(j).reward_state == ActivityRewardState.ArsNone)
				{
					num = j;
					break;
				}
			}
			int input_index = num;
			if (num < 1)
			{
				input_index = 0;
			}
			else
			{
				input_index = num - 1;
			}
			int num2 = rewardStateList.Count - 4;
			if (input_index > num2)
			{
				input_index = num2;
			}
			if (!m_isInit)
			{
				isInitAnim = true;
				refreshRewardList(input_index);
				NewOrResetTimer("starlevelMoveto", (float _) =>
				{
					isInitAnim = false;
					m_gridViewRewardList.FocusItemIndex(input_index, force: true, immediately: true);
				}, 0.2f);
			}
			else
			{
				isInitAnim = false;
				refreshRewardList(input_index);
			}
		}
		m_isInit = true;
	}

	private void RefreshLevelUI()
	{
		int level = AzurWorld.playerMgr.myPlayerData.baseInfoData.level;
		m_txtLevel.Value = level.ToString();
	}

	private void refreshRewardList(int index)
	{
		m_cellDic.Clear();
		m_gridViewRewardList.totalCount = rewardStateList.Count;
		m_gridViewRewardList.ReloadData(index, fillViewRect: true, refreshImmediately: true);
	}

	private void OnDoRewardFinishIn()
	{
		List<int> list = new List<int>(m_cellDic.Keys);
		list.Sort();
		foreach (int item in list)
		{
			m_cellDic.get_Item(item).OnDoRewardFinishIn();
		}
		VarList varList = VarList.Get();
		varList.AddInt(m_actId);
		EventAdapter<EGameEventEvent>.GetInstance().Dispatch(EGameEventEvent.refreshEventTabs, varList);
	}

	private void OnRewardListAdd(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellGameEvent_StarLevelReward cellGameEvent_StarLevelReward = m_cellBasicItems.Spawn(cell.gameObject, id);
		cellGameEvent_StarLevelReward.SetData(rewardStateList.get_Item(id), OnClickReward);
		m_cellDic.set_Item(id, cellGameEvent_StarLevelReward);
	}

	private void OnRewardListFinish()
	{
		if (isInitAnim)
		{
			return;
		}
		isInitAnim = true;
		foreach (KeyValuePair<int, CellGameEvent_StarLevelReward> item2 in m_cellDic)
		{
			item2.Value.HideInitShow();
		}
		List<int> list = new List<int>(m_cellDic.Keys);
		list.Sort();
		int num = 0;
		foreach (int item3 in list)
		{
			CellGameEvent_StarLevelReward item = m_cellDic.get_Item(item3);
			float delayTime = (float)num * 0.2f + 0.2f;
			NewOrResetTimer($"starlv_appear_anim_{item3}", (float _) =>
			{
				item.PlayShowAnim();
			}, delayTime);
			num++;
		}
	}

	private void OnClickHelp()
	{
		PageCommonIntroductionNewParams pageCommonIntroductionNewParams = ClassManager.Get<PageCommonIntroductionNewParams>();
		pageCommonIntroductionNewParams.groupId = m_eventCfg.help;
		UIManager.Open<PageCommonIntroductionNew>(pageCommonIntroductionNewParams);
	}

	private void OnClickReward(int rewardGroupId)
	{
		if (m_isActivityRewardGet || canRewardArray == null || canRewardArray.Length == 0)
		{
			return;
		}
		m_isActivityRewardGet = true;
		StoreManager.GetStore<GameEventStore>();
		_ = 0;
		CSActivityReward cSActivityReward = ProtoFactory.Get<CSActivityReward>();
		cSActivityReward.activityId = (uint)rewardGroupId;
		cSActivityReward.rewardIdLists = canRewardArray;
		NetManager.SendMessage(CSProtoIDType.CSProtoActivityReward, cSActivityReward, (int errCode, object o) =>
		{
			if (errCode != 0)
			{
				m_isActivityRewardGet = false;
			}
			else if (!(o is Rewards rewards))
			{
				MJLog.LogError("[{0}] 获取奖励数据失败！预期的类型：{1}；得到：{2}", ELogModule.Home, "Rewards", o.GetType());
			}
			else
			{
				DataUtil.ParseRewardConfig(rewards.rewards, needSort: true);
				WorldHelper.GetRewardData(rewards, DataConst.tempDropRewardList);
				AzurWorld.RewardManager.ShowFullPageReward(rewards.rewards, () =>
				{
					foreach (GameEventRewardState rewardState in rewardStateList)
					{
						uint[] array = canRewardArray;
						foreach (uint num in array)
						{
							if (rewardState.reward_id == num)
							{
								rewardState.reward_state = ActivityRewardState.ArsRewarded;
								break;
							}
						}
					}
					foreach (KeyValuePair<int, CellGameEvent_StarLevelReward> item in m_cellDic)
					{
						if (item.Key >= 0 && item.Key < rewardStateList.Count)
						{
							item.Value.OnRefreshUI(rewardStateList.get_Item(item.Key), isRefresh: true);
						}
					}
					OnDoRewardFinishIn();
					m_isActivityRewardGet = false;
				}, null);
			}
		});
	}

	private void OnEventPlayerLevelChange(EPlayerEvent id, VarList args)
	{
		RefreshLevelUI();
	}
}
