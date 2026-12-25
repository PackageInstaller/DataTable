using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CommonStoreGoldWareItem : StoreGoldWareItem
{
	[AutoBind("./ItemValueText2", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_txtValue2;

	[AutoBind("./ValueIconImage2", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_imgIcon2;

	public override void SetOtherInfo(GoldWareItemData p1, bool p2, bool p3, bool p4, DateTime p5)
	{
		if (p1.currencyType != CurrencyType.CurrencyType_Unknow)
		{
			base.SetOtherInfo(p1, p2, p3, p4, p5);
			return;
		}
		int p6 = ConfigDataBagInfo.CharFragmentID2CharID.get_Item(p1.itemfix.Cfg.ItemId);
		int num = GameStaticVar.gamePlayer._0024Sud(p1.itemfix.Cfg.ItemId, ItemType.ItemType_CharacterFragment);
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p6);
		if ((staticActor != null && staticActor._0024Hmd()) || num >= staticActor?._0024Jmd().Count)
		{
			m_commonUIState.SetToUIStateExtra("FullStar");
		}
		ItemInfo itemInfo = p1.itemfix.Cfg.NeedItems.get_Item(0);
		m_txtValue.SetTextSafely(itemInfo.Count.ToString());
		string p7 = BagItemHelper._0024SmB(itemInfo.ItemType, itemInfo.ItemId);
		m_currencyicon.SetSpriteSafely(AssetUtility.GetSprite(p7));
		ItemInfo itemInfo2 = p1.itemfix.Cfg.NeedItems.get_Item(1);
		m_txtValue2.SetTextSafely(itemInfo2.Count.ToString());
		p7 = BagItemHelper._0024SmB(itemInfo2.ItemType, itemInfo2.ItemId);
		m_imgIcon2.SetSpriteSafely(AssetUtility.GetSprite(p7));
		m_sellOut.SetActiveSafely(p2 && !p3);
		if (m_sellOut.gameObject.activeSelf)
		{
			m_goDaysLater.SetActiveSafely(p4);
		}
		else
		{
			m_goDaysLater.SetActiveSafely(p2: false);
		}
		m_bWaitRefresh = false;
		m_fRefreshTime = 0f;
		if (m_goDaysLater.gameObject.activeSelf)
		{
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_GoodStartSale);
			m_txtComingsoon.text = string.Format(format, UIUtility.TimeSpanToStringDay2(p5 - PlayerContext.GetCurrServerTime()));
			m_fRefreshTime = 1f;
		}
	}
}
