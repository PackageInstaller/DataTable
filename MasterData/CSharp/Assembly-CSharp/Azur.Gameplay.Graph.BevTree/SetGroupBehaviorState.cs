using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Name("设置组行为状态", 0)]
[Description("设置是否进入组行为状态了")]
public class SetGroupBehaviorState : EntityOneBaseAction
{
	[Name("是否进入/退出组行为状态", 0)]
	public bool m_IsEnterGroupBehavior;

	protected override string info => $"设置组行为状态[{m_IsEnterGroupBehavior}]";

	protected override bool OnPlay()
	{
		if (entity.entity is MonsterEntity monsterEntity && monsterEntity.data.BelongGroup != null)
		{
			if (m_IsEnterGroupBehavior)
			{
				monsterEntity.data.BelongUnit.EnterGroupBehavior();
			}
			else
			{
				monsterEntity.data.BelongUnit.LeaveGroupBehavior();
			}
		}
		return true;
	}
}
