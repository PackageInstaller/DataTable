using System;
using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Gameplay.Log;
using Azur.Gameplay.World.ScreenUI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.ShowWayGrass;

public class ShowWayGrassModule : IPlayableModule, IClass
{
	public enum EState
	{
		None,
		[Tooltip("已初始化, 第0步NPC等待蓝图侧加交互")]
		Idle,
		[Tooltip("玩法开始, 按步骤循环")]
		Start,
		[Tooltip("所有步骤完成")]
		Performance,
		Finish
	}

	private class RuntimeStep
	{
		public PlayableObjectBase npc;

		public PlayableObjectBase target;

		public List<RuntimeSpawn> spawns = new List<RuntimeSpawn>();

		public float nextNpcDelay;
	}

	private struct RuntimeSpawn
	{
		public PlayableObjectBase obj;

		public float relativeDelay;

		public bool isTarget;
	}

	private PlayableUnit m_PlayableUnit;

	private ShowWayGrassInitData m_InitData;

	private readonly List<RuntimeStep> m_Steps = new List<RuntimeStep>();

	private bool m_FirstInteractDone;

	private readonly List<EntityHandle> m_StepNpcEntityHandles = new List<EntityHandle>();

	private readonly HashSet<int> m_ReachedSteps = new HashSet<int>();

	private bool m_WaitingForCurStepReached;

	private readonly List<PlayableObjectBase> m_SpawnedObjs = new List<PlayableObjectBase>();

	private readonly List<PlayableObjectBase> m_KeepObjs = new List<PlayableObjectBase>();

	private PlayableObjectBase m_ChestObj;

	private EntityHandle m_ChestEntityHandle;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool isUnique => true;

	PlayableUnit IPlayableModule.playableUnit
	{
		get
		{
			return m_PlayableUnit;
		}
		set
		{
			m_PlayableUnit = value;
		}
	}

	public EState curState { get; private set; }

	public int curStepIndex { get; private set; } = -1;

	public PlayableObjectBase curStepTargetObj { get; private set; }

	public void OnReset()
	{
		curState = EState.None;
		InternalReset();
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
		if (curState != EState.Idle)
		{
			MJLog.LogError("指路草玩法{0}当前状态不是Idle, 不能开始", m_PlayableUnit?.id, ELogModule.Playable);
		}
		else
		{
			SetCurrentState(EState.Start);
		}
	}

	public void OnPlayableStop()
	{
	}

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void Initialize(ShowWayGrassInitData initData)
	{
		if (curState != EState.None)
		{
			MJLog.LogError("指路草玩法{0}已初始化, 不能重复初始化", m_PlayableUnit?.id, ELogModule.Playable);
			return;
		}
		m_InitData = initData;
		BuildStepsFromPlayableObjects();
		SetCurrentState(EState.Idle);
	}

	public void OnPlayableStartFail()
	{
		m_InitData?.onStepNpcReady?.Invoke(0);
	}

	public void OnStepInteractDone()
	{
		int num = curStepIndex;
		if (num == 0 && !m_FirstInteractDone)
		{
			m_FirstInteractDone = true;
			m_InitData?.onInteractStartTask?.Invoke();
		}
		if (curState == EState.Start)
		{
			BeginStep(num);
		}
	}

	public void OnStepTargetReached()
	{
		if (m_WaitingForCurStepReached)
		{
			m_WaitingForCurStepReached = false;
			int num = curStepIndex;
			if (m_ReachedSteps.Add(num))
			{
				m_InitData?.onStepReached?.Invoke(num);
			}
		}
	}

	public void OnStepPerformanceDone()
	{
		if (curState == EState.Start)
		{
			int num = curStepIndex + 1;
			if (num < m_Steps.Count)
			{
				PrepareStep(num);
			}
			else
			{
				SetCurrentState(EState.Performance);
			}
		}
	}

	public EntityHandle GetStepNpcEntityHandle(int stepIndex)
	{
		if (stepIndex < 0 || stepIndex >= m_StepNpcEntityHandles.Count)
		{
			return null;
		}
		return m_StepNpcEntityHandles.get_Item(stepIndex);
	}

	public PlayableObjectBase GetStepNpcObj(int stepIndex)
	{
		return GetStep(stepIndex)?.npc;
	}

	private void BuildStepsFromPlayableObjects()
	{
		m_Steps.Clear();
		m_StepNpcEntityHandles.Clear();
		ShowWayGrassTag showWayGrassTag = m_InitData?.tagConfig;
		if (showWayGrassTag == null)
		{
			MJLog.LogError("指路草玩法{0} tag配置为空", m_PlayableUnit?.id, ELogModule.Playable);
			return;
		}
		ReadOnlyList0GC<PlayableObjectBase> newPlayableObjects = m_PlayableUnit.NewPlayableObjects;
		ShowWayGrassSpawnDelay showWayGrassSpawnDelay = m_InitData.spawnDelay ?? new ShowWayGrassSpawnDelay();
		RuntimeStep runtimeStep = null;
		int num = 0;
		float num2 = 0f;
		foreach (PlayableObjectBase item in newPlayableObjects)
		{
			if (item == null || string.IsNullOrEmpty(item.tag))
			{
				continue;
			}
			string tag = item.tag;
			if (tag == showWayGrassTag.grass)
			{
				runtimeStep = new RuntimeStep
				{
					npc = item
				};
				m_Steps.Add(runtimeStep);
				m_StepNpcEntityHandles.Add(null);
				num = 0;
				num2 = showWayGrassSpawnDelay.firstLightDelay;
			}
			else
			{
				if (runtimeStep == null)
				{
					continue;
				}
				if (tag == showWayGrassTag.light)
				{
					if (num != 0)
					{
						num2 += showWayGrassSpawnDelay.LightInterval;
					}
					num++;
					runtimeStep.spawns.Add(new RuntimeSpawn
					{
						obj = item,
						relativeDelay = num2,
						isTarget = false
					});
				}
				else if (tag == showWayGrassTag.target)
				{
					float num3 = num2 + showWayGrassSpawnDelay.targetDelay;
					runtimeStep.target = item;
					runtimeStep.spawns.Add(new RuntimeSpawn
					{
						obj = item,
						relativeDelay = num3,
						isTarget = true
					});
					runtimeStep.nextNpcDelay = num3;
				}
			}
		}
		for (int i = 0; i < m_Steps.Count; i++)
		{
			RuntimeStep runtimeStep2 = m_Steps.get_Item(i);
			if (runtimeStep2.target != null)
			{
				continue;
			}
			float num4 = 0f;
			for (int j = 0; j < runtimeStep2.spawns.Count; j++)
			{
				if (runtimeStep2.spawns.get_Item(j).relativeDelay > num4)
				{
					num4 = runtimeStep2.spawns.get_Item(j).relativeDelay;
				}
			}
			runtimeStep2.nextNpcDelay = num4 + showWayGrassSpawnDelay.targetDelay;
		}
	}

	private void SetCurrentState(EState state)
	{
		if (curState == state)
		{
			return;
		}
		switch (state)
		{
		case EState.Idle:
			if (CheckIsRewardReceived())
			{
				curState = state;
				SetCurrentState(EState.Finish);
				return;
			}
			PrepareStep(0);
			break;
		case EState.Start:
			curState = state;
			BeginStep(0);
			return;
		case EState.Performance:
			m_InitData?.onPerformanceBegin?.Invoke();
			StopPlayableAndCreateChest();
			break;
		case EState.Finish:
			OnPlayableFinishCleanup();
			break;
		}
		curState = state;
	}

	private void PrepareStep(int stepIndex)
	{
		if (GetStep(stepIndex) != null)
		{
			curStepIndex = stepIndex;
			CreateStepNpc(stepIndex);
		}
	}

	private void CreateStepNpc(int stepIndex)
	{
		RuntimeStep step = GetStep(stepIndex);
		if (step?.npc == null)
		{
			MJLog.LogError("指路草玩法{0} 步骤{1}没有NPC", m_PlayableUnit?.id, stepIndex, ELogModule.Playable);
			return;
		}
		PlayableObjectBase npc = step.npc;
		if (m_StepNpcEntityHandles.get_Item(stepIndex) != null)
		{
			m_InitData?.onStepNpcReady?.Invoke(stepIndex);
			return;
		}
		if (npc.TryGetWorldEntity(out var entityHandle))
		{
			m_StepNpcEntityHandles.set_Item(stepIndex, entityHandle);
			m_InitData?.onStepNpcReady?.Invoke(stepIndex);
			KeepNpcIfNeeded(npc);
			return;
		}
		int captured = stepIndex;
		npc.RegisterInstanceCreateCallback((AzurUnitInstanceComponentBase inst) =>
		{
			OnStepNpcCreated(captured, inst);
		});
		if (!m_SpawnedObjs.Contains(npc))
		{
			npc.CreateInstance();
			KeepNpcIfNeeded(npc);
		}
	}

	private void KeepNpcIfNeeded(PlayableObjectBase npcObj)
	{
		if (m_InitData != null && m_InitData.keepNpcAfterStop)
		{
			m_PlayableUnit.AddDistributedAoiItem(npcObj);
			if (!m_KeepObjs.Contains(npcObj))
			{
				m_KeepObjs.Add(npcObj);
			}
		}
	}

	private void OnStepNpcCreated(int stepIndex, AzurUnitInstanceComponentBase _)
	{
		PlayableObjectBase playableObjectBase = GetStep(stepIndex)?.npc;
		if (playableObjectBase != null)
		{
			playableObjectBase.UnregisterInstanceCreateCallback((AzurUnitInstanceComponentBase inst) =>
			{
				OnStepNpcCreated(stepIndex, inst);
			});
			if (!playableObjectBase.TryGetWorldEntity(out var entityHandle))
			{
				MJLog.LogError("指路草玩法{0} 获取步骤NPC entity失败 step={1}", m_PlayableUnit?.id, stepIndex, ELogModule.Playable);
				return;
			}
			m_StepNpcEntityHandles.set_Item(stepIndex, entityHandle);
			m_InitData?.onStepNpcReady?.Invoke(stepIndex);
		}
	}

	private void BeginStep(int stepIndex)
	{
		if (curState == EState.Start)
		{
			RuntimeStep step = GetStep(stepIndex);
			if (step != null)
			{
				curStepIndex = stepIndex;
				curStepTargetObj = null;
				m_WaitingForCurStepReached = false;
				SpawnStepObjects(step, stepIndex);
				ScheduleNextStepNpcSpawn(step, stepIndex);
				m_InitData?.onStepBegin?.Invoke(stepIndex);
			}
		}
	}

	private void ScheduleNextStepNpcSpawn(RuntimeStep step, int stepIndex)
	{
		int nextIndex = stepIndex + 1;
		if (nextIndex < m_Steps.Count && m_Steps.get_Item(nextIndex)?.npc != null)
		{
			bool useAsCurrentTarget = step.target == null;
			int captured = stepIndex;
			ScheduleAfter(step.nextNpcDelay, () =>
			{
				SpawnNextStepNpc(captured, nextIndex, useAsCurrentTarget);
			});
		}
	}

	private void SpawnNextStepNpc(int curStepIdx, int nextStepIdx, bool useAsCurrentTarget)
	{
		if (curState != EState.Start || curStepIndex != curStepIdx)
		{
			return;
		}
		PlayableObjectBase npcObj = GetStep(nextStepIdx)?.npc;
		if (npcObj == null)
		{
			return;
		}
		if (m_StepNpcEntityHandles.get_Item(nextStepIdx) == null)
		{
			npcObj.RegisterInstanceCreateCallback((AzurUnitInstanceComponentBase inst) =>
			{
				OnNextStepNpcEntityCreated(nextStepIdx, inst);
			});
			npcObj.CreateInstance();
			if (m_InitData != null && m_InitData.keepNpcAfterStop)
			{
				m_PlayableUnit.AddDistributedAoiItem(npcObj);
				if (!m_KeepObjs.Contains(npcObj))
				{
					m_KeepObjs.Add(npcObj);
				}
			}
			if (!m_SpawnedObjs.Contains(npcObj))
			{
				m_SpawnedObjs.Add(npcObj);
			}
		}
		if (useAsCurrentTarget)
		{
			curStepTargetObj = npcObj;
			m_WaitingForCurStepReached = true;
			int captured = curStepIdx;
			npcObj.RegisterInstanceCreateCallback((AzurUnitInstanceComponentBase inst) =>
			{
				OnStepTargetCreated(captured, npcObj, inst);
			});
		}
	}

	private void OnNextStepNpcEntityCreated(int stepIndex, AzurUnitInstanceComponentBase _)
	{
		PlayableObjectBase playableObjectBase = GetStep(stepIndex)?.npc;
		if (playableObjectBase == null)
		{
			return;
		}
		playableObjectBase.UnregisterInstanceCreateCallback((AzurUnitInstanceComponentBase inst) =>
		{
			OnNextStepNpcEntityCreated(stepIndex, inst);
		});
		if (m_StepNpcEntityHandles.get_Item(stepIndex) == null)
		{
			if (!playableObjectBase.TryGetWorldEntity(out var entityHandle))
			{
				MJLog.LogError("指路草玩法{0} 获取下一步NPC entity失败 step={1}", m_PlayableUnit?.id, stepIndex, ELogModule.Playable);
			}
			else
			{
				m_StepNpcEntityHandles.set_Item(stepIndex, entityHandle);
			}
		}
	}

	private void SpawnStepObjects(RuntimeStep step, int stepIndex)
	{
		List<RuntimeSpawn> list = step?.spawns;
		if (list == null || list.Count == 0)
		{
			return;
		}
		bool flag = m_InitData != null && m_InitData.keepTargetAfterStop;
		for (int i = 0; i < list.Count; i++)
		{
			RuntimeSpawn runtimeSpawn = list.get_Item(i);
			if (runtimeSpawn.obj != null)
			{
				PlayableObjectBase obj = runtimeSpawn.obj;
				float relativeDelay = runtimeSpawn.relativeDelay;
				bool isStepTarget = runtimeSpawn.isTarget;
				bool keepAfterStop = isStepTarget & flag;
				int captured = stepIndex;
				ScheduleAfter(relativeDelay, () =>
				{
					SpawnOneObject(obj, isStepTarget, keepAfterStop, captured);
				});
			}
		}
	}

	private void SpawnOneObject(PlayableObjectBase obj, bool isStepTarget, bool keepAfterStop, int stepIndex)
	{
		if (curState != EState.Start || curStepIndex != stepIndex || obj == null)
		{
			return;
		}
		obj.CreateInstance();
		if (keepAfterStop)
		{
			m_PlayableUnit.AddDistributedAoiItem(obj);
			if (!m_KeepObjs.Contains(obj))
			{
				m_KeepObjs.Add(obj);
			}
		}
		if (!m_SpawnedObjs.Contains(obj))
		{
			m_SpawnedObjs.Add(obj);
		}
		if (isStepTarget)
		{
			curStepTargetObj = obj;
			m_WaitingForCurStepReached = true;
			curStepTargetObj.RegisterInstanceCreateCallback((AzurUnitInstanceComponentBase inst) =>
			{
				OnStepTargetCreated(stepIndex, obj, inst);
			});
		}
	}

	private void OnStepTargetCreated(int stepIndex, PlayableObjectBase targetObj, AzurUnitInstanceComponentBase _)
	{
		targetObj.UnregisterInstanceCreateCallback((AzurUnitInstanceComponentBase inst) =>
		{
			OnStepTargetCreated(stepIndex, targetObj, inst);
		});
		if (!targetObj.TryGetWorldEntity(out var entityHandle))
		{
			MJLog.LogError("指路草玩法{0} 获取步骤Target entity失败 step={1}", m_PlayableUnit?.id, stepIndex, ELogModule.Playable);
		}
		else
		{
			m_InitData?.onStepTargetCreated?.Invoke(targetObj.id, entityHandle);
		}
	}

	private void StopPlayableAndCreateChest()
	{
		if (m_PlayableUnit != null)
		{
			PlayableUnitHelper.SetPlayableUnitFinish(m_PlayableUnit);
		}
		CreateChest();
		SetCurrentState(EState.Finish);
	}

	private void CreateChest()
	{
		if (m_InitData.chestObjId > 0)
		{
			if (!m_PlayableUnit.TryGetPlayableObject(m_InitData.chestObjId, out m_ChestObj))
			{
				MJLog.LogError("指路草玩法{0} 获取宝箱失败 Index={1}", m_PlayableUnit?.id, m_InitData.chestObjId, ELogModule.Playable);
				return;
			}
			m_ChestObj.RegisterInstanceCreateCallback(OnChestObjCreated);
			m_ChestObj.CreateInstance();
			m_PlayableUnit.AddDistributedAoiItem(m_ChestObj);
		}
	}

	private void OnChestObjCreated(AzurUnitInstanceComponentBase _)
	{
		if (m_ChestObj != null)
		{
			m_ChestObj.UnregisterInstanceCreateCallback(OnChestObjCreated);
			if (!m_ChestObj.TryGetWorldEntity(out m_ChestEntityHandle))
			{
				MJLog.LogError("指路草玩法{0} 获取宝箱entity失败", m_PlayableUnit?.id, ELogModule.Playable);
			}
			else if (m_InitData.chestTipConfigId > 0)
			{
				AzurWorld.ScreenUIMgr.CreateScreenUI(m_ChestEntityHandle, ScreenUIDefine.EHideType.Time, m_InitData.chestTipDuration, m_InitData.chestTipConfigId);
			}
		}
	}

	private void OnPlayableFinishCleanup()
	{
		m_InitData?.onStopCleanup?.Invoke();
		DestroyNonKeepObjects();
		ScheduleAfter(m_InitData.stopDestroyDelay, DestroyKeepObjects);
		m_InitData?.onPlayableFinish?.Invoke();
	}

	private void DestroyNonKeepObjects()
	{
		for (int i = 0; i < m_SpawnedObjs.Count; i++)
		{
			PlayableObjectBase playableObjectBase = m_SpawnedObjs.get_Item(i);
			if (playableObjectBase != null && !m_KeepObjs.Contains(playableObjectBase))
			{
				playableObjectBase.DestroyInstance();
			}
		}
		for (int j = 0; j < m_Steps.Count; j++)
		{
			PlayableObjectBase playableObjectBase2 = m_Steps.get_Item(j)?.npc;
			if (playableObjectBase2 != null && !m_KeepObjs.Contains(playableObjectBase2))
			{
				playableObjectBase2.DestroyInstance();
			}
		}
	}

	private void DestroyKeepObjects()
	{
		for (int i = 0; i < m_KeepObjs.Count; i++)
		{
			m_KeepObjs.get_Item(i)?.DestroyInstance();
		}
		m_KeepObjs.Clear();
	}

	private void InternalReset()
	{
		m_Steps.Clear();
		m_StepNpcEntityHandles.Clear();
		m_SpawnedObjs.Clear();
		m_KeepObjs.Clear();
		m_ReachedSteps.Clear();
		curStepIndex = -1;
		curStepTargetObj = null;
		m_FirstInteractDone = false;
		m_WaitingForCurStepReached = false;
		if (m_ChestObj != null)
		{
			m_ChestObj.UnregisterInstanceCreateCallback(OnChestObjCreated);
			m_ChestObj = null;
		}
		m_ChestEntityHandle = null;
	}

	private RuntimeStep GetStep(int stepIndex)
	{
		if (stepIndex < 0 || stepIndex >= m_Steps.Count)
		{
			MJLog.LogError("指路草玩法{0} 步骤越界 stepIndex={1}, stepsCount={2}", m_PlayableUnit?.id, stepIndex, m_Steps.Count, ELogModule.Playable);
			return null;
		}
		return m_Steps.get_Item(stepIndex);
	}

	private bool CheckIsRewardReceived()
	{
		return StoreManager.GetStore<PlayableStore>().CheckIsFinish((uint)m_PlayableUnit.id);
	}

	private void ScheduleAfter(float delay, Action callback)
	{
		if (callback == null)
		{
			return;
		}
		if (delay <= 0f)
		{
			callback();
			return;
		}
		AzurWorld.Instance.worldTimer.Once((float t) =>
		{
			callback();
		}, delay);
	}

	public int GetStepInteractStoryId(int stepIndex)
	{
		Dictionary<int, int> dictionary = m_InitData?.stepInteractStories;
		if (dictionary == null || dictionary.Count == 0)
		{
			return 0;
		}
		dictionary.TryGetValue(stepIndex, out var value);
		return value;
	}
}
