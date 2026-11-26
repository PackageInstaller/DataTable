using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AgentCharacterControlSystem : ISystem, IClass, ITransmit, IUpdate
{
	public enum EMoveState
	{
		Idle,
		Engage,
		Run
	}

	private EntityHandle m_EntityHandle;

	private bool m_isRunning;

	private int m_MoveState;

	private bool isRun;

	protected Vector2 _movementInput;

	private float m_rotateSpeed = 180f;

	private float m_dirChangeRate = 4f;

	public string className { get; set; } = "AgentCharacterControlSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public async UniTask Initialize(EntityHandle handle)
	{
		m_EntityHandle = handle;
		isRun = false;
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		Vector3 vector = Vector3.zero;
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		if (entity is WorldEntity worldEntity)
		{
			vector = worldEntity.worldData.navMeshAgent.desiredVelocity;
		}
		if (vector != Vector3.zero)
		{
			if (!isRun)
			{
				isRun = true;
				entity.data.animator.SetInteger(AnimParamHash.MoveStateEnum, 2);
			}
			if (isRun)
			{
				Vector3 normalized = vector.normalized;
				normalized.y = 0f;
				if (normalized != Vector3.zero)
				{
					Quaternion b = Quaternion.LookRotation(normalized);
					float t = 1f - Mathf.Exp((0f - m_dirChangeRate) * entity.deltaTimeFrame);
					Quaternion rotation = Quaternion.Slerp(entity.transform.rotation, b, t);
					entity.SetRotation(rotation);
				}
			}
		}
		else if (isRun)
		{
			isRun = false;
			entity.data.animator.SetInteger(AnimParamHash.MoveStateEnum, 0);
		}
		entity.data.animator.SetFloat(AnimParamHash.SpeedRate, isRun ? 1 : 0);
	}

	public void OnLateUpdate()
	{
	}

	public void OnReset()
	{
		Object.DestroyImmediate(m_EntityHandle.GetEntity<AliveEntity>().model.gameObject.GetComponent<NewNavMeshAgent>());
		m_EntityHandle = null;
	}
}
