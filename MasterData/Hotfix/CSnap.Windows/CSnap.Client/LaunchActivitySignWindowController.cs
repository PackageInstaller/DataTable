using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LaunchActivitySignWindowController : ActivityWindowBase
{
	private enum LanguageID
	{
		dayDesc = 8499
	}

	private MonoLaunchActivitySignWindowController monoData;

	private ModelActivitySign _modelActivitySign;

	private LaunchActivitySignSpecialItem _previewItem;

	private int _actId;

	private List<int> _signList = new List<int>();

	private uint _timerId;

	private int _grandPrizeId;

	private List<int> _rewardKeyFrame = new List<int>();

	private const float _cellWidth = 204f;

	private float _scrWidth;

	private float _scrollCellNum;

	private int _lastPreviewIndex;

	private int _closePreviewIndex;

	private int _nextPreviewIndex;

	private RectTransform _scrContent;

	protected override void OnOpen()
	{
		base.OnOpen();
		AudioManager.Instance.PostVFXEvent("play_ui_openingceremony_signin_open");
		if (_modelActivitySign == null)
		{
			_modelActivitySign = ModelFacade4Lobby.GetModel<ModelActivitySign>();
		}
		if (_previewItem == null)
		{
			_previewItem = monoData.LaunchActivitySignSpecialItem.GetComponent<LaunchActivitySignSpecialItem>();
		}
		_nextPreviewIndex = 0;
		if (Data != null)
		{
			ActivityParamData activityParamData = (ActivityParamData)Data;
			List<int> fatherAndChildByPlay = _modelActivity.GetFatherAndChildByPlay(activityParamData.actId, ActivityPlay.Sign);
			if (fatherAndChildByPlay.Count > 0)
			{
				_actId = fatherAndChildByPlay.get_Item(0);
			}
			else
			{
				_actId = 0;
			}
		}
		monoData.scrollItem.InitScrollView();
		RectTransform component = monoData.scrollItem.GetComponent<RectTransform>();
		_scrWidth = component.rect.width;
		_scrContent = monoData.scrollItem.GetComponent<ScrollView>().content;
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimer, 0f, -1, 1f);
		monoData.scrollItem.GetComponent<ScrollView>().onValueChanged.AddListener(OnScrollViewChange);
		if (_actId != 0)
		{
			RefreshShowItem();
			RefreshUI();
			monoData.ComTitleBar.SetTitle(8510);
			monoData.ComTitleBar.SetFuncDesId(95);
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		monoData.scrollItem.GetComponent<ScrollView>().onValueChanged.RemoveListener(OnScrollViewChange);
	}

	protected override void __RefreshId(int id, int param)
	{
		if (_actId == id)
		{
			RefreshUI();
		}
	}

	private void RefreshUI()
	{
		_rewardKeyFrame.Clear();
		_rewardKeyFrame.Add(0);
		if (_modelActivitySign.TryGetSignTBInfo(_actId, out _signList))
		{
			int num = -1;
			for (int i = 0; i < _signList.Count; i++)
			{
				SignIn signIn = PbConfigManager.GetTables().TbSignIn.Get(_signList.get_Item(i));
				if (signIn.Type >= 2)
				{
					_rewardKeyFrame.Add(i);
				}
				if (num < 0 && _modelActivitySign.TryGetSignInfo(signIn.Activity, out var info) && !info.RewardSignDays.Contains(signIn.Days))
				{
					num = i;
				}
			}
			_closePreviewIndex = _rewardKeyFrame.get_Item(_rewardKeyFrame.Count - 1) - 1;
			monoData.scrollItem.UpdateScrollView(_signList.GetRange(0, _signList.Count));
			num = math.max(0, num);
			monoData.scrollItem.ScrollTo(num);
			OnScrollViewChange(Vector2.zero);
			Signals.Get<ActivitySignDataRefreshSignal>().Dispatch();
		}
		else
		{
			monoData.scrollItem.Clear();
		}
	}

	private void RefreshShowItem()
	{
		_grandPrizeId = 0;
		if (!_modelActivitySign.TryGetSignTBInfo(_actId, out _signList))
		{
			return;
		}
		SignIn signIn = null;
		for (int i = 0; i < _signList.Count; i++)
		{
			SignIn signIn2 = PbConfigManager.GetTables().TbSignIn.Get(_signList.get_Item(i));
			if (signIn2.Type > 2)
			{
				signIn = signIn2;
				break;
			}
		}
		if (signIn == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> reward in signIn.Rewards)
		{
			_grandPrizeId = reward.Key;
		}
		if (_grandPrizeId != 0)
		{
			int type = PbConfigManager.GetTables().TbItemsBase.Get(_grandPrizeId).Type;
			bool active = type == 105 || type == 106;
			monoData.btnRewardCheck.gameObject.SetActive(active);
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_grandPrizeId);
			monoData.txtName.SetTBText(itemsBase.Name);
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.dayDesc), out var value);
			monoData.txtReward.SetText(string.Format(value, signIn.Days));
		}
	}

	private void OnTimer()
	{
		monoData.txtTime.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
	}

	private void OnBtnInfoClick()
	{
		_modelActivity.ShowActivityHintWindow(_actId);
	}

	private void OnBtnRewardCheckClick()
	{
		ModelFacade4All.GetModel<ModelItem>().PerformaceGotoShow(_grandPrizeId);
	}

	private void OnScrollViewChange(Vector2 _)
	{
		float x = _scrContent.localPosition.x;
		float num = _scrWidth - x - monoData.scrollItem.spacing.x;
		_scrollCellNum = num / 204f;
		float num2 = 0.4f;
		_scrollCellNum -= num2;
		if (_scrollCellNum > (float)(_closePreviewIndex + 1))
		{
			UIUtils.SetActive(_previewItem.gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(_previewItem.gameObject, flag: true);
		if (_scrollCellNum > (float)(_nextPreviewIndex + 1))
		{
			RefreshPreviewReward();
		}
		else if (_scrollCellNum < (float)(_lastPreviewIndex + 1))
		{
			RefreshPreviewReward();
		}
	}

	private void RefreshPreviewReward()
	{
		bool flag = false;
		for (int i = 0; i < _rewardKeyFrame.Count; i++)
		{
			if ((float)(_rewardKeyFrame.get_Item(i) + 1) > _scrollCellNum)
			{
				_lastPreviewIndex = _rewardKeyFrame.get_Item(i - 1);
				_nextPreviewIndex = _rewardKeyFrame.get_Item(i);
				flag = true;
				break;
			}
		}
		if (flag && _signList.Count > 0)
		{
			UIUtils.SetActive(_previewItem.gameObject, flag: true);
			int data = _signList.get_Item(_nextPreviewIndex);
			_previewItem.SetData(data);
		}
		else
		{
			UIUtils.SetActive(_previewItem.gameObject, flag: false);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLaunchActivitySignWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnInfo.onClick.AddListener(OnBtnInfoClick);
		monoData.btnRewardCheck.onClick.AddListener(OnBtnRewardCheckClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnInfo.onClick.RemoveListener(OnBtnInfoClick);
		monoData.btnRewardCheck.onClick.RemoveListener(OnBtnRewardCheckClick);
	}
}
