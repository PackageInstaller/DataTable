using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("基于Kibo_duel表的enemy列的顺序，按所填list编号依次召唤奇波")]
[Name("npc按所填顺序召唤奇波", 0)]
public class KiboCardSelecByOrder : ActionTask
{
	[Name("顺序索引列表", 0)]
	public List<int> boardCardsIdx;

	[Name("是否需要满足cost", 0)]
	public BBParameter<KiboCardSelect.EKIBoSelectCostType> costType;

	[Name("筛选的奇波卡列表(赋值)", 0)]
	public BBParameter<List<AliveProperty.KiBoInfo>> boardKiboCardList;

	private List<AliveProperty.KiBoInfo> kiBoInfos;

	protected override void OnExecute()
	{
		if (boardKiboCardList.value == null)
		{
			boardKiboCardList.value = new List<AliveProperty.KiBoInfo>();
		}
		else
		{
			boardKiboCardList.value.Clear();
		}
		if (KiboDuelAPI.kiboDuelType != ClientKiboDuelType.KiboRing_PVE)
		{
			EndAction(success: false);
			return;
		}
		if (boardCardsIdx == null || boardCardsIdx.Count == 0)
		{
			EndAction(success: false);
			return;
		}
		if (kiBoInfos == null)
		{
			kiBoInfos = new List<AliveProperty.KiBoInfo>();
		}
		else
		{
			kiBoInfos.Clear();
		}
		AzurWorld.kiboRingSimulatorSceneMgr.redKiBoRingSimulatorCardGroup.GetKiBoList(kiBoInfos, costType.value, KiboCardSelect.EKIBoTypeSelectType.UnRestraint, 0);
		if (kiBoInfos.Count <= 0)
		{
			EndAction(success: false);
			return;
		}
		List<int> list = KiboDuelAPI.GetMapData()?.GetEnemy();
		if (list == null || list.Count == 0)
		{
			EndAction(success: false);
			return;
		}
		for (int i = 0; i < boardCardsIdx.Count; i++)
		{
			int num = boardCardsIdx.get_Item(i);
			if (num < 0 || num >= list.Count)
			{
				continue;
			}
			int num2 = list.get_Item(num);
			for (int j = 0; j < kiBoInfos.Count; j++)
			{
				if (kiBoInfos.get_Item(j).id == num2)
				{
					boardKiboCardList.value.Add(kiBoInfos.get_Item(j));
					EndAction(success: true);
					return;
				}
			}
		}
		EndAction(success: false);
	}
}
