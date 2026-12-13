using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPTAPanelCusGiftUIController : OPATPanelBaseUIController
{
	private ConfigDataOperationalActivityInfo mActivityCfg;

	private UIItemList<CusGiftCtrl> m_giftCtrls = new UIItemList<CusGiftCtrl>();

	public Text m_timeText;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnInit()
	{
		base.OnInit();
		Transform transform = base.transform.Find("ListScrollView/Viewport/Content");
		Transform transform2 = base.transform.Find("ListScrollView/Viewport/Content/ListItem");
		m_timeText = base.transform.Find("TimeGroup/ValueText").GetComponent<Text>();
		m_giftCtrls.Create(transform.gameObject, transform.transform, transform2.gameObject, 3);
	}

	public override void OpenInfo(ILBOperationalActivityBase _1)
	{
		PlayerContext.EventOnGiftStoreBuyItemNtf -= PlayerContex_OnGiftStoreBuyNtf;
		PlayerContext.EventOnGiftStoreBuyItemNtf += PlayerContex_OnGiftStoreBuyNtf;
		m_timeText.text = OperateActivityUIUtil.GetTimeStr(_1);
		base.OpenInfo(_1);
	}

	public override void CloseInfo()
	{
		base.CloseInfo();
		PlayerContext.EventOnGiftStoreBuyItemNtf -= PlayerContex_OnGiftStoreBuyNtf;
	}

	private void PlayerContex_OnGiftStoreBuyNtf(string _1)
	{
		Refresh();
	}

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			mActivityCfg = _1._0024ECe();
			Refresh();
		}
	}

	public void Refresh()
	{
		m_giftCtrls.ClearItem();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
		for (int i = 0; i < mActivityCfg.OperationalActivityParms.Count; i++)
		{
			ActivityParam activityParam = mActivityCfg.OperationalActivityParms.get_Item(i);
			int p = activityParam.P1;
			int p2 = activityParam.P2;
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p);
			if (configDataGiftStoreItemInfo == null)
			{
				continue;
			}
			ConfigDataCollectionParamInfo configDataCollectionParamInfo = ConfigDataLoader.Instance.GetConfigDataCollectionParamInfo(p);
			if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_Collection)
			{
				GiftStoreItem giftStoreItem = projectUPlayerContext.GamePlayer._0024TTD(p);
				if (GameDoPay.CheckGoods(configDataGiftStoreItemInfo.CommodityID) && StoreGiftPanel.IsValidGiftGood(ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p), giftStoreItem, currServerTime, _1: true))
				{
					m_giftCtrls.CreateItem().ShowItem(p, p2, configDataCollectionParamInfo.AllChoices.Count);
				}
			}
		}
	}
}
