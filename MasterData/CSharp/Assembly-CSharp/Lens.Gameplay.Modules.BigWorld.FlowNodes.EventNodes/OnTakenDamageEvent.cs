using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Name("当Entity受到伤害时", 0)]
[Category("WorldCommon/CommonEvent")]
[Description("当目标Entity受到伤害时触发。目标Entity的伤害事件注册仅在蓝图创建时注入。")]
public class OnTakenDamageEvent : EventNode
{
	private EntityInput<EntityHandle> inputEntity;

	private FlowOutput output;

	private ValueOutput<EntityHandle> m_output_attacker;

	private ValueOutput<float> m_output_damage;

	private ValueOutput<EDamageType> m_output_damageType;

	private ValueOutput<EDamageElementalType> m_output_damageElementalType;

	private ValueOutput<int> m_output_skillID;

	private ValueOutput<bool> m_output_isCritical;

	private ValueOutput<Vector3> m_output_direction;

	private ValueOutput<Vector3> m_output_position;

	private DamageRecord m_record;

	private EntityHandle m_targetEntity;

	protected override void RegisterPorts()
	{
		output = AddFlowOutput(" ");
		inputEntity = AddEntityInput<EntityHandle>("Entity");
		m_output_attacker = AddValueOutput("攻击者", () => m_record.attacker);
		m_output_damage = AddValueOutput("伤害", () => m_record.damage);
		m_output_damageType = AddValueOutput("伤害类型", () => m_record.type);
		m_output_damageElementalType = AddValueOutput("元素伤害类型", () => m_record.damageElementalType);
		m_output_skillID = AddValueOutput("技能ID", () => m_record.dmgSkillId);
		m_output_isCritical = AddValueOutput("是否暴击", () => m_record.isCritical);
		m_output_direction = AddValueOutput("方向", () => m_record.direction);
		m_output_position = AddValueOutput("位置", () => m_record.position);
		AddValueOutput("伤害武器类型", GetEntityOutPutWeapon);
	}

	public override void OnGraphStarted()
	{
		m_targetEntity = inputEntity.value;
		if (m_targetEntity != null && m_targetEntity.entity is AliveEntity aliveEntity)
		{
			aliveEntity.handler.onCommonDamageRecordHandler.Add(OnEntityTakenDamage);
		}
	}

	public override void OnGraphStoped()
	{
		if (m_targetEntity != null)
		{
			(m_targetEntity?.GetEntity<AliveEntity>())?.handler.onCommonDamageRecordHandler.Remove(OnEntityTakenDamage);
		}
	}

	private void OnEntityTakenDamage(DamageRecord record)
	{
		m_record = record;
		output.Call(default);
	}

	private int GetEntityOutPutWeapon()
	{
		if (m_record.attacker.entity is HeroEntity heroEntity)
		{
			return TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroEntity.data.configId).weaponType;
		}
		return 400;
	}
}
