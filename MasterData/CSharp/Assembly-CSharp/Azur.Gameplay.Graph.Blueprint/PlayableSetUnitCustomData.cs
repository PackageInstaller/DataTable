using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 设置玩法主模块自定义数据", 0)]
[Category("世界/玩法")]
[Description("设置玩法主模块自定义数据")]
public class PlayableSetUnitCustomData : WorldFlowNode
{
	private ValueInput<int> m_ValueId;

	private ValueInput<int> m_ValueDataInt;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_ValueId = AddValueInput<int>("玩法ID").SetDefaultAndSerializedValue(-1);
		m_ValueDataInt = AddValueInput<int>("DataInt");
		m_Out = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		PlayableUnit playableUnit = null;
		playableUnit = ((m_ValueId.value != -1) ? AzurWorld.PlayableUnitMgr.GetUnit(m_ValueId.value) : PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _));
		if (playableUnit != null)
		{
			playableUnit.CustomDataInt = m_ValueDataInt.value;
		}
		m_Out.Call(flow);
	}
}
