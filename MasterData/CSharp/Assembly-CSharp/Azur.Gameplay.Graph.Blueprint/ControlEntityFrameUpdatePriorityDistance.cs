using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("控制entity分帧更新距离", 0)]
[Category("世界/通用/entity")]
[Description("优化相关节点,控制entity不进行分帧更新时离主控的距离,在希望部分entity能够保持不分帧达到比较好的表现时使用")]
public class ControlEntityFrameUpdatePriorityDistance : WorldFlowNode
{
	private EntityInput<EntityHandle> m_TargetEntity;

	private ValueInput<float> m_Distance;

	private bool m_HasSet;

	protected override void RegisterPorts()
	{
		m_TargetEntity = AddEntityInput<EntityHandle>("Entity");
		m_Distance = AddValueInput<float>("Distance");
		AddFlowInput("In", OnFlowInput);
		AddFlowInput("Reset", OnResetFlowInput);
	}

	protected override void OnStop()
	{
		if (m_HasSet)
		{
			ResetDistance();
		}
	}

	private void OnFlowInput(Flow flow)
	{
		Entity entity = m_TargetEntity?.value?.GetEntity<Entity>();
		if (entity != null)
		{
			ValueInput<float> distance = m_Distance;
			if (distance != null && distance.value > 0f)
			{
				entity.SetFrameUpdatePriorityDistance(m_Distance.value);
				m_HasSet = true;
			}
		}
		if (entity != null && entity is WorldItemEntity worldItemEntity)
		{
			ValueInput<float> distance2 = m_Distance;
			if (distance2 != null && distance2.value > 0f)
			{
				worldItemEntity.SetFrameUpdatePriorityDistance(m_Distance.value);
			}
		}
	}

	private void OnResetFlowInput(Flow flow)
	{
		ResetDistance();
	}

	private void ResetDistance()
	{
		Entity entity = m_TargetEntity?.value?.GetEntity<Entity>();
		if (entity != null)
		{
			ValueInput<float> distance = m_Distance;
			if (distance != null && distance.value > 0f)
			{
				entity.ResetFrameUpdatePriorityDistance();
				m_HasSet = false;
			}
		}
	}
}
