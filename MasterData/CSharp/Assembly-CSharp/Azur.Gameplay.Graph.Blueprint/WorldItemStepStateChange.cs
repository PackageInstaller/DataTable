using Azur.Gameplay.World.Service.Map;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("大世界物件状态变化(废弃)", 0)]
[Category("世界/世界物体")]
[Description("大世界物件变化, 主动设置物件阶段状态")]
public class WorldItemStepStateChange : WorldFlowNode
{
	private EntityInput<EntityHandle> m_entityInput;

	[Name("物件阶段状态值变化值", 0)]
	public int m_StemStateChangeValue;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_entityInput = AddEntityInput<EntityHandle>("目标物件WorldItemEntity");
	}

	private void OnFlowInput(Flow f)
	{
		if (m_StemStateChangeValue == 0)
		{
			return;
		}
		ICommonStateBinder graphContinerObjectId = GraphHelper.GetGraphContinerObjectId(entity, graphTarget);
		if (graphContinerObjectId == null)
		{
			return;
		}
		int num = graphContinerObjectId.StateStep + m_StemStateChangeValue;
		if (num > 0)
		{
			int entityId = 0;
			if (m_entityInput.value != null)
			{
				entityId = m_entityInput.value.entity.data.entityId;
			}
			graphContinerObjectId.SetStep(num);
			PuzzleHelper.SyncPuzzleState(graphContinerObjectId, entityId);
		}
	}
}
