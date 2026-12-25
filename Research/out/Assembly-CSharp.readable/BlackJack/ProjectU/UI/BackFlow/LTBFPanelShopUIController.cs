using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFPanelShopUIController : LTBFPanelBaseUIController
{
	public Action<ExchangeStoreItem> ActionOnStoreItemClick;

	public Action<ItemType, int> ActionOnCurrencyClick;

	private GameObjectPool<BackFlowStoreExchangeWareItem> m_itemPool = new GameObjectPool<BackFlowStoreExchangeWareItem>();

	[AutoBind("./RightScrollView/Viewport/Content/ShopItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_giftItemProto;

	[AutoBind("./RightScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_giftItemsRoot;

	[AutoBind("./PlayeCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_convertCurrencyBtn;

	[AutoBind("./PlayeCurrency/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_convertCurrencyIcon;

	[AutoBind("./PlayeCurrency/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_convertCurrencyNum;

	[AutoBind("./LeftGroup/TextGroup2/ProgressGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_convertCurrencyProgress;

	[AutoBind("./LeftGroup/TextGroup2/ProgressGroup/ProgessBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_convertCurrencyProgressImg;

	[AutoBind("./LeftGroup/TextGroup2/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_convertTip;

	[AutoBind("./LeftGroup/RemindTextGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_convertCurrencyLimit;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_giftItemProto, m_giftItemsRoot);
		m_giftItemProto.SetActiveSafely(p2: false);
		m_convertCurrencyBtn.AddClickListener(OnCurrencyClick);
	}

	public static void UpdateRedPoint(ConfigDataBackFlowActivity p1, bool p2 = false)
	{
		int dayOfYear = GameStaticVar.playerContext.GetCurrServerTime().DayOfYear;
		if (!GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_LongTimeBackFlowActivity, p1.ID, out var p3) || p3 != dayOfYear)
		{
			long num = GameStaticVar.gamePlayer._0024ckD(CurrencyType.CurrencyType_BackFlow);
			int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(p1.BackFlowID);
			if (num <= 0 || !recycleStoreInstanceId.HasValue)
			{
				return;
			}
			{
				foreach (ExchangeStoreItem storeItem in GetStoreItemList(p1.BackFlowID))
				{
					if (GameStaticVar.gamePlayer._0024UtD(recycleStoreInstanceId.Value, storeItem._0024nHb(), 1, out var _, out var _))
					{
						GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_LongTimeBackFlowActivity, p1.ID);
						GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_LongTimeBackFlowActivity, p1.ID, dayOfYear);
						Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY, 1, p1.ID);
						break;
					}
				}
				return;
			}
		}
		Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY, 0, p1.ID);
	}

	public override void UpdatePanel(ConfigDataBackFlowActivity p1, bool p2)
	{
		base.UpdatePanel(p1, p2);
		UpdateRedPoint(p1);
		m_itemPool.Deactive();
		foreach (ExchangeStoreItem item in from exchangeStoreItem in GetStoreItemList(BackFlowInfo.BackFlowID)
			orderby exchangeStoreItem._0024nHb()
			select exchangeStoreItem)
		{
			BackFlowStoreExchangeWareItem backFlowStoreExchangeWareItem = m_itemPool.Allocate();
			backFlowStoreExchangeWareItem.FillItem(item);
			backFlowStoreExchangeWareItem.ActionOnItemClick = (ExchangeStoreItem obj) =>
			{
				if (ActionOnStoreItemClick != null)
				{
					ActionOnStoreItemClick(obj);
				}
			};
		}
		UpdateCurrency();
	}

	public static List<ExchangeStoreItem> GetStoreItemList(int p1)
	{
		List<ExchangeStoreItem> list = new List<ExchangeStoreItem>();
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(p1);
		if (!recycleStoreInstanceId.HasValue)
		{
			Debug.LogErrorFormat("LTBF exchange storeId is null ! activityId = {0}", p1);
			return list;
		}
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024Axd(recycleStoreInstanceId.Value);
		if (exchangeStore == null)
		{
			Debug.LogErrorFormat("LTBF exchange storeInfo is null , storeId = {0}", recycleStoreInstanceId.Value);
			return list;
		}
		foreach (ExchangeStoreItem item in exchangeStore._0024bib())
		{
			if (item._0024NHb() != null && item._0024yHb())
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void UpdateCurrency()
	{
		long num = GameStaticVar.gamePlayer._0024ckD(CurrencyType.CurrencyType_BackFlow);
		UIUtility.SetCurrencyImg(m_convertCurrencyIcon, CurrencyType.CurrencyType_BackFlow);
		m_convertCurrencyNum.SetTextSafely(num.ToString());
		int num2 = 0;
		int num3 = 0;
		ConfigDataBackFlowActivity configDataBackFlowActivity = OperationalActivityHelper._0024Ckb(BackFlowInfo.BackFlowID, BackFlowType.BackFlowType_ExchangeStore);
		if (configDataBackFlowActivity != null && configDataBackFlowActivity.OperationalActivityParms.Count > 0)
		{
			num2 = configDataBackFlowActivity.OperationalActivityParms.get_Item(0).P1;
			num3 = configDataBackFlowActivity.OperationalActivityParms.get_Item(0).P2;
		}
		long val = GameStaticVar.gamePlayer._0024QQD(StatisticalDataType.CurrencyGot, 23);
		int num4 = num2 * num3;
		val = Math.Min(val, num4);
		m_convertCurrencyProgress.SetTextSafely($"{val}/{num4}");
		m_convertCurrencyProgressImg.fillAmount = 1f * (float)val / (float)num4;
		ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataLoader.Instance.GetConfigDataCurrencyInfo(23);
		long num5 = GameStaticVar.gamePlayer._0024OQD(StatisticalDataType.CurrencyGot, 23);
		m_convertCurrencyLimit.SetTextSafely($"{num5}/{configDataCurrencyInfo.AccumulateGotMax}");
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(23);
		m_convertTip.SetTextSafely(string.Format(StringTableId.StringTableId_BackFlowCurrencyConvertTip.GetString(), num3 + configDataItemInfo.ItemName));
	}

	private void OnCurrencyClick()
	{
		if (ActionOnCurrencyClick != null)
		{
			ActionOnCurrencyClick(ItemType.ItemType_Currency, 23);
		}
	}
}
