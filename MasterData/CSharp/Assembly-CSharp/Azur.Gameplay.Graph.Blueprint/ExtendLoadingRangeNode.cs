using System.Collections.Generic;
using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.BRG.FillAll;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("扩大场景加载范围", 0)]
[Category("世界/通用")]
[Description("【这是一个技术节点,如果不确认这个节点的实际功能,请先询问程序】\n扩大当前场景加载的加载范围,包括是否启用多点位加载")]
public class ExtendLoadingRangeNode : WorldFlowNode
{
	[GatherPortsCallback]
	public bool useMultiPositionsMode;

	private ValueInput<int> m_Range;

	private ValueInput<List<Vector3>> m_MultiPositions;

	private bool m_HasSet;

	protected override void RegisterPorts()
	{
		AddFlowInput("Set", OnSetInput);
		AddFlowInput("Reset", OnResetInput);
		m_Range = AddValueInput<int>("加载范围");
		if (useMultiPositionsMode)
		{
			m_MultiPositions = AddValueInput<List<Vector3>>("多加载点位list");
		}
	}

	protected override void OnStart()
	{
		m_HasSet = false;
	}

	protected override void OnStop()
	{
		ResetLoadingRange();
	}

	private void OnSetInput(Flow flow)
	{
		SetLoadingRange();
	}

	private void OnResetInput(Flow flow)
	{
		ResetLoadingRange();
	}

	private void SetLoadingRange()
	{
		if (m_Range != null && m_Range.value > 0)
		{
			Singleton<BrgManager>.Get().ExtendLoadingRange(useMultiPositionsMode, m_Range.value, m_MultiPositions.value);
			m_HasSet = true;
		}
	}

	private void ResetLoadingRange()
	{
		if (m_HasSet)
		{
			Singleton<BrgManager>.Get().ExtendLoadingRange(multiPositionsMode: false, 1);
			m_HasSet = false;
		}
	}
}
