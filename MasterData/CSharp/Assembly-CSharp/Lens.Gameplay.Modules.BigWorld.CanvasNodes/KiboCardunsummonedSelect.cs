using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("根据参数筛选奇波手牌列表(未召唤)")]
[Name("根据参数筛选奇波手牌列表(未召唤)", 0)]
public class KiboCardunsummonedSelect : ActionTask
{
	[Name("是否筛选所有手牌", 0)]
	public bool isAllCard;

	[Name("设置筛选的奇波卡列表", 0)]
	public BBParameter<List<AliveProperty.KiBoInfo>> boardKiboCardList;

	[Name("没有未召唤直接失败", 0)]
	public bool isZeroUnsummonedFail;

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
		switch (KiboDuelAPI.kiboDuelType)
		{
		case ClientKiboDuelType.KiboDuel_PVE:
			BattleManager.kiBoFieldEntity.GetEntity<KiBoFieldEntity>().data.redPlayer.GetEntity<AliveEntity>().data.aliveProperty.GetKiBoUnsmmonedList(kiBoInfos, ECampType.Red, isAllCard ? null : boardKiboCardList.value, isZeroUnsummonedFail);
			break;
		case ClientKiboDuelType.NestCoop_PVE:
		{
			KiBoAIFriendData data = entity.GetEntity<KiBoAIFriendEntity>().data;
			data.kiBoAICardProperty.GetKiBoUnSummonedList(kiBoInfos, data.campType, isAllCard ? null : boardKiboCardList.value, isZeroUnsummonedFail);
			break;
		}
		case ClientKiboDuelType.KiboRing_PVE:
			if (entity.entity.data.entityType == EEntityType.Hero)
			{
				KiboDuelAPI.GetPlayerCardGroup().GetKiBoUnSummonedList(kiBoInfos, ECampType.Blue, isAllCard ? null : boardKiboCardList.value, isZeroUnsummonedFail);
			}
			else
			{
				AzurWorld.kiboRingSimulatorSceneMgr.redKiBoRingSimulatorCardGroup.GetKiBoUnSummonedList(kiBoInfos, ECampType.Red, isAllCard ? null : boardKiboCardList.value, isZeroUnsummonedFail);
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
			if (boardKiboCardList.value != null)
			{
				boardKiboCardList.value.Clear();
			}
			EndAction(success: false);
		}
	}
}
