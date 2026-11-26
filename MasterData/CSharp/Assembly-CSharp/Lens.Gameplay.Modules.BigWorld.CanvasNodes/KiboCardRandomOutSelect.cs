using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("在列表中随机一个奇波卡")]
[Name("在列表中随机一个奇波卡", 0)]
public class KiboCardRandomOutSelect : ActionTask
{
	[Name("筛选的奇波卡列表（不设置即为取当前卡牌列表）", 0)]
	public BBParameter<List<AliveProperty.KiBoInfo>> boardKiboCardList;

	[Name("是否筛选所有手牌", 0)]
	public bool isAllCard;

	[Name("选择的手牌索引(赋值)", 0)]
	[BlackboardOnly]
	public BBParameter<int> kiboIdx = -1;

	[Name("选择的手牌Id(赋值)", 0)]
	[BlackboardOnly]
	public BBParameter<int> kiboId = -1;

	[Name("选择的手牌等级(赋值)", 0)]
	[BlackboardOnly]
	public BBParameter<int> kiboLevel = -1;

	private List<AliveProperty.KiBoInfo> kiboInfos;

	protected override void OnExecute()
	{
		if (kiboInfos == null)
		{
			kiboInfos = new List<AliveProperty.KiBoInfo>();
		}
		else
		{
			kiboInfos.Clear();
		}
		if (isAllCard)
		{
			switch (KiboDuelAPI.kiboDuelType)
			{
			case ClientKiboDuelType.KiboDuel_PVE:
				kiboInfos.AddRange(BattleManager.kiBoFieldEntity.GetEntity<KiBoFieldEntity>().data.redPlayer.GetEntity<AliveEntity>().data.aliveProperty.currentKiBoCardList);
				break;
			case ClientKiboDuelType.NestCoop_PVE:
				kiboInfos.AddRange(entity.GetEntity<KiBoAIFriendEntity>().data.kiBoAICardProperty.currentKiBoCardList);
				break;
			case ClientKiboDuelType.KiboRing_PVE:
			{
				List<AliveProperty.KiBoInfo> list = null;
				list = ((entity.entity.data.entityType != EEntityType.Hero) ? AzurWorld.kiboRingSimulatorSceneMgr.redKiBoRingSimulatorCardGroup.currentKiBoCardList : KiboDuelAPI.GetPlayerCardGroup().currentKiBoCardList);
				if (list == null || list.Count <= 0)
				{
					break;
				}
				for (int num = list.Count - 1; num >= 0; num--)
				{
					if (!EntityManager.GetAliveEntityByUUIDFast(list.get_Item(num).cardUid).GetEntity<KiBoEntity>().data.kiBoCardProperty.canEnterBattle)
					{
						list.RemoveAt(num);
					}
				}
				kiboInfos.AddRange(list);
				break;
			}
			}
		}
		else
		{
			kiboInfos.AddRange(boardKiboCardList.value);
		}
		if (kiboInfos.Count > 0)
		{
			int index = Random.Range(0, boardKiboCardList.value.Count);
			kiboIdx.value = boardKiboCardList.value.get_Item(index).index;
			kiboId.value = boardKiboCardList.value.get_Item(index).id;
			kiboLevel.value = boardKiboCardList.value.get_Item(index).level;
			EndAction(success: true);
		}
		else
		{
			kiboIdx.value = -1;
			kiboId.value = -1;
			kiboLevel.value = -1;
			EndAction(success: false);
		}
	}
}
