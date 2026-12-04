using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class LotteryObtainPanelController : APanelController
{
	private MonoLotteryObtainPanelController monoData;

	private bool canClickClose;

	private int _lotteryID;

	protected override void OnOpen()
	{
		if (Data != null)
		{
			LotteryRewardDrawParamData lotteryRewardDrawParamData = (LotteryRewardDrawParamData)Data;
			SetData(lotteryRewardDrawParamData.lotteryId, lotteryRewardDrawParamData.rewards);
		}
		AudioManager.Instance.PostVFXEvent("play_ui_reward");
		AudioManager.Instance.PostVFXEvent("play_ui_entertype_full");
		canClickClose = false;
		MonoSingleton<TimerManager>.Instance.AddTimer(() =>
		{
			canClickClose = true;
		}, 1f);
	}

	protected override void OnClose()
	{
		canClickClose = false;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	public void SetData(int lotteryId, List<int> rewardList)
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(lotteryId);
		List<int> list = new List<int>();
		_lotteryID = lotteryId;
		foreach (int reward in rewardList)
		{
			int item = lotteryTable.RewardPool[reward][0];
			list.Add(item);
		}
		if (list.Count == 0)
		{
			return;
		}
		List<bool> list2 = MarkRewards(list);
		List<LotteryRewardData> list3 = new List<LotteryRewardData>();
		for (int i = 0; i < rewardList.Count; i++)
		{
			RewardData rewardData = new RewardData((uint)lotteryTable.RewardPool[rewardList.get_Item(i)][0], lotteryTable.RewardPool[rewardList.get_Item(i)][1]);
			LotteryRewardData lotteryRewardData = new LotteryRewardData();
			lotteryRewardData.rewardData = rewardData;
			lotteryRewardData.isConvert = !list2.get_Item(i);
			if (rewardData.count > 1)
			{
				lotteryRewardData.isConvert = false;
			}
			list3.Add(lotteryRewardData);
		}
		monoData.scrollReward.UpdateScrollView(list3);
	}

	public List<bool> MarkRewards(List<int> rewardList)
	{
		List<bool> list = new List<bool>();
		if (rewardList == null || rewardList.Count == 0)
		{
			return list;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int reward in rewardList)
		{
			if (!dictionary.ContainsKey(reward))
			{
				dictionary.set_Item(reward, 1);
			}
			else
			{
				dictionary.get_Item(reward)++;
			}
		}
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		foreach (int reward2 in rewardList)
		{
			if (!dictionary2.ContainsKey(reward2))
			{
				dictionary2.set_Item(reward2, 0);
			}
			int num = dictionary.get_Item(reward2);
			int itemIsConvert = ModelFacade4Lobby.GetModel<ModelLottery>().GetItemIsConvert(reward2);
			int num2 = num - itemIsConvert;
			if (num2 < 0)
			{
				num2 = 0;
			}
			bool item = dictionary2.get_Item(reward2) < num2;
			list.Add(item);
			dictionary2.get_Item(reward2)++;
		}
		return list;
	}

	private void OnBtnCloseClick()
	{
		if (canClickClose)
		{
			Close();
			ModelFacade4Lobby.GetModel<ModelLottery>().SetPlayShow(show: false);
			if (!ModelFacade4Lobby.GetModel<ModelLottery>().CheckHasRewardShow(_lotteryID, isSkipanim: true))
			{
				ModelFacade4All.GetModel<ModelItem>().ClearAllCache();
				ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: false, ITEM_POPSHOW_REASON.Lottery);
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryObtainPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
	}
}
