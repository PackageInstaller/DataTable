using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using Unity.Mathematics;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopRecommend : UIModule, IShopContentModule
{
	protected const string MODULE_TAB_TYPE = "module_tab_type";

	protected const string MODULE_CONTENT_ROOT = "module_content_root";

	protected UIBindingBinderWrap<ModuleShopRecommendTabGroup> m_moduleTabType;

	protected UIBindingBinderWrap<ModuleShopRecommendContentRoot> m_moduleContentRoot;

	private int m_currentShopId = -1;

	private List<int> m_recommendIdList;

	private TimerComponent m_timer;

	private int m_recommendId;

	private double m_endTimeStamp;

	private ShopStore m_shopStore => StoreManager.GetStore<ShopStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleTabType = new UIBindingBinderWrap<ModuleShopRecommendTabGroup>("module_tab_type", bind, this);
		m_moduleContentRoot = new UIBindingBinderWrap<ModuleShopRecommendContentRoot>("module_content_root", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleTabType.Dispose();
		m_moduleContentRoot.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		RegisterEvents();
	}

	public override void OnClose()
	{
		UnRegisterEvents();
		base.OnClose();
		m_timer?.ClearTimer();
		m_recommendIdList = null;
	}

	private void RegisterEvents()
	{
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.BuyGoods, OnEventBuyGoods);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.BuyPurchaseGoods, OnEventBuyGoods);
	}

	private void UnRegisterEvents()
	{
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.BuyGoods, OnEventBuyGoods);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.BuyPurchaseGoods, OnEventBuyGoods);
	}

	private void OnEventBuyGoods(EShopEvent id, VarList args)
	{
		int shopId = args.GetInt(0);
		int goodsId = args.GetInt(1);
		HandleRecommendTabDisappear(shopId, goodsId);
	}

	private void HandleRecommendTabDisappear(int shopId, int goodsId)
	{
		TDMallShopRecommend data = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(m_recommendId);
		if (!(data == null) && data.disappearType == 2 && m_shopStore.CheckSoldOutRecommendPage(m_recommendId) && TryRemoveRecommendType(m_recommendId))
		{
			SetRecommendId();
		}
	}

	public void OnSumTabChanged(int sumTabId)
	{
		m_currentShopId = sumTabId;
		RefreshModule();
	}

	private void RefreshModule()
	{
		UpdateRecommendIdList();
		SetRecommendId();
	}

	private void SetRecommendId(int recommendId = 0)
	{
		ReSetRecommendId(recommendId);
		InitCheckEndTimeTimer();
		m_shopStore.m_currentRecommendId = m_recommendId;
		m_moduleTabType.Value.SetData(0, m_recommendIdList, OnSelectRecommend, 0, m_recommendId);
		m_moduleContentRoot.Value.SwitchToRecommendBySumTab(m_recommendId);
	}

	private void UpdateRecommendIdList()
	{
		if (m_recommendIdList == null || m_recommendIdList.Count <= 0)
		{
			m_recommendIdList = new List<int>();
			m_recommendIdList.AddRange(m_shopStore.GetShowShopRecommendIds(isSort: true));
		}
	}

	private void ReSetRecommendId(int recommendId = -1)
	{
		if (recommendId > 0)
		{
			m_recommendId = recommendId;
		}
		else
		{
			m_recommendId = ((m_recommendIdList.Count > 0) ? m_recommendIdList.get_Item(0) : 0);
		}
	}

	private void InitCheckEndTimeTimer()
	{
		m_timer.RemoveTimer("OnTimerCheckEnd");
		TDMallShopRecommend data = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(m_recommendId);
		if (!(data == null) && data.disappearType == 1)
		{
			m_endTimeStamp = m_shopStore.GetShopRecommendEndTime(m_recommendId);
			m_timer.AddTimer("OnTimerCheckEnd", OnTimerCheckEnd, 1f);
			OnTimerCheckEnd();
		}
	}

	private void RefreshTabListUI()
	{
		m_moduleTabType.Value.SetData(0, m_recommendIdList, OnSelectRecommend, 0, m_recommendId);
	}

	private void OnSelectRecommend(int id)
	{
		m_recommendId = id;
		m_shopStore.m_currentRecommendId = m_recommendId;
		if (bind != null)
		{
			m_moduleContentRoot.Value.SwitchToRecommendBySumTab(id);
			InitCheckEndTimeTimer();
		}
	}

	private void OnTimerCheckEnd(float dt = 0f)
	{
		if (CheckEndDateTime(m_recommendId))
		{
			ToEndDateTime(m_recommendId);
		}
	}

	private bool CheckEndDateTime(int id)
	{
		if (m_endTimeStamp <= 0.0)
		{
			return false;
		}
		if (math.floor(m_endTimeStamp - TimeUtility.NowServer) <= 0.0)
		{
			return true;
		}
		return false;
	}

	private void ToEndDateTime(int id)
	{
		if (TryRemoveRecommendType(id))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("tips_common_refresh"));
			SetRecommendId();
		}
	}

	private bool TryRemoveRecommendType(int id)
	{
		if (m_recommendIdList == null)
		{
			return false;
		}
		int num = m_recommendIdList.IndexOf(id);
		if (num != -1)
		{
			m_recommendIdList.RemoveAt(num);
			return true;
		}
		return false;
	}
}
