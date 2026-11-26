using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

[CSPage("PageMallBuyTip")]
public class PageMallBuyTip : Page, ITopBarRefreshable, IEscSystem, IUISystem
{
	public enum EGamepadConfigType
	{
		Item,
		Gift,
		GiftNav,
		ItemLocked
	}

	protected const string MODULE_MALL_BUY_TIP = "moduleMallBuyTip";

	protected UIBindingBinderWrap<ModuleMallBuyTip> m_moduleMallBuyTip;

	protected const string INPUT_ACTION_BINDING = "inputActionBinding";

	protected UIInputActionBinding m_inputActionBinding;

	private ModuleMallBuyTip buyTipModule;

	private List<int> m_resBarItemTplIdList;

	private List<List<int>> m_costIdList;

	public static readonly Dictionary<EGamepadConfigType, GamepadConfigGroupInfo> GamepadConfigs = new Dictionary<EGamepadConfigType, GamepadConfigGroupInfo>
	{
		[EGamepadConfigType.Item] = new GamepadConfigGroupInfo
		{
			areaName = "mallBuyTipItemArea",
			shortCutGroupName = "mallBuyTipItemAreaSCGroup"
		},
		[EGamepadConfigType.Gift] = new GamepadConfigGroupInfo
		{
			areaName = "mallBuyTipGiftArea",
			shortCutGroupName = "mallBuyTipGiftAreaSCGroup"
		},
		[EGamepadConfigType.GiftNav] = new GamepadConfigGroupInfo
		{
			areaName = "mallBuyTipGiftNavArea",
			shortCutGroupName = "mallBuyTipGiftNavAreaSCGroup"
		},
		[EGamepadConfigType.ItemLocked] = new GamepadConfigGroupInfo
		{
			areaName = "mallBuyTipItemArea",
			shortCutGroupName = "mallBuyTipGiftAreaSCGroup"
		}
	};

	private EGamepadConfigType m_activeGamepadConfig;

	public override void BindComponent()
	{
		base.BindComponent();
		m_inputActionBinding = bind.GetComponent<UIInputActionBinding>("inputActionBinding");
		m_moduleMallBuyTip = new UIBindingBinderWrap<ModuleMallBuyTip>("moduleMallBuyTip", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleMallBuyTip.Dispose();
	}

	public override void Created()
	{
		buyTipModule = m_moduleMallBuyTip.Value;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		ShopBuyTipOptions shopBuyTipOptions = options as ShopBuyTipOptions;
		buyTipModule.SetOptionData(shopBuyTipOptions, OnClosePage);
		m_resBarItemTplIdList = shopBuyTipOptions.resBarItemTplIdList;
		if (shopBuyTipOptions.isPurchase)
		{
			m_costIdList = null;
		}
		else if (shopBuyTipOptions.isNoneMallGoods)
		{
			m_costIdList = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(shopBuyTipOptions.goodsId).costId;
		}
		else
		{
			m_costIdList = TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(shopBuyTipOptions.goodsId).costId;
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_activeGamepadConfig = (EGamepadConfigType)buyTipModule.GetCurrentGamepadConfig();
		if (m_activeGamepadConfig == EGamepadConfigType.Item && options is ShopBuyTipOptions { lockActive: not false })
		{
			m_activeGamepadConfig = EGamepadConfigType.ItemLocked;
		}
		if (GamepadConfigs.TryGetValue(m_activeGamepadConfig, out var value))
		{
			m_inputActionBinding.m_DefaultAreaName = value.areaName;
		}
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_L3, OnGiftNavFocusToggle);
		UIManager.RegisterEvent(EUIStatus.Showed, OnPageShowed);
		AudioManager.Play("Play_SFX_System_UI_Store_PopUp");
	}

	public void OnClosePage()
	{
		OnClose();
	}

	public override void OnClose()
	{
		UIManager.UnregisterEvent(EUIStatus.Showed, OnPageShowed);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_L3, OnGiftNavFocusToggle);
		UIManager.Close(name);
	}

	public void OnRefreshTopBar()
	{
		InitCurrencyList();
		AzurWorld.IntegrateMgr.TopBarModule?.SetTopBarCloseFunc(buyTipModule.OnClickClose);
	}

	private void InitCurrencyList()
	{
		if (m_resBarItemTplIdList != null && m_resBarItemTplIdList.Count > 0)
		{
			AzurWorld.IntegrateMgr.TopBarModule.SetResourcesByResList(m_resBarItemTplIdList);
		}
		else
		{
			List<List<int>> costIdList = m_costIdList;
			if (costIdList != null && costIdList.Count > 0)
			{
				List<int> list = new List<int>();
				foreach (List<int> costId in m_costIdList)
				{
					if (costId != null && costId.Count > 1 && costId.get_Item(1) > 0)
					{
						int resourceIdByItemId = GameUtil.GetResourceIdByItemId(costId.get_Item(1));
						if (resourceIdByItemId > 0)
						{
							list.Add(resourceIdByItemId);
						}
					}
				}
				AzurWorld.IntegrateMgr.TopBarModule.SetResourcesByResList(list);
			}
		}
		AzurWorld.IntegrateMgr.TopBarModule.SetResourceVisible(isShow: true);
	}

	private void OnPageShowed(EUIStatus id, VarList args)
	{
		string text = args.GetString(0);
		if (text == "PageHomeShop")
		{
			UIManager.Close(name);
		}
		else if (text.Equals(name, StringComparison.OrdinalIgnoreCase))
		{
			RefreshGamepadConfig();
		}
	}

	private void RefreshGamepadConfig()
	{
		GamepadConfigHelper.RefreshGamepadConfig(GamepadConfigs, m_activeGamepadConfig, name);
	}

	public void OnEsc()
	{
		if (m_activeGamepadConfig == EGamepadConfigType.GiftNav)
		{
			m_activeGamepadConfig = EGamepadConfigType.Gift;
			RefreshGamepadConfig();
		}
		else
		{
			OnClosePage();
		}
	}

	private void OnGiftNavFocusToggle(bool isPress)
	{
		if (UIManager.GetTopPage(EUIGroup.Stack) == this && m_activeGamepadConfig != EGamepadConfigType.Item && m_activeGamepadConfig != EGamepadConfigType.ItemLocked)
		{
			if (m_activeGamepadConfig == EGamepadConfigType.GiftNav)
			{
				m_activeGamepadConfig = EGamepadConfigType.Gift;
			}
			else
			{
				m_activeGamepadConfig = EGamepadConfigType.GiftNav;
			}
			RefreshGamepadConfig();
		}
	}
}
