using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StoreRechargeWareItem : StoreItem<IRechargeDataItem>
{
	public Action<StoreRechargeWareItem> BuyOperation;

	public bool m_bFirst;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_pickButton;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_goRodObj;

	[AutoBind("./GiveGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiExtraState;

	[AutoBind("./GiveGroup/Give/GiveText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtExtraGet;

	[AutoBind("./ValueGroup/ItemValueText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue2;

	[AutoBind("./ValueGroup/ItemValueText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue1;

	[AutoBind("./ValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uistateVoucher;

	[AutoBind("./IconImageDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goItem;

	[AutoBind("./DiamondCountGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCount;

	[AutoBind("./SellOut", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goSeldOut;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_pickButton", OnClickBuyButton);
	}

	public void OnClickBuyButton(UIControllerBase _1)
	{
		Debug.Log("OnClickPickButton");
		if (BuyOperation != null)
		{
			BuyOperation(this);
		}
	}

	public void ShowVoucher(BagItem _1)
	{
		m_uistateVoucher.SetToUIStateExtra("Ticket");
	}

	public override void FillItem(IRechargeDataItem _1)
	{
		base.FillItem(_1);
		Text txtValue = m_txtValue1;
		string text = (m_txtValue2.text = _1.Price.ToString("0.##"));
		txtValue.text = text;
		int num = GameDoPay.PDSDKGetGoods().FindIndex((GameDoPay.PDSDKGood pDSDKGood) => pDSDKGood.m_registerID == _1.RegisterID);
		if (num >= 0)
		{
			GameDoPay.PDSDKGetGoods().get_Item(num);
			m_uistateVoucher.SetToUIStateExtra("Monoey");
		}
		else
		{
			m_uistateVoucher.SetToUIStateExtra("Monoey");
		}
		GameObject gameObject = null;
		GameObjectUtility.DestroyChildren(m_goItem);
		GameObject asset = AssetUtility.GetAsset<GameObject>(_1.Icon);
		if (asset != null)
		{
			gameObject = GameObjectInstanteUtil.Instantiate(asset, m_goItem.transform, _1: false);
		}
		else
		{
			Debug.LogError("Missin Recharge ItemRes:" + _1.Icon);
		}
		m_txtCount.text = _1.GotCrystalNums.ToString();
		m_goRodObj.SetActiveSafely(_1: true);
		if (_1 is RechargeGiftDataItem)
		{
			m_bFirst = false;
			if (_1.FreeCrystalNums > 0)
			{
				if (_1.FreeCrystalNums != _1.GotCrystalNums)
				{
					m_uiExtraState.SetToUIStateExtra("Give");
					m_txtExtraGet.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ExtraBuyPresent), _1.FreeCrystalNums);
				}
				else
				{
					m_uiExtraState.SetToUIStateExtra("Double");
					m_txtExtraGet.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ExtraBuyPresent), _1.FreeCrystalNums);
				}
			}
			else
			{
				m_uiExtraState.SetActiveSafely(_1: false);
				m_goRodObj.SetActiveSafely(_1: false);
			}
			ConfigDataGiftStoreItemInfo _2 = null;
			GiftStoreItem _3 = null;
			RechargeGiftDataItem rechargeGiftDataItem = _1 as RechargeGiftDataItem;
			m_goSeldOut.SetActiveSafely(StoreGiftWareItem.IsGiftItemSellOut(rechargeGiftDataItem.storeitem, rechargeGiftDataItem.Cfg, ref _2, ref _3));
		}
		else
		{
			m_goSeldOut.SetActiveSafely(_1: false);
			if (PlayerContext.GamePlayer._0024STD(_1.ID))
			{
				m_bFirst = true;
				if (_1.FirstCrystalNums > 0)
				{
					if (_1.FirstCrystalNums == _1.GotCrystalNums)
					{
						m_uiExtraState.SetToUIStateExtra("First");
					}
					else
					{
						m_uiExtraState.SetToUIStateExtra("Give");
					}
					m_txtExtraGet.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ExtraBuyPresent), _1.FirstCrystalNums);
				}
				else
				{
					m_uiExtraState.SetActiveSafely(_1: false);
					m_goRodObj.SetActiveSafely(_1: false);
				}
			}
			else
			{
				m_bFirst = false;
				if (_1.FreeCrystalNums > 0)
				{
					m_uiExtraState.SetToUIStateExtra("Give");
					m_txtExtraGet.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ExtraBuyPresent), _1.FreeCrystalNums);
				}
				else
				{
					m_uiExtraState.SetActiveSafely(_1: false);
					m_goRodObj.SetActiveSafely(_1: false);
				}
			}
		}
		if (!(gameObject != null))
		{
			return;
		}
		CommonUIStateController component = gameObject.GetComponent<CommonUIStateController>();
		if (m_goSeldOut.activeSelf)
		{
			if (component != null)
			{
				component.SetToUIStateExtra("Dark");
			}
		}
		else if (component != null)
		{
			component.SetToUIStateExtra("Normal");
		}
	}
}
