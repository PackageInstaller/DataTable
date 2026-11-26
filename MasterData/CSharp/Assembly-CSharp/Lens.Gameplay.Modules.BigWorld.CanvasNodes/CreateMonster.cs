using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("创建波次怪物(经典版)")]
[Name("创建波次怪物(经典版)", 0)]
public class CreateMonster : ActionTask
{
	[Name("波次Id", 0)]
	public BBParameter<int> waveId = 0;

	public List<EntityManager.CreateMonsterData> createMonsterData = new List<EntityManager.CreateMonsterData>();

	private int curCreateCount;

	private int allCount;

	public BBParameter<bool> debugCount;

	protected override string info => "创建波次怪物";

	protected override void OnExecute()
	{
		BattleFieldEntity battleFieldEntity = ownerSystem.entity.GetEntity<BattleFieldEntity>();
		createMonsterData = BattleSimulatorManager.instance.debugMonsterList;
		for (int i = 0; i < createMonsterData.Count; i++)
		{
			allCount++;
		}
		if (allCount == 0)
		{
			debugCount.value = true;
			EndAction();
			return;
		}
		for (int j = 0; j < createMonsterData.Count; j++)
		{
			battleFieldEntity.CreateMonster(createMonsterData.get_Item(j), MonsterCreateEnd);
		}
	}

	private void MonsterCreateEnd(EntityHandle entity)
	{
		entity.GetEntity<MonsterEntity>().data.SetIsLocalLogic(flag: true);
		curCreateCount++;
		if (curCreateCount == allCount)
		{
			EndAction();
		}
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
