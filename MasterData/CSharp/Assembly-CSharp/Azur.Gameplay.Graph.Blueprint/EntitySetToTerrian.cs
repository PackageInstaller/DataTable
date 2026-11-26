using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("将Entity吸附到地面", 0)]
[Category("世界/通用/entity")]
[Description("以Entity当前坐标向下检测地面，命中则把Entity设置到地面坐标上")]
public class EntitySetToTerrian : WorldFlowNode
{
	private ValueInput<EntityHandle> m_entity;

	private ValueInput<float> m_maxDistance;

	private ValueInput<Vector3> m_originOffset;

	private FlowOutput m_success;

	private FlowOutput m_failed;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_entity = AddValueInput<EntityHandle>("目标Entity");
		m_maxDistance = AddValueInput<float>("最远距离").SetDefaultAndSerializedValue(5f);
		m_originOffset = AddValueInput<Vector3>("检测原点偏移").SetDefaultAndSerializedValue(new Vector3(0f, 1f, 0f));
		m_success = AddFlowOutput("Success");
		m_failed = AddFlowOutput("Failed");
	}

	private void OnInput(Flow flow)
	{
		Entity entity = ((m_entity != null && m_entity.value != null) ? m_entity.value.entity : graph.entity?.entity);
		Vector3 _hitPos;
		if (entity?.data == null)
		{
			m_failed.Call(flow);
		}
		else if (PhysicalUtility.CheckTerrian(entity.transform.position + m_originOffset.value, Vector3.down, m_maxDistance.value, out _hitPos))
		{
			entity.transform.position = _hitPos;
			m_success.Call(flow);
		}
		else
		{
			m_failed.Call(flow);
		}
	}
}
