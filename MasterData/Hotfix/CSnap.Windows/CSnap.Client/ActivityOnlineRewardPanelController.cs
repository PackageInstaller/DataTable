using System.Collections.Generic;
using CSnap.Core;
using Google.Protobuf.Collections;
using Model;
using ProtoObject;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class ActivityOnlineRewardPanelController : ActivityPanelBase
{
	private MonoActivityOnlineRewardPanelController monoData;

	private List<ActivityOnlineRewardItem> _rewardItems;

	private List<Image> _rhombusProgressBar;

	private ModelActOnlineReward _modelActOnlineReward;

	private new int _actId;

	private List<OnlineReward> _actORTBInfo;

	private OnlineRewardInfo _actORInfo;

	private ActivityTable _actUIInfo;

	private uint _timerId;

	private long _accumulateTime;

	private List<int> timeSegments = new List<int>(6);

	private float[] progressPositions = new float[6] { 56f, 350f, 623f, 898f, 1173f, 1450f };

	private float totalWidth = 1450f;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		if (_modelActOnlineReward == null)
		{
			_modelActOnlineReward = ModelFacade4Lobby.GetModel<ModelActOnlineReward>();
		}
		if (_rewardItems == null)
		{
			_rewardItems = new List<ActivityOnlineRewardItem>
			{
				monoData.transActivityOnlineRewardItem1.GetComponent<ActivityOnlineRewardItem>(),
				monoData.transActivityOnlineRewardItem2.GetComponent<ActivityOnlineRewardItem>(),
				monoData.transActivityOnlineRewardItem3.GetComponent<ActivityOnlineRewardItem>(),
				monoData.transActivityOnlineRewardItem4.GetComponent<ActivityOnlineRewardItem>(),
				monoData.transActivityOnlineRewardItem5.GetComponent<ActivityOnlineRewardItem>(),
				monoData.transActivityOnlineRewardItem6.GetComponent<ActivityOnlineRewardItem>()
			};
		}
		if (_rhombusProgressBar == null)
		{
			_rhombusProgressBar = new List<Image> { monoData.imgStage1, monoData.imgStage2, monoData.imgStage3, monoData.imgStage4, monoData.imgStage5, monoData.imgStage6 };
		}
		if (Data != null)
		{
			ActivityParamData activityParamData = (ActivityParamData)Data;
			_actId = activityParamData.actId;
		}
		RefreshUI();
		Signals.Get<UpdateActOnlineRewardInfoSignal>().AddListener(OnUpdatActOnlineRewardInfoSignal);
		Signals.Get<UpdateActGainOnlineRewardSignal>().AddListener(OnUpdateActGainOnlineRewardSignal);
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
	}

	protected override void OnClose()
	{
		Signals.Get<UpdateActOnlineRewardInfoSignal>().RemoveListener(OnUpdatActOnlineRewardInfoSignal);
		Signals.Get<UpdateActGainOnlineRewardSignal>().RemoveListener(OnUpdateActGainOnlineRewardSignal);
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	protected override void __RefreshId(int id)
	{
		_actId = id;
		RefreshUI();
	}

	private void RefreshUI()
	{
		_actUIInfo = _modelActivity.GetActTableInfo(_actId);
		if (_actUIInfo == null)
		{
			return;
		}
		_modelActOnlineReward.TryGetonlineRewardInfo(_actId, out _actORInfo);
		if (_actORInfo == null)
		{
			return;
		}
		_modelActOnlineReward.TryGetonlineRewardTBInfo(_actId, out _actORTBInfo);
		if (_actORTBInfo != null)
		{
			timeSegments.Clear();
			for (int i = 0; i < _actORTBInfo.Count; i++)
			{
				OnlineReward onlineReward = _actORTBInfo.get_Item(i);
				timeSegments.Add(onlineReward.Time * 60);
			}
			monoData.txtTitle.SetTBText(_actUIInfo.TitleId);
			monoData.txtSubTitle.SetTBText(_actUIInfo.SubTitleId);
			RefreshItem();
		}
	}

	private void RefreshItem()
	{
		for (int i = 0; i < _actORTBInfo.Count && _rewardItems.Count > i && _actORTBInfo.Count > i; i++)
		{
			_rewardItems.get_Item(i).InitItem(_actId, i);
			_rewardItems.get_Item(i).RefreshUI();
		}
	}

	private void OnUpdatActOnlineRewardInfoSignal(int actId)
	{
		if (actId == _actId)
		{
			RefreshUI();
		}
	}

	private void OnUpdateActGainOnlineRewardSignal(int actId, RepeatedField<int> _)
	{
		if (actId == _actId)
		{
			RefreshUI();
		}
	}

	private void OnRefreshTime()
	{
		string text = string.Format(UIUtils.GetLanguageText(70070), _modelActivity.GetActRemainingTimeStr(_actId, withOutDesc: true));
		monoData.txtTime.SetText(text);
		if (_actORInfo == null)
		{
			return;
		}
		long num = Util.GetServerTimeStampMs() - _actORInfo.BeginTime;
		_accumulateTime = _actORInfo.AccumulateTime + num;
		for (int i = 0; i < _actORTBInfo.Count; i++)
		{
			if (_rewardItems.Count <= i || _actORTBInfo.Count <= i)
			{
				return;
			}
			_rewardItems.get_Item(i).InitItem(_actId, i);
			_rewardItems.get_Item(i).RefreshState(_accumulateTime);
		}
		RefreshProgressBarUI();
	}

	private void RefreshProgressBarUI()
	{
		float num = (float)_accumulateTime / 1000f;
		switch (GetTimeSegment(num))
		{
		case 0:
		{
			float fillAmount = num / (float)timeSegments.get_Item(0) * progressPositions[0] / totalWidth;
			monoData.imgProgressValue.fillAmount = fillAmount;
			RefreshRhombusProgressBarUI(0);
			break;
		}
		case 1:
		{
			float fillAmount = ((num - (float)timeSegments.get_Item(0)) / (float)(timeSegments.get_Item(1) - timeSegments.get_Item(0)) * (progressPositions[1] - progressPositions[0]) + progressPositions[0]) / totalWidth;
			monoData.imgProgressValue.fillAmount = fillAmount;
			RefreshRhombusProgressBarUI(1);
			break;
		}
		case 2:
		{
			float fillAmount = ((num - (float)timeSegments.get_Item(1)) / (float)(timeSegments.get_Item(2) - timeSegments.get_Item(1)) * (progressPositions[2] - progressPositions[1]) + progressPositions[1]) / totalWidth;
			monoData.imgProgressValue.fillAmount = fillAmount;
			RefreshRhombusProgressBarUI(2);
			break;
		}
		case 3:
		{
			float fillAmount = ((num - (float)timeSegments.get_Item(2)) / (float)(timeSegments.get_Item(3) - timeSegments.get_Item(2)) * (progressPositions[3] - progressPositions[2]) + progressPositions[2]) / totalWidth;
			monoData.imgProgressValue.fillAmount = fillAmount;
			RefreshRhombusProgressBarUI(3);
			break;
		}
		case 4:
		{
			float fillAmount = ((num - (float)timeSegments.get_Item(3)) / (float)(timeSegments.get_Item(4) - timeSegments.get_Item(3)) * (progressPositions[4] - progressPositions[3]) + progressPositions[3]) / totalWidth;
			monoData.imgProgressValue.fillAmount = fillAmount;
			RefreshRhombusProgressBarUI(4);
			break;
		}
		case 5:
		{
			float fillAmount = ((num - (float)timeSegments.get_Item(4)) / (float)(timeSegments.get_Item(5) - timeSegments.get_Item(4)) * (progressPositions[5] - progressPositions[4]) + progressPositions[4]) / totalWidth;
			monoData.imgProgressValue.fillAmount = fillAmount;
			RefreshRhombusProgressBarUI(5);
			break;
		}
		default:
			monoData.imgProgressValue.fillAmount = 1f;
			RefreshRhombusProgressBarUI(6);
			break;
		}
	}

	private void RefreshRhombusProgressBarUI(int progress)
	{
		for (int i = 0; i < _rhombusProgressBar.Count; i++)
		{
			if (progress > i)
			{
				_rhombusProgressBar.get_Item(i).gameObject.SetActive(value: true);
			}
			else
			{
				_rhombusProgressBar.get_Item(i).gameObject.SetActive(value: false);
			}
		}
	}

	private int GetTimeSegment(float timeSeconds)
	{
		for (int i = 0; i < timeSegments.Count; i++)
		{
			if (timeSeconds < (float)timeSegments.get_Item(i))
			{
				return i;
			}
		}
		return timeSegments.Count;
	}

	private void OnBtnHintClick()
	{
		_modelActivity.ShowActivityHintWindow(_actId);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoActivityOnlineRewardPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnHint.onClick.AddListener(OnBtnHintClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnHint.onClick.RemoveListener(OnBtnHintClick);
	}
}
