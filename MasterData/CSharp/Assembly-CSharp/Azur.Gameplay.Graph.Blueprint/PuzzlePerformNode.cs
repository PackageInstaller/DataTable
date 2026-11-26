using System.Collections.Generic;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("解谜表现", 0)]
[Category("世界/通用/表现")]
[Description("解谜表现，播放Timeline")]
public class PuzzlePerformNode : WorldFlowNode
{
	private FlowInput m_StartInput;

	private FlowInput m_JumpStartInput;

	private FlowInput m_EndInput;

	private FlowInput m_ReversePlayInput;

	private FlowInput m_StopInput;

	private ValueInput<string> m_TimelineName;

	private ValueInput<float> m_StartNormalizedTime;

	private EntityInput<EntityHandle> m_EntityInput;

	private List<FlowOutput> m_EventOutputs = new List<FlowOutput>();

	private FlowOutput m_FinishOutput;

	private FlowOutput m_FlowOutput;

	private FlowOutput m_AnyEventTriggerOutput;

	public List<string> m_EventNameList = new List<string>();

	private Flow m_Flow;

	[Name("是否从IPlayableObject获取组件", 0)]
	[GatherPortsCallback]
	[Description("开启时, PerformComp从IPlayableObject获取; 未开启则直接new一个; 主要用于在主蓝图中播放不同子物件的Timeline")]
	public bool usePlayableObjectComp;

	private ValueInput<PlayableObjectBase> m_PlayableObjectBaseInput;

	private PlayableObjectPerformComponent m_PerformComp;

	protected override void RegisterPorts()
	{
		m_StartInput = AddFlowInput("从头播放", OnStartInput);
		m_EndInput = AddFlowInput("跳转最后", OnEndInput);
		m_JumpStartInput = AddFlowInput("跳转最初", OnJumpStartInput);
		m_ReversePlayInput = AddFlowInput("反向播放", OnReversePlayInput);
		m_StopInput = AddFlowInput("停止节点播放的Timeline", OnStopInput);
		m_FlowOutput = AddFlowOutput("Out");
		m_FinishOutput = AddFlowOutput("播放结束");
		m_AnyEventTriggerOutput = AddFlowOutput("任意事件触发");
		m_EntityInput = AddEntityInput<EntityHandle>("目标Entity");
		if (usePlayableObjectComp)
		{
			m_PlayableObjectBaseInput = AddValueInput<PlayableObjectBase>("目标PlayableObjectBase");
		}
		m_TimelineName = AddValueInput<string>("Timeline名称").SetDefaultAndSerializedValue("[Playable0]");
		m_StartNormalizedTime = AddValueInput<float>("播放起始时间比例");
		for (int i = 0; i < m_EventNameList.Count; i++)
		{
			m_EventOutputs.Add(AddFlowOutput($"Event {m_EventNameList.get_Item(i)}"));
		}
	}

	protected override void OnStop()
	{
		m_Flow = default;
		DisposePerformComp();
	}

	private void OnStartInput(Flow f)
	{
		m_Flow = f;
		float startNormalizedTime = m_StartNormalizedTime?.value ?? 0f;
		if (TryGetPerformComp(out var performComp))
		{
			performComp.OnStartInput(startNormalizedTime);
		}
		m_FlowOutput.Call(f);
	}

	private void OnEndInput(Flow f)
	{
		m_Flow = f;
		if (TryGetPerformComp(out var performComp))
		{
			performComp.OnEndInput();
		}
		m_FlowOutput.Call(f);
	}

	private void OnJumpStartInput(Flow f)
	{
		m_Flow = f;
		if (TryGetPerformComp(out var performComp))
		{
			performComp.OnJumpStartInput();
		}
		m_FlowOutput.Call(f);
	}

	private void OnReversePlayInput(Flow f)
	{
		m_Flow = f;
		float startNormalizedTime = m_StartNormalizedTime?.value ?? 0f;
		if (TryGetPerformComp(out var performComp))
		{
			performComp.OnReversePlayInput(startNormalizedTime);
		}
		m_FlowOutput.Call(f);
	}

	private void OnStopInput(Flow f)
	{
		if (TryGetPerformComp(out var performComp))
		{
			performComp.OnStopInput();
		}
	}

	private void OnTimelineEventCall(string eventName)
	{
		m_AnyEventTriggerOutput.Call(m_Flow);
		int num = m_EventNameList.IndexOf(eventName);
		if (num >= 0)
		{
			m_EventOutputs.get_Item(num).Call(m_Flow);
		}
	}

	private void OnTimelineFinish()
	{
		m_FinishOutput.Call(m_Flow);
	}

	private bool TryGetPerformComp(out PlayableObjectPerformComponent performComp)
	{
		EntityHandle entityHandle = null;
		if (usePlayableObjectComp)
		{
			performComp = m_PlayableObjectBaseInput.value?.GetComponent<PlayableObjectPerformComponent>();
		}
		else
		{
			if (m_PerformComp == null)
			{
				m_PerformComp = new PlayableObjectPerformComponent();
			}
			performComp = m_PerformComp;
			entityHandle = m_EntityInput.value;
		}
		performComp.SetData(m_TimelineName.value, entityHandle, OnTimelineFinish, OnTimelineEventCall);
		return performComp != null;
	}

	private void DisposePerformComp()
	{
		m_PerformComp?.Dispose();
	}
}
