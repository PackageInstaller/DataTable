using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class BagGiftUITask(string _1) : UITask(typeof(BagGiftUITask).Name)
{
	public enum ItemUseType
	{
		Bag,
		Store
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "BagGiftUI",
			m_layerResPath = ConstDefine.m_bagGiftResPath
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BagGiftUI",
			m_attachPath = "/",
			m_ctrlName = "BagGiftUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BagGiftUIController")
		}
	};

	private BagGiftUIController m_mainCtrl;

	private BagItem m_item;

	private ItemUseType m_userType;

	private FixedStoreItem m_fixStoreItem;

	private int m_storeId;

	private int m_bagBoxCount;

	private int m_selectItemId;

	private List<BagItem> m_bagItems = new List<BagItem>();

	public Action<BagItem, BagItem, int> m_onSelectAction;

	public Action<int, FixedStoreItem, int> m_onBuyAction;

	private List<int> m_funcParams = new List<int>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action m_onPause;

	public static BagGiftUITask StartUITask(BagItem _1, Action<BagItem, BagItem, int> _1 = null, ItemUseType _1 = ItemUseType.Bag, FixedStoreItem _1 = null, int _1 = 0, int _1 = 1, int _1 = 0, Action _1 = null, Action<bool> _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BagGiftUITask).Name);
		uIIntentCustom.SetParam("BagItem", _1);
		uIIntentCustom.SetParam("ItemUseType", _1);
		uIIntentCustom.SetParam("fixStoreItem", _1);
		uIIntentCustom.SetParam("storeId", _1);
		uIIntentCustom.SetParam("BagBoxCount", _1);
		uIIntentCustom.SetParam("SelectItemId", _1);
		uIIntentCustom.SetParam("ActionOnPause", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, _1: true, _1: false, null, _1) is BagGiftUITask bagGiftUITask))
		{
			Debug.LogError("start BagGiftUITask error! ");
			return null;
		}
		bagGiftUITask.m_onSelectAction = _1;
		return bagGiftUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
		if (m_onPause != null)
		{
			Action action = m_onPause;
			m_onPause = null;
			action();
		}
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		foreach (BagItem bagItem in m_bagItems)
		{
			string itemIcon = UIUtility.GetItemIcon(bagItem.m_itemId, bagItem.m_type);
			CollectSprite(m_assets, itemIcon);
		}
		return m_assets;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		UIUtility.SetLayerProperty(MainLayer, 100);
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
			m_mainCtrl = m_uiCtrlArray[0] as BagGiftUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.EventOnClose += MainCtrlOnEventOnClose;
				m_mainCtrl.EventOnItemClick += BagGiftUIController_OnItemClick;
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose -= MainCtrlOnEventOnClose;
			m_mainCtrl.EventOnItemClick -= BagGiftUIController_OnItemClick;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateView(m_bagItems);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		foreach (BagItem bagItem in m_bagItems)
		{
			if (bagItem.m_itemId == m_selectItemId)
			{
				BagGiftUIController_OnItemClick(bagItem);
			}
		}
	}

	private void MainCtrlOnEventOnClose()
	{
		Pause();
	}

	private void BagGiftUIController_OnItemClick(BagItem _1)
	{
		int index = m_bagItems.IndexOf(_1);
		int num = _1?.m_itemId ?? 0;
		if (m_onSelectAction != null)
		{
			Debug.Log($"BagGiftUITask OnItemClick Select itemId:{num} index:{index}, boxItemId:{m_item.m_itemId}");
			m_onSelectAction(m_item, _1, index);
		}
		else if (m_userType == ItemUseType.Store && m_item.ItemConfig.FunType == ItemFunType.ItemFunType_SelfSelectedBox && m_fixStoreItem != null)
		{
			Debug.Log($"BagGiftUITask OnItemClick Store itemId:{num} index:{index}, boxItemId:{m_item.m_itemId}, storeItemId:{m_fixStoreItem._0024JHb()}");
			DateTime dateTime = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024Jpd() : DateTime.Now);
			List<int> list = new List<int>();
			list.Add(m_fixStoreItem._0024JHb());
			list.Add(m_fixStoreItem._0024lHb(dateTime));
			list.Add((int)m_fixStoreItem._0024KHb());
			BagUseDescUITask.StartUITask(_1, m_item, ItemUseType.Store, () =>
			{
				OnBuyTreasureItem(index);
			}, list);
		}
		else
		{
			m_funcParams.Clear();
			m_funcParams.Add(index);
			Debug.Log($"BagGiftUITask OnItemClick Use itemId:{num} index:{index}, boxItemId:{m_item.m_itemId}, useType:{m_userType}, count:{m_bagBoxCount}");
			BagUseDescUITask.StartUITask(_1, m_item, m_userType, null, m_funcParams, m_bagBoxCount);
		}
	}

	private void OnBuyTreasureItem(int _1)
	{
		if (m_bagItems.Count > _1)
		{
			m_bagItems.get_Item(_1);
		}
		if (m_onBuyAction != null)
		{
			m_onBuyAction(_1, m_fixStoreItem, m_storeId);
		}
		Pause();
		UIManager.Instance.PauseUITask(typeof(BagUseDescUITask).Name);
	}

	private void InitIntent(UIIntentCustom _1)
	{
		if (_1 == null)
		{
			return;
		}
		m_item = _1.GetClassParam<BagItem>("BagItem");
		m_userType = _1.GetStructParam<ItemUseType>("ItemUseType");
		m_fixStoreItem = _1.GetClassParam<FixedStoreItem>("fixStoreItem");
		m_storeId = _1.GetStructParam<int>("storeId");
		m_bagBoxCount = _1.GetStructParam<int>("BagBoxCount");
		m_selectItemId = _1.GetStructParam<int>("SelectItemId");
		m_onPause = _1.GetClassParam<Action>("ActionOnPause");
		if (m_userType == ItemUseType.Store)
		{
			if (m_item.ItemConfig.FunType == ItemFunType.ItemFunType_SelfSelectedBox && m_item.ItemConfig.FunParams.Count > 0)
			{
				ConfigDataSelfSelectedBoxInfo configDataSelfSelectedBoxInfo = ConfigDataLoader.Instance.GetConfigDataSelfSelectedBoxInfo(m_item.ItemConfig.FunParams.get_Item(0));
				if (configDataSelfSelectedBoxInfo != null)
				{
					CommonLogicUtil.ConvertItemsToBagItemBase(configDataSelfSelectedBoxInfo.InnerItems, out m_bagItems);
				}
			}
		}
		else
		{
			ConfigDataTreasureBoxItemInfo configDataTreasureBoxItemInfo = ConfigDataLoader.Instance.GetConfigDataTreasureBoxItemInfo(m_item.m_itemId);
			if (configDataTreasureBoxItemInfo != null)
			{
				CommonLogicUtil.ConvertItemsToBagItemBase(configDataTreasureBoxItemInfo.Items, out m_bagItems, m_bagBoxCount);
			}
		}
	}
}
