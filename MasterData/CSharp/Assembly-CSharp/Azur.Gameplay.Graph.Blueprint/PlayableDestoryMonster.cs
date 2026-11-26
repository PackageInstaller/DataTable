using System;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("通用玩法 销毁怪物组", 0)]
[Category("世界/玩法")]
[Description("根据Tag销毁怪物组实例")]
public class PlayableDestoryMonster : BasePlayableFlowNode
{
	private ValueInput<string> m_Tag;

	private FlowOutput m_Out;

	private FlowOutput m_Failure;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("销毁", OnDestroyInput);
		m_Tag = AddValueInput<string>("Tag");
		m_Out = AddFlowOutput("Out");
		m_Failure = AddFlowOutput("失败");
	}

	private void OnDestroyInput(Flow flow)
	{
		string value = m_Tag?.value;
		if (string.IsNullOrEmpty(value))
		{
			m_Failure?.Call(flow);
			return;
		}
		PlayableUnit playable = Playable;
		if (playable == null)
		{
			m_Failure?.Call(flow);
			return;
		}
		if (!playable.TryGetFirstPlayableObject(value, out var target) || target == null)
		{
			m_Failure?.Call(flow);
			return;
		}
		target.DestroyInstance();
		m_Out?.Call(flow);
	}
}
