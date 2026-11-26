using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("移动Entity 到特定位置", 0)]
[Category("世界/通用/entity")]
[Description("通用玩法，移动Entity/worldGoItem 到特定位置")]
public class MoveEntityToTargetPosition : WorldFlowNode
{
	private FlowOutput m_Out;

	public ValueInput<WorldInstance> m_WorldInstanceInput;

	public EntityInput<EntityHandle> m_EntityInput;

	private ValueInput<Vector3> m_TargetPosition;

	private ValueInput<bool> m_SafeMove;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_WorldInstanceInput = AddValueInput<WorldInstance>("目标worldGoItem");
		m_EntityInput = AddEntityInput<EntityHandle>("目标Entity");
		m_TargetPosition = AddValueInput<Vector3>("目的坐标");
		m_SafeMove = AddValueInput<bool>("安全移动");
		m_Out = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		bool flag = false;
		if (m_EntityInput.value != null)
		{
			if (!(m_EntityInput.value.entity is AliveEntity aliveEntity))
			{
				return;
			}
			if (aliveEntity is HeroEntity heroEntity)
			{
				SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
				heroEntity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
				skillStopTransmitArgs.Free();
			}
			ValueInput<bool> safeMove = m_SafeMove;
			if (safeMove != null && safeMove.value)
			{
				aliveEntity.SafeSetPosition(m_TargetPosition.value, forceMovement: true);
			}
			else
			{
				aliveEntity.SetPosition(m_TargetPosition.value);
			}
			flag = true;
		}
		else if (m_WorldInstanceInput.value != null)
		{
			m_WorldInstanceInput.value.transform.position = m_TargetPosition.value;
			flag = true;
		}
		if (flag)
		{
			m_Out.Call(flow);
		}
	}
}
