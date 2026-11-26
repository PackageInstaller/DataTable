using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取英雄的世界宠物", 100)]
[Category("世界/通用/战斗")]
[Description("返回英雄的世界宠物 \n 没有输入的情况下，默认使用操控的英雄")]
public class GetEntityWorldPet : WorldFlowNode
{
	private ValueInput<EntityHandle> m_entity;

	protected override void RegisterPorts()
	{
		m_entity = AddValueInput<EntityHandle>("Entity", "entity");
		AddValueOutput("PetEntity", GetPetEntity);
	}

	private EntityHandle GetPetEntity()
	{
		Entity entity = ((m_entity.value == null) ? EntityManager.ControllingEntity.entity : m_entity.value.entity);
		if (!(entity is HeroEntity heroEntity))
		{
			if (entity is MountEntity mountEntity)
			{
				if (mountEntity == null || mountEntity.data == null || mountEntity.data.rider == null)
				{
					return null;
				}
				if (mountEntity.data.rider.IsValid() && mountEntity.data.rider.entity is HeroEntity heroEntity2)
				{
					return heroEntity2.data.petEntity;
				}
				return null;
			}
			return null;
		}
		if (heroEntity == null || heroEntity.data == null)
		{
			return null;
		}
		return heroEntity.data.petEntity;
	}
}
