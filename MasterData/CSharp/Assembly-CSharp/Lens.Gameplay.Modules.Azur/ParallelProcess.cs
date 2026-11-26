using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class ParallelProcess : BaseProcess
{
	private List<BaseProcess> m_processList = new List<BaseProcess>();

	public static ParallelProcess GetProcess(Action endCallBack = null, params BaseProcess[] processList)
	{
		ParallelProcess parallelProcess = ClassManager.Get<ParallelProcess>();
		foreach (BaseProcess process in processList)
		{
			parallelProcess.AddProcess(process);
		}
		parallelProcess.Init(endCallBack);
		return parallelProcess;
	}

	public override void OnReset()
	{
		base.OnReset();
		foreach (BaseProcess process in m_processList)
		{
			ClassManager.Free(process);
		}
		m_processList.Clear();
	}

	protected override void OnStart()
	{
		base.OnStart();
		foreach (BaseProcess process in m_processList)
		{
			if (process != null && process.State == EProcessState.Init)
			{
				process.Start();
			}
		}
		RefreshState();
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		foreach (BaseProcess process in m_processList)
		{
			if (process != null && process.State == EProcessState.Running)
			{
				process.Update(deltaTime);
			}
		}
		RefreshState();
	}

	public void AddProcess(BaseProcess process)
	{
		m_processList.Add(process);
	}

	private void RefreshState()
	{
		foreach (BaseProcess process in m_processList)
		{
			if (process.State != EProcessState.End)
			{
				return;
			}
		}
		End();
	}
}
