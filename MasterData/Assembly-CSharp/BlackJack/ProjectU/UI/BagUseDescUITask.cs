using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class BagUseDescUITask(string _1) : UITask(typeof(BagUseDescUITask).Name)
{
	private Action OnConfirm;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "BagUseDescUI",
			m_layerResPath = ConstDefine.m_bagItemDescResPath
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BagUseDescUI",
			m_attachPath = "/",
			m_ctrlName = "BagUseDescUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BagUseDescUIController")
		}
	};

	private BagUseDescUIController m_mainCtrl;

	private BagGiftUITask.ItemUseType m_userType;

	private BagItem m_bagItem;

	private BagItem m_boxItem;

	private List<int> m_params = new List<int>();

	private int m_boxItemCount;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BagUseDescUITask StartUITask(BagItem _1, BagItem _1, BagGiftUITask.ItemUseType _1, Action _1 = null, List<int> _1 = null, int _1 = 1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BagUseDescUITask).Name);
		uIIntentCustom.SetParam("BagItem", _1);
		uIIntentCustom.SetParam("BoxItem", _1);
		uIIntentCustom.SetParam("ItemUseType", _1);
		uIIntentCustom.SetParam("FuncParams", _1);
		uIIntentCustom.SetParam("BoxItemCount", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is BagUseDescUITask bagUseDescUITask))
		{
			Debug.LogError("start BagUseDescUITask error! ");
			return null;
		}
		bagUseDescUITask.OnConfirm = _1;
		return bagUseDescUITask;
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
		if (m_bagItem != null)
		{
			string itemIcon = UIUtility.GetItemIcon(m_bagItem.m_itemId, m_bagItem.m_type);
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
			m_mainCtrl = m_uiCtrlArray[0] as BagUseDescUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.EventOnClose += BagUseDescUIController_OnClose;
				m_mainCtrl.EventOnGet += BagUseDescUIController_OnGet;
				m_mainCtrl.EventOnBuy += BagUseDescUIController_OnBuy;
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose -= BagUseDescUIController_OnClose;
			m_mainCtrl.EventOnGet -= BagUseDescUIController_OnGet;
			m_mainCtrl.EventOnBuy -= BagUseDescUIController_OnBuy;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateView(m_bagItem, m_userType, m_params);
	}

	protected override void PostUpdateView()
	{
	}

	private void BagUseDescUIController_OnClose()
	{
		Pause();
	}

	private void BagUseDescUIController_OnGet()
	{
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_ItemLock, m_boxItem.m_itemId))
		{
			return;
		}
		ItemUseNetTask itemUseNetTask = new ItemUseNetTask(m_boxItem.m_itemId, m_boxItem.m_type, m_boxItemCount, 0, m_params);
		itemUseNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemUseNetTask { IsNetworkError: false } itemUseNetTask2)
			{
				if (itemUseNetTask2.Result == 0)
				{
					Pause();
					UIManager.Instance.FindUITaskWithName(typeof(BagGiftUITask).Name)?.Pause();
					List<BagItem> items = itemUseNetTask2.Items;
					ShowRewardUITask.StartUITask(items, _1: false, () =>
					{
						if (items.Any((BagItem bagItem) => bagItem.m_type == ItemType.ItemType_Soul))
						{
							BagUtilty.TryShowBagSoulFullWarning(CurrentIntent);
						}
					});
					Singleton<EventManager>.Instance._0024RNb(EventID.Bag_ItemChange);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(itemUseNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("CharacterAddExpUIController_OnHeroAddExp is null or error !");
			}
		};
		itemUseNetTask.Start();
	}

	private void BagUseDescUIController_OnBuy()
	{
		if (OnConfirm != null)
		{
			OnConfirm();
		}
	}

	private void InitIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_bagItem = _1.GetClassParam<BagItem>("BagItem");
			m_boxItem = _1.GetClassParam<BagItem>("BoxItem");
			m_userType = _1.GetStructParam<BagGiftUITask.ItemUseType>("ItemUseType");
			m_params = _1.GetClassParam<List<int>>("FuncParams");
			m_boxItemCount = _1.GetStructParam<int>("BoxItemCount");
		}
	}
}
