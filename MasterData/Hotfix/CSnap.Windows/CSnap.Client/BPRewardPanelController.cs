#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BPRewardPanelController : APanelController
{
	private MonoBPRewardPanelController monoData;

	private ModelActivity _modelActivity;

	private ModelBP _modelBP;

	private ModelShop _modelShop;

	private int _actId;

	private ActivityTable _activityTable;

	private ActivityBpInfos _bpData;

	private uint _timerId;

	private int[] _itemSlots = new int[3];

	private float _scrWidth;

	private float _scrollCellNum;

	private int _lastPreviewIndex;

	private int _nextPreviewIndex;

	private int _closePreviewIndex;

	private List<int> _cellWidth = new List<int>(50);

	private int _cellGap = 10;

	private RectTransform _scrContent;

	private List<BPRewardCellData> _rewardList;

	private List<int> _rewardKeyFrame = new List<int>();

	private ComItem _normalRewad;

	private ComItem _HighRewad1;

	private ComItem _HighRewad2;

	private RewardData _curNormalRewardData;

	private RewardData _curHighRewardData;

	private BPLeftPreviewRewardItem _bpLeftPreviewRewardItem;

	protected override void OnOpen()
	{
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		if (_modelBP == null)
		{
			_modelBP = ModelFacade4Lobby.GetModel<ModelBP>();
		}
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (_bpLeftPreviewRewardItem == null)
		{
			_bpLeftPreviewRewardItem = monoData.BPLeftPreviewRewardItem.GetComponent<BPLeftPreviewRewardItem>();
		}
		if (Data != null)
		{
			ActivityParamData activityParamData = Data as ActivityParamData;
			_actId = activityParamData.actId;
		}
		_bpData = _modelBP.GetBPData(_actId);
		ACTIVITY_STATE actState = _modelActivity.GetActState(_actId);
		if (actState != ACTIVITY_STATE.Closed && actState != ACTIVITY_STATE.NotStart)
		{
			_activityTable = _modelActivity.GetActTableInfo(_actId);
			_lastPreviewIndex = 0;
			_nextPreviewIndex = 0;
			_normalRewad = monoData.transNormalComItem.GetComponent<ComItem>();
			_HighRewad1 = monoData.transHighComItem1.GetComponent<ComItem>();
			_HighRewad2 = monoData.transHighComItem2.GetComponent<ComItem>();
			RectTransform component = monoData.scrollRewardList.GetComponent<RectTransform>();
			_scrWidth = component.rect.width;
			_scrContent = monoData.scrollRewardList.GetComponent<ScrollView>().content;
			monoData.scrollRewardList.SetItemSizeFunc(CalcuRewardRect);
			RefreshAll();
			OnScrollViewChange(Vector2.zero);
			monoData.scrollRewardList.GetComponent<ScrollView>().onValueChanged.AddListener(OnScrollViewChange);
			Signals.Get<BPLevelChange>().AddListener(OnLevelChange);
			Signals.Get<BPRewardChange>().AddListener(OnRewardChange);
			if (_timerId != 0)
			{
				MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
				_timerId = 0u;
			}
			_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
			monoData.btnInfo.onClick.AddListener(OnBtnInfoClick);
			_normalRewad.SetClickItemAction(() =>
			{
				OnClickItem(0);
			});
			_HighRewad1.SetClickItemAction(() =>
			{
				OnClickItem(1);
			});
			_HighRewad2.SetClickItemAction(() =>
			{
				OnClickItem(2);
			});
		}
	}

	protected override void OnReset()
	{
		_bpLeftPreviewRewardItem.SetData(_actId, BPLeftPreviewRewardItem.UIStyle.Main);
	}

	protected override void OnClose()
	{
		monoData.scrollRewardList.GetComponent<ScrollView>().onValueChanged.RemoveListener(OnScrollViewChange);
		Signals.Get<BPLevelChange>().RemoveListener(OnLevelChange);
		Signals.Get<BPRewardChange>().RemoveListener(OnRewardChange);
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		monoData.btnInfo.onClick.RemoveListener(OnBtnInfoClick);
	}

	private void OnRefreshTime()
	{
		RefreshTime();
	}

	private void OnLevelChange(BPExpRefreshData data)
	{
		RefreshExp();
		RefreshRewardList(isInit: false);
		RefreshBtn();
		RefreshPreviewItem();
		RefreshState();
	}

	private void OnRewardChange(int id)
	{
		if (id == _bpData.ActivityId)
		{
			RefreshRewardList(isInit: false);
			RefreshPreviewItem();
			RefreshBtn();
			RefreshPreviewItem();
			RefreshState();
		}
	}

	private void OnScrollViewChange(Vector2 vector)
	{
		float x = _scrContent.localPosition.x;
		float remainingWidth = _scrWidth - x;
		_scrollCellNum = _cellWidth.TakeWhile((int cellWidth) => remainingWidth > 0f).Select((int cellWidth) =>
		{
			int num = cellWidth + _cellGap;
			if (!(remainingWidth >= (float)num))
			{
				float result = remainingWidth / (float)num;
				remainingWidth = 0f;
				return result;
			}
			remainingWidth -= num;
			return 1f;
		}).Sum();
		if (_scrollCellNum > (float)(_closePreviewIndex + 1))
		{
			UIUtils.SetActive(monoData.goRewardDisplay.gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(monoData.goRewardDisplay.gameObject, flag: true);
		if (_scrollCellNum > (float)(_nextPreviewIndex + 1))
		{
			RefreshPreviewReward();
		}
		else if (_scrollCellNum < (float)(_lastPreviewIndex + 1))
		{
			RefreshPreviewReward();
		}
	}

	private void RefreshAll()
	{
		RefreshBPInfo();
		RefreshExp();
		RefreshRewardList(isInit: true);
		RefreshBtn();
	}

	private void RefreshBPInfo()
	{
		monoData.txtBpName.SetTBText(_activityTable.TitleId);
	}

	private void RefreshExp()
	{
		BPLevel bPLevelConfig = _modelBP.GetBPLevelConfig(_actId);
		if (bPLevelConfig != null)
		{
			int needExp = bPLevelConfig.NeedExp;
			int levelUplimit = bPLevelConfig.LevelUplimit;
			int exp = _bpData.Exp;
			monoData.txtLv.text = IntToStringCache.ToStringCached(_bpData.Level);
			if (_bpData.Level >= levelUplimit)
			{
				monoData.txtExpNum.SetText(858uL);
				monoData.imgProgress.GetComponent<UIImageSlider>().Value = 1f;
			}
			else
			{
				monoData.txtExpNum.text = IntToStringCache.ToStringCached(exp) + "/" + IntToStringCache.ToStringCached(needExp);
				monoData.imgProgress.GetComponent<UIImageSlider>().Value = (float)exp / (float)needExp;
			}
			UIUtils.SetActive(monoData.btnBuyLv.gameObject, _bpData.Level < levelUplimit);
		}
	}

	private void RefreshTime()
	{
		monoData.txtTime.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
	}

	private void RefreshBtn()
	{
		int activityShopId = _modelShop.GetActivityShopId(_actId, ShopUIStyle.Bp);
		if (!_modelShop.TryGetShopData(activityShopId, out var _) || !_modelShop.TryGetProductList(activityShopId, out var data2))
		{
			return;
		}
		if (data2.Count != 3)
		{
			CSnapLogInstance.Error("bp商店配置错误 商品数量必须为" + 3);
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 9;
		for (int i = 0; i < data2.Count; i++)
		{
			ProductList productList = PbConfigManager.GetTables().TbProductList.Get(data2.get_Item(i));
			bool flag = true;
			foreach (KeyValuePair<int, int> item in productList.ItemId)
			{
				if (item.Key == num4 && productList.ItemId.Count == 1)
				{
					num = data2.get_Item(i);
					flag = false;
					break;
				}
				if (item.Key == num4 && productList.ItemId.Count > 1)
				{
					num2 = data2.get_Item(i);
					flag = false;
					break;
				}
			}
			if (flag)
			{
				num3 = data2.get_Item(i);
			}
		}
		if (num == 0 || num2 == 0 || num3 == 0)
		{
			CSnapLogInstance.Error("bp商店配置错误 没有找到对应商品");
		}
		else
		{
			if (!_modelShop.TryGetProductData(num2, out var data3))
			{
				return;
			}
			if (data3.Times != 0)
			{
				UIUtils.SetActive(monoData.goDeluxeBtn, flag: false);
			}
			else
			{
				if (!_modelShop.TryGetProductData(num, out data3))
				{
					return;
				}
				if (data3.Times == 0)
				{
					monoData.txtDeluxeBtn.SetTBText(428);
					UIUtils.SetActive(monoData.goDeluxeBtn, flag: true);
				}
				else if (_modelShop.TryGetProductData(num3, out data3))
				{
					if (data3.Times == 0)
					{
						monoData.txtDeluxeBtn.SetTBText(8015);
						UIUtils.SetActive(monoData.goDeluxeBtn, flag: true);
					}
					else
					{
						UIUtils.SetActive(monoData.goDeluxeBtn, flag: false);
					}
				}
			}
		}
	}

	private void RefreshRewardList(bool isInit)
	{
		UIUtils.SetActive(monoData.goImgLock, _bpData.BpInfos.Count < 2 || !_bpData.BpInfos.get_Item(1).Own);
		if (isInit)
		{
			_rewardKeyFrame.Clear();
			_rewardList = _modelBP.GetBPRewardGroup(_actId);
			_rewardKeyFrame.Add(0);
			if (_rewardList.Count > 0 && _rewardList.get_Item(0).bpIds.Count > 0)
			{
				for (int i = 0; i < _rewardList.Count; i++)
				{
					if (PbConfigManager.GetTables().TbBPReward.Get(_rewardList.get_Item(i).bpIds.get_Item(0), _rewardList.get_Item(i).level).Type > 1)
					{
						_rewardKeyFrame.Add(i);
					}
				}
			}
			_closePreviewIndex = _rewardKeyFrame.get_Item(_rewardKeyFrame.Count - 1) - 1;
			InitRewardWidthList();
			monoData.scrollRewardList.UpdateScrollView(_rewardList);
		}
		else
		{
			monoData.scrollRewardList.UpdateData();
		}
		int num = _modelBP.FindNextBPRewardCanReceive(_actId);
		if (num > -1)
		{
			monoData.scrollRewardList.ScrollTo(num);
			return;
		}
		int num2 = _modelBP.FindNextBPRewardLevelIndex(_actId);
		if (num2 > -1)
		{
			monoData.scrollRewardList.ScrollTo(num2);
		}
	}

	private void InitRewardWidthList()
	{
		_cellWidth.Clear();
		for (int i = 0; i < _rewardList.Count; i++)
		{
			BPRewardCellData bPRewardCellData = _rewardList.get_Item(i);
			if (bPRewardCellData.bpIds.Count > 1 && PbConfigManager.GetTables().TbBPReward.Get(bPRewardCellData.bpIds.get_Item(1), bPRewardCellData.level).Reward.Count > 1)
			{
				_cellWidth.Add(314);
			}
			else
			{
				_cellWidth.Add(182);
			}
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
		if (flag && _rewardKeyFrame.Count > 0)
		{
			UIUtils.SetActive(monoData.goRewardDisplay, flag: true);
			BPRewardCellData bPRewardCellData = _rewardList.get_Item(_nextPreviewIndex);
			BPReward bPReward = PbConfigManager.GetTables().TbBPReward.Get(bPRewardCellData.bpIds.get_Item(0), bPRewardCellData.level);
			LocalizationManager.Instance.TryGetLanguage(8011uL, out var value);
			monoData.txtPreviewlv.text = value + IntToStringCache.ToStringCached(bPReward.Level);
			RefreshPreviewItem();
			RefreshState();
		}
		else
		{
			UIUtils.SetActive(monoData.goRewardDisplay, flag: false);
		}
	}

	private void RefreshPreviewItem()
	{
		_curNormalRewardData = default;
		_curHighRewardData = default;
		BPRewardCellData bPRewardCellData = _rewardList.get_Item(_nextPreviewIndex);
		if (bPRewardCellData.bpIds.Count > 0)
		{
			BPReward bPReward = PbConfigManager.GetTables().TbBPReward.Get(bPRewardCellData.bpIds.get_Item(0), bPRewardCellData.level);
			if (bPReward == null || bPReward.Reward.Count == 0)
			{
				UIUtils.SetActive(monoData.goNormalRewad, flag: false);
			}
			else
			{
				UIUtils.SetActive(monoData.goNormalRewad, flag: true);
				List<int> list = CollectionPool<List<int>, int>.Get();
				foreach (KeyValuePair<int, int> item in bPReward.Reward)
				{
					list.Add(item.Key);
				}
				int num = list.get_Item(0);
				_normalRewad.ShowItemView(num, bPReward.Reward.get_Item(num), hideName: true);
				_itemSlots[0] = num;
				CollectionPool<List<int>, int>.Release(list);
			}
		}
		else
		{
			UIUtils.SetActive(monoData.goNormalRewad, flag: false);
		}
		if (bPRewardCellData.bpIds.Count > 1)
		{
			BPReward bPReward2 = PbConfigManager.GetTables().TbBPReward.Get(bPRewardCellData.bpIds.get_Item(1), bPRewardCellData.level);
			if (bPReward2 == null || bPReward2.Reward.Count == 0)
			{
				UIUtils.SetActive(monoData.goHighReward1, flag: false);
			}
			else
			{
				UIUtils.SetActive(monoData.goHighReward1, flag: true);
				List<int> list2 = CollectionPool<List<int>, int>.Get();
				foreach (KeyValuePair<int, int> item2 in bPReward2.Reward)
				{
					list2.Add(item2.Key);
				}
				int num2 = list2.get_Item(0);
				_HighRewad1.ShowItemView(num2, bPReward2.Reward.get_Item(num2), hideName: true);
				_itemSlots[1] = num2;
				CollectionPool<List<int>, int>.Release(list2);
			}
			if (bPReward2 == null || bPReward2.Reward.Count <= 1)
			{
				UIUtils.SetActive(monoData.goHighReward2, flag: false);
				return;
			}
			UIUtils.SetActive(monoData.goHighReward2, flag: true);
			List<int> list3 = CollectionPool<List<int>, int>.Get();
			foreach (KeyValuePair<int, int> item3 in bPReward2.Reward)
			{
				list3.Add(item3.Key);
			}
			int num3 = list3.get_Item(1);
			_HighRewad2.ShowItemView(num3, bPReward2.Reward.get_Item(num3), hideName: true);
			_itemSlots[2] = num3;
			CollectionPool<List<int>, int>.Release(list3);
		}
		else
		{
			UIUtils.SetActive(monoData.goHighReward1, flag: false);
			UIUtils.SetActive(monoData.goHighReward2, flag: false);
		}
	}

	private void RefreshState()
	{
		BPRewardCellData bPRewardCellData = _rewardList.get_Item(_nextPreviewIndex);
		bool flag = _bpData.Level >= bPRewardCellData.level;
		if (_bpData.BpInfos.Count < 1 || !_bpData.BpInfos.get_Item(0).Own)
		{
			ItemSetState(0, ComItem.ItemState.Lock);
		}
		else if (!flag)
		{
			ItemSetState(0, ComItem.ItemState.Normal);
		}
		else if (_bpData.BpInfos.get_Item(0).HasGainedLevel.Contains(bPRewardCellData.level))
		{
			ItemSetState(0, ComItem.ItemState.Received);
		}
		else
		{
			ItemSetState(0, ComItem.ItemState.CanReceive);
		}
		if (_bpData.BpInfos.Count < 2 || !_bpData.BpInfos.get_Item(1).Own)
		{
			ItemSetState(1, ComItem.ItemState.Lock);
			ItemSetState(2, ComItem.ItemState.Lock);
		}
		else if (!flag)
		{
			ItemSetState(1, ComItem.ItemState.Normal);
			ItemSetState(2, ComItem.ItemState.Normal);
		}
		else if (_bpData.BpInfos.get_Item(1).HasGainedLevel.Contains(bPRewardCellData.level))
		{
			ItemSetState(1, ComItem.ItemState.Received);
			ItemSetState(2, ComItem.ItemState.Received);
		}
		else
		{
			ItemSetState(1, ComItem.ItemState.CanReceive);
			ItemSetState(2, ComItem.ItemState.CanReceive);
		}
	}

	private void ItemSetState(int index, ComItem.ItemState state)
	{
		if (index >= 0 && index <= 2 && _itemSlots[index] != 0)
		{
			switch (index)
			{
			case 0:
				_normalRewad.SetState(state);
				break;
			case 1:
				_HighRewad1.SetState(state);
				break;
			case 2:
				_HighRewad2.SetState(state);
				break;
			}
		}
	}

	private void OnClickItem(int index)
	{
		BPRewardCellData bPRewardCellData = _rewardList.get_Item(_nextPreviewIndex);
		if (_bpData.Level < bPRewardCellData.level)
		{
			switch (index)
			{
			case 0:
				_normalRewad.DefaultCallback();
				break;
			case 1:
				_HighRewad1.DefaultCallback();
				break;
			case 2:
				_HighRewad2.DefaultCallback();
				break;
			}
		}
		else if (index == 0)
		{
			if (_bpData.BpInfos.get_Item(0).HasGainedLevel.Contains(bPRewardCellData.level))
			{
				_normalRewad.DefaultCallback();
			}
			else
			{
				_modelBP.Req_GainAllBpReward(bPRewardCellData.actId);
			}
		}
		else if (_bpData.BpInfos.Count < 2 || !_bpData.BpInfos.get_Item(1).Own || _bpData.BpInfos.get_Item(1).HasGainedLevel.Contains(_bpData.Level))
		{
			switch (index)
			{
			case 1:
				_HighRewad1.DefaultCallback();
				break;
			case 2:
				_HighRewad2.DefaultCallback();
				break;
			}
		}
		else
		{
			_modelBP.Req_GainAllBpReward(bPRewardCellData.actId);
		}
	}

	private Vector2 CalcuRewardRect(int index)
	{
		if (_cellWidth.Count < index + 1)
		{
			return Vector2.zero;
		}
		return new Vector2(_cellWidth.get_Item(index), 390f);
	}

	private void OnBtnBuyLvClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BPPurchaseLvPanelController", new ActivityParamData(_actId));
	}

	private void OnBtnDeluxeClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BPPurchaseWindowController", new ActivityParamData(_actId));
	}

	private void OnBtnHighBtnClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BPPurchaseWindowController", new ActivityParamData(_actId));
	}

	private void OnBtnInfoClick()
	{
		_modelActivity.ShowActivityHintWindow(_actId);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBPRewardPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBuyLv.onClick.AddListener(OnBtnBuyLvClick);
		monoData.btnDeluxe.onClick.AddListener(OnBtnDeluxeClick);
		monoData.btnHighBtn.onClick.AddListener(OnBtnHighBtnClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBuyLv.onClick.RemoveListener(OnBtnBuyLvClick);
		monoData.btnDeluxe.onClick.RemoveListener(OnBtnDeluxeClick);
		monoData.btnHighBtn.onClick.RemoveListener(OnBtnHighBtnClick);
	}
}
