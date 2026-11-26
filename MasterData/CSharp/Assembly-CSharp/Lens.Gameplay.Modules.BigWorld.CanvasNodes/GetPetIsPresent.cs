using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("宠物是否不在驻场", 0)]
[Category("Entity/宠物")]
public class GetPetIsPresent : ConditionTask
{
	protected override bool OnCheck()
	{
		PetEntity petEntity = entity?.GetEntity<PetEntity>();
		if (petEntity != null)
		{
			return !petEntity.data.IsPresent();
		}
		return false;
	}
}
