using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.EEP;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class EEPEntityRotateToPointAction : EEPEntityGroupAction
{
	private EEPPositionFindData m_PosFindData;

	private float m_AngularVelocity;

	private float m_ArrivalThreshold;

	private bool m_WaitSpeedZero;

	private float m_MaxWaitSpeedZeroTime;

	private IEEPFindPoint m_FindPoint;

	private Dictionary<int, float> m_EntityAngularVelocities = new Dictionary<int, float>();

	private Dictionary<int, bool> m_EntityRotationFinished = new Dictionary<int, bool>();

	private Dictionary<int, Vector3> m_EntityTargetPositions = new Dictionary<int, Vector3>();

	private Dictionary<int, bool> m_EntityWaitingSpeedZero = new Dictionary<int, bool>();

	private Dictionary<int, float> m_EntityWaitSpeedZeroElapsed = new Dictionary<int, float>();

	private bool m_HasFoundTargets;

	private bool m_IsRotating;

	private int m_UpdateInvokeIndex = -1;

	private float m_UpdateDeltaTime;

	protected override void OnExecute()
	{
		base.OnExecute();
		EEPEntityRotateToPointActionData configEEPData = GetConfigEEPData<EEPEntityRotateToPointActionData>();
		if (configEEPData == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		m_PosFindData = configEEPData.posFindData;
		m_AngularVelocity = configEEPData.angularVelocity;
		m_ArrivalThreshold = configEEPData.arrivalThreshold;
		m_WaitSpeedZero = configEEPData.waitSpeedZero;
		m_MaxWaitSpeedZeroTime = configEEPData.maxWaitSpeedZeroTime;
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		if (!InitActionEntities(configEEPData, list))
		{
			AzurCollectionPool<List<int>, int>.Release(list);
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (!GetBlackBoardValue<IEEPFindPoint>("EEP_FindPoint", out m_FindPoint) || m_FindPoint == null)
		{
			AzurCollectionPool<List<int>, int>.Release(list);
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		int num = Mathf.Max(wholeGroupSize, 1);
		float num2 = 360f / (float)num;
		Random.State state = Random.state;
		if (wholeGroupRandomSeed >= 0)
		{
			Random.InitState(wholeGroupRandomSeed);
		}
		float num3 = Random.Range(0f, 360f);
		if (wholeGroupRandomSeed >= 0)
		{
			Random.state = state;
		}
		List<Vector3> list2 = AzurCollectionPool<List<Vector3>, Vector3>.Get();
		if (m_PosFindData.useEntityGroupPos)
		{
			if (!GetBlackBoardValue<IEEPFindEntity>("EEP_FindEntity", out var value) || value == null)
			{
				SetStatus(ECommonActionStatus.Fail);
				AzurCollectionPool<List<Vector3>, Vector3>.Release(list2);
				AzurCollectionPool<List<int>, int>.Release(list);
				return;
			}
			m_PosFindData.GetTargetEntitiesPoses(value, list2);
			if (list2.Count == 0)
			{
				SetStatus(ECommonActionStatus.Fail);
				AzurCollectionPool<List<Vector3>, Vector3>.Release(list2);
				AzurCollectionPool<List<int>, int>.Release(list);
				return;
			}
		}
		for (int i = 0; i < m_EntityIdList.Count; i++)
		{
			int num4 = m_EntityIdList.get_Item(i);
			int num5 = list.get_Item(i);
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(num4);
			if (aliveEntity == null)
			{
				SetStatus(ECommonActionStatus.Fail);
				AzurCollectionPool<List<Vector3>, Vector3>.Release(list2);
				AzurCollectionPool<List<int>, int>.Release(list);
				return;
			}
			Vector3 overridePosition = ((list2.Count == 0) ? Vector3.zero : list2.get_Item(num5 % list2.Count));
			float agentWadeDepth = aliveEntity.GetEntity<AliveEntity>().data.characterControlProperty.MinSwimmingDepth();
			if (m_PosFindData.FindPosition(m_FindPoint, num5, out var position, overridePosition, num3 + (float)num5 * num2, agentWadeDepth))
			{
				m_EntityTargetPositions.set_Item(num4, position);
				continue;
			}
			SetStatus(ECommonActionStatus.Fail);
			AzurCollectionPool<List<Vector3>, Vector3>.Release(list2);
			AzurCollectionPool<List<int>, int>.Release(list);
			return;
		}
		AzurCollectionPool<List<Vector3>, Vector3>.Release(list2);
		AzurCollectionPool<List<int>, int>.Release(list);
		StartRotateAllEntities();
		m_HasFoundTargets = true;
		m_IsRotating = true;
		RegisterUpdate();
		SetStatus(ECommonActionStatus.Running);
	}

	private void StartRotateAllEntities()
	{
		foreach (int entityId in m_EntityIdList)
		{
			m_EntityRotationFinished.set_Item(entityId, false);
			m_EntityWaitingSpeedZero.set_Item(entityId, m_WaitSpeedZero);
			m_EntityWaitSpeedZeroElapsed.set_Item(entityId, 0f);
			m_EntityAngularVelocities.set_Item(entityId, m_AngularVelocity);
			if (!(m_AngularVelocity <= 0f))
			{
				continue;
			}
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(entityId);
			if (aliveEntity != null)
			{
				AliveEntity entity = aliveEntity.GetEntity<AliveEntity>();
				if (entity != null)
				{
					m_EntityAngularVelocities.set_Item(entityId, (float)entity.data.unitConfig.rotationAngularVelocity);
				}
			}
		}
	}

	private void RegisterUpdate()
	{
		TimerMgr.instance.Stop(m_UpdateInvokeIndex);
		m_UpdateInvokeIndex = TimerMgr.instance.Repeat(UpdateEntitiesRotate, m_UpdateDeltaTime);
	}

	private void UnregisterUpdate()
	{
		if (m_UpdateInvokeIndex >= 0)
		{
			TimerMgr.instance.Stop(m_UpdateInvokeIndex);
			m_UpdateInvokeIndex = -1;
		}
	}

	private void UpdateEntitiesRotate(float deltaTime)
	{
		if (!m_IsRotating || !m_HasFoundTargets)
		{
			return;
		}
		bool flag = true;
		foreach (int entityId in m_EntityIdList)
		{
			if (!m_EntityRotationFinished.get_Item(entityId))
			{
				if (m_EntityWaitingSpeedZero.get_Item(entityId) && !UpdateEntityWaitSpeedZero(entityId, deltaTime))
				{
					flag = false;
				}
				else if (!UpdateEntityRotation(entityId, deltaTime))
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			m_IsRotating = false;
			UnregisterUpdate();
			SetStatus(ECommonActionStatus.Success);
		}
	}

	private bool UpdateEntityWaitSpeedZero(int entityId, float deltaTime)
	{
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(entityId);
		if (aliveEntity == null)
		{
			m_EntityWaitingSpeedZero.set_Item(entityId, false);
			return true;
		}
		AliveEntity entity = aliveEntity.GetEntity<AliveEntity>();
		if (entity == null || entity.data.moveProperty.CurMoveSpeed < 0.01f)
		{
			m_EntityWaitingSpeedZero.set_Item(entityId, false);
			return true;
		}
		m_EntityWaitSpeedZeroElapsed.get_Item(entityId) += deltaTime;
		if (m_EntityWaitSpeedZeroElapsed.get_Item(entityId) >= m_MaxWaitSpeedZeroTime)
		{
			entity.data.moveProperty.SetCurMoveSpeed(0);
			m_EntityWaitingSpeedZero.set_Item(entityId, false);
			return true;
		}
		return false;
	}

	private bool UpdateEntityRotation(int entityId, float deltaTime)
	{
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(entityId);
		if (aliveEntity == null)
		{
			return true;
		}
		Vector3 forward = m_EntityTargetPositions.get_Item(entityId) - aliveEntity.entity.transform.position;
		forward.y = 0f;
		if (forward.sqrMagnitude < 1E-06f)
		{
			return true;
		}
		Quaternion rotation = aliveEntity.entity.transform.rotation;
		Quaternion b = Quaternion.LookRotation(forward);
		float num = Quaternion.Angle(rotation, b);
		if (num < m_ArrivalThreshold)
		{
			return true;
		}
		float num2 = Mathf.Min(m_EntityAngularVelocities.get_Item(entityId) * deltaTime / num, 1f);
		Quaternion rotation2 = Quaternion.Slerp(rotation, b, num2);
		aliveEntity.GetEntity<AliveEntity>()?.SetRotation(rotation2);
		return num2 == 1f;
	}

	protected override void OnStop()
	{
		UnregisterUpdate();
		foreach (int entityId in m_EntityIdList)
		{
			m_EntityRotationFinished.set_Item(entityId, true);
		}
		m_EntityTargetPositions.Clear();
		m_EntityWaitingSpeedZero.Clear();
		m_EntityWaitSpeedZeroElapsed.Clear();
		m_FindPoint = null;
		m_HasFoundTargets = false;
		m_IsRotating = false;
		base.OnStop();
	}
}
