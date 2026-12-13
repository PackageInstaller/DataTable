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
		m_itemCtrl = UIUtility.AttachCommonItemIconCtrl(m_itemDummy.transform, false, false);
	}

	public void UpdateView(ItemInfoWithWeight _1, int _1)
	{
		m_index = _1;
		m_config = _1;
		ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(_1.Id);
		m_nameText.text = BagItemHelper._0024mKB(_1.Type, _1.Id);
		m_itemCtrl.SetItemInfo(_1.Type, _1.Id, _1.Count.ToString());
		if (configDataMountainItemInfo != null && configDataMountainItemInfo.Price.Count > 0)
		{
			m_currencyRoot.SetActiveSafely(_1: true);
			ItemInfo itemInfo = configDataMountainItemInfo.Price.get_Item(0);
			UIUtility.SetItemIcon(m_currencyIconImage, itemInfo.ItemId, itemInfo.ItemType);
			m_currencyCountText.text = (_1.Count * itemInfo.Count).ToString();
		}
		else
		{
			m_currencyRoot.SetActiveSafely(_1: false);
		}
	}

	public void SetState(EState _1, bool _1 = false, bool _1 = true, Action<bool> _1 = null)
	{
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(_1), _1, _1, _1);
	}

	private void OnBtnClicked()
	{
		if (actionOnClicked != null)
		{
			actionOnClicked(m_config, m_index);
		}
	}

	private string GetStateName(EState _1)
	{
		return _1 switch
		{
			EState.Normal => "Normal", 
			EState.Locked => "PrestigeLocked", 
			EState.SoldOut => "Sellout", 
			_ => string.Empty, 
		};
	}
}
