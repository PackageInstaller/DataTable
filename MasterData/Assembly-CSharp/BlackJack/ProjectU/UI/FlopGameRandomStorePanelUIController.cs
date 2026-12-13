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

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdateView(FlopGameRandomStoreUITask.RandomStoreItemData _1, bool _1, List<ItemInfo> _1, Func<int, bool> _1, Action _1)
	{
		m_rightGroup.SetToUIStateExtra("OptionalPackage", true);
		m_countGroup.SetToUIStateExtra("Have", true);
		m_buyButtonState.SetToUIStateExtra(_1 ? "Normal" : "Grey");
		if (_1 == null)
		{
			_1();
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.Config.ItemId);
		if (configDataItemInfo != null)
		{
			m_itemTitleText.text = ConfigDataUtils._0024MGb(configDataItemInfo.ItemNameStrKey);
			m_descText.text = FlopGameUtils.GetArtifactDesc(_1.Config.ItemId);
			m_countText.text = _1.Config.Count.ToString();
			m_itemImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			m_itemNum.text = GameStaticVar.gamePlayer._0024Qtd(configDataItemInfo.ID, configDataItemInfo.ItemType).ToString();
			int num = GameStaticVar.gamePlayer._0024fce();
			foreach (ItemInfo item in _1)
			{
				UIUtility.SetItemIcon(m_costIconImage, item.ItemId, item.ItemType);
				int num2 = Mathf.FloorToInt((float)(item.Count * num) / 100f);
				m_costValueText.text = num2.ToString();
				m_costTextGrey.text = num2.ToString();
			}
			Event_OnBuyButtonClickedCallBack = _1;
			Event_OnCloseTask = _1;
		}
		else
		{
			_1();
		}
	}

	public void Clean()
	{
		Event_OnBuyButtonClickedCallBack = null;
		Event_OnCloseTask = null;
	}

	private void OnBuyButtonClicked(UIControllerBase _1)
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
