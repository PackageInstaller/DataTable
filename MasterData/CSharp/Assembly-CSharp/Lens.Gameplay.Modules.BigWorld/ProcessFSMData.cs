using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;

namespace Lens.Gameplay.Modules.BigWorld;

public class ProcessFSMData
{
	private List<int> m_behaviorTreeIds;

	private List<int> m_processFSMIds;

	private List<string> m_loadPaths;

	private int m_configId;

	private int m_fsmCount;

	private int m_treeCount;

	private FSMOwner m_owner;

	private Queue<FSM> m_processFSMList = new Queue<FSM>();

	public int ConfigId
	{
		get
		{
			return m_configId;
		}
		set
		{
			m_configId = value;
			CreatData();
		}
	}

	public int FsmCount => m_fsmCount;

	public int TreeCount => m_treeCount;

	public FSMOwner Owner
	{
		get
		{
			return m_owner;
		}
		set
		{
			m_owner = value;
		}
	}

	public string this[int index]
	{
		get
		{
			if (index < 0 || m_loadPaths.Count < index)
			{
				return string.Empty;
			}
			return m_loadPaths.get_Item(index);
		}
	}

	public void Init()
	{
		m_behaviorTreeIds = new List<int>();
		m_processFSMIds = new List<int>();
		m_loadPaths = new List<string>();
	}

	public void Clear()
	{
		m_behaviorTreeIds.Clear();
		m_processFSMIds.Clear();
		m_loadPaths.Clear();
		m_configId = 0;
		m_fsmCount = m_processFSMIds.Count;
		m_treeCount = m_behaviorTreeIds.Count;
	}

	public bool FSMPlayOver()
	{
		return m_processFSMList.Count <= 0;
	}

	public FSM GetNextFSM()
	{
		if (m_processFSMList == null || m_processFSMList.Count <= 0)
		{
			return null;
		}
		FSM fSM = m_processFSMList.Dequeue();
		if (fSM == null)
		{
			return null;
		}
		return fSM;
	}

	public void InQueueFSM(FSM fsmData, int fsmId)
	{
		if (m_processFSMList != null && !(fsmData == null))
		{
			m_processFSMList.Enqueue(fsmData);
			ProcessFSMEventArgs e = ClassManager.Get<ProcessFSMEventArgs>();
			e.configId = m_configId;
			e.fsmId = fsmId;
			EventManager.Dispatch(EEventType.ProcessFSMReady, e);
			ClassManager.Free(e);
		}
	}

	public int GetFSMId(int index)
	{
		if (index < 0 || m_processFSMIds.Count < index)
		{
			return -1;
		}
		return m_processFSMIds.get_Item(index);
	}

	private void CreatData()
	{
	}
}
