using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

public class RunAwayLittleGalMain
{
	public const int AttackItemId = 600004;

	private const string m_StateString = "state";

	public const int m_State = 1;

	private PlayableUnit m_PlayableUnit;

	private NewCameraTacticsBase m_VirtualCamera;

	private float m_Interval;

	private List<Transform> m_GuideLine;

	private string m_EntityTag;

	private EntityHandle m_BattleTriggerMonster;

	public float attackInterval { get; private set; }

	public float attackRadius { get; private set; }

	public void InitConfig(PlayableUnit playableUnit, string entityTag)
	{
		m_PlayableUnit = playableUnit;
		m_EntityTag = entityTag;
		foreach (KeyValuePair<string, float> floatParam in playableUnit.node.floatParams)
		{
			if (floatParam.Key == "Interval")
			{
				attackInterval = floatParam.Value;
			}
			if (floatParam.Key == "Radius")
			{
				attackRadius = floatParam.Value;
			}
		}
		if (attackInterval == 0f || attackRadius == 0f)
		{
			MJLog.LogError("冲刺玩法配置有误", ELogModule.Playable);
		}
		EnemyUnit enemyUnitByEnemyIndex = playableUnit.FindFirstPlayableObjectWithTag("Monster").enemyGroup.GetEnemyUnitByEnemyIndex(0);
		m_BattleTriggerMonster = enemyUnitByEnemyIndex.monsterEntity;
		AzurWorld.visbleMgr.SetEntityVisibleForPlayableRender(show: false, enemyUnitByEnemyIndex.EntityID);
		foreach (PlayableObject item in playableUnit.FindPlayableObjects("Monster_Skill"))
		{
			if (item.enemyGroup == null)
			{
				continue;
			}
			foreach (EnemyUnit enemyUnit in item.enemyGroup.GetEnemyUnitList())
			{
				AzurWorld.visbleMgr.OnlySetEntityVisibleForPlayableRender(show: false, enemyUnit.EntityID);
			}
			item.enemyGroup.IsForbidEnterBattle = true;
		}
	}

	private void GenerateGuideLine()
	{
		List<PlayableObject> list = m_PlayableUnit.FindPlayableObjects("Entrance");
		List<PlayableObject> list2 = m_PlayableUnit.FindPlayableObjects("Exit");
		if (list != null && list.Count > 0 && list2 != null && list2.Count > 0)
		{
			AzurWorld.traceMgr.GenerateStaticTrace(list.First().Pos, list2.First().Pos, m_PlayableUnit.node.RootTrans.parent, OnLineCreated);
		}
	}

	private void OnLineCreated(List<Transform> nodes)
	{
		m_GuideLine = nodes;
	}

	private void ClearGuideLine()
	{
		if (m_GuideLine != null)
		{
			foreach (Transform item in m_GuideLine)
			{
				Object.Destroy(item.gameObject);
			}
		}
		m_GuideLine?.Clear();
	}

	public void CreateCamera()
	{
		m_VirtualCamera = CameraManager.CreateTactics<NewCameraTacticsBase>(ECameraType.RunAwayLookDown);
		m_VirtualCamera.SetEnabled(isEnable: true);
		m_VirtualCamera.cineMachineCamera.Follow = EntityManager.ControllingHeroEntity.entity.data.transform.gameObject.transform;
		m_VirtualCamera.cineMachineCamera.LookAt = EntityManager.ControllingHeroEntity.entity.data.transform.gameObject.transform;
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnHeroChange);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnHeroChange);
		CameraManager.PlayChangeCamDistanceWithSensitivity(new Vector3(m_VirtualCamera.transposer.m_MinimumDistance, m_VirtualCamera.transposer.m_MaximumDistance, m_VirtualCamera.transposer.m_CameraDistance), m_VirtualCamera, CameraManager.GetTactics(ECameraType.NewWorld));
	}

	public void QuitCamera()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnHeroChange);
		ClearGuideLine();
		if (m_VirtualCamera != null)
		{
			m_VirtualCamera.SetEnabled(isEnable: false);
			CameraManager.RemoveTactics(m_VirtualCamera);
			m_VirtualCamera = null;
		}
	}

	private void TryStopBattleTriggerMonsterAI()
	{
		if (m_BattleTriggerMonster == null)
		{
			return;
		}
		BehaviourTreeOwner behaviourTreeOwner = m_BattleTriggerMonster.GetEntity<MonsterEntity>()?.ai;
		if (!(behaviourTreeOwner == null))
		{
			behaviourTreeOwner.StopGraph();
			if (behaviourTreeOwner.initialized)
			{
				behaviourTreeOwner.StopBehaviour();
				m_BattleTriggerMonster = null;
			}
		}
	}

	private void OnHeroChange(EPlayerEvent id, VarList args)
	{
		m_VirtualCamera.cineMachineCamera.Follow = EntityManager.ControllingHeroEntity.entity.data.transform.gameObject.transform;
		m_VirtualCamera.cineMachineCamera.LookAt = EntityManager.ControllingHeroEntity.entity.data.transform.gameObject.transform;
	}

	public void Update(float deltaTime)
	{
		TryStopBattleTriggerMonsterAI();
		if (m_Interval < attackInterval)
		{
			m_Interval += deltaTime;
			return;
		}
		m_Interval = 0f;
		Vector3 position = EntityManager.ControllingHeroEntity.entity.data.GetPosition();
		WorldSceneManager.FindNearestNavPoint(new Vector3(Random.Range(position.x - attackRadius, position.x + attackRadius), position.y, Random.Range(position.z - attackRadius, position.z + attackRadius)), out var _nearest, 5f);
		_nearest += new Vector3(0f, 0.5f, 0f);
		Entity entity = m_PlayableUnit.FindFirstPlayableObjectWithTag("Monster_Skill").enemyGroup?.GetEnemyUnitByEnemyIndex(0)?.monsterEntity?.entity;
		entity.transform.position = _nearest;
		OverrrideBevTreeParam(entity.data.entityId);
	}

	private void OnItemCreated(EntityHandle itemEntity)
	{
		Transform transform = itemEntity.entity.data.transform.gameObject.transform;
		if (!(transform == null))
		{
			transform.name = "temp_attack_skill";
			CoroutineManager.Start(DestroySelf(itemEntity.entity.data.entityId));
			if ((object)m_PlayableUnit?.node?.RootTrans != null)
			{
				transform.parent = m_PlayableUnit.node.RootTrans.parent;
			}
		}
	}

	private void OverrrideBevTreeParam(int entityId)
	{
		OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
		AddBlackBoardValues(overrideParamsData);
		Entity entity = null;
		if (entityId != 0)
		{
			EntityHandle entity2 = EntityManager.GetEntity(entityId);
			if (entity2 != null && entity2.entity != null)
			{
				entity = entity2.entity;
			}
		}
		entity?.Transmit(ETransmitType.OverrideBevTreeParams, overrideParamsData);
		ClassManager.Free(overrideParamsData);
	}

	protected virtual void AddBlackBoardValues(OverrideParamsData args)
	{
		args.intOverrideParamDict.set_Item("state", 1);
	}

	private IEnumerator DestroySelf(int entityId)
	{
		yield return new UnityEngine.WaitForSeconds(10f);
		EntityManager.RemoveEntityWithEntityId(entityId);
	}
}
