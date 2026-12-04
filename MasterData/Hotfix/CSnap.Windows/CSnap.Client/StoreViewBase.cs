using System.Collections.Generic;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class StoreViewBase : AUIItemView
{
	protected ModelShop _modelShop;

	protected ModelItem _modelItem;

	protected List<int> _productList;

	protected int ShopId;

	private int m_newProductId;

	protected ShopData _shopInfo;

	public ShopUIStyle type;

	private int ta_ShopId;

	private int ta_ProductId;

	protected int newProductId
	{
		get
		{
			return m_newProductId;
		}
		set
		{
			m_newProductId = value;
			TryTAEvent();
		}
	}

	public void SetShopUIStyle(ShopUIStyle type)
	{
		this.type = type;
	}

	public void SetShopId(int shopId)
	{
		if (shopId != ShopId)
		{
			_productList = null;
		}
		ShopId = shopId;
		ta_ShopId = 0;
		TryTAEvent();
	}

	public void TryTAEvent()
	{
		if (ShopId != ta_ShopId || ta_ProductId != newProductId)
		{
			ta_ShopId = ShopId;
			ta_ProductId = newProductId;
		}
	}

	public void SetShopData(StoreParameterData data)
	{
		SetShopId(data.shopId);
		if (data.productId >= 0)
		{
			newProductId = data.productId;
		}
	}

	public void ViewInit()
	{
		OnViewInit();
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (_modelItem == null)
		{
			_modelItem = ModelFacade4All.GetModel<ModelItem>();
		}
		Signals.Get<RefreshStoreWindowSignal>().AddListener(OnRefreshStoreWindowSignal);
		Signals.Get<ShopDataRefreshSignal>().AddListener(OnShopDataRefresh);
		Signals.Get<ProductDataRefreshSignal>().AddListener(OnProductRefresh);
	}

	public void ViewDispose()
	{
		Signals.Get<RefreshStoreWindowSignal>().RemoveListener(OnRefreshStoreWindowSignal);
		Signals.Get<ShopDataRefreshSignal>().RemoveListener(OnShopDataRefresh);
		Signals.Get<ProductDataRefreshSignal>().RemoveListener(OnProductRefresh);
		OnViewDispose();
	}

	public void RefreshActiveOpen()
	{
		_productList = null;
	}

	public void RefreshUI()
	{
		SetWindowBg();
		if (_modelShop.TryGetShopData(ShopId, out _shopInfo))
		{
			OnRefreshUI();
		}
	}

	protected virtual void OnViewInit()
	{
	}

	protected virtual void OnViewDispose()
	{
	}

	protected virtual void OnRefreshUI()
	{
		AudioManager.Instance.PostVFXEvent("play_ui_entertype_big");
	}

	protected virtual void SetWindowBg()
	{
		Signals.Get<ResetStoreWindowBgSignal>().Dispatch();
	}

	protected virtual void OnShopDataRefresh()
	{
		_modelShop.TryGetShopData(ShopId, out _shopInfo);
		_modelShop.TryGetProductList(ShopId, out _productList);
		_productList.Sort(_modelShop.ProductListSort);
		OnRefreshUI();
	}

	private void OnRefreshStoreWindowSignal(int shopid)
	{
		if (_modelShop.TryGetShopData(ShopId, out _shopInfo))
		{
			_modelShop.TryGetProductList(ShopId, out _productList);
			_productList.Sort(_modelShop.ProductListSort);
			OnRefreshUI();
		}
	}

	protected virtual void OnProductRefresh(int productId)
	{
	}

	protected virtual List<int> GetProductList()
	{
		if (_productList == null || _productList.Count == 0)
		{
			_modelShop.TryGetProductList(ShopId, out _productList);
			_productList.Sort(_modelShop.ProductListSort);
		}
		return _productList;
	}

	protected void SetQualityColor(EItemQuality eQuality)
	{
		ModelFacade4Lobby.GetModel<ModelLobby>().SwitchScenePrefabVideoByVideoId(E_LobbyScene_Type.Lobby, eQuality switch
		{
			EItemQuality.Blue => 18, 
			EItemQuality.Purple => 17, 
			EItemQuality.Golden => 16, 
			_ => 18, 
		});
	}
}
