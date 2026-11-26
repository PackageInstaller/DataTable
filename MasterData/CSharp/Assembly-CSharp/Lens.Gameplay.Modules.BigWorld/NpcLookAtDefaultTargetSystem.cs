using Azur.Gameplay.Graph.BevTree;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Utility.LookAt.FinalIK;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class NpcLookAtDefaultTargetSystem : ISystem, IClass, IUpdate, ITransmit
{
	private LookAtController m_lookAtController;

	private LookAtIK m_lookAtIK;

	private EntityHandle m_entityHandle;

	private float m_angle;

	private float m_dist;

	private LookAtTargetData m_tarData = new LookAtTargetData();

	private bool m_IsOn;

	private bool m_IsPaused;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "NpcLookAtDefaultTargetSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticLateUpdateCondition => false;

	public bool staticBeforeUpdateCondition => false;

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entityHandle = entity;
		NpcEntity entity2 = m_entityHandle.GetEntity<NpcEntity>();
		if (entity2 != null)
		{
			m_IsOn = true;
			m_lookAtController = entity2.data.characterControlProperty.lookAtController;
			m_lookAtIK = entity2.data.characterControlProperty.lookAtIK;
			if (m_lookAtIK != null)
			{
				m_dist = m_lookAtIK.solver.lookatIkDistance;
			}
			if (m_lookAtController != null)
			{
				m_angle = m_lookAtController.lookAtAngleLimit;
			}
		}
	}

	public void OnLateUpdate()
	{
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		Update(deltaTime);
	}

	private void Update(float deltaTime)
	{
		CheckLookAtTargetUpdate();
	}

	private bool CheckLookAtTarget(Transform from, Transform target)
	{
		if (from == null || target == null)
		{
			return false;
		}
		Vector3 position = from.position;
		Vector3 position2 = target.position;
		Vector3 forward = from.forward;
		if (CheckAngleMeet(position, position2, forward, m_angle) && CheckDistanceMeet(position, position2, m_dist))
		{
			return true;
		}
		return false;
	}

	private bool CheckAngleMeet(Vector3 pos, Vector3 targetPos, Vector3 forwardVector, float angle)
	{
		Vector2 vector = new Vector2(targetPos.x - pos.x, targetPos.z - pos.z);
		Vector2 to = new Vector2(forwardVector.x, forwardVector.z);
		return Vector2.Angle(vector, to) <= angle * 0.5f;
	}

	private bool CheckDistanceMeet(Vector3 pos, Vector3 targetPos, float distance)
	{
		return LockUtility.MyVector3Distance(pos, targetPos) < distance;
	}

	public void OnReset()
	{
		m_IsOn = false;
		m_lookAtController = null;
		m_lookAtIK = null;
	}

	private void CheckLookAtTargetUpdate()
	{
		if (m_IsPaused || !m_IsOn)
		{
			return;
		}
		NpcEntity entity = m_entityHandle.GetEntity<NpcEntity>();
		HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		if (heroEntity == null)
		{
			return;
		}
		bool flag = CheckLookAtTarget(entity.transform?.GetRawTransform(), heroEntity.transform?.GetRawTransform());
		if (heroEntity.data.entityId == m_tarData.lookAtEntityId)
		{
			if (!flag)
			{
				ClearTargetData();
				entity.Transmit(ETransmitType.DisableLookAtIK, null);
			}
		}
		else if (flag)
		{
			m_tarData.lookAtEntityId = heroEntity.data.entityId;
			m_tarData.lookAtType = LookAtTargetData.LookAtType.LookEntityId;
			entity.Transmit(ETransmitType.EnableLookAtIK, m_tarData);
		}
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.EnableNPCLookAtPlayer:
			m_IsOn = true;
			ClearTargetData();
			CheckLookAtTargetUpdate();
			break;
		case ETransmitType.DisableNPCLookAtPlayer:
			m_IsOn = false;
			ClearTargetData();
			m_entityHandle?.entity?.Transmit(ETransmitType.DisableLookAtIK, null);
			break;
		case ETransmitType.PauseNPCLookAtPlayer:
			m_IsPaused = true;
			break;
		case ETransmitType.ResumeNPCLookAtPlayer:
			m_IsPaused = false;
			break;
		}
	}

	private void ClearTargetData()
	{
		m_tarData.lookAtEntityId = 0;
		m_tarData.tarTrans = null;
		m_tarData.lookAtType = LookAtTargetData.LookAtType.LookTrans;
	}
}
