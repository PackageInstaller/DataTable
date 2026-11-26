using Azur.Gameplay.World.ScreenUI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("显示Entity追踪Icon", 0)]
[Category("世界/通用/UI")]
[Description("显示Entity追踪Icon")]
public class EntityShowTipNode : WorldFlowNode
{
	[Name("显示", 0)]
	public bool m_Show = true;

	[Name("配表Id", 0)]
	public BBParameter<int> m_ConfigId = -1;

	[Name("Entity", 0)]
	private ValueInput<EntityHandle> m_Entity;

	[Name("显示时长", 0)]
	private ValueInput<float> m_Duration;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_Out = AddFlowOutput("Out");
		m_Duration = AddValueInput<float>("显示时长");
		m_Entity = AddValueInput<EntityHandle>("标记的Entity");
	}

	private void OnInput(Flow f)
	{
		float value = m_Duration.value;
		EntityHandle entityHandle = ((m_Entity?.value == null) ? entity : m_Entity.value);
		if (m_Show)
		{
			AzurWorld.ScreenUIMgr.CreateScreenUI(entityHandle, ScreenUIDefine.EHideType.Time, value, m_ConfigId.value);
		}
		else
		{
			AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(entityHandle.entity.data.entityId);
		}
		m_Out.Call(f);
	}
}
