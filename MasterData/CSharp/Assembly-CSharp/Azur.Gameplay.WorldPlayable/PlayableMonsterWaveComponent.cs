using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Pool;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableMonsterWaveComponent : PlayableUnitComponent
{
	private List<PlayableObjectSpawner> m_MonsterGroupObjects;

	private HashSet<EnemyGroupInstanceComponent> m_AliveMonsterInstanceComponents;

	private HashSet<int> m_SpawnedMonsterObjectIndexes;

	private List<float> m_MonsterSpawnIntervals;

	private int m_CurMonsterWave;

	private float m_NextMonsterGroupSpawnTime;

	private PlayableMonsterWaveInitData m_InitData;

	private string m_PlayableUnitName;

	private bool m_CheckSpawnerIntervals;

	private Action m_StrategyOnStart;

	private Action m_StrategyOnWaveSpawned;

	private Action m_StrategyOnWaveCleared;

	private bool m_UseTagMode;

	private List<List<PlayableObjectSpawner>> m_WaveGroups;

	private PlayableMonsterWaveInitByTagsData m_TagInitData;

	private int m_CurWaveGroupAllEnemyPendingCount;

	private int m_CurSpawningWaveIndex;

	public int currentWave => m_CurMonsterWave;

	public int totalWaveCount
	{
		get
		{
			if (!m_UseTagMode)
			{
				return m_MonsterGroupObjects?.Count ?? 0;
			}
			return m_WaveGroups?.Count ?? 0;
		}
	}

	public bool isRunning { get; private set; }

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		isRunning = false;
		ResetGuardData();
		m_MonsterGroupObjects?.Clear();
		m_MonsterGroupObjects = null;
		if (m_SpawnedMonsterObjectIndexes != null)
		{
			m_SpawnedMonsterObjectIndexes.Clear();
			CollectionPool<HashSet<int>, int>.Release(m_SpawnedMonsterObjectIndexes);
			m_SpawnedMonsterObjectIndexes = null;
		}
		if (m_MonsterSpawnIntervals != null)
		{
			m_MonsterSpawnIntervals.Clear();
			CollectionPool<List<float>, float>.Release(m_MonsterSpawnIntervals);
			m_MonsterSpawnIntervals = null;
		}
		m_InitData = default;
		m_PlayableUnitName = string.Empty;
		m_UseTagMode = false;
		m_TagInitData = default;
		m_CurWaveGroupAllEnemyPendingCount = 0;
		m_CurSpawningWaveIndex = 0;
		if (m_WaveGroups == null)
		{
			return;
		}
		foreach (List<PlayableObjectSpawner> waveGroup in m_WaveGroups)
		{
			waveGroup?.Clear();
		}
		m_WaveGroups.Clear();
		m_WaveGroups = null;
	}

	public bool Initialize(PlayableMonsterWaveInitData initData)
	{
		m_InitData = initData;
		m_PlayableUnitName = (string.IsNullOrEmpty(initData.playableUnitName) ? "MonsterWaveComponent" : initData.playableUnitName);
		EMonsterSpawnStrategy eMonsterSpawnStrategy = m_InitData.spawnStrategy;
		if (eMonsterSpawnStrategy == EMonsterSpawnStrategy.TimeLimitGuard)
		{
			eMonsterSpawnStrategy = EMonsterSpawnStrategy.TimeLimitGuard;
		}
		SetupStrategyBehaviors(eMonsterSpawnStrategy);
		if (playableUnit == null)
		{
			MJLog.LogError("[{0}] 未找到所属对应玩法实例,初始化失败！", m_PlayableUnitName, ELogModule.Playable);
			return false;
		}
		if (initData.monsterGroupIdList == null || initData.monsterGroupIdList.Count == 0)
		{
			MJLog.LogError("[{0}] 未正确配置怪物组,初始化失败！", m_PlayableUnitName, ELogModule.Playable);
			return false;
		}
		if (m_CheckSpawnerIntervals && (initData.monsterSpawnIntervals == null || initData.monsterSpawnIntervals.Count == 0))
		{
			MJLog.LogError("[{0}] 未正确配置刷怪时间间隔参数,初始化失败！", m_PlayableUnitName, ELogModule.Playable);
			return false;
		}
		if (m_MonsterGroupObjects == null)
		{
			m_MonsterGroupObjects = new List<PlayableObjectSpawner>();
		}
		m_MonsterGroupObjects.Clear();
		if (m_SpawnedMonsterObjectIndexes == null)
		{
			m_SpawnedMonsterObjectIndexes = CollectionPool<HashSet<int>, int>.Get();
		}
		m_SpawnedMonsterObjectIndexes.Clear();
		foreach (int monsterGroupId in initData.monsterGroupIdList)
		{
			if (!playableUnit.TryGetPlayableObject(monsterGroupId, out var target) || !(target is PlayableObjectSpawner item) || !target.IsEnemyGroup())
			{
				MJLog.LogError("[{0}] 怪物组index:{1}找不到对应子对象,或对应子对象不是怪物组", m_PlayableUnitName, monsterGroupId, ELogModule.Playable);
			}
			else
			{
				m_MonsterGroupObjects.Add(item);
			}
		}
		if (m_MonsterGroupObjects.Count == 0)
		{
			MJLog.LogError("[{0}] 找不到对应的怪物组子对象,初始化失败！", m_PlayableUnitName, ELogModule.Playable);
			return false;
		}
		if (m_MonsterSpawnIntervals == null)
		{
			m_MonsterSpawnIntervals = CollectionPool<List<float>, float>.Get();
		}
		m_MonsterSpawnIntervals.Clear();
		m_MonsterSpawnIntervals.AddRange(initData.monsterSpawnIntervals);
		if (m_MonsterSpawnIntervals.Count < m_MonsterGroupObjects.Count)
		{
			m_MonsterSpawnIntervals.Insert(0, 0f);
		}
		if (m_MonsterSpawnIntervals.Count < m_MonsterGroupObjects.Count)
		{
			for (int i = m_MonsterSpawnIntervals.Count; i < m_MonsterGroupObjects.Count; i++)
			{
				m_MonsterSpawnIntervals.Insert(i, m_MonsterSpawnIntervals.get_Item(i - 1));
			}
		}
		return true;
	}

	public void StartSpawning()
	{
		isRunning = true;
		m_CurMonsterWave = 0;
		m_NextMonsterGroupSpawnTime = -1f;
		if (m_AliveMonsterInstanceComponents == null)
		{
			m_AliveMonsterInstanceComponents = CollectionPool<HashSet<EnemyGroupInstanceComponent>, EnemyGroupInstanceComponent>.Get();
		}
		m_AliveMonsterInstanceComponents.Clear();
		m_StrategyOnStart?.Invoke();
	}

	public void ResetGuardData()
	{
		isRunning = false;
		if (m_MonsterGroupObjects != null)
		{
			foreach (PlayableObjectSpawner monsterGroupObject in m_MonsterGroupObjects)
			{
				if (monsterGroupObject == null)
				{
					continue;
				}
				EnemyGroupInstanceComponent enemyGroupInstanceComponent = monsterGroupObject.sealedUnit?.GetComponent<EnemyGroupInstanceComponent>();
				if (enemyGroupInstanceComponent != null)
				{
					enemyGroupInstanceComponent.EventOnInstanceCreated -= OnMonsterGroupCreated;
					enemyGroupInstanceComponent.OnLastEnemyDying -= OnMonsterLastEnemyDying;
					if (enemyGroupInstanceComponent.enemyGroup != null)
					{
						enemyGroupInstanceComponent.enemyGroup.EventOnEnemyRemoved.Remove(OnMonsterRemoved);
					}
					if (enemyGroupInstanceComponent.createState == EPlayableObjInstanceCreateState.Created || enemyGroupInstanceComponent.createState == EPlayableObjInstanceCreateState.Creating)
					{
						enemyGroupInstanceComponent.DestroyInstance();
					}
				}
			}
		}
		m_SpawnedMonsterObjectIndexes?.Clear();
		m_AliveMonsterInstanceComponents?.Clear();
		m_NextMonsterGroupSpawnTime = -1f;
		m_CurMonsterWave = 0;
	}

	public void UpdateSpawning(float deltaTime)
	{
		if (isRunning && m_NextMonsterGroupSpawnTime >= 0f)
		{
			m_NextMonsterGroupSpawnTime -= deltaTime;
			if (m_NextMonsterGroupSpawnTime <= 0f)
			{
				SpawnNextMonsterGroup();
			}
		}
	}

	public void StartFadeEnemy()
	{
		foreach (EnemyGroupInstanceComponent aliveMonsterInstanceComponent in m_AliveMonsterInstanceComponents)
		{
			if (aliveMonsterInstanceComponent != null && aliveMonsterInstanceComponent.enemyGroup != null)
			{
				EnemyGroupUnit enemyGroup = aliveMonsterInstanceComponent.enemyGroup;
				int maxEnemyCount = enemyGroup.MaxEnemyCount;
				for (int i = 0; i < maxEnemyCount; i++)
				{
					enemyGroup.GetEnemyUnitByEnemyIndex(i)?.Disappear();
				}
			}
		}
	}

	public void SetTargetEntityToAll(EntityHandle targetEntityHandle)
	{
		if (targetEntityHandle == null || !(targetEntityHandle.entity is MonsterEntity monsterEntity))
		{
			return;
		}
		int entityId = monsterEntity.data.entityId;
		foreach (EnemyGroupInstanceComponent aliveMonsterInstanceComponent in m_AliveMonsterInstanceComponents)
		{
			EnemyGroupUnit enemyGroup = aliveMonsterInstanceComponent.enemyGroup;
			SetTargetEntityToMonster(enemyGroup, entityId);
		}
	}

	public void SetTargetEntityToMonster(EnemyGroupUnit enemyGroupUnit, int entityId)
	{
		if (enemyGroupUnit == null)
		{
			return;
		}
		int maxEnemyCount = enemyGroupUnit.MaxEnemyCount;
		for (int i = 0; i < maxEnemyCount; i++)
		{
			EnemyUnit enemyUnitByEnemyIndex = enemyGroupUnit.GetEnemyUnitByEnemyIndex(i);
			if (enemyUnitByEnemyIndex.IsAlive() && enemyUnitByEnemyIndex.monsterEntity != null)
			{
				enemyUnitByEnemyIndex.monsterEntity.GetEntity<MonsterEntity>()?.worldData.PropertyVariable.SetRuntimeData("targetEntity", entityId);
			}
		}
	}

	public bool InitializeByTags(PlayableMonsterWaveInitByTagsData initData)
	{
		m_TagInitData = initData;
		m_UseTagMode = true;
		m_PlayableUnitName = (string.IsNullOrEmpty(initData.playableUnitName) ? "MonsterWaveComponent" : initData.playableUnitName);
		if (playableUnit == null)
		{
			MJLog.LogError("[{0}] 未找到所属对应玩法实例,InitializeByTags失败！", m_PlayableUnitName, ELogModule.Playable);
			return false;
		}
		if (initData.waveTags == null || initData.waveTags.Length == 0)
		{
			MJLog.LogError("[{0}] 未配置waveTags,InitializeByTags失败！", m_PlayableUnitName, ELogModule.Playable);
			return false;
		}
		if (m_WaveGroups == null)
		{
			m_WaveGroups = new List<List<PlayableObjectSpawner>>();
		}
		m_WaveGroups.Clear();
		if (m_SpawnedMonsterObjectIndexes == null)
		{
			m_SpawnedMonsterObjectIndexes = CollectionPool<HashSet<int>, int>.Get();
		}
		m_SpawnedMonsterObjectIndexes.Clear();
		List<PlayableObjectBase> resultList = new List<PlayableObjectBase>();
		string[] waveTags = initData.waveTags;
		foreach (string text in waveTags)
		{
			resultList.Clear();
			if (!playableUnit.TryGetPlayableObjects(text, ref resultList) || resultList.Count == 0)
			{
				MJLog.LogError("[{0}] tag:{1} 找不到对应子对象", m_PlayableUnitName, text, ELogModule.Playable);
				continue;
			}
			List<PlayableObjectSpawner> list = new List<PlayableObjectSpawner>();
			foreach (PlayableObjectBase item2 in resultList)
			{
				if (item2 is PlayableObjectSpawner item && item2.IsEnemyGroup())
				{
					list.Add(item);
				}
			}
			if (list.Count > 0)
			{
				m_WaveGroups.Add(list);
			}
			else
			{
				MJLog.LogError("[{0}] tag:{1} 没有有效的怪物组子对象", m_PlayableUnitName, text, ELogModule.Playable);
			}
		}
		if (m_WaveGroups.Count == 0)
		{
			MJLog.LogError("[{0}] 找不到任何有效的怪物组波次,InitializeByTags失败！", m_PlayableUnitName, ELogModule.Playable);
			return false;
		}
		m_CurMonsterWave = 0;
		return true;
	}

	public void SpawnNextWaveGroup()
	{
		if (!m_UseTagMode)
		{
			MJLog.LogError("[{0}] SpawnNextWaveGroup只能在Tag模式下使用", m_PlayableUnitName, ELogModule.Playable);
		}
		else
		{
			if (m_CurMonsterWave >= m_WaveGroups.Count)
			{
				return;
			}
			List<PlayableObjectSpawner> list = m_WaveGroups.get_Item(m_CurMonsterWave);
			m_CurSpawningWaveIndex = m_CurMonsterWave;
			m_CurWaveGroupAllEnemyPendingCount = list.Count;
			if (m_AliveMonsterInstanceComponents == null)
			{
				m_AliveMonsterInstanceComponents = CollectionPool<HashSet<EnemyGroupInstanceComponent>, EnemyGroupInstanceComponent>.Get();
			}
			foreach (PlayableObjectSpawner item in list)
			{
				item.RegisterInstanceCreateCallback(OnTagModeMonsterGroupCreated, invokeCallbackIfCreated: true);
				item.CreateInstance();
			}
			m_CurMonsterWave++;
		}
	}

	private void OnTagModeMonsterGroupCreated(AzurUnitInstanceComponentBase instanceComponentBase)
	{
		instanceComponentBase.EventOnInstanceCreated -= OnTagModeMonsterGroupCreated;
		int capturedWaveIndex;
		if (instanceComponentBase is EnemyGroupInstanceComponent { enemyGroup: not null } enemyGroupInstanceComponent)
		{
			m_AliveMonsterInstanceComponents.Add(enemyGroupInstanceComponent);
			if (instanceComponentBase.belongObject != null)
			{
				m_SpawnedMonsterObjectIndexes.Add(instanceComponentBase.belongObject.id);
			}
			m_TagInitData.onEnemyGroupCreated?.Invoke(enemyGroupInstanceComponent);
			capturedWaveIndex = m_CurSpawningWaveIndex;
			enemyGroupInstanceComponent.OnAllEnemyCreated -= OnTagModeAllEnemyCreated;
			enemyGroupInstanceComponent.OnAllEnemyCreated += OnTagModeAllEnemyCreated;
		}
		void OnTagModeAllEnemyCreated(EnemyGroupInstanceComponent comp)
		{
			comp.OnAllEnemyCreated -= OnTagModeAllEnemyCreated;
			m_CurWaveGroupAllEnemyPendingCount--;
			if (m_CurWaveGroupAllEnemyPendingCount <= 0)
			{
				m_TagInitData.onWaveAllEnemyCreated?.Invoke(capturedWaveIndex);
			}
		}
	}

	public void ResetTagModeData()
	{
		if (!m_UseTagMode)
		{
			return;
		}
		if (m_WaveGroups != null)
		{
			foreach (List<PlayableObjectSpawner> waveGroup in m_WaveGroups)
			{
				foreach (PlayableObjectSpawner item in waveGroup)
				{
					EnemyGroupInstanceComponent enemyGroupInstanceComponent = item?.sealedUnit?.GetComponent<EnemyGroupInstanceComponent>();
					if (enemyGroupInstanceComponent != null)
					{
						enemyGroupInstanceComponent.EventOnInstanceCreated -= OnTagModeMonsterGroupCreated;
						if (enemyGroupInstanceComponent.createState == EPlayableObjInstanceCreateState.Created || enemyGroupInstanceComponent.createState == EPlayableObjInstanceCreateState.Creating)
						{
							enemyGroupInstanceComponent.DestroyInstance();
						}
					}
				}
			}
		}
		m_SpawnedMonsterObjectIndexes?.Clear();
		m_AliveMonsterInstanceComponents?.Clear();
		m_CurMonsterWave = 0;
		m_CurWaveGroupAllEnemyPendingCount = 0;
		m_CurSpawningWaveIndex = 0;
	}

	private void SetupStrategyBehaviors(EMonsterSpawnStrategy spawnStrategy)
	{
		switch (spawnStrategy)
		{
		case EMonsterSpawnStrategy.TimeLimitGuard:
			m_CheckSpawnerIntervals = true;
			m_StrategyOnStart = WaitToSpawnNextMonsterGroup;
			m_StrategyOnWaveSpawned = WaitToSpawnNextMonsterGroup;
			m_StrategyOnWaveCleared = SpawnNextMonsterGroup;
			break;
		case EMonsterSpawnStrategy.ShieldProtect:
			m_CheckSpawnerIntervals = false;
			m_StrategyOnStart = SpawnNextMonsterGroup;
			m_StrategyOnWaveSpawned = null;
			m_StrategyOnWaveCleared = WaitToSpawnNextMonsterGroup;
			break;
		}
	}

	private void SpawnNextMonsterGroup()
	{
		if (isRunning && m_CurMonsterWave < m_MonsterGroupObjects.Count)
		{
			PlayableObjectSpawner playableObject = m_MonsterGroupObjects.get_Item(m_CurMonsterWave);
			playableObject.RegisterInstanceCreateCallback(OnMonsterGroupCreated, invokeCallbackIfCreated: true);
			playableObject.CreateInstance();
			m_CurMonsterWave++;
			if (m_NextMonsterGroupSpawnTime > 0f)
			{
				m_NextMonsterGroupSpawnTime = -1f;
			}
			m_StrategyOnWaveSpawned?.Invoke();
		}
	}

	private void WaitToSpawnNextMonsterGroup()
	{
		m_NextMonsterGroupSpawnTime = -1f;
		if (isRunning && m_CurMonsterWave < m_MonsterGroupObjects.Count)
		{
			float num = m_MonsterSpawnIntervals.get_Item(m_CurMonsterWave);
			if (Mathf.Approximately(num, 0f))
			{
				SpawnNextMonsterGroup();
			}
			else
			{
				m_NextMonsterGroupSpawnTime = num;
			}
		}
	}

	private void OnMonsterLastEnemyDying(EnemyGroupInstanceComponent enemyGroupInstanceComponent)
	{
		enemyGroupInstanceComponent.OnLastEnemyDying -= OnMonsterLastEnemyDying;
		if (enemyGroupInstanceComponent.enemyGroup != null)
		{
			enemyGroupInstanceComponent.enemyGroup.EventOnEnemyRemoved.Remove(OnMonsterRemoved);
		}
		_ = enemyGroupInstanceComponent.belongObject;
		m_AliveMonsterInstanceComponents.Remove(enemyGroupInstanceComponent);
		if (m_AliveMonsterInstanceComponents.Count == 0)
		{
			m_StrategyOnWaveCleared?.Invoke();
			if (m_SpawnedMonsterObjectIndexes.Count >= m_MonsterGroupObjects.Count && m_AliveMonsterInstanceComponents.Count == 0)
			{
				m_InitData.onAllWaveEnemyDying?.Invoke();
			}
		}
	}

	private void OnMonsterRemoved(EnemyGroupUnit enemyGroupUnit, int index)
	{
		m_InitData.onEnemyRemoved?.Invoke(enemyGroupUnit, index);
	}

	private void OnMonsterGroupCreated(AzurUnitInstanceComponentBase instanceComponentBase)
	{
		instanceComponentBase.EventOnInstanceCreated -= OnMonsterGroupCreated;
		if (!(instanceComponentBase is EnemyGroupInstanceComponent { enemyGroup: var enemyGroup } enemyGroupInstanceComponent))
		{
			m_InitData.onEnemyGroupCreated?.Invoke(null);
			return;
		}
		if (enemyGroup == null)
		{
			m_InitData.onEnemyGroupCreated?.Invoke(null);
			return;
		}
		PlayableObjectSpawner belongObject = instanceComponentBase.belongObject;
		enemyGroupInstanceComponent.OnLastEnemyDying -= OnMonsterLastEnemyDying;
		enemyGroupInstanceComponent.OnLastEnemyDying += OnMonsterLastEnemyDying;
		enemyGroup.EventOnEnemyRemoved.Add(OnMonsterRemoved);
		m_AliveMonsterInstanceComponents.Add(enemyGroupInstanceComponent);
		m_SpawnedMonsterObjectIndexes.Add(belongObject.id);
		m_InitData.onEnemyGroupCreated?.Invoke(enemyGroupInstanceComponent);
	}
}
