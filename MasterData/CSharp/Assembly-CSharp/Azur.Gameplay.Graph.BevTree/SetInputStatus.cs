using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Description("是否允许玩家操控")]
[Name("设置操控", 0)]
public class SetInputStatus : EntityOneBaseAction
{
	public BBParameter<bool> isActive;

	protected override bool OnPlay()
	{
		if (isActive == null)
		{
			return false;
		}
		if (entity == null)
		{
			return false;
		}
		if (!(entity.entity is AliveEntity aliveEntity))
		{
			return false;
		}
		aliveEntity.data.controlProperty.SetCanMove(isActive.value);
		aliveEntity.data.controlProperty.SetCanRotate(isActive.value);
		aliveEntity.data.controlProperty.SetCanAttack(isActive.value);
		aliveEntity.data.controlProperty.SetCanSkill(isActive.value);
		aliveEntity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, isActive.value);
		return true;
	}
}
