using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class SubscribeCellItem : AUIItemView
{
	private MonoSubscribeCellItem _monoData;

	private ModelSubscribe _modelSubscribe;

	private int _subscribeId;

	private bool _isOpen;

	private const long clickGap = 1000L;

	private long _clickTime;

	private const int _NoRefreshTime = 3;

	private uint _lastRefreshTime;

	private bool _isRefrshBySC = true;

	protected override void OnOpen()
	{
		base.OnOpen();
		_isOpen = true;
		_isRefrshBySC = true;
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoSubscribeCellItem>();
		}
		if (_modelSubscribe == null)
		{
			_modelSubscribe = ModelFacade4Lobby.GetModel<ModelSubscribe>();
		}
		if (_subscribeId > 0)
		{
			RefreshUI();
		}
		_monoData.btnGoto.onClick.AddListener(OnBtnGoto);
		_monoData.btnReceive.onClick.AddListener(OnBtnReceive);
		_monoData.goReceived.GetComponent<UIButton>().onClick.AddListener(OnBtnReceivedClick);
		Signals.Get<UpdateMediaSubscribeInfoSignal>().AddListener(OnUpdateMediaSubscribeInfoSignal);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_isOpen = false;
		if (_lastRefreshTime != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_lastRefreshTime);
			_lastRefreshTime = 0u;
		}
		_monoData.btnGoto.onClick.RemoveListener(OnBtnGoto);
		_monoData.btnReceive.onClick.RemoveListener(OnBtnReceive);
		_monoData.goReceived.GetComponent<UIButton>().onClick.RemoveListener(OnBtnReceivedClick);
		Signals.Get<UpdateMediaSubscribeInfoSignal>().RemoveListener(OnUpdateMediaSubscribeInfoSignal);
	}

	public void SetData(int taskId)
	{
		_subscribeId = taskId;
		RefreshUI();
	}

	private void RefreshUI()
	{
		if (!_isOpen)
		{
			return;
		}
		MediaSubscribe mediaSubscribe = PbConfigManager.GetTables().TbMediaSubscribe.Get(_subscribeId);
		_monoData.txtTitle.SetTBText(mediaSubscribe.Content);
		MEDIA_SUBSCRIBE_STATE state = _modelSubscribe.GetState(_subscribeId);
		UIUtils.SetActive(_monoData.btnGoto.gameObject, state == MEDIA_SUBSCRIBE_STATE.MssNone);
		UIUtils.SetActive(_monoData.btnReceive.gameObject, state == MEDIA_SUBSCRIBE_STATE.MssComplete);
		UIUtils.SetActive(_monoData.goReceived, state == MEDIA_SUBSCRIBE_STATE.MssReceive);
		_monoData.scrollItem.Clear();
		List<RewardData> list = new List<RewardData>();
		foreach (KeyValuePair<int, int> reward in mediaSubscribe.Rewards)
		{
			RewardData item = new RewardData((uint)reward.Key, reward.Value);
			item.isGet = state == MEDIA_SUBSCRIBE_STATE.MssReceive;
			list.Add(item);
		}
		_monoData.scrollItem.UpdateScrollView(list);
	}

	private void OnUpdateMediaSubscribeInfoSignal(int id)
	{
		if (_isRefrshBySC && id == _subscribeId)
		{
			RefreshUI();
		}
	}

	private void OnBtnGoto()
	{
		long serverTimeStamp = Util.GetServerTimeStamp();
		if (serverTimeStamp >= _clickTime + 1000)
		{
			_clickTime = serverTimeStamp;
			MediaSubscribe mediaSubscribe = PbConfigManager.GetTables().TbMediaSubscribe.Get(_subscribeId);
			_isRefrshBySC = false;
			if (_lastRefreshTime != 0)
			{
				MonoSingleton<TimerManager>.Instance.RemoveTimer(_lastRefreshTime);
			}
			_lastRefreshTime = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				_isRefrshBySC = true;
				RefreshUI();
				_lastRefreshTime = 0u;
			}, 3f);
			_modelSubscribe.Req_CompleteMediaSubscribe(_subscribeId);
			NavigateController.Instance.DoActivityNavigateByNavId(mediaSubscribe.Navigate);
		}
	}

	private void OnBtnReceive()
	{
		_modelSubscribe.Req_GetMediaSubscribeReward(_subscribeId);
	}

	private void OnBtnReceivedClick()
	{
		MediaSubscribe mediaSubscribe = PbConfigManager.GetTables().TbMediaSubscribe.Get(_subscribeId);
		NavigateController.Instance.DoActivityNavigateByNavId(mediaSubscribe.Navigate);
	}
}
