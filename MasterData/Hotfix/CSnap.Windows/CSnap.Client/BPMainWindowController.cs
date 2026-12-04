using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class BPMainWindowController : AWindowController
{
	private enum BPTabType
	{
		Reward = 1,
		Task,
		Shop
	}

	private MonoBPMainWindowController monoData;

	private ModelTask _modelTask;

	private ModelBP _modelBP;

	private IParameterData _data;

	private int _actId;

	private int _selTabIndex;

	private List<CommonTabData> _commonTabDatas = new List<CommonTabData>();

	protected override void OnOpen()
	{
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_modelBP == null)
		{
			_modelBP = ModelFacade4Lobby.GetModel<ModelBP>();
		}
		UIUtils.DoCamera(TbFormationCamera.Instance.GetBPCameraData());
		Signals.Get<BPLevelChange>().AddListener(OnLevelChange);
		Signals.Get<UpdatTaskSignal>().AddListener(OnUpdatTaskSignal);
		Signals.Get<BPRewardChange>().AddListener(OnRewardChange);
	}

	protected override void OnClose()
	{
		Signals.Get<BPLevelChange>().RemoveListener(OnLevelChange);
		Signals.Get<BPRewardChange>().AddListener(OnRewardChange);
		Signals.Get<UpdatTaskSignal>().RemoveListener(OnUpdatTaskSignal);
		if (_commonTabDatas.Count > _selTabIndex && _commonTabDatas.get_Item(_selTabIndex).index == 3)
		{
			int activityShopId = ModelFacade4Lobby.GetModel<ModelShop>().GetActivityShopId(_actId, ShopUIStyle.Normal);
			ModelFacade4Lobby.GetModel<ModelShop>().Req_LookProduct(activityShopId, 0);
		}
	}

	protected override void OnReset()
	{
		monoData.ComTitleBar.SetTitleActive(isActive: false);
		if (Data != null)
		{
			_data = Data;
			ActivityParamData activityParamData = (ActivityParamData)Data;
			_actId = activityParamData.actId;
			_selTabIndex = 0;
			RefreshUI();
			ModelFacade4Lobby.GetModel<ModelActivity>().Req_LookActivityRedPoint(_actId);
		}
	}

	private void RefreshUI()
	{
		_commonTabDatas.Clear();
		CommonTabData commonTabData = new CommonTabData(1, 8012uL);
		commonTabData.SetRedDotFunc(() => _modelBP.GetBPRewardRedDot(_actId) > 0);
		_commonTabDatas.Add(commonTabData);
		CommonTabData commonTabData2 = new CommonTabData(2, 8013uL);
		commonTabData2.SetRedDotFunc(() => _modelTask.GetActivityTaskRedDot(_actId) > 0);
		_commonTabDatas.Add(commonTabData2);
		CommonTabData commonTabData3 = new CommonTabData(3, 425uL);
		int activityShopId = ModelFacade4Lobby.GetModel<ModelShop>().GetActivityShopId(_actId, ShopUIStyle.Normal);
		commonTabData3.SetTabRedDot("MAIN_SHOP/PAGE", activityShopId);
		_commonTabDatas.Add(commonTabData3);
		ActivityInfo actInfo = ModelFacade4Lobby.GetModel<ModelActivity>().GetActInfo(_actId);
		bool flag = false;
		if (actInfo != null && actInfo.IsNew)
		{
			flag = true;
		}
		monoData.scrollTopTab.UpdateScrollView(_commonTabDatas, _selTabIndex);
		monoData.scrollTopTab.SetSelectChangeCallback(OnSelectChangeCallback);
		OnSelectChangeCallback(-1, _selTabIndex);
		if (flag)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("BPShowPopPanelController", _data);
		}
	}

	private void OnLevelChange(BPExpRefreshData data)
	{
		if (data.oldLv != data.newLv)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("BPLvUpPanelController", _data);
		}
	}

	private void OnRewardChange(int id)
	{
		if (id == _actId && _commonTabDatas.Count > 1)
		{
			_commonTabDatas.get_Item(0).RefreshCustomRedDot();
		}
	}

	private void OnUpdatTaskSignal(int taskId)
	{
		if (_commonTabDatas.Count > 2)
		{
			_commonTabDatas.get_Item(1).RefreshCustomRedDot();
		}
	}

	private void OnSelectChangeCallback(int oldIndex, int newIndex)
	{
		_selTabIndex = newIndex;
		switch (oldIndex)
		{
		case 0:
			MonoSingleton<UIViewManager>.Instance.CloseScreen("BPRewardPanelController");
			break;
		case 1:
			MonoSingleton<UIViewManager>.Instance.CloseScreen("BPTaskPanelController");
			break;
		case 2:
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("BPStorePanelController");
			int activityShopId = ModelFacade4Lobby.GetModel<ModelShop>().GetActivityShopId(_actId, ShopUIStyle.Normal);
			ModelFacade4Lobby.GetModel<ModelShop>().Req_LookProduct(activityShopId, 0);
			break;
		}
		}
		switch (newIndex)
		{
		case 0:
			MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("BPRewardPanelController", _data, "BPMainWindowController");
			monoData.ComTitleBar.ClearResourceBar();
			UIUtils.SetActive(monoData.goBg, flag: false);
			break;
		case 1:
			MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("BPTaskPanelController", _data, "BPMainWindowController");
			monoData.ComTitleBar.ClearResourceBar();
			UIUtils.SetActive(monoData.goBg, flag: true);
			break;
		case 2:
		{
			MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("BPStorePanelController", _data, "BPMainWindowController");
			int activityShopId2 = ModelFacade4Lobby.GetModel<ModelShop>().GetActivityShopId(_actId, ShopUIStyle.Normal);
			ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(activityShopId2);
			monoData.ComTitleBar.SetResourceBarId(shopList.ResourceId);
			monoData.ComTitleBar.ResBarApply();
			UIUtils.SetActive(monoData.goBg, flag: true);
			break;
		}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBPMainWindowController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
