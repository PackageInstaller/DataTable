#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class BPShowPopPanelController : APanelController
{
	private MonoBPShowPopPanelController monoData;

	private int _actId;

	private ActivityTable _activityTable;

	private ModelActivity _modelActivity;

	private ModelBP _modelBP;

	private uint _timerId;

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
		if (Data != null)
		{
			ActivityParamData activityParamData = Data as ActivityParamData;
			_actId = activityParamData.actId;
		}
		_activityTable = _modelActivity.GetActTableInfo(_actId);
		RefreshBPInfo();
		RefreshReward();
		RefreshBtn();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
	}

	protected override void OnClose()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	private void RefreshBPInfo()
	{
		monoData.txtBattlePass.SetTBText(_activityTable.TitleId);
		monoData.txtHint.SetTBText(_activityTable.SubTitleId);
	}

	private void RefreshReward()
	{
		List<BPReward> list = new List<BPReward>();
		List<BPRewardCellData> bPRewardGroup = _modelBP.GetBPRewardGroup(_actId);
		if (bPRewardGroup.Count > 0 && bPRewardGroup.get_Item(0).bpIds.Count > 0)
		{
			for (int i = 0; i < bPRewardGroup.Count; i++)
			{
				BPRewardCellData bPRewardCellData = bPRewardGroup.get_Item(i);
				for (int j = 0; j < bPRewardCellData.bpIds.Count; j++)
				{
					int bPId = bPRewardCellData.bpIds.get_Item(j);
					BPReward bPReward = PbConfigManager.GetTables().TbBPReward.Get(bPId, bPRewardCellData.level);
					if (bPReward.Type > 3)
					{
						list.Add(bPReward);
					}
				}
			}
		}
		list.Sort(BPRewardSort);
		List<RewardData> list2 = new List<RewardData>();
		for (int k = 0; k < list.Count; k++)
		{
			BPReward bPReward2 = list.get_Item(k);
			if (bPReward2.Reward.Count > 0)
			{
				KeyValuePair<int, int> keyValuePair = bPReward2.Reward.First();
				list2.Add(new RewardData((uint)keyValuePair.Key, keyValuePair.Value));
			}
		}
		monoData.scrollReward.UpdateScrollView(list2);
		if (list.Count >= 2)
		{
			int index = 0;
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get((int)list2.get_Item(index).id);
			monoData.txtReward01.SetTBText(itemsBase.Name);
			LocalizationManager.Instance.TryGetLanguage(424uL, out var value);
			value = string.Format(value, list.get_Item(index).Level);
			monoData.txtRewardLv01.SetText(value);
			int index2 = 1;
			ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get((int)list2.get_Item(index2).id);
			monoData.txtReward02.SetTBText(itemsBase2.Name);
			LocalizationManager.Instance.TryGetLanguage(424uL, out var value2);
			value2 = string.Format(value2, list.get_Item(index2).Level);
			monoData.txtRewardLv02.SetText(value2);
		}
	}

	private void RefreshBtn()
	{
	}

	private void OnRefreshTime()
	{
		monoData.txtTime.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
	}

	private int BPRewardSort(BPReward aData, BPReward bData)
	{
		int num = 0;
		int num2 = 0;
		if (aData.Reward.Count > 0)
		{
			num = aData.Reward.First().Key;
		}
		if (bData.Reward.Count > 0)
		{
			num2 = bData.Reward.First().Key;
		}
		if (num == num2)
		{
			return 0;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(num);
		ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(num2);
		if (itemsBase == null || itemsBase2 == null)
		{
			CSnapLogInstance.Error($"当前id查询不到配表，a:{num}  b:{num2}");
			return num - num2;
		}
		int num3 = 0;
		int num4 = 0;
		switch (itemsBase.Type)
		{
		case 106:
		case 110:
			num3 = 1000;
			break;
		case 105:
			num3 = 100;
			break;
		case 100:
			num3 = 1;
			break;
		}
		switch (itemsBase2.Type)
		{
		case 106:
		case 110:
			num4 = 1000;
			break;
		case 105:
			num4 = 100;
			break;
		case 100:
			num4 = 1;
			break;
		}
		if (num3 != num4)
		{
			return num4 - num3;
		}
		if (itemsBase.Quality != itemsBase2.Quality)
		{
			return itemsBase2.Quality - itemsBase.Quality;
		}
		return num - num2;
	}

	private void OnBtnActivateClick()
	{
		CloseUI();
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BPPurchaseWindowController", new ActivityParamData(_actId));
	}

	private void OnBtnCloseClick()
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBPShowPopPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnActivate.onClick.AddListener(OnBtnActivateClick);
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnActivate.onClick.RemoveListener(OnBtnActivateClick);
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
	}
}
