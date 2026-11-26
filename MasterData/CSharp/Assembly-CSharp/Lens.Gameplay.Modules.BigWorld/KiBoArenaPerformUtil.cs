using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldElapse;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public static class KiBoArenaPerformUtil
{
	private struct PerformPauseData
	{
		public int entityId;

		public bool wasIgnoringGlobalTimeScale;
	}

	private static readonly Dictionary<ulong, PerformPauseData> s_performPauseSources = new Dictionary<ulong, PerformPauseData>();

	private static int s_performTimeScaleIndex = -1;

	private static bool s_wasIgnoringCommonCameraScale;

	private static TimeScalePriority s_timeScalePriority = TimeScalePriority.UltimateSkill;

	private static ECampTypeFilter s_campTypeFilter = ECampTypeFilter.Red | ECampTypeFilter.Blue;

	private static EEntityTypeFilter s_entityTypeFilter = EEntityTypeFilter.DpsRecord | EEntityTypeFilter.KiBoAiFriend | EEntityTypeFilter.Independent | EEntityTypeFilter.Item | EEntityTypeFilter.Summon | EEntityTypeFilter.GM | EEntityTypeFilter.BigWorldPet | EEntityTypeFilter.NPC | EEntityTypeFilter.WorldItem | EEntityTypeFilter.Mount | EEntityTypeFilter.PuzzleItem | EEntityTypeFilter.BreakableItem | EEntityTypeFilter.Player | EEntityTypeFilter.ControllableEntity | EEntityTypeFilter.KiBoNpcEntity | EEntityTypeFilter.KiBoRingNpcEntity;

	private static bool s_needPlayPerform;

	public static bool StartKiboSummonPerform(bool isKeySummon)
	{
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return false;
		}
		int kiboArenaBodyType = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(aliveEntity.data.unitConfig.id).kiboArenaBodyType;
		int intVal;
		int index;
		if (isKeySummon)
		{
			intVal = TDGameTable.GetData("KIBO_DUEL_SUMMON_KEY_TIMELINE_SKILL").intVal;
			index = kiboArenaBodyType - 1;
		}
		else
		{
			intVal = TDGameTable.GetData("KIBO_DUEL_SUMMON_NORM_TIMELINE_SKILL").intVal;
			index = kiboArenaBodyType - 1;
		}
		SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		aliveEntity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		skillStopTransmitArgs.Free();
		using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.skillId = intVal;
		skillTransmitArgs.index = index;
		skillTransmitArgs.ignoreCantSkill = true;
		skillTransmitArgs.ignoreSkillCd = true;
		skillTransmitArgs.ignoreCheckSkillCondition = true;
		skillTransmitArgs.needSkillPerformance = true;
		aliveEntity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
		return true;
	}

	public static void EnableKiboArenaPerformPause(ulong guid, bool value)
	{
		PerformPauseData value2;
		if (value)
		{
			if ((KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_Simulator || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE) && !s_performPauseSources.ContainsKey(guid) && EntityManager.GetAliveEntityByUUID(guid)?.entity is AliveEntity { data: not null } aliveEntity)
			{
				StartPerformPause(guid, aliveEntity);
			}
		}
		else if (s_performPauseSources.TryGetValue(guid, out value2))
		{
			s_performPauseSources.Remove(guid);
			RestorePerformPauseEntity(value2);
			if (s_performPauseSources.Count == 0)
			{
				StopPerformPause();
			}
		}
	}

	public static void ResetKiboArenaPerformPause()
	{
		if (s_performPauseSources.Count == 0)
		{
			return;
		}
		foreach (PerformPauseData value in s_performPauseSources.Values)
		{
			RestorePerformPauseEntity(value);
		}
		s_performPauseSources.Clear();
		StopPerformPause();
	}

	private static void StartPerformPause(ulong guid, AliveEntity aliveEntity)
	{
		PerformPauseData value = new PerformPauseData
		{
			entityId = aliveEntity.data.entityId,
			wasIgnoringGlobalTimeScale = TimeScaleManager.IsEntityIgnoreGlobalTimeScale(aliveEntity.data.entityId)
		};
		if (s_performPauseSources.Count == 0)
		{
			s_performTimeScaleIndex = TimeScaleManager.SetGlobalTimeScaleForever(0f, s_timeScalePriority, s_campTypeFilter, s_entityTypeFilter);
			s_wasIgnoringCommonCameraScale = TimeManager.ignoreCommonCameraScale;
			AzurWorld.WorldElapseMgr?.CommonCameraScale(cameraScale: true, ETimePauseTypeFlag.EE3CMode);
			EntityManager.entityOnRemoveHandler.Add(OnPerformEntityRemoved);
		}
		s_performPauseSources.Add(guid, value);
		TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: true, value.entityId);
	}

	private static void StopPerformPause()
	{
		EntityManager.entityOnRemoveHandler.Remove(OnPerformEntityRemoved);
		TimeScaleManager.RemoveGlobalTimeScale(s_performTimeScaleIndex);
		s_performTimeScaleIndex = -1;
		if (!s_wasIgnoringCommonCameraScale)
		{
			AzurWorld.WorldElapseMgr?.CommonCameraScale(cameraScale: false, ETimePauseTypeFlag.EE3CMode);
		}
	}

	private static void RestorePerformPauseEntity(PerformPauseData pauseData)
	{
		if (!pauseData.wasIgnoringGlobalTimeScale)
		{
			TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: false, pauseData.entityId);
		}
	}

	private static void OnPerformEntityRemoved(EntityHandle entityHandle)
	{
		if (entityHandle?.entity is AliveEntity { data: not null } aliveEntity)
		{
			EnableKiboArenaPerformPause(aliveEntity.data.UUID, value: false);
		}
	}
}
