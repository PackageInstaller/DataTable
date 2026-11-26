using System;
using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.STP;
using Azur.Gameplay.WorldAbility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree.STP;

[Name("检查特殊Idle动画", 0)]
[Description("检查特殊Idle动画")]
public class CheckSTPSpecialIdle : CommonUpdateBaseAction
{
	[Name("STPID", 0)]
	public BBParameter<int> stpId;

	[Name("ActionData列表", 0)]
	public BBParameter<List<CommonActionDataBase>> actionDataList;

	[Name("进入特殊Idle后等待时间", 0)]
	public BBParameter<float> waitTime;

	[Name("是否是进入特殊Idle", 0)]
	public BBParameter<bool> isEnter;

	private bool m_IsPlaying;

	private float m_OverTimeTimer;

	private float m_Timer;

	private Action<bool> m_OnSpecialIdleInOver;

	private bool m_IsSitting;

	private float m_PrecisePositionInterpolationTime;

	private float m_PrecisePositionInterpolationDuration;

	private Vector3 m_PrecisePositionInterpolationStartPos = Vector3.zero;

	private Vector3 m_PrecisePositionInterpolationTargetPos = Vector3.zero;

	private bool m_IsPrecisePositionInterpolating;

	protected override EStartStatus OnStart()
	{
		if (!CheckNeedSpecialIdle())
		{
			EndAction(success: true);
			return EStartStatus.Success;
		}
		return EStartStatus.Running;
	}

	protected override bool OnPlay()
	{
		float dt = deltaTime;
		Tick(dt);
		return true;
	}

	protected override void OnEnd(bool interrupted)
	{
		ForcePrecisePositionInterpolationComplete();
	}

	protected override void OnReset()
	{
		m_Timer = 0f;
		m_IsPlaying = false;
		m_IsPrecisePositionInterpolating = false;
		m_PrecisePositionInterpolationTime = 0f;
	}

	private bool CheckNeedSpecialIdle()
	{
		if (actionDataList == null || actionDataList.value == null || actionDataList.value.Count == 0)
		{
			return false;
		}
		if (!(actionDataList.value.get_Item(0) is EntityPlayAnimationActionData entityPlayAnimationActionData))
		{
			return false;
		}
		if (!(entity.entity is WorldEntity worldEntity))
		{
			return false;
		}
		string idleAnimName = string.Empty;
		bool value = isEnter.value;
		if (value == worldEntity.worldData.IsSTPSpecialIdle)
		{
			return false;
		}
		if ((entityPlayAnimationActionData.animName == "sp_idle_sit") & value)
		{
			worldEntity.worldData.SetIsSTPSitting(isSTPSitting: true);
		}
		if (value)
		{
			if (!AzurWorld.STPMgr.TryGetSpecialIdleInAnimName(entityPlayAnimationActionData.animName, out idleAnimName))
			{
				return false;
			}
		}
		else if (!AzurWorld.STPMgr.TryGetSpecialIdleOutAnimName(entityPlayAnimationActionData.animName, out idleAnimName))
		{
			return false;
		}
		m_IsPlaying = true;
		m_Timer = waitTime.value;
		m_IsSitting = idleAnimName.Contains("_sit_");
		if (value)
		{
			SetSpecialIdleState(worldEntity, isEnter: true);
			if (m_IsSitting)
			{
				CheckSpecialIdleInPrecisePosition(worldEntity);
			}
		}
		if (m_OnSpecialIdleInOver == null)
		{
			m_OnSpecialIdleInOver = OnSpecialIdleInOver;
		}
		worldEntity.PlayWorldAnimation(idleAnimName, 0f, m_OnSpecialIdleInOver);
		if (!value)
		{
			CheckSpecialIdleOutPrecisePosition(worldEntity);
		}
		m_OverTimeTimer = 10f;
		return true;
	}

	private void OnSpecialIdleInOver(bool success)
	{
		if (!success)
		{
			EndAction(success: true);
			return;
		}
		if (!isEnter.value)
		{
			ForcePrecisePositionInterpolationComplete();
			m_IsSitting = false;
			if (TryGetWorldEntity(out var worldEntity))
			{
				SetSpecialIdleState(worldEntity, isEnter: false);
			}
		}
		m_IsPlaying = false;
	}

	private bool TryGetWorldEntity(out WorldEntity worldEntity)
	{
		worldEntity = null;
		if (entity == null)
		{
			return false;
		}
		worldEntity = entity.entity as WorldEntity;
		return worldEntity != null;
	}

	private bool TryGetSTPUnit(out STPUnit stpUnit)
	{
		stpUnit = null;
		if (stpId == null)
		{
			return false;
		}
		int value = stpId.value;
		stpUnit = AzurWorld.STPMgr.GetSTPUnit(value);
		return stpUnit != null;
	}

	private void SetSpecialIdleState(WorldEntity worldEntity, bool isEnter)
	{
		worldEntity.worldData.SetIsSTPSpecialIdle(isEnter);
		worldEntity.worldData.SetIsSTPSitting(m_IsSitting);
		ETransmitType type = (isEnter ? ETransmitType.ModuleToEntityAddTagAbility : ETransmitType.ModuleToEntityRemoveTagAbility);
		if (m_IsSitting)
		{
			ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
			moduleToEntityTagAbilityChange.abilityPath = "unstoppablestp";
			moduleToEntityTagAbilityChange.module = ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Stp;
			worldEntity.Transmit(type, moduleToEntityTagAbilityChange);
			moduleToEntityTagAbilityChange.OnReset();
			PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange);
		}
	}

	private void Tick(float dt)
	{
		UpdateForPrecisePositionInterpolation(dt);
		if (m_IsPlaying)
		{
			if (m_OverTimeTimer <= 0f)
			{
				EndAction(success: true);
			}
			else
			{
				m_OverTimeTimer -= dt;
			}
		}
		else if (m_Timer <= 0f)
		{
			EndAction(success: true);
		}
		else
		{
			m_Timer -= dt;
		}
	}

	private void CheckSpecialIdleInPrecisePosition(WorldEntity worldEntity)
	{
		if (TryGetSTPUnit(out var stpUnit) && (bool)stpUnit.STPAsset && stpUnit.STPAsset.useSpecialPrecisePosition)
		{
			worldEntity.SetPosition(stpUnit.Position);
			Vector3 specialPrecisePosition = stpUnit.STPAsset.specialPrecisePosition;
			float specialPreciseTransitionTime = stpUnit.STPAsset.specialPreciseTransitionTime;
			Vector3 position = worldEntity.data.GetPosition();
			if (specialPreciseTransitionTime <= 0f)
			{
				m_IsPrecisePositionInterpolating = false;
				m_PrecisePositionInterpolationTime = 0f;
				worldEntity.SetPosition(specialPrecisePosition);
			}
			else
			{
				m_PrecisePositionInterpolationStartPos = position;
				m_PrecisePositionInterpolationTargetPos = specialPrecisePosition;
				m_PrecisePositionInterpolationDuration = specialPreciseTransitionTime;
				m_PrecisePositionInterpolationTime = 0f;
				m_IsPrecisePositionInterpolating = true;
			}
		}
	}

	private void CheckSpecialIdleOutPrecisePosition(WorldEntity worldEntity)
	{
		if (TryGetSTPUnit(out var stpUnit) && (bool)stpUnit.STPAsset && stpUnit.STPAsset.useSpecialPrecisePosition)
		{
			Vector3 position = stpUnit.Position;
			float specialPreciseTransitionTime = stpUnit.STPAsset.specialPreciseTransitionTime;
			Vector3 position2 = worldEntity.data.GetPosition();
			if (specialPreciseTransitionTime <= 0f)
			{
				m_IsPrecisePositionInterpolating = false;
				m_PrecisePositionInterpolationTime = 0f;
				worldEntity.SetPosition(position);
			}
			else
			{
				m_PrecisePositionInterpolationStartPos = position2;
				m_PrecisePositionInterpolationTargetPos = position;
				m_PrecisePositionInterpolationDuration = specialPreciseTransitionTime;
				m_PrecisePositionInterpolationTime = 0f;
				m_IsPrecisePositionInterpolating = true;
			}
		}
	}

	private void UpdateForPrecisePositionInterpolation(float deltaTime)
	{
		if (!m_IsPrecisePositionInterpolating)
		{
			return;
		}
		if (!TryGetWorldEntity(out var worldEntity))
		{
			m_IsPrecisePositionInterpolating = false;
			return;
		}
		m_PrecisePositionInterpolationTime += deltaTime;
		float num = ((m_PrecisePositionInterpolationDuration <= 0f) ? 1f : Mathf.Clamp01(m_PrecisePositionInterpolationTime / m_PrecisePositionInterpolationDuration));
		Vector3 pos = Vector3.Lerp(m_PrecisePositionInterpolationStartPos, m_PrecisePositionInterpolationTargetPos, num);
		worldEntity.SetPosition(pos);
		if (!(num < 1f))
		{
			worldEntity.SetPosition(m_PrecisePositionInterpolationTargetPos);
			m_IsPrecisePositionInterpolating = false;
			m_PrecisePositionInterpolationTime = 0f;
		}
	}

	private void ForcePrecisePositionInterpolationComplete()
	{
		if (m_IsPrecisePositionInterpolating)
		{
			m_IsPrecisePositionInterpolating = false;
			m_PrecisePositionInterpolationTime = 0f;
			if (TryGetWorldEntity(out var worldEntity))
			{
				worldEntity.SetPosition(m_PrecisePositionInterpolationTargetPos);
			}
		}
	}
}
