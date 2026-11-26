using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("控制entity刚体", 0)]
[Category("世界/通用/entity")]
[Description("控制目标entity刚体,如果是3C对象，请通过3C接口设置,避免直接使用此节点修改")]
public class ControlEntityRigidbody : WorldFlowNode
{
	private EntityInput<EntityHandle> m_TargetEntity;

	private ValueInput<bool> m_Gravity;

	private ValueInput<bool> m_Kinematic;

	protected override void RegisterPorts()
	{
		m_TargetEntity = AddEntityInput<EntityHandle>("Entity");
		m_Gravity = AddValueInput<bool>("Gravity");
		m_Kinematic = AddValueInput<bool>("Kinematic");
		AddFlowInput("设置重力", OnSetGravityInput);
		AddFlowInput("设置Kinematic", OnSetKinematicInput);
	}

	private void OnSetGravityInput(Flow flow)
	{
		AliveData aliveData = m_TargetEntity?.value?.GetData<AliveData>();
		if (m_Gravity != null && aliveData != null && aliveData.transform.rigidbody != null)
		{
			aliveData.transform.rigidbody.useGravity = m_Gravity.value;
		}
	}

	private void OnSetKinematicInput(Flow flow)
	{
		AliveData aliveData = m_TargetEntity?.value?.GetData<AliveData>();
		if (m_Kinematic != null && aliveData != null && aliveData.transform.rigidbody != null)
		{
			aliveData.transform.rigidbody.isKinematic = m_Kinematic.value;
		}
	}
}
