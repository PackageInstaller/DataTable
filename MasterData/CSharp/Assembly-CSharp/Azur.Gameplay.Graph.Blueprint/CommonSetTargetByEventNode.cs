using Azur.Gameplay.Core;
using Azur.Gameplay.WorldGraph;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("(通用)设置挑战目标", 0)]
[Category("世界/通用/挑战目标")]
[Description("(通用)通过事件设置挑战目标，包括目标索引、类型、条件等")]
public class CommonSetTargetByEventNode : WorldFlowNode
{
	[Name("目标索引", 0)]
	public BBParameter<int> index;

	[Name("语言包Key", 0)]
	public BBParameter<string> languageKey;

	[Name("条件内容", 0)]
	public BBParameter<string> conditionStr;

	[Name("目标类型", 0)]
	public BBParameter<EChallengeType> targetType;

	private FlowOutput m_SuccessOutput;

	private FlowOutput m_FailOutput;

	private Flow m_Flow;

	private bool m_HasPendingFlow;

	protected override void RegisterPorts()
	{
		m_SuccessOutput = AddFlowOutput("Success");
		m_FailOutput = AddFlowOutput("Fail");
		AddFlowInput("In", OnInput);
	}

	protected override void OnStart()
	{
		graph.RegisterGraphSendEvent(EGraphSendEventType.SetChallengeTargetResult, OnSetTargetResult);
	}

	protected override void OnStop()
	{
		graph.UnRegisterGraphSendEvent(EGraphSendEventType.SetChallengeTargetResult, OnSetTargetResult);
		m_HasPendingFlow = false;
	}

	private void OnInput(Flow flow)
	{
		status = Status.Running;
		if (m_HasPendingFlow)
		{
			status = Status.Failure;
			m_FailOutput.Call(flow);
			return;
		}
		if (languageKey == null || string.IsNullOrEmpty(languageKey.value))
		{
			status = Status.Failure;
			m_FailOutput.Call(flow);
			return;
		}
		if (conditionStr == null || string.IsNullOrEmpty(conditionStr.value))
		{
			status = Status.Failure;
			m_FailOutput.Call(flow);
			return;
		}
		VarList varList = VarList.Get() < index.GetValue() < (int)targetType.GetValue() < conditionStr.GetValue() < languageKey.GetValue() < ID;
		graph.GraphDispatch(EGraphSendEventType.SetChallengeTarget, varList);
		m_Flow = flow;
		m_HasPendingFlow = true;
	}

	private void OnSetTargetResult(EGraphSendEventType ev, VarList args)
	{
		if (ev == EGraphSendEventType.SetChallengeTargetResult && m_HasPendingFlow && args != null && args.count >= 3 && args.GetInt(0) == ID)
		{
			bool flag = args.GetInt(2) == 1;
			m_HasPendingFlow = false;
			if (flag)
			{
				status = Status.Success;
				m_SuccessOutput.Call(m_Flow);
			}
			else
			{
				status = Status.Failure;
				m_FailOutput.Call(m_Flow);
			}
		}
	}
}
