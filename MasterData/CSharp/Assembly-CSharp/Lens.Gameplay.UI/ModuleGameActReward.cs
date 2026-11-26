using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleGameActReward : UIModule
{
	protected const string TXT_REWARD_NUM = "txt_rewardNum";

	protected const string ON_CLICK_OPEN_REWARD_PAGE = "onClick_openRewardPage";

	protected LTextMeshProUGUIBinderWrap<string> m_txtRewardNum;

	protected LButtonBinderWrap<UnityAction> m_onClickOpenRewardPage;

	protected const string REDDOTNEW = "reddotnew";

	protected RectTransform m_reddotnew;

	private int mActId;

	private GameEventData mGameEventData;

	private List<GameEventRewardState> mRewardStateList = new List<GameEventRewardState>();

	private string mRedDotKey = "";

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddotnew = bind.GetComponent<RectTransform>("reddotnew");
		m_txtRewardNum = new LTextMeshProUGUIBinderWrap<string>("txt_rewardNum", bind);
		m_onClickOpenRewardPage = new LButtonBinderWrap<UnityAction>("onClick_openRewardPage", bind);
	}

	public override void Created()
	{
		RegistEvent();
	}

	public override void OnClose()
	{
		UnregistEvent();
		base.OnClose();
	}

	private void RegistEvent()
	{
		m_onClickOpenRewardPage.Add = OnClickOpenRewardPage;
		EventAdapter<EGameEventEvent>.GetInstance().RegisterEvent(EGameEventEvent.gameEventReward, RefreshRedDotCallback);
	}

	private void UnregistEvent()
	{
		m_onClickOpenRewardPage.Remove = OnClickOpenRewardPage;
		EventAdapter<EGameEventEvent>.GetInstance().UnregisterEvent(EGameEventEvent.gameEventReward, RefreshRedDotCallback);
	}

	public void InitRewardData(int activityId)
	{
		mActId = activityId;
		if (StoreManager.GetStore<GameEventStore>().TryGetGameEventData(mActId, out mGameEventData))
		{
			mRewardStateList = mGameEventData.GetAllRewardStates();
			int num = CalculateRewardedNum(mRewardStateList);
			int count = mRewardStateList.Count;
			string numStr = num + "/" + count;
			RefreshRewardedNum(numStr);
			RegistRedDot();
			bool isNew = CheckHasNewData(mActId);
			RefreshRedDot(isNew);
		}
	}

	private int CalculateRewardedNum(List<GameEventRewardState> rewardStateList)
	{
		int num = 0;
		foreach (GameEventRewardState rewardState in rewardStateList)
		{
			if (rewardState.reward_state == ActivityRewardState.ArsRewarded)
			{
				num++;
			}
		}
		return num;
	}

	public void RefreshRewardedNum(string numStr)
	{
		m_txtRewardNum.Value = numStr;
	}

	private void RegistRedDot()
	{
		mRedDotKey = $"GameAct_Events_Reward_Group_{mActId}";
		AzurWorld.RedDotMgr.RegistRedDot(mRedDotKey, m_reddotnew.gameObject);
	}

	public void RefreshRedDot(bool isNew)
	{
		if (isNew)
		{
			AzurWorld.RedDotMgr.MarkNew(mRedDotKey);
		}
		else
		{
			AzurWorld.RedDotMgr.ClearNew(mRedDotKey);
		}
		if (CommonUtil.IsValid(m_reddotnew.gameObject))
		{
			m_reddotnew.gameObject.SetActive(isNew);
		}
	}

	private bool CheckHasNewData(int activityId)
	{
		GameEventData gameEventData = null;
		StoreManager.GetStore<GameEventStore>().TryGetGameEventData(activityId, out gameEventData);
		if (gameEventData == null)
		{
			return false;
		}
		if (gameEventData.Type == ActivityType.AtRepeatEvent)
		{
			return StoreManager.GetStore<GameActReDungeonStore>().IsHaveTaskReward(null);
		}
		return gameEventData.HasGetAnyReward();
	}

	private void RefreshRedDotCallback(EGameEventEvent id, VarList args)
	{
		bool isNew = CheckHasNewData(mActId);
		RefreshRedDot(isNew);
	}

	private void OnClickOpenRewardPage()
	{
		if (TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(mActId).type == 100)
		{
			UIManager.Open("PageGameActRedungeonTask");
		}
		else
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("id", mActId);
			UIManager.Open("pageGameActivityReward", ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
		}
		GameAudioManager.PlaySound("Play_SFX_System_UI_EnTrust_Championship_Reward_Open");
	}
}
