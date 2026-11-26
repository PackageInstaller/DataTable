using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine.Pool;

namespace Azur.Gameplay.WorldPlayable.CountSheep;

internal sealed class CountSheepWaveController
{
	private sealed class WaveRuntime
	{
		public readonly string tag;

		public readonly List<PlayableObjectSpawner> spawners;

		public CountSheepWaveState state;

		public int nextSpawnerIndex;

		public int pendingSpawnerCount;

		public int preparedSpawnerCount;

		public WaveRuntime(string waveTag, int spawnerCapacity)
		{
			tag = waveTag;
			spawners = new List<PlayableObjectSpawner>(spawnerCapacity);
			state = CountSheepWaveState.NotStarted;
		}
	}

	private readonly List<WaveRuntime> m_Waves = new List<WaveRuntime>();

	private readonly Dictionary<int, int> m_WaveIndexByObjectId = new Dictionary<int, int>();

	private readonly HashSet<int> m_PreparedObjectIds = new HashSet<int>();

	private readonly HashSet<int> m_InFlightObjectIds = new HashSet<int>(2);

	private readonly List<WorldUnitInstanceComponent> m_PendingNpcGraphStarts = new List<WorldUnitInstanceComponent>(2);

	private PlayableUnit m_PlayableUnit;

	private Action<int, AzurUnitInstanceComponentBase> m_OnSpawnerPrepared;

	private Action<int> m_OnWavePrepared;

	private Action m_OnAllWavesPrepared;

	private Action<int> m_OnWavePrepareFailed;

	private int m_ReadyWaveCount;

	private int m_HeadWaveCount;

	private int m_NextHeadWaveIndex;

	private int m_StreamingWaveIndex;

	private int m_InFlightSpawnerCount;

	private bool m_IsPreparing;

	private bool m_HasFailed;

	public int waveCount => m_Waves.Count;

	public bool allWavesReady
	{
		get
		{
			if (m_Waves.Count > 0)
			{
				return m_ReadyWaveCount == m_Waves.Count;
			}
			return false;
		}
	}

	public bool hasFailed => m_HasFailed;

	public bool Initialize(PlayableUnit playableUnit, string[] waveTags, Action<int, AzurUnitInstanceComponentBase> onSpawnerPrepared, Action<int> onWavePrepared, Action onAllWavesPrepared, Action<int> onWavePrepareFailed)
	{
		Reset();
		if (playableUnit == null || waveTags == null || waveTags.Length == 0)
		{
			MJLog.LogError("[CountSheep] invalid wave preload configuration", ELogModule.Playable);
			return false;
		}
		m_PlayableUnit = playableUnit;
		m_OnSpawnerPrepared = onSpawnerPrepared;
		m_OnWavePrepared = onWavePrepared;
		m_OnAllWavesPrepared = onAllWavesPrepared;
		m_OnWavePrepareFailed = onWavePrepareFailed;
		List<PlayableObjectBase> resultList = CollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
		try
		{
			for (int i = 0; i < waveTags.Length; i++)
			{
				string text = waveTags[i];
				resultList.Clear();
				if (string.IsNullOrEmpty(text) || !playableUnit.TryGetPlayableObjects(text, ref resultList))
				{
					MJLog.LogError("[CountSheep][{0}] wave tag:{1} has no playable objects", playableUnit.id, text, ELogModule.Playable);
					ClearDefinition();
					return false;
				}
				WaveRuntime waveRuntime = new WaveRuntime(text, resultList.Count);
				for (int j = 0; j < resultList.Count; j++)
				{
					if (resultList.get_Item(j) is PlayableObjectSpawner playableObjectSpawner)
					{
						if (!m_WaveIndexByObjectId.TryAdd(playableObjectSpawner.id, i))
						{
							MJLog.LogError("[CountSheep][{0}] playable object:{1} is configured in multiple waves", playableUnit.id, playableObjectSpawner.id, ELogModule.Playable);
							ClearDefinition();
							return false;
						}
						waveRuntime.spawners.Add(playableObjectSpawner);
					}
				}
				if (waveRuntime.spawners.Count == 0)
				{
					MJLog.LogError("[CountSheep][{0}] wave tag:{1} has no spawners", playableUnit.id, text, ELogModule.Playable);
					ClearDefinition();
					return false;
				}
				m_Waves.Add(waveRuntime);
			}
		}
		finally
		{
			resultList.Clear();
			CollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList);
		}
		return true;
	}

	public bool IsWaveReady(int waveIndex)
	{
		if (waveIndex < 0 || waveIndex >= m_Waves.Count)
		{
			return false;
		}
		CountSheepWaveState state = m_Waves.get_Item(waveIndex).state;
		if (state != CountSheepWaveState.Ready)
		{
			return state == CountSheepWaveState.Active;
		}
		return true;
	}

	public bool AreWavesReadyThrough(int lastWaveIndex)
	{
		if (lastWaveIndex < 0 || lastWaveIndex >= m_Waves.Count)
		{
			return false;
		}
		for (int i = 0; i <= lastWaveIndex; i++)
		{
			if (!IsWaveReady(i))
			{
				return false;
			}
		}
		return true;
	}

	public string BuildDebugInfo()
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		stringBuilder.Append("preparing:").Append(m_IsPreparing).Append(", failed:")
			.Append(m_HasFailed)
			.Append(", readyWaves:")
			.Append(m_ReadyWaveCount)
			.Append('/')
			.Append(m_Waves.Count)
			.Append(", inFlightSpawners:")
			.Append(m_InFlightSpawnerCount);
		for (int i = 0; i < m_Waves.Count; i++)
		{
			WaveRuntime waveRuntime = m_Waves.get_Item(i);
			stringBuilder.Append(" | wave:").Append(i).Append(" tag:")
				.Append(waveRuntime.tag)
				.Append(" state:")
				.Append(waveRuntime.state)
				.Append(" spawners:")
				.Append(waveRuntime.nextSpawnerIndex)
				.Append('/')
				.Append(waveRuntime.spawners.Count)
				.Append(" pending:")
				.Append(waveRuntime.pendingSpawnerCount)
				.Append(" prepared:")
				.Append(waveRuntime.preparedSpawnerCount);
		}
		if (m_InFlightObjectIds.Count > 0)
		{
			stringBuilder.Append(" | inFlightObjects:").Append(string.Join(",", m_InFlightObjectIds));
		}
		return stringBuilder.ToString();
	}

	public void BeginPrepareWaves(int headWaveCount)
	{
		if (!m_IsPreparing && !allWavesReady && m_Waves.Count != 0)
		{
			m_IsPreparing = true;
			m_HasFailed = false;
			m_ReadyWaveCount = 0;
			m_HeadWaveCount = Math.Min(Math.Max(headWaveCount, 1), m_Waves.Count);
			m_NextHeadWaveIndex = 0;
			m_StreamingWaveIndex = m_HeadWaveCount;
			m_InFlightSpawnerCount = 0;
			m_PreparedObjectIds.Clear();
			m_InFlightObjectIds.Clear();
			for (int i = 0; i < m_Waves.Count; i++)
			{
				WaveRuntime waveRuntime = m_Waves.get_Item(i);
				waveRuntime.state = CountSheepWaveState.NotStarted;
				waveRuntime.nextSpawnerIndex = 0;
				waveRuntime.pendingSpawnerCount = 0;
				waveRuntime.preparedSpawnerCount = 0;
			}
		}
	}

	public void PumpPrepareRequests(int maxStarts, int maxInFlight)
	{
		TryStartPendingNpcGraphs();
		if (!m_IsPreparing || m_HasFailed || maxStarts <= 0 || maxInFlight <= 0)
		{
			return;
		}
		int num = 0;
		int waveIndex;
		PlayableObjectSpawner spawner;
		while (m_IsPreparing && !m_HasFailed && num < maxStarts && m_InFlightSpawnerCount < maxInFlight && TryGetNextSpawner(out waveIndex, out spawner))
		{
			WaveRuntime waveRuntime = m_Waves.get_Item(waveIndex);
			waveRuntime.nextSpawnerIndex++;
			waveRuntime.pendingSpawnerCount++;
			if (waveRuntime.state == CountSheepWaveState.NotStarted)
			{
				waveRuntime.state = CountSheepWaveState.Loading;
			}
			m_InFlightObjectIds.Add(spawner.id);
			m_InFlightSpawnerCount++;
			num++;
			PrepareSpawner(spawner);
		}
	}

	private bool TryGetNextSpawner(out int waveIndex, out PlayableObjectSpawner spawner)
	{
		if (!AreWavesReadyThrough(m_HeadWaveCount - 1))
		{
			return TryGetNextHeadSpawner(out waveIndex, out spawner);
		}
		while (m_StreamingWaveIndex < m_Waves.Count)
		{
			WaveRuntime waveRuntime = m_Waves.get_Item(m_StreamingWaveIndex);
			if (waveRuntime.state == CountSheepWaveState.Ready || waveRuntime.state == CountSheepWaveState.Active)
			{
				m_StreamingWaveIndex++;
				continue;
			}
			if (waveRuntime.state == CountSheepWaveState.Failed || waveRuntime.nextSpawnerIndex >= waveRuntime.spawners.Count)
			{
				break;
			}
			waveIndex = m_StreamingWaveIndex;
			spawner = waveRuntime.spawners.get_Item(waveRuntime.nextSpawnerIndex);
			return true;
		}
		waveIndex = -1;
		spawner = null;
		return false;
	}

	private bool TryGetNextHeadSpawner(out int waveIndex, out PlayableObjectSpawner spawner)
	{
		for (int i = 0; i < m_HeadWaveCount; i++)
		{
			int num = (m_NextHeadWaveIndex + i) % m_HeadWaveCount;
			WaveRuntime waveRuntime = m_Waves.get_Item(num);
			if (waveRuntime.state != CountSheepWaveState.Failed && waveRuntime.nextSpawnerIndex < waveRuntime.spawners.Count)
			{
				waveIndex = num;
				spawner = waveRuntime.spawners.get_Item(waveRuntime.nextSpawnerIndex);
				m_NextHeadWaveIndex = (num + 1) % m_HeadWaveCount;
				return true;
			}
		}
		waveIndex = -1;
		spawner = null;
		return false;
	}

	public bool ActivateWave(int waveIndex)
	{
		if (waveIndex < 0 || waveIndex >= m_Waves.Count)
		{
			return false;
		}
		WaveRuntime waveRuntime = m_Waves.get_Item(waveIndex);
		if (waveRuntime.state == CountSheepWaveState.Active)
		{
			return true;
		}
		if (waveRuntime.state != CountSheepWaveState.Ready)
		{
			MJLog.LogError("[CountSheep][{0}] activate wave before ready. wave:{1}, state:{2}", m_PlayableUnit.id, waveIndex, waveRuntime.state, ELogModule.Playable);
			return false;
		}
		for (int i = 0; i < waveRuntime.spawners.Count; i++)
		{
			SetSpawnerVisible(waveRuntime.spawners.get_Item(i), visible: true);
		}
		for (int j = 0; j < waveRuntime.spawners.Count; j++)
		{
			StartPrewarmedNpcGraphs(waveRuntime.spawners.get_Item(j));
		}
		waveRuntime.state = CountSheepWaveState.Active;
		return true;
	}

	public bool ResetActivationForReplay()
	{
		if (m_PlayableUnit == null || m_Waves.Count == 0 || m_HasFailed)
		{
			MJLog.LogError("[CountSheep] wave controller cannot reset activation for replay. preparing:{0}, failed:{1}, ready:{2}/{3}", m_IsPreparing, m_HasFailed, m_ReadyWaveCount, m_Waves.Count, ELogModule.Playable);
			return false;
		}
		for (int i = 0; i < m_Waves.Count; i++)
		{
			CountSheepWaveState state = m_Waves.get_Item(i).state;
			if (state != CountSheepWaveState.Loading && state != CountSheepWaveState.Ready && state != CountSheepWaveState.Active)
			{
				MJLog.LogError("[CountSheep][{0}] wave cannot reset for replay. wave:{1}, state:{2}", m_PlayableUnit.id, i, state, ELogModule.Playable);
				return false;
			}
		}
		for (int j = 0; j < m_Waves.Count; j++)
		{
			WaveRuntime waveRuntime = m_Waves.get_Item(j);
			if (waveRuntime.state != CountSheepWaveState.Loading)
			{
				for (int k = 0; k < waveRuntime.spawners.Count; k++)
				{
					PlayableObjectSpawner playableObjectSpawner = waveRuntime.spawners.get_Item(k);
					playableObjectSpawner.SetIgnoreAoi(ignore: true);
					SetPrewarmedNpcGraphAutoStart(playableObjectSpawner, disable: true);
					PausePrewarmedNpcGraphs(playableObjectSpawner);
					SetSpawnerVisible(playableObjectSpawner, visible: false);
				}
				waveRuntime.state = CountSheepWaveState.Ready;
				waveRuntime.pendingSpawnerCount = 0;
			}
		}
		m_PendingNpcGraphStarts.Clear();
		return true;
	}

	public void Reset()
	{
		for (int i = 0; i < m_Waves.Count; i++)
		{
			WaveRuntime waveRuntime = m_Waves.get_Item(i);
			List<PlayableObjectSpawner> spawners = waveRuntime.spawners;
			bool flag = waveRuntime.state != CountSheepWaveState.NotStarted;
			for (int j = 0; j < spawners.Count; j++)
			{
				PlayableObjectSpawner playableObjectSpawner = spawners.get_Item(j);
				playableObjectSpawner.OnAzurUnitCreated -= OnSpawnerUnitCreated;
				playableObjectSpawner.UnregisterInstanceCreateCallback(OnInstanceCreated);
				SetPrewarmedNpcGraphAutoStart(playableObjectSpawner, disable: false);
				SetSpawnerVisible(playableObjectSpawner, visible: true);
				if (flag)
				{
					playableObjectSpawner.SetIgnoreAoi(ignore: false);
				}
				AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = playableObjectSpawner.sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
				if (azurUnitInstanceComponentBase != null && (azurUnitInstanceComponentBase.createState == EPlayableObjInstanceCreateState.Created || azurUnitInstanceComponentBase.createState == EPlayableObjInstanceCreateState.Creating || azurUnitInstanceComponentBase.createState == EPlayableObjInstanceCreateState.WaitingServerVerify))
				{
					azurUnitInstanceComponentBase.DestroyInstance();
				}
			}
		}
		ClearDefinition();
	}

	private void PrepareSpawner(PlayableObjectSpawner spawner)
	{
		spawner.SetIgnoreAoi(ignore: true);
		SetSpawnerVisible(spawner, visible: false);
		if (!spawner.RegisterInstanceCreateCallback(OnInstanceCreated, invokeCallbackIfCreated: true))
		{
			FailWave(spawner.id);
		}
		else if (spawner.sealedUnit == null)
		{
			spawner.OnAzurUnitCreated -= OnSpawnerUnitCreated;
			spawner.OnAzurUnitCreated += OnSpawnerUnitCreated;
		}
		else
		{
			CreateSpawnerInstance(spawner);
		}
	}

	private void OnSpawnerUnitCreated(PlayableObjectSpawner spawner)
	{
		spawner.OnAzurUnitCreated -= OnSpawnerUnitCreated;
		if (m_IsPreparing && !m_HasFailed && m_InFlightObjectIds.Contains(spawner.id))
		{
			spawner.SetIgnoreAoi(ignore: true);
			SetSpawnerVisible(spawner, visible: false);
			AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = spawner.sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
			if (azurUnitInstanceComponentBase == null)
			{
				FailWave(spawner.id);
				return;
			}
			azurUnitInstanceComponentBase.EventOnInstanceCreated -= OnInstanceCreated;
			azurUnitInstanceComponentBase.EventOnInstanceCreated += OnInstanceCreated;
			CreateSpawnerInstance(spawner);
		}
	}

	private void CreateSpawnerInstance(PlayableObjectSpawner spawner)
	{
		AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = spawner.sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
		if (azurUnitInstanceComponentBase == null)
		{
			FailWave(spawner.id);
			return;
		}
		SetPrewarmedNpcGraphAutoStart(azurUnitInstanceComponentBase as WorldUnitInstanceComponent, disable: true);
		if (azurUnitInstanceComponentBase.createState != EPlayableObjInstanceCreateState.Created)
		{
			azurUnitInstanceComponentBase.CreateInstance();
		}
	}

	private void OnInstanceCreated(AzurUnitInstanceComponentBase instanceComp)
	{
		instanceComp.EventOnInstanceCreated -= OnInstanceCreated;
		if (!m_IsPreparing || m_HasFailed)
		{
			return;
		}
		PlayableObjectSpawner belongObject = instanceComp.belongObject;
		if (belongObject == null)
		{
			MJLog.LogError("[CountSheep] created spawner has no wave mapping", ELogModule.Playable);
			m_IsPreparing = false;
			m_HasFailed = true;
			m_OnWavePrepareFailed?.Invoke(-1);
		}
		else
		{
			if (!m_InFlightObjectIds.Contains(belongObject.id))
			{
				return;
			}
			if (!m_WaveIndexByObjectId.TryGetValue(belongObject.id, out var value))
			{
				MJLog.LogError("[CountSheep] created spawner has no wave mapping", ELogModule.Playable);
				m_IsPreparing = false;
				m_HasFailed = true;
				m_OnWavePrepareFailed?.Invoke(-1);
			}
			else
			{
				if (!m_PreparedObjectIds.Add(belongObject.id))
				{
					return;
				}
				bool num = instanceComp is EnemyGroupInstanceComponent enemyGroupInstanceComponent && enemyGroupInstanceComponent.enemyGroup != null;
				WorldUnitInstanceComponent worldUnitInstanceComponent = instanceComp as WorldUnitInstanceComponent;
				bool flag = worldUnitInstanceComponent != null && worldUnitInstanceComponent.entityHandle != null && worldUnitInstanceComponent.entityHandle.IsValid();
				if (!num && !flag)
				{
					MJLog.LogError("[CountSheep][{0}] unsupported or invalid spawner instance. object:{1}, type:{2}", m_PlayableUnit.id, belongObject.id, instanceComp.GetType().Name, ELogModule.Playable);
					FailWave(belongObject.id);
					return;
				}
				if (flag)
				{
					PausePrewarmedNpcGraphs(worldUnitInstanceComponent);
				}
				CompleteInFlightSpawner(belongObject.id, value);
				m_OnSpawnerPrepared?.Invoke(value, instanceComp);
				WaveRuntime waveRuntime = m_Waves.get_Item(value);
				waveRuntime.preparedSpawnerCount++;
				if (waveRuntime.nextSpawnerIndex >= waveRuntime.spawners.Count && waveRuntime.pendingSpawnerCount <= 0 && waveRuntime.preparedSpawnerCount >= waveRuntime.spawners.Count)
				{
					waveRuntime.state = CountSheepWaveState.Ready;
					m_ReadyWaveCount++;
					m_OnWavePrepared?.Invoke(value);
					if (m_ReadyWaveCount == m_Waves.Count)
					{
						m_IsPreparing = false;
						m_OnAllWavesPrepared?.Invoke();
					}
				}
			}
		}
	}

	private void FailWave(int playableObjectId)
	{
		if (m_WaveIndexByObjectId.TryGetValue(playableObjectId, out var value))
		{
			CompleteInFlightSpawner(playableObjectId, value);
			WaveRuntime waveRuntime = m_Waves.get_Item(value);
			if (waveRuntime.state != CountSheepWaveState.Failed)
			{
				waveRuntime.state = CountSheepWaveState.Failed;
				m_IsPreparing = false;
				m_HasFailed = true;
				MJLog.LogError("[CountSheep][{0}] wave prepare failed. wave:{1}, tag:{2}, object:{3}", m_PlayableUnit.id, value, waveRuntime.tag, playableObjectId, ELogModule.Playable);
				m_OnWavePrepareFailed?.Invoke(value);
			}
		}
	}

	private void CompleteInFlightSpawner(int playableObjectId, int waveIndex)
	{
		if (!m_InFlightObjectIds.Remove(playableObjectId))
		{
			return;
		}
		if (m_InFlightSpawnerCount > 0)
		{
			m_InFlightSpawnerCount--;
		}
		if (waveIndex >= 0 && waveIndex < m_Waves.Count)
		{
			WaveRuntime waveRuntime = m_Waves.get_Item(waveIndex);
			if (waveRuntime.pendingSpawnerCount > 0)
			{
				waveRuntime.pendingSpawnerCount--;
			}
		}
	}

	private static void SetSpawnerVisible(PlayableObjectSpawner spawner, bool visible)
	{
		(spawner.sealedUnit?.GetComponent<AzurUnitVisibleComponent>())?.SetVisible(visible, EEntityHideSource.PlayablePreloadHide);
	}

	private static void SetPrewarmedNpcGraphAutoStart(PlayableObjectSpawner spawner, bool disable)
	{
		SetPrewarmedNpcGraphAutoStart(spawner.sealedUnit?.GetComponent<WorldUnitInstanceComponent>(), disable);
	}

	private static void SetPrewarmedNpcGraphAutoStart(WorldUnitInstanceComponent worldUnitComp, bool disable)
	{
		if (worldUnitComp != null && worldUnitComp.worldUnit?.BasicType == EWorldBasicType.NPC)
		{
			worldUnitComp.SetDisableGraphAutoStartOnCreate(disable);
		}
	}

	private static void PausePrewarmedNpcGraphs(PlayableObjectSpawner spawner)
	{
		PausePrewarmedNpcGraphs(spawner.sealedUnit?.GetComponent<WorldUnitInstanceComponent>());
	}

	private static void PausePrewarmedNpcGraphs(WorldUnitInstanceComponent worldUnitComp)
	{
		if (worldUnitComp == null || !(worldUnitComp.entity is NpcEntity { worldData: not null, worldData: var worldData } npcEntity))
		{
			return;
		}
		bool flag = worldData.AIId > 0 && worldData.fsmId == 0;
		bool flag2 = worldData.BlueprintId > 0;
		if (flag || flag2)
		{
			worldData.SetDisableGraphAutoStart(_disableGraphAutoStart: true);
			if (flag)
			{
				OperateNpcGraph(npcEntity, GraphOwnerOperateData.GraphOwnerType.behaviourTree, GraphOwnerOperateData.OperateType.Pause);
			}
			if (flag2)
			{
				OperateNpcGraph(npcEntity, GraphOwnerOperateData.GraphOwnerType.flow, GraphOwnerOperateData.OperateType.Pause);
			}
		}
	}

	private void StartPrewarmedNpcGraphs(PlayableObjectSpawner spawner)
	{
		WorldUnitInstanceComponent worldUnitInstanceComponent = spawner.sealedUnit?.GetComponent<WorldUnitInstanceComponent>();
		if (!TryStartPrewarmedNpcGraphs(worldUnitInstanceComponent))
		{
			m_PendingNpcGraphStarts.Add(worldUnitInstanceComponent);
		}
	}

	private void TryStartPendingNpcGraphs()
	{
		for (int num = m_PendingNpcGraphStarts.Count - 1; num >= 0; num--)
		{
			if (TryStartPrewarmedNpcGraphs(m_PendingNpcGraphStarts.get_Item(num)))
			{
				int index = m_PendingNpcGraphStarts.Count - 1;
				m_PendingNpcGraphStarts.set_Item(num, m_PendingNpcGraphStarts.get_Item(index));
				m_PendingNpcGraphStarts.RemoveAt(index);
			}
		}
	}

	private static bool TryStartPrewarmedNpcGraphs(WorldUnitInstanceComponent worldUnitComp)
	{
		if (worldUnitComp == null || !(worldUnitComp.entity is NpcEntity { worldData: not null, worldData: var worldData } npcEntity))
		{
			return true;
		}
		bool flag = worldData.AIId > 0 && worldData.fsmId == 0;
		bool flag2 = worldData.BlueprintId > 0;
		if (!flag && !flag2)
		{
			worldData.SetDisableGraphAutoStart(_disableGraphAutoStart: false);
			worldUnitComp.SetDisableGraphAutoStartOnCreate(disable: false);
			return true;
		}
		if ((flag && !IsNpcGraphInitialized(worldData.CurrentBevTreeRID)) || (flag2 && !IsNpcGraphInitialized(worldData.CurrentBlueprintRID)))
		{
			return false;
		}
		if (flag)
		{
			OperateNpcGraph(npcEntity, GraphOwnerOperateData.GraphOwnerType.behaviourTree, GraphOwnerOperateData.OperateType.Start);
		}
		if (flag2)
		{
			OperateNpcGraph(npcEntity, GraphOwnerOperateData.GraphOwnerType.flow, GraphOwnerOperateData.OperateType.Start);
		}
		worldData.SetDisableGraphAutoStart(_disableGraphAutoStart: false);
		worldUnitComp.SetDisableGraphAutoStartOnCreate(disable: false);
		return true;
	}

	private static bool IsNpcGraphInitialized(int graphOwnerRid)
	{
		if (graphOwnerRid > 0 && AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(graphOwnerRid, out var azurGraphOwner))
		{
			return azurGraphOwner.CheckInitialized();
		}
		return false;
	}

	private static void OperateNpcGraph(NpcEntity npcEntity, GraphOwnerOperateData.GraphOwnerType graphOwnerType, GraphOwnerOperateData.OperateType operateType)
	{
		GraphOwnerOperateData graphOwnerOperateData = ClassManager.Get<GraphOwnerOperateData>();
		try
		{
			graphOwnerOperateData.graphOwnerType = graphOwnerType;
			graphOwnerOperateData.operateType = operateType;
			npcEntity.Transmit(ETransmitType.GraphOwnerOperate, graphOwnerOperateData);
		}
		finally
		{
			ClassManager.Free(graphOwnerOperateData);
		}
	}

	private void ClearDefinition()
	{
		m_Waves.Clear();
		m_WaveIndexByObjectId.Clear();
		m_PreparedObjectIds.Clear();
		m_InFlightObjectIds.Clear();
		m_PendingNpcGraphStarts.Clear();
		m_PlayableUnit = null;
		m_OnSpawnerPrepared = null;
		m_OnWavePrepared = null;
		m_OnAllWavesPrepared = null;
		m_OnWavePrepareFailed = null;
		m_ReadyWaveCount = 0;
		m_HeadWaveCount = 0;
		m_NextHeadWaveIndex = 0;
		m_StreamingWaveIndex = 0;
		m_InFlightSpawnerCount = 0;
		m_IsPreparing = false;
		m_HasFailed = false;
	}
}
