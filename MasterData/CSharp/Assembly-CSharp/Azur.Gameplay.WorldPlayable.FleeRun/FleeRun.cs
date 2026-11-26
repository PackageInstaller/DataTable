using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Runtime.Collision;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.FleeRun;

public class FleeRun : IUpdatablePlayableModule, IPlayableModule, IClass
{
	public enum EState
	{
		None,
		Initialize,
		Ready,
		EnterEntrance,
		PlayableStart,
		CameraAnim,
		StartRun,
		FallInWater,
		Exit
	}

	private enum CameraShakeState
	{
		None,
		Delay,
		Shaking,
		Interval
	}

	private PlayableUnit _playableUnit;

	private FleeRunInitData m_InitData;

	private NewCameraTacticsBase m_CameraShakeTactics;

	private CharacterMovement m_HeroMovement;

	private const string KeyShow = "[show]";

	private const string KeyPlay = "[play]";

	private Dictionary<string, string> m_ShowTagNames = new Dictionary<string, string>();

	private Dictionary<string, string> m_PlayTagNames = new Dictionary<string, string>();

	private Dictionary<string, bool> m_IsSets = new Dictionary<string, bool>();

	private Dictionary<string, bool> m_IsPreloads = new Dictionary<string, bool>();

	private Dictionary<string, bool> m_IsTimelinePlayed = new Dictionary<string, bool>();

	private float m_ElementAddedTime;

	private bool m_IsCollapsedWallSFXPlayed;

	private CameraShakeState m_CameraShakeState;

	private float m_NextShakeCheckTime;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public EState curState { get; private set; }

	public bool IsReset { get; private set; }

	public bool IsPlot { get; private set; }

	PlayableUnit IPlayableModule.playableUnit
	{
		get
		{
			return _playableUnit;
		}
		set
		{
			_playableUnit = value;
		}
	}

	public bool isUnique { get; }

	public event Action OnExitEnter;

	public event Action OnWaterUp;

	public event Action OnCloseDoorEnd;

	public event Action OnCameraAnimEnd;

	public event Action OnFallInWater;

	public void OnReset()
	{
		AzurWorld.TaskMgr.SetBlockTraceInfo(this, val: false);
		AzurWorld.TaskMgr.RefreshTaskTraceUI(forceStopAnim: true);
		curState = EState.None;
		IsReset = false;
		m_CameraShakeState = CameraShakeState.None;
		StopCameraShake();
		StopCheckRockFall();
		m_ShowTagNames.Clear();
		m_PlayTagNames.Clear();
		m_IsSets.Clear();
		m_IsPreloads.Clear();
		m_IsTimelinePlayed.Clear();
		m_ElementAddedTime = 0f;
		m_IsCollapsedWallSFXPlayed = false;
		OnCloseDoorEnd = null;
		OnCameraAnimEnd = null;
		OnFallInWater = null;
		m_CameraShakeTactics = null;
		m_HeroMovement = null;
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
		SetState(EState.PlayableStart);
	}

	public void OnPlayableStop()
	{
		m_CameraShakeState = CameraShakeState.None;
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

	public void OnUpdate(float deltaTime)
	{
	}

	public void OnWorldUpdate(float deltaTime)
	{
		if (m_CameraShakeState != CameraShakeState.None && Time.time >= m_NextShakeCheckTime)
		{
			if (m_CameraShakeState == CameraShakeState.Delay || m_CameraShakeState == CameraShakeState.Interval)
			{
				m_CameraShakeState = CameraShakeState.Shaking;
				m_NextShakeCheckTime = Time.time + m_InitData.cameraShakeData.duration;
				InternalStartCameraShake(shakeToStop: false);
			}
			else if (m_CameraShakeState == CameraShakeState.Shaking)
			{
				m_CameraShakeState = CameraShakeState.Interval;
				m_NextShakeCheckTime = Time.time + m_InitData.cameraShakeData.interval;
				InternalStartCameraShake(shakeToStop: true);
			}
		}
	}

	public void OnRenderUpdate(float deltaTime)
	{
	}

	public void Initialize(FleeRunInitData initData)
	{
		if (curState == EState.None)
		{
			m_InitData = initData;
			SetState(EState.Initialize);
		}
	}

	private void SetState(EState state)
	{
		if (curState == state)
		{
			return;
		}
		curState = state;
		switch (state)
		{
		case EState.Initialize:
		{
			IsReset = false;
			PlayableResetComponent component = _playableUnit.GetComponent<PlayableResetComponent>();
			IsReset = component != null && component.businessResetCount > 0;
			foreach (KeyValuePair<int, PlayableObjectBase> item in _playableUnit.playableObjectDic)
			{
				if (!item.Value.Cfg.autoGenerate || !(item.Value is PlayableObjectSpawner { sealedUnit: var sealedUnit }))
				{
					continue;
				}
				WorldUnitInstanceComponent worldUnitInstanceComponent = sealedUnit?.GetComponent<WorldUnitInstanceComponent>();
				if (worldUnitInstanceComponent != null)
				{
					m_IsSets.set_Item(worldUnitInstanceComponent.belongObject.tag, true);
					worldUnitInstanceComponent.EventOnInstanceCreated -= OnEventOnInstanceCreated;
					worldUnitInstanceComponent.EventOnInstanceCreated += OnEventOnInstanceCreated;
					worldUnitInstanceComponent.EventOnInstanceDestroy -= OnEventOnInstanceDestroy;
					worldUnitInstanceComponent.EventOnInstanceDestroy += OnEventOnInstanceDestroy;
					if (worldUnitInstanceComponent.entityHandle != null && worldUnitInstanceComponent.entityHandle.IsValid())
					{
						OnEventOnInstanceCreated(worldUnitInstanceComponent);
					}
				}
			}
			break;
		}
		case EState.Ready:
			AzurWorld.TaskMgr.SetBlockTraceInfo(this, val: true);
			AzurWorld.TaskMgr.RefreshTaskTraceUI(forceStopAnim: true);
			if (IsReset)
			{
				AzurWorld.PlayableUnitMgr.TryStartPlayable(_playableUnit);
			}
			DoRockRingRotate();
			break;
		case EState.EnterEntrance:
			AzurWorld.PlayableUnitMgr.TryStartPlayable(_playableUnit);
			break;
		case EState.PlayableStart:
			m_ShowTagNames.Clear();
			m_PlayTagNames.Clear();
			foreach (KeyValuePair<int, PlayableObjectBase> item2 in _playableUnit.playableObjectDic)
			{
				string tag = item2.Value.tag;
				bool flag = tag.Contains("[show]");
				bool flag2 = tag.Contains("[play]");
				if (!(flag | flag2))
				{
					continue;
				}
				string[] array = tag.Replace("[show]", "").Replace("[play]", "").Split("-");
				foreach (string text in array)
				{
					if (!string.IsNullOrEmpty(text) && !string.IsNullOrWhiteSpace(text))
					{
						if (flag)
						{
							m_ShowTagNames.set_Item(text, tag);
						}
						if (flag2)
						{
							m_PlayTagNames.set_Item(text, tag);
						}
					}
				}
			}
			CreateWithTag(m_InitData.tagData.tagRockFall1, isTrigger: true);
			CreateWithTag(m_InitData.tagData.tagRockFall2, isTrigger: true);
			CreateWithTag(m_InitData.tagData.tagExit, isTrigger: true);
			CreateWithTag(m_InitData.tagData.tagUpWater, isTrigger: true);
			CreateWithTag(m_InitData.tagData.tagRockFall1, isTrigger: false, isPreload: true);
			CreateWithTag(m_InitData.tagData.tagRockFall2, isTrigger: false, isPreload: true);
			CreateWithTag(m_InitData.tagData.tagExit);
			CreateWithTag(m_InitData.tagData.tagUpWater, isTrigger: false, isPreload: true);
			break;
		case EState.FallInWater:
			OnFallInWater?.Invoke();
			break;
		case EState.Exit:
			AzurWorld.TaskMgr.SetBlockTraceInfo(this, val: false);
			AzurWorld.TaskMgr.RefreshTaskTraceUI(forceStopAnim: true);
			OnExitEnter?.Invoke();
			return;
		}
		if (state > EState.PlayableStart && state < EState.FallInWater)
		{
			PlayableUnitHelper.SyncPlayableUnitState(_playableUnit, (int)state);
		}
	}

	private PlayableObjectBase GetFirstPlayableObject(string tag)
	{
		if (_playableUnit.TryGetFirstPlayableObject(tag, out var target))
		{
			return target;
		}
		return null;
	}

	public void GetValidEntityComps(string tag, List<WorldUnitInstanceComponent> handles)
	{
		List<PlayableObjectBase> resultList = AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
		resultList.Clear();
		if (_playableUnit.TryGetPlayableObjects(tag, ref resultList))
		{
			foreach (PlayableObjectBase item in resultList)
			{
				if (item is PlayableObjectSpawner { sealedUnit: var sealedUnit })
				{
					WorldUnitInstanceComponent worldUnitInstanceComponent = sealedUnit?.GetComponent<WorldUnitInstanceComponent>();
					if (worldUnitInstanceComponent != null && worldUnitInstanceComponent.entityHandle != null && worldUnitInstanceComponent.entityHandle.IsValid())
					{
						handles.Add(worldUnitInstanceComponent);
					}
				}
			}
		}
		AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList);
	}

	private void CreateWithTag(string tag, bool isTrigger = false, bool isPreload = false)
	{
		if (isTrigger)
		{
			if (m_ShowTagNames.TryGetValue(tag, out var value))
			{
				CreateWithTag(value, isTrigger: false, isPreload);
			}
			if (m_PlayTagNames.TryGetValue(tag, out var value2))
			{
				CreateWithTag(value2, isTrigger: false, isPreload);
			}
			return;
		}
		m_IsPreloads.set_Item(tag, isPreload);
		if ((m_IsSets.TryGetValue(tag, out var value3) & value3) && !isPreload)
		{
			List<WorldUnitInstanceComponent> list = AzurCollectionPool<List<WorldUnitInstanceComponent>, WorldUnitInstanceComponent>.Get();
			list.Clear();
			GetValidEntityComps(tag, list);
			foreach (WorldUnitInstanceComponent item in list)
			{
				OnEventOnInstanceCreated(item);
			}
			AzurCollectionPool<List<WorldUnitInstanceComponent>, WorldUnitInstanceComponent>.Release(list);
		}
		m_IsSets.set_Item(tag, true);
		if (!_playableUnit.useNewPlayableFramework)
		{
			return;
		}
		List<PlayableObjectBase> resultList = AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
		resultList.Clear();
		if (_playableUnit.TryGetPlayableObjects(tag, ref resultList))
		{
			foreach (PlayableObjectBase item2 in resultList)
			{
				if (item2 is PlayableObjectSpawner { sealedUnit: var sealedUnit })
				{
					AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
					if (azurUnitInstanceComponentBase != null)
					{
						azurUnitInstanceComponentBase.EventOnInstanceCreated -= OnEventOnInstanceCreated;
						azurUnitInstanceComponentBase.EventOnInstanceCreated += OnEventOnInstanceCreated;
						azurUnitInstanceComponentBase.EventOnInstanceDestroy -= OnEventOnInstanceDestroy;
						azurUnitInstanceComponentBase.EventOnInstanceDestroy += OnEventOnInstanceDestroy;
						azurUnitInstanceComponentBase.CreateInstance();
					}
				}
			}
		}
		AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList);
	}

	private void OnEventOnInstanceCreated(AzurUnitInstanceComponentBase graphComp)
	{
		WorldUnitInstanceComponent worldUnitInstanceComponent = graphComp as WorldUnitInstanceComponent;
		bool flag = worldUnitInstanceComponent != null && worldUnitInstanceComponent.entityHandle != null && worldUnitInstanceComponent.entityHandle.IsValid();
		if (m_IsPreloads.TryGetValue(graphComp.belongObject.tag, out var value) & value)
		{
			if (flag)
			{
				AzurWorld.visbleMgr.SetEntityVisible(show: false, worldUnitInstanceComponent.entityId, EEntityHideSource.PlayablePreloadHide);
			}
			return;
		}
		if (flag)
		{
			AzurWorld.visbleMgr.SetEntityVisible(show: true, worldUnitInstanceComponent.entityId, EEntityHideSource.PlayablePreloadHide);
		}
		if (CanAddEntityTriggerEnter(graphComp))
		{
			AddEntityTriggerEnter(graphComp);
			if (graphComp.belongObject.tag == m_InitData.tagData.tagWallFall)
			{
				AddWallFallWaterTrigger(graphComp);
			}
		}
		if (curState > EState.Ready)
		{
			if (m_ShowTagNames.TryGetValue(graphComp.belongObject.tag, out var value2) && value2.Contains("[play]"))
			{
				CheckStartPlayTimeline(worldUnitInstanceComponent);
			}
			if (graphComp.belongObject.tag == m_InitData.tagData.tagRockRing)
			{
				DoRockRingRotate();
			}
			else if (graphComp.belongObject.tag == m_InitData.tagData.tagWater)
			{
				DoWaterUp();
			}
			else if (graphComp.belongObject.tag == m_InitData.tagData.tagUpWater)
			{
				OnWaterUp?.Invoke();
			}
		}
		else if (curState == EState.Ready)
		{
			if (graphComp.belongObject.tag == m_InitData.tagData.tagDoor)
			{
				if (flag)
				{
					PlayableObjectPerformComponent playableObjectPerformComponent = worldUnitInstanceComponent.belongObject.AddComponent<PlayableObjectPerformComponent>();
					playableObjectPerformComponent.SetData(m_InitData.doorTimelineName, worldUnitInstanceComponent.entityHandle);
					if (IsReset)
					{
						playableObjectPerformComponent.OnEndInput();
					}
					else
					{
						playableObjectPerformComponent.OnJumpStartInput();
					}
				}
			}
			else if (graphComp.belongObject.tag == m_InitData.tagData.tagWallFall)
			{
				if (flag)
				{
					worldUnitInstanceComponent.belongObject.AddComponent<PlayableObjectPerformComponent>().SetData(m_InitData.defaultTimelineName, worldUnitInstanceComponent.entityHandle);
				}
			}
			else if (graphComp.belongObject.tag == m_InitData.tagData.tagGate)
			{
				SetVirtualState(GetFirstPlayableObject(m_InitData.tagData.tagGate), m_InitData.gateOpenState);
			}
			else if (graphComp.belongObject.tag == m_InitData.tagData.tagRockRing)
			{
				DoRockRingRotate();
			}
			else if (graphComp.belongObject.tag == m_InitData.tagData.tagWater)
			{
				DoWaterResetIdle();
			}
		}
		else if (curState == EState.Initialize)
		{
			if (graphComp.belongObject.tag == m_InitData.tagData.tagDoor)
			{
				if (flag)
				{
					PlayableObjectPerformComponent playableObjectPerformComponent2 = worldUnitInstanceComponent.belongObject.AddComponent<PlayableObjectPerformComponent>();
					playableObjectPerformComponent2.SetData(m_InitData.doorTimelineName, worldUnitInstanceComponent.entityHandle);
					playableObjectPerformComponent2.OnEndInput();
				}
			}
			else if (graphComp.belongObject.tag == m_InitData.tagData.tagRockRing)
			{
				ResetRockRingIdle();
			}
			else if (graphComp.belongObject.tag == m_InitData.tagData.tagWater && flag)
			{
				PlayableObjectPerformComponent playableObjectPerformComponent3 = worldUnitInstanceComponent.belongObject.AddComponent<PlayableObjectPerformComponent>();
				playableObjectPerformComponent3.SetData(m_InitData.defaultTimelineName, worldUnitInstanceComponent.entityHandle);
				playableObjectPerformComponent3.OnJumpStartInput();
			}
		}
		if (graphComp.belongObject.tag == m_InitData.cameraAnimData.targetTag && curState >= EState.PlayableStart && flag && !IsReset)
		{
			InternalPlayCameraAnimation(worldUnitInstanceComponent.entityHandle.entity.transform.GetRawTransform());
		}
	}

	private bool CanAddEntityTriggerEnter(AzurUnitInstanceComponentBase graphComp)
	{
		string tag = graphComp.belongObject.tag;
		if (tag == m_InitData.tagData.tagEntrance || tag == m_InitData.tagData.tagRockFall1 || tag == m_InitData.tagData.tagRockFall2 || tag == m_InitData.tagData.tagWater || tag == m_InitData.tagData.tagWallFall || tag == m_InitData.tagData.tagUpWater || tag == m_InitData.tagData.tagExit || tag.Contains("[show]") || tag.Contains("[play]"))
		{
			return true;
		}
		return false;
	}

	private void AddEntityTriggerEnter(AzurUnitInstanceComponentBase graphComp)
	{
		WorldUnitInstanceComponent worldUnitComp = graphComp as WorldUnitInstanceComponent;
		if (worldUnitComp == null || worldUnitComp.entity == null || !worldUnitComp.entity.IsValid() || !(worldUnitComp.entity.model is ItemModelControl itemModelControl))
		{
			return;
		}
		foreach (TriggerCallback triggerCallback in itemModelControl.triggerCallbacks)
		{
			if (!(triggerCallback == null))
			{
				triggerCallback.RemoveCollisionProbeEnter(ECollisionMask.Hero, OnCollisionProbeEnter);
				triggerCallback.AddCollisionProbeEnter(ECollisionMask.Hero, isTrigger: true, OnCollisionProbeEnter);
			}
		}
		void OnCollisionProbeEnter(ICollisionProbe probe)
		{
			InternalOnEntranceEnter(probe, worldUnitComp);
		}
	}

	private void PlaySFX(string sfxName, EntityHandle entityHandle = null)
	{
		if (!string.IsNullOrEmpty(sfxName))
		{
			if (entityHandle != null)
			{
				AudioManager.Play(sfxName, entityHandle?.entity?.transform.gameObject);
			}
			else
			{
				AudioManager.Play(sfxName);
			}
		}
	}

	private EntityHandle GetPlayableObjectEntity(PlayableObjectBase obj)
	{
		if (obj is PlayableObjectSpawner)
		{
			obj.TryGetWorldEntity(out var entityHandle);
			return entityHandle;
		}
		return null;
	}

	private void AddWallFallWaterTrigger(AzurUnitInstanceComponentBase graphComp)
	{
		WorldUnitInstanceComponent worldUnitComp = graphComp as WorldUnitInstanceComponent;
		if (worldUnitComp == null || worldUnitComp.entity == null || !worldUnitComp.entity.IsValid() || !(worldUnitComp.entity.model is ItemModelControl itemModelControl))
		{
			return;
		}
		foreach (TriggerCallback triggerCallback in itemModelControl.triggerCallbacks)
		{
			if (!(triggerCallback == null))
			{
				triggerCallback.AddCollisionProbeEnter(ECollisionMask.WorldItem, isTrigger: true, OnWaterEnter);
			}
		}
		void OnWaterEnter(ICollisionProbe probe)
		{
			OnWallFallWaterEnter(worldUnitComp);
		}
	}

	private void OnWallFallWaterEnter(WorldUnitInstanceComponent wallComp)
	{
		if (!m_IsCollapsedWallSFXPlayed)
		{
			m_IsCollapsedWallSFXPlayed = true;
			EntityHandle entityHandle = null;
			if (wallComp?.entityHandle != null && wallComp.entityHandle.IsValid())
			{
				entityHandle = wallComp.entityHandle;
			}
			PlaySFX(m_InitData.sfxData.collapsedWallSFX, entityHandle);
		}
	}

	private bool CanPlayTimeline(WorldUnitInstanceComponent worldUnitComp)
	{
		if (worldUnitComp == null)
		{
			return false;
		}
		string tag = worldUnitComp.belongObject.tag;
		if (tag == m_InitData.tagData.tagRockFall1 || tag == m_InitData.tagData.tagRockFall2 || tag == m_InitData.tagData.tagWater || tag == m_InitData.tagData.tagWallFall || tag == m_InitData.tagData.tagUpWater || tag == m_InitData.tagData.tagDoor)
		{
			return true;
		}
		return false;
	}

	private void CheckStartPlayTimeline(WorldUnitInstanceComponent worldUnitComp)
	{
		if (CanPlayTimeline(worldUnitComp) && worldUnitComp != null && worldUnitComp.entityHandle != null && worldUnitComp.entityHandle.IsValid() && worldUnitComp.entityHandle != null && !(m_IsTimelinePlayed.TryGetValue(worldUnitComp.belongObject.tag, out var value) & value))
		{
			m_IsTimelinePlayed.set_Item(worldUnitComp.belongObject.tag, true);
			string timelineName = m_InitData.defaultTimelineName;
			if (worldUnitComp.belongObject.tag == m_InitData.tagData.tagDoor)
			{
				timelineName = m_InitData.doorTimelineName;
			}
			PlayableObjectPerformComponent playableObjectPerformComponent = worldUnitComp.belongObject.AddComponent<PlayableObjectPerformComponent>();
			playableObjectPerformComponent.SetData(timelineName, worldUnitComp.entityHandle, () =>
			{
				OnPlayTimelineEnd(worldUnitComp);
			});
			playableObjectPerformComponent.OnStartInput(0f);
		}
	}

	private void CheckSetPlayTimelineToStart(WorldUnitInstanceComponent worldUnitComp)
	{
		if (CanPlayTimeline(worldUnitComp) && worldUnitComp != null && worldUnitComp.entityHandle != null && worldUnitComp.entityHandle.IsValid() && worldUnitComp.entityHandle != null && !(m_IsTimelinePlayed.TryGetValue(worldUnitComp.belongObject.tag, out var value) & value))
		{
			m_IsTimelinePlayed.set_Item(worldUnitComp.belongObject.tag, true);
			string timelineName = m_InitData.defaultTimelineName;
			if (worldUnitComp.belongObject.tag == m_InitData.tagData.tagDoor)
			{
				timelineName = m_InitData.doorTimelineName;
			}
			PlayableObjectPerformComponent playableObjectPerformComponent = worldUnitComp.belongObject.AddComponent<PlayableObjectPerformComponent>();
			playableObjectPerformComponent.SetData(timelineName, worldUnitComp.entityHandle, () =>
			{
				OnPlayTimelineEnd(worldUnitComp);
			});
			playableObjectPerformComponent.OnJumpStartInput();
		}
	}

	private void SetVirtualState(PlayableObjectBase playableObject, string stateName)
	{
		if (playableObject != null && !string.IsNullOrEmpty(stateName) && playableObject is PlayableObjectSpawner { sealedUnit: not null } playableObjectSpawner)
		{
			WorldUnitVirtualStateComponent worldUnitVirtualStateComponent = playableObjectSpawner.sealedUnit.GetComponent<WorldUnitVirtualStateComponent>();
			if (worldUnitVirtualStateComponent == null)
			{
				worldUnitVirtualStateComponent = playableObjectSpawner.sealedUnit.AddComponent<WorldUnitVirtualStateComponent>();
			}
			worldUnitVirtualStateComponent.SetVirtualState(stateName);
		}
	}

	private void OnPlayTimelineEnd(WorldUnitInstanceComponent worldUnitComp)
	{
		if (worldUnitComp != null && worldUnitComp.belongObject.tag == m_InitData.tagData.tagDoor)
		{
			OnCloseDoorEnd?.Invoke();
		}
	}

	private void OnEventOnInstanceDestroy(AzurUnitInstanceComponentBase graphComp)
	{
	}

	private void InternalOnEntranceEnter(ICollisionProbe probe, AzurUnitInstanceComponentBase graphComp)
	{
		if (graphComp == null || graphComp.belongObject == null)
		{
			return;
		}
		if (graphComp.belongObject.tag == m_InitData.tagData.tagEntrance)
		{
			if (curState == EState.Ready)
			{
				SetState(EState.EnterEntrance);
			}
			return;
		}
		if (graphComp.belongObject.tag == m_InitData.tagData.tagWater)
		{
			if (curState != EState.Exit)
			{
				SetState(EState.FallInWater);
			}
			return;
		}
		if (graphComp.belongObject.tag == m_InitData.tagData.tagExit)
		{
			SetState(EState.Exit);
			return;
		}
		foreach (KeyValuePair<string, string> showTagName in m_ShowTagNames)
		{
			if (showTagName.Value == graphComp.belongObject.tag)
			{
				CreateWithTag(showTagName.Key);
				if (showTagName.Key == m_InitData.tagData.tagRockFall1 || showTagName.Key == m_InitData.tagData.tagRockFall2)
				{
					StartCheckRockFall();
				}
			}
		}
		foreach (KeyValuePair<string, string> playTagName in m_PlayTagNames)
		{
			if (playTagName.Value == graphComp.belongObject.tag)
			{
				if (playTagName.Key == m_InitData.tagData.tagExit)
				{
					DoOpenGate();
				}
				PlayableObjectBase firstPlayableObject = GetFirstPlayableObject(playTagName.Key);
				if (firstPlayableObject != null && firstPlayableObject is PlayableObjectSpawner { sealedUnit: var sealedUnit })
				{
					WorldUnitInstanceComponent worldUnitComp = sealedUnit?.GetComponent<WorldUnitInstanceComponent>();
					CheckStartPlayTimeline(worldUnitComp);
				}
			}
		}
	}

	public void SetDoorOpen()
	{
		List<WorldUnitInstanceComponent> list = AzurCollectionPool<List<WorldUnitInstanceComponent>, WorldUnitInstanceComponent>.Get();
		list.Clear();
		GetValidEntityComps(m_InitData.tagData.tagDoor, list);
		using (List<WorldUnitInstanceComponent>.Enumerator enumerator = list.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				WorldUnitInstanceComponent current = enumerator.Current;
				CheckSetPlayTimelineToStart(current);
			}
		}
		AzurCollectionPool<List<WorldUnitInstanceComponent>, WorldUnitInstanceComponent>.Release(list);
	}

	public void DoCloseDoor()
	{
		List<WorldUnitInstanceComponent> list = AzurCollectionPool<List<WorldUnitInstanceComponent>, WorldUnitInstanceComponent>.Get();
		list.Clear();
		GetValidEntityComps(m_InitData.tagData.tagDoor, list);
		using (List<WorldUnitInstanceComponent>.Enumerator enumerator = list.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				WorldUnitInstanceComponent current = enumerator.Current;
				CheckStartPlayTimeline(current);
			}
		}
		AzurCollectionPool<List<WorldUnitInstanceComponent>, WorldUnitInstanceComponent>.Release(list);
	}

	public void DoCloseGate()
	{
		SetVirtualState(GetFirstPlayableObject(m_InitData.tagData.tagGate), m_InitData.gateClosingState);
	}

	public void DoOpenGate()
	{
		SetVirtualState(GetFirstPlayableObject(m_InitData.tagData.tagGate), m_InitData.gateOpeningState);
	}

	public void DoRockRingRotate()
	{
		PlayableObjectBase firstPlayableObject = GetFirstPlayableObject(m_InitData.tagData.tagRockRing);
		SetVirtualState(firstPlayableObject, m_InitData.rockRingRotateState);
		PlaySFX(m_InitData.sfxData.rotateRingSFX, GetPlayableObjectEntity(firstPlayableObject));
	}

	public void ResetRockRingIdle()
	{
		SetVirtualState(GetFirstPlayableObject(m_InitData.tagData.tagRockRing), m_InitData.rockRingIdleState);
	}

	public void DoWaterUp()
	{
		PlayableObjectBase firstPlayableObject = GetFirstPlayableObject(m_InitData.tagData.tagWater);
		SetVirtualState(firstPlayableObject, m_InitData.waterUpState);
		PlaySFX(m_InitData.sfxData.waterUpSFX, GetPlayableObjectEntity(firstPlayableObject));
	}

	public void DoWaterResetIdle()
	{
		SetVirtualState(GetFirstPlayableObject(m_InitData.tagData.tagWater), m_InitData.waterResetIdleState);
	}

	public void DoCameraAnimation()
	{
		CreateWithTag(m_InitData.cameraAnimData.targetTag);
	}

	public void SetReady()
	{
		if (curState == EState.Initialize)
		{
			SetState(EState.Ready);
		}
	}

	private void InternalPlayCameraAnimation(Transform cameraTarget)
	{
		SetState(EState.CameraAnim);
		AzurWorld.WorldCameraMgr.ChangeToCamera(cameraTarget, m_InitData.cameraAnimData.cameraCfgId, m_InitData.cameraAnimData.inTime, OnPlayCameraAnimationEnd);
	}

	private void OnPlayCameraAnimationEnd()
	{
		AzurWorld.WorldCameraMgr.ExitCamera(m_InitData.cameraAnimData.outTime, OnCameraAnimEnd);
	}

	public void ShowIndicator()
	{
		_playableUnit.GetComponent<PlayableIndicatorComponent>().SetData(m_InitData.indicatorData).ShowIndicator();
	}

	public void StartCameraShake()
	{
		m_CameraShakeState = CameraShakeState.Delay;
		m_NextShakeCheckTime = Time.time + m_InitData.cameraShakeData.delay;
	}

	public void ShowEnvironment()
	{
		CreateWithTag(m_InitData.tagData.tagEnvironment);
	}

	public void DoStartRun()
	{
		SetState(EState.StartRun);
	}

	private void InternalStartCameraShake(bool shakeToStop)
	{
		CameraShakeData shakeData = new CameraShakeData
		{
			frequencyGain = m_InitData.cameraShakeData.frequency,
			amplitudeGain = (shakeToStop ? 0f : m_InitData.cameraShakeData.amplitude),
			posFreParam = m_InitData.cameraShakeData.positionFrequency,
			posAmpParam = m_InitData.cameraShakeData.positionAmplitude,
			rotFreParam = m_InitData.cameraShakeData.rotationFrequency,
			rotAmpParam = m_InitData.cameraShakeData.rotationAmplitude,
			offset = m_InitData.cameraShakeData.offset,
			fadeOut = m_InitData.cameraShakeData.fadeOut,
			isRandom = m_InitData.cameraShakeData.isRandom,
			m_dampingTime = m_InitData.cameraShakeData.dampingTime,
			type = (int)m_InitData.cameraShakeData.type
		};
		m_CameraShakeTactics?.StopShakeCamera();
		m_CameraShakeTactics = CameraManager.GetTactics();
		m_CameraShakeTactics.ShakeCamera(shakeData);
	}

	private void StopCameraShake()
	{
		if (m_CameraShakeTactics != null)
		{
			m_CameraShakeTactics.StopShakeCamera();
			m_CameraShakeTactics = null;
		}
	}

	private void StartCheckRockFall()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity != null)
		{
			CharacterMovement characterMovement = controllingHeroEntity.GetEntity<AliveEntity>().characterMovement;
			if (!(m_HeroMovement == characterMovement))
			{
				StopCheckRockFall();
				m_HeroMovement = characterMovement;
				CharacterMovement heroMovement = m_HeroMovement;
				heroMovement.BeforeFilterCollided = (Action<EntityHandle>)Delegate.Remove(heroMovement.BeforeFilterCollided, new Action<EntityHandle>(OnHeroTriggerEnter));
				CharacterMovement heroMovement2 = m_HeroMovement;
				heroMovement2.BeforeFilterCollided = (Action<EntityHandle>)Delegate.Combine(heroMovement2.BeforeFilterCollided, new Action<EntityHandle>(OnHeroTriggerEnter));
				m_HeroMovement.Collided -= OnHeroItemTrigger;
				m_HeroMovement.Collided += OnHeroItemTrigger;
			}
		}
	}

	private void StopCheckRockFall()
	{
		if (m_HeroMovement != null)
		{
			CharacterMovement heroMovement = m_HeroMovement;
			heroMovement.BeforeFilterCollided = (Action<EntityHandle>)Delegate.Remove(heroMovement.BeforeFilterCollided, new Action<EntityHandle>(OnHeroTriggerEnter));
			m_HeroMovement.Collided -= OnHeroItemTrigger;
			m_HeroMovement = null;
		}
	}

	private void OnHeroTriggerEnter(EntityHandle handle)
	{
	}

	private void OnHeroItemTrigger(ref CollisionResult collisionResult)
	{
		if (m_HeroMovement == null)
		{
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || controllingEntity.GetEntity<AliveEntity>() == null)
		{
			return;
		}
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collisionResult.collider);
		if (entityFromCollider.entityHandle == null)
		{
			return;
		}
		foreach (KeyValuePair<int, PlayableObjectBase> item in _playableUnit.playableObjectDic)
		{
			if ((!(item.Value.tag != m_InitData.tagData.tagRockFall1) || !(item.Value.tag != m_InitData.tagData.tagRockFall2)) && item.Value is PlayableObjectSpawner { sealedUnit: var sealedUnit })
			{
				WorldUnitInstanceComponent worldUnitInstanceComponent = sealedUnit?.GetComponent<WorldUnitInstanceComponent>();
				if (worldUnitInstanceComponent != null && worldUnitInstanceComponent.entityHandle != null && worldUnitInstanceComponent.entityHandle == entityFromCollider.entityHandle)
				{
					OnRockFallHitHero(entityFromCollider.entityHandle, controllingEntity, ref collisionResult);
					break;
				}
			}
		}
	}

	private void OnRockFallHitHero(EntityHandle formEntity, EntityHandle toEntity, ref CollisionResult collisionResult)
	{
		float time = Time.time;
		if (!(time - m_ElementAddedTime < 0.5f))
		{
			m_ElementAddedTime = time;
			ConfigObject element = SkillConfigManager.GetElement(m_InitData.elementIdRockFallHit);
			if (!(element == null) && ClassManager.Get(ElementRuntimeTypeMap.GetElementRuntimeType(element.type)) is DamageElement damageElement)
			{
				damageElement.Parse(element, SkillSourceStruct.s_default, CustomBattleVerifyInfo.s_null);
				damageElement.SetExecutor(formEntity, toEntity);
				damageElement.SetAttackerCacheInfo(collisionResult.point, collisionResult.normal);
				toEntity.GetEntity<AliveEntity>().Execute(damageElement);
			}
		}
	}

	public void DoFailTransfer()
	{
		if (curState != EState.FallInWater)
		{
			return;
		}
		if (_playableUnit != null)
		{
			if (_playableUnit.IsFinish())
			{
				return;
			}
			PlayableResetComponent playableResetComponent = _playableUnit.GetComponent<PlayableResetComponent>();
			if (playableResetComponent == null)
			{
				playableResetComponent = _playableUnit.AddComponent<PlayableResetComponent>();
			}
			playableResetComponent.businessResetCount++;
		}
		m_IsTimelinePlayed.Clear();
		m_IsCollapsedWallSFXPlayed = false;
	}

	public void RestartIndicator()
	{
		_playableUnit.AddComponent<PlayableIndicatorComponent>().RestartIndicator();
	}

	public void InputEnableSwitch(bool enable)
	{
		if (enable)
		{
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.Playable);
		}
		else
		{
			InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.Playable);
		}
	}
}
