#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Model;
using cfg.common;

namespace CSnap.Client;

public class LaunchActivityStoreWindowController : ActivityWindowBase
{
	private MonoLaunchActivityStoreWindowController monoData;

	private ModelShop _modelShop;

	private int _shopId;

	private int _actId;

	private uint _timerId;

	private List<int> _productList = new List<int>();

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (Data != null)
		{
			_actId = ((ActivityParamData)Data).actId;
			List<int> fatherAndChildByPlay = _modelActivity.GetFatherAndChildByPlay(_actId, ActivityPlay.Shop);
			if (fatherAndChildByPlay.Count > 0)
			{
				_actId = fatherAndChildByPlay.get_Item(0);
			}
			_shopId = _modelShop.GetActivityShopId(_actId, ShopUIStyle.Normal);
		}
		RefeshUI();
		Signals.Get<ProductDataRefreshSignal>().AddListener(RefeshUI);
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimerTest, 0f, -1, 1f);
		monoData.btnGo.onClick.AddListener(OnClickGoto);
		AudioManager.Instance.PostVFXEvent("play_ui_entertype_big");
		monoData.ComTitleBar.SetTitle(8522);
		monoData.ComTitleBar.SetFuncDesId(95);
	}

	protected override void OnClose()
	{
		monoData.btnGo.onClick.RemoveListener(OnClickGoto);
		Signals.Get<ProductDataRefreshSignal>().RemoveListener(RefeshUI);
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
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
	}

	private void RefeshUI(int productID = -1)
	{
		RefreshStore();
		RefreshTitleBar();
	}

	private void RefreshStore()
	{
		if (_modelShop.TryGetProductList(_shopId, out _productList))
		{
			if (_productList.Count < 1)
			{
				CSnapLogInstance.Error("配表配置错误，必须至少有1个" + _actId + " " + _shopId);
				return;
			}
			_productList.Sort(_modelShop.ProductListSort);
			RefreshProductList();
		}
	}

	private void RefreshProductList()
	{
		_productList.Sort(_modelShop.ProductListSort);
		monoData.scrollItem.UpdateScrollView(_productList);
	}

	private void RefreshTitleBar()
	{
		monoData.ComTitleBar.ClearResourceBar();
		ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(_shopId);
		monoData.ComTitleBar.SetResourceBarId(shopList.ResourceId);
		monoData.ComTitleBar.ResBarApply();
	}

	private void OnClickGoto()
	{
		NavigateController.Instance.DoActivityNavigateByNavId(171);
	}

	protected override void __RefreshId(int id, int param)
	{
		if (_actId == id)
		{
			RefreshStore();
		}
	}

	private void OnTimerTest()
	{
		monoData.txtTime.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLaunchActivityStoreWindowController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
