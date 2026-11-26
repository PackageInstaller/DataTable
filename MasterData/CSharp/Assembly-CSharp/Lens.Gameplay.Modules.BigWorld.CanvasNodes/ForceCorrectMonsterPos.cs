using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("所有怪物拉入戰場內")]
[Name("所有怪物拉入戰場內", 0)]
public class ForceCorrectMonsterPos : ActionTask
{
	[Name("战场怪物槽位数据", 0)]
	public BBParameter<List<object>> boardBattleSlotDatas;

	private List<MonsterSlotData> validSlotDatas = new List<MonsterSlotData>();

	private int curUseSlotIndex;

	protected override string info => "所有怪物拉入戰場內";

	protected override void OnExecute()
	{
		InitData();
		List<MonsterGroupBattleInfo> nowBattleInfoList = BattleManager.battleNormalCenter.GetNowBattleInfoList();
		for (int i = 0; i < nowBattleInfoList.Count; i++)
		{
			EnemyGroupUnit enemyGroup = nowBattleInfoList.get_Item(i).enemyGroup;
			for (int j = 0; j < enemyGroup.CurrentEnemyCount; j++)
			{
				int entityIDBySlotIndex = enemyGroup.GetEntityIDBySlotIndex(j);
				if (entityIDBySlotIndex != -1)
				{
					AzurWorld.Instance.SetEntityAttachToNode(EntityManager.GetMonsterEntity(entityIDBySlotIndex), "[Node-BattleMonster]");
				}
			}
		}
		EndAction();
	}

	private void InitData()
	{
		foreach (object item2 in boardBattleSlotDatas.value)
		{
			if (item2 is MonsterSlotData item)
			{
				validSlotDatas.Add(item);
			}
			else
			{
				MJLog.LogError("{0} cannot be converted to MonsterSlotData. Skipping.", item2.GetType());
			}
		}
	}

	private bool CanSetMonsetrPos(MonsterEntity monster)
	{
		BattleFieldEntity battleFieldEntity = ownerSystem.entity.GetEntity<BattleFieldEntity>();
		Vector3 position = monster.data.transform.position;
		Vector3 centerPos = battleFieldEntity.data.centerPos;
		float fieldRadius = battleFieldEntity.data.fieldRadius;
		return Vector3.Distance(position, centerPos) > fieldRadius;
	}

	private void ForceSetWorldMonsterChangePosition(MonsterEntity monster)
	{
		Vector3 position = monster.data.transform.position;
		Vector3 nearest;
		if (CanSetMonsetrPos(monster))
		{
			monster.SafeSetPosition(validSlotDatas.get_Item(curUseSlotIndex).pos);
			Vector3 eulerAngles = monster.data.transform.rotation.eulerAngles;
			eulerAngles.y = validSlotDatas.get_Item(curUseSlotIndex).rot.y;
			monster.data.SetRotation(Quaternion.Euler(eulerAngles));
			curUseSlotIndex++;
		}
		else if (NavMeshManager.SamplePosition(position, out nearest))
		{
			_ = nearest != position;
			if (Vector3.Distance(nearest, position) > 0.1f)
			{
				monster.SafeSetPosition(validSlotDatas.get_Item(curUseSlotIndex).pos);
				Vector3 eulerAngles2 = monster.data.transform.rotation.eulerAngles;
				eulerAngles2.y = validSlotDatas.get_Item(curUseSlotIndex).rot.y;
				monster.data.SetRotation(Quaternion.Euler(eulerAngles2));
				curUseSlotIndex++;
			}
		}
	}

	private void CorrectMonsterEntity(MonsterEntity monster)
	{
		ForceSetWorldMonsterChangePosition(monster);
		monster.BornToBattle(hasDelay: false);
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
