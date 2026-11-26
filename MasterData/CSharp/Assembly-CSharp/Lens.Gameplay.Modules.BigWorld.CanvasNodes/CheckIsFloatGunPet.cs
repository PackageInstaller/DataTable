using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Name("检查Entity是否为浮游炮宠物", 0)]
[Description("检查Entity是否为浮游炮宠物")]
public class CheckIsFloatGunPet : ConditionTask
{
	protected override string info => "检查Entity是否为浮游炮宠物&存活";

	protected override bool OnCheck()
	{
		if (entity.GetEntity<AliveEntity>().data is PetData petData && petData.IsFloatGun())
		{
			return true;
		}
		return false;
	}
}
