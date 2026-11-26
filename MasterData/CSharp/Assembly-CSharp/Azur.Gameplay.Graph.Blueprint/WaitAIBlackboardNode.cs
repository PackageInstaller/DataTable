using Lens.Gameplay.Modules.Azur.Playable;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("等待玩法子对象AI黑板值满足条件", 0)]
[Color("ff78e5")]
[Category("世界/玩法流程")]
[Description("等待玩法子对象AI黑板值满足条件")]
public class WaitAIBlackboardNode : BaseChangeStateNode
{
	[SerializeField]
	protected string m_ParamName;

	[SerializeField]
	protected int m_ParamValue;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	private FlowOutput m_FlowComplete;

	private Flow m_Flow;

	private bool m_HaveWait;

	public override bool autoStartUpdateRunningOnStart { get; } = true;

	public PlayableObjectGraphComponent playableObjectGraphComponent => SubObject?.GetComponent<PlayableObjectGraphComponent>();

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
		m_HaveWait = true;
	}

	protected override void OnStop()
	{
		m_HaveWait = false;
		base.OnStop();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_HaveWait && CheckObjectAllMatchState())
		{
			m_HaveWait = false;
			m_FlowComplete.Call(m_Flow);
		}
	}

	private bool CheckObjectAllMatchState()
	{
		return playableObjectGraphComponent.GetAIIntParam(m_ParamName) == m_ParamValue;
	}
}
