#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Model;

namespace CSnap.Client;

public class ActivityMouldShopItem : ActivityMouldBase
{
	private MonoActivityMouldShopItem _monoData;

	private ModelShop _modelShop;

	private const ShopUIStyle StoreUIStyle = ShopUIStyle.Normal;

	private List<int> _productList = new List<int>();

	protected override void OnMouldInit()
	{
		base.OnMouldInit();
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityMouldShopItem>();
		}
	}

	protected override void OnMouldDispose()
	{
		base.OnMouldDispose();
		_monoData.scrollList.Clear();
	}

	public override void __RefreshUI()
	{
		int activityShopId = _modelShop.GetActivityShopId(_actId, ShopUIStyle.Normal);
		if (_modelShop.TryGetProductList(activityShopId, out _productList))
		{
			if (_productList.Count < 1)
			{
				CSnapLogInstance.Error("配表配置错误，必须至少有1个");
				return;
			}
			_productList.Sort(_modelShop.ProductListSort);
			_monoData.scrollList.UpdateScrollView(_productList);
		}
	}
}
