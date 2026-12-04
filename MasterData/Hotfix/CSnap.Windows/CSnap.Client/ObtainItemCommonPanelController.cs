using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class ObtainItemCommonPanelController : APanelController
{
	private const string AUDIO_KEY = "play_ui_reward";

	private MonoObtainItemCommonPanelController _monoData;

	public float ClickMaskTime = 1f;

	private bool _isClickMask;

	private uint _timerId;

	private List<RewardData> _rewardList = new List<RewardData>();

	protected override void OnOpen()
	{
		UIObtainItemCommonParameterData uIObtainItemCommonParameterData = (UIObtainItemCommonParameterData)Data;
		ShowReward(uIObtainItemCommonParameterData.rewardList);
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
		Signals.Get<ObtainItemPopShowRefreshList>().AddListener(OnObtainItemPopShowRefreshList);
	}

	protected override void OnClose()
	{
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		model.ClearShowCacheItemList();
		model.ResetQueuePopShowDiry();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		Signals.Get<ObtainItemPopShowRefreshList>().RemoveListener(OnObtainItemPopShowRefreshList);
	}

	public void ShowReward(List<RewardData> rewardList)
	{
		_rewardList.Clear();
		foreach (RewardData reward in rewardList)
		{
			RewardData current = reward;
			current.showFx = true;
			_rewardList.Add(current);
		}
		_rewardList.Sort(UIUtils.CommonRewardItemSort);
		_monoData.scrollReward.UpdateScrollView(_rewardList);
	}

	public void OnObtainItemPopShowRefreshList(List<RewardData> rewardList)
	{
		ShowReward(rewardList);
	}

	private void OnBtnBgClick()
	{
		if (!_isClickMask)
		{
			CloseUI();
		}
	}

	protected override void AddMonoData()
	{
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoObtainItemCommonPanelController>();
		}
	}

	protected override void AddListeners()
	{
		_monoData.btnClose.onClick.AddListener(OnBtnBgClick);
	}

	protected override void RemoveListeners()
	{
		_monoData.btnClose.onClick.RemoveListener(OnBtnBgClick);
	}
}
