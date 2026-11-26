using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Task;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.World.WorldInteract;

public class PlayableEntranceAction : WorldInteractActionBase
{
	private int m_PlayableId;

	private bool m_RegisteredTaskTraceEvent;

	private bool m_RegisteredPlayableStateCallback;

	public override void InitAction(WorldInteractObject interact)
	{
		RegisterTaskTraceEvents();
		RegisterPlayableStateCallback();
		RefreshPresentationAvailability();
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (!m_RegisteredPlayableStateCallback)
		{
			RegisterPlayableStateCallback();
			if (m_RegisteredPlayableStateCallback)
			{
				RefreshPresentationAvailability();
			}
		}
		return base.CanTrigger(inRange, data);
	}

	protected override void OnDestroy()
	{
		UnregisterTaskTraceEvents();
		UnregisterPlayableStateCallback();
		m_RegisteredPlayableStateCallback = false;
		m_PlayableId = 0;
		base.OnDestroy();
	}

	private void RefreshPresentationAvailability()
	{
		Owner?.SetPresentationAvailable(ShouldShowEntrance());
	}

	private bool ShouldShowEntrance()
	{
		if (!CheckPlayable())
		{
			return false;
		}
		if (ShouldHideByTaskTrace())
		{
			return false;
		}
		PlayableStore store = StoreManager.GetStore<PlayableStore>();
		if (!PlayableUnitHelper.CheckPlayableUnitExists(m_PlayableId) || PlayableUnitHelper.CheckPlayableFinish(m_PlayableId) || PlayableUnitHelper.CheckAllRewardClaimed(m_PlayableId) || AzurWorld.PlayableUnitMgr.IsPlayableRunning(m_PlayableId) || (store != null && store.CheckCanClaimAllReward(m_PlayableId)))
		{
			return false;
		}
		return true;
	}

	private bool ShouldHideByTaskTrace()
	{
		foreach (TraceInfoBase item in AzurWorld.TaskMgr.GetTaskTraceInfosBySceneId(AzurWorld.Instance.CurWorldId))
		{
			int playableIdFromTrace = AzurWorld.TaskMgr.GetPlayableIdFromTrace(item, out var isHideTrace);
			if ((m_PlayableId == playableIdFromTrace) & isHideTrace)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckPlayable()
	{
		if (m_PlayableId != 0)
		{
			return true;
		}
		EntityHandle entityHandle = Host.GetEntityHandle();
		if (entityHandle == null)
		{
			return false;
		}
		if (!PlayableUnitHelper.GetEntityPlayableUnit(entityHandle, out var playableUnitId))
		{
			return false;
		}
		m_PlayableId = playableUnitId;
		return m_PlayableId != 0;
	}

	private void OnPlayableSetStep(PlayableUnit unit, int step)
	{
		RefreshPresentationAvailability();
	}

	private void OnPlayableStart(PlayableUnit unit)
	{
		RefreshPresentationAvailability();
	}

	private void OnPlayableStop(PlayableUnit unit)
	{
		RefreshPresentationAvailability();
	}

	private void OnTaskTraceChanged(ETaskEvent id, VarList args)
	{
		RefreshPresentationAvailability();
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

	private void RegisterPlayableStateCallback()
	{
		if (!m_RegisteredPlayableStateCallback && CheckPlayable())
		{
			PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(m_PlayableId);
			if (unit?.node != null)
			{
				unit.node.OnPlayableSetStepEvent -= OnPlayableSetStep;
				unit.node.OnPlayableSetStepEvent += OnPlayableSetStep;
				unit.node.OnPlayableStartEvent -= OnPlayableStart;
				unit.node.OnPlayableStartEvent += OnPlayableStart;
				unit.node.OnPlayableStopEvent -= OnPlayableStop;
				unit.node.OnPlayableStopEvent += OnPlayableStop;
				m_RegisteredPlayableStateCallback = true;
			}
		}
	}

	private void UnregisterPlayableStateCallback()
	{
		if (m_PlayableId != 0)
		{
			PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(m_PlayableId);
			if (unit?.node != null)
			{
				unit.node.OnPlayableSetStepEvent -= OnPlayableSetStep;
				unit.node.OnPlayableStartEvent -= OnPlayableStart;
				unit.node.OnPlayableStopEvent -= OnPlayableStop;
			}
		}
	}
}
