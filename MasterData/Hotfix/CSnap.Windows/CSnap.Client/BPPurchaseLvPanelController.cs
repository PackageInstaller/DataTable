using System.Collections.Generic;
using CSnap.Math;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BPPurchaseLvPanelController : APanelController
{
	private MonoBPPurchaseLvPanelController monoData;

	private ModelBP _modelBP;

	private int _actId;

	private ActivityBpInfos _bpData;

	private const int _cellHeight = 180;

	private List<int> _LvList;

	private int _selectedLv;

	private ComResourceBtnItemView _resourceItem;

	protected override void OnOpen()
	{
		if (_modelBP == null)
		{
			_modelBP = ModelFacade4Lobby.GetModel<ModelBP>();
		}
		if (_resourceItem == null)
		{
			_resourceItem = monoData.transResource.GetComponent<ComResourceBtnItemView>();
		}
		if (Data != null)
		{
			ActivityParamData activityParamData = Data as ActivityParamData;
			_actId = activityParamData.actId;
		}
		_bpData = _modelBP.GetBPData(_actId);
		_selectedLv = _bpData.Level + 1;
		RefreshLvList();
		RefreshRewardList();
		monoData.scrollLv.GetComponent<ScrollView>().onValueChanged.AddListener(OnScrollViewChange);
		Signals.Get<OnItemDataRefresh>().AddListener(OnItemDataRefreshFunc);
	}

	protected override void OnClose()
	{
		monoData.scrollLv.GetComponent<ScrollView>().onValueChanged.RemoveListener(OnScrollViewChange);
		Signals.Get<OnItemDataRefresh>().RemoveListener(OnItemDataRefreshFunc);
	}

	protected override void OnReset()
	{
		RefreshResource();
	}

	private void OnScrollViewChange(Vector2 vector2)
	{
		int num = (int)math.floor(monoData.scrollLv.GetComponent<ScrollView>().content.localPosition.y / 180f + (float)_bpData.Level + 1f + 0.5f);
		if (num != _selectedLv)
		{
			AudioManager.Instance.PostVFXEvent("play_ui_battlepass_buylevel");
			RefreshLevelTextSfx(_selectedLv, num);
			_selectedLv = num;
			RefreshRewardList();
		}
	}

	private void RefreshLvList()
	{
		monoData.scrollLv.gameObject.SetActive(value: true);
		monoData.scrollLv.Clear();
		_LvList = new List<int>();
		BPLevel bPLevelConfig = _modelBP.GetBPLevelConfig(_actId);
		if (bPLevelConfig != null)
		{
			int levelUplimit = bPLevelConfig.LevelUplimit;
			_LvList.Add(-1);
			for (int i = _bpData.Level + 1; i <= levelUplimit; i++)
			{
				_LvList.Add(i);
			}
			_LvList.Add(-1);
			monoData.scrollLv.UpdateScrollView(_LvList);
			RefreshLevelTextSfx(-1, _selectedLv);
		}
	}

	private void RefreshLevelTextSfx(int oldNum, int newNum)
	{
		Signals.Get<BPRefreshLevelTextSfx>().Dispatch(oldNum, newNum);
	}

	private void RefreshRewardList()
	{
		BPLevel bPLevelConfig = _modelBP.GetBPLevelConfig(_actId);
		if (_bpData.Level >= bPLevelConfig.LevelUplimit)
		{
			return;
		}
		List<int> lvPurchase = bPLevelConfig.LvPurchase;
		int consumeNum = lvPurchase.get_Item(1) * (_selectedLv - _bpData.Level);
		ComBtnV2ItemConsume component = monoData.transItemConsume.GetComponent<ComBtnV2ItemConsume>();
		if (component != null)
		{
			component.ItemClear();
			component.AddConsumeData(lvPurchase.get_Item(0), consumeNum);
			component.Apply();
		}
		List<BPRewardCellData> bPRewardGroup = _modelBP.GetBPRewardGroup(_actId);
		List<RewardData> list = new List<RewardData>();
		for (int i = _bpData.Level + 1; i <= _selectedLv; i++)
		{
			BPRewardCellData bPRewardCellData = bPRewardGroup.get_Item(i - 1);
			if (bPRewardCellData.bpIds.Count > 0)
			{
				foreach (KeyValuePair<int, int> item in PbConfigManager.GetTables().TbBPReward.Get(bPRewardCellData.bpIds.get_Item(0), bPRewardCellData.level).Reward)
				{
					list.Add(new RewardData
					{
						id = (uint)item.Key,
						count = item.Value,
						isGet = false
					});
				}
			}
			if (bPRewardCellData.bpIds.Count <= 1 || _bpData.BpInfos.Count <= 1 || !_bpData.BpInfos.get_Item(1).Own)
			{
				continue;
			}
			foreach (KeyValuePair<int, int> item2 in PbConfigManager.GetTables().TbBPReward.Get(bPRewardCellData.bpIds.get_Item(1), bPRewardCellData.level).Reward)
			{
				list.Add(new RewardData
				{
					id = (uint)item2.Key,
					count = item2.Value,
					isGet = false
				});
			}
		}
		monoData.scrollReward.UpdateScrollView(list);
	}

	private void RefreshResource()
	{
		_resourceItem.ClearItem();
		List<int> lvPurchase = _modelBP.GetBPLevelConfig(_actId).LvPurchase;
		_resourceItem.SetItemId(lvPurchase.get_Item(0), isShowAddBtn: true);
		_resourceItem.Apply();
	}

	private void OnItemDataRefreshFunc()
	{
		RefreshRewardList();
	}

	private void OnBtnBuyClick()
	{
		List<int> lvPurchase = _modelBP.GetBPLevelConfig(_actId).LvPurchase;
		int num = lvPurchase.get_Item(1) * (_selectedLv - _bpData.Level);
		if (ModelFacade4All.GetModel<ModelItem>().CheckIsEnoughTryExChange(lvPurchase.get_Item(0), num))
		{
			_modelBP.Req_BuyBpExp(_actId, _selectedLv - _bpData.Level);
			CloseUI();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBPPurchaseLvPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBuy.onClick.AddListener(OnBtnBuyClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBuy.onClick.RemoveListener(OnBtnBuyClick);
	}
}
