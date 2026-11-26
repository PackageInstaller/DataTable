using System;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.WorldElapse;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WeakBreakPerformance
{
	private const string s_vfx_central_name = "vfx_hit";

	private EntityHandle m_entityHandle;

	private bool resetAirMoveType;

	private MaterialPropertyBlock m_materialPropertyBlock;

	private Vector2 m_vfxCentralPos = Vector2.zero;

	private Transform m_vfxCentralTransform;

	private EffectPool.EffectHandleRef m_breakEffect;

	private EffectPool.EffectHandleRef breakOutlineEffect;

	public Action onInjectElement;

	public Action onReleaseElement;

	private AliveEntity m_entity => m_entityHandle?.GetEntity<AliveEntity>();

	public void Initialize(EntityHandle entity)
	{
		m_entityHandle = entity;
		resetAirMoveType = false;
		DriveManager.AddDrive(EExternalDrive.HideBreakEffect, OnHideBreakEffect);
	}

	public void OnEnterState(EWeakBreakState state, WeakBreakStateMachine.EStateChangeSource source)
	{
		switch (state)
		{
		case EWeakBreakState.WeakBreaking:
		case EWeakBreakState.LittleWeakBreaking:
			WeakBreaking(state);
			if (CanBreakEffect())
			{
				WeakBreakCamera();
				WeakBreakNotice(state);
				WeakBreakEffect(state);
			}
			break;
		case EWeakBreakState.WeakBreakEnding:
		case EWeakBreakState.LittleWeakBreakEnding:
			WeakBreakEnding();
			break;
		case EWeakBreakState.None:
			WeakBreakEnd();
			if (source == WeakBreakStateMachine.EStateChangeSource.Local && m_entity.state.GetCurrentStateType() == EFsmStateType.WeakBreak)
			{
				m_entity.state.SetTrigger(m_entity.state.globalData.Idle);
			}
			break;
		}
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type != ETransmitType.EffectChangeActive)
		{
			return;
		}
		EffectChangeActiveArgs effectChangeActiveArgs = args as EffectChangeActiveArgs;
		if (effectChangeActiveArgs.isHide)
		{
			if ((effectChangeActiveArgs.hideType == EEffectHiddenType.KiBoCatch || effectChangeActiveArgs.hideType == EEffectHiddenType.SkillHidden) && breakOutlineEffect.IsValid() && breakOutlineEffect.effectHandle.IsDone)
			{
				breakOutlineEffect.effectHandle.effectGo?.SetLayer(Macro.hiddenLayer);
				breakOutlineEffect.effectHandle.effectGo?.StarLinkFxHidden();
			}
			if ((effectChangeActiveArgs.hideType == EEffectHiddenType.EffectFxVisibleHidden || effectChangeActiveArgs.hideType == EEffectHiddenType.EffectFxExceptTimelineHidden) && m_breakEffect.IsValid() && m_breakEffect.effectHandle.IsDone)
			{
				m_breakEffect.effectHandle.effectGo?.SetLayer(Macro.hiddenLayer);
			}
		}
		else
		{
			if ((effectChangeActiveArgs.hideType == EEffectHiddenType.KiBoCatch || effectChangeActiveArgs.hideType == EEffectHiddenType.SkillHidden) && breakOutlineEffect.IsValid() && breakOutlineEffect.effectHandle.IsDone)
			{
				breakOutlineEffect.effectHandle.effectGo?.ResetLayer();
				breakOutlineEffect.effectHandle.effectGo?.StarLinkFxShow();
			}
			if ((effectChangeActiveArgs.hideType == EEffectHiddenType.EffectFxVisibleHidden || effectChangeActiveArgs.hideType == EEffectHiddenType.EffectFxExceptTimelineHidden) && m_breakEffect.IsValid() && m_breakEffect.effectHandle.IsDone)
			{
				m_breakEffect.effectHandle.effectGo?.ResetLayer();
			}
		}
	}

	public void OnExitBattle()
	{
		m_entity.state.SetPose(EFsmPoseType.Default);
		m_entity.data.animator.SetBool(AnimParamHash.Breaking, value: false);
		m_entity.state.SetBool(m_entity.state.globalData.Breaking, v: false);
		if (m_entity.state.GetCurrentStateType() == EFsmStateType.WeakBreak)
		{
			m_entity.state.SetTrigger(m_entity.state.globalData.Idle);
		}
		DestroyBreakOutline();
	}

	private void WeakBreaking(EWeakBreakState state)
	{
		m_entity.state.SetBool(m_entity.state.globalData.Breaking, v: true);
		m_entity.data.animator.SetBool(AnimParamHash.Breaking, value: true);
		if (m_entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
		{
			resetAirMoveType = true;
			m_entity.characterMovement.constrainToGround = true;
			if (!m_entity.data.controlProperty.useGravity)
			{
				m_entity.data.controlProperty.SetCanUseGravity(canUseGravity: true);
			}
			if (m_entity.data.controlProperty.CanGround)
			{
				m_entity.data.controlProperty.currentMoveType = ControlProperty.EMoveType.Ground;
				m_entity.state.SetInteger(m_entity.state.globalData.CurrentMoveType, 1);
				m_entity.data.animator.SetInteger(AnimParamHash.CurrentMoveType, 1);
			}
		}
		CreateBreakOutline(state);
	}

	private void WeakBreakEnding()
	{
		if (resetAirMoveType)
		{
			m_entity.data.controlProperty.currentMoveType = ControlProperty.EMoveType.Air;
			m_entity.state.SetInteger(m_entity.state.globalData.CurrentMoveType, 2);
			m_entity.data.animator.SetInteger(AnimParamHash.CurrentMoveType, 2);
			resetAirMoveType = false;
		}
		m_entity.state.SetPose(EFsmPoseType.Default);
		m_entity.data.animator.SetBool(AnimParamHash.Breaking, value: false);
		m_entity.state.SetBool(m_entity.state.globalData.Breaking, v: false);
		using ExitWeakStateTransmitArgs args = ClassManager.Get<ExitWeakStateTransmitArgs>();
		m_entity.Transmit(ETransmitType.ExitBreakState, args);
		DestroyBreakOutline();
	}

	private void WeakBreakEnd()
	{
		DestroyBreakOutline();
	}

	private bool CanBreakEffect()
	{
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			if (KiboDuelAPI.IsInKiBoDuel())
			{
				return true;
			}
			Entity entity = EntityManager.ControllingHeroEntity?.entity;
			if (entity != null && entity.data.lockTarget != null)
			{
				return entity.data.lockTarget.entity.data.entityId == m_entity.data.entityId;
			}
			return false;
		}
		return true;
	}

	private bool IsBoss()
	{
		if (m_entity is MonsterEntity monsterEntity)
		{
			return monsterEntity.data.monsterType == EMonsterType.BOSS;
		}
		if (m_entity is KiBoBossEntity kiBoBossEntity)
		{
			return kiBoBossEntity.data.config.enemyType == 1;
		}
		return false;
	}

	private bool CanNotice()
	{
		if (m_entity is MonsterEntity monsterEntity)
		{
			return monsterEntity.data.config.isCanBreak;
		}
		if (m_entity is KiBoBossEntity kiBoBossEntity)
		{
			return kiBoBossEntity.data.config.isCanBreak;
		}
		return false;
	}

	private void WeakBreakCamera()
	{
		if (!IsBoss())
		{
			return;
		}
		if (CameraManager.IsCurrentCamera(ECameraType.LookAt))
		{
			LookAtCameraTacticsManager lookAtCamera = CameraManager.GetTactics(ECameraType.LookAt) as LookAtCameraTacticsManager;
			lookAtCamera.cameraPriorityType = ECameraPriorityType.BreakCamera;
			lookAtCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EFOV, isAbsolute: true, lookAtCamera.DefaultFOV + BattleConfigManager.Data.breakFOV, BattleConfigManager.Data.breakFadeInCurve, (float)BattleConfigManager.Data.breakFadeInTime * 0.001f, unscaleTime: false);
			TimerMgr.instance.Once((float d) =>
			{
				if (CameraManager.IsCurrentCamera(ECameraType.LookAt))
				{
					NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.LookAt);
					tactics.cameraPriorityType = tactics.DefaultCameraPriorityType;
					tactics.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EFOV, isAbsolute: true, lookAtCamera.DefaultFOV, BattleConfigManager.Data.breakFadeOutCurve, (float)BattleConfigManager.Data.breakFadeOutTime * 0.001f, unscaleTime: false);
				}
			}, (float)BattleConfigManager.Data.breakRemainTime * 0.001f);
		}
		else if (!CameraManager.breakFinalIgnore)
		{
			AzurWorld.WorldElapseMgr.CommonCameraScale(cameraScale: true, ETimePauseTypeFlag.EE3CMode);
			BreakCameraTacticsManager breakCamera = CameraManager.CreateTactics<BreakCameraTacticsManager>(ECameraType.Break);
			breakCamera.SetEnabled(isEnable: true);
			breakCamera.LockEntity(m_entity.data.entityId);
			TimerMgr.instance.Once((float d) =>
			{
				AzurWorld.WorldElapseMgr.CommonCameraScale(cameraScale: false, ETimePauseTypeFlag.EE3CMode);
				breakCamera.SetEnabled(isEnable: false);
			}, (float)BattleConfigManager.Data.breakRemainTime * 0.001f);
		}
	}

	private void WeakBreakNotice(EWeakBreakState state)
	{
		if (!CanNotice() || state == EWeakBreakState.LittleWeakBreaking)
		{
			return;
		}
		if (IsBoss())
		{
			WeakBreakNoticeArgs weakBreakNoticeArgs = ClassManager.Get<WeakBreakNoticeArgs>();
			weakBreakNoticeArgs.monsterType = 1;
			weakBreakNoticeArgs.entityId = m_entity.data.entityId;
			EntityManager.MainPlayer.entity.DispatchUIEvent(EUIEventType.WeakBreakNotice, weakBreakNoticeArgs);
			return;
		}
		Vector3 bindPointInScreenPos = GetBindPointInScreenPos("vfx_hit", m_entity, out var result);
		if (result)
		{
			WeakBreakNoticeArgs weakBreakNoticeArgs2 = ClassManager.Get<WeakBreakNoticeArgs>();
			weakBreakNoticeArgs2.monsterType = 2;
			weakBreakNoticeArgs2.entityId = m_entity.data.entityId;
			m_vfxCentralPos = bindPointInScreenPos;
			weakBreakNoticeArgs2.vfxCentralPosX = bindPointInScreenPos.x;
			weakBreakNoticeArgs2.vfxCentralPosY = bindPointInScreenPos.y;
			EntityManager.MainPlayer.entity.DispatchUIEvent(EUIEventType.WeakBreakNotice, weakBreakNoticeArgs2);
		}
	}

	private Vector3 GetBindPointInScreenPos(string bindPointName, AliveEntity entity, out bool result)
	{
		result = false;
		if (entity.model == null)
		{
			return Vector3.zero;
		}
		Transform transform = entity.model.GetTransform(bindPointName);
		if (transform != null && CameraManager.uiCamera != null)
		{
			m_vfxCentralTransform = transform;
			Vector3 vector = CameraManager.mainCamera.WorldToViewportPoint(transform.position);
			if (vector.x > 0f && vector.x < 1f && vector.y > 0f && vector.y < 1f && vector.z > 0f)
			{
				result = true;
				return RectTransformUtility.WorldToScreenPoint(CameraManager.mainCamera, transform.position);
			}
		}
		return Vector3.zero;
	}

	private void OnHideBreakEffect(BaseDriveArgs obj)
	{
		HideBreakEffectArgs hideBreakEffectArgs = obj as HideBreakEffectArgs;
		if (!m_breakEffect.IsValid())
		{
			return;
		}
		if (m_breakEffect.effectHandle.IsDone)
		{
			IEffect effectGo = m_breakEffect.effectHandle.effectGo;
			if (hideBreakEffectArgs.hideBerak)
			{
				effectGo.SetLayer(13);
			}
			else
			{
				effectGo.SetLayer(6);
			}
		}
		else if (hideBreakEffectArgs.hideBerak)
		{
			m_breakEffect.effectHandle.SetLayerOnComplete(13);
		}
		else
		{
			m_breakEffect.effectHandle.SetLayerOnComplete(6);
		}
	}

	private void WeakBreakEffect(EWeakBreakState state)
	{
		EMonsterType monsterType = EMonsterType.BOSS;
		if (m_entity is MonsterEntity monsterEntity)
		{
			monsterType = monsterEntity.data.monsterType;
		}
		else if (m_entity is KiBoMonsterEntity kiBoMonsterEntity)
		{
			monsterType = (EMonsterType)kiBoMonsterEntity.data.config.enemyType;
		}
		int remainTime = ((monsterType == EMonsterType.BOSS) ? BattleConfigManager.Data.breakCameraEffectRemainTime : BattleConfigManager.Data.breakEliteCameraEffectRemainTime);
		string text = ((monsterType == EMonsterType.BOSS) ? BattleConfigManager.Data.breakCameraEffect : BattleConfigManager.Data.breakEliteCameraEffect);
		switch (state)
		{
		case EWeakBreakState.WeakBreaking:
			if (!string.IsNullOrEmpty(text))
			{
				if (m_breakEffect.IsValid())
				{
					EffectManager.FreeEffectHandleRef(m_breakEffect, -1);
				}
				m_breakEffect = EffectManager.GetEffectHandleRef(text, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect effect, EffectPool.EffectHandleRef effectRef) =>
				{
					if (effect != null)
					{
						effect.Play();
						effect.transform.SetParent(CameraManager.mainCamera.transform);
						effect.transform.localPosition = Vector3.zero;
						effect.transform.localRotation = Quaternion.identity;
						((EffectControl)effect).autoSimulate = true;
						if (monsterType != EMonsterType.BOSS)
						{
							m_materialPropertyBlock = new MaterialPropertyBlock();
							EffectUtility.SetScreenSpaceUV(m_materialPropertyBlock, m_vfxCentralPos);
							effect.SetMaterialBlock(m_materialPropertyBlock);
						}
						EffectManager.FreeEffectHandleRef(effectRef, remainTime);
					}
				});
				if (m_breakEffect.IsValid())
				{
					CameraManager.SetHaveCameraEffect(haveCameraEffect: true);
					m_breakEffect.effectHandle.RegisterFree((int handleIndex) =>
					{
						CameraManager.SetHaveCameraEffect(haveCameraEffect: false);
						m_breakEffect = default;
					});
				}
			}
			if (monsterType != EMonsterType.BOSS && !string.IsNullOrEmpty(BattleConfigManager.Data.breakEliteMonsterEffect))
			{
				if (m_breakEffect.IsValid())
				{
					EffectManager.FreeEffectHandleRef(m_breakEffect, -1);
				}
				m_breakEffect = EffectManager.GetEffectHandleRef(BattleConfigManager.Data.breakEliteMonsterEffect, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect effectGo, EffectPool.EffectHandleRef effectRef) =>
				{
					effectGo.transform.SetParent(m_vfxCentralTransform);
					effectGo.transform.localPosition = Vector3.zero;
					effectGo.transform.localRotation = Quaternion.identity;
					effectGo.transform.localScale = BattleConfigManager.Data.breakEliteMonsterEffectScale;
					effectGo.Play();
					EffectManager.FreeEffectHandleRef(effectRef, remainTime);
				});
			}
			break;
		case EWeakBreakState.LittleWeakBreaking:
			if (!string.IsNullOrEmpty(BattleConfigManager.Data.breakEliteMonsterEffect))
			{
				if (m_breakEffect.IsValid())
				{
					EffectManager.FreeEffectHandleRef(m_breakEffect, -1);
				}
				m_breakEffect = EffectManager.GetEffectHandleRef(BattleConfigManager.Data.breakEliteMonsterEffect, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect effectGo, EffectPool.EffectHandleRef effectRef) =>
				{
					effectGo.transform.SetParent(m_vfxCentralTransform);
					effectGo.transform.localPosition = Vector3.zero;
					effectGo.transform.localRotation = Quaternion.identity;
					effectGo.transform.localScale = BattleConfigManager.Data.breakEliteMonsterEffectScale;
					effectGo.Play();
					EffectManager.FreeEffectHandleRef(effectRef, remainTime);
				});
			}
			break;
		}
	}

	private void DestroyBreakOutline()
	{
		if (breakOutlineEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(breakOutlineEffect, -1);
			breakOutlineEffect = default;
		}
		if (m_breakEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_breakEffect, -1);
			m_breakEffect = default;
		}
		onReleaseElement?.Invoke();
	}

	private void CreateBreakOutline(EWeakBreakState state)
	{
		DestroyBreakOutline();
		if (m_entity.data.isMainControl && state != EWeakBreakState.LittleWeakBreaking)
		{
			onInjectElement?.Invoke();
		}
		if (!string.IsNullOrEmpty(BattleConfigManager.Data.breakOutlineEffect))
		{
			breakOutlineEffect = EffectManager.GetEffectHandleRef(BattleConfigManager.Data.breakOutlineEffect, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect go, EffectPool.EffectHandleRef effectRef) =>
			{
				go.Bind(m_entity.model, m_entity.transform.GetRawTransform(), Vector3.zero, EEffectBindType.Local, EEffectScaleType.Local, -1, Quaternion.identity, Vector3.one, m_entity.data.campType, m_entity.data.entityType, effectRef);
				go.Play();
			});
		}
	}

	public void Destroy()
	{
		DriveManager.RemoveDrive(EExternalDrive.HideBreakEffect, OnHideBreakEffect);
		DestroyBreakOutline();
		m_entityHandle = null;
	}
}
