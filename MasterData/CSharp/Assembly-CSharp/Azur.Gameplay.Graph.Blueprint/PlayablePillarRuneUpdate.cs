using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("03fcfc")]
[Name("符文石柱 状态更新", 0)]
[Category("世界/玩法")]
[Description("符文石柱 状态更新")]
public class PlayablePillarRuneUpdate : WorldEventNode
{
	[Name("玩法状态", 0)]
	public BBParameter<PillarRuneData> dataCenter;

	[Name("当前交互的对象", 0)]
	public BBParameter<int> curInteractEntityId;

	private FlowOutput m_Output;

	private ValueInput<int> m_PuzzleId;

	private ValueInput<int> m_RuneId;

	private int m_GuideId;

	protected override void RegisterPorts()
	{
		AddFlowInput("解谜玩法 状态更新", UpdatePrePuzzleState);
		m_PuzzleId = AddValueInput<int>("解谜玩法子对象ID");
		AddFlowInput("符文指引 状态更新", UpdateInteract);
		AddValueOutput("符文指引子对象ID", () => m_GuideId);
		m_RuneId = AddValueInput<int>("符文子对象ID");
		AddFlowInput("符文重置", Reset);
		m_Output = AddFlowOutput("out");
	}

	private void UpdatePrePuzzleState(Flow flow)
	{
		if (!dataCenter.value.prePuzzleRelateConfig.TryGetValue(m_PuzzleId.value, out var value))
		{
			MJLog.LogError("石柱符文解谜 没有找到前置解密玩法的关联配置");
			return;
		}
		if (dataCenter.value.runeLockStates.TryGetValue(value, out var _))
		{
			dataCenter.value.runeLockStates.set_Item(value, true);
		}
		m_Output.Call(flow);
	}

	private void UpdateInteract(Flow flow)
	{
		foreach (KeyValuePair<int, int> item in dataCenter.value.prePuzzleRelateConfig)
		{
			if (item.Value == m_RuneId.value)
			{
				m_GuideId = item.Key;
				break;
			}
		}
		m_Output.Call(flow);
	}

	private void Reset(Flow flow)
	{
		dataCenter.value.Reset();
		m_Output.Call(flow);
	}
}
