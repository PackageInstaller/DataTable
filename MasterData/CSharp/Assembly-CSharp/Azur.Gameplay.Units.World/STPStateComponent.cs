using System;
using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.STP;
using Azur.Gameplay.Units.World.UnitRotate;
using Azur.Gameplay.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class STPStateComponent : AzurUnitComponent, IWorldUnitViewLifeCycle, IWorldUnitSwitchViewType, IUnitComponentWorldUpdate, IUnitBaseUpdate<IUnitComponentWorldUpdate>, IWorldUnitUpdateOwner
{
	private struct STPAnimData
	{
		public string AnimName;

		public float WaitTime;

		public int WeaponId;
	}

	private WorldUnitAnimComponent m_WorldUnitAnimComp;

	private SceneComponent m_SceneComponent;

	private UnitRotateComponent m_UnitRotateComp;

	private bool m_HasReachedSTPPos;

	private bool m_STPSet;

	private int m_STPId;

	private List<STPAnimData> m_STPAnimDataList;

	private float m_StateDuration;

	private bool m_IsRandomPlay;

	private Action m_OnSTPStateComplete;

	private bool m_IsInSpecialIdle;

	private bool m_IsSitting;

	private bool m_IsReady2Update;

	private int m_CurAnimIndex;

	private int m_CurAnimHandlerId;

	private bool m_HasRequestedAnimStop;

	private float m_Timer;

	private Action m_ExternalOnSpecialIdleOut;

	private Action<bool> m_OnSTPAnimationComplete;

	private Action<bool> m_OnSpecialIdleInComplete;

	private Action<bool> m_OnSpecialIdleOutComplete;

	private int m_AnimGroupLoadVersion;

	private bool m_IsLoadingAnimGroup;

	private bool m_IsLoadingSTPAnimGroup;

	private bool m_IsRotationDirSet;

	private Vector3 m_RotationDir;

	private float m_PrecisePositionInterpolationTime;

	private float m_PrecisePositionInterpolationDuration;

	private Vector3 m_PrecisePositionInterpolationStartPos = Vector3.zero;

	private Vector3 m_PrecisePositionInterpolationTargetPos = Vector3.zero;

	private bool m_IsPrecisePositionInterpolating;

	private WorldNpc m_NpcUnit => m_Target as WorldNpc;

	public bool HasReachedSTPPos => m_HasReachedSTPPos;

	public int STPId => m_STPId;

	public bool IsSTPSet => m_STPSet;

	public bool IsSitting => m_IsSitting;

	bool IUnitComponentWorldUpdate.FollowOwnerUpdateLod => true;

	private event Action<int> m_OnSTPStateStart;

	protected override void OnCreate()
	{
		m_SceneComponent = m_Target.GetComponent<SceneComponent>();
		if (m_SceneComponent == null)
		{
			MJLog.LogError("WorldNPC: STPStateComponent初始化失败, 没有SceneComponent", ELogModule.WorldNpc);
		}
		m_WorldUnitAnimComp = m_Target.GetComponent<WorldUnitAnimComponent>();
		if (m_WorldUnitAnimComp == null)
		{
			MJLog.LogError("WorldNPC: STPStateComponent初始化失败, 没有WorldUnitAnimComponent", ELogModule.WorldNpc);
		}
		m_UnitRotateComp = m_Target.GetComponent<UnitRotateComponent>();
		if (m_UnitRotateComp == null)
		{
			MJLog.LogError("WorldNPC: STPStateComponent初始化失败, 没有UnitRotateComponent", ELogModule.WorldNpc);
		}
		m_HasReachedSTPPos = false;
	}

	protected override void OnDispose()
	{
		InvalidateAnimGroupLoad();
		m_WorldUnitAnimComp = null;
		m_IsInSpecialIdle = false;
		m_IsSitting = false;
		m_IsRotationDirSet = false;
		m_IsPrecisePositionInterpolating = false;
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		if (m_STPSet)
		{
			UpdateForPrecisePositionInterpolation(deltaTime);
			if (m_IsReady2Update)
			{
				m_Timer += deltaTime;
				CheckSTPAnimationGroupComplete();
			}
		}
	}

	public void StartSTPState(int stpId, float stateDuration, IReadOnlyList<CommonActionDataBase> actionDataList, bool isRandomAction, Action onSTPStateComplete)
	{
		m_STPId = stpId;
		InvalidateAnimGroupLoad();
		m_STPAnimDataList = AzurCollectionPool<List<STPAnimData>, STPAnimData>.Get();
		for (int i = 0; i < actionDataList.Count; i++)
		{
			if (!(actionDataList.get_Item(i) is EntityPlayAnimationActionData entityPlayAnimationActionData))
			{
				MJLog.LogError("NPC设置STP数据失败, actionData并非<EntityPlayAnimationActionData>, 不支持的类型", ELogModule.WorldNpc);
				continue;
			}
			m_STPAnimDataList.Add(new STPAnimData
			{
				AnimName = entityPlayAnimationActionData.animName,
				WaitTime = entityPlayAnimationActionData.defaultWaitTime,
				WeaponId = entityPlayAnimationActionData.weaponeId
			});
		}
		m_StateDuration = ((stateDuration == 0f) ? float.MaxValue : stateDuration);
		m_IsRandomPlay = isRandomAction;
		m_OnSTPStateComplete = onSTPStateComplete;
		m_STPSet = true;
		m_IsReady2Update = false;
		m_Timer = 0f;
		m_OnSTPStateStart?.Invoke(m_STPId);
		if (m_NpcUnit.PropertyVariable.GetRuntimeValue<bool>("isFirstSpecialSTP", out var value) & value)
		{
			PreFirstSpecialIdleIn();
			OnSpecialIdleInComplete(success: true);
		}
		else if (!CheckNeedLoadSTPAnimGroupAsset(stpId, isInSTPState: true))
		{
			CheckSpecialIdleIn();
		}
	}

	public void TryStopSTPState()
	{
		if (m_STPId == 0)
		{
			m_NpcUnit.PropertyVariable.SetRuntimeData("isInSTPState", value: false);
			return;
		}
		m_StateDuration = 0f;
		if (m_IsLoadingAnimGroup && m_IsLoadingSTPAnimGroup)
		{
			InvalidateAnimGroupLoad();
			CheckSpecialIdleOut();
		}
		else if (m_CurAnimHandlerId != 0)
		{
			m_HasRequestedAnimStop = true;
			m_WorldUnitAnimComp.StopWorldAnimation(m_CurAnimHandlerId);
		}
	}

	private void StopSTPState(bool needInvokeCB = true)
	{
		InvalidateAnimGroupLoad();
		if (m_STPId != 0)
		{
			m_NpcUnit.PropertyVariable.SetRuntimeData("isInSTPState", value: false);
			if (m_CurAnimHandlerId != 0)
			{
				m_WorldUnitAnimComp.StopWorldAnimation(m_CurAnimHandlerId);
			}
			if (needInvokeCB)
			{
				m_OnSTPStateComplete?.Invoke();
			}
			m_OnSTPStateComplete = null;
			m_STPSet = false;
			m_STPId = 0;
			if (m_STPAnimDataList != null)
			{
				AzurCollectionPool<List<STPAnimData>, STPAnimData>.Release(m_STPAnimDataList);
			}
			m_STPAnimDataList = null;
			m_IsRandomPlay = false;
			m_StateDuration = 0f;
			m_IsReady2Update = false;
			m_CurAnimIndex = -1;
			m_CurAnimHandlerId = 0;
			m_IsPrecisePositionInterpolating = false;
			m_PrecisePositionInterpolationTime = 0f;
			if (needInvokeCB)
			{
				CheckRotationAfterSTP();
			}
		}
	}

	public void ResetForTimeSkip()
	{
		m_ExternalOnSpecialIdleOut = null;
		StopSTPState(needInvokeCB: false);
		m_HasReachedSTPPos = false;
		m_IsRotationDirSet = false;
		m_IsPrecisePositionInterpolating = false;
		m_HasRequestedAnimStop = false;
		m_Timer = 0f;
		SetIsSitting(isSitting: false);
		SetIsSpecialIdle(isSpecialIdle: false);
		m_NpcUnit.PropertyVariable.SetRuntimeData("isFirstSpecialSTP", value: false);
		m_NpcUnit.PropertyVariable.SetRuntimeData("isInSTPState", value: false);
		m_NpcUnit.PropertyVariable.SetRuntimeData("STPID", 0);
		m_NpcUnit.PropertyVariable.SetRuntimeData("ActionPassTime", 0);
	}

	private bool CheckSTPStateComplete()
	{
		return m_Timer >= m_StateDuration;
	}

	public void SetReachSTPPos(bool hasReached)
	{
		m_HasReachedSTPPos = hasReached;
	}

	private void StartAnim()
	{
		m_CurAnimIndex = -1;
		m_IsReady2Update = true;
		m_Timer = 0f;
		NextAnim();
	}

	private void NextAnim()
	{
		m_HasRequestedAnimStop = false;
		if (m_IsRandomPlay)
		{
			m_CurAnimIndex = UnityEngine.Random.Range(0, m_STPAnimDataList.Count);
		}
		else
		{
			m_CurAnimIndex = (m_CurAnimIndex + 1) % m_STPAnimDataList.Count;
		}
		if (m_OnSTPAnimationComplete == null)
		{
			m_OnSTPAnimationComplete = OnSTPAnimationComplete;
		}
		STPAnimData sTPAnimData = m_STPAnimDataList.get_Item(m_CurAnimIndex);
		string animName = sTPAnimData.AnimName;
		int weaponId = sTPAnimData.WeaponId;
		float waitTime = sTPAnimData.WaitTime;
		EWorldNpcInstanceType npcInstanceType = m_NpcUnit.NpcInstanceType;
		if (sTPAnimData.WeaponId != 0 && npcInstanceType == EWorldNpcInstanceType.VAT)
		{
			animName = "Idle";
			weaponId = 0;
			waitTime = 5f;
		}
		m_CurAnimHandlerId = m_WorldUnitAnimComp.PlayWorldAnimation(animName, waitTime, m_OnSTPAnimationComplete, weaponId);
	}

	private void OnSTPAnimationComplete(bool success)
	{
		m_CurAnimHandlerId = 0;
	}

	private void CheckSTPAnimationGroupComplete()
	{
		if (m_CurAnimHandlerId != 0)
		{
			if (!m_HasRequestedAnimStop && CheckSTPStateComplete() && m_STPAnimDataList.get_Item(m_CurAnimIndex).WaitTime <= 0f)
			{
				m_HasRequestedAnimStop = true;
				m_WorldUnitAnimComp.StopWorldAnimation(m_CurAnimHandlerId);
			}
		}
		else if (CheckSTPStateComplete())
		{
			CheckSpecialIdleOut();
		}
		else
		{
			NextAnim();
		}
	}

	private void PreFirstSpecialIdleIn()
	{
		if (m_STPAnimDataList == null || m_STPAnimDataList.Count == 0)
		{
			return;
		}
		STPAnimData sTPAnimData = m_STPAnimDataList.get_Item(0);
		bool flag = sTPAnimData.AnimName == "sp_idle_sit";
		if (!flag)
		{
			if (!AzurWorld.STPMgr.TryGetSpecialIdleInAnimName(sTPAnimData.AnimName, out var idleAnimName))
			{
				return;
			}
			flag = idleAnimName.Contains("_sit_");
		}
		if (flag)
		{
			if (TryGetCurrentSTPUnitInternal(out var stpUnit))
			{
				m_SceneComponent.TrySetPosition(stpUnit.Position);
			}
			SetIsSitting(isSitting: true);
		}
	}

	private void CheckSpecialIdleIn()
	{
		if (m_STPAnimDataList == null || m_STPAnimDataList.Count == 0)
		{
			return;
		}
		STPAnimData sTPAnimData = m_STPAnimDataList.get_Item(0);
		if (sTPAnimData.AnimName == "sp_idle_sit")
		{
			SetIsSitting(isSitting: true);
			if (TryGetCurrentSTPUnitInternal(out var stpUnit))
			{
				m_SceneComponent.TrySetPosition(stpUnit.Position);
			}
		}
		if (!AzurWorld.STPMgr.TryGetSpecialIdleInAnimName(sTPAnimData.AnimName, out var idleAnimName))
		{
			OnSpecialIdleInComplete(success: true);
			return;
		}
		if (idleAnimName.Contains("_sit_") && TryGetCurrentSTPUnitInternal(out var stpUnit2))
		{
			m_SceneComponent.TrySetPosition(stpUnit2.Position);
			SetIsSitting(isSitting: true);
			CheckSpecialIdleInPrecisePosition();
		}
		AzurWorld.STPMgr.TryGetSpecialIdleAnimName(sTPAnimData.AnimName, out var idleAnimName2);
		m_WorldUnitAnimComp.SetCurrentIdle(idleAnimName2);
		if (m_OnSpecialIdleInComplete == null)
		{
			m_OnSpecialIdleInComplete = OnSpecialIdleInComplete;
		}
		m_WorldUnitAnimComp.PlayWorldAnimation(idleAnimName, 0f, m_OnSpecialIdleInComplete);
		SetIsSpecialIdle(isSpecialIdle: true);
	}

	private void CheckSpecialIdleOut()
	{
		m_IsReady2Update = false;
		if (!m_IsInSpecialIdle)
		{
			OnSpecialIdleOutComplete(success: true);
			return;
		}
		STPAnimData sTPAnimData = m_STPAnimDataList.get_Item(0);
		AzurWorld.STPMgr.TryGetSpecialIdleOutAnimName(sTPAnimData.AnimName, out var idleAnimName);
		m_WorldUnitAnimComp.SetCurrentIdle("Idle");
		if (m_OnSpecialIdleOutComplete == null)
		{
			m_OnSpecialIdleOutComplete = OnSpecialIdleOutComplete;
		}
		m_WorldUnitAnimComp.PlayWorldAnimation(idleAnimName, 0f, m_OnSpecialIdleOutComplete);
		CheckSpecialIdleOutPrecisePosition();
	}

	public void CheckSpecialIdleOut(Action onSpecialIdleOut)
	{
		m_ExternalOnSpecialIdleOut = onSpecialIdleOut;
		CheckSpecialIdleOut();
	}

	private void OnSpecialIdleInComplete(bool success)
	{
		StartAnim();
	}

	private void OnSpecialIdleOutComplete(bool success)
	{
		ForcePrecisePositionInterpolationComplete();
		SetIsSitting(isSitting: false);
		SetIsSpecialIdle(isSpecialIdle: false);
		if (!CheckNeedLoadSTPAnimGroupAsset(0, isInSTPState: false))
		{
			InternalSTPStateComplete();
		}
	}

	private void InternalSTPStateComplete()
	{
		StopSTPState();
		m_ExternalOnSpecialIdleOut?.Invoke();
		m_ExternalOnSpecialIdleOut = null;
	}

	private void InvalidateAnimGroupLoad()
	{
		m_AnimGroupLoadVersion++;
		m_IsLoadingAnimGroup = false;
	}

	public bool CheckNeedLoadSTPAnimGroupAsset(int stpId, bool isInSTPState)
	{
		if (m_SceneComponent == null || m_SceneComponent.SceneViewType != ESceneViewType.WorldInstance)
		{
			return false;
		}
		if (!m_SceneComponent.GetInstance<VATInstance>(out var instance))
		{
			return false;
		}
		int requestVersion = ++m_AnimGroupLoadVersion;
		m_IsLoadingAnimGroup = true;
		m_IsLoadingSTPAnimGroup = isInSTPState;
		instance.EnsureAnimGroupAsset(stpId, (bool success) =>
		{
			if (requestVersion == m_AnimGroupLoadVersion)
			{
				m_IsLoadingAnimGroup = false;
				if (!success)
				{
					MJLog.LogError("NPC: {0} STP动画组加载失败，结束本次STP: {1}, AnimGroup: {2}", m_NpcUnit.WorldMapId, m_STPId, stpId, ELogModule.WorldNpc);
					InternalSTPStateComplete();
				}
				else if (isInSTPState)
				{
					CheckSpecialIdleIn();
				}
				else
				{
					InternalSTPStateComplete();
				}
			}
		});
		return true;
	}

	public void OnSwitchViewType(EWorldNpcInstanceType instanceType)
	{
		if (instanceType == EWorldNpcInstanceType.Entity && m_IsLoadingAnimGroup)
		{
			bool isLoadingSTPAnimGroup = m_IsLoadingSTPAnimGroup;
			InvalidateAnimGroupLoad();
			if (isLoadingSTPAnimGroup && m_StateDuration > 0f)
			{
				CheckSpecialIdleIn();
			}
			else
			{
				InternalSTPStateComplete();
			}
		}
	}

	public void AddOnSTPStateStartListener(Action<int> cb)
	{
		m_OnSTPStateStart += cb;
	}

	public void RemoveOnSTPStateStartListener(Action<int> cb)
	{
		m_OnSTPStateStart -= cb;
	}

	private void SetIsSpecialIdle(bool isSpecialIdle)
	{
		m_IsInSpecialIdle = isSpecialIdle;
		if (m_SceneComponent.GetInstance<NpcEntity>(out var instance))
		{
			instance.worldData.SetIsSTPSpecialIdle(isSpecialIdle);
		}
	}

	public void PrepareFirstSpecialIdleSitting(string animName)
	{
		bool flag = animName == "sp_idle_sit";
		if (!flag && AzurWorld.STPMgr.TryGetSpecialIdleInAnimName(animName, out var idleAnimName))
		{
			flag = idleAnimName.Contains("_sit_");
		}
		if (flag)
		{
			SetIsSitting(isSitting: true);
		}
	}

	private void SetIsSitting(bool isSitting)
	{
		bool flag = m_IsSitting != isSitting;
		m_IsSitting = isSitting;
		if (m_SceneComponent.GetInstance<NpcEntity>(out var instance))
		{
			instance.worldData.SetIsSTPSitting(isSitting);
		}
		if (flag)
		{
			TagAbilityComponent.ModuleToUnitTagAbilityChange args = new TagAbilityComponent.ModuleToUnitTagAbilityChange
			{
				abilityPath = "unstoppablestp",
				module = TagAbilityComponent.ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Stp
			};
			if (isSitting)
			{
				m_NpcUnit.ModuleAddTagAbility(in args);
			}
			else
			{
				m_NpcUnit.ModuleRemoveTagAbility(in args);
			}
		}
	}

	public void SetRotationDir(Vector3 dir)
	{
		m_IsRotationDirSet = true;
		m_RotationDir = dir;
	}

	private void CheckRotationAfterSTP()
	{
		if (m_IsRotationDirSet && m_SceneComponent != null && m_SceneComponent.GetInstance<NpcEntity>(out var _))
		{
			m_UnitRotateComp.StartRotate(Quaternion.LookRotation(m_RotationDir), 180f);
			m_IsRotationDirSet = false;
		}
	}

	private void CheckSpecialIdleInPrecisePosition()
	{
		if (TryGetCurrentSTPUnitInternal(out var stpUnit) && (bool)stpUnit.STPAsset && stpUnit.STPAsset.useSpecialPrecisePosition)
		{
			Vector3 specialPrecisePosition = stpUnit.STPAsset.specialPrecisePosition;
			float specialPreciseTransitionTime = stpUnit.STPAsset.specialPreciseTransitionTime;
			if (!m_SceneComponent.TryGetCurrentPos(out var pos))
			{
				pos = stpUnit.Position;
			}
			if (specialPreciseTransitionTime <= 0f)
			{
				m_IsPrecisePositionInterpolating = false;
				m_PrecisePositionInterpolationTime = 0f;
				m_SceneComponent.TrySetPosition(specialPrecisePosition);
			}
			else
			{
				m_PrecisePositionInterpolationStartPos = pos;
				m_PrecisePositionInterpolationTargetPos = specialPrecisePosition;
				m_PrecisePositionInterpolationDuration = specialPreciseTransitionTime;
				m_PrecisePositionInterpolationTime = 0f;
				m_IsPrecisePositionInterpolating = true;
			}
		}
	}

	private void CheckSpecialIdleOutPrecisePosition()
	{
		if (TryGetCurrentSTPUnitInternal(out var stpUnit) && (bool)stpUnit.STPAsset && stpUnit.STPAsset.useSpecialPrecisePosition)
		{
			Vector3 position = stpUnit.Position;
			float specialPreciseTransitionTime = stpUnit.STPAsset.specialPreciseTransitionTime;
			if (!m_SceneComponent.TryGetCurrentPos(out var pos))
			{
				pos = position;
			}
			if (specialPreciseTransitionTime <= 0f)
			{
				m_IsPrecisePositionInterpolating = false;
				m_PrecisePositionInterpolationTime = 0f;
				m_SceneComponent.TrySetPosition(position);
			}
			else
			{
				m_PrecisePositionInterpolationStartPos = pos;
				m_PrecisePositionInterpolationTargetPos = position;
				m_PrecisePositionInterpolationDuration = specialPreciseTransitionTime;
				m_PrecisePositionInterpolationTime = 0f;
				m_IsPrecisePositionInterpolating = true;
			}
		}
	}

	private void UpdateForPrecisePositionInterpolation(float deltaTime)
	{
		if (m_IsPrecisePositionInterpolating)
		{
			m_PrecisePositionInterpolationTime += deltaTime;
			float num = ((m_PrecisePositionInterpolationDuration <= 0f) ? 1f : Mathf.Clamp01(m_PrecisePositionInterpolationTime / m_PrecisePositionInterpolationDuration));
			Vector3 pos = Vector3.Lerp(m_PrecisePositionInterpolationStartPos, m_PrecisePositionInterpolationTargetPos, num);
			m_SceneComponent.TrySetPosition(pos);
			if (!(num < 1f))
			{
				m_SceneComponent.TrySetPosition(m_PrecisePositionInterpolationTargetPos);
				m_IsPrecisePositionInterpolating = false;
				m_PrecisePositionInterpolationTime = 0f;
			}
		}
	}

	private void ForcePrecisePositionInterpolationComplete()
	{
		if (m_IsPrecisePositionInterpolating)
		{
			m_IsPrecisePositionInterpolating = false;
			m_PrecisePositionInterpolationTime = 0f;
			m_SceneComponent.TrySetPosition(m_PrecisePositionInterpolationTargetPos);
		}
	}

	public void OnPreWorldUnitViewCreate()
	{
	}

	public void OnPostWorldUnitViewCreate()
	{
	}

	public void OnPreWorldUnitViewDestroy()
	{
		if (m_STPId != 0 && TryGetCurrentSTPUnitInternal(out var stpUnit))
		{
			stpUnit.ClearLastTriggerTimeForWorldUnit(m_NpcUnit.id);
		}
		StopSTPState(needInvokeCB: false);
	}

	public void OnPostWorldUnitViewDestroy()
	{
	}

	private bool TryGetCurrentSTPUnitInternal(out STPUnit stpUnit)
	{
		stpUnit = null;
		if (m_STPId == 0)
		{
			return false;
		}
		stpUnit = AzurWorld.STPMgr.GetSTPUnit(m_STPId);
		return stpUnit != null;
	}

	UnitUpdateBucketConfig IUnitBaseUpdate<IUnitComponentWorldUpdate>.GetUpdateBucketConfig()
	{
		return UnitUpdateBucketConfig.CreateRoundRobin(8, accumulateDeltaTimePerElement: true, shouldCheckDirty: false, accumulateDeltaTimeWhenLodSkipped: true);
	}

	void IUnitBaseUpdate<IUnitComponentWorldUpdate>.Update(in UpdateContext context)
	{
		OnWorldUpdate(context.deltaTime);
	}
}
