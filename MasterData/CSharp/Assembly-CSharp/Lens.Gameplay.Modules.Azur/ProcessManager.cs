using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class ProcessManager : BasePlay
{
	private List<BaseProcess> m_ProcessList = new List<BaseProcess>();

	private Dictionary<int, BaseProcess> m_ID2Process = new Dictionary<int, BaseProcess>();

	private int m_RandomProcessID;

	private bool m_IsProcessUpdating;

	private List<int> m_WaitRemoveProcessList = new List<int>();

	protected override void OnCreate()
	{
	}

	protected override void OnUpdate(float deltaTime)
	{
		LockProcessList();
		for (int num = m_ProcessList.Count - 1; num >= 0; num--)
		{
			BaseProcess baseProcess = m_ProcessList.get_Item(num);
			if (baseProcess.State == EProcessState.Running)
			{
				baseProcess.Update(deltaTime);
			}
			if (baseProcess.State == EProcessState.End)
			{
				m_ProcessList.RemoveAt(num);
				m_ID2Process.Remove(baseProcess.ID);
				ClassManager.Free(baseProcess);
			}
		}
		UnlockProcessList();
	}

	protected override void OnDispose()
	{
		foreach (BaseProcess process in m_ProcessList)
		{
			ClassManager.Free(process);
		}
		m_ProcessList.Clear();
		m_ID2Process.Clear();
		m_RandomProcessID = 0;
	}

	public int StartProcess(BaseProcess process)
	{
		if (process.ID > 0 || m_ID2Process.ContainsKey(process.ID))
		{
			MJLog.LogError("ProcessManager:StartProcess [{0}] already exist!", process.ID);
			return process.ID;
		}
		process.InitID(++m_RandomProcessID);
		process.Start();
		m_ProcessList.Add(process);
		m_ID2Process.Add(process.ID, process);
		return process.ID;
	}

	public void StopProcess(int processID)
	{
		BaseProcess value;
		if (m_IsProcessUpdating)
		{
			m_WaitRemoveProcessList.Add(processID);
		}
		else if (m_ID2Process.TryGetValue(processID, out value))
		{
			m_ProcessList.Remove(value);
			m_ID2Process.Remove(processID);
			ClassManager.Free(value);
		}
	}

	private void LockProcessList()
	{
		m_IsProcessUpdating = true;
	}

	private void UnlockProcessList()
	{
		m_IsProcessUpdating = false;
		if (m_WaitRemoveProcessList.Count != 0)
		{
			for (int i = 0; i < m_WaitRemoveProcessList.Count; i++)
			{
				StopProcess(m_WaitRemoveProcessList.get_Item(i));
			}
			m_WaitRemoveProcessList.Clear();
		}
	}
}
