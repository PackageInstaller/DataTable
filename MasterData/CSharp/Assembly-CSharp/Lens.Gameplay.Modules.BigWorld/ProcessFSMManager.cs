using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;

namespace Lens.Gameplay.Modules.BigWorld;

public class ProcessFSMManager : Singleton<ProcessFSMManager>
{
	private ProcessFSMData m_processFSMData = new ProcessFSMData();

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		m_processFSMData.Init();
	}

	public override void EnterGame()
	{
		base.EnterGame();
		EventManager.AddEvent(EEventType.ProcessFSMStateEnd, OnProcessFSMStateEnd);
		EventManager.AddEvent(EEventType.ForcePauseProcessFSM, OnForcePauseProcessFSM);
		EventManager.AddEvent(EEventType.ForceStopProcessFSM, OnForceStopProcessFSMEvent);
	}

	public override void ExitGame()
	{
		base.ExitGame();
		EventManager.RemoveEvent(EEventType.ProcessFSMStateEnd, OnProcessFSMStateEnd);
		EventManager.RemoveEvent(EEventType.ForcePauseProcessFSM, OnForcePauseProcessFSM);
		EventManager.RemoveEvent(EEventType.ForceStopProcessFSM, OnForceStopProcessFSMEvent);
	}

	public override void Update()
	{
		base.Update();
		UpdateFSM();
	}

	public static void StartBattleFSM(int configId)
	{
		Singleton<ProcessFSMManager>.p_instance.LoadBattleFSM(configId);
	}

	private void LoadBattleFSM(int configId)
	{
		if (m_processFSMData == null)
		{
			EventManager.Dispatch(EEventType.ProcessFSMEnd, null);
		}
		else if (!m_processFSMData.FSMPlayOver())
		{
			m_processFSMData.Clear();
			m_processFSMData.ConfigId = configId;
			ProcessFSMEventArgs e = ClassManager.Get<ProcessFSMEventArgs>();
			e.configId = configId;
			EventManager.Dispatch(EEventType.ProcessFSMStart, e);
			ClassManager.Free(e);
			StartPlayFSM();
		}
	}

	private void StartPlayFSM()
	{
		FSMOwner owner = m_processFSMData.Owner;
		if (!(owner == null))
		{
			owner.ManualStart();
			owner.StartGraph();
		}
	}

	private void OnProcessFSMStateEnd(EEventType eventType, BaseEventArgs args)
	{
		FSMOwner owner = m_processFSMData.Owner;
		if (!(owner == null))
		{
			owner.StopBehaviour();
			owner.StopGraph();
			FSM nextFSM = m_processFSMData.GetNextFSM();
			if (nextFSM == null)
			{
				ProcessFSMEventArgs e = ClassManager.Get<ProcessFSMEventArgs>();
				e.configId = m_processFSMData.ConfigId;
				EventManager.Dispatch(EEventType.ProcessFSMEnd, e);
				return;
			}
			owner.updateMode = Graph.UpdateMode.Manual;
			owner.graph = nextFSM;
			owner.firstActivation = GraphOwner.FirstActivation.Async;
			owner.disableAction = GraphOwner.DisableAction.PauseBehaviour;
			owner.StartGraph();
			ProcessFSMEventArgs e2 = ClassManager.Get<ProcessFSMEventArgs>();
			e2.configId = m_processFSMData.ConfigId;
			EventManager.Dispatch(EEventType.ProcessFSMChange, e2);
			ClassManager.Free(e2);
		}
	}

	private void OnForceStopProcessFSMEvent(EEventType eventType, BaseEventArgs args)
	{
		FSMOwner owner = m_processFSMData.Owner;
		if (!(owner == null))
		{
			owner.StopBehaviour();
			owner.StopGraph();
			m_processFSMData.Clear();
		}
	}

	private void OnForcePauseProcessFSM(EEventType eventType, BaseEventArgs args)
	{
		FSMOwner owner = m_processFSMData.Owner;
		if (!(owner == null))
		{
			owner.PauseBehaviour();
		}
	}

	private void UpdateFSM()
	{
		if (m_processFSMData == null)
		{
			return;
		}
		FSMOwner owner = m_processFSMData.Owner;
		if (!(owner == null))
		{
			float deltaTime = 1f;
			if (owner.isRunning)
			{
				owner.UpdateBehaviour(deltaTime);
			}
		}
	}
}
