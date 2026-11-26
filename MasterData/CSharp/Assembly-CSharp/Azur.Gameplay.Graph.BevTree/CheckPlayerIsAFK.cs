using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Category("玩家/状态判定")]
[Description("检测玩家是否在挂机")]
[Name("挂机检测", 0)]
public class CheckPlayerIsAFK : BaseConditionTask
{
	protected override bool OnCondition()
	{
		return entity.GetEntity<AliveEntity>()?.GetPlayer()?.GetEntity<PlayerEntity>()?.data.isAFK == true;
	}
}
