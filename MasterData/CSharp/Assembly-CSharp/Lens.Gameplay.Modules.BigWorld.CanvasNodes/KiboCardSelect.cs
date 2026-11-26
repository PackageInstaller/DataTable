using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("根据参数筛选奇波手牌列表(cost 克制)")]
[Name("根据参数筛选奇波手牌列表(cost 克制)", 0)]
public class KiboCardSelect : ActionTask
{
	public enum EKIBoSelectCostType
	{
		None,
		[InspectorName("需要满足cost")]
		MeetCost
	}

	public enum EKIBoTypeSelectType
	{
		[InspectorName("按克制关系选择")]
		Restraint,
		[InspectorName("不按克制关系选择")]
		UnRestraint
	}

	[Name("是否筛选所有手牌", 0)]
	public bool isAllCard;

	[Name("是否需要满足cost", 0)]
	public BBParameter<EKIBoSelectCostType> costType;

	[Name("克制还是随机", 0)]
	public EKIBoTypeSelectType selectType;

	[Name("需要克制的元素", 0)]
	[ShowIf("selectType", 0, false)]
	public BBParameter<int> elementType;

	[Name("筛选的奇波卡列表（不设置即为取当前卡牌列表）", 0)]
	public BBParameter<List<AliveProperty.KiBoInfo>> boardKiboCardList;

	private List<AliveProperty.KiBoInfo> kiBoInfos;

	protected override void OnExecute()
	{
		if (kiBoInfos == null)
		{
			kiBoInfos = new List<AliveProperty.KiBoInfo>();
		}
		else
		{
			kiBoInfos.Clear();
		}
		int entityElementType = 0;
		if (selectType == EKIBoTypeSelectType.Restraint)
		{
			entityElementType = elementType.value;
		}
		switch (KiboDuelAPI.kiboDuelType)
		{
		case ClientKiboDuelType.KiboDuel_PVE:
			BattleManager.kiBoFieldEntity.GetEntity<KiBoFieldEntity>().data.redPlayer.GetEntity<AliveEntity>().data.aliveProperty.GetKiBoList(kiBoInfos, costType.value, selectType, entityElementType, isAllCard ? null : boardKiboCardList.value);
			break;
		case ClientKiboDuelType.NestCoop_PVE:
			entity.GetEntity<KiBoAIFriendEntity>().data.kiBoAICardProperty.GetKiBoList(kiBoInfos, costType.value, selectType, entityElementType, isAllCard ? null : boardKiboCardList.value);
			break;
		case ClientKiboDuelType.KiboRing_PVE:
			if (entity.entity.data.entityType == EEntityType.Hero)
			{
				KiboDuelAPI.GetPlayerCardGroup().GetKiBoList(kiBoInfos, costType.value, selectType, entityElementType, isAllCard ? null : boardKiboCardList.value);
			}
			else
			{
				AzurWorld.kiboRingSimulatorSceneMgr.redKiBoRingSimulatorCardGroup.GetKiBoList(kiBoInfos, costType.value, selectType, entityElementType, isAllCard ? null : boardKiboCardList.value);
			}
			break;
		}
		if (kiBoInfos.Count > 0)
		{
			if (boardKiboCardList.value != null)
			{
				boardKiboCardList.value.Clear();
			}
			for (int i = 0; i < kiBoInfos.Count; i++)
			{
				boardKiboCardList.value.Add(kiBoInfos.get_Item(i));
			}
			EndAction(success: true);
		}
		else
		{
			EndAction(success: false);
		}
	}
}
