using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.EEP;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Args;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class EEPEntityJumpToPointAction : EEPEntityGroupAction
{
	private float m_JumpHeight;

	private float m_Gravity;

	private bool m_CorrectPositionOnFinish;

	private float m_ArrivalAccuracy;

	private IEEPFindPoint m_FindPoint;

	private Dictionary<int, Vector3> m_EntityTargetPositions = new Dictionary<int, Vector3>();

	private HashSet<int> m_JumpFinishedEntities = new HashSet<int>();

	private bool m_IsJumping;

	protected override void OnExecute()
	{
		base.OnExecute();
		EEPEntityJumpToPointActionData configEEPData = GetConfigEEPData<EEPEntityJumpToPointActionData>();
		if (configEEPData == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		m_JumpHeight = configEEPData.jumpHeight;
		m_Gravity = configEEPData.gravity;
		m_CorrectPositionOnFinish = configEEPData.correctPositionOnFinish;
		m_ArrivalAccuracy = configEEPData.arrivalAccuracy;
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		if (!InitActionEntities(configEEPData, list) || m_EntityIdList.Count == 0)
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
		List<Vector3> list2 = AzurCollectionPool<List<Vector3>, Vector3>.Get();
		if (configEEPData.posFindData.useEntityGroupPos)
		{
			if (!GetBlackBoardValue<IEEPFindEntity>("EEP_FindEntity", out var value) || value == null)
			{
				AzurCollectionPool<List<Vector3>, Vector3>.Release(list2);
				AzurCollectionPool<List<int>, int>.Release(list);
				SetStatus(ECommonActionStatus.Fail);
				return;
			}
			configEEPData.posFindData.GetTargetEntitiesPoses(value, list2);
			if (list2.Count == 0)
			{
				AzurCollectionPool<List<Vector3>, Vector3>.Release(list2);
				AzurCollectionPool<List<int>, int>.Release(list);
				SetStatus(ECommonActionStatus.Fail);
				return;
			}
		}
		m_EntityTargetPositions.Clear();
		m_JumpFinishedEntities.Clear();
		for (int i = 0; i < m_EntityIdList.Count; i++)
		{
			int num = m_EntityIdList.get_Item(i);
			int num2 = list.get_Item(i);
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(num);
			if (aliveEntity == null)
			{
				AzurCollectionPool<List<Vector3>, Vector3>.Release(list2);
				AzurCollectionPool<List<int>, int>.Release(list);
				SetStatus(ECommonActionStatus.Fail);
				return;
			}
			Vector3 overridePosition = ((list2.Count == 0) ? Vector3.zero : list2.get_Item(num2 % list2.Count));
			float agentWadeDepth = aliveEntity.GetEntity<AliveEntity>().data.characterControlProperty.MinSwimmingDepth();
			if (!configEEPData.posFindData.FindPosition(m_FindPoint, num2, out var position, overridePosition, 0f, agentWadeDepth))
			{
				AzurCollectionPool<List<Vector3>, Vector3>.Release(list2);
				AzurCollectionPool<List<int>, int>.Release(list);
				SetStatus(ECommonActionStatus.Fail);
				return;
			}
			m_EntityTargetPositions.set_Item(num, position);
		}
		AzurCollectionPool<List<Vector3>, Vector3>.Release(list2);
		AzurCollectionPool<List<int>, int>.Release(list);
		for (int j = 0; j < m_EntityIdList.Count; j++)
		{
			int num3 = m_EntityIdList.get_Item(j);
			AliveEntity aliveEntity2 = EntityManager.GetAliveEntity(num3)?.GetEntity<AliveEntity>();
			if (aliveEntity2 == null)
			{
				SetStatus(ECommonActionStatus.Fail);
				return;
			}
			Vector3 endPos = m_EntityTargetPositions.get_Item(num3);
			GuideJumpStateArgs guideJumpStateArgs = ClassManager.Get<GuideJumpStateArgs>();
			guideJumpStateArgs.startPos = aliveEntity2.transform.position;
			guideJumpStateArgs.endPos = endPos;
			guideJumpStateArgs.landHeight = m_JumpHeight;
			guideJumpStateArgs.gravity = m_Gravity;
			int capturedEntityId = num3;
			guideJumpStateArgs.callback = () =>
			{
				OnEntityJumpFinish(capturedEntityId);
			};
			aliveEntity2.state.globalData.SetGuideJumpStateArgs(guideJumpStateArgs);
			ClassManager.Free(guideJumpStateArgs);
			aliveEntity2.state.ForceChangeState(EFsmStateType.GuideJump);
		}
		m_IsJumping = true;
		SetStatus(ECommonActionStatus.Running);
	}

	private void OnEntityJumpFinish(int entityId)
	{
		m_JumpFinishedEntities.Add(entityId);
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_IsJumping && m_JumpFinishedEntities.Count >= m_EntityIdList.Count)
		{
			m_IsJumping = false;
			SetStatus(ECommonActionStatus.Success);
		}
	}

	protected override void OnStop()
	{
		if (m_EntityIdList != null)
		{
			for (int i = 0; i < m_EntityIdList.Count; i++)
			{
				int num = m_EntityIdList.get_Item(i);
				EntityHandle aliveEntity = EntityManager.GetAliveEntity(num);
				if (aliveEntity == null)
				{
					continue;
				}
				AliveEntity entity = aliveEntity.GetEntity<AliveEntity>();
				if (entity != null)
				{
					if (m_JumpFinishedEntities.Contains(num) || entity.state.currentFsmStateType == EFsmStateType.GuideJump)
					{
						entity.state.ForceChangeState(EFsmStateType.Idle);
						entity.data.animator.CrossFade("Idle");
					}
					if (m_CorrectPositionOnFinish && m_EntityTargetPositions.TryGetValue(num, out var value) && Vector3.SqrMagnitude(entity.transform.position - value) > m_ArrivalAccuracy * m_ArrivalAccuracy)
					{
						entity.SetWorldPosition(value);
					}
				}
			}
		}
		m_EntityTargetPositions.Clear();
		m_JumpFinishedEntities.Clear();
		m_FindPoint = null;
		m_IsJumping = false;
		base.OnStop();
	}
}
