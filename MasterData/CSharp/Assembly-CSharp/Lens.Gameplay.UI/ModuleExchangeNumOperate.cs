using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleExchangeNumOperate : UIModule
{
	protected const string NAME = "name";

	protected const string PRICE_UP_DOWN = "priceUpDown";

	protected const string PRICE = "price";

	protected const string CONFIRM_CLICK = "confirmClick";

	protected const string SELECT_NUM = "selectNum";

	protected const string SELECT_NUM_MOBILE = "selectNumMobile";

	protected LTextMeshProUGUIBinderWrap<string> m_name;

	protected UIBindingBinderWrap<PriceUpDownCommonUI> m_priceUpDown;

	protected UIBindingBinderWrap<PriceShowCommonUI> m_price;

	protected LButtonBinderWrap<UnityAction> m_confirmClick;

	protected UIBindingBinderWrap<ModuleSelectNum> m_selectNum;

	protected UIBindingBinderWrap<ModuleSelectNum> m_selectNumMobile;

	private const float LONG_PRESS_SPEED_UP_1_TIME = 1.5f;

	private const float LONG_PRESS_SPEED_UP_2_TIME = 3f;

	private const float LONG_PRESS_STEP_PERCENT_1 = 0.01f;

	private const float LONG_PRESS_STEP_PERCENT_2 = 0.03f;

	private const float LONG_PRESS_STEP_MAX_PERCENT = 0.05f;

	private HomeExchangeBagItemData m_data;

	private int maxNum;

	private int currentNum;

	private int m_itemPrice;

	private Action m_closeCallback;

	private float m_longPressStartTime = -1f;

	private int m_longPressDirection;

	public override void BindComponent()
	{
		base.BindComponent();
		m_name = new LTextMeshProUGUIBinderWrap<string>("name", bind);
		m_priceUpDown = new UIBindingBinderWrap<PriceUpDownCommonUI>("priceUpDown", bind, this);
		m_price = new UIBindingBinderWrap<PriceShowCommonUI>("price", bind, this);
		m_confirmClick = new LButtonBinderWrap<UnityAction>("confirmClick", bind);
		m_selectNum = new UIBindingBinderWrap<ModuleSelectNum>("selectNum", bind, this);
		m_selectNumMobile = new UIBindingBinderWrap<ModuleSelectNum>("selectNumMobile", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_priceUpDown.Dispose();
		m_price.Dispose();
		m_selectNum.Dispose();
		m_selectNumMobile.Dispose();
	}

	public override void Created()
	{
		m_confirmClick.Add = OnConfirmClick;
	}

	private void OnConfirmClick()
	{
		StoreManager.GetStore<HomeStore>().ExchangeModule.ReqAddExchangeBoxItem(m_data.id, currentNum, m_data.guid);
		UIManager.Close("pageTipBubbleNew");
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		ModuleExchangeNumOperateOption moduleExchangeNumOperateOption = options as ModuleExchangeNumOperateOption;
		m_closeCallback = moduleExchangeNumOperateOption.OnCloseCallback;
		maxNum = ((moduleExchangeNumOperateOption.maxNum > 0) ? moduleExchangeNumOperateOption.maxNum : moduleExchangeNumOperateOption.data.num);
		if (!AppConfigManager.IsMobilePlatformForUI)
		{
			m_selectNum.Value.initModule(ChangeNum, OnConfirmClick, maxNum);
		}
		else
		{
			m_selectNumMobile.Value.initModule(ChangeNum, OnConfirmClick, maxNum);
		}
		m_selectNum.Value.gameObject.ActiveTrans(!AppConfigManager.IsMobilePlatformForUI);
		m_selectNumMobile.Value.gameObject.ActiveTrans(AppConfigManager.IsMobilePlatformForUI);
		SetData(moduleExchangeNumOperateOption.data);
	}

	public override void Destroy()
	{
		m_closeCallback?.Invoke();
		m_closeCallback = null;
		base.Destroy();
	}

	public void SetData(HomeExchangeBagItemData data)
	{
		m_data = data;
		m_itemPrice = Mathf.CeilToInt((float)(data.config.price * (100 + data.finalPriceChangePercent)) / 100f);
		ChangeNum(1);
		Refresh();
	}

	public void Refresh()
	{
		TDHomeExchangeItem config = m_data.config;
		RewardData data = new RewardData
		{
			itemId = config.itemId,
			itemType = config.type
		};
		m_name.Value = RewardUtil.GetRewardName(data);
		int finalPriceChangePercent = m_data.finalPriceChangePercent;
		m_priceUpDown.Value.Refresh(finalPriceChangePercent);
	}

	private void ChangeNum(int num)
	{
		if (m_data.id != 0)
		{
			currentNum = Math.Clamp(num, 1, maxNum);
			int itemNum = m_itemPrice * currentNum;
			RewardData data = new RewardData
			{
				itemId = 103,
				itemType = 10,
				itemNum = itemNum
			};
			m_price.Value.Refresh(data);
		}
	}
}
