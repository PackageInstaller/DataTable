using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;
using UnityEngine.Pool;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableGuardTargetComponent : PlayableUnitComponent
{
	private const float GUARD_TARGET_ANIM_DURATION = 60f;

	private PlayableGuardTargetInitData m_InitData;

	private string m_PlayableUnitName;

	private PlayableObjectSpawner m_DummyGuardTargetObject;

	private EntityHandle m_DummyGuardTargetEntity;

	private HashSet<int> m_DummyTargetEnableColliderIndexes;

	private PlayableObjectSpawner m_GuardTargetObject;

	private EnemyGroupInstanceComponent m_GuardTargetInstanceComp;

	private EntityHandle m_GuardTargetEntity;

	private bool m_HasShowGuardTarget;

	private bool m_PlayDummyTargetRepairAnim;

	private EntityHandle guardTargetEntity
	{
		get
		{
			return m_GuardTargetEntity;
		}
		set
		{
			m_GuardTargetEntity = value;
			monsterEntity = value?.GetEntity<MonsterEntity>();
		}
	}

	public MonsterEntity monsterEntity { get; private set; }

	public string guardTargetAnimState => m_InitData.guardTargetAnimState;

	public float guardFinishTime => m_InitData.guardTime;

	public bool isRunning { get; private set; }

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		ResetGuardData();
		m_DummyGuardTargetEntity = null;
		if (m_DummyGuardTargetObject != null)
		{
			AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = m_DummyGuardTargetObject.sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
			if (azurUnitInstanceComponentBase != null)
			{
				azurUnitInstanceComponentBase.EventOnInstanceCreated -= OnDummyGuardTargetEntityCreated;
				azurUnitInstanceComponentBase.EventOnInstanceDestroy -= OnDummyGuardTargetEntityDestroy;
			}
			m_DummyGuardTargetObject = null;
		}
		m_GuardTargetObject = null;
		if (m_DummyTargetEnableColliderIndexes != null)
		{
			m_DummyTargetEnableColliderIndexes.Clear();
			CollectionPool<HashSet<int>, int>.Release(m_DummyTargetEnableColliderIndexes);
			m_DummyTargetEnableColliderIndexes = null;
		}
		m_InitData = default;
		m_PlayableUnitName = string.Empty;
	}

	public bool Initialize(PlayableGuardTargetInitData initData)
	{
		m_InitData = initData;
		m_PlayableUnitName = (string.IsNullOrEmpty(initData.playableUnitName) ? "GuardTargetComponent" : initData.playableUnitName);
		if (playableUnit == null)
		{
			MJLog.LogError("[{0}] 未找到所属对应玩法unit,初始化失败！", m_PlayableUnitName, ELogModule.Playable);
			return false;
		}
		List<PlayableObjectBase> value;
		using (CollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get(out value))
		{
			value.Clear();
			if (string.IsNullOrEmpty(initData.guardTargetTag) || !playableUnit.TryGetPlayableObjects(initData.guardTargetTag, ref value))
			{
				MJLog.LogError("[{0}] 玩法配置的守护目标tag:{1} 无法找到对应物体,初始化失败！", m_PlayableUnitName, initData.guardTargetTag, ELogModule.Playable);
				return false;
			}
			m_GuardTargetObject = value.get_Item(0) as PlayableObjectSpawner;
			if (m_GuardTargetObject == null || !m_GuardTargetObject.IsEnemyGroup())
			{
				m_GuardTargetObject = null;
				MJLog.LogError("[{0}] 守护目标配置的物体不是怪物组,初始化失败！", m_PlayableUnitName, ELogModule.Playable);
				return false;
			}
			_ = value.Count;
			_ = 1;
			if (!string.IsNullOrEmpty(initData.dummyGuardTargetTag))
			{
				value.Clear();
				if (playableUnit.TryGetPlayableObjects(initData.dummyGuardTargetTag, ref value))
				{
					m_DummyGuardTargetObject = ((value.Count > 0) ? (value.get_Item(0) as PlayableObjectSpawner) : null);
					WorldUnitInstanceComponent worldUnitInstanceComponent = m_DummyGuardTargetObject?.sealedUnit?.GetComponent<WorldUnitInstanceComponent>();
					if (worldUnitInstanceComponent != null)
					{
						worldUnitInstanceComponent.EventOnInstanceCreated -= OnDummyGuardTargetEntityCreated;
						worldUnitInstanceComponent.EventOnInstanceCreated += OnDummyGuardTargetEntityCreated;
						worldUnitInstanceComponent.EventOnInstanceDestroy -= OnDummyGuardTargetEntityDestroy;
						worldUnitInstanceComponent.EventOnInstanceDestroy += OnDummyGuardTargetEntityDestroy;
						OnDummyGuardTargetEntityCreated(worldUnitInstanceComponent);
					}
				}
			}
			return true;
		}
	}

	public void StartGuardTarget()
	{
		guardTargetEntity = null;
		if (m_GuardTargetObject != null)
		{
			isRunning = true;
			m_GuardTargetObject.RegisterInstanceCreateCallback(OnGuardTargetInstanceCreated, invokeCallbackIfCreated: true);
			if (m_InitData.playDummyTargetRepairAnim)
			{
				(m_GuardTargetObject.sealedUnit?.GetComponent<AzurUnitVisibleComponent>())?.SetVisible(show: false, EEntityHideSource.PlayablePreloadHide);
			}
			m_GuardTargetObject.CreateInstance();
		}
	}

	public void ResetGuardData()
	{
		isRunning = false;
		m_HasShowGuardTarget = false;
		m_PlayDummyTargetRepairAnim = false;
		if (m_GuardTargetInstanceComp != null)
		{
			m_GuardTargetInstanceComp.EventOnInstanceCreated -= OnGuardTargetInstanceCreated;
			m_GuardTargetInstanceComp.OnLastEnemyDying -= OnGuardTargetDying;
			if (m_GuardTargetInstanceComp.createState == EPlayableObjInstanceCreateState.Created || m_GuardTargetInstanceComp.createState == EPlayableObjInstanceCreateState.Creating)
			{
				m_GuardTargetInstanceComp.DestroyInstance();
			}
			m_GuardTargetInstanceComp = null;
		}
		guardTargetEntity = null;
		m_DummyTargetEnableColliderIndexes?.Clear();
	}

	public void UpdateGuardTime(float nowTime)
	{
		SetGuardTimeToTarget(nowTime);
	}

	public void StopGuardTarget()
	{
		AliveEntity aliveEntity = m_DummyGuardTargetEntity?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			if (aliveEntity.model is ICollider collider && m_DummyTargetEnableColliderIndexes != null)
			{
				foreach (int dummyTargetEnableColliderIndex in m_DummyTargetEnableColliderIndexes)
				{
					collider.GetCollider(dummyTargetEnableColliderIndex).enabled = true;
				}
			}
			AzurWorld.visbleMgr.SetEntityVisibleForPlayableRender(show: true, aliveEntity.data.entityId);
		}
		if (monsterEntity != null)
		{
			monsterEntity.worldData.PropertyVariable.SetRuntimeData("isGuardPlaying", value: false);
			AzurWorld.visbleMgr.SetEntityVisibleForPlayableRender(show: false, monsterEntity.data.entityId);
			monsterEntity.data.BelongUnit?.RemoveEnemy();
			EntityManager.RemoveEntityWithEntityId(monsterEntity.data.entityId);
		}
	}

	public bool TryGetAnimStateNormalizedTime(out double stateNormalizedTime)
	{
		return InternalTryGetAnimStateNormalizedTime(out stateNormalizedTime);
	}

	public void OnDummyTargetRepaired()
	{
		m_PlayDummyTargetRepairAnim = true;
		ShowGuardTarget();
	}

	private void OnDummyGuardTargetEntityCreated(AzurUnitInstanceComponentBase instanceComponent)
	{
		if (instanceComponent is WorldUnitInstanceComponent { entityHandle: not null } worldUnitInstanceComponent && worldUnitInstanceComponent.entityHandle.IsValid())
		{
			m_DummyGuardTargetEntity = worldUnitInstanceComponent.entityHandle;
		}
	}

	private void OnDummyGuardTargetEntityDestroy(AzurUnitInstanceComponentBase instanceComponent)
	{
		m_DummyGuardTargetEntity = null;
	}

	private void OnGuardTargetInstanceCreated(AzurUnitInstanceComponentBase instanceComponentBase)
	{
		instanceComponentBase.EventOnInstanceCreated -= OnGuardTargetInstanceCreated;
		if (m_GuardTargetObject == null || instanceComponentBase.belongObject != m_GuardTargetObject || !(instanceComponentBase is EnemyGroupInstanceComponent guardTargetInstanceComp))
		{
			return;
		}
		m_GuardTargetInstanceComp = guardTargetInstanceComp;
		m_GuardTargetInstanceComp.OnLastEnemyDying -= OnGuardTargetDying;
		m_GuardTargetInstanceComp.OnLastEnemyDying += OnGuardTargetDying;
		EnemyGroupUnit enemyGroup = m_GuardTargetInstanceComp.enemyGroup;
		if (enemyGroup == null)
		{
			MJLog.LogError("[{0}] 守护目标玩法子物体未成功创建怪物组！index:{1}", m_PlayableUnitName, m_GuardTargetInstanceComp.belongObject.id, ELogModule.Playable);
			return;
		}
		if (enemyGroup.GetExistEnemyCount() < 1)
		{
			MJLog.LogError("[{0}] 守护目标怪物组无怪物！index:{1}", m_PlayableUnitName, m_GuardTargetInstanceComp.belongObject.id, ELogModule.Playable);
			return;
		}
		EnemyUnit enemyUnitByEnemyIndex = enemyGroup.GetEnemyUnitByEnemyIndex(0);
		if (enemyUnitByEnemyIndex.monsterEntity == null)
		{
			MJLog.LogError("[{0}] 守护目标怪物组无怪物Entity！index:{1}", m_PlayableUnitName, m_GuardTargetInstanceComp.belongObject.id, ELogModule.Playable);
		}
		else if (enemyUnitByEnemyIndex.monsterEntity.entity is MonsterEntity monsterEntity)
		{
			guardTargetEntity = enemyUnitByEnemyIndex.monsterEntity;
			this.monsterEntity = monsterEntity;
			monsterEntity.worldData.PropertyVariable.SetRuntimeData("isGuardPlaying", value: true);
			guardTargetEntity.GetEntity<AliveEntity>().SetPosition(enemyUnitByEnemyIndex.BornPosition);
			if (!m_InitData.playDummyTargetRepairAnim || m_PlayDummyTargetRepairAnim)
			{
				ShowGuardTarget();
			}
		}
	}

	private void ShowGuardTarget()
	{
		if (m_HasShowGuardTarget || (m_InitData.playDummyTargetRepairAnim && !m_PlayDummyTargetRepairAnim) || monsterEntity == null)
		{
			return;
		}
		m_HasShowGuardTarget = true;
		if (m_InitData.playDummyTargetRepairAnim)
		{
			(m_GuardTargetObject.sealedUnit?.GetComponent<AzurUnitVisibleComponent>())?.SetVisible(show: true, EEntityHideSource.PlayablePreloadHide);
		}
		monsterEntity.ForceGraduallyFadeEnd();
		PlayGuardTargetAnim();
		AliveEntity entity = m_DummyGuardTargetEntity.GetEntity<AliveEntity>();
		if (entity != null)
		{
			if (entity.model is ICollider collider)
			{
				if (m_DummyTargetEnableColliderIndexes == null)
				{
					m_DummyTargetEnableColliderIndexes = CollectionPool<HashSet<int>, int>.Get();
				}
				m_DummyTargetEnableColliderIndexes.Clear();
				collider.GetAllCollider((Collider collider2, int index) =>
				{
					if (collider2.enabled)
					{
						m_DummyTargetEnableColliderIndexes.Add(index);
						collider2.enabled = false;
					}
				});
			}
			if (m_InitData.hideDummyEntity)
			{
				AzurWorld.visbleMgr.SetEntityVisibleForPlayableRender(show: false, entity.data.entityId);
			}
		}
		m_InitData.onGuardTargetInstanceCreated?.Invoke(guardTargetEntity);
	}

	private void OnGuardTargetDying(EnemyGroupInstanceComponent guardTargetEnemyComp)
	{
		guardTargetEnemyComp.OnLastEnemyDying -= OnGuardTargetDying;
		if (m_GuardTargetInstanceComp != null && guardTargetEnemyComp == m_GuardTargetInstanceComp)
		{
			m_InitData.onGuardTargetDying?.Invoke();
		}
	}

	private void PlayGuardTargetAnim()
	{
		if (!(guardTargetEntity.entity is MonsterEntity monsterEntity) || !monsterEntity.IsValid() || string.IsNullOrEmpty(guardTargetAnimState) || monsterEntity.data.animator == null)
		{
			return;
		}
		monsterEntity.CrossFade(guardTargetAnimState, 0f);
		monsterEntity.data.animator.applyRootMotion = false;
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfo = monsterEntity.data.animator.GetCurrentAnimatorStateInfo(0);
		if (!(guardFinishTime <= 0f) && currentAnimatorStateInfo.name == guardTargetAnimState)
		{
			float value = ((guardFinishTime > 0f) ? (60f / guardFinishTime) : 1f);
			value = Mathf.Clamp(value, 0.01f, 3f);
			if (!Mathf.Approximately(currentAnimatorStateInfo.speed, value))
			{
				monsterEntity.data.animator.SetStateSpeed(currentAnimatorStateInfo.name, value);
			}
		}
	}

	private void SetGuardTimeToTarget(float guardTime)
	{
		if (guardTargetEntity != null && guardTargetEntity.entity is MonsterEntity monsterEntity)
		{
			monsterEntity.worldData.PropertyVariable.SetRuntimeData("guardTime", guardTime);
		}
	}

	private bool InternalTryGetAnimStateNormalizedTime(out double stateNormalizedTime)
	{
		stateNormalizedTime = 0.0;
		MonsterEntity monsterEntity = guardTargetEntity?.GetEntity<MonsterEntity>();
		if (monsterEntity == null || !monsterEntity.IsValid())
		{
			return false;
		}
		PlayableAnimator animator = monsterEntity.data.animator;
		if (animator == null || !animator.isRunning)
		{
			return false;
		}
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
		if (string.IsNullOrEmpty(currentAnimatorStateInfo.name))
		{
			return false;
		}
		stateNormalizedTime = currentAnimatorStateInfo.normalizedTime;
		return stateNormalizedTime > 0.0;
	}
}
