using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Name("检查当前宠物是否不在解谜中", 0)]
[Description("检查当前宠物是否不在解谜中")]
public class CheckPetState : ConditionTask
{
	protected override bool OnCheck()
	{
		if (entity?.GetEntity<AliveEntity>()?.data is PetData petData)
		{
			if (petData.PetType == 3)
			{
				return false;
			}
			return petData.petState != 1 && petData.petState != 3;
		}
		return true;
	}
}
