using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StorePrivilegeWareItem : StoreItem<PrivilegeWareItemData>, IPointerClickHandler, IEventSystemHandler
{
	public Action<StorePrivilegeWareItem> BuyOperation;

	public GameObject spineObj;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgIcon;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDes;

	[AutoBind("./ValueGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue;

	[AutoBind("./ValueGroup/SymbolText/SparImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_sparImage;

	[AutoBind("./ValueGroup/MoneyIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgVoucher;

	[AutoBind("./ValueGroup/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_txtVoucher;

	[AutoBind("./ValueGroup/SymbolText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_txtSymbol;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRedMark;

	[AutoBind("./SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goSpineDummy;

	[AutoBind("./InEffectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goInEffect;

	[AutoBind("./ValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonStateCtrl;

	[AutoBind("./ValueGroup/FoldGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_discountRoot;

	[AutoBind("./ValueGroup/FoldGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_discountText;

	public override void FillItem(PrivilegeWareItemData _1)
	{
		base.FillItem(_1);
		if (spineObj != null)
		{
			UnityEngine.Object.Destroy(spineObj);
			spineObj = null;
		}
		m_discountRoot.SetActiveSafely(_1: false);
		ConfigDataMonthCardInfo configDataMonthCardInfo = ConfigDataLoader.Instance.GetConfigDataMonthCardInfo(_1.ItemCfg.GiftParams1);
		if (configDataMonthCardInfo == null)
		{
			return;
		}
		m_txtName.text = ConfigDataUtils._0024MGb(_1.ItemCfg.NameStrKey);
		m_txtDes.text = configDataMonthCardInfo.SimpleDesc;
		if (_1.ItemCfg.Price > 0.0)
		{
			m_txtValue.text = _1.ItemCfg.Price.ToString("0.##");
			m_buttonStateCtrl.SetToUIStateExtra("Cash");
		}
		else
		{
			m_buttonStateCtrl.SetToUIStateExtra("Spar");
			ItemInfo itemInfo = ((configDataMonthCardInfo.NeedItems.Count > 0) ? configDataMonthCardInfo.NeedItems.get_Item(0) : null);
			m_txtValue.text = ((itemInfo != null) ? itemInfo.Count.ToString() : "0");
			ConfigDataItemInfo configDataItemInfo = ((itemInfo != null) ? ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId) : null);
			m_sparImage.sprite = ((configDataItemInfo != null) ? AssetUtility.GetSprite(configDataItemInfo.ItemIcon) : null);
			if (Math.Abs(_1.ItemCfg.Discount) > 0.001)
			{
				m_discountRoot.SetActiveSafely(_1: true);
				m_discountText.text = _1.ItemCfg.Discount.ToString("0.#");
			}
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(configDataMonthCardInfo.Spine);
		if (asset != null)
		{
			spineObj = GameObjectInstanteUtil.Instantiate(asset);
			if (spineObj != null)
			{
				spineObj.SetParent(m_goSpineDummy.gameObject);
				spineObj.transform.localPosition = Vector3.zero;
				spineObj.transform.localScale = Vector3.one;
			}
		}
		int num = GameDoPay.PDSDKGetGoods().FindIndex((GameDoPay.PDSDKGood pDSDKGood) => pDSDKGood.m_registerID == _1.ItemCfg.GoodsRegisterId);
		if (num >= 0)
		{
			GameDoPay.PDSDKGetGoods().get_Item(num);
		}
		MonthCard monthCard = PlayerContext.GamePlayer._0024aZD(_1.ItemCfg.GiftParams1);
		m_goRedMark.SetActiveSafely(_1: false);
		if (monthCard != null)
		{
			if (Singleton<RedPointSystem>.Instance._0024Ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_PRI)) > 0)
			{
				TimeSpan timeSpan = monthCard.ExpiredTime - PlayerContext.GetCurrServerTime();
				if (timeSpan.TotalDays < (double)StoreUITask.s_MonthCardRedDays && timeSpan.TotalDays > 0.0)
				{
					m_goRedMark.SetActiveSafely(_1: true);
				}
			}
			m_goInEffect.SetActiveSafely(monthCard.ExpiredTime >= PlayerContext.GetCurrServerTime());
		}
		else
		{
			m_goInEffect.SetActiveSafely(_1: false);
			List<int> _2 = new List<int>();
			GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_MonthCard, 0, out _2);
			if (_2 == null || !_2.Contains(_1.ItemCfg.GiftParams1))
			{
				m_goRedMark.SetActiveSafely(_1: true);
			}
		}
	}

	public void ShowVoucher(BagItem _1)
	{
		m_buttonStateCtrl.SetToUIStateExtra("Cash2");
	}

	public void OnPointerClick(PointerEventData _1)
	{
		Debug.Log("Click PriviligeWare");
		m_goRedMark.SetActiveSafely(_1: false);
		if (BuyOperation != null)
		{
			BuyOperation(this);
		}
	}

	public override void Clear()
	{
		base.Clear();
		if (spineObj != null)
		{
			UnityEngine.Object.Destroy(spineObj);
			spineObj = null;
		}
	}
}
