using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Description("将赋值好的宠物解谜目标设置到PuzzleTarget当中")]
[Name("宠物解谜目标选择", 0)]
public class SelectPuzzleEntity : CommonOneBaseAction
{
	[Name("选取结果", 0)]
	[BlackboardOnly]
	[RequiredField]
	public BBParameter<EntityWrap> result;

	protected override string info => $"保存至[{result}]";

	protected override bool OnPlay()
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
		EntityHandle entityHandle = EntityManager.GetEntity(petEntity.data.puzzleTargetId);
		EntityWrap value = new EntityWrap
		{
			entity = entityHandle
		};
		result.value = value;
		return true;
	}
}
