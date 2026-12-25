using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidBuyUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ValueGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_currencyIconImage;

	[AutoBind("./Detail/ValueGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_currencyCountText;

	[AutoBind("./Detail/ItemIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_itemIconImage;

	[AutoBind("./Detail/ValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_currencyRoot;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_detailText;

	[AutoBind("./Detail/UseButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_confirmBtn;

	[AutoBind("./Detail/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_cancelBtn;

	[AutoBind("./Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./Detail/CountText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_countText;

	public Action actionOnConfirmBtnClicked;

	public Action actionOnCloseBtnClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_confirmBtn.onClick.AddListener(OnConfirmBtnClicked);
		m_cancelBtn.onClick.AddListener(OnCancelBtnClicked);
	}

	public void UpdateView(ItemInfoWithWeight p1, int p2)
	{
		ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(p1.Id);
		m_nameText.text = BagItemHelper._0024TmB(p1.Type, p1.Id);
		m_detailText.text = BagItemHelper._0024tmB(p1.Type, p1.Id);
		m_countText.text = p1.Count.ToString();
		string itemIcon = UIUtility.GetItemIcon(p1.Id, p1.Type);
		m_itemIconImage.sprite = AssetUtility.GetSprite(itemIcon);
		if (configDataMountainItemInfo.Price.Count > 0)
		{
			m_currencyRoot.SetActiveSafely(p2: true);
			ItemInfo itemInfo = configDataMountainItemInfo.Price.get_Item(0);
			string itemIcon2 = UIUtility.GetItemIcon(itemInfo.ItemId, itemInfo.ItemType);
			m_currencyIconImage.sprite = AssetUtility.GetSprite(itemIcon2);
			m_currencyCountText.text = (p1.Count * itemInfo.Count).ToString();
		}
		else
		{
			m_currencyRoot.SetActiveSafely(p2: false);
		}
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void PlayClose(Action p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void OnConfirmBtnClicked()
	{
		if (actionOnConfirmBtnClicked != null)
		{
			actionOnConfirmBtnClicked();
		}
	}

	private void OnCancelBtnClicked()
	{
		if (actionOnCloseBtnClicked != null)
		{
			actionOnCloseBtnClicked();
		}
	}
}
