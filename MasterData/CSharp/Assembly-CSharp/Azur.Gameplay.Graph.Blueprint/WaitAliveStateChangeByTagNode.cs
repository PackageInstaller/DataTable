using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Playable;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("根据Tag等待玩法子对象创建删除状态改变", 0)]
[Color("ff78e5")]
[Category("世界/玩法流程")]
[Description("根据Tag等待玩法子对象创建删除状态改变")]
public class WaitAliveStateChangeByTagNode : BasePlayableFlowNode
{
	private enum EWaitMode
	{
		WaitEntityCreated,
		WaitEnemyGroupAllDead
	}

	[SerializeField]
	protected string m_Tag;

	private FlowInput m_WaitDeadInput;

	private FlowInput m_WaitCreateInput;

	private FlowOutput m_FlowOutput;

	private FlowOutput m_FlowComplete;

	private Flow m_Flow;

	private bool m_HaveListen;

	private EWaitMode m_WaitMode;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		m_WaitCreateInput = AddFlowInput("等待创建", OnFlowCreated);
		m_WaitDeadInput = AddFlowInput("等待死亡", OnFlowAllDead);
		m_FlowOutput = AddFlowOutput("Out");
		m_FlowComplete = AddFlowOutput("Complete");
	}

	protected override void OnStop()
	{
		RemoveListener();
		base.OnStop();
	}

	private void OnFlowCreated(Flow flow)
	{
		m_WaitMode = EWaitMode.WaitEntityCreated;
		m_FlowOutput.Call(flow);
		if (CheckAllObjectEntityCreated())
		{
			m_FlowComplete.Call(flow);
			return;
		}
		m_Flow = flow;
		AddListener();
	}

	private void OnFlowAllDead(Flow flow)
	{
		m_WaitMode = EWaitMode.WaitEnemyGroupAllDead;
		m_FlowOutput.Call(flow);
		if (CheckObjectAllDead())
		{
			m_FlowComplete.Call(flow);
			return;
		}
		m_Flow = flow;
		AddListener();
	}

	private bool CheckObjectAllDead()
	{
		foreach (PlayableObject item in Playable.FindAllPlayableObject())
		{
			if (item.tag == m_Tag)
			{
				AliveStateComponent component = item.GetComponent<AliveStateComponent>();
				if (component != null && !component.IsRemoved())
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool CheckAllObjectEntityCreated()
	{
		foreach (PlayableObject item in Playable.FindAllPlayableObject())
		{
			if (item.tag == m_Tag)
			{
				AliveStateComponent component = item.GetComponent<AliveStateComponent>();
				if (component != null && component.IsEntityCreated())
				{
					return true;
				}
			}
		}
		return false;
	}

	private void AddListener()
	{
		if (m_HaveListen)
		{
			return;
		}
		m_HaveListen = true;
		foreach (PlayableObject item in Playable.FindAllPlayableObject())
		{
			if (item.tag == m_Tag)
			{
				AliveStateComponent component = item.GetComponent<AliveStateComponent>();
				if (component != null)
				{
					component.EventStateChanged -= OnStateChange;
					component.EventStateChanged += OnStateChange;
				}
			}
		}
	}

	private void RemoveListener()
	{
		if (!m_HaveListen)
		{
			return;
		}
		m_HaveListen = false;
		foreach (PlayableObject item in Playable.FindAllPlayableObject())
		{
			if (item.tag == m_Tag)
			{
				AliveStateComponent component = item.GetComponent<AliveStateComponent>();
				if (component != null)
				{
					component.EventStateChanged -= OnStateChange;
				}
			}
		}
	}

	private void OnStateChange()
	{
		switch (m_WaitMode)
		{
		case EWaitMode.WaitEnemyGroupAllDead:
			if (CheckObjectAllDead())
			{
				RemoveListener();
				m_FlowComplete.Call(m_Flow);
			}
			break;
		case EWaitMode.WaitEntityCreated:
			if (CheckAllObjectEntityCreated())
			{
				RemoveListener();
				m_FlowComplete.Call(m_Flow);
			}
			break;
		}
	}
}
