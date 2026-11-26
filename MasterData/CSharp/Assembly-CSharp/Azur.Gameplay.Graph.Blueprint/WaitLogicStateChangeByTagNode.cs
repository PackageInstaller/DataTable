using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.CommonUnitState;
using Lens.Gameplay.Modules.Azur.Playable;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("根据Tag等待玩法子对象逻辑状态改变", 0)]
[Color("ff78e5")]
[Category("世界/玩法流程")]
[Description("根据Tag等待玩法子对象逻辑状态改变")]
public class WaitLogicStateChangeByTagNode : BasePlayableFlowNode
{
	[SerializeField]
	protected string m_Tag;

	[SerializeField]
	protected ECommonUnitStateType m_StateType;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	private FlowOutput m_FlowComplete;

	private Flow m_Flow;

	private bool m_HaveListen;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
		m_FlowComplete = AddFlowOutput("Complete");
	}

	private void OnFlowInput(Flow flow)
	{
		flow.Call(m_FlowOutput);
		if (CheckObjectAllMatchState())
		{
			m_FlowComplete.Call(flow);
			return;
		}
		m_Flow = flow;
		AddListener();
	}

	protected override void OnStop()
	{
		RemoveListener();
		base.OnStop();
	}

	private bool CheckObjectAllMatchState()
	{
		foreach (PlayableObject item in Playable.FindAllPlayableObject())
		{
			if (item.tag == m_Tag)
			{
				LogicStateComponent component = item.GetComponent<LogicStateComponent>();
				if (component != null && component.GetCurrentStateType() != m_StateType)
				{
					return false;
				}
			}
		}
		return true;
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
				item.GetComponent<LogicStateComponent>()?.RegisterStateChange(OnStateChange);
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
				item.GetComponent<LogicStateComponent>()?.UnregisterStateChange(OnStateChange);
			}
		}
	}

	private void OnStateChange(ECommonUnitStateType stateType)
	{
		if (CheckObjectAllMatchState())
		{
			RemoveListener();
			m_FlowComplete.Call(m_Flow);
		}
	}
}
