using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class StoreLotteryObtainPanelController : APanelController
{
	private MonoStoreLotteryObtainPanelController monoData;

	private const string AUDIO_KEY = "play_ui_reward";

	public float ClickMaskTime = 1f;

	private bool _isClickMask;

	private uint _timerId;

	protected override void OnOpen()
	{
		StoreLotteryObtainItemCommonParameterData storeLotteryObtainItemCommonParameterData = (StoreLotteryObtainItemCommonParameterData)Data;
		ShowReward(storeLotteryObtainItemCommonParameterData.rewardList, storeLotteryObtainItemCommonParameterData.convertList);
		AudioManager.Instance.PostVFXEvent("play_ui_reward");
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_isClickMask = true;
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
		{
			_isClickMask = false;
		}, ClickMaskTime);
	}

	protected override void OnClose()
	{
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		model.ClearStoreLotteryList();
		model.ResetQueuePopShowDiry();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	public void ShowReward(List<RewardData> rewardList, Dictionary<uint, long> convertList)
	{
		List<LotteryRewardData> list = new List<LotteryRewardData>();
		for (int num = rewardList.Count - 1; num >= 0; num--)
		{
			LotteryRewardData lotteryRewardData = new LotteryRewardData();
			RewardData rewardData = rewardList.get_Item(num);
			if (convertList.ContainsKey(rewardData.id) && convertList.get_Item(rewardData.id) > 0)
			{
				rewardData.showFx = true;
				convertList.get_Item(rewardData.id)--;
			}
			lotteryRewardData.rewardData = rewardData;
			lotteryRewardData.isConvert = false;
			lotteryRewardData.percentage = 0;
			list.Add(lotteryRewardData);
		}
		list.Reverse();
		monoData.scrollReward.UpdateScrollView(list);
	}

	private void OnBtnCloseClick()
	{
		if (!_isClickMask)
		{
			CloseUI();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoStoreLotteryObtainPanelController>();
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
