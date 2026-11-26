using System;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class ModulePTShopActButton : ModulePTShopButton
{
	private const string ACTIVE_LAST_TIME = "active_last_time";

	private const string TXT_LAST_TIME = "txt_last_time";

	private GameObjectBinderWrapBool m_activeLastTime;

	private LTextMeshProUGUIBinderWrap<string> m_txtLastTime;

	private TimerComponent _timer;

	private double m_endTime;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeLastTime = new GameObjectBinderWrapBool("active_last_time", bind);
		m_txtLastTime = new LTextMeshProUGUIBinderWrap<string>("txt_last_time", bind);
	}

	public override void Created()
	{
		base.Created();
		_timer = AddComponent<TimerComponent>();
	}

	public override void OnClose()
	{
		_timer.RemoveTimer("ModulePTShopActButton");
		base.OnClose();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		_timer.AddTimer("ModulePTShopActButton", UpdateTime);
	}

	public override void OnRefreshData(int actId)
	{
		m_actId = actId;
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		TDShopGroup data2 = TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetData(data.ptShopId);
		m_txtName.Value = data2.shopGroupName.value;
		TDShop data3 = TDBaseTable<TDShopTable, TDShop, int>.GetData(TDShopGroupTable.GetShopIdsByGroupId(data.ptShopId).get_Item(0));
		m_isUnlcok = true;
		m_endTime = 0.0;
		if (data3.timelimit > 0 && AzurWorld.CommonTimeManager.TryGetStartTime(data3.timelimit, out var startTime) && AzurWorld.CommonTimeManager.TryGetEndTime(data3.timelimit, out var endTime))
		{
			double nowServer = TimeUtility.NowServer;
			m_endTime = endTime;
			if (nowServer >= (double)startTime && nowServer <= m_endTime)
			{
				m_isUnlcok = true;
				RefreshEndTime();
			}
			else
			{
				m_isUnlcok = false;
			}
			DateTime dateTime = TimeUtility.TimestampToLocalDateTime(startTime);
			DateTime dateTime2 = TimeUtility.TimestampToLocalDateTime(endTime);
			m_txtLockTime.Value = string.Format("{0}.{1}-{2}.{3} {4}", dateTime.Month, dateTime.Day, dateTime2.Month, dateTime2.Day, TDWordsTable.GetValue("ui_period_02"));
		}
		RefreshLockState();
		bool ptShopReddotState = false;
		if (StoreManager.GetStore<GameEventStore>().TryGetGameEventData(actId, out var gameEventData))
		{
			ptShopReddotState = gameEventData.GetPtShopRedState();
		}
		SetPtShopReddotState(ptShopReddotState);
	}

	private void RefreshLockState()
	{
		if (m_isUnlcok)
		{
			m_activeLock.Value = false;
			m_activeUnlock.Value = true;
			m_activeLastTime.Value = m_endTime > 0.0;
			TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
			int ptCurrencyId = data.ptCurrencyId;
			_ = data.ptCurrencyMax;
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
			m_activeLastTime.Value = false;
		}
	}

	private void RefreshEndTime()
	{
		m_txtLastTime.Value = string.Format(TDWordsTable.GetValue("ui_moduleBattleLimitTime"), TimeUtility.LeftCountdownShow(m_endTime, TimeUtility.LeftCountdownShowType.DAY_WORD));
	}

	private void UpdateTime(float deltaTime)
	{
		if (m_isUnlcok && m_endTime > 0.0)
		{
			RefreshEndTime();
			if (TimeUtility.NowServer >= m_endTime)
			{
				m_isUnlcok = false;
				RefreshLockState();
			}
		}
	}
}
