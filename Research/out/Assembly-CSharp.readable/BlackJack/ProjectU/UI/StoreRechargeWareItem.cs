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

	public void OnClickBuyButton(UIControllerBase p1)
	{
		Debug.Log("OnClickPickButton");
		if (BuyOperation != null)
		{
			BuyOperation(this);
		}
	}

	public void ShowVoucher(BagItem p1)
	{
		m_uistateVoucher.SetToUIStateExtra("Ticket");
	}

	public override void FillItem(IRechargeDataItem p1)
	{
		base.FillItem(p1);
		Text txtValue = m_txtValue1;
		string text = (m_txtValue2.text = p1.Price.ToString("0.##"));
		txtValue.text = text;
		int num = GameDoPay.PDSDKGetGoods().FindIndex((GameDoPay.PDSDKGood pDSDKGood) => pDSDKGood.m_registerID == p1.RegisterID);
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
		GameObject asset = AssetUtility.GetAsset<GameObject>(p1.Icon);
		if (asset != null)
		{
			gameObject = GameObjectInstanteUtil.Instantiate(asset, m_goItem.transform, p3: false);
		}
		else
		{
			Debug.LogError("Missin Recharge ItemRes:" + p1.Icon);
		}
		m_txtCount.text = p1.GotCrystalNums.ToString();
		m_goRodObj.SetActiveSafely(p2: true);
		if (p1 is RechargeGiftDataItem)
		{
			m_bFirst = false;
			if (p1.FreeCrystalNums > 0)
			{
				if (p1.FreeCrystalNums != p1.GotCrystalNums)
				{
					m_uiExtraState.SetToUIStateExtra("Give");
					m_txtExtraGet.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ExtraBuyPresent), p1.FreeCrystalNums);
				}
				else
				{
					m_uiExtraState.SetToUIStateExtra("Double");
					m_txtExtraGet.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ExtraBuyPresent), p1.FreeCrystalNums);
				}
			}
			else
			{
				m_uiExtraState.SetActiveSafely(p2: false);
				m_goRodObj.SetActiveSafely(p2: false);
			}
			ConfigDataGiftStoreItemInfo p2 = null;
			GiftStoreItem p3 = null;
			RechargeGiftDataItem rechargeGiftDataItem = p1 as RechargeGiftDataItem;
			m_goSeldOut.SetActiveSafely(StoreGiftWareItem.IsGiftItemSellOut(rechargeGiftDataItem.storeitem, rechargeGiftDataItem.Cfg, ref p2, ref p3));
		}
		else
		{
			m_goSeldOut.SetActiveSafely(p2: false);
			if (PlayerContext.GamePlayer._0024mae(p1.ID))
			{
				m_bFirst = true;
				if (p1.FirstCrystalNums > 0)
				{
					if (p1.FirstCrystalNums == p1.GotCrystalNums)
					{
						m_uiExtraState.SetToUIStateExtra("First");
					}
					else
					{
						m_uiExtraState.SetToUIStateExtra("Give");
					}
					m_txtExtraGet.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ExtraBuyPresent), p1.FirstCrystalNums);
				}
				else
				{
					m_uiExtraState.SetActiveSafely(p2: false);
					m_goRodObj.SetActiveSafely(p2: false);
				}
			}
			else
			{
				m_bFirst = false;
				if (p1.FreeCrystalNums > 0)
				{
					m_uiExtraState.SetToUIStateExtra("Give");
					m_txtExtraGet.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ExtraBuyPresent), p1.FreeCrystalNums);
				}
				else
				{
					m_uiExtraState.SetActiveSafely(p2: false);
					m_goRodObj.SetActiveSafely(p2: false);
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
