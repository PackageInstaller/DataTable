using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.DropItems;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class PlayableStore : BaseStore
{
	private Dictionary<uint, PlayableInfo> m_PlayableInfos = new Dictionary<uint, PlayableInfo>();

	private Dictionary<uint, PlayableFinishInfo> m_FinishPlays = new Dictionary<uint, PlayableFinishInfo>();

	private PlayableArchiveStore m_ArchiveStore = new PlayableArchiveStore();

	private Dictionary<uint, ulong> m_PlayReachedStepDic = new Dictionary<uint, ulong>();

	private Dictionary<uint, Action<PlayableUnit, WorldConst.EPlayableState>> m_PendingFinishStateSyncCbs = new Dictionary<uint, Action<PlayableUnit, WorldConst.EPlayableState>>();

	private HashSet<int> m_OpenCheckpointIds = new HashSet<int>();

	public IReadOnlyDictionary<uint, PlayableInfo> playableInfos => m_PlayableInfos;

	public IReadOnlyDictionary<uint, PlayableFinishInfo> finishPlays => m_FinishPlays;

	public PlayableArchiveStore archiveStore => m_ArchiveStore;

	public IReadOnlyDictionary<uint, ulong> playReachedStepDic => m_PlayReachedStepDic;

	public IReadOnlyCollection<int> OpenCheckpointIds => m_OpenCheckpointIds;

	public event Action<HashSet<int>> OnCheckpointListChanged;

	public override void Initialize()
	{
		InitCheckpointListeners();
	}

	public override void Clear()
	{
		ClearPlayableInfos();
		foreach (KeyValuePair<uint, PlayableFinishInfo> finishPlay in m_FinishPlays)
		{
			ClassManager.Free(finishPlay.Value);
		}
		m_FinishPlays.Clear();
		m_PlayReachedStepDic.Clear();
		m_ArchiveStore.Clear();
		DisposeCheckpointListeners();
		m_PendingFinishStateSyncCbs.Clear();
	}

	private void ClearPlayableInfos()
	{
		foreach (KeyValuePair<uint, PlayableInfo> playableInfo in m_PlayableInfos)
		{
			ClassManager.Free(playableInfo.Value);
		}
		m_PlayableInfos.Clear();
	}

	public bool CheckAnyPlayRunning()
	{
		foreach (KeyValuePair<uint, PlayableInfo> playableInfo in m_PlayableInfos)
		{
			if (playableInfo.Value.Status == PlayableStatusType.PstStart)
			{
				return true;
			}
		}
		return false;
	}

	public PlayableInfo GetPlayableInfo(uint playId)
	{
		if (m_PlayableInfos.TryGetValue(playId, out var value))
		{
			return value;
		}
		return null;
	}

	public bool CheckIsRunning(uint playId)
	{
		if (m_PlayableInfos.TryGetValue(playId, out var value) && value.Status == PlayableStatusType.PstStart)
		{
			return true;
		}
		return false;
	}

	public bool CheckIsFinish(uint playId)
	{
		return m_FinishPlays.ContainsKey(playId);
	}

	public uint GetFinishScore(uint playId)
	{
		if (m_FinishPlays.TryGetValue(playId, out var value))
		{
			return value.score;
		}
		return 0u;
	}

	public PlayableFinishInfo GetFinishInfo(uint playId)
	{
		m_FinishPlays.TryGetValue(playId, out var value);
		return value;
	}

	public void GetClaimedRewardIndices(uint playId, List<int> result)
	{
		if (m_FinishPlays.TryGetValue(playId, out var value))
		{
			value.GetClaimedRewardIndices(result);
		}
		else
		{
			result?.Clear();
		}
	}

	public bool CheckRewardClaimed(uint playId, int rewardIndex)
	{
		if (m_FinishPlays.TryGetValue(playId, out var value))
		{
			return value.IsRewardClaimed(rewardIndex);
		}
		return false;
	}

	public bool CheckAllRewardClaimed(uint playId)
	{
		if (m_FinishPlays.TryGetValue(playId, out var value))
		{
			return value.IsAllRewardClaimed();
		}
		return false;
	}

	public bool CheckCanClaimAllReward(int playableId)
	{
		TDPlayable data = TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData(playableId);
		if (data == null)
		{
			return false;
		}
		PlayableFinishInfo finishInfo = GetFinishInfo((uint)playableId);
		if (finishInfo == null)
		{
			return false;
		}
		uint score = finishInfo.score;
		int num = Math.Min(data.statusReward.Count, data.playScore.Count);
		for (int i = 0; i < num; i++)
		{
			if (data.playScore.get_Item(i) > score)
			{
				return false;
			}
		}
		return true;
	}

	public uint GetPlayableStep(uint playId)
	{
		return GetPlayableInfo(playId)?.finishStep ?? 0;
	}

	public bool CheckIsCompleted(uint playId)
	{
		if (m_FinishPlays.ContainsKey(playId))
		{
			return true;
		}
		if (m_PlayableInfos.TryGetValue(playId, out var value))
		{
			if (value.Status != PlayableStatusType.PstComplete)
			{
				return value.Status == PlayableStatusType.PstFinish;
			}
			return true;
		}
		return false;
	}

	public bool CheckStepRewardClaimed(uint playId, ref List<int> rewardSteps)
	{
		rewardSteps?.Clear();
		TDPlayable data = TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData((int)playId);
		if (data == null)
		{
			return false;
		}
		IReadOnlyDictionary<int, int> playableStepRewards = data.GetPlayableStepRewards();
		if (playableStepRewards == null || playableStepRewards.Count == 0)
		{
			return false;
		}
		if (!m_PlayReachedStepDic.TryGetValue(playId, out var value) || value <= 1)
		{
			return false;
		}
		bool result = false;
		for (int i = 1; i < data.stepMax; i++)
		{
			if ((value & (ulong)(1L << i)) != 0L)
			{
				result = true;
				if (rewardSteps != null)
				{
					rewardSteps.Add(i);
				}
			}
		}
		return result;
	}

	public void OnMsgPlayableSync(PlayableSync msg)
	{
		if (msg == null)
		{
			return;
		}
		ClearPlayableInfos();
		if (msg.allSync)
		{
			foreach (KeyValuePair<uint, PlayableFinishInfo> finishPlay in m_FinishPlays)
			{
				ClassManager.Free(finishPlay.Value);
			}
			m_FinishPlays.Clear();
			m_PlayReachedStepDic.Clear();
		}
		for (int i = 0; i < msg.plays.Count; i++)
		{
			PlayableData playableData = msg.plays.get_Item(i);
			if (playableData != null)
			{
				PlayableInfo playableInfo = GetPlayableInfo(playableData.playId);
				if (playableInfo == null)
				{
					playableInfo = ClassManager.Get<PlayableInfo>();
					m_PlayableInfos.Add(playableData.playId, playableInfo);
				}
				playableInfo.Populate(playableData);
			}
		}
		if (msg.finishs != null && msg.finishs.Count > 0)
		{
			foreach (PlayableFinish finish in msg.finishs)
			{
				uint playId = finish.playId;
				bool flag = CheckAllRewardClaimed(playId);
				if (!m_FinishPlays.TryGetValue(playId, out var value))
				{
					value = ClassManager.Get<PlayableFinishInfo>();
					m_FinishPlays.set_Item(playId, value);
				}
				value.Populate(finish);
				if (!msg.allSync && !flag && CheckAllRewardClaimed(playId))
				{
					EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshPlayableRewardNode, VarList.Get() < (int)playId);
				}
			}
		}
		if (msg.stepFlags != null && msg.stepFlags.Count > 0)
		{
			foreach (PlayableStepRewardFlag stepFlag in msg.stepFlags)
			{
				uint playId2 = stepFlag.playId;
				ulong flag2 = stepFlag.flag;
				m_PlayReachedStepDic.set_Item(playId2, flag2);
			}
		}
		if (msg.delFinishPlays == null || msg.delFinishPlays.Length == 0)
		{
			return;
		}
		uint[] delFinishPlays = msg.delFinishPlays;
		foreach (uint key in delFinishPlays)
		{
			if (m_FinishPlays.TryGetValue(key, out var value2))
			{
				ClassManager.Free(value2);
				m_FinishPlays.Remove(key);
			}
		}
	}

	public void OnMsgPlayableStep(SCPlayableStep msg)
	{
		if (msg != null && msg.play != null && m_PlayableInfos.TryGetValue(msg.play.playId, out var value))
		{
			value.Populate(msg.play);
		}
	}

	public void SyncPlayableStep(CSPlayableStep step, OnNetMsgCallback callBack = null)
	{
		if (!CheckIsFinish(step.playId) || PlayableUnitHelper.CheckPlayableCanReset((int)step.playId))
		{
			PlayableInfo playableInfo = GetPlayableInfo(step.playId);
			if (playableInfo != null && playableInfo.Status == PlayableStatusType.PstStart)
			{
				AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoPlayableStep, step, callBack, isMask: false);
			}
		}
	}

	public void SyncPlayableState(PlayableUnit unit, WorldConst.EPlayableState state, Action<PlayableUnit, WorldConst.EPlayableState> callBack)
	{
		if (unit == null)
		{
			MJLog.LogError("玩法请求改变状态[{0}]，玩法为空", state, ELogModule.Playable);
			return;
		}
		int id = unit.id;
		switch (state)
		{
		case WorldConst.EPlayableState.Stop:
		{
			archiveStore.persistenceService.FlushAllPendInfoPersistence();
			CSPlayableCancel cSPlayableCancel = ProtoFactory.Get<CSPlayableCancel>();
			cSPlayableCancel.playId = (uint)id;
			AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoPlayableCancel, cSPlayableCancel, (int c, object o) =>
			{
				callBack?.Invoke(unit, state);
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPlayableStateChanged, VarList.Get() < id < (int)state);
			}, isMask: false);
			break;
		}
		case WorldConst.EPlayableState.Running:
		{
			CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
			cSUint.u32 = (uint)id;
			AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoPlayableStart, cSUint, (int c, object o) =>
			{
				callBack?.Invoke(unit, state);
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPlayableStateChanged, VarList.Get() < id < (int)state);
			});
			break;
		}
		case WorldConst.EPlayableState.Finish:
		{
			PlayableInfo playableInfo = GetPlayableInfo((uint)id);
			if (playableInfo == null || playableInfo.Status < PlayableStatusType.PstStart)
			{
				break;
			}
			archiveStore.persistenceService.FlushAllPendInfoPersistence();
			CSPlayableFinish cSPlayableFinish = ProtoFactory.Get<CSPlayableFinish>();
			cSPlayableFinish.playId = (uint)id;
			cSPlayableFinish.score = unit.FinishResultData;
			cSPlayableFinish.pos = unit.FinishRewardPosition.ToServerPos();
			if (unit.finishExtraContext != null)
			{
				cSPlayableFinish.extContext = ProtoFactory.Get<ExtWorldContext>();
				cSPlayableFinish.extContext.extType = (uint)unit.finishExtraContext.contextType;
				cSPlayableFinish.extContext.extUint321 = (uint)unit.finishExtraContext.extraInt;
				cSPlayableFinish.extContext.extUint641 = unit.finishExtraContext.extraLong;
			}
			if (m_PendingFinishStateSyncCbs.TryGetValue((uint)id, out var value) && value != null)
			{
				callBack = (Action<PlayableUnit, WorldConst.EPlayableState>)Delegate.Combine(callBack, value);
			}
			m_PendingFinishStateSyncCbs.set_Item((uint)id, callBack);
			AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoPlayableFinish, cSPlayableFinish, (int c, object arg2) =>
			{
				if (m_PendingFinishStateSyncCbs.Remove((uint)id, out var value2))
				{
					value2?.Invoke(unit, state);
				}
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPlayableStateChanged, VarList.Get() < id < (int)state);
			});
			break;
		}
		case WorldConst.EPlayableState.Complete:
			break;
		}
	}

	public bool SyncPlayableRewardClaim(PlayableUnit unit, List<int> rewardIndex, Action<PlayableUnit, bool> callBack)
	{
		if (unit == null)
		{
			MJLog.LogError("玩法请求领取完成奖励索引失败，玩法为空", ELogModule.Playable);
			return false;
		}
		int id = unit.id;
		TDPlayable data = TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData(id);
		if (data == null)
		{
			MJLog.LogError("玩法请求领取完成奖励索引失败，玩法{0}不存在", id, ELogModule.Playable);
			return false;
		}
		if (rewardIndex == null || rewardIndex.Count == 0)
		{
			MJLog.LogError("玩法请求领取完成奖励索引失败，领取目标索引为空，不合法，玩法id:{0}", id, ELogModule.Playable);
			return false;
		}
		List<int> statusReward = data.statusReward;
		if (statusReward == null || statusReward.Count == 0)
		{
			return false;
		}
		PlayableFinishInfo finishInfo = GetFinishInfo((uint)id);
		bool flag = m_PendingFinishStateSyncCbs.ContainsKey((uint)id);
		if (finishInfo == null && !flag)
		{
			return false;
		}
		uint num = (flag ? unit.FinishResultData : 0u);
		if (finishInfo != null)
		{
			num = finishInfo.score;
		}
		uint rewardBit = 0u;
		foreach (int item in rewardIndex)
		{
			if (item >= 0 && item < statusReward.Count && statusReward.get_Item(item) > 0 && (item >= data.playScore.Count || data.playScore.get_Item(item) <= num) && (finishInfo == null || !finishInfo.IsRewardClaimed(item)))
			{
				rewardBit |= (uint)(1 << item + 1);
			}
		}
		if (rewardBit == 0)
		{
			return false;
		}
		CSPlayableScoreRewardReq cSPlayableScoreRewardReq = ProtoFactory.Get<CSPlayableScoreRewardReq>();
		cSPlayableScoreRewardReq.playId = (uint)id;
		cSPlayableScoreRewardReq.rewardInfo = rewardBit;
		AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoPlayableScoreReward, cSPlayableScoreRewardReq, (int c, object arg) =>
		{
			if (!(arg is SCPlayableScoreRewardRsp { rewards: var rewards, dropIds: var dropIds } sCPlayableScoreRewardRsp))
			{
				MJLog.LogError("玩法领奖时发现对应服务器回包为空,玩法id:{0}", id, ELogModule.Playable);
				callBack?.Invoke(unit, arg2: false);
			}
			else if (rewards == null)
			{
				MJLog.LogError("玩法领奖时发现对应奖励为空,玩法id:{0}", sCPlayableScoreRewardRsp.playId, ELogModule.Playable);
				callBack?.Invoke(unit, arg2: false);
			}
			else
			{
				if (dropIds == null)
				{
					MJLog.LogError("玩法领奖时发现对应奖励dropId为空,玩法id:{0}", sCPlayableScoreRewardRsp.playId, ELogModule.Playable);
				}
				RewardPresentationComponent component = unit.GetComponent<RewardPresentationComponent>();
				if (component == null)
				{
					DropItemManager dropItemMgr = AzurWorld.DropItemMgr;
					Vector3 finishRewardPosition = unit.FinishRewardPosition;
					uint[] dropIds2 = dropIds;
					dropItemMgr.DropReward(finishRewardPosition, rewards, 0, 0, 0f, (int)rewards.src, dropIds2);
				}
				else
				{
					Vector3 finishRewardPosition2 = unit.FinishRewardPosition;
					uint[] dropIds2 = dropIds;
					component.DropReward(finishRewardPosition2, rewards, 0, 0, 0f, (int)rewards.src, dropIds2);
				}
				if (m_FinishPlays.TryGetValue((uint)id, out var value))
				{
					bool flag2 = value.IsAllRewardClaimed();
					value.rewardInfo |= rewardBit;
					if (!flag2 && value.IsAllRewardClaimed())
					{
						EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshPlayableRewardNode, VarList.Get() < id);
					}
				}
				callBack?.Invoke(unit, arg2: true);
			}
		});
		return true;
	}

	public bool IsCheckpointOpen(int checkpointId)
	{
		return m_OpenCheckpointIds.Contains(checkpointId);
	}

	private void InitCheckpointListeners()
	{
		AzurWorld.service.net.AddListener(CSProtoIDType.CSProtoWorldCheckpointSync, OnSCCheckpointSync);
	}

	private void DisposeCheckpointListeners()
	{
		AzurWorld.service?.net?.RemoveListener(CSProtoIDType.CSProtoWorldCheckpointSync, OnSCCheckpointSync);
		ClearCheckpointData();
	}

	public void RequestOpenCheckpoint(int checkpointId, VarList varList, Action<int, bool> callback = null)
	{
		CSWorldCheckpointOpen cSWorldCheckpointOpen = ProtoFactory.Get<CSWorldCheckpointOpen>();
		cSWorldCheckpointOpen.checkpointId = (uint)checkpointId;
		if (varList != null && varList.count > 0)
		{
			WorldCheckpointArgsInfo worldCheckpointArgsInfo = ProtoFactory.Get<WorldCheckpointArgsInfo>();
			worldCheckpointArgsInfo.checkpointType = (uint)varList.GetInt(0);
			if (varList.count - 1 > 0)
			{
				int[] array = new int[varList.count - 1];
				for (int i = 1; i < varList.count; i++)
				{
					array[i - 1] = varList.GetInt(i);
				}
				worldCheckpointArgsInfo.args = array;
			}
			cSWorldCheckpointOpen.checkpointInfos.Add(worldCheckpointArgsInfo);
		}
		AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoWorldCheckpointOpen, cSWorldCheckpointOpen, (int errorCode, object rsp) =>
		{
			bool flag = errorCode == 0;
			if (flag)
			{
				m_OpenCheckpointIds.Add(checkpointId);
				OnCheckpointListChanged?.Invoke(m_OpenCheckpointIds);
			}
			callback?.Invoke(errorCode, flag);
		}, isMask: false);
	}

	public void RequestCloseCheckpoint(int checkpointId, VarList varList, Action<int, bool> callback = null)
	{
		CSWorldCheckpointClose cSWorldCheckpointClose = ProtoFactory.Get<CSWorldCheckpointClose>();
		cSWorldCheckpointClose.checkpointId = (uint)checkpointId;
		if (varList != null && varList.count > 0)
		{
			WorldCheckpointArgsInfo worldCheckpointArgsInfo = ProtoFactory.Get<WorldCheckpointArgsInfo>();
			worldCheckpointArgsInfo.checkpointType = (uint)varList.GetInt(0);
			if (varList.count - 1 > 0)
			{
				int[] array = new int[varList.count - 1];
				for (int i = 1; i < varList.count; i++)
				{
					array[i - 1] = varList.GetInt(i);
				}
				worldCheckpointArgsInfo.args = array;
			}
			cSWorldCheckpointClose.checkpointInfo = worldCheckpointArgsInfo;
		}
		AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoWorldCheckpointClose, cSWorldCheckpointClose, (int errorCode, object rsp) =>
		{
			bool flag = errorCode == 0;
			if (flag)
			{
				m_OpenCheckpointIds.Remove(checkpointId);
				OnCheckpointListChanged?.Invoke(m_OpenCheckpointIds);
			}
			callback?.Invoke(errorCode, flag);
		}, isMask: false);
	}

	private void OnSCCheckpointSync(int protoId, object obj)
	{
		if (!(obj is SCWorldCheckpointSync sCWorldCheckpointSync))
		{
			return;
		}
		m_OpenCheckpointIds.Clear();
		if (sCWorldCheckpointSync.checkpointIds != null)
		{
			uint[] checkpointIds = sCWorldCheckpointSync.checkpointIds;
			foreach (uint item in checkpointIds)
			{
				m_OpenCheckpointIds.Add((int)item);
			}
		}
		OnCheckpointListChanged?.Invoke(m_OpenCheckpointIds);
	}

	private void RefreshCheckpointList(List<int> serverOpenIds)
	{
		m_OpenCheckpointIds.Clear();
		if (serverOpenIds != null)
		{
			foreach (int serverOpenId in serverOpenIds)
			{
				m_OpenCheckpointIds.Add(serverOpenId);
			}
		}
		OnCheckpointListChanged?.Invoke(m_OpenCheckpointIds);
	}

	private void ClearCheckpointData()
	{
		m_OpenCheckpointIds?.Clear();
		OnCheckpointListChanged?.Invoke(m_OpenCheckpointIds);
	}

	public void SendPlayableResetPosition(int playableId, int objectId)
	{
		CSPlayableResetPosition cSPlayableResetPosition = ProtoFactory.Get<CSPlayableResetPosition>();
		cSPlayableResetPosition.playId = (uint)playableId;
		cSPlayableResetPosition.objectId = (uint)objectId;
		AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoPlayableResetPosition, cSPlayableResetPosition);
	}
}
