using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleActivityHeroTrialType : UIModule
{
	protected const string TXT_TIME = "txt_time";

	protected const string ON_CLICK_REWARD = "on_click_reward";

	protected const string ON_CLICK_GACHA = "on_click_gacha";

	protected const string ON_CLICK_DUNGEON = "on_click_dungeon";

	protected const string ACTIVE_BTN_REWARD = "active_btn_reward";

	protected const string ACTIVE_IN_PROGRESS = "active_in_progress";

	protected const string ACTIVE_IN_COMPLETED = "active_in_completed";

	protected const string ON_CLICK_HELP = "on_click_help";

	protected const string CELL_DETAILS = "cell_details";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected LButtonBinderWrap<UnityAction> m_onClickReward;

	protected LButtonBinderWrap<UnityAction> m_onClickGacha;

	protected LButtonBinderWrap<UnityAction> m_onClickDungeon;

	protected GameObjectBinderWrapBool m_activeBtnReward;

	protected GameObjectBinderWrapBool m_activeInProgress;

	protected GameObjectBinderWrapBool m_activeInCompleted;

	protected LButtonBinderWrap<UnityAction> m_onClickHelp;

	protected UIBindingBinderWrap<CellHeroTrialDetails> m_cellDetails;

	protected const string ANIM_TYPE = "anim_type";

	protected const string HERO_LIST = "heroList";

	protected const string REWARD_LIST = "rewardList";

	protected Animation m_animType;

	protected LTableView m_heroList;

	protected LTableView m_rewardList;

	private int m_actId;

	private int m_systemId;

	private int m_curSelectIdx;

	private Action m_onRewardGot;

	private Action<int> m_onHeroClicked;

	private List<RewardData> m_rewardData;

	private bool m_isDataInit;

	private TimerComponent m_timer;

	private TableComponent<CellHeroTrialItem> m_cellHeroTrialItems;

	private TableComponent<CellBasicItem> m_cellBasicItems;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animType = bind.GetComponent<Animation>("anim_type");
		m_heroList = bind.GetComponent<LTableView>("heroList");
		m_rewardList = bind.GetComponent<LTableView>("rewardList");
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_onClickReward = new LButtonBinderWrap<UnityAction>("on_click_reward", bind);
		m_onClickGacha = new LButtonBinderWrap<UnityAction>("on_click_gacha", bind);
		m_onClickDungeon = new LButtonBinderWrap<UnityAction>("on_click_dungeon", bind);
		m_activeBtnReward = new GameObjectBinderWrapBool("active_btn_reward", bind);
		m_activeInProgress = new GameObjectBinderWrapBool("active_in_progress", bind);
		m_activeInCompleted = new GameObjectBinderWrapBool("active_in_completed", bind);
		m_onClickHelp = new LButtonBinderWrap<UnityAction>("on_click_help", bind);
		m_cellDetails = new UIBindingBinderWrap<CellHeroTrialDetails>("cell_details", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellDetails.Dispose();
	}

	public override void Created()
	{
		m_cellHeroTrialItems = AddComponent<TableComponent<CellHeroTrialItem>>();
		m_cellBasicItems = AddComponent<TableComponent<CellBasicItem>>();
		m_timer = AddComponent<TimerComponent>();
		LTableView heroList = m_heroList;
		heroList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(heroList.cellOnUseDelegate, new CellOnUseDelegate(_OnHeroTrialListAdd));
		LTableView rewardList = m_rewardList;
		rewardList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(rewardList.cellOnUseDelegate, new CellOnUseDelegate(_OnRewardListAdd));
	}

	public override void OnOpen()
	{
		m_onClickDungeon.Add = _OnClickDungeon;
		m_onClickGacha.Add = _OnClickGacha;
		m_onClickHelp.Add = _OnClickHelp;
		m_onClickReward.Add = _OnClickReward;
	}

	public override void Destroy()
	{
		LTableView heroList = m_heroList;
		heroList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(heroList.cellOnUseDelegate, new CellOnUseDelegate(_OnHeroTrialListAdd));
		LTableView rewardList = m_rewardList;
		rewardList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(rewardList.cellOnUseDelegate, new CellOnUseDelegate(_OnRewardListAdd));
		base.Destroy();
	}

	public override void OnClose()
	{
		m_isDataInit = false;
		m_timer?.RemoveTimer("LimitTimeTimer");
		m_onClickDungeon.Remove = _OnClickDungeon;
		m_onClickGacha.Remove = _OnClickGacha;
		m_onClickHelp.Remove = _OnClickHelp;
		m_onClickReward.Remove = _OnClickReward;
	}

	public void SetData(int actId, int systemId, Action onRewardGot, Action<int> onHeroClicked)
	{
		m_actId = actId;
		m_systemId = systemId;
		m_onRewardGot = onRewardGot;
		m_onHeroClicked = onHeroClicked;
		m_isDataInit = true;
		_InitTimer();
		_InitHeroList();
	}

	public void PlayEnterAnim(bool isPlay)
	{
		_PlayHeroCellEnterAnim(isPlay);
		if (!(m_animType == null))
		{
			if (!isPlay)
			{
				_SampleAnimToEnd(m_animType);
				return;
			}
			m_animType.Stop();
			m_animType.Rewind();
			m_animType.Play();
		}
	}

	private static void _SampleAnimToEnd(Animation anim)
	{
		AnimationClip clip = anim.clip;
		if (!(clip == null))
		{
			AnimationState animationState = anim.get_Item(clip.name);
			if (!(animationState == null))
			{
				anim.Play();
				animationState.normalizedTime = 1f;
				anim.Sample();
				anim.Stop();
			}
		}
	}

	public void SetSelectIdx(int curSelectIdx, bool isClicked = false)
	{
		m_curSelectIdx = curSelectIdx;
		_RefreshRewardState();
		_RefreshRewardList();
		_RefreshHeroDetails(isClicked);
		foreach (CellHeroTrialItem cellHeroTrialItem in m_cellHeroTrialItems)
		{
			cellHeroTrialItem.SetSelectIdx(m_curSelectIdx);
		}
	}

	public void RefreshHeroList()
	{
		foreach (CellHeroTrialItem cellHeroTrialItem in m_cellHeroTrialItems)
		{
			cellHeroTrialItem.RefreshCell();
		}
	}

	public Vector2 GetHeroListPos()
	{
		if (!(m_heroList == null))
		{
			return m_heroList.normalizedPosition;
		}
		return Vector2.zero;
	}

	public void SetHeroListPos(Vector2 pos)
	{
		if (!(m_heroList == null))
		{
			m_heroList.normalizedPosition = pos;
		}
	}

	private void _InitHeroList()
	{
		TDGameEventsHeroTrial data = TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetData(m_systemId);
		if (!(data == null))
		{
			m_heroList.totalCount = data.listId.Count;
			m_heroList.ReloadData(0, fillViewRect: true, refreshImmediately: true);
		}
	}

	private void _PlayHeroCellEnterAnim(bool isPlay)
	{
		foreach (CellHeroTrialItem cellHeroTrialItem in m_cellHeroTrialItems)
		{
			cellHeroTrialItem.PlayEnterAnim(isPlay);
		}
	}

	private void _RefreshRewardList()
	{
		TDGameEventsHeroTrial data = TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetData(m_systemId);
		if (!(data == null) && m_curSelectIdx >= 0 && m_curSelectIdx < data.reward.Count)
		{
			TDGameEventsReward data2 = TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetData(data.reward.get_Item(m_curSelectIdx));
			if (!(data2 == null))
			{
				m_rewardData = DataUtil.ParseRewardConfig(data2.rewardShow);
				m_rewardList.totalCount = m_rewardData.Count;
				m_rewardList.ReloadData(0, fillViewRect: true, refreshImmediately: true);
			}
		}
	}

	private void _RefreshHeroDetails(bool isClicked)
	{
		TDGameEventsHeroTrial data = TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetData(m_systemId);
		if (data == null || m_curSelectIdx < 0 || m_curSelectIdx >= data.listId.Count)
		{
			return;
		}
		TDGameEventsHeroTrialList data2 = TDBaseTable<TDGameEventsHeroTrialListTable, TDGameEventsHeroTrialList, int>.GetData(data.listId.get_Item(m_curSelectIdx));
		if (data2 == null)
		{
			return;
		}
		TDTrainTask data3 = TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetData(data2.trainTaskId);
		if (!(data3 == null))
		{
			m_cellDetails.Value.SetHeroId(data3.heroId);
			if (isClicked)
			{
				m_cellDetails.Value.PlayFadeIn();
			}
		}
	}

	private void _InitTimer()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		if (!(data == null) && AzurWorld.CommonTimeManager.TryGetEndTime(data.timelimit, out var endTime))
		{
			m_txtTime.Value = TimeUtility.LeftCountdownShow(endTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
			m_timer.AddTimer("LimitTimeTimer", (float f) =>
			{
				m_txtTime.Value = TimeUtility.LeftCountdownShow(endTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
			}, 1f);
		}
	}

	private void _RefreshRewardState()
	{
		TDGameEventsHeroTrial data = TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetData(m_systemId);
		if (!(data == null) && m_curSelectIdx >= 0 && m_curSelectIdx < data.reward.Count)
		{
			GameEventStore store = StoreManager.GetStore<GameEventStore>();
			ActivityRewardState gameEventRewardState = store.GetGameEventRewardState(m_actId, data.reward.get_Item(m_curSelectIdx));
			m_activeBtnReward.Value = gameEventRewardState == ActivityRewardState.ArsFinish;
			m_activeInProgress.Value = gameEventRewardState == ActivityRewardState.ArsNone;
			m_activeInCompleted.Value = gameEventRewardState == ActivityRewardState.ArsRewarded;
			GameEventRewardState gameEventRewardStateData = store.GetGameEventRewardStateData(m_actId, data.reward.get_Item(m_curSelectIdx));
			if (gameEventRewardStateData != null && gameEventRewardStateData.reward_state == ActivityRewardState.ArsFinish && gameEventRewardStateData.flag == 1)
			{
				PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
				pageCommonTipParams.txtTitle = TDWordsTable.GetValue("ui_hero_trial_finished_title");
				pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_hero_trial_finished_desc");
				pageCommonTipParams.hideCancel = true;
				pageCommonTipParams.pageClosedCallback = _OnClickReward;
				GameUtil.ShowCommonTip(pageCommonTipParams);
			}
		}
	}

	private void _OnHeroTrialListAdd(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		TDGameEventsHeroTrial data = TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetData(m_systemId);
		CellHeroTrialItem cellHeroTrialItem = m_cellHeroTrialItems.Spawn(cell.gameObject, id);
		if (id >= 0 && id < data.listId.Count && id < data.reward.Count)
		{
			cellHeroTrialItem.SetData(m_actId, m_systemId, id, m_onHeroClicked);
			cellHeroTrialItem.SetSelectIdx(m_curSelectIdx);
		}
	}

	private void _OnRewardListAdd(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellBasicItem cellBasicItem = m_cellBasicItems.Spawn(cell.gameObject, id);
		if (m_rewardData != null && id >= 0 && id < m_rewardData.Count)
		{
			TDGameEventsHeroTrial data = TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetData(m_systemId);
			ActivityRewardState gameEventRewardState = StoreManager.GetStore<GameEventStore>().GetGameEventRewardState(m_actId, data.reward.get_Item(m_curSelectIdx));
			cellBasicItem.SetDataContent(new CellBasicItemParams
			{
				index = id,
				itemType = m_rewardData.get_Item(id).itemType,
				itemId = m_rewardData.get_Item(id).itemId,
				itemNum = m_rewardData.get_Item(id).itemNum,
				noReddot = true,
				qualityLineActive = true,
				hasGet = (gameEventRewardState == ActivityRewardState.ArsRewarded)
			}, id);
		}
	}

	private void _OnClickDungeon()
	{
		TDTrainTask data = TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetData(TDBaseTable<TDGameEventsHeroTrialListTable, TDGameEventsHeroTrialList, int>.GetData(TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetData(m_systemId).listId.get_Item(m_curSelectIdx)).trainTaskId);
		StoreManager.GetStore<EntrustTaskNewStore>().DoStart((EntrustTaskNewStore.TrainTaskType)data.groupType, (uint)data.taskid, backToAct: true, m_curSelectIdx, m_actId);
	}

	private void _OnClickGacha()
	{
		TDGameEventsHeroTrial data = TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetData(m_systemId);
		PageGachaOptions pageGachaOptions = ClassManager.Get<PageGachaOptions>();
		pageGachaOptions.poolId = data.gachalist.get_Item(m_curSelectIdx);
		UIManager.Open<PageGacha>(pageGachaOptions);
	}

	private void _OnClickHelp()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		PageCommonIntroductionNewParams pageCommonIntroductionNewParams = ClassManager.Get<PageCommonIntroductionNewParams>();
		pageCommonIntroductionNewParams.groupId = data.help;
		UIManager.Open<PageCommonIntroductionNew>(pageCommonIntroductionNewParams);
	}

	private void _OnClickReward()
	{
		TDGameEventsHeroTrial data = TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetData(m_systemId);
		if (StoreManager.GetStore<GameEventStore>().GetGameEventRewardState(m_actId, data.reward.get_Item(m_curSelectIdx)) == ActivityRewardState.ArsFinish)
		{
			StoreManager.GetStore<GameEventStore>().ActivityRewardGet(new uint[1] { (uint)data.reward.get_Item(m_curSelectIdx) }, (uint)m_actId, (bool success) =>
			{
				m_onRewardGot?.Invoke();
				LuaShitManager.L_GameEventStore.DoAction("forceRefreshDot");
			});
		}
	}
}
