using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("检查怪物是否清空", 0)]
[Category("Battle/MonsterBattle/Condition")]
public class CheckAllEnemyDead : ConditionTask
{
	protected override string info => "检查怪物是否清空";

	protected override string OnInit()
	{
		return base.OnInit();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
	}

	protected override bool OnCheck()
	{
		if (ownerSystem.entity.GetEntity<BattleFieldEntity>().data.monsterEntityList.Count > 0)
		{
			return false;
		}
		return true;
	}
}
