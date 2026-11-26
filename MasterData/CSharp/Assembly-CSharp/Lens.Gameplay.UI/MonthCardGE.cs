using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Gameplay.Manager.UIManager;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.PriorityQueue;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MonthCardGE
{
	private enum PurchaseStage
	{
		None,
		Rewards,
		Buff,
		DailyReward
	}

	private sealed class DailyRewardLifeCheck : ILifeCheckProvider
	{
		private readonly MonthCardGE m_owner;

		public DailyRewardLifeCheck(MonthCardGE owner)
		{
			m_owner = owner;
		}

		public bool CheckLife(PriorityItem item)
		{
			if (m_owner.m_isActive && m_owner.m_purchaseStage == PurchaseStage.None && m_owner.m_pendingPopupRequests == 0 && !m_owner.m_MonthCardStore.GetHasOpenedMonthCardPage() && m_owner.m_MonthCardStore.GetHasMonthCard() && m_owner.CanAutoOpen())
			{
				return true;
			}
			if (m_owner.m_requestedPage == "pageMonthCardDailyReward")
			{
				m_owner.m_requestedPage = null;
			}
			return false;
		}
	}

	[Serializable]
	private class PurchaseItem
	{
		public int itemType;

		public int itemId;

		public int itemNum;

		public ulong guid;
	}

	[Serializable]
	private class PurchaseRewards
	{
		public uint popupId;

		public List<PurchaseItem> items;
	}

	[Serializable]
	private class PurchaseCache
	{
		public PurchaseStage stage;

		public bool showBuff;

		public List<PurchaseRewards> rewards;

		public List<uint> completedPopupIds;
	}

	private const string PURCHASE_CACHE_KEY = "MonthCardPendingPurchaseV1";

	private const string END_TIME_CACHE_KEY = "MonthCardLastEndTimeV1";

	private readonly Queue<PurchaseRewards> m_purchaseRewards = new Queue<PurchaseRewards>();

	private readonly List<uint> m_completedPopupIds = new List<uint>();

	private PurchaseStage m_purchaseStage;

	private string m_requestedPage;

	private string m_existingMonthCardPage;

	private bool m_showPurchaseBuff;

	private bool m_hasMonthlyCardInfo;

	private bool m_hasCheckedRechargePopup;

	private int m_pendingPopupRequests;

	private int m_retryTimerId;

	private bool m_isActive;

	private bool m_isDayChangeRegistered;

	private bool m_hasLoadedPurchaseCache;

	private bool m_hasSavedPurchaseCache;

	private ulong m_lastMonthCardEndTime;

	private DailyRewardLifeCheck m_dailyRewardLifeCheck;

	private MonthCardStore m_MonthCardStore => StoreManager.GetStore<MonthCardStore>();

	public void Init()
	{
		m_isActive = true;
		LuaShitManager.GameStore.DoAction<string, Action>("listenCallFunc", "gameStore_enterGame", OnEnterGame);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
		UIManager.RegisterEvent(EUIStatus.Showed, OnPageShowed);
	}

	public void Destroy()
	{
		m_isActive = false;
		StopRetryTimer();
		LuaShitManager.GameStore.DoAction<string, Action>("unListenCallFunc", "gameStore_enterGame", OnEnterGame);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
		UIManager.UnregisterEvent(EUIStatus.Showed, OnPageShowed);
		if (m_isDayChangeRegistered)
		{
			AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshDayChange, OnDayChange);
			m_isDayChangeRegistered = false;
		}
		m_purchaseRewards.Clear();
		m_completedPopupIds.Clear();
		m_purchaseStage = PurchaseStage.None;
		m_requestedPage = null;
		m_existingMonthCardPage = null;
		m_showPurchaseBuff = false;
		m_hasMonthlyCardInfo = false;
		m_hasCheckedRechargePopup = false;
		m_pendingPopupRequests = 0;
		m_hasLoadedPurchaseCache = false;
		m_hasSavedPurchaseCache = false;
		m_lastMonthCardEndTime = 0uL;
	}

	public void OnRechargePopupRequested()
	{
		m_pendingPopupRequests++;
	}

	public void OnRechargePopupReceived(bool isComplete)
	{
		if (m_pendingPopupRequests > 0)
		{
			m_pendingPopupRequests--;
		}
		m_hasCheckedRechargePopup |= isComplete && m_pendingPopupRequests == 0;
		SaveMonthCardEndTime();
		StartTryAutoOpen();
	}

	public void QueuePurchaseRewards(uint popupId, Rewards rewards)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (rewards == null || rewards.rewards.Count == 0)
		{
			return;
		}
		LoadPurchaseCache();
		if (popupId != 0)
		{
			if (m_completedPopupIds.Contains(popupId))
			{
				return;
			}
			Enumerator<PurchaseRewards> enumerator = m_purchaseRewards.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.popupId == popupId)
					{
						return;
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		List<PurchaseItem> list = new List<PurchaseItem>(rewards.rewards.Count);
		for (int i = 0; i < rewards.rewards.Count; i++)
		{
			Protocal.Cs.CommonItem commonItem = rewards.rewards.get_Item(i);
			list.Add(new PurchaseItem
			{
				itemType = (int)commonItem.itemtype,
				itemId = (int)commonItem.itemid,
				itemNum = (int)commonItem.itemnum,
				guid = commonItem.guid
			});
		}
		m_purchaseRewards.Enqueue(new PurchaseRewards
		{
			popupId = popupId,
			items = list
		});
		m_showPurchaseBuff |= !m_hasCheckedRechargePopup && (double)m_lastMonthCardEndTime <= TimeUtility.NowServer;
		if (m_requestedPage == null)
		{
			m_purchaseStage = PurchaseStage.Rewards;
		}
		m_MonthCardStore.SetHasOpenPagesQueue(ret: true);
		SavePurchaseCache();
	}

	public void OnMonthlyCardInfoSync(bool isFirst)
	{
		LoadPurchaseCache();
		m_hasMonthlyCardInfo = true;
		if (isFirst)
		{
			m_showPurchaseBuff = true;
			if (m_purchaseStage == PurchaseStage.None)
			{
				m_purchaseStage = PurchaseStage.Rewards;
			}
			m_MonthCardStore.SetHasOpenPagesQueue(ret: true);
		}
		SavePurchaseCache();
		SaveMonthCardEndTime();
		StartTryAutoOpen();
	}

	public void OnBuyMonthCard()
	{
		StartTryAutoOpen();
	}

	private void OnEnterGame()
	{
		LoadPurchaseCache();
		SavePurchaseCache();
		if (!m_isDayChangeRegistered)
		{
			AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshDayChange, OnDayChange);
			m_isDayChangeRegistered = true;
		}
		StartTryAutoOpen();
	}

	private void OnDayChange(EPlayerEvent id, VarList args)
	{
		m_MonthCardStore.SetHasOpenedMonthCardPage(ret: false);
		StartTryAutoOpen();
	}

	private void StartTryAutoOpen()
	{
		if (m_isActive)
		{
			if (m_retryTimerId == 0)
			{
				m_retryTimerId = TimerMgr.instance.Repeat(OnRetryTimer, 2f);
			}
			TryAutoOpen();
		}
	}

	private void OnRetryTimer(float deltaTime)
	{
		TryAutoOpen();
	}

	private void StopRetryTimer()
	{
		if (m_retryTimerId != 0)
		{
			TimerMgr.instance.Stop(m_retryTimerId);
			m_retryTimerId = 0;
		}
	}

	private void TryAutoOpen()
	{
		if (!m_isActive || !m_hasMonthlyCardInfo || !m_hasCheckedRechargePopup || m_pendingPopupRequests > 0 || m_requestedPage != null)
		{
			return;
		}
		LoadPurchaseCache();
		if (!m_hasLoadedPurchaseCache)
		{
			return;
		}
		if (m_purchaseStage == PurchaseStage.None && (!m_MonthCardStore.GetHasMonthCard() || m_MonthCardStore.GetHasOpenedMonthCardPage()))
		{
			StopRetryTimer();
		}
		else if (m_purchaseStage == PurchaseStage.Buff && IsPageOpenedOrPending("pageMonthCardBuff"))
		{
			m_existingMonthCardPage = "pageMonthCardBuff";
		}
		else if (m_purchaseStage != PurchaseStage.Rewards && m_purchaseStage != PurchaseStage.Buff && IsPageOpenedOrPending("pageMonthCardDailyReward"))
		{
			m_existingMonthCardPage = "pageMonthCardDailyReward";
		}
		else
		{
			if (!CanAutoOpen())
			{
				return;
			}
			if (m_purchaseStage == PurchaseStage.Rewards)
			{
				if (m_purchaseRewards.Count != 0 && m_MonthCardStore.GetHasMonthCard() && !IsPageOpenedOrPending("pageReward"))
				{
					List<PurchaseItem> items = m_purchaseRewards.Peek().items;
					List<CellBasicItemParams> list = new List<CellBasicItemParams>(items.Count);
					for (int i = 0; i < items.Count; i++)
					{
						PurchaseItem purchaseItem = items.get_Item(i);
						list.Add(new CellBasicItemParams
						{
							itemType = purchaseItem.itemType,
							itemId = purchaseItem.itemId,
							itemNum = purchaseItem.itemNum,
							guid = purchaseItem.guid
						});
					}
					m_requestedPage = "pageReward";
					UIManager.Open("pageReward", new pageRewardUIOptions
					{
						itemList = list,
						useStaticBackground = !UIManager.IsPageShowed("PageShopUI"),
						closeCallBack = OnPurchaseRewardsClosed
					}, OnPageOpenResult);
				}
				return;
			}
			if (m_purchaseStage == PurchaseStage.Buff)
			{
				m_existingMonthCardPage = null;
				m_requestedPage = "pageMonthCardBuff";
				UIManager.Open("pageMonthCardBuff", null, OnPageOpenResult);
				return;
			}
			if (m_MonthCardStore.GetHasOpenedMonthCardPage() || !m_MonthCardStore.GetHasMonthCard())
			{
				FinishPurchase();
				if (m_purchaseStage == PurchaseStage.None)
				{
					StopRetryTimer();
				}
				return;
			}
			m_existingMonthCardPage = null;
			m_requestedPage = "pageMonthCardDailyReward";
			if (m_purchaseStage == PurchaseStage.None)
			{
				if (m_dailyRewardLifeCheck == null)
				{
					m_dailyRewardLifeCheck = new DailyRewardLifeCheck(this);
				}
				if (!UIManager.priorityQueueMiddleware.Push("pageMonthCardDailyReward", null, OnPageOpenResult, null, m_dailyRewardLifeCheck))
				{
					OnPageOpenResult(success: false);
				}
			}
			else
			{
				UIManager.Open("pageMonthCardDailyReward", null, OnPageOpenResult);
			}
		}
	}

	private static bool IsPageOpenedOrPending(string pageName)
	{
		if (UIManager.GetPage(pageName) == null)
		{
			return UIManager.CheckPageInPriorityPageData(pageName);
		}
		return true;
	}

	private bool CanAutoOpen()
	{
		if (!LuaShitManager.GameStore.DoFunc<bool>("isEntered") || NetManager.GameConnectStatus != EGameConnectStatus.InGame)
		{
			return false;
		}
		if (!WorldSceneManager.IsLoadingComplete(null) || GameFlow.inLoading)
		{
			return false;
		}
		Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		if (topPage == null || (topPage.name != UIPageName.pageMainCity && (m_purchaseStage == PurchaseStage.None || topPage.name != "PageShopUI")))
		{
			return false;
		}
		if (m_purchaseStage == PurchaseStage.None && topPage.status != EUIStatus.Showed)
		{
			return false;
		}
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			return false;
		}
		EWorldType proxyType = AzurWorld.proxyCenter.curProxy.proxyType;
		if (proxyType != EWorldType.World && proxyType != EWorldType.Home && proxyType != EWorldType.HomeDorm && proxyType != EWorldType.HomeStory)
		{
			return false;
		}
		if (AzurWorld.PlayableUnitMgr.IsAnyPlayableRunning() || LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning") || AzurWorld.UIRestoreMgr.HasRestoreUI() || AzurWorld.StoryMgr.IsPlaying)
		{
			return false;
		}
		return true;
	}

	private void OnPageOpenResult(bool success)
	{
		if (m_isActive && !success)
		{
			m_requestedPage = null;
		}
	}

	private void OnPurchaseRewardsClosed()
	{
		if (m_isActive && m_purchaseStage == PurchaseStage.Rewards && !(m_requestedPage != "pageReward"))
		{
			uint popupId = m_purchaseRewards.Dequeue().popupId;
			if (popupId != 0)
			{
				m_completedPopupIds.Add(popupId);
			}
			m_requestedPage = null;
			m_purchaseStage = ((m_purchaseRewards.Count > 0) ? PurchaseStage.Rewards : (m_showPurchaseBuff ? PurchaseStage.Buff : PurchaseStage.DailyReward));
			SavePurchaseCache();
		}
	}

	private void OnPageClosed(EUIStatus id, VarList args)
	{
		if (m_isActive)
		{
			string text = args.GetString(0);
			if (text == "pageMonthCardBuff" && (m_requestedPage == text || (m_purchaseStage == PurchaseStage.Buff && m_existingMonthCardPage == text)))
			{
				m_requestedPage = null;
				m_showPurchaseBuff = false;
				m_purchaseStage = ((m_purchaseRewards.Count > 0) ? PurchaseStage.Rewards : PurchaseStage.DailyReward);
				SavePurchaseCache();
			}
			else if (text == "pageMonthCardDailyReward" && (m_requestedPage == text || (m_purchaseStage == PurchaseStage.DailyReward && m_existingMonthCardPage == text)))
			{
				m_requestedPage = null;
				FinishPurchase();
			}
			if (m_existingMonthCardPage == text)
			{
				m_existingMonthCardPage = null;
			}
			if (m_purchaseStage != PurchaseStage.None || text == "pageMonthCardDailyReward")
			{
				TryAutoOpen();
			}
		}
	}

	private void OnPageShowed(EUIStatus id, VarList args)
	{
		if (m_isActive && !(args.GetString(0) != UIPageName.pageMainCity) && m_purchaseStage == PurchaseStage.None)
		{
			StopRetryTimer();
			m_retryTimerId = TimerMgr.instance.Repeat(OnRetryTimer, 2f);
		}
	}

	private void FinishPurchase()
	{
		m_purchaseStage = ((m_purchaseRewards.Count > 0) ? PurchaseStage.Rewards : PurchaseStage.None);
		m_MonthCardStore.SetHasOpenPagesQueue(m_purchaseStage != PurchaseStage.None);
		if (m_purchaseStage == PurchaseStage.None)
		{
			m_completedPopupIds.Clear();
			m_showPurchaseBuff = false;
			m_existingMonthCardPage = null;
		}
		SavePurchaseCache();
	}

	private void LoadPurchaseCache()
	{
		if (m_hasLoadedPurchaseCache || AzurWorld.playerMgr == null || AzurWorld.playerMgr.myPlayerId == 0)
		{
			return;
		}
		m_hasLoadedPurchaseCache = true;
		m_lastMonthCardEndTime = GameUtil.GetLocalUlongVal("MonthCardLastEndTimeV1", 0uL);
		string localStringVal = GameUtil.GetLocalStringVal("MonthCardPendingPurchaseV1");
		if (string.IsNullOrEmpty(localStringVal))
		{
			return;
		}
		PurchaseCache purchaseCache = JsonUtility.FromJson<PurchaseCache>(localStringVal);
		m_hasSavedPurchaseCache = true;
		m_purchaseStage = purchaseCache.stage;
		m_showPurchaseBuff |= purchaseCache.showBuff;
		foreach (PurchaseRewards reward in purchaseCache.rewards)
		{
			m_purchaseRewards.Enqueue(reward);
		}
		m_completedPopupIds.AddRange(purchaseCache.completedPopupIds);
		m_MonthCardStore.SetHasOpenPagesQueue(m_purchaseStage != PurchaseStage.None);
	}

	private void SavePurchaseCache()
	{
		if (!m_hasLoadedPurchaseCache)
		{
			return;
		}
		if (m_purchaseStage == PurchaseStage.None)
		{
			if (!m_hasSavedPurchaseCache)
			{
				return;
			}
			GameUtil.ClearLocalValue("MonthCardPendingPurchaseV1");
			m_hasSavedPurchaseCache = false;
		}
		else
		{
			PurchaseCache obj = new PurchaseCache
			{
				stage = m_purchaseStage,
				showBuff = m_showPurchaseBuff,
				rewards = new List<PurchaseRewards>((IEnumerable<PurchaseRewards>)m_purchaseRewards),
				completedPopupIds = m_completedPopupIds
			};
			GameUtil.SetLocalValue("MonthCardPendingPurchaseV1", JsonUtility.ToJson(obj));
			m_hasSavedPurchaseCache = true;
		}
		PlayerPrefsUtility.Flush();
	}

	private void SaveMonthCardEndTime()
	{
		LoadPurchaseCache();
		if (m_hasLoadedPurchaseCache && m_hasMonthlyCardInfo && m_hasCheckedRechargePopup)
		{
			ulong monthCardEndTime = m_MonthCardStore.GetMonthCardEndTime();
			if (monthCardEndTime != m_lastMonthCardEndTime)
			{
				m_lastMonthCardEndTime = monthCardEndTime;
				GameUtil.SetLocalValue("MonthCardLastEndTimeV1", monthCardEndTime);
				PlayerPrefsUtility.Flush();
			}
		}
	}
}
