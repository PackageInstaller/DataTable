using Azur.Gameplay.World.Service.Map;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取entity的大世界状态", 0)]
[Category("世界/世界物体")]
[Description("通过entity获取大世界对象的状态")]
public class GetWorldObjectData : WorldFlowNode
{
	private EntityInput<EntityHandle> m_Entity;

	private bool m_Complete;

	private int m_Step;

	private FlowOutput m_SuccessOutput;

	private FlowOutput m_FailOutput;

	protected override void RegisterPorts()
	{
		m_Entity = AddEntityInput<EntityHandle>("entity");
		m_SuccessOutput = AddFlowOutput("Success");
		m_FailOutput = AddFlowOutput("Fail");
		AddValueOutput("Complete", typeof(bool), () => m_Complete);
		AddValueOutput("Step", typeof(int), () => m_Step);
		AddFlowInput("In", OnInput);
	}

	private void OnInput(Flow f)
	{
		if (m_Entity == null || m_Entity.value == null)
		{
			m_FailOutput.Call(f);
			return;
		}
		if (!(m_Entity.value.entity is WorldEntity worldEntity))
		{
			m_FailOutput.Call(f);
			return;
		}
		int worldMapId = worldEntity.worldData.worldMapId;
		ObjectServerData serverData = AzurWorld.service.map.GetServerData(worldMapId);
		if (serverData == null)
		{
			if (GraphHelper.GetGraphContinerComplate(entity, graphTarget))
			{
				m_Complete = true;
				m_Step = 0;
			}
			else
			{
				m_Complete = false;
				m_Step = 0;
			}
		}
		else
		{
			m_Complete = serverData.complete;
			m_Step = (int)serverData.stateData.step;
		}
		m_SuccessOutput.Call(f);
	}
}
