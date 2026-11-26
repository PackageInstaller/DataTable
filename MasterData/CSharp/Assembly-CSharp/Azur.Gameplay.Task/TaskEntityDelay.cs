using System;
using System.Collections;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.FeatureControl;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskEntityDelay : TaskEntityBase
{
	private long m_corountine_id = -1L;

	private readonly List<int> m_disabledSystemIds = new List<int>();

	private bool m_systemFunctionsDisabled;

	public override void Creat()
	{
		base.Creat();
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
	}

	public override void Execute()
	{
		base.Execute();
		DisableSystemFunctions();
		RegisterDelayEvents();
		base.RegisterLinstener(TriggerOver, needPaused: false);
	}

	private void RegisterDelayEvents()
	{
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		DriveManager.AddDrive(EExternalDrive.HeroAllDead, OnHeroAllDead);
	}

	private void TriggerOver()
	{
		TaskDelayData contentData = GetContentData<TaskDelayData>();
		if (contentData.delayTime > 0f)
		{
			m_corountine_id = CoroutineManager.Start(ExecuteDelay(contentData.delayTime));
		}
		else
		{
			OnDelaySuccess();
		}
	}

	private IEnumerator ExecuteDelay(float time)
	{
		yield return new UnityEngine.WaitForSeconds(time);
		OnDelaySuccess();
	}

	private void OnDelaySuccess()
	{
		RestoreSystemFunctions();
		StepOver();
		Complate();
	}

	public override void Complate()
	{
		RestoreSystemFunctions();
		ClearEvent();
		base.Complate();
	}

	public override void Delete()
	{
		Interrupt();
		ClearEvent();
		base.Delete();
	}

	private void DisableSystemFunctions()
	{
		if (m_systemFunctionsDisabled)
		{
			return;
		}
		m_disabledSystemIds.Clear();
		foreach (KeyValuePair<int, TDSystemUnlock> item in TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance())
		{
			int key = item.Key;
			if (key > 0)
			{
				m_disabledSystemIds.Add(key);
			}
		}
		if (m_disabledSystemIds.Count > 0 && AzurWorld.FeatureControlMgr != null)
		{
			AzurWorld.FeatureControlMgr.InsetDisableFeatureId(FeatureControlTarget.TaskBlock, m_disabledSystemIds);
			m_systemFunctionsDisabled = true;
		}
	}

	private void RestoreSystemFunctions()
	{
		if (m_systemFunctionsDisabled)
		{
			m_systemFunctionsDisabled = false;
			if (m_disabledSystemIds.Count > 0 && AzurWorld.FeatureControlMgr != null)
			{
				AzurWorld.FeatureControlMgr.RemoveDisableFeatureId(FeatureControlTarget.TaskBlock, m_disabledSystemIds);
			}
			m_disabledSystemIds.Clear();
		}
	}

	private void ClearEvent()
	{
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		DriveManager.RemoveDrive(EExternalDrive.HeroAllDead, OnHeroAllDead);
	}

	private void OnHeroAllDead(BaseDriveArgs obj)
	{
		InterruptAndSuccess();
	}

	private void OnCutWorldStart(EGameFlowEvent id, VarList args)
	{
		InterruptAndSuccess();
	}

	public void Interrupt()
	{
		if (m_corountine_id != -1)
		{
			CoroutineManager.Stop(m_corountine_id);
			m_corountine_id = -1L;
		}
		RestoreSystemFunctions();
	}

	public void InterruptAndSuccess()
	{
		if (GetState() && !IsComplate() && !IsStepOver())
		{
			Interrupt();
			OnDelaySuccess();
		}
	}
}
