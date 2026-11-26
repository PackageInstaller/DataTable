using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskEntityWorldUnitVirtualStateCheck : TaskEntityBase
{
	private bool m_HasReported;

	private TaskCondWorldUnitVirtualStateData Data => GetContentData<TaskCondWorldUnitVirtualStateData>();

	public override void Creat()
	{
		base.Creat();
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskObjectReadyRefresh, OnTaskObjectReadyRefresh);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.WorldUnitVirtualStateChanged, OnWorldUnitVirtualStateChanged);
	}

	public override void Execute()
	{
		base.Execute();
		RegisterLinstener(TryToExecute);
		TryToExecute();
		StepOver();
	}

	public override void Delete()
	{
		UnregisterEvents();
		m_HasReported = false;
		base.Delete();
	}

	public override void Complate()
	{
		UnregisterEvents();
		base.Complate();
	}

	protected override void TryToExecute()
	{
		if (m_HasReported || IsComplate())
		{
			return;
		}
		TaskCondWorldUnitVirtualStateData data = Data;
		if (IsCurrentVirtualStateMatched(data))
		{
			m_HasReported = true;
			int callbackVersion = version;
			m_taskStore.ReqDoTaskIndexStep(data.conditionId, GetReportCreateNpcId(data), m_taskId, m_nodeId, index, (int errorcode, object msgdata) =>
			{
				OnTaskComplete(callbackVersion, errorcode, msgdata);
			});
		}
	}

	private void OnTaskObjectReadyRefresh(ETaskEvent id, VarList args)
	{
		TryToExecute();
	}

	private void OnWorldUnitVirtualStateChanged(ETaskEvent id, VarList args)
	{
		TaskCondWorldUnitVirtualStateData data = Data;
		if (data != null && args != null && args.GetInt(0) == data.worldMapId)
		{
			TryToExecute();
		}
	}

	private void OnTaskComplete(int callbackVersion, int errorcode, object msgdata)
	{
		if (callbackVersion == version && Data != null && !AzurWorld.TaskMgr.IsFullReconnectPending && errorcode != 0)
		{
			m_HasReported = false;
		}
	}

	private static int GetReportCreateNpcId(TaskCondWorldUnitVirtualStateData data)
	{
		if (data == null || data.createNpcId <= 0)
		{
			return data?.worldMapId ?? 0;
		}
		return data.createNpcId;
	}

	private static bool IsCurrentVirtualStateMatched(TaskCondWorldUnitVirtualStateData data)
	{
		if (data == null || data.worldMapId <= 0 || string.IsNullOrEmpty(data.virtualState))
		{
			return false;
		}
		if (data.sceneId > 0 && AzurWorld.Instance.CurWorldId != data.sceneId)
		{
			return false;
		}
		WorldUnitVirtualStateComponent worldUnitVirtualStateComponent = AzurWorld.WorldMapMgr.GetWorldMapUnit(data.worldMapId)?.GetComponent<WorldUnitVirtualStateComponent>();
		if (worldUnitVirtualStateComponent != null)
		{
			return string.Equals(worldUnitVirtualStateComponent.CurrentVirtualState, data.virtualState, StringComparison.Ordinal);
		}
		return false;
	}

	private void UnregisterEvents()
	{
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskObjectReadyRefresh, OnTaskObjectReadyRefresh);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.WorldUnitVirtualStateChanged, OnWorldUnitVirtualStateChanged);
	}
}
