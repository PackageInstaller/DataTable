using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.UI.WebView;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleGameEvent_XiaoYuEntrance : ModuleGameEvent_Base
{
	protected const string TXT_COPY_WRITING = "txt_copy_writing";

	protected const string TXT_COUNT_DOWN = "txt_count_down";

	protected const string REWARD_LIST = "reward_list";

	protected const string ON_CLICK_VIEW = "on_click_view";

	protected LTextMeshProUGUIBinderWrap<string> m_txtCopyWriting;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCountDown;

	protected LTableViewBinderWrapTable m_rewardList;

	protected LButtonBinderWrap<UnityAction> m_onClickView;

	protected const string REDDOT_NEW = "reddotNew";

	protected new const string IMG_KV_BG = "img_kv_bg";

	protected LImage m_reddotNew;

	protected new LImage m_imgKvBg;

	private int m_actId;

	private TableComponent<CellBasicItem> m_reward_listCellBasicItemTable;

	private GameEventData_XiaoYuEntrance m_store;

	private TimerComponent m_timer;

	private List<RewardData> m_rewardData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddotNew = bind.GetComponent<LImage>("reddotNew");
		m_imgKvBg = bind.GetComponent<LImage>("img_kv_bg");
		m_txtCopyWriting = new LTextMeshProUGUIBinderWrap<string>("txt_copy_writing", bind);
		m_txtCountDown = new LTextMeshProUGUIBinderWrap<string>("txt_count_down", bind);
		m_rewardList = new LTableViewBinderWrapTable("reward_list", bind);
		m_onClickView = new LButtonBinderWrap<UnityAction>("on_click_view", bind);
		m_reward_listCellBasicItemTable = AddComponent<TableComponent<CellBasicItem>>();
	}

	public override void Created()
	{
		base.Created();
		m_timer = AddComponent<TimerComponent>();
		m_rewardList.SetOnAddAction(AddrewardListAction);
		m_onClickView.Add = _OnClickView;
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshDayChange, _OnEventDayChange);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer?.RemoveTimer("LimitTimeTimer");
		m_rewardList.SetOnAddAction(null);
		m_onClickView.Remove = _OnClickView;
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshDayChange, _OnEventDayChange);
	}

	public override void SetActId(int actId, bool isRefresh)
	{
		m_actId = actId;
		_InitModule();
	}

	private void _InitModule()
	{
		GameEventStore store = StoreManager.GetStore<GameEventStore>();
		m_store = store.GetGameEventDataByClass<GameEventData_XiaoYuEntrance>();
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		AzurWorld.CommonTimeManager.TryGetEndTime(data.timelimit, out var endTime);
		_RefreshCountDown(TimeUtility.LeftCountdownShow(endTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD));
		m_timer?.AddTimer("LimitTimeTimer", (float f) =>
		{
			_RefreshCountDown(TimeUtility.LeftCountdownShow(endTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD));
		}, 1f);
		_RefreshView();
	}

	private void _RefreshView()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		if (data == null)
		{
			return;
		}
		_RefreshDesc(data.desc.value);
		m_rewardData = DataUtil.ParseRewardConfig(data.rewardShow);
		m_rewardData?.Sort((RewardData leftData, RewardData rightData) =>
		{
			int itemQuality = AzurWorld.ItemMgr.GetItemQuality(leftData.itemType, leftData.itemId);
			int num = AzurWorld.ItemMgr.GetItemQuality(rightData.itemType, rightData.itemId).CompareTo(itemQuality);
			if (num != 0)
			{
				return num;
			}
			num = leftData.itemType.CompareTo(rightData.itemType);
			return (num != 0) ? num : leftData.itemId.CompareTo(rightData.itemId);
		});
		m_rewardList.Count = m_rewardData?.Count ?? 0;
		_RefreshEntranceReddot();
	}

	private void _OnEventDayChange(EPlayerEvent id, VarList args)
	{
		_RefreshEntranceReddot();
	}

	private void _RefreshEntranceReddot()
	{
		bool active = m_store.SyncEntranceNewReddot();
		m_reddotNew.gameObject.SetActive(active);
	}

	private void _RefreshCountDown(string content)
	{
		m_txtCountDown.Value = content;
	}

	private void _RefreshDesc(string content)
	{
		m_txtCopyWriting.Value = content;
	}

	private void AddrewardListAction(GameObject go, int index, bool isAn, string type)
	{
		CellBasicItem cellBasicItem = m_reward_listCellBasicItemTable.Spawn(go, index);
		RewardData rewardData = m_rewardData.get_Item(index);
		cellBasicItem.SetDataContent(new CellBasicItemParams
		{
			itemType = rewardData.itemType,
			itemId = rewardData.itemId,
			itemNum = rewardData.itemNum
		}, index);
	}

	private void _OnClickView()
	{
		if (m_store != null)
		{
			m_store.ClearEntranceNewReddot();
			_RefreshEntranceReddot();
			new WebViewManager().OpenWebGame(WebViewManager.WebGameType.Xiaoyu);
		}
	}
}
