using System;
using System.Collections;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.GameEvent;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskEntityScanCount : TaskEntityBase
{
	private TaskSpatialScopeWatcher m_SpatialScopeWatcher;

	public override void Creat()
	{
		base.Creat();
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnStartScan, OnScanStart);
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
		TaskCondScanCountData contentData2 = GetContentData<TaskCondScanCountData>();
		DisposeSpatialScopeWatcher();
		if (contentData2 != null && contentData2.spatialScope?.enabled == true)
		{
			m_SpatialScopeWatcher = new TaskSpatialScopeWatcher(contentData2.spatialScope);
		}
	}

	public override void Update()
	{
		base.Update();
		m_SpatialScopeWatcher?.Update();
	}

	public override void Execute()
	{
		base.Execute();
		m_SpatialScopeWatcher?.Update();
	}

	public override void Complate()
	{
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnStartScan, OnScanStart);
		DisposeSpatialScopeWatcher();
		base.Complate();
	}

	public override void Delete()
	{
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnStartScan, OnScanStart);
		DisposeSpatialScopeWatcher();
		base.Delete();
	}

	private void OnScanStart(EWorldEvent id, VarList args)
	{
		TaskCondScanCountData contentData = GetContentData<TaskCondScanCountData>();
		m_SpatialScopeWatcher?.Update();
		if (m_SpatialScopeWatcher == null || m_SpatialScopeWatcher.IsInside)
		{
			if ((float)contentData.delayTime > 0f)
			{
				CoroutineManager.Start(DelaySuccess(contentData.delayTime));
				return;
			}
			SendServerMsgCompelete();
			Complate();
			StepOver();
		}
	}

	private IEnumerator DelaySuccess(int time)
	{
		yield return new WaitForSeconds(time);
		SendServerMsgCompelete();
		Complate();
		StepOver();
	}

	private void SendServerMsgCompelete()
	{
		TaskCondScanCountData contentData = GetContentData<TaskCondScanCountData>();
		m_taskStore.ReqDoTaskIndexStep(contentData.conditionId, 0, m_taskId, m_nodeId, index, OnTaskCompelete);
	}

	private void OnTaskCompelete(int errorcode, object msgdata)
	{
	}

	private void DisposeSpatialScopeWatcher()
	{
		m_SpatialScopeWatcher?.Dispose();
		m_SpatialScopeWatcher = null;
	}
}
