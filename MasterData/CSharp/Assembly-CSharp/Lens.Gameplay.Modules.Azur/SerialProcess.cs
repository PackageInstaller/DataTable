using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class SerialProcess : BaseProcess
{
	private int m_curProcessIndex;

	private List<BaseProcess> m_processList = new List<BaseProcess>();

	public static SerialProcess GetProcess(Action endCallBack = null, params BaseProcess[] processList)
	{
		SerialProcess serialProcess = ClassManager.Get<SerialProcess>();
		foreach (BaseProcess process in processList)
		{
			serialProcess.AddProcess(process);
		}
		serialProcess.Init(endCallBack);
		return serialProcess;
	}

	public override void OnReset()
	{
		base.OnReset();
		foreach (BaseProcess process in m_processList)
		{
			ClassManager.Free(process);
		}
		m_processList.Clear();
		m_curProcessIndex = 0;
	}

	protected override void OnStart()
	{
		base.OnStart();
		RefreshState();
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		BaseProcess curProcess = GetCurProcess();
		if (curProcess != null && curProcess.State == EProcessState.Running)
		{
			curProcess.Update(deltaTime);
		}
		RefreshState();
	}

	public void AddProcess(BaseProcess process)
	{
		m_processList.Add(process);
	}

	public BaseProcess GetCurProcess()
	{
		if (m_curProcessIndex < m_processList.Count)
		{
			return m_processList.get_Item(m_curProcessIndex);
		}
		return null;
	}

	public int GetProcessCount()
	{
		return m_processList.Count;
	}

	private void RefreshState()
	{
		BaseProcess curProcess = GetCurProcess();
		if (curProcess == null)
		{
			End();
		}
		else if (curProcess.State == EProcessState.Init)
		{
			curProcess.Start();
			RefreshState();
		}
		else if (curProcess.State == EProcessState.End)
		{
			m_curProcessIndex++;
			RefreshState();
		}
	}
}
