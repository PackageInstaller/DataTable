using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("检查塔是否破碎", 0)]
[Category("Battle/KiBoPVE/Condition")]
public class CheckTowerDestroy : ConditionTask
{
	[Name("塔的EntityId", 0)]
	public BBParameter<int> towerEntityId;

	private bool isOver;

	protected override string info => "检查塔是否破碎";

	protected override string OnInit()
	{
		return base.OnInit();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		EntityManager.AddOnEntityDyingHandler(OnEntityDead);
	}

	private void OnEntityDead(EntityHandle entity)
	{
		if (entity.entity.data.entityId == towerEntityId.value)
		{
			isOver = true;
		}
	}

	protected override void OnDisable()
	{
		EntityManager.RemoveOnEntityDeadHandler(OnEntityDead);
		base.OnDisable();
	}

	protected override bool OnCheck()
	{
		return isOver;
	}
}
