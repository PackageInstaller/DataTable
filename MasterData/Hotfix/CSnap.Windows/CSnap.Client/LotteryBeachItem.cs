#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LotteryBeachItem : LotteryItemBase
{
	private MonoLotteryBeachItem _monoData;

	private LotteryBeachConfirmItem _lotteryBeachConfirmItem;

	private AssetShowItem _assetShowItem;

	private bool _isInit;

	private List<LotteryRewardItem> _rewardItemList = new List<LotteryRewardItem>();

	private bool isOpen;

	private bool _isSkipSfx;

	private int _selIndex;

	private string _drawSfx = "Ani_LotteryBeachItem_PrizeDraw";

	private string _itemLightSfx = "Ani_LotteryRewardItem_Light";

	private string _itemSelectSfx = "Ani_LotteryRewardItem_Select";

	private string _itemOpenShow = "Ani_LotteryBeachItem_Show";

	private string _itemOpenidle = "Ani_LotteryBeachItem_idle";

	private const string BEACHITEMPATH = "LotteryBeachItem";

	private uint _rewardSFXShowTimer;

	private List<int> _remainingList = new List<int>();

	private float _jumpInterval = 0.1f;

	private float _prizeShowInterval = 1f;

	private int _winningNumber;

	private int _jumpCount = 15;

	private int _curJumpCount;

	protected override void OnOpen()
	{
		gameObject.name = "LotteryBeachItem";
		base.OnOpen();
		BindUI();
		uint userId = ModelFacade4All.GetModel<ModelPlayer>().UserData.userId;
		_isSkipSfx = PlayerPrefsManager.GetInt(string.Format("{0}{1}{2}", userId, "LotterySkipSFX", curLotteryID), 0) != 0;
		_monoData.toggleSkip.toggle.isOn = _isSkipSfx;
		_monoData.btnReward.onClick.AddListener(OnBtnRewardClick);
		_monoData.btnRewardPreView.onClick.AddListener(OnBtnRewardPreViewClick);
		_monoData.btnDesc.onClick.AddListener(OnBtnDescClick);
		_monoData.btnReset.onClick.AddListener(OnBtnResetClick);
		_monoData.toggleSkip.onValueChanged.AddListener(OnSkipToggleValueChanged);
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (_isInit)
		{
			_monoData.btnReward.onClick.RemoveListener(OnBtnRewardClick);
			_monoData.btnRewardPreView.onClick.RemoveListener(OnBtnRewardPreViewClick);
			_monoData.btnDesc.onClick.RemoveListener(OnBtnDescClick);
			_monoData.btnReset.onClick.RemoveListener(OnBtnResetClick);
			_monoData.toggleSkip.onValueChanged.RemoveListener(OnSkipToggleValueChanged);
		}
	}

	private void BindUI()
	{
		if (!_isInit)
		{
			_isInit = true;
			if (_monoData == null)
			{
				_monoData = GetComponent<MonoLotteryBeachItem>();
			}
			if (_lotteryBeachConfirmItem == null)
			{
				_lotteryBeachConfirmItem = _monoData.LotteryBeachConfirmItem.GetComponent<LotteryBeachConfirmItem>();
			}
			if (_assetShowItem == null)
			{
				_assetShowItem = _monoData.AssetShowItem.GetComponent<AssetShowItem>();
			}
			if (_rewardItemList.Count == 0)
			{
				_rewardItemList.Add(_monoData.transLotteryRewardItem1.GetComponent<LotteryRewardItem>());
				_rewardItemList.Add(_monoData.transLotteryRewardItem2.GetComponent<LotteryRewardItem>());
				_rewardItemList.Add(_monoData.transLotteryRewardItem3.GetComponent<LotteryRewardItem>());
				_rewardItemList.Add(_monoData.transLotteryRewardItem4.GetComponent<LotteryRewardItem>());
				_rewardItemList.Add(_monoData.transLotteryRewardItem5.GetComponent<LotteryRewardItem>());
				_rewardItemList.Add(_monoData.transLotteryRewardItem6.GetComponent<LotteryRewardItem>());
				_rewardItemList.Add(_monoData.transLotteryRewardItem7.GetComponent<LotteryRewardItem>());
				_rewardItemList.Add(_monoData.transLotteryRewardItem8.GetComponent<LotteryRewardItem>());
				_rewardItemList.Add(_monoData.transLotteryRewardItem9.GetComponent<LotteryRewardItem>());
				_rewardItemList.Add(_monoData.transLotteryRewardItem10.GetComponent<LotteryRewardItem>());
			}
		}
	}

	protected override void OnRefreshUI()
	{
		BindUI();
		if (!_isPassive)
		{
			GetComponent<Animation>().Play(_itemOpenShow);
		}
		else
		{
			GetComponent<Animation>().Play(_itemOpenidle);
		}
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		if (lotteryTable == null)
		{
			CSnapLogInstance.Error("!! 当前id配置不存在 id：" + curLotteryID);
			return;
		}
		UIUtils.SetImageLocalization(lotteryTable.ImageLocalization, _monoData.rawimgTitle);
		for (int i = 0; i < lotteryTable.RewardPool.Length; i++)
		{
			_ = lotteryTable.RewardPool[i];
			if (_rewardItemList.Count - 1 < i)
			{
				CSnapLogInstance.Error("奖励配置和UI数量对应不上了");
				break;
			}
			_rewardItemList.get_Item(i).SetData(curLotteryID, i);
			int index = i;
			_rewardItemList.get_Item(i).SetOnClick(() =>
			{
				RefreshInfo(index);
			});
		}
		RefeshRewardState();
		RefeshBtnState();
		RefreshInfo(lotteryTable.MainRewardID.get_Item(0));
	}

	protected override void OnRefreshTime()
	{
		RefreshTimeShow();
	}

	private void RefreshInfo(int index)
	{
		_selIndex = index;
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		if (lotteryTable.RewardPool.Length < index + 1)
		{
			CSnapLogInstance.Error($"配置和数量不一样，id:{curLotteryID}  index;{index}");
			return;
		}
		int[] obj = lotteryTable.RewardPool[index];
		int num = obj[0];
		_ = obj[1];
		_assetShowItem.SetDataByShop(num);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(num);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("TbItemsBase配置不存在" + num);
			return;
		}
		_monoData.txtRewardName.SetTBText(itemsBase.Name);
		switch (itemsBase.Type)
		{
		case 105:
			RefreshPerformanceBtn();
			break;
		case 106:
			RefreshPerformanceBtn();
			break;
		default:
			UIUtils.SetActive(_monoData.goGotoShow, flag: false);
			break;
		}
	}

	private void RefreshTimeShow()
	{
		long openLotteryRemainTimeMs = _modelLottery.GetOpenLotteryRemainTimeMs(curLotteryID);
		if (openLotteryRemainTimeMs > 0)
		{
			isOpen = true;
			_monoData.txtTime.SetText(UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(openLotteryRemainTimeMs)));
			return;
		}
		if (isOpen)
		{
			RefeshBtnState();
		}
		isOpen = false;
		_monoData.txtTime.SetTBText(12019);
	}

	private void RefeshRewardState()
	{
		for (int i = 0; i < _rewardItemList.Count; i++)
		{
			_rewardItemList.get_Item(i).SetState();
		}
	}

	private void RefeshBtnState()
	{
		int lotteryDataNum = _modelLottery.GetLotteryDataNum(curLotteryID);
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		UIUtils.SetActive(_lotteryBeachConfirmItem.gameObject, flag: false);
		UIUtils.SetActive(_monoData.btnReset.gameObject, flag: false);
		UIUtils.SetActive(_monoData.btnUnable.gameObject, flag: false);
		if (lotteryDataNum < lotteryTable.RewardPool.Length)
		{
			UIUtils.SetActive(_lotteryBeachConfirmItem.gameObject, flag: true);
			_lotteryBeachConfirmItem.SetData(curLotteryID);
		}
		else if (lotteryTable.Typ == 2)
		{
			UIUtils.SetActive(_monoData.btnReset.gameObject, flag: true);
		}
		else if (lotteryTable.Typ == 1)
		{
			UIUtils.SetActive(_monoData.btnUnable.gameObject, flag: true);
		}
	}

	private void RefreshPerformanceBtn()
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		if (lotteryTable.RewardPool.Length < _selIndex + 1)
		{
			UIUtils.SetActive(_monoData.btnRewardPreView.gameObject, flag: false);
			CSnapLogInstance.Error($"配置和数量不一样，id:{curLotteryID}  index;{_selIndex}");
		}
		else
		{
			int itemId = lotteryTable.RewardPool[_selIndex][0];
			UIUtils.SetActive(_monoData.btnRewardPreView.gameObject, ModelFacade4All.GetModel<ModelItem>().HasPerformaceListByItemId(itemId));
		}
	}

	private void OnBtnRewardPreViewClick()
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		if (lotteryTable.RewardPool.Length < _selIndex + 1)
		{
			CSnapLogInstance.Error($"配置和数量不一样，id:{curLotteryID}  index;{_selIndex}");
			return;
		}
		int itemId = lotteryTable.RewardPool[_selIndex][0];
		ModelFacade4All.GetModel<ModelItem>().PerformaceGotoShow(itemId);
	}

	private void OnBtnRewardClick()
	{
		LotteryMainParameterData lotteryMainParameterData = new LotteryMainParameterData(curLotteryID);
		lotteryMainParameterData.Param = 1;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("LotteryDescPanelController", lotteryMainParameterData);
	}

	private void OnBtnDescClick()
	{
		LotteryMainParameterData lotteryMainParameterData = new LotteryMainParameterData(curLotteryID);
		lotteryMainParameterData.Param = 0;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("LotteryDescPanelController", lotteryMainParameterData);
	}

	private void OnBtnResetClick()
	{
		MonoSingleton<UIViewManager>.Instance.ShowMessageBox(12017uL, 711uL, 0, () =>
		{
			_modelLottery.ReqResetLotteryTable(curLotteryID);
		}, null, null, null, 0uL);
	}

	private void OnSkipToggleValueChanged(bool v)
	{
		_isSkipSfx = v;
		uint userId = ModelFacade4All.GetModel<ModelPlayer>().UserData.userId;
		PlayerPrefsManager.SetInt(string.Format("{0}{1}{2}", userId, "LotterySkipSFX", curLotteryID), _isSkipSfx ? 1 : 0);
	}

	protected override void OnRewardShow(int index, List<int> indexList)
	{
		if (indexList.Count <= 0)
		{
			return;
		}
		if (indexList.Count > 1)
		{
			RewardShow(indexList);
			return;
		}
		_winningNumber = indexList.get_Item(0);
		if (_isSkipSfx)
		{
			RewardSFXShowEnd();
		}
		else
		{
			RewardSFXShowStart();
		}
	}

	private void RewardSFXShowStart()
	{
		_remainingList.Clear();
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		for (int i = 0; i < lotteryTable.RewardPool.Length; i++)
		{
			_ = lotteryTable.RewardPool[i];
			if (_rewardItemList.Count - 1 < i)
			{
				CSnapLogInstance.Error("奖励配置和UI数量对应不上了");
				break;
			}
			if (!_modelLottery.IsReceived(curLotteryID, i))
			{
				_remainingList.Add(i);
			}
		}
		_remainingList.Add(_winningNumber);
		if (_remainingList.Count == 1)
		{
			RewardSFXShowEnd();
			return;
		}
		_curJumpCount = 0;
		MonoSingleton<UIViewManager>.Instance.ShowUIMask();
		GetComponent<Animation>().Play(_drawSfx);
		RewardSFXShowing();
	}

	private void RewardSFXShowing()
	{
		if (_rewardSFXShowTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_rewardSFXShowTimer);
			_rewardSFXShowTimer = 0u;
		}
		if (_curJumpCount < _jumpCount)
		{
			_curJumpCount++;
			int index = UnityEngine.Random.Range(0, _remainingList.Count);
			_rewardItemList.get_Item(_remainingList.get_Item(index)).GetComponent<Animation>().Play(_itemLightSfx);
			_rewardSFXShowTimer = MonoSingleton<TimerManager>.Instance.AddTimer(RewardSFXShowing, _jumpInterval);
		}
		else
		{
			_rewardItemList.get_Item(_winningNumber).GetComponent<Animation>().Play(_itemSelectSfx);
			_rewardSFXShowTimer = MonoSingleton<TimerManager>.Instance.AddTimer(RewardSFXShowEnd, _prizeShowInterval);
		}
	}

	private void RewardSFXShowEnd()
	{
		MonoSingleton<UIViewManager>.Instance.HideUIMask();
		RefeshRewardState();
		RefeshBtnState();
		RewardShow(new List<int>(1) { _winningNumber });
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		if (lotteryTable.RewardPool.Length < _winningNumber + 1)
		{
			CSnapLogInstance.Error($"配置和数量不一样，id:{curLotteryID}  index;{_winningNumber}");
			return;
		}
		int[] array = lotteryTable.RewardPool[_winningNumber];
		RewardData item = new RewardData
		{
			id = (uint)array[0],
			count = array[1]
		};
		List<RewardData> list = new List<RewardData>();
		list.Add(item);
		ModelFacade4All.GetModel<ModelItem>().ShowRewardPopup(list);
	}

	private void RewardShow(List<int> _winningNumber)
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		if (lotteryTable != null)
		{
			List<RewardData> list = new List<RewardData>();
			for (int i = 0; i < _winningNumber.Count; i++)
			{
				int[] array = lotteryTable.RewardPool[_winningNumber.get_Item(i)];
				list.Add(new RewardData
				{
					id = (uint)array[0],
					count = array[1]
				});
			}
			ModelFacade4All.GetModel<ModelItem>().ShowRewardPopup(list);
		}
	}
}
