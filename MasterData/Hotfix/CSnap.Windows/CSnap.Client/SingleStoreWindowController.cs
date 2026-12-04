using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class SingleStoreWindowController : AWindowController
{
	private MonoSingleStoreWindowController monoData;

	private StoreViewBase _storeView;

	private ModelShop _modelShop;

	private ComResourceBtnItemView _resourcesCommonItemView;

	private const ShopUIStyle StoreUIStyle = ShopUIStyle.Normal;

	private int _curShopId;

	protected override void OnOpen()
	{
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (_resourcesCommonItemView == null)
		{
			_resourcesCommonItemView = monoData.transResource.GetComponent<ComResourceBtnItemView>();
		}
		if (Data != null)
		{
			StoreParameterData storeParameterData = Data as StoreParameterData;
			_curShopId = storeParameterData.shopId;
		}
		_storeView.ViewInit();
		_storeView.SetShopUIStyle(ShopUIStyle.Normal);
		_storeView.SetShopId(_curShopId);
		_storeView.RefreshUI();
		ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(_curShopId);
		if (shopList != null && _resourcesCommonItemView != null && shopList.ResourceId > 0)
		{
			_resourcesCommonItemView.SetResourceBarId(shopList.ResourceId);
		}
	}

	protected override void OnClose()
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSingleStoreWindowController>();
		}
		if (_storeView == null)
		{
			_storeView = monoData.transStore2View.GetComponent<StoreViewBase>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
