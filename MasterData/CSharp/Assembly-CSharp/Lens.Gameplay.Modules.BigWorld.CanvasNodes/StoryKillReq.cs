using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("剧情杀")]
[Name("剧情杀", 0)]
public class StoryKillReq : ActionTask
{
	protected override string info => "剧情杀";

	protected override void OnExecute()
	{
		base.OnExecute();
		List<MonsterGroupBattleInfo> nowBattleInfoList = BattleManager.battleNormalCenter.GetNowBattleInfoList();
		List<ulong> list = new List<ulong>();
		for (int i = 0; i < nowBattleInfoList.Count; i++)
		{
			EnemyGroupUnit enemyGroup = nowBattleInfoList.get_Item(i).enemyGroup;
			for (int j = 0; j < enemyGroup.MaxEnemyCount; j++)
			{
				int entityIDByEnemyIndex = enemyGroup.GetEntityIDByEnemyIndex(j);
				if (entityIDByEnemyIndex != -1)
				{
					MonsterEntity monsterEntity = EntityManager.GetMonsterEntity(entityIDByEnemyIndex).GetEntity<MonsterEntity>();
					list.Add(monsterEntity.data.UUID);
				}
			}
		}
		Protocal.Cs.StoryKillReq storyKillReq = ProtoFactory.Get<Protocal.Cs.StoryKillReq>();
		storyKillReq.guids = list.ToArray();
		NetManager.SendMessage(CSProtoIDType.CSProtoStoryKill, storyKillReq, null, isMask: false);
		list.Clear();
		EndAction();
	}
}
