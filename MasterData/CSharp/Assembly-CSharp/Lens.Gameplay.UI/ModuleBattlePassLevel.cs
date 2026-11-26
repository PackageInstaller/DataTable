using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework.UI;
using Lens.Gameplay.UI.BattlePass;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleBattlePassLevel : UIModule
{
	protected const string TXT_CUR_EXP = "txtCurExp";

	protected const string TXT_CUR_WEEK_EXP = "txtCurWeekExp";

	protected const string TXT_CUR_LV = "txtCurLv";

	protected const string TXT_LV_DESC = "txtLvDesc";

	protected const string ON_CLICK_ADD_LEVEL = "onClickAddLevel";

	protected const string ACTIVE_ADD_LEVEL_BTN = "activeAddLevelBtn";

	protected const string ACTIVE_TXT_CUR_WEEK_EXP = "activeTxtCurWeekExp";

	protected const string ACTIVE_WEEK_EXP_MAX_STATE = "activeWeekExpMaxState";

	protected const string TXT_MAX_WEEK_EXP = "txtMaxWeekExp";

	protected const string ACTIVE_EXP_SLIDER = "activeExpSlider";

	protected const string TXT_CUR_EXP_LIGHT = "txtCurExpLight";

	protected const string TXT_CUR_WEEK_EXP_LIGHT = "txtCurWeekExpLight";

	protected const string ACTIVE_CUR_EXP = "activeCurExp";

	protected const string ACTIVE_CUR_EXP_LIGHT = "activeCurExpLight";

	protected const string ACTIVE_CUR_WEEK_EXP = "activeCurWeekExp";

	protected const string ACTIVE_CUR_WEEK_EXP_LIGHT = "activeCurWeekExpLight";

	protected const string TXT_LV_DESC_LIGHT = "txtLvDescLight";

	protected const string ACTIVE_LV_DESC = "activeLvDesc";

	protected const string ACTIVE_LV_DESC_LIGHT = "activeLvDescLight";

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurExp;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurWeekExp;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLvDesc;

	protected LButtonBinderWrap<UnityAction> m_onClickAddLevel;

	protected GameObjectBinderWrapBool m_activeAddLevelBtn;

	protected GameObjectBinderWrapBool m_activeTxtCurWeekExp;

	protected GameObjectBinderWrapBool m_activeWeekExpMaxState;

	protected LTextMeshProUGUIBinderWrap<string> m_txtMaxWeekExp;

	protected GameObjectBinderWrapBool m_activeExpSlider;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurExpLight;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurWeekExpLight;

	protected GameObjectBinderWrapBool m_activeCurExp;

	protected GameObjectBinderWrapBool m_activeCurExpLight;

	protected GameObjectBinderWrapBool m_activeCurWeekExp;

	protected GameObjectBinderWrapBool m_activeCurWeekExpLight;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLvDescLight;

	protected GameObjectBinderWrapBool m_activeLvDesc;

	protected GameObjectBinderWrapBool m_activeLvDescLight;

	protected const string ANIM_SLIDER = "animSlider";

	protected const string IMG_EXP = "imgExp";

	protected Animation m_animSlider;

	protected LImage m_imgExp;

	private Tweener m_tween;

	private TimerComponent m_timer;

	private bool bCacheIsDarkTheme;

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_animSlider = bind.GetComponent<Animation>("animSlider");
		m_imgExp = bind.GetComponent<LImage>("imgExp");
		m_txtCurExp = new LTextMeshProUGUIBinderWrap<string>("txtCurExp", bind);
		m_txtCurWeekExp = new LTextMeshProUGUIBinderWrap<string>("txtCurWeekExp", bind);
		m_txtCurLv = new LTextMeshProUGUIBinderWrap<string>("txtCurLv", bind);
		m_txtLvDesc = new LTextMeshProUGUIBinderWrap<string>("txtLvDesc", bind);
		m_onClickAddLevel = new LButtonBinderWrap<UnityAction>("onClickAddLevel", bind);
		m_activeAddLevelBtn = new GameObjectBinderWrapBool("activeAddLevelBtn", bind);
		m_activeTxtCurWeekExp = new GameObjectBinderWrapBool("activeTxtCurWeekExp", bind);
		m_activeWeekExpMaxState = new GameObjectBinderWrapBool("activeWeekExpMaxState", bind);
		m_txtMaxWeekExp = new LTextMeshProUGUIBinderWrap<string>("txtMaxWeekExp", bind);
		m_activeExpSlider = new GameObjectBinderWrapBool("activeExpSlider", bind);
		m_txtCurExpLight = new LTextMeshProUGUIBinderWrap<string>("txtCurExpLight", bind);
		m_txtCurWeekExpLight = new LTextMeshProUGUIBinderWrap<string>("txtCurWeekExpLight", bind);
		m_activeCurExp = new GameObjectBinderWrapBool("activeCurExp", bind);
		m_activeCurExpLight = new GameObjectBinderWrapBool("activeCurExpLight", bind);
		m_activeCurWeekExp = new GameObjectBinderWrapBool("activeCurWeekExp", bind);
		m_activeCurWeekExpLight = new GameObjectBinderWrapBool("activeCurWeekExpLight", bind);
		m_txtLvDescLight = new LTextMeshProUGUIBinderWrap<string>("txtLvDescLight", bind);
		m_activeLvDesc = new GameObjectBinderWrapBool("activeLvDesc", bind);
		m_activeLvDescLight = new GameObjectBinderWrapBool("activeLvDescLight", bind);
	}

	public override void Created()
	{
		m_txtLvDesc.Value = TDWordsTable.GetValue("ui_battlepass_levelname");
		m_txtLvDescLight.Value = TDWordsTable.GetValue("ui_battlepass_levelname");
		m_txtMaxWeekExp.Value = TDWordsTable.GetValue("ui_battlepass_levelmax_right");
		m_onClickAddLevel.Add = OnClickAddLevel;
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
		RefreshInfo();
	}

	public override void OnClose()
	{
		ClearTween();
		m_timer.ClearTimer();
		UnRegisterEvents();
		base.OnClose();
	}

	private void RegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.FullInfoSync, OnBattlePassInfoFullSync);
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.ExpInfoUpdate, OnExpInfoUpdate);
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.LevelUpdate, OnLevelUpdate);
	}

	private void UnRegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.FullInfoSync, OnBattlePassInfoFullSync);
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.ExpInfoUpdate, OnExpInfoUpdate);
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.LevelUpdate, OnLevelUpdate);
	}

	public void OnBattlePassInfoFullSync(EBattlePassStoreEvent id, VarList args)
	{
		if (BattlePassStore.CheckShowBattlePass())
		{
			RefreshInfo();
		}
	}

	private void OnExpInfoUpdate(EBattlePassStoreEvent id, VarList args)
	{
		if (args != null)
		{
			int oldExp = args.GetInt(0);
			int newExp = args.GetInt(1);
			int num = args.GetInt(2);
			int num2 = args.GetInt(3);
			if (num2 < num)
			{
				RefreshExp();
				return;
			}
			RefreshExp(updateProgressBar: false);
			DoExpTween(oldExp, newExp, num, num2);
		}
	}

	public void RefreshTheme(bool refresh = false, bool isDrak = false)
	{
		if (refresh)
		{
			bCacheIsDarkTheme = isDrak;
		}
		m_activeCurExp.Value = !bCacheIsDarkTheme;
		m_activeCurExpLight.Value = bCacheIsDarkTheme;
		m_activeCurWeekExp.Value = !bCacheIsDarkTheme;
		m_activeCurWeekExpLight.Value = bCacheIsDarkTheme;
		m_activeLvDesc.Value = !bCacheIsDarkTheme;
		m_activeLvDescLight.Value = bCacheIsDarkTheme;
	}

	private void OnLevelUpdate(EBattlePassStoreEvent id, VarList args)
	{
		RefreshLevel();
		if (store.IsMaxLevel())
		{
			RefreshExp();
		}
	}

	public void RefreshInfo()
	{
		RefreshTheme();
		RefreshLevel();
		RefreshExp();
	}

	private void RefreshLevel()
	{
		uint curLevel = store.GetCurLevel();
		m_txtCurLv.Value = $"{curLevel}";
		bool value = !store.IsMaxLevel();
		m_activeAddLevelBtn.Value = value;
	}

	private void RefreshExp(bool updateProgressBar = true)
	{
		bool flag = store.IsMaxLevel();
		m_activeExpSlider.Value = !flag;
		m_activeWeekExpMaxState.Value = flag;
		if (flag)
		{
			string value = TDWordsTable.GetValue("ui_battlepass_levelmax_left");
			m_txtCurExp.Value = value;
			m_txtCurExpLight.Value = value;
			m_imgExp.fillAmount = 1f;
			m_txtCurWeekExp.Value = "";
			m_txtCurWeekExpLight.Value = "";
			return;
		}
		int expForLevel = store.GetExpForLevel();
		uint curExp = store.GetCurExp();
		m_txtCurExp.Value = $"{curExp}/{expForLevel}";
		m_txtCurExpLight.Value = $"{curExp}/{expForLevel}";
		int maxExpForWeek = store.GetMaxExpForWeek();
		uint curWeekExp = store.GetCurWeekExp();
		string value2 = TDWordsTable.Get("ui_battlepass_level_weeklymax", curWeekExp, maxExpForWeek);
		m_txtCurWeekExp.Value = value2;
		m_txtCurWeekExpLight.Value = value2;
		if (updateProgressBar)
		{
			ClearTween();
			float fillAmount = (float)curExp / (float)expForLevel;
			m_imgExp.fillAmount = fillAmount;
		}
	}

	private void OnClickAddLevel()
	{
		if (ChargeUtil.CheckPaidDiamondNoDebt())
		{
			UIManager.Open("pageBattlePassBuyLevel");
		}
	}

	private void DoExpTween(int oldExp, int newExp, int oldLevel, int newLevel)
	{
		int maxExp = store.GetExpForLevel();
		m_imgExp.fillAmount = (float)oldExp / (float)maxExp;
		ClearTween();
		if (oldLevel == newLevel)
		{
			m_tween = m_imgExp.DOFillAmount((float)newExp / (float)maxExp, 1.167f);
			m_tween.SetEase(Ease.InOutQuart);
		}
		else
		{
			m_tween = m_imgExp.DOFillAmount(1f, 0.666f);
			m_tween.SetEase(Ease.InQuad);
			m_timer.AddTimerOnce("syncTweenTimer_1", (float _) =>
			{
				ClearTween();
				m_imgExp.fillAmount = 0f;
				if (newExp > 0)
				{
					m_timer.AddTimerOnce("syncTweenTimer_2", (float num) =>
					{
						m_tween = m_imgExp.DOFillAmount((float)newExp / (float)maxExp, 0.666f);
						m_tween.SetEase(Ease.InOutQuart);
					}, 0.01f);
				}
			}, 0.666f);
		}
		m_timer.AddTimerOnce("playExpAnim", (float _) =>
		{
			m_animSlider.Play("anim_battlepass_level_expslider_glow");
		}, 0.5f);
	}

	private void ClearTween()
	{
		if (m_tween != null && m_tween.IsActive())
		{
			m_tween.Kill();
			m_tween = null;
		}
	}
}
