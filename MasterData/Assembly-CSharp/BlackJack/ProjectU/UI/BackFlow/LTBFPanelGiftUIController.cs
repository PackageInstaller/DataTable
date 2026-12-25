using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFPanelGiftUIController : LTBFPanelBaseUIController
{
	public Action<StoreGiftWareItem> ActionOnGiftItemClick;

	private List<GiftWareItemData> m_itemdts = new List<GiftWareItemData>();

	private GameObjectPool<LongTimeBackFlowStoreGiftWareItem> m_itemPool = new GameObjectPool<LongTimeBackFlowStoreGiftWareItem>();

	private readonly int m_giftContPerPage = 6;

	private int m_currentPage;

	private GameObjectPool<CommonUIStateController> m_dotPool = new GameObjectPool<CommonUIStateController>();

	[AutoBind("./ItemGroup/PackageItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_giftItemProto;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_giftItemsRoot;

	[AutoBind("./PageGroup/LeftButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_leftBtn;

	[AutoBind("./PageGroup/RightButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rightBtn;

	[AutoBind("./PageGroup/PointGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dotRoot;

	[AutoBind("./PageGroup/PointGroup/Point", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_dotProto;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_giftItemProto, m_giftItemsRoot);
		m_giftItemProto.SetActiveSafely(p2: false);
		m_dotPool.Setup(m_dotProto.gameObject, m_dotRoot);
		m_leftBtn.AddClickListener(() =>
		{
			OnPageChange(-1);
		});
		m_rightBtn.AddClickListener(() =>
		{
			OnPageChange(1);
		});
	}

	public static void UpdateRedPoint(ConfigDataBackFlowActivity p1, bool p2 = false)
	{
		int p3;
		if (p2)
		{
			GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_LongTimeBackFlowActivity, p1.ID);
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_LongTimeBackFlowActivity, p1.ID, p1.BackFlowID);
			Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY, 0, p1.ID);
		}
		else if (!GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_LongTimeBackFlowActivity, p1.ID, out p3) || p3 != p1.BackFlowID)
		{
			Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY, 1, p1.ID);
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY, 0, p1.ID);
		}
	}

	public override void UpdatePanel(ConfigDataBackFlowActivity p1, bool p2)
	{
		base.UpdatePanel(p1, p2);
		UpdateRedPoint(p1, p2: true);
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		m_itemdts.Clear();
		foreach (ActivityParam operationalActivityParm in p1.OperationalActivityParms)
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(operationalActivityParm.P1);
			if (GameStaticVar.gamePlayer._0024nyd(configDataGiftStoreItemInfo) && GameDoPay.CheckGoods(configDataGiftStoreItemInfo.CommodityID))
			{
				GiftStoreItem giftStoreItem = GameStaticVar.gamePlayer._0024nae(configDataGiftStoreItemInfo.ID);
				if (StoreGiftPanel.IsValidGiftGood(configDataGiftStoreItemInfo, giftStoreItem, currServerTime))
				{
					m_itemdts.Add(new GiftWareItemData
					{
						ItemCfg = configDataGiftStoreItemInfo,
						StoreItem = giftStoreItem
					});
				}
			}
		}
		m_itemdts = m_itemdts.OrderBy((GiftWareItemData giftWareItemData) => giftWareItemData.SellOut).ToList();
		if (p2)
		{
			m_currentPage = 0;
		}
		FillNavigate(m_currentPage);
		FillContent(m_itemdts, m_currentPage);
	}

	private void FillContent(List<GiftWareItemData> p1, int p2 = 0)
	{
		if (p1 == null)
		{
			Debug.LogError("itemDataList is null!");
			return;
		}
		m_itemPool.Deactive();
		foreach (GiftWareItemData item in p1.Skip(p2 * m_giftContPerPage).Take(m_giftContPerPage))
		{
			LongTimeBackFlowStoreGiftWareItem longTimeBackFlowStoreGiftWareItem = m_itemPool.Allocate();
			longTimeBackFlowStoreGiftWareItem.BuyOperation = OnBuyGiftGoods;
			longTimeBackFlowStoreGiftWareItem.FillItem(item);
		}
	}

	private void FillNavigate(int p1 = 0)
	{
		int num = (int)Math.Ceiling(1f * (float)m_itemdts.Count / (float)m_giftContPerPage);
		m_dotPool.Deactive();
		for (int i = 0; i < num; i++)
		{
			m_dotPool.Allocate().SetToUIStateExtra((i == p1) ? "Light" : "Dark");
		}
	}

	private void OnPageChange(int p1)
	{
		int num = (int)Math.Ceiling(1f * (float)m_itemdts.Count / (float)m_giftContPerPage);
		m_currentPage = Math.Max(0, Math.Min(m_currentPage + p1, num - 1));
		FillContent(m_itemdts, m_currentPage);
		FillNavigate(m_currentPage);
	}

	private void OnBuyGiftGoods(StoreGiftWareItem p1)
	{
		if (ActionOnGiftItemClick != null)
		{
			ActionOnGiftItemClick(p1);
		}
	}
}
