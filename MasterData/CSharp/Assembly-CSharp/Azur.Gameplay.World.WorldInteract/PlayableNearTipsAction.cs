using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Task;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.ScreenUI;
using Azur.Gameplay.WorldElapse;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.HUD2;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Pool;

namespace Azur.Gameplay.World.WorldInteract;

public class PlayableNearTipsAction : WorldInteractActionBase
{
	public const int PLAYABLE_HUD_CONFIG_ID = 20020;

	private int m_ShowedTipsEntityId;

	private int m_PlayableId;

	private int m_HudUuid = -1;

	private bool m_InRange;

	private bool m_RegisteredTaskTraceEvent;

	private bool m_LastHudInRange;

	private bool m_LastPlayableHudVisible;

	protected override void OnDestroy()
	{
		UnregisterPlayableStateCallback();
		UnregisterHudVisibleChangedCallback();
		UnregisterHudRegisterCallback();
		UnregisterTaskTraceEvents();
		UnregisterPlayableStateChangedEvent();
		HideScreenUI();
		m_InRange = false;
		m_PlayableId = 0;
		m_LastHudInRange = false;
		m_LastPlayableHudVisible = false;
		base.OnDestroy();
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld))
		{
			return false;
		}
		if (inRange)
		{
			bool flag = IsPlayableHudVisible(out var hudOwnerWorldUnitId);
			bool flag2 = IsHudInCameraRange(hudOwnerWorldUnitId);
			bool flag3 = flag & flag2;
			if (flag2 != m_LastHudInRange || flag3 != m_LastPlayableHudVisible)
			{
				m_LastHudInRange = flag2;
				m_LastPlayableHudVisible = flag3;
				CheckAndRefreshScreenUIVisible();
			}
		}
		return inRange;
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (Host.GetWorldEntity() == null)
		{
			return;
		}
		switch (reason)
		{
		case WorldInteractActionInvoker.InteractReason.Enter:
			m_InRange = true;
			CheckPlayable();
			if (!PlayableUnitHelper.CheckAllRewardClaimed(m_PlayableId))
			{
				RegisterTaskTraceEvents();
				RegisterPlayableStateChangedEvent();
				RegisterPlayableStateCallback();
				RegisterHudVisibleChangedCallback();
				if (m_HudUuid == -1)
				{
					RegisterHudRegisterCallback();
				}
				bool flag = IsPlayableHudVisible(out var hudOwnerWorldUnitId);
				m_LastHudInRange = IsHudInCameraRange(hudOwnerWorldUnitId);
				m_LastPlayableHudVisible = flag && m_LastHudInRange;
				CheckAndRefreshScreenUIVisible();
			}
			break;
		case WorldInteractActionInvoker.InteractReason.Leave:
			m_InRange = false;
			UnregisterPlayableStateCallback();
			UnregisterHudVisibleChangedCallback();
			UnregisterHudRegisterCallback();
			UnregisterTaskTraceEvents();
			UnregisterPlayableStateChangedEvent();
			HideScreenUI();
			m_LastHudInRange = false;
			m_LastPlayableHudVisible = false;
			break;
		}
	}

	private bool IsHudInCameraRange(ulong hudOwnerWorldUnitId = 0uL)
	{
		Camera mainCamera = CameraManager.mainCamera;
		if (mainCamera == null)
		{
			return false;
		}
		Vector3 vector = Host.GetWorldPosition();
		if (hudOwnerWorldUnitId != 0L)
		{
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(hudOwnerWorldUnitId);
			if (worldUnit != null)
			{
				vector = worldUnit.GetCurrentPos();
			}
		}
		Vector3 position = mainCamera.transform.position;
		return (vector - position).sqrMagnitude < 400f;
	}

	private void CheckAndRefreshScreenUIVisible()
	{
		CheckPlayable();
		foreach (TraceInfoBase item in AzurWorld.TaskMgr.GetTaskTraceInfosBySceneId(AzurWorld.Instance.CurWorldId))
		{
			int playableIdFromTrace = AzurWorld.TaskMgr.GetPlayableIdFromTrace(item, out var isHideTrace);
			if ((m_PlayableId == playableIdFromTrace) & isHideTrace)
			{
				HideScreenUI();
				return;
			}
		}
		PlayableStore store = StoreManager.GetStore<PlayableStore>();
		if (!PlayableUnitHelper.CheckPlayableUnitExists(m_PlayableId) || PlayableUnitHelper.CheckPlayableFinish(m_PlayableId) || AzurWorld.PlayableUnitMgr.IsPlayableRunning(m_PlayableId) || (store != null && store.CheckCanClaimAllReward(m_PlayableId)))
		{
			HideScreenUI();
			return;
		}
		bool num = IsPlayableHudVisible(out var hudOwnerWorldUnitId) && IsHudInCameraRange(hudOwnerWorldUnitId);
		bool flag = AzurWorld.ScreenUIMgr.IsEntityHasScreenUI(m_ShowedTipsEntityId);
		if (num)
		{
			if (flag)
			{
				HideScreenUI();
			}
		}
		else if (!flag)
		{
			ShowScreenUI();
		}
	}

	private bool IsPlayableHudVisible(out ulong hudOwnerWorldUnitId)
	{
		hudOwnerWorldUnitId = 0uL;
		ulong valueOrDefault = (Host?.GetWorldEntity()?.worldData.worldUnitId).GetValueOrDefault();
		if (m_HudUuid != -1 && AzurWorld.HUDMgr.IsVisible(m_HudUuid))
		{
			hudOwnerWorldUnitId = valueOrDefault;
			return true;
		}
		bool visible;
		return TryGetPlayableUnitHudVisible(out visible, out hudOwnerWorldUnitId) & visible;
	}

	private bool TryGetPlayableUnitHudVisible(out bool visible, out ulong hudOwnerWorldUnitId)
	{
		visible = false;
		hudOwnerWorldUnitId = 0uL;
		CheckPlayable();
		if (m_PlayableId == 0)
		{
			return false;
		}
		int ownerPlayableObjectId;
		return WorldInteractHUDManager.Instance?.TryGetPlayableHUDVisible(m_PlayableId, 20020, out visible, out hudOwnerWorldUnitId, out ownerPlayableObjectId) ?? false;
	}

	private void HideScreenUI()
	{
		if (m_ShowedTipsEntityId != 0)
		{
			AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(m_ShowedTipsEntityId);
			m_ShowedTipsEntityId = 0;
		}
	}

	private void ShowScreenUI()
	{
		if (m_ShowedTipsEntityId == 0)
		{
			EntityHandle entityHandle = Host.GetEntityHandle();
			if (entityHandle != null && entityHandle.IsValid())
			{
				m_ShowedTipsEntityId = AzurWorld.ScreenUIMgr.CreateScreenUI(entityHandle, ScreenUIDefine.EHideType.Common);
			}
		}
	}

	private void CheckPlayable()
	{
		if (m_PlayableId == 0)
		{
			EntityHandle entityHandle = Host?.GetEntityHandle();
			if (entityHandle != null && PlayableUnitHelper.GetEntityPlayableUnit(entityHandle, out var playableUnitId))
			{
				m_PlayableId = playableUnitId;
			}
		}
	}

	private void OnPlayableSetStep(PlayableUnit unit, int step)
	{
		CheckAndRefreshScreenUIVisible();
	}

	private void OnPlayableStart(PlayableUnit unit)
	{
		CheckAndRefreshScreenUIVisible();
	}

	private void OnPlayableStop(PlayableUnit unit)
	{
		CheckAndRefreshScreenUIVisible();
	}

	private void RegisterPlayableStateCallback()
	{
		CheckPlayable();
		PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(m_PlayableId);
		if (unit?.node != null)
		{
			unit.node.OnPlayableSetStepEvent -= OnPlayableSetStep;
			unit.node.OnPlayableSetStepEvent += OnPlayableSetStep;
			unit.node.OnPlayableStartEvent -= OnPlayableStart;
			unit.node.OnPlayableStartEvent += OnPlayableStart;
			unit.node.OnPlayableStopEvent -= OnPlayableStop;
			unit.node.OnPlayableStopEvent += OnPlayableStop;
		}
	}

	private void UnregisterPlayableStateCallback()
	{
		CheckPlayable();
		PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(m_PlayableId);
		if (unit?.node != null)
		{
			unit.node.OnPlayableSetStepEvent -= OnPlayableSetStep;
			unit.node.OnPlayableStartEvent -= OnPlayableStart;
			unit.node.OnPlayableStopEvent -= OnPlayableStop;
		}
	}

	private void OnHudVisibleChanged(bool visible, int uuid)
	{
		CheckAndRefreshScreenUIVisible();
	}

	private void RegisterHudVisibleChangedCallback()
	{
		if (m_HudUuid != -1)
		{
			return;
		}
		AliveEntity aliveEntity = Host.GetEntityHandle()?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return;
		}
		HudSystem system = aliveEntity.GetSystem<HudSystem>();
		if (system == null)
		{
			return;
		}
		List<int> hudUuids = CollectionPool<List<int>, int>.Get();
		hudUuids.Clear();
		if (system.TryGetRegisteredHud(WorldHudDefine.EWorldHudType.BubbleIcon, ref hudUuids))
		{
			foreach (int item in hudUuids)
			{
				if (RegisterHudVisibleChangedCallback(item))
				{
					break;
				}
			}
			hudUuids.Clear();
		}
		CollectionPool<List<int>, int>.Release(hudUuids);
	}

	private bool RegisterHudVisibleChangedCallback(int uuid)
	{
		if (m_HudUuid == uuid)
		{
			return false;
		}
		if (AzurWorld.HUDMgr.GetHudConfig(uuid).id == 20020)
		{
			m_HudUuid = uuid;
			AzurWorld.HUDMgr.RegisterHudVisibleChangedCallback(uuid, OnHudVisibleChanged);
			return true;
		}
		return false;
	}

	private void UnregisterHudVisibleChangedCallback()
	{
		if (m_HudUuid != -1)
		{
			AzurWorld.HUDMgr.UnregisterHudVisibleChangedCallback(m_HudUuid, OnHudVisibleChanged);
			m_HudUuid = -1;
		}
	}

	private void OnHudRegister(int uuid)
	{
		RegisterHudVisibleChangedCallback(uuid);
		RegisterPlayableStateCallback();
		CheckAndRefreshScreenUIVisible();
	}

	private void OnTaskTraceChanged(ETaskEvent id, VarList args)
	{
		if (m_InRange)
		{
			RegisterPlayableStateCallback();
			RegisterHudVisibleChangedCallback();
			if (m_HudUuid == -1)
			{
				RegisterHudRegisterCallback();
			}
			CheckAndRefreshScreenUIVisible();
		}
	}

	private void OnPlayableStateChanged(EWorldEvent id, VarList args)
	{
		if (m_InRange && args.GetInt(0) == m_PlayableId)
		{
			CheckAndRefreshScreenUIVisible();
		}
	}

	private void RegisterPlayableStateChangedEvent()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPlayableStateChanged, OnPlayableStateChanged);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnPlayableStateChanged, OnPlayableStateChanged);
	}

	private void UnregisterPlayableStateChangedEvent()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPlayableStateChanged, OnPlayableStateChanged);
	}

	private void RegisterTaskTraceEvents()
	{
		if (!m_RegisteredTaskTraceEvent)
		{
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.RefreshScreenUI, OnTaskTraceChanged);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskChangeTraceTask, OnTaskTraceChanged);
			m_RegisteredTaskTraceEvent = true;
		}
	}

	private void UnregisterTaskTraceEvents()
	{
		if (m_RegisteredTaskTraceEvent)
		{
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.RefreshScreenUI, OnTaskTraceChanged);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskChangeTraceTask, OnTaskTraceChanged);
			m_RegisteredTaskTraceEvent = false;
		}
	}

	private void RegisterHudRegisterCallback()
	{
		AliveEntity aliveEntity = Host.GetEntityHandle()?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			aliveEntity.handler.RemoveOnHudRegisterHandler(OnHudRegister);
			aliveEntity.handler.AddOnHudRegisterHandler(OnHudRegister);
		}
	}

	private void UnregisterHudRegisterCallback()
	{
		(Host.GetEntityHandle()?.GetEntity<AliveEntity>())?.handler.RemoveOnHudRegisterHandler(OnHudRegister);
	}
}
