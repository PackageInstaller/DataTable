#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using cfg.common;

namespace CSnap.Client;

public class StoreLotteryRewardPreviewPanelController : APanelController
{
	private enum LanguageID
	{
		GrandPrize = 8232,
		SecondPrize = 190033,
		ThirdPrize = 190034
	}

	private MonoStoreLotteryRewardPreviewPanelController monoData;

	private int _id;

	protected override void OnOpen()
	{
		if (Data != null)
		{
			StoreLotteryParamData storeLotteryParamData = Data as StoreLotteryParamData;
			_id = storeLotteryParamData.id;
		}
		GachaBox gachaBox = PbConfigManager.GetTables().TbGachaBox.Get(_id);
		if (gachaBox == null)
		{
			CSnapLogInstance.Error("tbGachaBox配置不存在" + _id);
			return;
		}
		List<LotteryRewardData> list = new List<LotteryRewardData>();
		List<LotteryRewardData> list2 = new List<LotteryRewardData>();
		List<LotteryRewardData> list3 = new List<LotteryRewardData>();
		for (int i = 0; i < gachaBox.RewardPool.Length; i++)
		{
			int key = gachaBox.RewardPool[i][0];
			LotteryRewardData lotteryRewardData = new LotteryRewardData();
			lotteryRewardData.rewardData = new RewardData((uint)gachaBox.RewardPool[i][0], gachaBox.RewardPool[i][1]);
			lotteryRewardData.isConvert = true;
			lotteryRewardData.percentage = gachaBox.RewardPool[i][2];
			if (gachaBox.MainReward.Contains(i))
			{
				list.Add(lotteryRewardData);
				continue;
			}
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(key);
			if (itemsBase == null)
			{
				CSnapLogInstance.Error("tbItemsBase配置不存在" + _id);
			}
			else if (itemsBase.Quality >= 4)
			{
				list2.Add(lotteryRewardData);
			}
			else
			{
				list3.Add(lotteryRewardData);
			}
		}
		monoData.listReward.IdleAll();
		if (list.Count > 0)
		{
			StoreLotteryRewardQualityItem component = monoData.listReward.AddListItem().GetComponent<StoreLotteryRewardQualityItem>();
			component.SetTitle(Util.EnumValue(LanguageID.GrandPrize));
			component.SetRewardList(list);
		}
		if (list2.Count > 0)
		{
			StoreLotteryRewardQualityItem component2 = monoData.listReward.AddListItem().GetComponent<StoreLotteryRewardQualityItem>();
			component2.SetTitle(Util.EnumValue(LanguageID.SecondPrize));
			component2.SetRewardList(list2);
		}
		if (list3.Count > 0)
		{
			StoreLotteryRewardQualityItem component3 = monoData.listReward.AddListItem().GetComponent<StoreLotteryRewardQualityItem>();
			component3.SetTitle(Util.EnumValue(LanguageID.ThirdPrize));
			component3.SetRewardList(list3);
		}
	}

	protected override void OnClose()
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoStoreLotteryRewardPreviewPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
