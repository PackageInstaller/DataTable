using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("【通用玩法】 开始", 0)]
[Category("世界/玩法")]
[Description("执行这个节点，会触发通用玩法开始")]
[HasRefreshButton]
public class PlayableUnitStartTrigger : WorldFlowNode
{
	private FlowOutput m_Success;

	private FlowOutput m_Failure;

	private FlowOutput m_BeforeStartRequest;

	private ValueInput<bool> m_SkipInterruptConfirm;

	private bool m_FailByCancelStart;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Success = AddFlowOutput("Success");
		m_Failure = AddFlowOutput("Failure");
		m_BeforeStartRequest = AddFlowOutput("开始请求前");
		m_SkipInterruptConfirm = AddValueInput<bool>("跳过打断确认");
		AddValueOutput("玩家取消开始", () => m_FailByCancelStart);
	}

	protected override void OnStart()
	{
	}

	protected override void OnStop()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && playableUnit.node != null)
		{
			playableUnit.node.OnPlayableStartEvent -= OnRealStart;
		}
		m_FailByCancelStart = false;
	}

	private void OnFlowInput(Flow flow)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && playableUnit.node != null)
		{
			playableUnit.node.OnPlayableStartEvent -= OnRealStart;
			playableUnit.node.OnPlayableStartEvent += OnRealStart;
			Action onBeforeStartRequest = (m_BeforeStartRequest.isConnected ? new Action(OnBeforeStartRequest) : null);
			ValueInput<bool> skipInterruptConfirm = m_SkipInterruptConfirm;
			if (skipInterruptConfirm != null && skipInterruptConfirm.value)
			{
				if (!AzurWorld.PlayableUnitMgr.TryStartPlayable(playableUnit, onBeforeStartRequest))
				{
					playableUnit.node.OnPlayableStartEvent -= OnRealStart;
					m_Failure.Call(flow);
				}
			}
			else
			{
				m_FailByCancelStart = false;
				AzurWorld.PlayableUnitMgr.TryStartPlayableWithInterruptConfirm(playableUnit, OnStartRefuseByPlayerOrFail, onBeforeStartRequest);
			}
		}
		else
		{
			m_Failure.Call(flow);
		}
	}

	private void OnBeforeStartRequest()
	{
		m_BeforeStartRequest.Call(Flow.New);
	}

	private void OnRealStart(PlayableUnit unit)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && playableUnit.node != null)
		{
			playableUnit.node.OnPlayableStartEvent -= OnRealStart;
		}
		m_Success.Call(Flow.New);
	}

	private void OnStartRefuseByPlayerOrFail(PlayableUnit unit, bool isRefuse)
	{
		if (graph == null || graphTarget == null)
		{
			return;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null || playableUnit == unit)
		{
			if (playableUnit?.node != null)
			{
				playableUnit.node.OnPlayableStartEvent -= OnRealStart;
			}
			m_Failure.Call(Flow.New);
		}
	}
}
