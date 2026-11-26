using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.SocialWheel;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public class MultipleCampaignRewardComponent : IDungeonComponent, IClass
{
	private enum SettleState
	{
		None,
		CountingDown,
		PendingSettlement,
		Settled
	}

	private static readonly HashSet<ulong> s_ClaimBubblePlayed = new HashSet<ulong>();

	private static bool s_OpenAnimationPlayed;

	private static ulong s_RoundStartTimeMs;

	private static ulong s_SettleEndTimeMs;

	private static SettleState s_SettleState;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Stop();
	}

	public EDungeonComponentType GetComponentType()
	{
		return EDungeonComponentType.MultipleCampaignReward;
	}

	public void Init(IDungeonComponentData data)
	{
	}

	public void Execute(IDungeonComponentData data)
	{
	}

	public void Refresh(IDungeonComponentData data)
	{
	}

	public void Update(float deltaTime)
	{
	}

	public void Stop()
	{
		ReleaseSettleCountdown();
		ResetPerformState();
	}

	public static bool ShouldDeferSettleUntilTimer()
	{
		if (IsTeamMode())
		{
			return !AzurWorld.MultipleDungeonMgr.CheckIsMaterialDungeon();
		}
		return false;
	}

	public static void CacheChestReward(SCStaminaReward reward)
	{
		if (reward != null && ShouldDeferSettleUntilTimer())
		{
			DungeonRewardStore store = StoreManager.GetStore<DungeonRewardStore>();
			if (reward.reward != null)
			{
				store.HandleReceiveReward(reward.reward, isExtra: false);
			}
			if (reward.extraReward != null)
			{
				store.HandleReceiveReward(reward.extraReward, isExtra: true);
			}
		}
	}

	private static void TryDispatchDeferredSettle()
	{
		if (ShouldDeferSettleUntilTimer() && s_SettleState == SettleState.PendingSettlement)
		{
			MultiplePlayingData playingData = GetPlayingData();
			if (playingData != null && playingData.GetServerStage == MultiCampaignStatus.McstWin && GetSettlementComponent() != null)
			{
				s_SettleState = SettleState.Settled;
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnDungeonEntrustChestAcquire, VarList.Get());
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnDungeonEntrustChestSettle);
				AudioManager.Play("Play_SFX_System_HUD_General_Item_Obtain");
			}
		}
	}

	public static void CancelSettleCountdown()
	{
		s_RoundStartTimeMs = 0uL;
		s_SettleEndTimeMs = 0uL;
		s_SettleState = SettleState.None;
		ReleaseSettleCountdown();
	}

	private static void ReleaseSettleCountdown()
	{
		(AzurWorld.PlayTimerManager?.GetTimer(EPlayTimerType.MultipleDungeonSettle) as MultipleDungeonSettlePlayTimer)?.Cancel();
		AzurWorld.PlayTimerManager?.FreeTimer(EPlayTimerType.MultipleDungeonSettle);
		UIManager.Close("PageMultiSettlement");
	}

	public static void RefreshRewardStage()
	{
		if (!IsTeamMode() || s_SettleState == SettleState.None || s_SettleEndTimeMs == 0L)
		{
			return;
		}
		long num = AzurWorld.PausableClockMgr?.dungeonNowMS ?? 0;
		if (s_SettleState == SettleState.CountingDown && num > 0 && (ulong)num >= s_SettleEndTimeMs)
		{
			s_SettleState = SettleState.PendingSettlement;
		}
		if (s_SettleState == SettleState.PendingSettlement)
		{
			(AzurWorld.PlayTimerManager?.GetTimer(EPlayTimerType.MultipleDungeonSettle) as MultipleDungeonSettlePlayTimer)?.Cancel();
			TryDispatchDeferredSettle();
			return;
		}
		if (s_SettleState == SettleState.Settled)
		{
			TryRestoreSettlementView();
			return;
		}
		MultipleDungeonSettlePlayTimer multipleDungeonSettlePlayTimer = MultipleDungeonSettlePlayTimer.CreateOrGet(AzurWorld.PlayTimerManager);
		if (multipleDungeonSettlePlayTimer == null)
		{
			return;
		}
		bool flag = ShouldDeferSettleUntilTimer();
		if (!multipleDungeonSettlePlayTimer.isStarted)
		{
			multipleDungeonSettlePlayTimer.StartByEndTime(s_SettleEndTimeMs, flag);
		}
		else if (multipleDungeonSettlePlayTimer.endTimeMS != (long)s_SettleEndTimeMs)
		{
			multipleDungeonSettlePlayTimer.SyncEndTime(s_SettleEndTimeMs);
		}
		if (s_SettleState == SettleState.CountingDown && flag)
		{
			int staminaChestID = AzurWorld.MultipleDungeonMgr.GetStaminaChestID();
			if (staminaChestID <= 0 || !StaminaChestSpawnController.IsSpawning((uint)staminaChestID))
			{
				multipleDungeonSettlePlayTimer.TryRevealUI();
			}
		}
	}

	public static void OnSettleCountdownExpired(ulong deadlineMs)
	{
		if (s_SettleEndTimeMs != 0L && s_SettleState == SettleState.CountingDown && s_SettleEndTimeMs == deadlineMs)
		{
			s_SettleState = SettleState.PendingSettlement;
			RefreshRewardStage();
		}
	}

	public static void SyncServerInfo(MultiCampaignInfo info)
	{
		if (info != null)
		{
			SyncSettleState(info.status, info.startTime, GetReconnectEndTime(info), replaceEndTime: false);
			SyncChestVisualFromRewardCount();
			RefreshRewardStage();
		}
	}

	private static ulong GetReconnectEndTime(MultiCampaignInfo info)
	{
		if (info.status != MultiCampaignStatus.McstWin || AzurWorld.MultipleDungeonMgr.CheckIsMaterialDungeon())
		{
			return 0uL;
		}
		if (!info.ShouldSerializeEndTime() || info.endTime == 0L)
		{
			return 0uL;
		}
		if (info.dungeonPlayerNum != 0 && info.rewardClaimedNum >= info.dungeonPlayerNum)
		{
			return 0uL;
		}
		int num = TDGameTable.QueryInt(ConstType.CRISISCRUSADE_RESULT_COUNTDOWN, 600);
		if (num <= 0)
		{
			return 0uL;
		}
		return info.endTime + (ulong)((long)num * 1000L);
	}

	private static void SyncSettleState(MultiCampaignStatus status, ulong roundStartTimeMs, ulong deadlineMs, bool replaceEndTime)
	{
		if (status != MultiCampaignStatus.McstWin)
		{
			CancelSettleCountdown();
			s_RoundStartTimeMs = roundStartTimeMs;
			ResetPerformState();
			return;
		}
		if (roundStartTimeMs != 0)
		{
			if (s_RoundStartTimeMs != 0 && s_RoundStartTimeMs != roundStartTimeMs)
			{
				CancelSettleCountdown();
				ResetPerformState();
			}
			s_RoundStartTimeMs = roundStartTimeMs;
		}
		if (s_SettleState == SettleState.None)
		{
			s_SettleState = SettleState.CountingDown;
		}
		if (s_SettleState != SettleState.Settled && deadlineMs != 0L && (replaceEndTime || s_SettleEndTimeMs == 0))
		{
			s_SettleEndTimeMs = deadlineMs;
			s_SettleState = SettleState.CountingDown;
		}
	}

	private static MultipleSettlementComponent GetSettlementComponent()
	{
		return AzurWorld.MultipleDungeonMgr.GetDungeonPlayingManager()?.GetMultipleDungeonPlaying()?.GetDungeonComponent(EDungeonComponentType.MultipleSettlementComponent) as MultipleSettlementComponent;
	}

	private static void TryRestoreSettlementView()
	{
		if (ShouldDeferSettleUntilTimer())
		{
			MultiplePlayingData playingData = GetPlayingData();
			if (playingData != null && playingData.GetServerStage == MultiCampaignStatus.McstWin)
			{
				GetSettlementComponent()?.ShowSettlement();
			}
		}
	}

	public static void TrySyncChestVisualAfterSpawn(uint boxId)
	{
		if (IsMultiCampaignChestBox(boxId) && ShouldSyncChestVisual())
		{
			SyncChestVisualFromRewardCount();
		}
	}

	public static void SyncChestVisualFromRewardCount()
	{
		if (!ShouldSyncChestVisual())
		{
			return;
		}
		MultiplePlayingData playingData = GetPlayingData();
		if (playingData != null)
		{
			if (!playingData.IsChestOpened)
			{
				MultipleCampaignChestVisual.ApplyClosedStatic();
			}
			else if (!s_OpenAnimationPlayed && MultipleCampaignChestVisual.ApplyOpenStatic())
			{
				s_OpenAnimationPlayed = true;
			}
		}
	}

	public static bool TryPlayClaimBubble(ulong playerId)
	{
		if (!IsTeamMode() || playerId == 0L || !AzurWorld.MultipleDungeonMgr.CheckIsCrisisCrusade())
		{
			return false;
		}
		if (!s_ClaimBubblePlayed.Add(playerId))
		{
			return false;
		}
		return SocialWheelPerformFacade.PlayLocal(TDGameTable.QueryInt(ConstType.CRISISCRUSADE_TEAMMATE_SOCIAL_BOX_PIC), playerId);
	}

	public static bool TryPlayFirstOpenAnimation()
	{
		if (s_OpenAnimationPlayed)
		{
			return false;
		}
		if (!MultipleCampaignChestVisual.ApplyOpenAnimation())
		{
			return false;
		}
		s_OpenAnimationPlayed = true;
		return true;
	}

	public static void OnSocket_9606(int errorCode, object msgData)
	{
		if (errorCode != 0 || !(msgData is SCMultiCampaignRewardClaimedNtf sCMultiCampaignRewardClaimedNtf))
		{
			return;
		}
		ProxyManager proxyCenter = AzurWorld.proxyCenter;
		if (proxyCenter != null && proxyCenter.curProxy?.proxyType == EWorldType.MultiDungeon)
		{
			TryPlayClaimBubble(sCMultiCampaignRewardClaimedNtf.playerId);
			if (ShouldSyncChestVisual())
			{
				TryPlayFirstOpenAnimation();
			}
		}
	}

	public static void OnSocket_9607(int errorCode, object msgData)
	{
		if (errorCode == 0 && msgData is MultiCampaignStatusInfo multiCampaignStatusInfo)
		{
			ulong num = (multiCampaignStatusInfo.ShouldSerializeEndTime() ? multiCampaignStatusInfo.endTime : 0);
			if (multiCampaignStatusInfo.status != MultiCampaignStatus.McstWin || num != 0L)
			{
				SyncSettleState(multiCampaignStatusInfo.status, 0uL, num, replaceEndTime: true);
				RefreshRewardStage();
			}
		}
	}

	public static void OnSocket_9609(int errorCode, object msgData)
	{
		if (errorCode != 0 || !(msgData is MultiCampaignFinishInfo multiCampaignFinishInfo))
		{
			return;
		}
		ProxyManager proxyCenter = AzurWorld.proxyCenter;
		if (proxyCenter == null || proxyCenter.curProxy?.proxyType != EWorldType.MultiDungeon || !multiCampaignFinishInfo.ShouldSerializeRewardClaimedNum())
		{
			return;
		}
		MultiplePlayingData playingData = GetPlayingData();
		if (playingData == null)
		{
			return;
		}
		uint rewardClaimedNum = playingData.RewardClaimedNum;
		playingData.SetRewardClaimedNum(multiCampaignFinishInfo.rewardClaimedNum);
		if (ShouldSyncChestVisual())
		{
			if (!playingData.IsChestOpened)
			{
				MultipleCampaignChestVisual.ApplyClosedStatic();
			}
			else if (!s_OpenAnimationPlayed && rewardClaimedNum != 0 && MultipleCampaignChestVisual.ApplyOpenStatic())
			{
				s_OpenAnimationPlayed = true;
			}
		}
	}

	private static void ResetPerformState()
	{
		s_ClaimBubblePlayed.Clear();
		s_OpenAnimationPlayed = false;
	}

	private static MultiplePlayingData GetPlayingData()
	{
		return AzurWorld.MultipleDungeonMgr.GetDungeonPlayingManager()?.GetPlayingMangerData()?.GetCurrentPlayingData as MultiplePlayingData;
	}

	private static bool IsMultiCampaignChestBox(uint boxId)
	{
		ProxyManager proxyCenter = AzurWorld.proxyCenter;
		if (proxyCenter == null || proxyCenter.curProxy?.proxyType != EWorldType.MultiDungeon)
		{
			return false;
		}
		StaminaChestData staminaChestData = AzurWorld.StaminaChestMgr.GetStaminaChestData(boxId);
		if (staminaChestData != null)
		{
			return staminaChestData.filterType == StaminaBoxSystemType.SbstMultiCampaign;
		}
		return false;
	}

	private static bool IsTeamMode()
	{
		ProxyManager proxyCenter = AzurWorld.proxyCenter;
		if (proxyCenter == null)
		{
			return false;
		}
		return proxyCenter.curProxy?.proxyType == EWorldType.MultiDungeon;
	}

	private static bool ShouldSyncChestVisual()
	{
		ProxyManager proxyCenter = AzurWorld.proxyCenter;
		if (proxyCenter != null && proxyCenter.curProxy?.proxyType == EWorldType.MultiDungeon)
		{
			return AzurWorld.MultipleDungeonMgr.CheckIsCrisisCrusade();
		}
		return false;
	}
}
