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
		m_giftItemProto.SetActiveSafely(_1: false);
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

	public static void UpdateRedPoint(ConfigDataBackFlowActivity _1, bool _1 = false)
	{
		int _2;
		if (_1)
		{
			GameStaticVar.gamePlayer._0024pUd(GameFunctionType.GameFunctionType_LongTimeBackFlowActivity, _1.ID);
			GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_LongTimeBackFlowActivity, _1.ID, _1.BackFlowID);
			Singleton<RedPointSystem>.Instance._0024Npb(RedPointSystem.E_UIList.E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY, 0, _1.ID);
		}
		else if (!GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_LongTimeBackFlowActivity, _1.ID, out _2) || _2 != _1.BackFlowID)
		{
			Singleton<RedPointSystem>.Instance._0024Npb(RedPointSystem.E_UIList.E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY, 1, _1.ID);
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024Npb(RedPointSystem.E_UIList.E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY, 0, _1.ID);
		}
	}

	public override void UpdatePanel(ConfigDataBackFlowActivity _1, bool _1)
	{
		base.UpdatePanel(_1, _1);
		UpdateRedPoint(_1, _1: true);
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		m_itemdts.Clear();
		foreach (ActivityParam operationalActivityParm in _1.OperationalActivityParms)
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(operationalActivityParm.P1);
			if (GameStaticVar.gamePlayer._0024GSd(configDataGiftStoreItemInfo) && GameDoPay.CheckGoods(configDataGiftStoreItemInfo.CommodityID))
			{
				GiftStoreItem giftStoreItem = GameStaticVar.gamePlayer._0024TTD(configDataGiftStoreItemInfo.ID);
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
		if (_1)
		{
			m_currentPage = 0;
		}
		FillNavigate(m_currentPage);
		FillContent(m_itemdts, m_currentPage);
	}

	private void FillContent(List<GiftWareItemData> _1, int _1 = 0)
	{
		if (_1 == null)
		{
			Debug.LogError("itemDataList is null!");
			return;
		}
		m_itemPool.Deactive();
		foreach (GiftWareItemData item in _1.Skip(_1 * m_giftContPerPage).Take(m_giftContPerPage))
		{
			LongTimeBackFlowStoreGiftWareItem longTimeBackFlowStoreGiftWareItem = m_itemPool.Allocate();
			longTimeBackFlowStoreGiftWareItem.BuyOperation = OnBuyGiftGoods;
			longTimeBackFlowStoreGiftWareItem.FillItem(item);
		}
	}

	private void FillNavigate(int _1 = 0)
	{
		int num = (int)Math.Ceiling(1f * (float)m_itemdts.Count / (float)m_giftContPerPage);
		m_dotPool.Deactive();
		for (int i = 0; i < num; i++)
		{
			m_dotPool.Allocate().SetToUIStateExtra((i == _1) ? "Light" : "Dark");
		}
	}

	private void OnPageChange(int _1)
	{
		int num = (int)Math.Ceiling(1f * (float)m_itemdts.Count / (float)m_giftContPerPage);
		m_currentPage = Math.Max(0, Math.Min(m_currentPage + _1, num - 1));
		FillContent(m_itemdts, m_currentPage);
		FillNavigate(m_currentPage);
	}

	private void OnBuyGiftGoods(StoreGiftWareItem _1)
	{
		if (ActionOnGiftItemClick != null)
		{
			ActionOnGiftItemClick(_1);
		}
	}
}
