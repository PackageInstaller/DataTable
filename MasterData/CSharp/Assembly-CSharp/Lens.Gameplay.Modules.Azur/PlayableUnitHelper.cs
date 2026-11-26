using System;
using System.Collections.Generic;
using Azur.Gameplay.Config;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public static class PlayableUnitHelper
{
	public static bool s_IsAutoHideSuya;

	public static bool isSunyaLODOnLowQuality;

	public static bool IsServerPlayableEnemyGroup(int enemyGroupId)
	{
		PlayableUnitManager playableUnitMgr = AzurWorld.PlayableUnitMgr;
		if (enemyGroupId <= 0 || playableUnitMgr == null)
		{
			return false;
		}
		foreach (PlayableUnit value in playableUnitMgr.PlayableUnits.Values)
		{
			if (value.node != null && value.node.ContainsMonsterEnemyGroupId(enemyGroupId))
			{
				return true;
			}
		}
		return false;
	}

	public static void SetPlayableUnitComplete(PlayableUnit playableUnit, int entityId = 0, OnNetMsgCallback callBack = null)
	{
		if (playableUnit != null && !playableUnit.stateComplete)
		{
			TDPlayable data = TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData(playableUnit.id);
			if (!(data == null) && (data.stepMax <= 0 || playableUnit.stateStep != data.stepMax || playableUnit.Config.canReset != 0))
			{
				int step = ((data.stepMax <= 0) ? 1 : data.stepMax);
				SyncPlayableUnitState(playableUnit, step, entityId, callBack);
			}
		}
	}

	public static void SetPlayableUnitFinish(PlayableUnit playableUnit, int entityId = 0, Action<PlayableUnit, WorldConst.EPlayableState> callBack = null, uint playableResultData = 0u)
	{
		if (playableUnit != null && AzurWorld.PlayableUnitMgr.IsPlayableRunning(playableUnit.id) && !playableUnit.IsFinish())
		{
			SetPlayableUnitComplete(playableUnit, entityId);
			if (playableResultData != 0)
			{
				playableUnit.SetFinishResultData(playableResultData);
			}
			StoreManager.GetStore<PlayableStore>().SyncPlayableState(playableUnit, WorldConst.EPlayableState.Finish, callBack);
		}
	}

	public static bool ClaimPlayableFinishRewards(PlayableUnit playableUnit, List<int> rewardIndex, int playableObjectId = -1, Action<PlayableUnit, bool> callBack = null)
	{
		if (rewardIndex == null || rewardIndex.Count == 0)
		{
			MJLog.LogError("玩法领奖奖励下表 为空 领奖失败", ELogModule.Playable);
			return false;
		}
		PlayableStore store = StoreManager.GetStore<PlayableStore>();
		if (store == null)
		{
			MJLog.LogError("找不到PlayableStore 领奖失败", ELogModule.Playable);
			return false;
		}
		int spawnerId = 0;
		Vector3 pos = playableUnit.Pos;
		if (playableObjectId >= 0)
		{
			IPlayableObject playableObject = playableUnit.FindIPlayableObject(playableObjectId);
			if (playableObject != null)
			{
				pos = playableObject.Pos;
			}
			if (playableObject is PlayableObjectSpawner playableObjectSpawner)
			{
				spawnerId = playableObjectSpawner.Cfg.spawnerId;
			}
			else if (playableObject is PlayableObject playableObject2)
			{
				spawnerId = playableObject2.SpawnerID;
			}
		}
		pos.y += WorldHelper.GetRewradHeight(spawnerId);
		playableUnit.SetRewardPosition(pos);
		return store.SyncPlayableRewardClaim(playableUnit, rewardIndex, callBack);
	}

	public static void SyncPlayableUnitState(PlayableUnit playableUnit, int step, int entityId = 0, OnNetMsgCallback callBack = null)
	{
		if (playableUnit == null || !AzurWorld.PlayableUnitMgr.IsPlayableRunning(playableUnit.id))
		{
			return;
		}
		Vector3 vector = playableUnit.Pos;
		if (entityId != 0)
		{
			EntityHandle entity = EntityManager.GetEntity(entityId);
			if (entity != null && entity.entity != null)
			{
				vector = entity.entity.data.transform.position;
			}
		}
		CSPlayableStep cSPlayableStep = ProtoFactory.Get<CSPlayableStep>();
		cSPlayableStep.playId = (uint)playableUnit.id;
		cSPlayableStep.isStep = true;
		cSPlayableStep.finishStep = (uint)step;
		cSPlayableStep.pos = vector.ToServerPos();
		StoreManager.GetStore<PlayableStore>().SyncPlayableStep(cSPlayableStep, callBack);
	}

	public static void SyncPlayableObjectState(PlayableObject playableObject, OnNetMsgCallback callBack = null)
	{
		if (playableObject != null && playableObject.belongUnit != null && AzurWorld.PlayableUnitMgr.IsPlayableRunning(playableObject.belongUnit.id))
		{
			Vector3 pos = playableObject.Pos;
			CSPlayableStep cSPlayableStep = ProtoFactory.Get<CSPlayableStep>();
			cSPlayableStep.playId = (uint)playableObject.belongUnit.id;
			cSPlayableStep.isStep = false;
			cSPlayableStep.pos = pos.ToServerPos();
			PlayableSubData playableSubData = ProtoFactory.Get<PlayableSubData>();
			playableSubData.subId = (uint)playableObject.id;
			playableSubData.finishStep = (uint)playableObject.StateStep;
			playableSubData.complete = playableObject.StateComplete;
			cSPlayableStep.subDatas.Add(playableSubData);
			StoreManager.GetStore<PlayableStore>().SyncPlayableStep(cSPlayableStep, callBack);
		}
	}

	public static void ResetPlayableUnit(PlayableUnit playableUnit)
	{
		if (playableUnit != null && !AzurWorld.PlayableUnitMgr.TryStopPlayable(playableUnit))
		{
			if (playableUnit.isDisableNodeAoiMode)
			{
				AzurWorld.PlayableUnitMgr.DestroyUnit(playableUnit);
			}
			playableUnit.ForceReset();
		}
	}

	public static bool GetEntityPlayableUnit(EntityHandle entityHandle, out int playableUnitId)
	{
		playableUnitId = 0;
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return false;
		}
		WorldEntity entity = entityHandle.GetEntity<WorldEntity>();
		if (entity != null && entity.worldData.PropertyVariable.GetRuntimeValue<int>("PlayableUnitId", out playableUnitId))
		{
			return true;
		}
		MonsterEntity entity2 = entityHandle.GetEntity<MonsterEntity>();
		if (entity2 != null)
		{
			IPropertyVariable propertyVariable = entity2.data.BelongGroup?.PropertyVariable;
			if (propertyVariable != null && propertyVariable.GetRuntimeValue<int>("PlayableUnitId", out playableUnitId))
			{
				return true;
			}
		}
		return false;
	}

	public static bool GetWorldInstancePlayableUnit(WorldInstance worldInstance, out int playableUnitId)
	{
		playableUnitId = 0;
		if (worldInstance == null || worldInstance.worldUnitID == 0L)
		{
			return false;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldInstance.worldUnitID);
		if (worldUnit == null)
		{
			return false;
		}
		if (!worldUnit.PropertyVariable.GetRuntimeValue<int>("PlayableUnitId", out playableUnitId))
		{
			return false;
		}
		return true;
	}

	public static bool GetWorldUnitPlayableUnit(WorldUnit worldUnit, out int playableUnitId)
	{
		playableUnitId = 0;
		if (worldUnit == null)
		{
			return false;
		}
		if (!worldUnit.PropertyVariable.GetRuntimeValue<int>("PlayableUnitId", out playableUnitId))
		{
			return false;
		}
		return true;
	}

	public static bool GetEntityPlayableObject(WorldEntity entity, out PlayableObject playableObject)
	{
		playableObject = null;
		if (entity == null)
		{
			return false;
		}
		IPropertyVariable propertyVariable = entity.worldData.PropertyVariable;
		if (!propertyVariable.GetRuntimeValue<int>("PlayableUnitId", out var value))
		{
			return false;
		}
		if (!propertyVariable.GetRuntimeValue<int>("PlayableObjectId", out var value2))
		{
			return false;
		}
		PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(value);
		if (unit == null)
		{
			return false;
		}
		playableObject = unit.FindPlayableObject(value2);
		if (playableObject != null && playableObject.entity == entity)
		{
			return true;
		}
		PlayableObject playableObject2 = playableObject;
		if (playableObject2 != null && playableObject2.enemyGroup != null)
		{
			foreach (EnemyUnit enemyUnit in playableObject.enemyGroup.GetEnemyUnitList())
			{
				if (enemyUnit.EntityID == entity.data.entityId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool CheckPlayableCanReset(int playableId)
	{
		return TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData(playableId).canReset == 1;
	}

	public static bool IsFinish(this PlayableUnit unit)
	{
		if (unit != null)
		{
			return CheckPlayableFinish(unit.id);
		}
		return false;
	}

	public static bool CheckPlayableFinish(int playableId)
	{
		PlayableStore store = StoreManager.GetStore<PlayableStore>();
		if (store == null)
		{
			return false;
		}
		TDPlayable data = TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData(playableId);
		if (data == null)
		{
			return false;
		}
		if (store.CheckIsFinish((uint)playableId) && data.canReset <= 0)
		{
			return true;
		}
		return false;
	}

	public static bool HasFinished(this PlayableUnit unit)
	{
		if (unit != null)
		{
			return CheckPlayableHasFinished(unit.id);
		}
		return false;
	}

	public static bool CheckPlayableHasFinished(int playableId)
	{
		return StoreManager.GetStore<PlayableStore>()?.CheckIsFinish((uint)playableId) ?? false;
	}

	public static bool CheckPlayableUnitExists(int playableId)
	{
		if (playableId == 0)
		{
			return false;
		}
		if (TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData(playableId) == null)
		{
			return false;
		}
		return AzurWorld.PlayableUnitMgr.GetUnit(playableId) != null;
	}

	public static bool CheckPlayableIdValid(int playableId)
	{
		if (playableId == 0)
		{
			return false;
		}
		if (TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData(playableId) == null)
		{
			return false;
		}
		return true;
	}

	public static void PreloadAll(this PlayableUnit unit, Action cb = null)
	{
		unit?.GetComponent<PlayablePreloadComponent>()?.PreloadAll(cb);
	}

	public static void StopPreload(this PlayableUnit unit)
	{
		unit?.GetComponent<PlayablePreloadComponent>()?.StopPreload();
	}

	public static bool IsAllRewardClaimed(this PlayableUnit unit)
	{
		if (unit == null)
		{
			return false;
		}
		return CheckAllRewardClaimed(unit.id);
	}

	public static bool CheckAllRewardClaimed(int playableId)
	{
		return StoreManager.GetStore<PlayableStore>()?.CheckAllRewardClaimed((uint)playableId) ?? false;
	}

	public static bool CanClaimAllReward(this PlayableUnit unit)
	{
		if (unit == null)
		{
			return false;
		}
		return StoreManager.GetStore<PlayableStore>()?.CheckCanClaimAllReward(unit.id) ?? false;
	}

	public static uint GetFinishScore(this PlayableUnit unit)
	{
		if (unit == null)
		{
			return 0u;
		}
		return GetPlayableFinishScore(unit.id);
	}

	public static uint GetPlayableFinishScore(int playableId)
	{
		return StoreManager.GetStore<PlayableStore>()?.GetFinishScore((uint)playableId) ?? 0;
	}

	public static bool TryStartPlayable(PlayableUnit playableUnit, Action<PlayableUnit> onRealStartCallback)
	{
		if (playableUnit != null && playableUnit.node != null)
		{
			playableUnit.node.OnPlayableStartEvent -= onRealStartCallback;
			playableUnit.node.OnPlayableStartEvent += onRealStartCallback;
			if (AzurWorld.PlayableUnitMgr.TryStartPlayable(playableUnit))
			{
				return true;
			}
			playableUnit.node.OnPlayableStartEvent -= onRealStartCallback;
			return false;
		}
		return false;
	}

	public static void InitAppearCond(this PlayableUnit unit, IReadOnlyList<IReadOnlyList<int>> appearCond, IReadOnlyList<IReadOnlyList<int>> disappearCond)
	{
		unit?.GetComponent<PlayableConditionComponent>()?.InitAppearCond(appearCond, disappearCond);
	}

	public static void SetAutoHideSuya(bool isAutoHideSuya)
	{
		s_IsAutoHideSuya = isAutoHideSuya;
		foreach (PlayableUnit value in AzurWorld.PlayableUnitMgr.PlayableUnits.Values)
		{
			foreach (PlayableObject item in value.FindAllPlayableObject())
			{
				if (item.entity != null && item.entity.worldData.spawnerId == 6021280)
				{
					AzurWorld.visbleMgr.SetEntityVisible(!isAutoHideSuya, item.entity.worldData.entityId, EEntityHideSource.BluePrintCommon_1);
				}
			}
		}
	}

	public static bool IsAutoHideSuya(int spawnerId)
	{
		if (s_IsAutoHideSuya)
		{
			return spawnerId == 6021280;
		}
		return false;
	}

	public static void DebugSwitchSunyaLOD(bool isLowQuality)
	{
		isSunyaLODOnLowQuality = isLowQuality;
		SunyaVolume[] array = UnityEngine.Object.FindObjectsOfType<SunyaVolume>(includeInactive: true);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].ForceSetLODLevel(isLowQuality ? 2 : 0);
		}
	}
}
