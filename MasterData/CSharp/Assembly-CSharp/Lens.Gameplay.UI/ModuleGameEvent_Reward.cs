using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleGameEvent_Reward : UIModule
{
	protected const string TXT_REWARD_NUM = "txt_rewardNum";

	protected const string REDDOT_NEW = "reddotnew";

	protected const string ON_CLICK_OPEN_REWARD_PAGE = "onClick_openRewardPage";

	protected LTextMeshProUGUIBinderWrap<string> m_txtRewardNum;

	protected LButtonBinderWrap<UnityAction> m_onClickOpenRewardPage;

	private int m_actId;

	private RectTransform m_reddotNew;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtRewardNum = new LTextMeshProUGUIBinderWrap<string>("txt_rewardNum", bind);
		m_onClickOpenRewardPage = new LButtonBinderWrap<UnityAction>("onClick_openRewardPage", bind);
	}

	public override void Created()
	{
		m_reddotNew = bind.GetComponent<RectTransform>("reddotnew");
		m_onClickOpenRewardPage.Add = onClick_openRewardPage;
	}

	public override void OnOpen()
	{
		EventAdapter<EGameEventEvent>.GetInstance().RegisterEvent(EGameEventEvent.gameEventReward, refreshRedDotCallback);
	}

	public override void OnClose()
	{
		EventAdapter<EGameEventEvent>.GetInstance().UnregisterEvent(EGameEventEvent.gameEventReward, refreshRedDotCallback);
		m_onClickOpenRewardPage.Remove = onClick_openRewardPage;
	}

	public void InitRewardData(int activityId)
	{
		m_actId = activityId;
		var (num, num2) = CalculateRewardNum();
		if (num2 > 0)
		{
			refreshRewardNum($"{num}/{num2}");
		}
		bool isNew = hasNewData();
		refreshRedDot(isNew);
	}

	private void refreshRedDotCallback(EGameEventEvent eventId, VarList args)
	{
		bool isNew = hasNewData();
		refreshRedDot(isNew);
	}

	private (int rewarded, int total) CalculateRewardNum()
	{
		if (!StoreManager.GetStore<GameEventStore>().TryGetGameEventData(m_actId, out var gameEventData))
		{
			return (rewarded: 0, total: 0);
		}
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<int, TDGameEventsReward> item in TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance())
		{
			if (item.Value.groupId == m_actId)
			{
				num2++;
				GameEventRewardState gameEventRewardState = gameEventData.GetGameEventRewardState(item.Value.id);
				if (gameEventRewardState != null && gameEventRewardState.reward_state == ActivityRewardState.ArsRewarded)
				{
					num++;
				}
			}
		}
		return (rewarded: num, total: num2);
	}

	private void refreshRedDot(bool isNew)
	{
		string k = $"GameAct_Events_Reward_Group_{m_actId}";
		if (isNew)
		{
			AzurWorld.RedDotMgr.MarkNew(k);
		}
		else
		{
			AzurWorld.RedDotMgr.ClearNew(k);
		}
		if (m_reddotNew != null)
		{
			m_reddotNew.gameObject.SetActive(isNew);
		}
	}

	private bool hasNewData()
	{
		if (!StoreManager.GetStore<GameEventStore>().TryGetGameEventData(m_actId, out var gameEventData))
		{
			return false;
		}
		return gameEventData.HasNewRedPoint();
	}

	private void refreshRewardNum(string rewardNum)
	{
		m_txtRewardNum.Value = rewardNum;
	}

	private void onClick_openRewardPage()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		if (!(data == null))
		{
			if (data.type == 100)
			{
				UIManager.Open<PageGameActRedungeonTask>();
			}
			else
			{
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.table.Set("id", m_actId);
				UIManager.Open("pageGameActivityReward", luaOptions);
			}
			GameAudioManager.PlaySound("Play_SFX_System_UI_EnTrust_Championship_Reward_Open");
		}
	}
}
