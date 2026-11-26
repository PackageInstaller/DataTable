using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Controllable;

public class RunState : BaseState
{
	private const string Run = "Run";

	private const string RunWorld = "Run_World";

	private const string RunSpeedRate = "RunSpeedRate";

	private const string Engage = "Engage";

	private const string EngageSpeedRate = "EngageSpeedRate";

	private const string EngageF = "EngageF";

	private static readonly string SpeedRate = "SpeedRate";

	private int m_RunSpeedRateHash;

	private int m_EngageSpeedRateHash;

	private int m_SpeedRateHash;

	public override void Initialize(EntityHandle entityHandle)
	{
		m_RunSpeedRateHash = "RunSpeedRate".GetHashCode();
		m_EngageSpeedRateHash = "EngageSpeedRate".GetHashCode();
		m_SpeedRateHash = SpeedRate.GetHashCode();
		base.Initialize(entityHandle);
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void OnUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
	}

	protected override void EnterDefaultPose()
	{
		m_entity.entity.data.animator.SetInteger(AnimParamHash.MoveStateEnum, 2);
	}

	public override void LateFixedUpdate()
	{
		UpdateAnimatorParam();
		base.LateFixedUpdate();
	}

	private void UpdateAnimatorParam()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator animator = entity.data.animator;
		if (!(animator == null))
		{
			float runBattleSpeed = entity.data.aliveProperty.runBattleSpeed;
			float speedReviseRatio = entity.data.aliveProperty.SpeedReviseRatio;
			float engageSpeed = entity.data.aliveProperty.engageSpeed;
			if (!animator.blackBoard.isBattle && animator.hasRunWorld)
			{
				animator.SetFloat(m_RunSpeedRateHash, entity.GetAnimationSpeed("Run_World", runBattleSpeed, speedReviseRatio));
				entity.data.aliveProperty.hasRunRootmotion = true;
			}
			else
			{
				animator.SetFloat(m_RunSpeedRateHash, entity.GetAnimationSpeed("Run", runBattleSpeed, speedReviseRatio));
				entity.data.aliveProperty.hasRunRootmotion = true;
			}
			if (animator.HasEngage)
			{
				animator.SetFloat(m_EngageSpeedRateHash, entity.GetAnimationSpeed("Engage", engageSpeed, speedReviseRatio));
				entity.data.aliveProperty.hasEngageRootmotion = true;
			}
			else if (animator.HasEngageF)
			{
				animator.SetFloat(m_EngageSpeedRateHash, entity.GetAnimationSpeed("EngageF", engageSpeed, speedReviseRatio));
				entity.data.aliveProperty.hasEngageRootmotion = true;
			}
		}
	}

	protected override void UpdateRotation()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null || entity.data == null)
		{
			MJLog.LogError("m_entity == null || m_entity.data == null", ELogModule.Entity);
			return;
		}
		blackBoard.targetRotationAngle = 0f;
		if (entity.data.controlProperty.canRotate)
		{
			RotateWithCurve();
		}
	}

	protected override void RotateWithCurve()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Vector3 vector = new Vector3(entity.data.inputVector.x, 0f, entity.data.inputVector.y);
		if (vector != Vector3.zero)
		{
			blackBoard.targetRotationAngle = Vector3.SignedAngle(entity.transform.forward, vector, Vector3.up);
			float num = Mathf.Abs(blackBoard.targetRotationAngle);
			float num2 = entity.data.characterControlProperty.rotateVelocityCurve.Evaluate(num);
			entity.characterMovement.RotateTowards((entity.data.characterControlProperty.flyRotationRate >= 0f) ? vector : (-vector), num2 * blackBoard.deltaTime);
		}
	}

	public override Vector3 CalcDesiredVelocity()
	{
		ControllableEntity entity = m_entity.GetEntity<ControllableEntity>();
		float num = entity.data.characterControlProperty.runVelocityCurve.Evaluate(time);
		float theoreticalSpeedNoScale = entity.GetTheoreticalSpeedNoScale(entity.data.aliveProperty.moveSpeed, entity.data.aliveProperty.SpeedReviseRatio);
		return entity.transform.forward * (num * theoreticalSpeedNoScale);
	}
}
