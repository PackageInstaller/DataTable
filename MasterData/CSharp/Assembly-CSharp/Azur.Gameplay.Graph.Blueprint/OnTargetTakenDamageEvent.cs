using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("当Entity受到某一目标给予的伤害时", 0)]
[Category("世界/通用/战斗")]
[Description("当目标Entity受到伤害时触发。目标Entity的伤害事件注册仅在蓝图创建时注入。")]
public class OnTargetTakenDamageEvent : WorldFlowNode
{
	private EntityInput<EntityHandle> inputEntity;

	private ValueInput<EEntityType> typeInput;

	private FlowOutput output;

	private DamageRecord m_record;

	private EntityHandle m_targetEntity;

	protected override void RegisterPorts()
	{
		output = AddFlowOutput(" ");
		inputEntity = AddEntityInput<EntityHandle>("Entity");
		typeInput = AddValueInput<EEntityType>("Entity Type");
		AddValueOutput("攻击者", () => m_record.attacker);
		AddValueOutput("伤害", () => m_record.damage);
		AddValueOutput("伤害类型", () => m_record.type);
		AddValueOutput("元素伤害类型", () => m_record.damageElementalType);
		AddValueOutput("技能ID", () => m_record.dmgSkillId);
		AddValueOutput("是否暴击", () => m_record.isCritical);
		AddValueOutput("方向", () => m_record.direction);
		AddValueOutput("位置", () => m_record.position);
		AddValueOutput("元素Tag", () => m_record.tags);
	}

	protected override void OnStart()
	{
		m_targetEntity = inputEntity.value;
		if (m_targetEntity != null && m_targetEntity.entity != null && m_targetEntity.entity is AliveEntity aliveEntity)
		{
			aliveEntity.handler.onCommonDamageRecordHandler.Add(OnEntityTakenDamage);
		}
	}

	protected override void OnStop()
	{
		if (m_targetEntity != null && m_targetEntity.entity is AliveEntity aliveEntity)
		{
			aliveEntity.handler.onCommonDamageRecordHandler.Remove(OnEntityTakenDamage);
		}
	}

	private void OnEntityTakenDamage(DamageRecord record)
	{
		m_record = record;
		if (m_record.attacker.entity.data.entityType == typeInput.value)
		{
			output.Call(default);
		}
	}
}
