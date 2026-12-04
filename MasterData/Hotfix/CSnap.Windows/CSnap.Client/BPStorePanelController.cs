using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class BPStorePanelController : APanelController
{
	private MonoBPStorePanelController monoData;

	private StoreViewBase _storeView;

	private ModelShop _modelShop;

	private const ShopUIStyle StoreUIStyle = ShopUIStyle.Normal;

	private int _actId;

	private int _curShopId;

	protected override void OnOpen()
	{
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (Data != null)
		{
			ActivityParamData activityParamData = Data as ActivityParamData;
			_actId = activityParamData.actId;
			_curShopId = _modelShop.GetActivityShopId(_actId, ShopUIStyle.Normal);
		}
		_storeView.ViewInit();
		_storeView.SetShopUIStyle(ShopUIStyle.Normal);
		_storeView.SetShopId(_curShopId);
		_storeView.RefreshUI();
	}

	protected override void OnClose()
	{
		_storeView.ViewDispose();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBPStorePanelController>();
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
