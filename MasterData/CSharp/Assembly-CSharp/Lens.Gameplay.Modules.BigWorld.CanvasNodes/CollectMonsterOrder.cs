using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("收集进站怪物顺序")]
[Name("收集进站怪物顺序", 0)]
public class CollectMonsterOrder : ActionTask
{
	private EntityHandle m_battleFieldEntity;

	[Name("怪物index位置", 0)]
	public int monsterEntityIndex;

	[Name("(set)怪物EntityId", 0)]
	public BBParameter<int> monsterEntityId;

	protected override string info => "收集进站怪物顺序";

	protected override string OnInit()
	{
		return base.OnInit();
	}

	public override void OnCreate(ITaskSystem ownerSystem)
	{
		base.OnCreate(ownerSystem);
	}

	protected override void OnExecute()
	{
		int entityIDByEnemyIndex = BattleManager.battleNormalCenter.GetNowBattleInfoList().get_Item(0).enemyGroup.GetEntityIDByEnemyIndex(monsterEntityIndex);
		monsterEntityId.value = entityIDByEnemyIndex;
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
