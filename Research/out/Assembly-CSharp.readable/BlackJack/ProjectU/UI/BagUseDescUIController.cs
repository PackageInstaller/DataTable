using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class BagUseDescUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./Detail/DescScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_descScrollView;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./Detail/ButtonGroup/BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buyButton;

	[AutoBind("./Detail/ButtonGroup/BuyButton/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buyValueTxt;

	[AutoBind("./Detail/ButtonGroup/BuyButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_buyIconImg;

	[AutoBind("./Detail/ButtonGroup/GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_getButton;

	[AutoBind("./Detail/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonState;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_desctText;

	[AutoBind("./Detail/ValueGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./Detail/ValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_countValueGo;

	[AutoBind("./Detail/BGImages/ValueBGImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_valueTextBg;

	public event Action EventOnClose;

	public event Action EventOnBuy;

	public event Action EventOnGet;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(BagItem p1, BagGiftUITask.ItemUseType p2, List<int> p3)
	{
		m_itemCtrl.SetItemInfo(p1);
		m_itemCtrl.SetActiveSafely(p2: true);
		m_nameText.text = UIUtility.GetItemName(p1.m_itemId, p1.m_type);
		m_desctText.text = UnderscoreLinkText.ReplaceLink(UIUtility.GetItemDesc(p1.m_itemId, p1.m_type));
		m_valueText.text = BagUtilty.GetItemNum(p1.m_itemId, p1.m_type).ToString();
		m_countValueGo.SetActiveSafely(!ShouldHideBagCount(p1.ItemConfig));
		m_valueTextBg.SetActiveSafely(!ShouldHideBagCount(p1.ItemConfig));
		m_buttonState.SetToUIStateExtra((p2 == BagGiftUITask.ItemUseType.Bag) ? "Get" : "Buy");
		ResetScrollViewToTop();
		if (p2 != BagGiftUITask.ItemUseType.Store)
		{
			return;
		}
		if (p3.Count > 1)
		{
			m_buyValueTxt.text = p3.get_Item(1).ToString();
		}
		if (p3.Count > 2)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p3.get_Item(2));
			if (configDataItemInfo != null)
			{
				m_buyIconImg.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_buyButton.onClick.AddListener(OnBuyCb);
		m_getButton.onClick.AddListener(OnGetCb);
		m_blackBGButton.onClick.AddListener(OnBackCb);
		m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummy.transform, null);
	}

	private bool ShouldHideBagCount(ConfigDataItemInfo p1)
	{
		if (!p1.Hidden)
		{
			return p1.DirectUse;
		}
		return true;
	}

	private void OnBackCb()
	{
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}

	private void OnBuyCb()
	{
		if (EventOnBuy != null)
		{
			EventOnBuy();
		}
	}

	private void OnGetCb()
	{
		if (EventOnGet != null)
		{
			EventOnGet();
		}
	}

	public void ResetScrollViewToTop()
	{
		m_descScrollView.normalizedPosition = Vector2.one;
	}
}
