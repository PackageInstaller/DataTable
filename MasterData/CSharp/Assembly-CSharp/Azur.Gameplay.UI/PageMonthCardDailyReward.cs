using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageMonthCardDailyReward")]
public class PageMonthCardDailyReward : Page, IEscSystem, IUISystem
{
	protected const string BTN_CLOSE_PAGE = "btn_closePage";

	protected const string TEXT_REMAIN_TIME_W = "text_remainTimeW";

	protected const string TEXT_CLOSE_B = "text_closeB";

	protected const string GO_BLACK = "go_black";

	protected const string GO_WHITE = "go_white";

	protected const string TEXT_CLOSE_W = "text_closeW";

	protected const string TEXT_REMAIN_TIME_B = "text_remainTimeB";

	protected const string GO_MASK_WHITE = "go_maskWhite";

	protected const string GO_MASK_BLACK = "go_maskBlack";

	protected LButtonBinderWrap<UnityAction> m_btnClosePage;

	protected LTextMeshProUGUIBinderWrap<string> m_textRemainTimeW;

	protected LTextMeshProUGUIBinderWrap<string> m_textCloseB;

	protected GameObjectBinderWrapBool m_goBlack;

	protected GameObjectBinderWrapBool m_goWhite;

	protected LTextMeshProUGUIBinderWrap<string> m_textCloseW;

	protected LTextMeshProUGUIBinderWrap<string> m_textRemainTimeB;

	protected GameObjectBinderWrapBool m_goMaskWhite;

	protected GameObjectBinderWrapBool m_goMaskBlack;

	protected const string MOONCARD = "mooncard";

	protected Animation m_mooncard;

	private TimerComponent m_TimerComponent;

	private List<RewardData> m_dayRewardListConf = new List<RewardData>();

	private List<CommonItem> m_dayRewardListServer = new List<CommonItem>();

	private bool m_useServer = true;

	private int m_closeTimer;

	private bool m_clicked;

	private AudioSourceWrap m_SoundMirrorOut;

	public override void BindComponent()
	{
		base.BindComponent();
		m_mooncard = bind.GetComponent<Animation>("mooncard");
		m_btnClosePage = new LButtonBinderWrap<UnityAction>("btn_closePage", bind);
		m_textRemainTimeW = new LTextMeshProUGUIBinderWrap<string>("text_remainTimeW", bind);
		m_textCloseB = new LTextMeshProUGUIBinderWrap<string>("text_closeB", bind);
		m_goBlack = new GameObjectBinderWrapBool("go_black", bind);
		m_goWhite = new GameObjectBinderWrapBool("go_white", bind);
		m_textCloseW = new LTextMeshProUGUIBinderWrap<string>("text_closeW", bind);
		m_textRemainTimeB = new LTextMeshProUGUIBinderWrap<string>("text_remainTimeB", bind);
		m_goMaskWhite = new GameObjectBinderWrapBool("go_maskWhite", bind);
		m_goMaskBlack = new GameObjectBinderWrapBool("go_maskBlack", bind);
	}

	public override void Created()
	{
		m_TimerComponent = AddComponent<TimerComponent>();
	}

	private void InitTimer()
	{
		m_closeTimer = TDMallGameExtend.intVal(TDMallGameTable.GetData("MONTHLY_CARD_DAILY_REMAIN_TIME"));
		RefreshRemainDayTime();
		m_TimerComponent.AddTimer("PageMonthCardDailyReward", (float SetTime) =>
		{
			m_closeTimer--;
			RefreshRemainDayTime();
			if (m_closeTimer == 0)
			{
				m_TimerComponent.RemoveTimer("PageMonthCardDailyReward");
				OnClick_Continue();
			}
		}, 1f);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshDayChange, OnDayChange);
		m_btnClosePage.Add = OnClick_Continue;
		InitTimer();
		m_goBlack.Value = !UIManager.IsPageShowed("PageShopUI");
		m_goWhite.Value = UIManager.IsPageShowed("PageShopUI");
		m_goMaskBlack.Value = !UIManager.IsPageShowed("PageShopUI");
		m_goMaskWhite.Value = UIManager.IsPageShowed("PageShopUI");
		m_SoundMirrorOut = GameAudioManager.PlaySound("Play_SFX_System_UI_MonthlyPass_Signing_Mirror_Out");
		StoreManager.GetStore<MonthCardStore>().ReqMonthlyCardReward((List<CommonItem> reward) =>
		{
			_ = reward.Count;
		});
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnClose()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshDayChange, OnDayChange);
		StoreManager.GetStore<MonthCardStore>().SetHasOpenedMonthCardPage(ret: true);
		base.OnClose();
	}

	private void RefreshCloseText()
	{
		if (InputManager.IsEnableGamePad)
		{
			m_textCloseB.Value = TDWordsTable.Get("ui_monthlycard_daily_remain_time_gamepad", m_closeTimer);
			m_textCloseW.Value = TDWordsTable.Get("ui_monthlycard_daily_remain_time_gamepad", m_closeTimer);
		}
		else
		{
			m_textCloseB.Value = TDWordsTable.Get("ui_monthlycard_daily_remain_time", m_closeTimer);
			m_textCloseW.Value = TDWordsTable.Get("ui_monthlycard_daily_remain_time", m_closeTimer);
		}
	}

	private void RefreshRemainDayTime()
	{
		RefreshCloseText();
		int monthCardRemainDay = StoreManager.GetStore<MonthCardStore>().GetMonthCardRemainDay();
		if (monthCardRemainDay > 0)
		{
			m_textRemainTimeW.Value = TDWordsTable.Get("ui_monthlycard_remain_days_desc", monthCardRemainDay);
			m_textRemainTimeB.Value = TDWordsTable.Get("ui_monthlycard_remain_days_desc", monthCardRemainDay);
		}
		else
		{
			m_textRemainTimeW.Value = TDWordsTable.GetValue("ui_monthlycard_less_day_desc");
			m_textRemainTimeB.Value = TDWordsTable.GetValue("ui_monthlycard_less_day_desc");
		}
	}

	private void OnDayChange(EPlayerEvent id, VarList args)
	{
		string value = TDWordsTable.GetValue("tips_common_refresh");
		AzurWorld.FlymsgManager.ShowNormalMsg(value);
		UIManager.Close("pageMonthCardDailyReward");
	}

	private void OnClick_Continue()
	{
		if (!m_clicked)
		{
			m_clicked = true;
			m_goBlack.Value = false;
			m_goWhite.Value = false;
			m_mooncard.Play("anim_monthcard_get");
			GameAudioManager.StopSound(m_SoundMirrorOut);
			GameAudioManager.PlaySound("Play_SFX_System_UI_MonthlyPass_Signing_Mirror_Light");
			m_TimerComponent.AddTimerOnce("GetMonthCard", (float SetTime) =>
			{
				ShowCommonRewardPage();
				m_TimerComponent.ClearTimer();
				UIManager.Close(name);
			}, 2.2f);
		}
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		RefreshCloseText();
	}

	public void OnEsc()
	{
		if (InputManager.IsEnableGamePad)
		{
			OnClick_Continue();
		}
		else
		{
			UIManager.Close(name);
		}
	}

	private void ShowCommonRewardPage()
	{
		TDMonthlyCard data = TDBaseTable<TDMonthlyCardTable, TDMonthlyCard, int>.GetData(TDMallGameExtend.intVal(TDMallGameTable.GetData("MONTHLY_CADR_PURCHASE_SDK_ID")));
		StoreManager.GetStore<MonthCardStore>().OnOpenRewardPageQueue(data.dailyReward);
	}
}
