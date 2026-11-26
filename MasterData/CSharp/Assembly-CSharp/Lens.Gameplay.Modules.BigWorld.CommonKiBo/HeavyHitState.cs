using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class HeavyHitState : BaseState
{
	private bool hasLeave;

	private AnimationCurve m_distanceCurve;

	private float m_currentTime;

	private float m_lastTime;

	private Vector3 m_dir;

	private Vector3 m_velocity;

	private bool resetEvade;

	private float m_hitCompleteTime;

	private bool m_hitIgnoreTimeScale;

	private bool breakHitCurve;

	private Transform m_hips;

	private float m_offset;

	private float m_clipLenghth;

	private float randomRatio;

	private float m_duration;

	private bool m_isPreRemote;

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		breakHitCurve = entity.data.characterControlProperty.breakHitCurveAffectUnits.Contains(entity.data.unitConfig.id);
	}

	public override void OnUpdate()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (!entity.data.isMainControl)
		{
			return;
		}
		m_currentTime += blackBoard.deltaTime;
		if (entity.data.entityType == EEntityType.Hero)
		{
			if (m_currentTime >= BattleConfigManager.Data.heavyHitProtectedTime)
			{
				OnLeave();
			}
			if (m_currentTime >= BattleConfigManager.Data.heavyHitEvadeProtectedTime)
			{
				SetReceiveDodge();
			}
		}
		m_velocity = CalcDesiredVelocity();
		m_lastTime = m_currentTime;
		if (time >= m_hitCompleteTime)
		{
			OnLeave();
		}
		if (!DebugCmdManager.blockDamagePerformance && entity.state.GetPose() == EFsmPoseType.Break)
		{
			float num = Mathf.Min(time / m_clipLenghth, 1f);
			m_offset = entity.data.characterControlProperty.kiboBreakHitCurve.Evaluate(num);
		}
	}

	protected override Vector3 CalcDesiredCurveVelocity()
	{
		Vector3 result = Vector3.zero;
		if (m_distanceCurve != null && m_currentTime <= m_duration)
		{
			float num = m_distanceCurve.Evaluate(m_currentTime);
			result = m_dir * (num - m_distanceCurve.Evaluate(m_lastTime)) / blackBoard.deltaTime;
			result *= randomRatio;
		}
		return result;
	}

	public override void OnFixedUpdate()
	{
	}

	public override void LateFixedUpdate()
	{
		if (m_entity.GetEntity<AliveEntity>().data.characterControlProperty.preRemoteEnableMovement)
		{
			OnLateFixedUpdate();
		}
		else
		{
			base.LateFixedUpdate();
		}
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Enter(IFsmArgs args)
	{
		HeavyHitStateArgs heavyHitStateArgs = blackBoard.heavyHitStateArgs;
		m_dir = heavyHitStateArgs.dir;
		m_hitIgnoreTimeScale = heavyHitStateArgs.hitIgnoreTimeScale;
		if (heavyHitStateArgs != null && heavyHitStateArgs.knockBackConfig != null)
		{
			m_distanceCurve = heavyHitStateArgs.knockBackConfig.distanceCurve;
		}
		hasLeave = false;
		resetEvade = false;
		m_isPreRemote = heavyHitStateArgs.isPreRemote;
		heavyHitStateArgs.isPreRemote = false;
		m_currentTime = 0f;
		m_lastTime = 0f;
		hasLeave = false;
		if (heavyHitStateArgs.knockBackConfig != null)
		{
			m_duration = heavyHitStateArgs.knockBackConfig.duration;
		}
		if (m_data.entityType == EEntityType.Hero)
		{
			m_hitCompleteTime = BattleConfigManager.Data.hitProtectedTime;
		}
		else
		{
			float? num = null;
			switch (m_entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType)
			{
			case ControlProperty.EMoveType.Ground:
				num = m_data.animator.GetStateLength("Hit_H");
				break;
			case ControlProperty.EMoveType.Air:
				num = m_data.animator.GetStateLength("Hit_H_Air");
				break;
			case ControlProperty.EMoveType.WaterSurface:
				num = m_data.animator.GetStateLength("Hit_H_Water");
				break;
			}
			if (num.HasValue)
			{
				m_hitCompleteTime = num.Value;
			}
			else
			{
				m_hitCompleteTime = heavyHitStateArgs.floatParam1;
			}
		}
		int index = Random.Range(0, BattleConfigManager.Data.hitDistanceRandomRatio.Count);
		randomRatio = BattleConfigManager.Data.hitDistanceRandomRatio.get_Item(index);
		base.Enter(heavyHitStateArgs);
	}

	public override void Leave(long toStateId)
	{
		OnLeave();
		if (resetEvade)
		{
			m_data.controlProperty.SetForceReceiveInput(EInputEventType.Dodge, b: false);
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.rootMotionController.FlushAccumulatedDeltas();
		if (breakHitCurve)
		{
			entity.data.RemoveFreshBonesCallBack(OnFreshBonesCallBack);
		}
		base.Leave(toStateId);
	}

	private void SetReceiveDodge()
	{
		if (!resetEvade)
		{
			m_data.controlProperty.SetForceReceiveInput(EInputEventType.Dodge, b: true);
			resetEvade = true;
		}
	}

	private void OnLeave()
	{
		if (!hasLeave)
		{
			ControlPropertyUtility.RemoveControlProperty(m_data, EControlElementType.HeavyHit);
			hasLeave = true;
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			if (m_hitIgnoreTimeScale)
			{
				TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: false, entity.data.entityId);
			}
			EnableMovement(enable: false);
			m_isPreRemote = false;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		breakHitCurve = false;
		m_distanceCurve = null;
		m_hips = null;
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		float num = entity.data.animator.GetFloat(AnimParamHash.MoveDirZ);
		if (!DebugCmdManager.blockDamagePerformance && num >= -0.01f && num <= 0.01f)
		{
			entity.data.animator.SetInteger(AnimParamHash.MoveStateEnum, 0);
		}
		float fixedTime = 0.01f;
		TDBattleHitAnim data = TDBaseTable<TDBattleHitAnimTable, TDBattleHitAnim, int>.GetData(entity.data.unitConfig.id);
		string currentStateName = entity.data.animator.GetCurrentStateName(0);
		bool flag = false;
		if (entity.data.controlProperty.GetWeakState() == EWeakBreakState.WeakBreaking)
		{
			switch (entity.data.controlProperty.currentMoveType)
			{
			case ControlProperty.EMoveType.Ground:
				flag = entity.data.animator.GetStateLength("Break_Start").HasValue && (double)entity.data.animator.GetStateLength("Break_Start").Value * entity.data.animator.GetCurrentStateNormalizedTime(0) < 0.001 * (double)BattleConfigManager.Data.continuousHitGap;
				if ((currentStateName == "Break_Start") & flag)
				{
					fixedTime = ((!(data == default(TDBattleHitAnim))) ? ((float)data.breakStartFrame * TimeManager.fixedDeltaTime) : ((float)BattleConfigManager.Data.continuousHitStartFrame * TimeManager.fixedDeltaTime));
				}
				if (currentStateName == "Break_Loop")
				{
					fixedTime = (float)data.breakLoopToStartFrame * TimeManager.fixedDeltaTime;
				}
				if (!DebugCmdManager.blockDamagePerformance)
				{
					entity.data.animator.PlayInFixedTime("Break_Start", -1, fixedTime);
				}
				break;
			case ControlProperty.EMoveType.Air:
				flag = entity.data.animator.GetStateLength("Break_Start_Air").HasValue && (double)entity.data.animator.GetStateLength("Break_Start_Air").Value * entity.data.animator.GetCurrentStateNormalizedTime(0) < 0.001 * (double)BattleConfigManager.Data.continuousHitGap;
				if ((currentStateName == "Break_Start_Air") & flag)
				{
					fixedTime = ((!(data == default(TDBattleHitAnim))) ? ((float)data.breakAirStartFrame * TimeManager.fixedDeltaTime) : ((float)BattleConfigManager.Data.continuousHitStartFrame * TimeManager.fixedDeltaTime));
				}
				if (currentStateName == "Break_Loop_Air")
				{
					fixedTime = (float)data.breakAirLoopToStartFrame * TimeManager.fixedDeltaTime;
				}
				if (!DebugCmdManager.blockDamagePerformance)
				{
					entity.data.animator.PlayInFixedTime("Break_Start_Air", -1, fixedTime);
				}
				break;
			case ControlProperty.EMoveType.WaterSurface:
				flag = entity.data.animator.GetStateLength("Break_Start_Water").HasValue && (double)entity.data.animator.GetStateLength("Break_Start_Water").Value * entity.data.animator.GetCurrentStateNormalizedTime(0) < 0.001 * (double)BattleConfigManager.Data.continuousHitGap;
				if ((currentStateName == "Break_Start_Water") & flag)
				{
					fixedTime = ((!(data == default(TDBattleHitAnim))) ? ((float)data.breakWaterStartFrame * TimeManager.fixedDeltaTime) : ((float)BattleConfigManager.Data.continuousHitStartFrame * TimeManager.fixedDeltaTime));
				}
				if (currentStateName == "Break_Loop_Water")
				{
					fixedTime = (float)data.breakWaterLoopToStartFrame * TimeManager.fixedDeltaTime;
				}
				if (!DebugCmdManager.blockDamagePerformance)
				{
					entity.data.animator.PlayInFixedTime("Break_Start_Water", -1, fixedTime);
				}
				break;
			}
		}
		else
		{
			flag = (double)m_hitCompleteTime * entity.data.animator.GetCurrentStateNormalizedTime(0) < 0.001 * (double)BattleConfigManager.Data.continuousHitGap;
			switch (entity.data.controlProperty.currentMoveType)
			{
			case ControlProperty.EMoveType.Ground:
				if ((currentStateName == "Hit_H") & flag)
				{
					fixedTime = ((!(data == default(TDBattleHitAnim))) ? ((float)data.hitHStartFrame * TimeManager.fixedDeltaTime) : ((float)BattleConfigManager.Data.continuousHitStartFrame * TimeManager.fixedDeltaTime));
				}
				if (!DebugCmdManager.blockDamagePerformance)
				{
					entity.data.animator.PlayInFixedTime("Hit_H", -1, fixedTime);
				}
				break;
			case ControlProperty.EMoveType.Air:
				if ((currentStateName == "Hit_H_Air") & flag)
				{
					fixedTime = ((!(data == default(TDBattleHitAnim))) ? ((float)data.hitHAirStartFrame * TimeManager.fixedDeltaTime) : ((float)BattleConfigManager.Data.continuousHitStartFrame * TimeManager.fixedDeltaTime));
				}
				if (!DebugCmdManager.blockDamagePerformance)
				{
					entity.data.animator.PlayInFixedTime("Hit_H_Air", -1, fixedTime);
				}
				break;
			case ControlProperty.EMoveType.WaterSurface:
				if ((currentStateName == "Hit_H_Water") & flag)
				{
					fixedTime = ((!(data == default(TDBattleHitAnim))) ? ((float)data.hitHWaterStartFrame * TimeManager.fixedDeltaTime) : ((float)BattleConfigManager.Data.continuousHitStartFrame * TimeManager.fixedDeltaTime));
				}
				if (!DebugCmdManager.blockDamagePerformance)
				{
					entity.data.animator.PlayInFixedTime("Hit_H_Water", -1, fixedTime);
				}
				break;
			}
		}
		ControlPropertyUtility.AddControlProperty(m_data, EControlElementType.HeavyHit);
		if (m_hitIgnoreTimeScale)
		{
			TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: true, entity.data.entityId);
		}
		if (!DebugCmdManager.blockDamagePerformance && breakHitCurve && entity.state.GetPose() == EFsmPoseType.Break)
		{
			m_hips = entity.model.GetTransform("Hips");
			if (m_data.animator.GetStateLength("BreakStart").HasValue)
			{
				m_clipLenghth = m_data.animator.GetStateLength("BreakStart").Value;
			}
			else
			{
				m_clipLenghth = 1f;
			}
			entity.data.AddFreshBonesCallBack(OnFreshBonesCallBack);
		}
		EnableMovement(enable: true);
	}

	private void EnableMovement(bool enable)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (!entity.data.isMainControl && !Macro.IsBattleSimulator && m_isPreRemote)
		{
			entity.data.characterControlProperty.PreRemoteEnableMovement(enable);
		}
	}

	public override void UpdateMovementDirectionType()
	{
		if (stateDataType != StateDataType.State || !(config is FsmStateData fsmStateData))
		{
			return;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity.data.controlProperty.movementDirectionType == EMovementDirectionType.RemoteControlled && !entity.data.characterControlProperty.preRemoteEnableMovement)
		{
			calculationVelocityType = EFsmCharacterVelocityType.None;
			rotationModeType = EFsmRotationModeType.None;
			return;
		}
		EMovementDirectionTypeFlags eMovementDirectionTypeFlags = (EMovementDirectionTypeFlags)(1 << (int)m_entity.GetEntity<AliveEntity>().data.controlProperty.movementDirectionType);
		foreach (MovementControlData movementDirectionDatum in fsmStateData.movementDirectionData)
		{
			if ((movementDirectionDatum.movementDirectionTypeFlags & eMovementDirectionTypeFlags) != 0)
			{
				calculationVelocityType = movementDirectionDatum.calculationVelocityType;
				rotationModeType = movementDirectionDatum.rotationModeType;
			}
		}
	}

	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.characterMovement.velocity = m_velocity;
		entity.characterMovement.Move(blackBoard.deltaTime);
	}

	private void OnFreshBonesCallBack()
	{
		Vector3 vector = m_entity.GetEntity<AliveEntity>().transform.InverseTransformPoint(m_hips.position) * m_offset;
		m_hips.position -= new Vector3(0f, vector.y, 0f);
	}
}
