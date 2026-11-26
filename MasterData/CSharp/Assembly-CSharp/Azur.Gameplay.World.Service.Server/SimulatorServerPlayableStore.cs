using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine.Pool;

namespace Azur.Gameplay.World.Service.Server;

public class SimulatorServerPlayableStore : BaseStore
{
	private Dictionary<uint, SimulatorServerPlayableInfo> m_RunningPlayDic = new Dictionary<uint, SimulatorServerPlayableInfo>();

	private Dictionary<uint, uint> m_FinishedPlayIdScoreDic;

	private Dictionary<uint, ulong> m_ReachedPlayIdStepFlagDic;

	private int m_EnemyContainerId;

	public bool hasSentAllSync { get; private set; }

	public override void Initialize()
	{
		hasSentAllSync = false;
		m_EnemyContainerId = 0;
		m_RunningPlayDic.Clear();
		if (m_FinishedPlayIdScoreDic == null)
		{
			m_FinishedPlayIdScoreDic = CollectionPool<Dictionary<uint, uint>, KeyValuePair<uint, uint>>.Get();
		}
		if (m_ReachedPlayIdStepFlagDic == null)
		{
			m_ReachedPlayIdStepFlagDic = CollectionPool<Dictionary<uint, ulong>, KeyValuePair<uint, ulong>>.Get();
		}
		m_FinishedPlayIdScoreDic.Clear();
		m_ReachedPlayIdStepFlagDic.Clear();
	}

	public override void Clear()
	{
		hasSentAllSync = false;
		m_EnemyContainerId = 0;
		ClearRunningPlays();
		m_FinishedPlayIdScoreDic.Clear();
		CollectionPool<Dictionary<uint, uint>, KeyValuePair<uint, uint>>.Release(m_FinishedPlayIdScoreDic);
		m_FinishedPlayIdScoreDic = null;
		m_ReachedPlayIdStepFlagDic.Clear();
		CollectionPool<Dictionary<uint, ulong>, KeyValuePair<uint, ulong>>.Release(m_ReachedPlayIdStepFlagDic);
		m_ReachedPlayIdStepFlagDic = null;
	}

	public void MarkHasSentAllSync()
	{
		hasSentAllSync = true;
	}

	public PlayableSync GetAllSyncMsg()
	{
		PlayableSync playableSync = ProtoFactory.Get<PlayableSync>();
		playableSync.Reset();
		playableSync.allSync = true;
		foreach (KeyValuePair<uint, uint> item in m_FinishedPlayIdScoreDic)
		{
			PlayableFinish playableFinish = ProtoFactory.Get<PlayableFinish>();
			playableFinish.playId = item.Key;
			playableFinish.score = item.Value;
			playableSync.finishs.Add(playableFinish);
		}
		foreach (KeyValuePair<uint, ulong> item2 in m_ReachedPlayIdStepFlagDic)
		{
			PlayableStepRewardFlag playableStepRewardFlag = ProtoFactory.Get<PlayableStepRewardFlag>();
			playableStepRewardFlag.playId = item2.Key;
			playableStepRewardFlag.flag = item2.Value;
			playableSync.stepFlags.Add(playableStepRewardFlag);
		}
		return playableSync;
	}

	public bool TrySetPlayableStep(CSPlayableStep csStep, out PlayableSync syncMsg, out SCPlayableStep rsp)
	{
		syncMsg = null;
		rsp = null;
		if (csStep == null || !m_RunningPlayDic.TryGetValue(csStep.playId, out var value))
		{
			return false;
		}
		TDPlayable data = TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData((int)csStep.playId);
		bool flag = false;
		bool flag2 = false;
		ulong value2 = 0uL;
		if (csStep.isStep)
		{
			if (value.finishStep != csStep.finishStep)
			{
				flag = true;
				value.finishStep = csStep.finishStep;
				if (value.finishStep >= data.stepMax)
				{
					value.status = PlayableStatusType.PstComplete;
				}
				ulong num = (ulong)(1L << (int)value.finishStep);
				if (m_ReachedPlayIdStepFlagDic.TryGetValue(csStep.playId, out value2))
				{
					if ((value2 & num) == 0L)
					{
						flag2 = true;
						value2 |= num;
					}
				}
				else
				{
					flag2 = true;
					value2 = num;
				}
				if (flag2)
				{
					m_ReachedPlayIdStepFlagDic.set_Item(csStep.playId, value2);
				}
			}
		}
		else
		{
			foreach (PlayableSubData subData in csStep.subDatas)
			{
				if (!value.subDatas.TryGetValue(subData.subId, out var value3))
				{
					flag = true;
					value3 = ClassManager.Get<SimulatorServerPlayableInfo.SubData>();
					value3.subId = subData.subId;
					value3.complete = subData.complete;
					value3.finishStep = csStep.finishStep;
					value.subDatas.Add(subData.subId, value3);
					continue;
				}
				if (subData.complete != value3.complete)
				{
					subData.complete = subData.complete;
					flag = true;
				}
				if (subData.finishStep != value3.finishStep)
				{
					subData.finishStep = subData.finishStep;
					flag = true;
				}
			}
		}
		if (!flag)
		{
			return false;
		}
		syncMsg = ProtoFactory.Get<PlayableSync>();
		SetRunningPlaysData(ref syncMsg);
		if (flag2)
		{
			PlayableStepRewardFlag playableStepRewardFlag = ProtoFactory.Get<PlayableStepRewardFlag>();
			playableStepRewardFlag.Reset();
			playableStepRewardFlag.playId = csStep.playId;
			playableStepRewardFlag.flag = value2;
			syncMsg.stepFlags.Add(playableStepRewardFlag);
		}
		rsp = ProtoFactory.Get<SCPlayableStep>();
		rsp.Reset();
		rsp.pos = csStep.pos;
		PlayableData playData = ProtoFactory.Get<PlayableData>();
		playData.Reset();
		SetRunningPlayData(csStep.playId, ref playData);
		rsp.play = playData;
		return true;
	}

	public bool TryStartPlayable(uint playableId, out PlayableSync syncMsg)
	{
		syncMsg = null;
		if (m_RunningPlayDic.ContainsKey(playableId))
		{
			return false;
		}
		TDPlayable data = TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData((int)playableId);
		if (data == null)
		{
			return false;
		}
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		list.Clear();
		foreach (KeyValuePair<uint, SimulatorServerPlayableInfo> item in m_RunningPlayDic)
		{
			if (item.Value.tdPlayable.parentID != playableId)
			{
				list.Add(item.Key);
			}
		}
		foreach (uint item2 in list)
		{
			m_RunningPlayDic.Remove(item2, out var value);
			ClassManager.Free(value);
		}
		CollectionPool<List<uint>, uint>.Release(list);
		SimulatorServerPlayableInfo simulatorServerPlayableInfo = ClassManager.Get<SimulatorServerPlayableInfo>();
		simulatorServerPlayableInfo.playableId = playableId;
		simulatorServerPlayableInfo.status = PlayableStatusType.PstStart;
		simulatorServerPlayableInfo.tdPlayable = data;
		m_RunningPlayDic.Add(playableId, simulatorServerPlayableInfo);
		syncMsg = ProtoFactory.Get<PlayableSync>();
		syncMsg.Reset();
		SetRunningPlaysData(ref syncMsg);
		return true;
	}

	public bool TryFinishPlayable(uint playableId, uint score, out PlayableSync syncMsg, out SCPlayableFinish rsp)
	{
		syncMsg = null;
		rsp = null;
		if (!m_RunningPlayDic.Remove(playableId, out var value))
		{
			return false;
		}
		ClassManager.Free(value);
		syncMsg = ProtoFactory.Get<PlayableSync>();
		syncMsg.Reset();
		SetRunningPlaysData(ref syncMsg);
		rsp = ProtoFactory.Get<SCPlayableFinish>();
		rsp.Reset();
		rsp.playId = playableId;
		if (m_FinishedPlayIdScoreDic.TryAdd(playableId, score))
		{
			PlayableFinish playableFinish = ProtoFactory.Get<PlayableFinish>();
			playableFinish.Reset();
			playableFinish.playId = playableId;
			playableFinish.score = score;
			syncMsg.finishs.Add(playableFinish);
			TDPlayable data = TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData((int)playableId);
			List<int> statusReward = data.statusReward;
			if (statusReward != null && statusReward.Count > 0)
			{
				List<uint> list = CollectionPool<List<uint>, uint>.Get();
				Rewards rewards = ProtoFactory.Get<Rewards>();
				rewards.Reset();
				rewards.seq = 0u;
				rewards.src = 120u;
				foreach (int item in data.statusReward)
				{
					list.Add((uint)item);
				}
				Protocal.Cs.CommonItem commonItem = ProtoFactory.Get<Protocal.Cs.CommonItem>();
				commonItem.Reset();
				commonItem.itemid = 2u;
				commonItem.itemnum = 800u;
				commonItem.itemtype = 10u;
				rewards.rewards.Add(commonItem);
				Protocal.Cs.CommonItem commonItem2 = ProtoFactory.Get<Protocal.Cs.CommonItem>();
				commonItem2.Reset();
				commonItem2.itemid = 701u;
				commonItem2.itemnum = 2u;
				commonItem2.itemtype = 10u;
				rewards.rewards.Add(commonItem2);
				Protocal.Cs.CommonItem commonItem3 = ProtoFactory.Get<Protocal.Cs.CommonItem>();
				commonItem3.Reset();
				commonItem3.itemid = 402000u;
				commonItem3.itemnum = 3u;
				commonItem3.itemtype = 3u;
				rewards.rewards.Add(commonItem3);
				rsp.reward = rewards;
				rsp.dropIds = list.ToArray();
				list.Clear();
				CollectionPool<List<uint>, uint>.Release(list);
			}
		}
		return true;
	}

	public bool TryCancelPlayable(uint playableId, out PlayableSync syncMsg)
	{
		syncMsg = null;
		if (!m_RunningPlayDic.Remove(playableId, out var value))
		{
			return false;
		}
		ClassManager.Free(value);
		syncMsg = ProtoFactory.Get<PlayableSync>();
		syncMsg.Reset();
		SetRunningPlaysData(ref syncMsg);
		return true;
	}

	public bool TryStopAllPlayable(out PlayableSync rsp)
	{
		rsp = ProtoFactory.Get<PlayableSync>();
		rsp.Reset();
		ClearRunningPlays();
		return true;
	}

	public bool TryGetPlayableEnemyInfo(uint playableId, out SCWorldObjEnemyInfo enemyInfo)
	{
		enemyInfo = null;
		if (AzurWorld.PlayableUnitMgr?.GetUnit((int)playableId) == null)
		{
			return false;
		}
		string address = StringTool.Format("Config/World/Playable/Item/playable_{0}.asset", playableId);
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<PlayableConfig>(address, EAssetOperationModule.World);
		PlayableConfig asset = assetOperation.GetAsset<PlayableConfig>();
		if (asset == null)
		{
			assetOperation.Dispose();
			return false;
		}
		List<PuzzleMonster> list = CollectionPool<List<PuzzleMonster>, PuzzleMonster>.Get();
		list.Clear();
		for (int i = 0; i < asset.objects.Count; i++)
		{
			PlayableObjectConfig playableObjectConfig = asset.objects.get_Item(i);
			if (playableObjectConfig == null)
			{
				continue;
			}
			playableObjectConfig.dynamicsProperty.GetConfigValue<int>("enemyGroupId", out var value);
			if (value == 0)
			{
				continue;
			}
			List<int> enemyList = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(value).enemyList;
			if (enemyList != null && enemyList.Count != 0)
			{
				int containerObjID = ++m_EnemyContainerId;
				int index = (asset.isNewFramework ? playableObjectConfig.id : i);
				for (int j = 0; j < enemyList.Count; j++)
				{
					ulong monsterUUID = EntityManager.GetMonsterUUID(containerObjID, j, FightObjType.FOPuzzleMonster);
					PuzzleMonster puzzleMonster = ProtoFactory.Get<PuzzleMonster>();
					puzzleMonster.Reset();
					puzzleMonster.uuid = monsterUUID;
					puzzleMonster.enemyGroup = (uint)value;
					puzzleMonster.index = (uint)index;
					list.Add(puzzleMonster);
				}
			}
		}
		enemyInfo = ProtoFactory.Get<SCWorldObjEnemyInfo>();
		enemyInfo.playId = playableId;
		enemyInfo.monsterInfo = ProtoFactory.Get<PuzzleBattleInfo>();
		enemyInfo.monsterInfo.monsters.Clear();
		enemyInfo.monsterInfo.monsters.AddRange(list);
		CollectionPool<List<PuzzleMonster>, PuzzleMonster>.Release(list);
		assetOperation.Dispose();
		return true;
	}

	public bool TryResetAllPlayableGm()
	{
		ClearRunningPlays();
		m_FinishedPlayIdScoreDic.Clear();
		m_ReachedPlayIdStepFlagDic.Clear();
		return true;
	}

	private void ClearRunningPlays()
	{
		foreach (SimulatorServerPlayableInfo value in m_RunningPlayDic.Values)
		{
			ClassManager.Free(value);
		}
		m_RunningPlayDic.Clear();
	}

	private void SetRunningPlaysData(ref PlayableSync rsp)
	{
		rsp.Reset();
		foreach (KeyValuePair<uint, SimulatorServerPlayableInfo> item in m_RunningPlayDic)
		{
			PlayableData playData = ProtoFactory.Get<PlayableData>();
			SetRunningPlayData(item.Key, ref playData);
			rsp.plays.Add(playData);
		}
	}

	private void SetRunningPlayData(uint playId, ref PlayableData playData)
	{
		playData.Reset();
		if (!m_RunningPlayDic.TryGetValue(playId, out var value))
		{
			return;
		}
		playData.playId = value.playableId;
		playData.finishStep = value.finishStep;
		playData.status = (uint)value.status;
		playData.time = value.startTimeStamp;
		Dictionary<uint, SimulatorServerPlayableInfo.SubData> subDatas = value.subDatas;
		if (subDatas == null || subDatas.Count <= 0)
		{
			return;
		}
		foreach (SimulatorServerPlayableInfo.SubData value2 in value.subDatas.Values)
		{
			PlayableSubData playableSubData = ProtoFactory.Get<PlayableSubData>();
			playableSubData.Reset();
			playableSubData.complete = value2.complete;
			playableSubData.finishStep = value2.finishStep;
			playableSubData.subId = value2.subId;
			playData.subDatas.Add(playableSubData);
		}
	}
}
