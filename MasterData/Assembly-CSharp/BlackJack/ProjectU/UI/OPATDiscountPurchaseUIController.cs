using System;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class OPATDiscountPurchaseUIController : OPATPanelBaseUIController
{
	public GameObjectPoolIns m_insPool = new GameObjectPoolIns();

	public GameObjectPool<OPATGiftShowUIController> m_giftPackagePool = new GameObjectPool<OPATGiftShowUIController>();

	public const int m_packageNumPerLine = 2;

	private GiftWareItemData m_curGiftData;

	public GameObject m_giftListParent;

	public GameObject m_giftTemplate;

	public GameObject m_lineShelfTemplate;

	public GameObject m_lineShelfParent;

	protected override void OnInit()
	{
		base.OnInit();
		m_giftListParent = transform.Find("ScrollRect/ViewPort/Content/GiftGroup").gameObject;
		m_giftTemplate = transform.Find("ScrollRect/ViewPort/Content/GiftGroup/Item").gameObject;
		m_lineShelfTemplate = transform.Find("ScrollRect/ViewPort/Content/LineGroup/Line").gameObject;
		m_lineShelfParent = transform.Find("ScrollRect/ViewPort/Content/LineGroup").gameObject;
		m_insPool.Setup(m_lineShelfTemplate, m_lineShelfParent);
		m_giftPackagePool.Setup(m_giftTemplate, m_giftListParent);
		m_giftTemplate.SetActiveSafely(p2: false);
	}

	public override void OpenInfo(ILBOperationalActivityBase p1)
	{
		base.OpenInfo(p1);
		OperateActivityUIUtil.SetLimitTimeDiscountRedPoint(p1);
		GameStaticVar.playerContext.EventOnGiftStoreBuyItemNtf += OnPlayerBoughtGift;
	}

	public override void UpdateInfo(ILBOperationalActivityBase p1)
	{
		base.UpdateInfo(p1);
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = p1._0024Fke();
		GenerateShelves(configDataOperationalActivityInfo.OperationalActivityParms.Count);
		UpdateAllGifts(configDataOperationalActivityInfo);
	}

	public override void CloseInfo()
	{
		base.CloseInfo();
		m_curGiftData = default;
		GameStaticVar.playerContext.EventOnGiftStoreBuyItemNtf -= OnPlayerBoughtGift;
	}

	private void GenerateShelves(int p1)
	{
		int num = p1 / 2;
		m_insPool.Deactive();
		for (int i = 0; i < num + 1; i++)
		{
			m_insPool.Allocate(out var _);
		}
	}

	private void UpdateAllGifts(ConfigDataOperationalActivityInfo p1)
	{
		m_giftPackagePool.Deactive();
		foreach (ActivityParam operationalActivityParm in p1.OperationalActivityParms)
		{
			int p2 = operationalActivityParm.P1;
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p2);
			DateTime dateTime = GameStaticVar.gamePlayer._0024PUd();
			if (!(configDataGiftStoreItemInfo.ShowStartDateTime > dateTime) && !(configDataGiftStoreItemInfo.ShowEndDateTime <= dateTime) && configDataGiftStoreItemInfo.PlayerBuyMinLevel <= GameStaticVar.gamePlayer._0024wjD())
			{
				OPATGiftShowUIController oPATGiftShowUIController = m_giftPackagePool.Allocate(out var p3);
				oPATGiftShowUIController.UpdateView(configDataGiftStoreItemInfo, ActivityInstanceId);
				if (p3)
				{
					oPATGiftShowUIController.EventOnBoxClicked += OnGiftClickCallBack;
				}
			}
		}
	}

	private void OnGiftClickCallBack(int p1)
	{
		GiftWareItemData giftWareItemData = new GiftWareItemData
		{
			ItemCfg = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p1),
			StoreItem = GameStaticVar.gamePlayer._0024nae(p1)
		};
		if (giftWareItemData.CanBuy)
		{
			m_curGiftData = giftWareItemData;
			if (m_curGiftData.ItemCfg.GiftType == GiftType.GiftType_Collection)
			{
				StoreCusGiftBuyUITask.StartTask(giftWareItemData, null, OnBuyCollectionCallBack);
			}
			else
			{
				StoreItemBuyUITask.StartTask(giftWareItemData, null, OnBuyCallBack);
			}
		}
	}

	private bool OnBuyCallBack(int p1)
	{
		bool result = GameDoPay.GiftStoreBuyReq(m_curGiftData.ItemCfg, p1);
		if (m_onPanelItemClickCb != null)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xZD(ActivityInstanceId);
			ActivityParam arg = iLBOperationalActivityBase._0024Fke().OperationalActivityParms.Find((ActivityParam activityParam) => activityParam.P1 == m_curGiftData.ItemCfg.ID);
			m_onPanelItemClickCb(iLBOperationalActivityBase, arg);
		}
		return result;
	}

	private bool OnBuyCollectionCallBack(int[] p1, bool p2, string p3)
	{
		bool result = false;
		if (!p2)
		{
			return result;
		}
		int[] array = (from result2 in p1
			where result2 >= 0
			select (result2)).ToArray();
		GiftStoreCollectionItemCustomParams giftStoreCollectionItemCustomParams = new GiftStoreCollectionItemCustomParams();
		int[] array2 = array;
		foreach (int item in array2)
		{
			giftStoreCollectionItemCustomParams.SelectIndexes.Add(item);
		}
		giftStoreCollectionItemCustomParams.chargeId = p3;
		string p4 = JsonConvert.SerializeObject(giftStoreCollectionItemCustomParams);
		result = GameDoPay.GiftStoreBuyReq(m_curGiftData.ItemCfg, 1, p4);
		if (m_onPanelItemClickCb != null)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xZD(ActivityInstanceId);
			ActivityParam arg = iLBOperationalActivityBase._0024Fke().OperationalActivityParms.Find((ActivityParam activityParam) => activityParam.P1 == m_curGiftData.ItemCfg.ID);
			m_onPanelItemClickCb(iLBOperationalActivityBase, arg);
		}
		return result;
	}

	private void OnPlayerBoughtGift(string p1)
	{
		GameDoPay.CheckOrderReward();
		ILBOperationalActivityBase p2 = GameStaticVar.gamePlayer._0024xZD(ActivityInstanceId);
		UpdateInfo(p2);
	}
}
