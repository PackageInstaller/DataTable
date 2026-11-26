using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("检查大世界单位类型", 0)]
[Category("世界/世界物体")]
[Description("检查大世界单位类型")]
public class CheckWorldObjectType : WorldFlowNode
{
	public EWorldObjectType worldType;

	private EntityInput<EntityHandle> m_inputEntity;

	private FlowOutput m_SuccessOutput;

	private FlowOutput m_FailOutput;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_inputEntity = AddEntityInput<EntityHandle>("InputEntity", "input");
		m_SuccessOutput = AddFlowOutput("Success");
		m_FailOutput = AddFlowOutput("Fail");
	}

	private void OnInput(Flow f)
	{
		EntityHandle value = m_inputEntity.value;
		if (value == null)
		{
			m_FailOutput.Call(f);
			return;
		}
		int num = 0;
		if (value.entity is WorldEntity worldEntity)
		{
			num = worldEntity.worldData.worldMapId;
			WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(num);
			if (worldMapUnit == null)
			{
				m_FailOutput.Call(f);
			}
			else if (worldMapUnit.ObjectType == worldType)
			{
				m_SuccessOutput.Call(f);
			}
			else
			{
				m_FailOutput.Call(f);
			}
		}
		else
		{
			m_FailOutput.Call(f);
		}
	}
}
