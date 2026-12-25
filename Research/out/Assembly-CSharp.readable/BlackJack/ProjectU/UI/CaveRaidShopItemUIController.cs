using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidShopItemUIController : UIControllerBase
{
	public enum EState
	{
		Normal,
		Locked,
		SoldOut
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	[AutoBind("./ValueGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_currencyIconImage;

	[AutoBind("./ValueGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_currencyCountText;

	[AutoBind("./ValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_currencyRoot;

	[AutoBind("./NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy;

	public Action<ItemInfoWithWeight, int> actionOnClicked;

	private CommonItemIconUIController m_itemCtrl;

	private ItemInfoWithWeight m_config;

	private int m_index;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnBtnClicked);
		m_itemCtrl = UIUtility.AttachCommonItemIconCtrl(m_itemDummy.transform, p2: false, p3: false);
	}

	public void UpdateView(ItemInfoWithWeight p1, int p2)
	{
		m_index = p2;
		m_config = p1;
		ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(p1.Id);
		m_nameText.text = BagItemHelper._0024TmB(p1.Type, p1.Id);
		m_itemCtrl.SetItemInfo(p1.Type, p1.Id, p1.Count.ToString());
		if (configDataMountainItemInfo != null && configDataMountainItemInfo.Price.Count > 0)
		{
			m_currencyRoot.SetActiveSafely(p2: true);
			ItemInfo itemInfo = configDataMountainItemInfo.Price.get_Item(0);
			UIUtility.SetItemIcon(m_currencyIconImage, itemInfo.ItemId, itemInfo.ItemType);
			m_currencyCountText.text = (p1.Count * itemInfo.Count).ToString();
		}
		else
		{
			m_currencyRoot.SetActiveSafely(p2: false);
		}
	}

	public void SetState(EState p1, bool p2 = false, bool p3 = true, Action<bool> p4 = null)
	{
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(p1), p2, p3, p4);
	}

	private void OnBtnClicked()
	{
		if (actionOnClicked != null)
		{
			actionOnClicked(m_config, m_index);
		}
	}

	private string GetStateName(EState p1)
	{
		return p1 switch
		{
			EState.Normal => "Normal", 
			EState.Locked => "PrestigeLocked", 
			EState.SoldOut => "Sellout", 
			_ => string.Empty, 
		};
	}
}
