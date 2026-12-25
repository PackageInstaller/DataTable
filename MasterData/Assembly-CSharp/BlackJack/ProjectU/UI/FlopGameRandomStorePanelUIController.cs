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

public class FlopGameRandomStorePanelUIController : UIControllerBase
{
	private Func<int, bool> Event_OnBuyButtonClickedCallBack;

	private Action Event_OnCloseTask;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGButton;

	[AutoBind("./Detail/RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightGroup;

	[AutoBind("./Detail/RightGroup/OptionalPackageDesc/DescScorllViewList/ViewPort/Contect/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Detail/RightGroup/OptionalPackageDesc/ButtonGroup/CancelButotn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Detail/RightGroup/OptionalPackageDesc/ButtonGroup/BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buyButton;

	[AutoBind("./Detail/LeftPanel/ItemGroup/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemImage;

	[AutoBind("./Detail/LeftPanel/ItemGroup/ItemImage/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countText;

	[AutoBind("./Detail/LeftPanel/TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemTitleText;

	[AutoBind("./Detail/LeftPanel/ItemGroup/CountGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemNum;

	[AutoBind("./Detail/RightGroup/OptionalPackageDesc/ButtonGroup/BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_buyButtonState;

	[AutoBind("./Detail/RightGroup/OptionalPackageDesc/ButtonGroup/BuyButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_costIconImage;

	[AutoBind("./Detail/RightGroup/OptionalPackageDesc/ButtonGroup/BuyButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costValueText;

	[AutoBind("./Detail/LeftPanel/ItemGroup/CountGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_countGroup;

	[AutoBind("./Detail/RightGroup/OptionalPackageDesc/ButtonGroup/BuyButton/TextGrey", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_costTextGrey;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_buyButton", OnBuyButtonClicked);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdateView(FlopGameRandomStoreUITask.RandomStoreItemData p1, bool p2, List<ItemInfo> p3, Func<int, bool> p4, Action p5)
	{
		m_rightGroup.SetToUIStateExtra("OptionalPackage", p2: true);
		m_countGroup.SetToUIStateExtra("Have", p2: true);
		m_buyButtonState.SetToUIStateExtra(p2 ? "Normal" : "Grey");
		if (p1 == null)
		{
			p5();
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.Config.ItemId);
		if (configDataItemInfo != null)
		{
			m_itemTitleText.text = ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey);
			m_descText.text = FlopGameUtils.GetArtifactDesc(p1.Config.ItemId);
			m_countText.text = p1.Config.Count.ToString();
			m_itemImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			m_itemNum.text = GameStaticVar.gamePlayer._0024Sud(configDataItemInfo.ID, configDataItemInfo.ItemType).ToString();
			int num = GameStaticVar.gamePlayer._0024hde();
			foreach (ItemInfo item in p3)
			{
				UIUtility.SetItemIcon(m_costIconImage, item.ItemId, item.ItemType);
				int num2 = Mathf.FloorToInt((float)(item.Count * num) / 100f);
				m_costValueText.text = num2.ToString();
				m_costTextGrey.text = num2.ToString();
			}
			Event_OnBuyButtonClickedCallBack = p4;
			Event_OnCloseTask = p5;
		}
		else
		{
			p5();
		}
	}

	public void Clean()
	{
		Event_OnBuyButtonClickedCallBack = null;
		Event_OnCloseTask = null;
	}

	private void OnBuyButtonClicked(UIControllerBase p1)
	{
		bool flag = true;
		if (Event_OnBuyButtonClickedCallBack != null)
		{
			flag = Event_OnBuyButtonClickedCallBack(1);
		}
		if (flag && Event_OnCloseTask != null)
		{
			Event_OnCloseTask();
		}
	}
}
