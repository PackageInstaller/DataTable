using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("可破坏物体模型切换", 0)]
[Category("世界/世界物体")]
[Description("可破坏物到达一定阶段时，模型要进行一次切换，Prefab的Step节点要进行显影切换, 如果黑板的Step是0 那就不做阶段处理")]
public class EntityBreakChangeModel : WorldFlowNode
{
	private FlowInput _in;

	private FlowOutput _out;

	private ValueInput<int> m_breakStep;

	private int nowStep;

	[Name("总破坏阶段", 0)]
	public BBParameter<int> m_allStep;

	protected override void RegisterPorts()
	{
		_in = AddFlowInput("In", OnInput);
		_out = AddFlowOutput("Out");
		m_breakStep = AddValueInput<int>("当前阶段");
	}

	protected override void OnNodeReset()
	{
		nowStep = 0;
	}

	protected override void OnStop()
	{
		nowStep = 0;
	}

	private void OnInput(Flow f)
	{
		if (m_allStep.value <= 0)
		{
			_out.Call(f);
			return;
		}
		int value = m_breakStep.value;
		if (value >= m_allStep.value)
		{
			_out.Call(f);
			return;
		}
		if (nowStep != value)
		{
			nowStep = value;
			for (int i = 0; i < m_allStep.value; i++)
			{
				Transform transform = entity.GetEntity<AliveEntity>().model.Get($"step{i}");
				if (transform != null && transform?.gameObject.activeSelf != (i == value))
				{
					transform?.gameObject?.SetActive(i == value);
				}
			}
		}
		_out.Call(f);
	}
}
