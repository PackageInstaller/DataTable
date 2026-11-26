using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Pool;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableStageController : PlayableUnitComponent
{
	private int m_DynamicStageSidCounter = 100000;

	private Action<PlayableStage, EStageExitReason> m_StageExitInternalCb;

	private Dictionary<int, int> m_OverrideTypeDefaultStageIdMap;

	private Dictionary<int, bool> m_OverrideSkipStageTypeMap;

	private Dictionary<int, PlayableStage> m_StageMap;

	private HashSet<int> m_DynamicStages;

	private Dictionary<int, int> m_TypeDefaultStageIdMap;

	private HashSet<int> m_DefaultSkipStageTypes;

	private Action<PlayableStage, PlayableStage> m_OnStageChanged;

	private Action<PlayableStage> m_OnStageSkipped;

	private PlayableStage m_RunningStage;

	private int m_LastStageId;

	private int m_NextStageId;

	public PlayableStage runningStage => m_RunningStage;

	private PlayableStage AddStageInternal(int id, int stageType, float maxDuration, float minDuration, bool enableBlackMask, float blackMaskFadeTime)
	{
		if (m_StageMap.ContainsKey(id))
		{
			MJLog.LogError("创建玩法阶段时发现包含相同id的阶段配置,玩法id{0},配置id{1}", playableUnit.id, id, ELogModule.Playable);
			return null;
		}
		PlayableStage playableStage = ClassManager.Get<PlayableStage>();
		playableStage.Init(id, stageType, maxDuration, minDuration, enableBlackMask, blackMaskFadeTime, m_StageExitInternalCb, this);
		if (!playableStage.initialized)
		{
			ClassManager.Free(playableStage);
			return null;
		}
		m_StageMap.Add(id, playableStage);
		return playableStage;
	}

	private PlayableStage AddStageInternal(PlayableStageConfig stageCfg)
	{
		if (stageCfg == null)
		{
			return null;
		}
		if (stageCfg.id > 100000)
		{
			MJLog.LogError("创建玩法阶段时发现对应配置不合法,玩法id{0},配置id{1}", playableUnit.id, stageCfg.id, ELogModule.Playable);
			return null;
		}
		return AddStageInternal(stageCfg.id, stageCfg.stageType, stageCfg.maxDuration, stageCfg.minDuration, stageCfg.enableBlackMask, stageCfg.blackMaskFadeTime);
	}

	private PlayableStage AddDynamicStageInternal(int stageType, float maxDuration = 0f, float minDuration = 0f, bool enableBlackMask = false, float blackMaskFadeTime = 0f)
	{
		if (stageType == 0)
		{
			MJLog.LogError("创建玩法阶段时发现对应配置不合法,玩法id{0},配置id{1},配置备注:{2}", playableUnit.id, stageType, stageType, ELogModule.Playable);
			return null;
		}
		int num = ++m_DynamicStageSidCounter;
		PlayableStage playableStage = AddStageInternal(num, stageType, maxDuration, minDuration, enableBlackMask, blackMaskFadeTime);
		if (playableStage != null)
		{
			m_DynamicStages.Add(num);
		}
		return playableStage;
	}

	private void ReleaseAllStages()
	{
		if (m_StageMap == null)
		{
			return;
		}
		m_NextStageId = 0;
		List<int> list = CollectionPool<List<int>, int>.Get();
		list.Clear();
		list.AddRange(m_StageMap.Keys);
		foreach (int item in list)
		{
			PlayableStage playableStage = m_StageMap.get_Item(item);
			if (playableStage != null)
			{
				DisposeStage(playableStage);
			}
		}
		CollectionPool<List<int>, int>.Release(list);
		m_StageMap.Clear();
		m_DynamicStages.Clear();
	}

	private void ReleaseDynamicStages()
	{
		if (m_DynamicStages == null)
		{
			return;
		}
		foreach (int dynamicStage in m_DynamicStages)
		{
			if (m_StageMap.Remove(dynamicStage, out var value) && value != null)
			{
				DisposeStage(value);
			}
		}
		m_DynamicStages.Clear();
	}

	protected override void OnCreate()
	{
		if (m_StageMap == null)
		{
			m_StageMap = CollectionPool<Dictionary<int, PlayableStage>, KeyValuePair<int, PlayableStage>>.Get();
		}
		m_StageMap.Clear();
		if (m_DynamicStages == null)
		{
			m_DynamicStages = CollectionPool<HashSet<int>, int>.Get();
		}
		m_DynamicStages.Clear();
		if (m_TypeDefaultStageIdMap == null)
		{
			m_TypeDefaultStageIdMap = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		}
		m_TypeDefaultStageIdMap.Clear();
		if (m_DefaultSkipStageTypes == null)
		{
			m_DefaultSkipStageTypes = CollectionPool<HashSet<int>, int>.Get();
		}
		m_DefaultSkipStageTypes.Clear();
		if (m_OverrideTypeDefaultStageIdMap == null)
		{
			m_OverrideTypeDefaultStageIdMap = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		}
		m_OverrideTypeDefaultStageIdMap.Clear();
		if (m_OverrideSkipStageTypeMap == null)
		{
			m_OverrideSkipStageTypeMap = CollectionPool<Dictionary<int, bool>, KeyValuePair<int, bool>>.Get();
		}
		m_OverrideSkipStageTypeMap.Clear();
		m_StageExitInternalCb = OnStageExit;
	}

	protected override void OnDispose()
	{
		ReleaseAllStages();
		ResetPlayableNodeData();
		if (m_StageMap != null)
		{
			m_StageMap.Clear();
			CollectionPool<Dictionary<int, PlayableStage>, KeyValuePair<int, PlayableStage>>.Release(m_StageMap);
			m_StageMap = null;
		}
		if (m_DynamicStages != null)
		{
			m_DynamicStages.Clear();
			CollectionPool<HashSet<int>, int>.Release(m_DynamicStages);
			m_DynamicStages = null;
		}
		if (m_TypeDefaultStageIdMap != null)
		{
			m_TypeDefaultStageIdMap.Clear();
			CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(m_TypeDefaultStageIdMap);
			m_TypeDefaultStageIdMap = null;
		}
		if (m_DefaultSkipStageTypes != null)
		{
			m_DefaultSkipStageTypes.Clear();
			CollectionPool<HashSet<int>, int>.Release(m_DefaultSkipStageTypes);
			m_DefaultSkipStageTypes = null;
		}
		if (m_OverrideTypeDefaultStageIdMap != null)
		{
			m_OverrideTypeDefaultStageIdMap.Clear();
			CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(m_OverrideTypeDefaultStageIdMap);
			m_OverrideTypeDefaultStageIdMap = null;
		}
		if (m_OverrideSkipStageTypeMap != null)
		{
			m_OverrideSkipStageTypeMap.Clear();
			CollectionPool<Dictionary<int, bool>, KeyValuePair<int, bool>>.Release(m_OverrideSkipStageTypeMap);
			m_OverrideSkipStageTypeMap = null;
		}
		m_StageExitInternalCb = null;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!playableUnit.isRunning)
		{
			return;
		}
		foreach (PlayableStage value in m_StageMap.Values)
		{
			value.Update(deltaTime);
		}
	}

	public override void OnPlayableStart()
	{
		List<PlayableStage> list = CollectionPool<List<PlayableStage>, PlayableStage>.Get();
		list.Clear();
		list.AddRange(m_StageMap.Values);
		foreach (PlayableStage item in list)
		{
			item.OnPlayableStart();
		}
		CollectionPool<List<PlayableStage>, PlayableStage>.Release(list);
	}

	public override void OnPlayableStop()
	{
		List<PlayableStage> list = CollectionPool<List<PlayableStage>, PlayableStage>.Get();
		list.Clear();
		list.AddRange(m_StageMap.Values);
		foreach (PlayableStage item in list)
		{
			item.OnPlayableStop();
		}
		CollectionPool<List<PlayableStage>, PlayableStage>.Release(list);
	}

	public override void OnPlayableNodeStartInit(PlayableConfig config)
	{
		PlayableStageControlConfig playableStageControlConfig = config?.stageControlConfig;
		if (playableStageControlConfig == null || playableUnit == null || playableUnit.id == 0)
		{
			return;
		}
		if (playableStageControlConfig.stageConfigs != null)
		{
			foreach (PlayableStageConfig stageConfig in playableStageControlConfig.stageConfigs)
			{
				if (stageConfig != null)
				{
					AddStageInternal(stageConfig);
				}
			}
		}
		List<PlayableStageControlConfig.CustomStageTypeConfig> customStageTypeConfigs = playableStageControlConfig.customStageTypeConfigs;
		if (customStageTypeConfigs != null && customStageTypeConfigs.Count > 0)
		{
			foreach (PlayableStageControlConfig.CustomStageTypeConfig customStageTypeConfig in playableStageControlConfig.customStageTypeConfigs)
			{
				if (customStageTypeConfig.stageType > 50000)
				{
					MJLog.LogError("玩法阶段初始化时发现不合法的自定阶段类型,玩法id{0},类型id{1},类型名:{2}", playableUnit.id, customStageTypeConfig.stageType, customStageTypeConfig.name, ELogModule.Playable);
					continue;
				}
				if (m_StageMap.ContainsKey(customStageTypeConfig.defaultStageId))
				{
					m_TypeDefaultStageIdMap.TryAdd(customStageTypeConfig.stageType, customStageTypeConfig.defaultStageId);
				}
				if (customStageTypeConfig.isDefaultSkip)
				{
					m_DefaultSkipStageTypes.Add(customStageTypeConfig.stageType);
				}
			}
		}
		List<PlayableStageControlConfig.BuiltinStageTypeConfig> builtinStageTypeConfigs = playableStageControlConfig.builtinStageTypeConfigs;
		if (builtinStageTypeConfigs != null && builtinStageTypeConfigs.Count > 0)
		{
			foreach (PlayableStageControlConfig.BuiltinStageTypeConfig builtinStageTypeConfig in playableStageControlConfig.builtinStageTypeConfigs)
			{
				if (m_StageMap.ContainsKey(builtinStageTypeConfig.defaultStageId))
				{
					m_TypeDefaultStageIdMap.TryAdd((int)builtinStageTypeConfig.stageType, builtinStageTypeConfig.defaultStageId);
				}
				if (builtinStageTypeConfig.isDefaultSkip)
				{
					m_DefaultSkipStageTypes.Add((int)builtinStageTypeConfig.stageType);
				}
			}
		}
		foreach (PlayableStage value in m_StageMap.Values)
		{
			if (!m_TypeDefaultStageIdMap.ContainsKey(value.stageType))
			{
				m_TypeDefaultStageIdMap.Add(value.stageType, value.id);
			}
		}
	}

	public override void OnPlayableNodeDispose()
	{
		if (m_StageMap == null)
		{
			return;
		}
		ExitStageInternal(EStageExitReason.Framework);
		List<PlayableStage> list = CollectionPool<List<PlayableStage>, PlayableStage>.Get();
		list.Clear();
		list.AddRange(m_StageMap.Values);
		foreach (PlayableStage item in list)
		{
			item.OnPlayableNodeDispose();
		}
		CollectionPool<List<PlayableStage>, PlayableStage>.Release(list);
		ResetPlayableNodeData();
		ReleaseAllStages();
	}

	public int GetOrAddDynamicStage(int stageType, float maxDuration = 0f, float minDuration = 0f, bool enableBlackMask = false, float blackMaskFadeTime = 0f)
	{
		int dynamicStageId = GetDynamicStageId(stageType);
		if (dynamicStageId == 0)
		{
			return AddDynamicStage(stageType, maxDuration, minDuration, enableBlackMask, blackMaskFadeTime);
		}
		return dynamicStageId;
	}

	public int AddDynamicStage(int stageType, float maxDuration = 0f, float minDuration = 0f, bool enableBlackMask = false, float blackMaskFadeTime = 0f)
	{
		return AddDynamicStageInternal(stageType, maxDuration, minDuration, enableBlackMask, blackMaskFadeTime)?.id ?? 0;
	}

	public int GetDynamicStageId(int stageType)
	{
		foreach (int dynamicStage in m_DynamicStages)
		{
			if (TryGetStage(dynamicStage, out var stage) && stage.stageType == stageType)
			{
				return stage.id;
			}
		}
		return 0;
	}

	public bool ChangeIntoStage(int stageId)
	{
		return ChangeIntoStageInternal(stageId, EStageExitReason.PlayableFlow);
	}

	public bool ChangeIntoStageByType(int stageTypeId, out int stageId)
	{
		return ChangeIntoStageByTypeInternal(stageTypeId, EStageExitReason.PlayableFlow, out stageId);
	}

	public bool ChangeIntoStage(PlayableStage stage)
	{
		if (stage == null || !m_StageMap.ContainsValue(stage))
		{
			return false;
		}
		ChangeIntoStageInternal(stage, EStageExitReason.PlayableFlow);
		return true;
	}

	public void ExitStage(int stageId)
	{
		if (m_RunningStage != null && m_RunningStage.id == stageId)
		{
			ExitStageInternal(EStageExitReason.PlayableFlow);
		}
	}

	public void ExitStageByType(int stageTypeId)
	{
		if (m_RunningStage != null && m_RunningStage.stageType == stageTypeId)
		{
			ExitStageInternal(EStageExitReason.PlayableFlow);
		}
	}

	public void ExitStage()
	{
		ExitStageInternal(EStageExitReason.PlayableFlow);
	}

	public void ListenOnStageChangedEvent(Action<PlayableStage, PlayableStage> callback)
	{
		m_OnStageChanged = (Action<PlayableStage, PlayableStage>)Delegate.Combine(m_OnStageChanged, callback);
	}

	public void CancelOnStageChangedEvent(Action<PlayableStage, PlayableStage> callback)
	{
		m_OnStageChanged = (Action<PlayableStage, PlayableStage>)Delegate.Remove(m_OnStageChanged, callback);
	}

	public void ListenOnStageSkippedEvent(Action<PlayableStage> callback)
	{
		m_OnStageSkipped = (Action<PlayableStage>)Delegate.Combine(m_OnStageSkipped, callback);
	}

	public void CancelOnStageSkippedEvent(Action<PlayableStage> callback)
	{
		m_OnStageSkipped = (Action<PlayableStage>)Delegate.Remove(m_OnStageSkipped, callback);
	}

	public void SetStageTypeDefaultStageId(int stageType, int stageId)
	{
		if (m_StageMap.TryGetValue(stageId, out var value) && value.stageType == stageType)
		{
			m_OverrideTypeDefaultStageIdMap.set_Item(stageType, stageId);
		}
	}

	public void ResetStageTypeDefaultStageId(int stageType)
	{
		if (m_OverrideTypeDefaultStageIdMap.TryGetValue(stageType, out var _))
		{
			m_OverrideTypeDefaultStageIdMap.Remove(stageType);
		}
	}

	public void SetStageTypeSkip(int stageType, bool isSkip)
	{
		if (m_TypeDefaultStageIdMap.ContainsKey(stageType))
		{
			m_OverrideSkipStageTypeMap.set_Item(stageType, isSkip);
		}
	}

	public void ResetStageTypeSkip(int stageType)
	{
		m_OverrideSkipStageTypeMap.Remove(stageType);
	}

	public bool TryGetStage(int stageId, out PlayableStage stage)
	{
		return m_StageMap.TryGetValue(stageId, out stage);
	}

	public bool TryGetTypeDefaultStage(int stageType, out PlayableStage stage)
	{
		stage = null;
		if (m_OverrideTypeDefaultStageIdMap.TryGetValue(stageType, out var value) && m_StageMap.TryGetValue(value, out stage))
		{
			return true;
		}
		if (m_TypeDefaultStageIdMap.TryGetValue(stageType, out value) && m_StageMap.TryGetValue(value, out stage))
		{
			return true;
		}
		return false;
	}

	internal bool ChangeIntoStageByTypeInternal(int stageTypeId, EStageExitReason exitReason, out int stageId)
	{
		stageId = 0;
		if (TryGetTypeDefaultStage(stageTypeId, out var stage))
		{
			stageId = stage.id;
			ChangeIntoStageInternal(stage, exitReason);
			return true;
		}
		return false;
	}

	internal bool ChangeIntoStageInternal(int id, EStageExitReason exitReason)
	{
		if (m_StageMap.TryGetValue(id, out var value))
		{
			ChangeIntoStageInternal(value, exitReason);
			return true;
		}
		return false;
	}

	internal void ChangeIntoStageInternal(PlayableStage stage, EStageExitReason exitReason)
	{
		m_NextStageId = stage.id;
		if (runningStage == null)
		{
			ApplyNextStage();
		}
		else
		{
			runningStage.Exit(exitReason);
		}
	}

	internal void ExitStageInternal(EStageExitReason reason)
	{
		if (m_RunningStage != null)
		{
			m_RunningStage.Exit(reason);
		}
	}

	private void OnStageExit(PlayableStage stage, EStageExitReason reason)
	{
		if (m_RunningStage != null && stage == m_RunningStage)
		{
			m_LastStageId = m_RunningStage.id;
			m_RunningStage = null;
			if (reason != EStageExitReason.Framework)
			{
				ApplyNextStage(stage);
			}
			else
			{
				m_OnStageChanged?.Invoke(null, stage);
			}
		}
	}

	private void ApplyNextStage(PlayableStage prevStage = null)
	{
		if (m_RunningStage != null)
		{
			MJLog.LogError("玩法阶段应用下一阶段时发现存在进行中的阶段 玩法id:{0} \n 进行中的阶段:{1}", playableUnit?.id ?? 0, m_RunningStage, ELogModule.Playable);
			return;
		}
		if (m_NextStageId == 0 || !TryGetStage(m_NextStageId, out var stage))
		{
			if (prevStage != null)
			{
				m_OnStageChanged?.Invoke(null, prevStage);
			}
			return;
		}
		if (!m_OverrideSkipStageTypeMap.TryGetValue(stage.stageType, out var value) && m_DefaultSkipStageTypes.Contains(stage.stageType))
		{
			value = true;
		}
		if (value)
		{
			PlayableStage playableStage = stage;
			m_NextStageId = 0;
			playableStage.Skip();
			m_OnStageSkipped?.Invoke(playableStage);
		}
		else if (stage.Enter(isEnterOnStart: false, prevStage))
		{
			m_RunningStage = stage;
			m_NextStageId = 0;
			m_OnStageChanged?.Invoke(m_RunningStage, prevStage);
		}
	}

	private void DisposeStage(PlayableStage stage)
	{
		if (m_NextStageId == stage.id)
		{
			m_NextStageId = 0;
		}
		if (m_LastStageId == stage.id)
		{
			m_LastStageId = 0;
		}
		if (m_RunningStage == stage)
		{
			ExitStageInternal(EStageExitReason.Framework);
		}
		ClassManager.Free(stage);
	}

	private void ResetPlayableNodeData()
	{
		m_DynamicStageSidCounter = 100000;
		m_RunningStage = null;
		m_NextStageId = 0;
		m_OnStageChanged = null;
		m_OnStageSkipped = null;
		m_LastStageId = 0;
		m_TypeDefaultStageIdMap?.Clear();
		m_DefaultSkipStageTypes?.Clear();
		m_OverrideTypeDefaultStageIdMap?.Clear();
		m_OverrideSkipStageTypeMap?.Clear();
	}
}
