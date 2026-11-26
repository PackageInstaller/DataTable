using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Name("触发引导", 0)]
[Category("Events")]
[Description("通过配置的引导id触发引导，其实就是向lua发个引导事件，把引导id传给lua")]
public class TriggerGuideEvent : FlowNode
{
	private ValueInput<int> m_guideId;

	private FlowInput m_flowInput;

	private FlowOutput m_flowOutput;

	private FlowOutput m_flowGuideOverOutput;

	private FlowOutput m_flowGuideClosedOutput;

	private Flow m_flow;

	private ValueInput<List<int>> m_guidTypeList;

	private ValueInput<List<string>> m_guidParamList;

	public override string name => $"触发引导，id是：[{m_guideId.value}]";

	protected override void RegisterPorts()
	{
		AddFlowInput(" ", OnFlowInput);
		AddFlowInput("Call NpcId Guide", OnFlowNpcInput);
		m_flowOutput = AddFlowOutput(" ");
		m_flowGuideOverOutput = AddFlowOutput("GuideOver");
		m_guideId = AddValueInput<int>("引导ID");
		m_guidTypeList = AddValueInput<List<int>>("Guid Types");
		m_guidParamList = AddValueInput<List<string>>("Guid Param");
		m_flowGuideClosedOutput = AddFlowOutput("引导已关闭");
	}

	private void OnFlowInput(Flow flow)
	{
		if (!TryFlowWhenGuideClosed(flow))
		{
			TriggerGuideEventArgs e = ClassManager.Get<TriggerGuideEventArgs>();
			e.guideId = m_guideId.value;
			e.callBack = FlowOver;
			m_flow = flow;
			ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, e);
			ClassManager.Free(e);
			m_flowOutput.Call(flow);
		}
	}

	private void OnFlowNpcInput(Flow flow)
	{
		if (TryFlowWhenGuideClosed(flow))
		{
			return;
		}
		m_flow = flow;
		TriggerGuideParamEventArgs e = ClassManager.Get<TriggerGuideParamEventArgs>();
		e.callBack = FlowOver;
		for (int i = 0; i < m_guidTypeList.value.Count; i++)
		{
			GuideParam item = new GuideParam
			{
				type = m_guidTypeList.value.get_Item(i)
			};
			if (i < m_guidParamList.value.Count)
			{
				item.param = m_guidParamList.value.get_Item(i);
			}
			if (e.guideParams == null)
			{
				e.guideParams = new List<GuideParam>();
			}
			e.guideParams.Add(item);
		}
		m_flow = flow;
		ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, e);
		ClassManager.Free(e);
	}

	private bool TryFlowWhenGuideClosed(Flow flow)
	{
		if (!m_flowGuideClosedOutput.isConnected)
		{
			return false;
		}
		LuaTable guideManager = LuaShitManager.GuideManager;
		if (guideManager == null || guideManager.DoFunc<bool>("canStartGuide"))
		{
			return false;
		}
		m_flowGuideClosedOutput.Call(flow);
		return true;
	}

	private void FlowOver()
	{
		m_flowGuideOverOutput.Call(m_flow);
	}
}
