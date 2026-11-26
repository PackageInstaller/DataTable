using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using UnityEngine;

namespace Lens.Gameplay.UI.ShopContent;

public abstract class MoudleShopRecommendBase : UIModule
{
	public int m_recommendId;

	protected TimerComponent m_timer;

	public double m_endTimeStamp;

	public TDMallShopRecommend m_tdShopRecommend;

	protected ShopStore m_shopStore => StoreManager.GetStore<ShopStore>();

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
	}

	public override void Created()
	{
	}

	public override void OnClose()
	{
		UnRegisterEvents();
		base.OnClose();
		m_timer?.ClearTimer();
	}

	protected virtual void RegisterEvents()
	{
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.BuyGoods, OnEventBuyGoods);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.BuyPurchaseGoods, OnEventBuyGoods);
	}

	protected virtual void UnRegisterEvents()
	{
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.BuyGoods, OnEventBuyGoods);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.BuyPurchaseGoods, OnEventBuyGoods);
	}

	private void OnEventBuyGoods(EShopEvent id, VarList args)
	{
		int shopId = args.GetInt(0);
		int goodsId = args.GetInt(1);
		OnEventBuyGoodsSuccess(shopId, goodsId);
	}

	protected virtual void OnEventBuyGoodsSuccess(int shopId, int goodsId)
	{
	}

	public virtual void OnSumTabChanged(int sumTabId)
	{
		if (m_timer == null)
		{
			m_timer = AddComponent<TimerComponent>();
		}
		m_endTimeStamp = 0.0;
		m_recommendId = sumTabId;
		m_tdShopRecommend = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(m_recommendId);
		OnInitModule();
		InitTimeShow();
		RefreshModule();
	}

	public virtual void OnInitModule()
	{
	}

	public virtual void RefreshModule()
	{
	}

	public void SetEndTimeStamp(double endTimeStamp = 0.0)
	{
		if (endTimeStamp > 0.0)
		{
			m_endTimeStamp = endTimeStamp;
		}
		else if (m_tdShopRecommend.goodsParam != null && m_tdShopRecommend.goodsParam.Count > 0)
		{
			double nowServer = TimeUtility.NowServer;
			ulong num = 9223372036854775807uL;
			foreach (List<int> item in m_tdShopRecommend.goodsParam)
			{
				if (item.Count <= 2)
				{
					continue;
				}
				int num2 = item.get_Item(1);
				if (m_shopStore.IsGoodsThePurchaseGoods(num2))
				{
					TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(num2, showErrorTips: false);
					if (data != null && data.originalPriceGoodsId > 0)
					{
						num2 = data.originalPriceGoodsId;
					}
				}
				ulong goodsEndtime = m_shopStore.GetGoodsEndtime(num2);
				if (goodsEndtime != 0 && (double)goodsEndtime <= nowServer)
				{
					m_endTimeStamp = 0.0;
					return;
				}
				if (goodsEndtime != 0 && goodsEndtime < num)
				{
					num = goodsEndtime;
				}
			}
			m_endTimeStamp = ((num == long.MaxValue) ? 0 : num);
		}
		else
		{
			m_endTimeStamp = m_shopStore.GetShopRecommendEndTime(m_recommendId);
		}
	}

	protected virtual void InitTimeShow()
	{
		SetEndTimeStamp(m_endTimeStamp);
		OnHandleTimeShow();
	}

	private void OnHandleTimeShow()
	{
		switch ((DataConst.ShopTimeShowType)m_tdShopRecommend.timeShow)
		{
		case DataConst.ShopTimeShowType.Default:
			OnHideDateTime();
			break;
		case DataConst.ShopTimeShowType.ShowStartEnd:
			OnShowStartEndDateTime();
			break;
		case DataConst.ShopTimeShowType.ShowRemain:
			OnStartUpdateRemainTime();
			break;
		default:
			throw new ArgumentOutOfRangeException("timeShow");
		}
	}

	protected virtual void OnHideDateTime()
	{
		SetTimeTxt("");
	}

	protected virtual void OnShowDateTime()
	{
	}

	protected virtual void OnShowStartEndDateTime()
	{
		if (m_tdShopRecommend.timelimit > 0)
		{
			if (AzurWorld.CommonTimeManager.TryGetStartTime(m_tdShopRecommend.timelimit, out var startTime) && AzurWorld.CommonTimeManager.TryGetEndTime(m_tdShopRecommend.timelimit, out var endTime))
			{
				string timeTxt = TimeUtility.GetTimeStringWithFormat(startTime) + "-" + TimeUtility.GetTimeStringWithFormat(endTime);
				SetTimeTxt(timeTxt);
				OnShowDateTime();
			}
		}
		else
		{
			OnHideDateTime();
		}
	}

	protected virtual void OnStartUpdateRemainTime()
	{
		m_timer.RemoveTimer("OnTimerUpdateRemainTime");
		if (m_endTimeStamp <= 0.0)
		{
			OnHideDateTime();
			return;
		}
		m_timer.AddTimer("OnTimerUpdateRemainTime", OnTimerUpdateRemainTime, 1f);
		OnTimerUpdateRemainTime();
		OnShowDateTime();
	}

	private void OnTimerUpdateRemainTime(float dt = 0f)
	{
		if (!(m_endTimeStamp <= 0.0))
		{
			string countdownText = GetCountdownText(m_endTimeStamp);
			SetTimeTxt(countdownText);
			if (TimeUtility.NowServer >= m_endTimeStamp)
			{
				m_timer?.RemoveTimer("OnTimerUpdateRemainTime");
			}
		}
	}

	public string GetCountdownText(double deadTime)
	{
		return TimeUtility.LeftCountdownShow(deadTime, TimeUtility.LeftCountdownShowType.MALL_WORD);
	}

	public void RefreshSpecialTips(UIBindingBinderWrap<ShopTagItem> shopTagItem, List<string> specialTips, string timeLimit = null)
	{
		if (specialTips != null && specialTips.Count > 0)
		{
			shopTagItem.Value.SetTagType(specialTips.get_Item(0), (specialTips.Count > 1) ? specialTips.get_Item(1) : null, timeLimit);
			shopTagItem.Value.SetActive(isActive: true);
		}
		else
		{
			shopTagItem.Value.SetActive(isActive: false);
		}
	}

	public abstract void SetTimeTxt(string txt);

	protected string GetBtnStatusStr(bool isSoldOut)
	{
		if (!isSoldOut)
		{
			return TDWordsTable.GetValue("residual_code_pagehomefurnitureshop_01");
		}
		return TDWordsTable.GetValue("ui_shop_already_buy");
	}

	protected void TriggerJumpClickStaticPoint()
	{
		m_shopStore.ShopRecommendJumpClickStaticPoint(m_recommendId);
	}

	protected void SetToAnimationEnding(Animation animation)
	{
		if (!animation)
		{
			return;
		}
		foreach (object item in animation)
		{
			if (item is AnimationState { weight: >0f } animationState)
			{
				animationState.enabled = true;
				float length = animationState.length;
				animationState.time = length;
			}
		}
		animation.Sample();
		animation.Stop();
	}
}
