using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("召唤单位", 0)]
[Category("Functions/Entity")]
[Description("描述")]
public class SummonEntity : FlowNode
{
	public enum SummonEntityType
	{
		[InspectorName("敌人")]
		Enemy,
		[InspectorName("物件")]
		Item
	}

	[GatherPortsCallback]
	[Name("召唤类型", 0)]
	public SummonEntityType targetType;

	private FlowInput cast;

	private Flow m_flow;

	private ValueInput<int> entityId;

	private new ValueInput<Vector3> position;

	private ValueInput<Quaternion> rotation;

	private ValueInput<ECampType> campType;

	private FlowOutput completed;

	private new ValueOutput<EntityHandle> entity;

	private EntityHandle summonedEntity;

	public override string name => targetType switch
	{
		SummonEntityType.Enemy => "召唤Enemy - [" + entityId.value + "]", 
		SummonEntityType.Item => "召唤Item - [" + entityId.value + "]", 
		_ => "召唤单位", 
	};

	protected override void RegisterPorts()
	{
		cast = AddFlowInput("Cast", OnCast);
		entityId = AddValueInput<int>("ConfigID", "ConfigID");
		position = AddValueInput<Vector3>("坐标", "position");
		rotation = AddValueInput<Quaternion>("旋转", "rotation");
		campType = AddValueInput<ECampType>("阵营", "campType").SetDefaultAndSerializedValue(ECampType.Monster);
		completed = AddFlowOutput("Completed");
		entity = AddValueOutput("Entity", GetEntity);
	}

	public void Running()
	{
	}

	public EntityHandle GetEntity()
	{
		return summonedEntity;
	}

	private void OnCast(Flow f)
	{
		m_flow = f;
		summonedEntity = null;
		if (targetType == SummonEntityType.Enemy)
		{
			EntityManager.CreateMonsterEntity(new EntityManager.CreateMonsterData
			{
				configID = entityId.value,
				position = position.value,
				rotation = rotation.value,
				campType = campType.value,
				lv = 1,
				injectAttrs = null
			}, (EntityHandle entity) =>
			{
				if (entity.entity is AliveEntity aliveEntity)
				{
					aliveEntity.data.SetIsLocalLogic(flag: true);
					summonedEntity = entity;
					m_flow.Call(completed);
				}
			});
		}
		else if (targetType == SummonEntityType.Item)
		{
			EntityManager.CreateItem(new EntityManager.CreateItemData
			{
				configID = entityId.value,
				position = position.value,
				rotation = rotation.value,
				campType = campType.value
			}, (EntityHandle entity) =>
			{
				summonedEntity = entity;
				m_flow.Call(completed);
			});
		}
	}
}
