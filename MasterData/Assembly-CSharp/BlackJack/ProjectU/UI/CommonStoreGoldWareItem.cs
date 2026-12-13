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

	public override void SetOtherInfo(GoldWareItemData _1, bool _1, bool _1, bool _1, DateTime _1)
	{
		if (_1.currencyType != CurrencyType.CurrencyType_Unknow)
		{
			base.SetOtherInfo(_1, _1, _1, _1, _1);
			return;
		}
		int num = ConfigDataBagInfo.CharFragmentID2CharID.get_Item(_1.itemfix.Cfg.ItemId);
		int num2 = GameStaticVar.gamePlayer._0024Qtd(_1.itemfix.Cfg.ItemId, ItemType.ItemType_CharacterFragment);
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(num);
		if ((staticActor != null && staticActor._0024Fld()) || num2 >= staticActor?._0024Hld().Count)
		{
			m_commonUIState.SetToUIStateExtra("FullStar");
		}
		ItemInfo itemInfo = _1.itemfix.Cfg.NeedItems.get_Item(0);
		m_txtValue.SetTextSafely(itemInfo.Count.ToString());
		string text = BagItemHelper._0024kLB(itemInfo.ItemType, itemInfo.ItemId);
		m_currencyicon.SetSpriteSafely(AssetUtility.GetSprite(text));
		ItemInfo itemInfo2 = _1.itemfix.Cfg.NeedItems.get_Item(1);
		m_txtValue2.SetTextSafely(itemInfo2.Count.ToString());
		text = BagItemHelper._0024kLB(itemInfo2.ItemType, itemInfo2.ItemId);
		m_imgIcon2.SetSpriteSafely(AssetUtility.GetSprite(text));
		m_sellOut.SetActiveSafely(_1 && !_1);
		if (m_sellOut.gameObject.activeSelf)
		{
			m_goDaysLater.SetActiveSafely(_1);
		}
		else
		{
			m_goDaysLater.SetActiveSafely(_1: false);
		}
		m_bWaitRefresh = false;
		m_fRefreshTime = 0f;
		if (m_goDaysLater.gameObject.activeSelf)
		{
			string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_GoodStartSale);
			m_txtComingsoon.text = string.Format(format, UIUtility.TimeSpanToStringDay2(_1 - PlayerContext.GetCurrServerTime()));
			m_fRefreshTime = 1f;
		}
	}
}
