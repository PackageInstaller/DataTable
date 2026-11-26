using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Category("Scene")]
[Name("检查宠物功能状态", 0)]
[Description("检查宠物当前是否进入了某个功能的状态")]
public class CheckPetFunctionState : BaseConditionTask
{
	public EPetFunState targetState;

	protected override bool OnCondition()
	{
		if (entity == null || !(entity.entity is PetEntity))
		{
			return false;
		}
		PetEntity petEntity = entity.entity as PetEntity;
		if (petEntity.data == null)
		{
			return false;
		}
		return petEntity.data.petState == (int)targetState;
	}
}
