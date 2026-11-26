using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public class TaskPlayableObject : TaskBaseObject
{
	private PlayableUnit m_PlayableUnit;

	private bool m_HasResetPlayableOnUntrace;

	private bool m_WasTracing;

	private bool m_DeletePlayableAfterStop;

	public TaskPlayableOverrideData taskPlayableData => TryGetOverrideData<TaskPlayableOverrideData>();

	private PlayableUnit playableUnit
	{
		get
		{
			if (taskPlayableData != null)
			{
				int num = TaskDerivedIdUtility.ToLegacyIntId(taskPlayableData.createNpcId);
				if (m_PlayableUnit == null || m_PlayableUnit.id != num)
				{
					m_PlayableUnit = AzurWorld.PlayableUnitMgr?.GetUnit(num);
				}
			}
			return m_PlayableUnit;
		}
	}

	public override void CreateObject()
	{
		base.CreateObject();
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskChangeTraceTask, OnChangeTraceTask);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoadStart, OnSceneLoadStart);
	}

	public override void CreateObjectEntity()
	{
		m_HasResetPlayableOnUntrace = false;
		m_PlayableUnit = AzurWorld.PlayableUnitMgr.CreateUnit(TaskDerivedIdUtility.ToLegacyIntId(taskPlayableData.createNpcId), default, EPlayableCreateReason.Task);
	}

	public override void InitTaskObjectInfor(TaskBaseOverrideData playableData, int taskId, TaskCore taskCore = null)
	{
		base.InitTaskObjectInfor(playableData, taskId, taskCore);
		m_WasTracing = CheckTrackOperate(limitToFirst: false);
		CreateObjectEntity();
	}

	public override bool TryDeleteEntity()
	{
		if (playableUnit != null)
		{
			CustomDeletePlayableObject();
		}
		return false;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_HasResetPlayableOnUntrace = false;
		m_WasTracing = false;
		UnregisterDeleteAfterStop(playableUnit);
		m_DeletePlayableAfterStop = false;
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskChangeTraceTask, OnChangeTraceTask);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoadStart, OnSceneLoadStart);
	}

	public override bool DestroyObject(bool forceDelete = false)
	{
		if (playableUnit != null)
		{
			CustomDeletePlayableObject();
			return false;
		}
		return IsDeleted(forceDelete);
	}

	public override void SetVisableObject(bool isShow = false, EEntityHideSource source = EEntityHideSource.TaskCreateNpc)
	{
		if (isShow)
		{
			if (taskPlayableData == null)
			{
				return;
			}
			if (AzurWorld.PlayableUnitMgr.GetUnit(TaskDerivedIdUtility.ToLegacyIntId(taskPlayableData.createNpcId)) == null)
			{
				if (OnPlayableCreateCheck())
				{
					CreateObjectEntity();
				}
			}
			else if (m_PlayableUnit != null)
			{
				m_PlayableUnit.SetVisible(isShow, source);
			}
		}
		else if (m_PlayableUnit != null)
		{
			if (source != EEntityHideSource.PlayStory)
			{
				m_PlayableUnit.ForceHideScreenUI();
			}
			m_PlayableUnit.SetVisible(isShow, source);
		}
	}

	private void CustomDeletePlayableObject()
	{
		UnregisterDeleteAfterStop(playableUnit);
		m_DeletePlayableAfterStop = false;
		playableUnit?.ForceHideScreenUI();
		AzurWorld.PlayableUnitMgr.DestroyUnit(playableUnit);
		m_PlayableUnit = null;
	}

	private bool IsDeleted(bool forceDelete = false)
	{
		return playableUnit == null;
	}

	private void OnChangeTraceTask(ETaskEvent id, VarList args)
	{
		bool flag = CheckTrackOperate(limitToFirst: false);
		bool wasTracing = m_WasTracing;
		m_WasTracing = flag;
		if (wasTracing && !flag)
		{
			if (!StopStartedPlayableOnUntrace())
			{
				CustomDeletePlayableObject();
				return;
			}
		}
		else
		{
			m_HasResetPlayableOnUntrace = false;
		}
		SetVisableObject(flag);
	}

	private void OnSceneLoadStart(EWorldEvent id, VarList args)
	{
		if (playableUnit != null)
		{
			CustomDeletePlayableObject();
		}
	}

	private void ToCreatePlayable()
	{
		if (!WorldSceneManager.IsLoadingComplete(null))
		{
			return;
		}
		if (OnPlayableCreateCheck())
		{
			CreateObjectEntity();
		}
		else
		{
			if (playableUnit == null)
			{
				return;
			}
			if (!CheckTrackOperate(limitToFirst: false))
			{
				if (m_WasTracing && !StopStartedPlayableOnUntrace())
				{
					CustomDeletePlayableObject();
					return;
				}
				m_WasTracing = false;
				SetVisableObject();
			}
			else
			{
				m_WasTracing = true;
				CustomDeletePlayableObject();
			}
		}
	}

	public override void RefreshAfterWorldReady()
	{
		ToCreatePlayable();
	}

	private bool StopStartedPlayableOnUntrace()
	{
		PlayableUnit playableUnit = this.playableUnit;
		if (playableUnit == null || m_HasResetPlayableOnUntrace)
		{
			return playableUnit != null;
		}
		if (!AzurWorld.PlayableUnitMgr.IsPlayableRunning(playableUnit.id))
		{
			return false;
		}
		m_HasResetPlayableOnUntrace = true;
		RegisterDeleteAfterStop(playableUnit);
		if (AzurWorld.PlayableUnitMgr.TryStopPlayable(playableUnit))
		{
			CustomDeletePlayableObject();
		}
		return true;
	}

	private void RegisterDeleteAfterStop(PlayableUnit unit)
	{
		if (unit?.node != null)
		{
			m_DeletePlayableAfterStop = true;
			unit.node.OnPlayableStopEvent -= OnPlayableStoppedAfterUntrace;
			unit.node.OnPlayableStopEvent += OnPlayableStoppedAfterUntrace;
		}
	}

	private void UnregisterDeleteAfterStop(PlayableUnit unit)
	{
		if (unit?.node != null)
		{
			unit.node.OnPlayableStopEvent -= OnPlayableStoppedAfterUntrace;
		}
	}

	private void OnPlayableStoppedAfterUntrace(PlayableUnit unit)
	{
		if (!m_DeletePlayableAfterStop || unit == null || taskPlayableData == null || unit.id != TaskDerivedIdUtility.ToLegacyIntId(taskPlayableData.createNpcId))
		{
			return;
		}
		UnregisterDeleteAfterStop(unit);
		m_DeletePlayableAfterStop = false;
		AzurWorld.Instance.worldTimer.Once((float _) =>
		{
			if (!CheckTrackOperate(limitToFirst: false) && playableUnit != null && playableUnit.id == unit.id)
			{
				CustomDeletePlayableObject();
			}
		}, 0f);
	}

	private bool OnPlayableCreateCheck()
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (AzurWorld.TaskMgr.IsFinishTask(taskId))
		{
			return false;
		}
		if (!CheckTrackOperate(limitToFirst: false))
		{
			return false;
		}
		if (taskPlayableData == null)
		{
			return false;
		}
		if (taskPlayableData.sceneId != curWorldId)
		{
			return false;
		}
		return true;
	}

	public override void ClearRuntimeForFullReconnect()
	{
		DestroyObject(forceDelete: true);
	}
}
