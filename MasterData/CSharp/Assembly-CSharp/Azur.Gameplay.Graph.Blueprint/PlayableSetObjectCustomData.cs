using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 设置玩法子模块自定义数据", 0)]
[Category("世界/玩法")]
[Description("设置玩法子模块自定义数据，-1表示当前玩法")]
public class PlayableSetObjectCustomData : WorldFlowNode
{
	private ValueInput<int> m_ValueId;

	private ValueInput<int> m_ValueDataInt;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_ValueId = AddValueInput<int>("子模块Index");
		m_ValueDataInt = AddValueInput<int>("DataInt");
		m_Out = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var playableObject);
		if (playableUnit != null)
		{
			if (m_ValueId.value != -1)
			{
				playableObject = playableUnit.FindPlayableObject(m_ValueId.value);
			}
			if (playableObject != null)
			{
				playableObject.CustomDataInt = m_ValueDataInt.value;
			}
			m_Out.Call(flow);
		}
	}
}
