using System;
using Azur.Core.Collection;
using Azur.Gameplay.Table;
using Cinemachine;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public static class ElementUtility
{
	public static bool SetCanCameraLookAt(EntityHandle entity, bool canLookAt, float fadeInTime = 0.1f)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (entity2 == null)
		{
			return false;
		}
		return SetLookAtCamera_Normal(entity2, canLookAt, fadeInTime);
	}

	private static bool SetLookAtCamera_Normal(AliveEntity entity, bool canLookAt, float fadeInTime)
	{
		int entityId = entity.data.entityId;
		int num = 0;
		bool flag = CameraManager.IsCurrentCamera(ECameraType.LookAt);
		if (flag)
		{
			num = (CameraManager.GetTactics(ECameraType.LookAt) as LookAtCameraTacticsManager)?.lookAtTarget ?? 0;
		}
		bool flag2 = num == entityId;
		if (canLookAt)
		{
			if (!flag2 && num == 0)
			{
				if (!flag)
				{
					CameraManager.CopyCameraParam(ECameraType.NewWorld, ECameraType.LookAt, onlyPov: false);
				}
				CameraManager.CreateTactics<LookAtCameraTacticsManager>(ECameraType.LookAt)?.LockEntityChange(entityId);
			}
		}
		else if (flag2)
		{
			LookAtCameraTacticsManager.SetEndLookAtCamera();
		}
		return flag2;
	}

	private static void SetLookAtCamera_Boss(AliveEntity entity, bool canLookAt, float fadeInTime)
	{
		if (canLookAt)
		{
			LookAtBossBigCourageTacticsManager lookAtBossBigCourageTacticsManager = CameraManager.CreateTactics<LookAtBossBigCourageTacticsManager>(ECameraType.LookAtBossBigCourage);
			if (CameraManager.IsCurrentCamera(ECameraType.LookAt))
			{
				CameraManager.CopyCameraParam(ECameraType.LookAt, ECameraType.LookAtBossBigCourage, onlyPov: false);
			}
			else
			{
				CameraManager.CopyCameraParam(ECameraType.NewWorld, ECameraType.LookAtBossBigCourage, onlyPov: false);
			}
			AzurWorld.Instance.worldTimer.Stop(BossBigCourageCameraTacticsManager.bossBigCourageDisableCallIndex, executeImmediately: true);
			if (!CameraManager.IsCurrentCamera(ECameraType.LookAtBossBigCourage))
			{
				int entityId = entity.data.entityId;
				lookAtBossBigCourageTacticsManager?.LockEntityChange(entityId, fadeInTime);
			}
			return;
		}
		BossBigCourageCameraTacticsManager bossBigCourageCameraTacticsManager = CameraManager.CreateTactics<BossBigCourageCameraTacticsManager>(ECameraType.BossBigCourage);
		bossBigCourageCameraTacticsManager.blendDefinitionCustom = new BlendDefinitionCustom
		{
			IsValid = true,
			m_Style = CinemachineBlendDefinition.Style.Custom,
			m_Time = BattleConfigManager.Data.lookAtCameraFadeOutTime * 0.001f,
			m_CustomCurve = BattleConfigManager.Data.lookAtCameraFadeOutCurve.ChangeToAnimationCurve()
		};
		bossBigCourageCameraTacticsManager.blendHintDefinitionCustom = new BlendHintDefinitionCustom
		{
			IsValid = true,
			blendType = CinemachineVirtualCameraBase.BlendHint.ScreenSpaceAimWhenTargetsDiffer,
			inheritPosition = true
		};
		if (CameraManager.IsCurrentCamera(ECameraType.LookAt))
		{
			CameraManager.CopyCameraParam(ECameraType.LookAt, ECameraType.BossBigCourage, onlyPov: false);
		}
		else
		{
			CameraManager.CopyCameraParam(ECameraType.NewWorld, ECameraType.BossBigCourage, onlyPov: false);
		}
		AzurWorld.Instance.worldTimer.Stop(BossBigCourageCameraTacticsManager.bossBigCourageDisableCallIndex, executeImmediately: true);
		bossBigCourageCameraTacticsManager.SetEnabled(isEnable: true);
	}

	public static void SetCannotBeSelected(EntityHandle target)
	{
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			if (allEntity?.entity is AliveEntity aliveEntity)
			{
				if (aliveEntity.data.aiProperty.targetEntity != null && aliveEntity.data.aiProperty.targetEntity == target)
				{
					aliveEntity.data.aiProperty.SetTargetEntity(null);
				}
				if (aliveEntity is HeroEntity heroEntity && heroEntity.data.lockTarget != null && heroEntity.data.lockTarget == target)
				{
					heroEntity.data.SetLockTarget(null);
				}
			}
		}
	}

	public static bool RecorderDecayElementTimePercent(EntityHandle excuteEntity, ConfigArray<int> types, int elementConfigId, float startTime, out float decayPercent)
	{
		int num = 0;
		decayPercent = 0f;
		MonsterData monsterData = excuteEntity?.GetEntity<MonsterEntity>()?.data;
		if (monsterData == null)
		{
			return false;
		}
		if (TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(monsterData.config.id).diminishingReturns != 1)
		{
			return false;
		}
		AliveData data = excuteEntity.GetEntity<AliveEntity>().data;
		if (types.Contains(55))
		{
			for (int i = 0; i < types.Count; i++)
			{
				if (types[i] != 55)
				{
					data.elementControlTagDecayProperty.TagRecorder(types[i], startTime, elementConfigId);
					int decayCount = data.elementControlTagDecayProperty.GetDecayCount(types[i]);
					decayCount--;
					num = Math.Max(num, decayCount);
				}
			}
			decayPercent = data.elementControlTagDecayProperty.GetDecayPercent(num);
			return true;
		}
		return false;
	}

	public static void SetThreatDisabled(EntityHandle entity, bool isIneffective)
	{
		entity.GetEntity<AliveEntity>()?.data.aiProperty.SetThreatDisabled(isIneffective);
	}

	public static void SetAlertDisabled(EntityHandle entity, bool disabled)
	{
		entity.GetEntity<AliveEntity>()?.data.aiProperty.SetAlertDisabled(disabled);
	}
}
