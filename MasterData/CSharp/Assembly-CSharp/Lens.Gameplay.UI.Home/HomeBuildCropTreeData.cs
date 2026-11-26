using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class HomeBuildCropTreeData : IClass
{
	public HomeBuildCropData m_homeBuildCropData;

	public int curStarLevelExp;

	public int curWaterNum;

	public int maxWaterNum;

	public uint lastWaterTime;

	public List<uint> dnaTreeFruitDropIdList;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		m_homeBuildCropData = null;
		curStarLevelExp = 0;
		curWaterNum = 0;
		maxWaterNum = 0;
		lastWaterTime = 0u;
		dnaTreeFruitDropIdList.Clear();
		dnaTreeFruitDropIdList = null;
	}

	public void Populate(HomeBuildCropData parentHomeBuildCropData, WorldMapBuildCrop serverData)
	{
		m_homeBuildCropData = parentHomeBuildCropData;
		curStarLevelExp = (int)serverData.fruitTreeExp;
		curWaterNum = (int)serverData.fruitGrowWaterNum;
		m_homeBuildCropData.tdHomeSeeds.needWaterCycle.TryGet(1, out maxWaterNum);
		lastWaterTime = serverData.fruitGrowFinishWaterTime;
		int oldSeedId = (int)m_homeBuildCropData.oldSeedId;
		if (dnaTreeFruitDropIdList == null)
		{
			dnaTreeFruitDropIdList = new List<uint>();
		}
		dnaTreeFruitDropIdList.Clear();
		uint[] array = serverData.dnaFruitDropResult?.dropIds;
		if (array != null)
		{
			dnaTreeFruitDropIdList.AddRange(array);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[家园种植] 果树数据:\n" + $"|--地块guid:{m_homeBuildCropData.parent.guid}, " + $"oldSeedId:{oldSeedId}, seedId:{m_homeBuildCropData.seedId}, " + $"curStarLevelExp:{curStarLevelExp}, curWaterNum:{curWaterNum}\n");
		stringBuilder.Append($"|--curWaterNum:{curWaterNum}, maxWaterNum:{maxWaterNum}, lastWaterTime:{lastWaterTime}, 下次浇水时间:{lastWaterTime + m_homeBuildCropData.tdHomeSeeds.needWaterCycle.get_Item(0)}\n");
		stringBuilder.Append("|--dnaTreeFruitDropIdList: ");
		for (int i = 0; i < dnaTreeFruitDropIdList.Count; i++)
		{
			stringBuilder.Append($"{dnaTreeFruitDropIdList.get_Item(i)},");
		}
		TDHomeSeeds data = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(oldSeedId);
		if (data != null && data.nextLevelSeedId == m_homeBuildCropData.seedId)
		{
			AzurWorld.HomeMgr.Dispatch(EHomeEvents.CropTreeStarLevelUp, VarList.Get() < m_homeBuildCropData.parent.guid);
		}
	}

	public bool IsNeedWater()
	{
		if (m_homeBuildCropData.state != HomeCropState.GROW2)
		{
			return false;
		}
		List<int> needWaterCycle = m_homeBuildCropData.tdHomeSeeds.needWaterCycle;
		if (needWaterCycle == null || needWaterCycle.Count < 1)
		{
			return false;
		}
		if ((double)(lastWaterTime + needWaterCycle.get_Item(0)) >= TimeUtility.NowServer)
		{
			return false;
		}
		if (curWaterNum >= needWaterCycle.get_Item(1))
		{
			return false;
		}
		return true;
	}
}
