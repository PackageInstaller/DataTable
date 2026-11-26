using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageRoguePointsReward")]
public class PageRoguePointsReward : Page
{
	private const string SLIDER_PROGRESS = "slider_progress";

	private const string TXT_POINTS = "txt_points";

	private const string TXT_TIMES = "txt_times";

	private const string BTN_RECEIVE_REWARD = "btn_receiveReward";

	private const string BTN_BG = "btn_bg";

	private const string BTN_CLOSE = "btn_close";

	private LSliderBinderWrapFloat m_sliderProgress;

	private LTextMeshProUGUIBinderWrap<string> m_txtPoints;

	private LTextMeshProUGUIBinderWrap<string> m_txtTimes;

	private LButtonBinderWrap<UnityAction> m_btnReceiveReward;

	private LButtonBinderWrap<UnityAction> m_btnBg;

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private const string LIST_POINTS = "list_points";

	private const string LIST_REWARD = "list_reward";

	private LList m_listPoints;

	private LList m_listReward;

	private List<RoguePointsReward> m_roguePointsReward;

	private TableComponent<CellIconBag> m_pointsRewardsTable;

	private TableComponent<CellRoguePoints> m_pointsTable;

	private int m_maxPoints;

	private int m_nowPoints;

	private TimerComponent _timer;

	private bool m_isClick;

	private bool m_isReceive;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listPoints = bind.GetComponent<LList>("list_points");
		m_listReward = bind.GetComponent<LList>("list_reward");
		m_sliderProgress = new LSliderBinderWrapFloat("slider_progress", bind);
		m_txtPoints = new LTextMeshProUGUIBinderWrap<string>("txt_points", bind);
		m_txtTimes = new LTextMeshProUGUIBinderWrap<string>("txt_times", bind);
		m_btnReceiveReward = new LButtonBinderWrap<UnityAction>("btn_receiveReward", bind);
		m_btnBg = new LButtonBinderWrap<UnityAction>("btn_bg", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
	}

	public override void Created()
	{
		LList listPoints = m_listPoints;
		listPoints.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listPoints.onAddHandler, new Action<GameObject, int, bool>(OnAddPointsItem));
		LList listReward = m_listReward;
		listReward.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listReward.onAddHandler, new Action<GameObject, int, bool>(OnAddRewardsItem));
		m_pointsRewardsTable = AddComponent<TableComponent<CellIconBag>>();
		m_pointsTable = AddComponent<TableComponent<CellRoguePoints>>();
		_timer = AddComponent<TimerComponent>();
		m_btnReceiveReward.Add = OnClickReceiveAllReward;
		m_btnBg.Add = OnClickClose;
		m_btnClose.Add = OnClickClose;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		_timer.AddTimer("UpdateNowTimer", UpdateNowTimer, 0.5f);
		AzurWorld.rogueMgr.RegisterEvent(ERogueEvent.RogueRewardRefresh, RefreshReward);
		m_isClick = false;
		OnRefreshRewardData();
	}

	private void RefreshReward(ERogueEvent id, VarList arg)
	{
		m_isClick = false;
		OnRefreshRewardData();
	}

	public override void OnClose()
	{
		base.OnClose();
		LList listPoints = m_listPoints;
		listPoints.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listPoints.onAddHandler, new Action<GameObject, int, bool>(OnAddPointsItem));
		LList listReward = m_listReward;
		listReward.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listReward.onAddHandler, new Action<GameObject, int, bool>(OnAddRewardsItem));
		m_btnReceiveReward.Remove = OnClickReceiveAllReward;
		m_btnBg.Remove = OnClickClose;
		m_btnClose.Remove = OnClickClose;
		AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.RogueRewardRefresh, RefreshReward);
		_timer.ClearTimer();
	}

	public void OnRefreshRewardData()
	{
		if (m_roguePointsReward == null)
		{
			m_roguePointsReward = new List<RoguePointsReward>();
		}
		m_roguePointsReward.Clear();
		m_nowPoints = AzurWorld.rogueMgr.rogueGlobalData.rogueRewardData.GetByTypeScore(1);
		foreach (KeyValuePair<int, TDRogueHandbookReward> item in TDBaseTable<TDRogueHandbookRewardTable, TDRogueHandbookReward, int>.GetInstance())
		{
			TDRogueHandbookReward value = item.Value;
			if (value.type != 3)
			{
				continue;
			}
			RoguePointsReward roguePointsReward = ClassManager.Get<RoguePointsReward>();
			roguePointsReward.OnReset();
			roguePointsReward.m_Id = value.id;
			roguePointsReward.m_score = value.numrequire;
			if (AzurWorld.rogueMgr.rogueGlobalData.rogueRewardData.WhetherToClaimById(value.id))
			{
				roguePointsReward.claimOrNot = ERoguePointReward.Received;
			}
			else
			{
				roguePointsReward.claimOrNot = ((m_nowPoints >= value.numrequire) ? ERoguePointReward.Unclaimed : ERoguePointReward.Uncompleted);
				if (roguePointsReward.claimOrNot == ERoguePointReward.Unclaimed)
				{
					m_isReceive = true;
				}
			}
			if (value.numrequire > m_maxPoints)
			{
				m_maxPoints = value.numrequire;
			}
			m_roguePointsReward.Add(roguePointsReward);
		}
		m_roguePointsReward.Sort((RoguePointsReward a, RoguePointsReward b) =>
		{
			if (a == null && b == null)
			{
				return 0;
			}
			if (a == null)
			{
				return 1;
			}
			return (b == null) ? (-1) : a.m_score.CompareTo(b.m_score);
		});
		if (m_nowPoints >= m_maxPoints)
		{
			m_sliderProgress.Value = 1f;
		}
		else
		{
			float num = 1f / (float)(m_roguePointsReward.Count - 1);
			float num2 = m_roguePointsReward.get_Item(0).m_score;
			float num3 = 0f;
			int num4 = -1;
			foreach (RoguePointsReward item2 in m_roguePointsReward)
			{
				if (item2.m_score >= m_nowPoints)
				{
					float num5 = (float)item2.m_score - num2;
					num3 = ((float)m_nowPoints - num2) / num5;
					break;
				}
				num2 = item2.m_score;
				num4++;
			}
			m_sliderProgress.Value = ((float)num4 + num3) * num;
		}
		m_txtPoints.Value = $"<color=#FFA500>{((m_nowPoints > m_maxPoints) ? m_maxPoints : m_nowPoints)}</color> / {m_maxPoints}";
		RefreshByReward();
	}

	private void UpdateNowTimer(float time)
	{
		m_txtTimes.Value = TimeUtility.LeftCountdownShow(AzurWorld.rogueMgr.rogueGlobalData.rogueChallengeData.rotateEndTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
	}

	private void RefreshByReward()
	{
		m_listPoints.totalCount = m_roguePointsReward.Count;
		m_listReward.totalCount = m_roguePointsReward.Count;
		m_listPoints.ReloadData();
		m_listReward.ReloadData();
	}

	private void OnAddPointsItem(GameObject obj, int index, bool isAnim)
	{
		m_pointsTable.Spawn(obj, index).OnRefresh(m_roguePointsReward.get_Item(index));
	}

	private void OnAddRewardsItem(GameObject obj, int index, bool isAnim)
	{
		CellIconBag cellIconBag = m_pointsRewardsTable.Spawn(obj, index);
		List<RewardData> list = DataUtil.ParseRewardConfig(TDBaseTable<TDRogueHandbookRewardTable, TDRogueHandbookReward, int>.GetData(m_roguePointsReward.get_Item(index).m_Id).reward);
		if (m_roguePointsReward.get_Item(index).claimOrNot == ERoguePointReward.Unclaimed)
		{
			cellIconBag.SetGeneralContent(list.get_Item(0).itemType, list.get_Item(0).itemId, list.get_Item(0).itemNum, () =>
			{
				OnClickReceiveReward(m_roguePointsReward.get_Item(index).m_Id);
			});
		}
		else
		{
			cellIconBag.SetGeneralContent(list.get_Item(0).itemType, list.get_Item(0).itemId, list.get_Item(0).itemNum);
		}
		cellIconBag.SetReceiveActive(m_roguePointsReward.get_Item(index).claimOrNot == ERoguePointReward.Received);
	}

	private void OnClickReceiveReward(int id)
	{
		if (!m_isClick)
		{
			m_isClick = true;
			AzurWorld.rogueMgr.netReq.OnClaimSingleReward((uint)id);
		}
	}

	private void OnClickReceiveAllReward()
	{
		if (!m_isClick && m_isReceive)
		{
			m_isClick = true;
			AzurWorld.rogueMgr.netReq.OneClickToClaimRogueRewards(3u);
			m_isReceive = false;
		}
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}
}
