using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("根据WorldMapId获取Entity", 0)]
[Category("世界/通用/entity")]
[Description("根据worldMapId获取地图对象对应的EntityHandle")]
[ContextDefinedOutputs(new Type[] { typeof(EntityHandle) })]
public class GetEntityByWorldMapId : WorldFlowNode
{
	public ValueInput<int> m_WorldMapId;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	private EntityHandle m_Entity;

	protected override void RegisterPorts()
	{
		m_WorldMapId = AddValueInput<int>("WorldMapId");
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
		AddValueOutput("Entity", () => m_Entity);
	}

	private void OnFlowInput(Flow f)
	{
		m_Entity = AzurWorld.WorldMapMgr.TryGetEntity(m_WorldMapId.value);
		if (m_Entity != null && m_Entity.entity == null)
		{
			m_Entity = null;
		}
		m_FlowOutput.Call(f);
	}
}
