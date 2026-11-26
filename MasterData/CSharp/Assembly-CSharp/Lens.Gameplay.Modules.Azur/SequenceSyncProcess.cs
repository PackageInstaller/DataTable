using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class SequenceSyncProcess : UnitNetSyncProcess
{
	private int m_curProcessIndex;

	private List<UnitNetSyncProcess> m_processList = new List<UnitNetSyncProcess>();

	private Action<NetProcessQuickShot> m_syncHandler;

	public static SequenceSyncProcess GetProcess(ulong uuid, Action<NetProcessQuickShot> syncHandler, Action endCallBack = null, params UnitNetSyncProcess[] processList)
	{
		SequenceSyncProcess sequenceSyncProcess = ClassManager.Get<SequenceSyncProcess>();
		foreach (UnitNetSyncProcess process in processList)
		{
			sequenceSyncProcess.AddProcess(process);
		}
		sequenceSyncProcess.Init(endCallBack);
		sequenceSyncProcess.Init(uuid, syncHandler);
		return sequenceSyncProcess;
	}

	public override void OnReset()
	{
		base.OnReset();
		foreach (UnitNetSyncProcess process in m_processList)
		{
			ClassManager.Free(process);
		}
		m_processList.Clear();
		m_curProcessIndex = 0;
		m_syncHandler = null;
	}

	protected override void OnStartMain()
	{
		OnStart();
		RefreshState();
	}

	protected override void OnStartRemote()
	{
	}

	protected override void OnEndMain()
	{
	}

	protected override void OnEndRemote()
	{
	}

	protected override void OnUpdateMain(float deltaTime)
	{
		OnUpdate(deltaTime);
		BaseProcess curProcess = GetCurProcess();
		if (curProcess != null && curProcess.State == EProcessState.Running)
		{
			curProcess.Update(deltaTime);
		}
		RefreshState();
	}

	public override void SyncQuickShot(NetProcessQuickShot shot)
	{
		SequenceProcessShot sequenceProcessShot = shot as SequenceProcessShot;
		for (int i = 0; i < sequenceProcessShot.curIndex; i++)
		{
			m_processList.get_Item(i).QuickPlay();
		}
	}

	public override void GetQuickShot(ref NetProcessQuickShot shot)
	{
		(shot as SequenceProcessShot).curIndex = m_curProcessIndex;
	}

	public void Init(ulong uuid, Action<NetProcessQuickShot> syncHandler = null)
	{
		SetUUID(uuid);
		m_syncHandler = syncHandler;
	}

	public void AddProcess(UnitNetSyncProcess process)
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

	private void RefreshState()
	{
		if (IsMainControl())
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
			NetProcessQuickShot shot = ClassManager.Get<SequenceProcessShot>();
			GetQuickShot(ref shot);
			m_syncHandler?.Invoke(shot);
			ClassManager.Free(shot);
		}
	}
}
