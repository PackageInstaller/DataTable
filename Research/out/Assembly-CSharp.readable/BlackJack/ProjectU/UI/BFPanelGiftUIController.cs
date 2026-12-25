using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BFPanelGiftUIController : BFPanelBaseUIController
{
	private StoreItemBuyUITask itemBuyTask;

	private List<object> BuyFuncParam = new List<object>(3);

	public List<GiftWareItemData> m_itemdts = new List<GiftWareItemData>();

	public Text m_timeText;

	public GameObject m_itemGroupThree;

	public GameObject m_itemGroupThreeLine;

	public GameObject m_itemGroupTwo;

	public GameObject m_itemGroupTwoLine;

	public ScrollRect m_scrollrc;

	protected override void OnInit()
	{
		base.OnInit();
		m_timeText = transform.Find("TimeGroup/Text").GetComponent<Text>();
		m_itemGroupThree = transform.Find("ItemListScrollView/Viewport/Content/ItemGroupThree").gameObject;
		m_itemGroupThreeLine = transform.Find("ItemListScrollView/Viewport/Content/LineGroupThree").gameObject;
		m_itemGroupTwo = transform.Find("ItemListScrollView/Viewport/Content/ItemGroupTwo").gameObject;
		m_itemGroupTwoLine = transform.Find("ItemListScrollView/Viewport/Content/LineGroupTwo").gameObject;
		m_scrollrc = transform.Find("ItemListScrollView").GetComponent<ScrollRect>();
	}

	public override void UpdateInfo(ConfigDataBackFlowActivity p1)
	{
		base.UpdateInfo(p1);
		m_timeText.text = OperateBackFlowUtil.GetTimeStr();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 == null || projectUPlayerContext == null)
		{
			return;
		}
		DateTime datetime = projectUPlayerContext.GetCurrServerTime();
		m_itemdts.Clear();
		for (int i = 0; i < p1.OperationalActivityParms.Count; i++)
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p1.OperationalActivityParms.get_Item(i).P1);
			if (GameDoPay.CheckGoods(configDataGiftStoreItemInfo.CommodityID))
			{
				GiftStoreItem giftStoreItem = projectUPlayerContext.GamePlayer._0024nae(configDataGiftStoreItemInfo.ID);
				if (StoreGiftPanel.IsValidGiftGood(configDataGiftStoreItemInfo, giftStoreItem, datetime))
				{
					m_itemdts.Add(new GiftWareItemData
					{
						ItemCfg = configDataGiftStoreItemInfo,
						StoreItem = giftStoreItem
					});
				}
			}
		}
		m_itemdts.Sort((GiftWareItemData giftWareItemData, GiftWareItemData giftWareItemData2) =>
		{
			ConfigDataGiftStoreItemInfo p2 = null;
			GiftStoreItem p3 = null;
			bool flag = false;
			bool flag2 = false;
			flag = StoreGiftWareItem.IsGiftItemSellOut(giftWareItemData.StoreItem, giftWareItemData.ItemCfg, ref p2, ref p3) || !(giftWareItemData.EndSaleTime > datetime);
			flag2 = StoreGiftWareItem.IsGiftItemSellOut(giftWareItemData2.StoreItem, giftWareItemData2.ItemCfg, ref p2, ref p3) || !(giftWareItemData2.EndSaleTime > datetime);
			if (flag && !flag2)
			{
				return 1;
			}
			return (!flag & flag2) ? (-1) : (giftWareItemData.ItemCfg.ID - giftWareItemData2.ItemCfg.ID);
		});
		FillContent(m_itemdts);
		m_scrollrc.verticalNormalizedPosition = 1f;
	}

	protected void FillContent(List<GiftWareItemData> p1)
	{
		int num = p1?.Count ?? 0;
		int num2 = 4;
		m_itemGroupThree.SetActiveSafely(num > num2);
		m_itemGroupThreeLine.SetActiveSafely(num > num2);
		m_itemGroupTwo.SetActiveSafely(num <= num2);
		m_itemGroupTwoLine.SetActiveSafely(num <= num2);
		GameObject gameObject = ((num > num2) ? m_itemGroupThree : m_itemGroupTwo);
		GameObjectUtility.SetGameObjectChildrenActiveCount(gameObject, num);
		StoreGiftWareItem storeGiftWareItem = null;
		for (int i = 0; i < p1.Count; i++)
		{
			Transform transform;
			if (gameObject.transform.childCount > i)
			{
				transform = gameObject.transform.GetChild(i);
				storeGiftWareItem = ((null != transform) ? transform.GetComponent<StoreGiftWareItem>() : null);
			}
			else
			{
				transform = GameObjectInstanteUtil.Instantiate(gameObject.transform.GetChild(0), gameObject.transform);
				storeGiftWareItem = ((null != transform) ? transform.GetComponent<StoreGiftWareItem>() : null);
				if (null != storeGiftWareItem)
				{
					storeGiftWareItem.BindFields();
				}
			}
			if (null == storeGiftWareItem && null != transform)
			{
				storeGiftWareItem = GameObjectUtility.AddControllerToGameObject<StoreGiftWareItem>(transform.gameObject);
			}
			if (null != storeGiftWareItem)
			{
				storeGiftWareItem.BuyOperation = OnBuyGiftGoods;
				storeGiftWareItem.FillItem(p1.get_Item(i));
				Transform transform2 = storeGiftWareItem.transform.Find("ValueGroup/SymbolText2");
				Transform transform3 = storeGiftWareItem.transform.Find("ValueGroup/SymbolText1");
				if (null != transform2 && null != transform3 && transform3.gameObject.activeSelf)
				{
					transform2.gameObject.SetActive(value: true);
					transform3.gameObject.SetActive(value: false);
				}
			}
		}
	}

	private void OnBuyGiftGoods(StoreGiftWareItem p1)
	{
		if (!p1.m_bSeldOut)
		{
			BuyFuncParam.Clear();
			BuyFuncParam.Add(0);
			BuyFuncParam.Add(p1.m_data);
			itemBuyTask = StoreItemBuyUITask.StartTask(p1.m_data, null, OnBuyCtrlRet);
		}
	}

	public bool OnBuyCtrlRet(int p1)
	{
		bool result = true;
		if (BuyFuncParam.Count > 1)
		{
			_ = (int)BuyFuncParam.get_Item(0);
			object obj = BuyFuncParam.get_Item(1);
			if (BuyFuncParam.Count > 2)
			{
				_ = (int)BuyFuncParam.get_Item(2);
			}
			if (!(obj is GoldWareItemData) && obj is GiftWareItemData giftWareItemData)
			{
				if (p1 > 1)
				{
					(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024Nae(giftWareItemData.ItemCfg.ID, out var p2);
					if (p2 != 0)
					{
						CommonUtility.ShowErrorCodeStringInfo(p2);
						result = false;
					}
					else
					{
						ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(giftWareItemData.ItemCfg.Group);
						if (configDataGiftStoreItemInfo == null)
						{
							result = false;
							Debug.LogError("InValid Gift Group:" + giftWareItemData.ItemCfg.Group);
						}
						else
						{
							result = GameDoPay.GiftStoreBuyReq(giftWareItemData.ItemCfg.ID, configDataGiftStoreItemInfo, 1);
						}
					}
				}
				else
				{
					result = GameDoPay.GiftStoreBuyReq(giftWareItemData.ItemCfg, p1);
				}
			}
		}
		if (m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(ActivityInfo, null);
		}
		return result;
	}
}
