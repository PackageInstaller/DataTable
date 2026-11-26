using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 取消玩家范围检查", 0)]
[Category("世界/玩法")]
[Description("取消监听玩家范围检查")]
public class PlayableRangeUncheck : WorldFlowNode
{
	private FlowInput m_Input;

	private ValueInput<int> m_RangeCheckId;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_RangeCheckId = AddValueInput<int>("检查Id");
	}

	private void OnFlowInput(Flow flow)
	{
		if (m_RangeCheckId != null && m_RangeCheckId.value >= 0)
		{
			(PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _)?.GetComponent<PlayableRangeCheckComponent>())?.RemoveRangeCheck(m_RangeCheckId.value);
		}
	}
}
