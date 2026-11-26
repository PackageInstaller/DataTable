using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Shop;

namespace Azur.Gameplay.Condition;

public class ShopGoodsSoldOutCond : WorldCondBase
{
	private const int GoodsTypeMallGoods = 1;

	private const int GoodsTypePayGoods = 2;

	private int m_GoodsTableType;

	private int m_GoodsId;

	private int m_ShopId;

	private bool m_ParamsInvalid;

	private bool m_LastNotifiedResult;

	protected override ECondType OnGetCondType()
	{
		return ECondType.ShopGoodsSoldOut;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count < 3)
		{
			MJLog.LogError("ShopGoodsSoldOutCond 参数不足，需 [12280, 类型, goodsId]");
			m_ParamsInvalid = true;
			return;
		}
		m_GoodsTableType = cond.SafeGetDataSlient(1, 0);
		m_GoodsId = cond.SafeGetDataSlient(2, 0);
		bool flag = StoreManager.GetStore<ShopStore>().IsGoodsThePurchaseGoods(m_GoodsId);
		if ((m_GoodsTableType == 1) & flag)
		{
			m_ParamsInvalid = true;
		}
		else if (m_GoodsTableType == 2 && !flag)
		{
			m_ParamsInvalid = true;
		}
		else if (m_GoodsTableType != 1 && m_GoodsTableType != 2)
		{
			m_ParamsInvalid = true;
		}
		m_ShopId = TDMallShopTable.GetShopIdByGoodsId(m_GoodsId);
		m_LastNotifiedResult = ReadSoldOutNow();
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.ScGetGoodsList, OnShopEvent);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.BuyGoods, OnShopEvent);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.BuyPurchaseGoods, OnShopEvent);
	}

	private bool ReadSoldOutNow()
	{
		if (m_ParamsInvalid || m_GoodsId == 0 || m_ShopId == 0)
		{
			return false;
		}
		return StoreManager.GetStore<ShopStore>().GetGoodsStatus(m_ShopId, m_GoodsId) == 2;
	}

	private void OnShopEvent(EShopEvent id, VarList args)
	{
		if (m_ParamsInvalid)
		{
			return;
		}
		switch (id)
		{
		case EShopEvent.ScGetGoodsList:
			if (args == null || args.GetInt(0) != m_ShopId)
			{
				return;
			}
			break;
		case EShopEvent.BuyGoods:
			if (args == null || args.GetInt(0) != m_ShopId || args.GetInt(1) != m_GoodsId)
			{
				return;
			}
			break;
		case EShopEvent.BuyPurchaseGoods:
			if (args == null || args.GetInt(1) != m_GoodsId)
			{
				return;
			}
			break;
		}
		bool flag = ReadSoldOutNow();
		if (flag != m_LastNotifiedResult)
		{
			m_LastNotifiedResult = flag;
			NotifyConditionChange();
		}
	}

	protected override bool OnCheckCond()
	{
		return ReadSoldOutNow();
	}

	protected override void OnClear()
	{
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.ScGetGoodsList, OnShopEvent);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.BuyGoods, OnShopEvent);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.BuyPurchaseGoods, OnShopEvent);
		m_GoodsTableType = 0;
		m_GoodsId = 0;
		m_ShopId = 0;
		m_ParamsInvalid = false;
	}

	protected override string OnShowMsg()
	{
		TDCommonCondition data = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData(12280, showErrorTips: false);
		if (data.rowOffset == 0)
		{
			return string.Empty;
		}
		return data.descShow.value.Replace("{goodsid}", m_GoodsId.ToString()).Replace("{type}", m_GoodsTableType.ToString());
	}
}
