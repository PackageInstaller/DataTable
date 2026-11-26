using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("检查静态怪物是否全部死亡")]
[Name("检查静态怪物怪物是否全部死亡", 0)]
public class DoCheckWaveMonster : ActionTask
{
	private int curCreateCount;

	private int allCount;

	private List<int> dyingIdList = new List<int>();

	[BlackboardOnly]
	[Name("设置最后死亡的EntityId", 0)]
	public BBParameter<int> overEnttiyId;

	public BBParameter<bool> debugCount;

	protected override string info => "检查静态怪物怪物是否全部死亡";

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
		BattleFieldEntity battleFieldEntity = ownerSystem.entity.GetEntity<BattleFieldEntity>();
		EntityManager.AddEntityOnRemoveHandler(onMonsterRemove);
		EntityManager.AddOnEntityDyingHandler(onMonsterDying);
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, EntityHandle> item in battleFieldEntity.data.staticMonsterEntityDic)
		{
			MonsterEntity monsterEntity = item.Value.GetEntity<MonsterEntity>();
			if (!item.Value.IsValid() || monsterEntity.data.aliveState != EEntityAliveState.Alive || monsterEntity.data.aliveProperty.hp <= 0f)
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			battleFieldEntity.data.staticMonsterEntityDic.Remove(list.get_Item(i));
		}
		list.Clear();
		int count = battleFieldEntity.data.staticMonsterEntityDic.Count;
		if ((debugCount == null || !debugCount.value) && count <= 0)
		{
			EndAction();
		}
	}

	private int GetCheckProtectCount()
	{
		BattleFieldEntity battleFieldEntity = ownerSystem.entity.GetEntity<BattleFieldEntity>();
		int num = battleFieldEntity.data.staticMonsterEntityDic.Count;
		foreach (KeyValuePair<int, EntityHandle> item in battleFieldEntity.data.staticMonsterEntityDic)
		{
			MonsterEntity monsterEntity = item.Value.GetEntity<MonsterEntity>();
			if (!item.Value.IsValid() || monsterEntity.data.aliveState != EEntityAliveState.Alive || monsterEntity.data.aliveProperty.hp <= 0f)
			{
				num--;
			}
		}
		return num;
	}

	private void onMonsterDying(EntityHandle handle)
	{
		BattleFieldEntity battleFieldEntity = ownerSystem.entity.GetEntity<BattleFieldEntity>();
		Entity entity = handle.entity;
		if (entity.data.entityType != EEntityType.Monster)
		{
			return;
		}
		overEnttiyId.value = entity.data.entityId;
		dyingIdList.Add(entity.data.entityId);
		int num = battleFieldEntity.data.staticMonsterEntityDic.Count;
		for (int i = 0; i < dyingIdList.Count; i++)
		{
			if (battleFieldEntity.data.staticMonsterEntityDic.ContainsKey(dyingIdList.get_Item(i)))
			{
				num--;
			}
		}
		if (num <= 0)
		{
			EndAction();
		}
	}

	private void onMonsterRemove(EntityHandle entity)
	{
		if (entity.entity.data.entityType == EEntityType.Monster && GetCheckProtectCount() <= 0)
		{
			EndAction();
		}
	}

	protected override void OnStop()
	{
		EntityManager.RemoveEntityOnRemoveHandler(onMonsterRemove);
		EntityManager.RemoveOnEntityDyingHandler(onMonsterDying);
	}
}
