using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("解谜初始化", 0)]
[Category("世界/解谜")]
[Description("解谜初始化")]
public class PuzzleInitStateNode : WorldFlowNode
{
	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	private ValueInput<EPetPuzzleType> m_PuzzleType;

	protected override void RegisterPorts()
	{
		m_PuzzleType = AddValueInput<EPetPuzzleType>("解谜类型");
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		WorldItemEntity worldItemEntity = entity.GetEntity<WorldItemEntity>();
		if (worldItemEntity != null)
		{
			if (worldItemEntity.GetSystem<WorldPuzzleSystem>() == null)
			{
				worldItemEntity.AddSystem(ClassManager.Get<WorldPuzzleSystem>());
			}
			if (worldItemEntity.GetSystem<WorldTimelineSystem>() == null)
			{
				worldItemEntity.AddSystem(ClassManager.Get<WorldTimelineSystem>());
			}
			if (m_PuzzleType.value == EPetPuzzleType.Communication)
			{
				entity.GetEntity<AliveEntity>().data.gameplayTagContainer.AddTag("Puzzle.Communication");
			}
			m_FlowOutput.Call(flow);
		}
	}
}
