#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LimitedBPPanelController : ActivityPanelBase
{
	private MonoLimitedBPPanelController monoData;

	private ModelTask _modelTask;

	private ModelBP _modelBP;

	private ModelShop _modelShop;

	private new int _actId;

	public ActivityShowItem _activityShowItem;

	private int advancedProductID;

	private uint _timerId;

	private int _assetShowIndex;

	private List<int> rewardList = new List<int>();

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_modelBP == null)
		{
			_modelBP = ModelFacade4Lobby.GetModel<ModelBP>();
		}
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (Data != null)
		{
			_actId = ((ActivityParamData)Data).actId;
		}
		Signals.Get<UpdateActLimitedBPTopTabSignal>().AddListener(SelectTabChange);
		monoData.btnBuy.onClick.AddListener(ClickBuy);
		Signals.Get<BPLevelChange>().AddListener(OnLevelChange);
		Signals.Get<BPRewardChange>().AddListener(OnRewardChange);
		Signals.Get<ProductDataRefreshSignal>().AddListener(RefreshBtn);
		Signals.Get<UpdateTaskEndSignal>().AddListener(RefreshUI);
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshTimeTxt, 0f, -1, 1f);
		Activity activity = PbConfigManager.GetTables().TbActivity.Get(_actId);
		if (activity != null)
		{
			monoData.txtTitle.SetTBText(activity.Content);
		}
		ModelFacade4Lobby.GetModel<ModelLobby>().PlayScenePrefabAnim(E_LobbyScene_Type.LimitedBP, "Aim_LimitedBPBg_in");
	}

	protected override void OnClose()
	{
		Signals.Get<UpdateActLimitedBPTopTabSignal>().RemoveListener(SelectTabChange);
		ClearTab();
		monoData.btnBuy.onClick.RemoveListener(ClickBuy);
		Signals.Get<BPLevelChange>().RemoveListener(OnLevelChange);
		Signals.Get<BPRewardChange>().RemoveListener(OnRewardChange);
		Signals.Get<ProductDataRefreshSignal>().RemoveListener(RefreshBtn);
		Signals.Get<UpdateTaskEndSignal>().RemoveListener(RefreshUI);
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		ModelFacade4Lobby.GetModel<ModelLobby>().PlayScenePrefabAnim(E_LobbyScene_Type.LimitedBP, "Aim_LimitedBPBg_Out");
		ModelFacade4Lobby.GetModel<ModelLobby>().SetAllScenePrefabRenderVisible(enable: false);
		ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabRendererVisible(E_LobbyScene_Type.Lobby, enable: true);
		rewardList.Clear();
		if (_activityShowItem != null)
		{
			_assetShowIndex = _activityShowItem.GetIndex();
		}
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
		RefreshUI();
		ModelFacade4Lobby.GetModel<ModelLobby>().SetAllScenePrefabRenderVisible(enable: false);
		ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabRendererVisible(E_LobbyScene_Type.LimitedBP, enable: true);
	}

	private void OnLevelChange(BPExpRefreshData data)
	{
		RefreshUI();
	}

	private void OnRewardChange(int id)
	{
		RefreshUI();
	}

	public void RefreshTimeTxt()
	{
		monoData.txtTime.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
	}

	private void RefreshUI()
	{
		RefreshTopTab();
		RefreshPreviewGroup();
	}

	private void ClearTab()
	{
		monoData.listTaskGroup.IdleAll();
	}

	private void RefreshTopTab()
	{
		ClearTab();
		CommonTabData commonTabData = new CommonTabData(1, 8012uL);
		commonTabData.SetRedDotFunc(() => _modelBP.GetBPRewardRedDot(_actId) > 0);
		CommonTabData commonTabData2 = new CommonTabData(2, 8013uL);
		commonTabData2.SetRedDotFunc(() => _modelTask.GetActivityTaskRedDot(_actId) > 0);
		CommonTabData commonTabData3 = new CommonTabData(3, 425uL);
		int activityShopId = ModelFacade4Lobby.GetModel<ModelShop>().GetActivityShopId(_actId, ShopUIStyle.Normal);
		commonTabData3.SetTabRedDot("MAIN_SHOP/PAGE", activityShopId);
		monoData.listTaskGroup.AddListItem().GetComponent<LimitedBPTopTabCellItem>().InitItem(commonTabData, 0);
		monoData.listTaskGroup.AddListItem().GetComponent<LimitedBPTopTabCellItem>().InitItem(commonTabData2, 1, isLast: true);
		SelectTabChange(0);
	}

	private void SelectTabChange(int index)
	{
		RefreshBtn();
		if (index == 0)
		{
			RefreshRewardGroup();
		}
		else
		{
			RefreshTaskGroup();
		}
		monoData.goDesc.SetActive(index == 0);
		foreach (GameObject child in monoData.listTaskGroup.GetChildList())
		{
			child.GetComponent<LimitedBPTopTabCellItem>().SetSelect(index);
		}
	}

	private void RefreshRewardGroup()
	{
		monoData.goTask.SetActive(value: false);
		monoData.goReward.SetActive(value: true);
		List<BPRewardCellData> bPRewardGroup = _modelBP.GetBPRewardGroup(_actId);
		List<BPRewardCellData> list = new List<BPRewardCellData>();
		foreach (BPRewardCellData item in bPRewardGroup)
		{
			BPReward bPReward = PbConfigManager.GetTables().TbBPReward.Get(item.bpIds.get_Item(0), item.level);
			if (bPReward != null && bPReward.Reward.Keys.ToList().Count > 0)
			{
				list.Add(item);
			}
		}
		ActivityBpInfos bPData = _modelBP.GetBPData(_actId);
		monoData.scrollRewardListCont.Clear();
		monoData.scrollRewardListCont.InitScrollView();
		monoData.scrollRewardListCont.UpdateScrollView(list);
		for (int i = 0; i < list.Count; i++)
		{
			if (bPData.Level <= list.get_Item(i).level)
			{
				monoData.scrollRewardListCont.ScrollTo((i - 1 > 0) ? (i - 1) : 0);
				break;
			}
		}
	}

	private void RefreshTaskGroup()
	{
		monoData.goTask.SetActive(value: true);
		monoData.goReward.SetActive(value: false);
		foreach (int item in _modelTask.GetTaskGroupListByActId(_actId))
		{
			if (PbConfigManager.GetTables().TbActivityTaskGroup.Get(item).RefreshType == 2)
			{
				List<int> taskListByTaskGroupId = _modelTask.GetTaskListByTaskGroupId(item);
				taskListByTaskGroupId.Sort(_modelTask.NormalTaskSort);
				monoData.scrollTaskListCont.UpdateScrollView(taskListByTaskGroupId);
				break;
			}
		}
	}

	private void RefreshPreviewGroup()
	{
		ActivityBpInfos bPData = _modelBP.GetBPData(_actId);
		BPLevel bPLevelConfig = _modelBP.GetBPLevelConfig(_actId);
		if (bPLevelConfig == null)
		{
			return;
		}
		int levelUplimit = bPLevelConfig.LevelUplimit;
		if (rewardList.Count > 0)
		{
			return;
		}
		for (int i = 1; i <= levelUplimit; i++)
		{
			for (int j = 0; j < bPData.BpInfos.Count; j++)
			{
				int bpId = bPData.BpInfos.get_Item(j).BpId;
				BPReward bPReward = PbConfigManager.GetTables().TbBPReward.Get(bpId, i);
				if (bPReward == null || bPReward.Type <= 2)
				{
					continue;
				}
				foreach (KeyValuePair<int, int> item in bPReward.Reward)
				{
					BPPreviewRewardData bPPreviewRewardData = new BPPreviewRewardData
					{
						itemId = item.Key
					};
					rewardList.Add(bPPreviewRewardData.itemId);
					bPPreviewRewardData.itemNum = item.Value;
					bPPreviewRewardData.level = bPReward.Level;
					bPPreviewRewardData.bpId = bpId;
				}
			}
		}
		_activityShowItem.RefreshShow(rewardList, _assetShowIndex);
	}

	private void RefreshBtn(int productID = -1)
	{
		int activityShopId = _modelShop.GetActivityShopId(_actId, ShopUIStyle.Bp);
		if (!_modelShop.TryGetProductList(activityShopId, out var data))
		{
			return;
		}
		if (data.Count > 0)
		{
			foreach (int item in data)
			{
				if (PbConfigManager.GetTables().TbProductList.Get(item).ItemId.Count == 1)
				{
					advancedProductID = item;
					break;
				}
			}
		}
		if (_modelShop.TryGetProductData(advancedProductID, out var data2))
		{
			if (data2.Times != 0)
			{
				UIUtils.SetActive(monoData.goButtom.gameObject, flag: false);
				return;
			}
			ProductList productList = PbConfigManager.GetTables().TbProductList.Get(advancedProductID);
			Recharge recharge = PbConfigManager.GetTables().TbRecharge.Get(productList.RechargeId);
			string localCurrencySymbol = UIUtils.GetLocalCurrencySymbol();
			monoData.txtBuyCost.SetText(localCurrencySymbol + recharge.PayPriceUs);
			UIUtils.SetActive(monoData.goButtom.gameObject, flag: true);
		}
	}

	private void OnBtnAllReceiveClick()
	{
	}

	private void OnBtnHintClick()
	{
		_modelActivity.ShowActivityHintWindow(_actId);
	}

	private void OnBtnGotoShowClick()
	{
	}

	private void ClickBuy()
	{
		int num = advancedProductID;
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(num);
		Product data;
		if (productList == null)
		{
			CSnapLogInstance.Error("这个商品查询不到" + num);
		}
		else if (_modelShop.TryGetProductData(productList.ShopId, num, out data) && data.Times < productList.Time && productList.RechargeId > 0)
		{
			ModelFacade4All.GetModel<ModelPay>().Pay(productList.RechargeId);
		}
	}

	protected override void __RefreshId(int id)
	{
		if (Data != null)
		{
			_actId = ((ActivityParamData)Data).actId;
		}
		_ = _actId;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLimitedBPPanelController>();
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
