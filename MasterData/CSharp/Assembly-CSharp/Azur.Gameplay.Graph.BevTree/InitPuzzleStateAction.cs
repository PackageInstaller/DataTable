using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("初始化玩法状态检查", 0)]
[Description("初始化玩法的时候，检查当前玩法的状态")]
public class InitPuzzleStateAction : CommonOneBaseAction
{
	[Name("当前状态", 0)]
	[BlackboardOnly]
	[RequiredField]
	public BBParameter<int> result;

	protected override bool OnPlay()
	{
		if (entity == null)
		{
			return false;
		}
		int graphContinerState = GraphHelper.GetGraphContinerState(EntityManager.GetEntity(entity.GetEntity<AliveEntity>().data.entityId), graphTarget);
		result.value = graphContinerState;
		return true;
	}
}
