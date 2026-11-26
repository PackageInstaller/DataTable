using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModulePTShopButton : UIModule
{
	private const string BTN_PTSHOP = "btn_ptshop";

	private const string ACTIVE_LOCK = "active_lock";

	private const string ACTIVE_UNLOCK = "active_unlock";

	private const string TXT_LOCK_TIME = "txt_lock_time";

	private const string TXT_ITEM_NUM = "txt_item_num";

	private const string IMG_ITEM = "img_item";

	private const string TXT_NAME = "txt_name";

	protected LButtonBinderWrap<UnityAction> m_btnPTShop;

	protected GameObjectBinderWrapBool m_activeLock;

	protected GameObjectBinderWrapBool m_activeUnlock;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLockTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtItemNum;

	protected LImageBinderWrap<string> m_imgItem;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected const string TRANS_GO_REDDOT = "reddotnew";

	protected GameObject m_reddot;

	protected int m_actId;

	protected bool m_isUnlcok;

	protected bool m_isPtShopReddot;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnPTShop = new LButtonBinderWrap<UnityAction>("btn_ptshop", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_activeUnlock = new GameObjectBinderWrapBool("active_unlock", bind);
		m_txtLockTime = new LTextMeshProUGUIBinderWrap<string>("txt_lock_time", bind);
		m_txtItemNum = new LTextMeshProUGUIBinderWrap<string>("txt_item_num", bind);
		m_imgItem = new LImageBinderWrap<string>("img_item", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_reddot = bind.GetComponent<RectTransform>("reddotnew")?.gameObject;
	}

	public override void Created()
	{
		m_btnPTShop.Add = OnClickPTShop;
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttributesChanged);
	}

	public override void OnClose()
	{
		m_btnPTShop.Remove = OnClickPTShop;
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttributesChanged);
		base.OnClose();
	}

	public virtual void OnRefreshData(int actId)
	{
		m_actId = actId;
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		int ptCurrencyId = data.ptCurrencyId;
		_ = data.ptCurrencyMax;
		TDShopGroup data2 = TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetData(data.ptShopId);
		m_txtName.Value = data2.shopGroupName.value;
		TDShop data3 = TDBaseTable<TDShopTable, TDShop, int>.GetData(TDShopGroupTable.GetShopIdsByGroupId(data.ptShopId).get_Item(0));
		m_isUnlcok = true;
		if (data3.timelimit > 0 && AzurWorld.CommonTimeManager.TryGetStartTime(data3.timelimit, out var startTime) && AzurWorld.CommonTimeManager.TryGetEndTime(data3.timelimit, out var endTime))
		{
			double nowServer = TimeUtility.NowServer;
			if (nowServer >= (double)startTime && nowServer <= (double)endTime)
			{
				m_isUnlcok = true;
			}
			else
			{
				m_isUnlcok = false;
			}
			DateTime dateTime = TimeUtility.TimestampToLocalDateTime(startTime);
			DateTime dateTime2 = TimeUtility.TimestampToLocalDateTime(endTime);
			m_txtLockTime.Value = string.Format("{0}.{1}-{2}.{3} {4}", dateTime.Month, dateTime.Day, dateTime2.Month, dateTime2.Day, TDWordsTable.GetValue("ui_period_02"));
		}
		if (m_isUnlcok)
		{
			m_activeLock.Value = false;
			m_activeUnlock.Value = true;
			long actCurrencyNum = AzurWorld.playerMgr.myPlayerData.GetActCurrencyNum(m_actId, ptCurrencyId);
			m_txtItemNum.Value = actCurrencyNum.ToString();
			string value = string.Empty;
			string[] iconSmall = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(ptCurrencyId).iconSmall;
			if (iconSmall != null && iconSmall.Length != 0)
			{
				value = iconSmall[0];
			}
			m_imgItem.Value = value;
		}
		else
		{
			m_activeLock.Value = true;
			m_activeUnlock.Value = false;
		}
		bool ptShopReddotState = false;
		if (StoreManager.GetStore<GameEventStore>().TryGetGameEventData(actId, out var gameEventData))
		{
			ptShopReddotState = gameEventData.GetPtShopRedState();
		}
		SetPtShopReddotState(ptShopReddotState);
	}

	public void SetPtShopReddotState(bool isShow)
	{
		m_isPtShopReddot = isShow;
		if (m_reddot != null)
		{
			m_reddot.SetActive(isShow);
		}
	}

	private void OnPlayerAttributesChanged(EPlayerEvent id, VarList args)
	{
		int ptCurrencyId = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId).ptCurrencyId;
		long actCurrencyNum = AzurWorld.playerMgr.myPlayerData.GetActCurrencyNum(m_actId, ptCurrencyId);
		m_txtItemNum.Value = actCurrencyNum.ToString();
	}

	private void OnClickPTShop()
	{
		if (!m_isUnlcok)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_shop_pt_locked"));
			return;
		}
		PagePTShopParams pagePTShopParams = ClassManager.Get<PagePTShopParams>();
		pagePTShopParams.actId = m_actId;
		pagePTShopParams.isReddot = m_isPtShopReddot;
		UIManager.Open<PagePTShop>(pagePTShopParams);
	}
}
