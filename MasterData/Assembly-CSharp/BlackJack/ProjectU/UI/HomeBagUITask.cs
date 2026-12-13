using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class HomeBagUITask(string _1) : UITask(typeof(HomeBagUITask).Name)
{
	public HomeBagUIController m_mainCtrl;

	private ItemType m_displayType = ItemType.ItemType_HomeGift;

	private HomeUpgradeBtnUIController m_upgradebtnCtrl;

	private List<BagItem> m_bagCache = new List<BagItem>();

	private BagItem m_clickBagItemBase;

	private PlayerCurrencyUIController m_currencyCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "HomeBagUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeStoreageUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HomeBagUI",
			m_attachPath = "/",
			m_ctrlName = "HomeBagUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HomeBagUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "HomeBagUI",
			m_attachPath = "./PlayerCurrency",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCurrencyUIController"),
			m_ctrlName = "PlayerCurrencyUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HomeBagUITask StartUITask(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(HomeBagUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is HomeBagUITask result))
		{
			Debug.LogError("start HomeBagUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		HomeBGMHelper.PlayHomeBGM();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		HomeBGMHelper.PlayHomeBGM();
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_bagCache.Clear();
		if (m_displayType == ItemType.ItemType_HomeGift && !HomeUtility.IsHomeReputationOpen())
		{
			m_displayType = ItemType.ItemType_HomeIngredient;
		}
		IEnumerable<BagItem> collection = m_playerContext.GamePlayer._0024Rtd<BagItem>(m_displayType);
		m_bagCache.AddRange(collection);
		if (m_displayType == ItemType.ItemType_HomeGift)
		{
			IEnumerable<BagItem> enumerable = m_playerContext.GamePlayer._0024Rtd<BagItem>(ItemType.ItemType_HomeFood);
			if (enumerable != null)
			{
				m_bagCache.AddRange(enumerable);
			}
		}
		m_bagCache.Sort(SortBagItems);
	}

	private int SortBagItems(BagItem _1, BagItem _1)
	{
		return _1.m_itemId - _1.m_itemId;
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		foreach (BagItem item in m_bagCache)
		{
			string itemIcon = UIUtility.GetItemIcon(item.m_itemId, item.m_type);
			CollectSprite(m_assets, itemIcon);
		}
		return m_assets;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as HomeBagUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_backButton", OnBack);
				m_mainCtrl.EventToggleCb += OnToggleCb;
			}
			m_currencyCtrl = m_uiCtrlArray[1] as PlayerCurrencyUIController;
			if (m_currencyCtrl != null)
			{
				m_currencyCtrl.InitCurrencyInfo(ShowCurrencyType.Crystal, ShowCurrencyType.Home);
				m_currencyCtrl.m_belongTask = this;
			}
			m_upgradebtnCtrl = HomeUpgradeBtnUIController.CreateItemIcon(m_mainCtrl.m_homeCommonUpgradeDummy.transform, m_currIntent, HomeBuildingType.HomeBuildingType_WareHouse, null);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		m_mainCtrl.EventToggleCb -= OnToggleCb;
		base.ClearAllContextAndRes();
	}

	private void OnBack(UIControllerBase _1)
	{
		Stop();
		ReturnPrevUITask();
	}

	private void OnToggleCb(ItemType _1)
	{
		m_displayType = _1;
		m_clickBagItemBase = null;
		StartUpdatePipeLine();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateView(m_displayType, m_bagCache, m_clickBagItemBase);
		if (m_clickBagItemBase == null)
		{
			m_mainCtrl.ResetScrollViewToTop();
		}
		m_upgradebtnCtrl.SetInfo(m_currIntent, HomeBuildingType.HomeBuildingType_WareHouse);
	}

	protected override void PostUpdateView()
	{
	}
}
