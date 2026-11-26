using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("删除通过spawnerId动态创建的Entity", 0)]
[Category("世界/通用/entity")]
[Description("删除通过 spawnerId 动态创建的 Entity")]
public class DeleteEntityCreateBySpawnerId : WorldFlowNode
{
	private ValueInput<PuzzleSpawnerObject> m_ValueSpawnerObject;

	private FlowOutput m_Success;

	private FlowOutput m_Failure;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_ValueSpawnerObject = AddValueInput<PuzzleSpawnerObject>("动态Spawner对象");
		m_Success = AddFlowOutput("Success");
		m_Failure = AddFlowOutput("Failure");
	}

	private void OnFlowInput(Flow flow)
	{
		if (m_ValueSpawnerObject.value != null && m_ValueSpawnerObject.value.IsValid())
		{
			ClassManager.Free(m_ValueSpawnerObject.value);
			m_Success.Call(flow);
		}
		else if (graphTarget is PuzzleSpawnerObject puzzleSpawnerObject)
		{
			if (puzzleSpawnerObject.entityId != 0 || puzzleSpawnerObject.instanceId != 0)
			{
				ClassManager.Free(puzzleSpawnerObject);
			}
			m_Success.Call(flow);
		}
		else
		{
			m_Failure.Call(flow);
		}
	}
}
