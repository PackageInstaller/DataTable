using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Name("持有元素", 0)]
[Description("检查单位是否持有指定元素")]
public class CheckElementExist : ConditionTask
{
	[Name("选取规则", 0)]
	public SelectEntity.SelectRule rule = SelectEntity.SelectRule.SelfEntity;

	public BBParameter<int> elementId;

	protected override string info => $"持有元素[{elementId}]";

	protected override bool OnCheck()
	{
		AliveEntity aliveEntity = null;
		switch (rule)
		{
		case SelectEntity.SelectRule.MainPlayer:
			aliveEntity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
			break;
		case SelectEntity.SelectRule.MainPlayerTarget:
			aliveEntity = EntityManager.MainPlayer?.GetEntity<PlayerEntity>().data.lockTarget.GetEntity<AliveEntity>();
			break;
		case SelectEntity.SelectRule.EntityCurrentTarget:
			aliveEntity = entity.GetEntity<AliveEntity>().data.lockTarget.GetEntity<AliveEntity>();
			break;
		case SelectEntity.SelectRule.SelfEntity:
			aliveEntity = entity.GetEntity<AliveEntity>();
			break;
		case SelectEntity.SelectRule.Owner:
			if (entity.entity is PetEntity petEntity)
			{
				aliveEntity = petEntity.data.heroEntity.GetEntity<AliveEntity>();
				break;
			}
			if (entity.GetEntity<AliveEntity>().data.summonProperty.owner != null)
			{
				aliveEntity = entity.GetEntity<AliveEntity>().data.summonProperty.owner.GetEntity<AliveEntity>();
				break;
			}
			return false;
		}
		if (aliveEntity == null)
		{
			return false;
		}
		foreach (BaseElement existElement in aliveEntity.data.elementProperty.existElements)
		{
			if (existElement.elementId == elementId.value)
			{
				return true;
			}
		}
		return false;
	}
}
