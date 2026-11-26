using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pagePlayerExpUp")]
public class PagePlayerExpUp : Page
{
	private const string TXT_LV = "txt_lv";

	private const string TXT_PERCENT = "txt_percent";

	private const string PROGRESS = "progress";

	private const string STAR_POS = "starPos";

	private const string STAR_ROT = "starRot";

	private const string TXT_NEW_LV = "txt_newLv";

	private const string ANIM_EVENT_ON_EXP_UP = "animEvent_onExpUp";

	private const string TXT_CURRENCY_NUM = "txt_currencyNum";

	private const string GO_CURRENCY = "go_currency";

	private const string GO_TECH_POINT = "go_techPoint";

	private const string MODULE_TECH_POINT_GET = "moduleTechPointGet";

	private LTextMeshProUGUIBinderWrap<string> m_txtLv;

	private LTextMeshProUGUIBinderWrap<string> m_txtPercent;

	private LImageBinderWrapFloat m_progress;

	private RectTransformBinderWrapVector2 m_starPos;

	private RectTransformBinderWrapQuaternion m_starRot;

	private LTextMeshProUGUIBinderWrap<string> m_txtNewLv;

	private LAnimationBinderWrap<UnityAction<string>> m_animEventOnExpUp;

	private LTextMeshProUGUIBinderWrap<string> m_txtCurrencyNum;

	private GameObjectBinderWrapBool m_goCurrency;

	private GameObjectBinderWrapBool m_goTechPoint;

	private UIBindingBinderWrap<ModuleTechPointGetTop> m_moduleTechPointGet;

	private const string PROGRESS_RECT = "progressRect";

	private const string EXP_UP_ANIM = "expUpAnim";

	private const string PLAYER_EXP_UP_TWEEN_CURVE = "playerExpUpTweenCurve";

	private RectTransform m_progressRect;

	private Animator m_expUpAnim;

	private LAnimationCurveHolder m_playerExpUpTweenCurve;

	private const string AnimParamStart = "Start";

	private const string AnimParamLevelUp = "LevelUp";

	private const string AnimEventDotween1 = "Dotween1";

	private const string AnimEventFresh = "Fresh";

	private const string AnimEventDotween2 = "Dotween2";

	private const string AnimEventOut = "Out";

	private const string CloseTimerName = "playerExpUpClose";

	private const string AudioUpgradeFx = "Play_SFX_System_HUD_StarLevel_Upgrade_FX";

	private const string AudioUpgrade = "Play_SFX_System_HUD_StarLevel_Upgrade";

	private const string AudioIncrease = "Play_SFX_System_HUD_StarLevel_Increase";

	private const string UpgradeMediaPack = "pre_playerlevel_up";

	private const float FirstUpgradeDuration = 1f;

	private const float IncreaseDuration = 1.15f;

	private const float SecondUpgradeDuration = 1.3f;

	private const float MaxLevelCloseDelay = 1.3f;

	private const float OutCloseDelay = 2f;

	private const float OffsetRadius = 15f;

	private readonly Vector2 m_maxStarPos = new Vector2(0f, 67f);

	private TimerComponent m_timer;

	private Tween m_progressTween;

	private Tween m_valueTween;

	private bool m_isAnimEventRegistered;

	private int m_lastLv;

	private int m_curLv;

	private int m_maxLv;

	private int m_lastExp;

	private int m_curExp;

	private int m_needExp;

	private int m_curNeedExp;

	private int m_actualNeedExp;

	private bool m_isLevelUp;

	private float m_curValue;

	public override void BindComponent()
	{
		base.BindComponent();
		m_progressRect = bind.GetComponent<RectTransform>("progressRect");
		m_expUpAnim = bind.GetComponent<Animator>("expUpAnim");
		m_playerExpUpTweenCurve = bind.GetComponent<LAnimationCurveHolder>("playerExpUpTweenCurve");
		m_txtLv = new LTextMeshProUGUIBinderWrap<string>("txt_lv", bind);
		m_txtPercent = new LTextMeshProUGUIBinderWrap<string>("txt_percent", bind);
		m_progress = new LImageBinderWrapFloat("progress", bind);
		m_starPos = new RectTransformBinderWrapVector2("starPos", bind);
		m_starRot = new RectTransformBinderWrapQuaternion("starRot", bind);
		m_txtNewLv = new LTextMeshProUGUIBinderWrap<string>("txt_newLv", bind);
		m_animEventOnExpUp = new LAnimationBinderWrap<UnityAction<string>>("animEvent_onExpUp", bind);
		m_txtCurrencyNum = new LTextMeshProUGUIBinderWrap<string>("txt_currencyNum", bind);
		m_goCurrency = new GameObjectBinderWrapBool("go_currency", bind);
		m_goTechPoint = new GameObjectBinderWrapBool("go_techPoint", bind);
		m_moduleTechPointGet = new UIBindingBinderWrap<ModuleTechPointGetTop>("moduleTechPointGet", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleTechPointGet.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterAnimEvent();
		if (m_expUpAnim != null)
		{
			m_expUpAnim.SetBool("Start", value: true);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		KillTweens();
		RemoveCloseTimer();
		if (!TryInitFromLuaStore())
		{
			UIManager.Close(name);
		}
	}

	public override void OnClose()
	{
		UnregisterAnimEvent();
		RemoveCloseTimer();
		KillTweens();
		base.OnClose();
	}

	private void RegisterAnimEvent()
	{
		if (!m_isAnimEventRegistered)
		{
			m_animEventOnExpUp.Add = OnAnimEventOnExpUp;
			m_isAnimEventRegistered = true;
		}
	}

	private void UnregisterAnimEvent()
	{
		if (m_isAnimEventRegistered)
		{
			m_animEventOnExpUp.Remove = OnAnimEventOnExpUp;
			m_isAnimEventRegistered = false;
		}
	}

	private bool TryInitFromLuaStore()
	{
		LuaTable expUpParamTable = GetExpUpParamTable();
		if (expUpParamTable == null)
		{
			return false;
		}
		m_maxLv = Mathf.Max(1, TDBaseTable<TDPlayerLevelTable, TDPlayerLevel, int>.GetInstance().count);
		m_lastLv = ClampLevel(expUpParamTable.Get<int>("lastLv"));
		m_curLv = ClampLevel(expUpParamTable.Get<int>("curLv"));
		m_lastExp = Mathf.Max(0, expUpParamTable.Get<int>("lastExp"));
		m_curExp = Mathf.Max(0, expUpParamTable.Get<int>("curExp"));
		m_isLevelUp = expUpParamTable.Get<bool>("isLevelUp");
		m_needExp = GetNeedExp(m_lastLv);
		m_curNeedExp = GetNeedExp(m_curLv);
		m_actualNeedExp = m_needExp;
		m_curValue = m_lastExp;
		if (m_expUpAnim != null)
		{
			m_expUpAnim.enabled = true;
			m_expUpAnim.SetBool("LevelUp", m_isLevelUp);
		}
		m_txtNewLv.Value = m_curLv.ToString();
		RefreshRewardDisplay();
		ResetExpUpBlock();
		return true;
	}

	private LuaTable GetExpUpParamTable()
	{
		if (LuaShitManager.L_PlayerStore == null)
		{
			return null;
		}
		return LuaShitManager.L_PlayerStore.DoFunc<LuaTable>("getExpUpParam");
	}

	private void ResetExpUpBlock()
	{
		LuaTable l_PlayerStore = LuaShitManager.L_PlayerStore;
		if (l_PlayerStore != null)
		{
			l_PlayerStore.DoAction("ResetExpUp", t1: false);
		}
	}

	private void RefreshRewardDisplay()
	{
		int num = 0;
		for (int i = m_lastLv + 1; i <= m_curLv; i++)
		{
			string reward = TDBaseTable<TDPlayerLevelTable, TDPlayerLevel, int>.GetData(i).reward;
			if (!string.IsNullOrEmpty(reward))
			{
				List<RewardData> list = DataUtil.ParseRewardConfig(reward);
				if (list != null && list.Count > 0)
				{
					num += list.get_Item(0).itemNum;
				}
			}
		}
		m_goCurrency.Value = num > 0;
		m_txtCurrencyNum.Value = ((num > 0) ? $"+{num}" : string.Empty);
		TechnologyStore store = TechnologyStore.GetStore();
		m_goTechPoint.Value = store.TechnologyPoint > 0;
		if (store.TechnologyPoint > 0)
		{
			m_moduleTechPointGet.Value.Refresh();
		}
	}

	private void OnAnimEventOnExpUp(string eventName)
	{
		switch (eventName)
		{
		case "Dotween1":
			HandleDotween1();
			break;
		case "Fresh":
			HandleFresh();
			break;
		case "Dotween2":
			HandleDotween2();
			break;
		case "Out":
			StartCloseTimer(2f);
			break;
		}
	}

	private void HandleDotween1()
	{
		m_txtLv.Value = m_lastLv.ToString();
		m_txtPercent.Value = ((m_lastLv == m_maxLv) ? "MAX" : FormatExpText(m_lastExp, m_needExp));
		SetProgressImmediate(GetProgressRatio(m_lastExp, m_needExp));
		m_curValue = m_lastExp;
		if (m_lastLv == m_maxLv && m_lastExp > m_needExp)
		{
			SetMaxStarState();
			m_progress.Value = 1f;
		}
		else if (m_isLevelUp)
		{
			PlayUpgradeEffects();
			StartProgressTween(1f, 1f, 0);
			StartValueTween(m_needExp, 1f, 0);
		}
		else
		{
			AudioManager.Play("Play_SFX_System_HUD_StarLevel_Increase");
			StartProgressTween(GetProgressRatio(m_curExp, m_needExp), 1.15f, 0);
			StartValueTween(m_curExp, 1.15f, 0);
		}
	}

	private void HandleFresh()
	{
		m_txtLv.Value = m_curLv.ToString();
		m_actualNeedExp = m_curNeedExp;
	}

	private void HandleDotween2()
	{
		if (m_curLv == m_maxLv)
		{
			m_txtPercent.Value = "MAX";
			SetMaxStarState();
			StartCloseTimer(1.3f);
			return;
		}
		SetProgressImmediate(0f);
		m_curValue = 0f;
		m_txtPercent.Value = FormatExpText(0, m_actualNeedExp);
		if (m_curExp > 0)
		{
			AudioManager.Play("Play_SFX_System_HUD_StarLevel_Increase");
		}
		StartProgressTween(GetProgressRatio(m_curExp, m_curNeedExp), 1.3f, 1);
		StartValueTween(m_curExp, 1.3f, 1);
	}

	private void PlayUpgradeEffects()
	{
		AudioManager.Play("Play_SFX_System_HUD_StarLevel_Upgrade_FX");
		AudioManager.Play("Play_SFX_System_HUD_StarLevel_Upgrade");
		if (EntityManager.ControllingEntity != null && EntityManager.ControllingEntity.IsValid())
		{
			MediaPackUtility.MediaPackPlay("pre_playerlevel_up", EntityManager.ControllingEntity, 1f, Vector3.zero, EEffectBindType.Local);
		}
	}

	private void StartProgressTween(float endValue, float duration, int curveIndex)
	{
		m_progressTween?.Kill();
		m_progressTween = DOTween.To(GetProgressValue, SetProgressValue, endValue, duration);
		SetTweenEase(m_progressTween, curveIndex);
	}

	private void StartValueTween(float endValue, float duration, int curveIndex)
	{
		m_valueTween?.Kill();
		m_valueTween = DOTween.To(GetCurrentValue, SetCurrentValue, endValue, duration);
		SetTweenEase(m_valueTween, curveIndex);
	}

	private void SetTweenEase(Tween tween, int curveIndex)
	{
		if (tween != null)
		{
			AnimationCurve tweenCurve = GetTweenCurve(curveIndex);
			if (tweenCurve != null)
			{
				tween.SetEase(tweenCurve);
			}
			else
			{
				tween.SetEase(Ease.Linear);
			}
		}
	}

	private AnimationCurve GetTweenCurve(int curveIndex)
	{
		if (m_playerExpUpTweenCurve == null || m_playerExpUpTweenCurve.curves == null)
		{
			return null;
		}
		if (curveIndex < 0 || curveIndex >= m_playerExpUpTweenCurve.curves.Count)
		{
			return null;
		}
		return m_playerExpUpTweenCurve.curves.get_Item(curveIndex);
	}

	private float GetProgressValue()
	{
		return m_progress.Value;
	}

	private void SetProgressValue(float value)
	{
		SetProgressImmediate(value);
	}

	private void SetProgressImmediate(float value)
	{
		float num = Mathf.Clamp01(value);
		m_progress.Value = num;
		float progressRadius = GetProgressRadius();
		Vector2 vector = CalculatePointOnCircle(num * 360f, progressRadius);
		Vector2 circleCenter = CalculatePointOnCircle(num * 360f * 1.02f, progressRadius);
		m_starPos.Value = vector;
		m_starRot.Value = CalculateTangentOnCircle(circleCenter, vector);
	}

	private float GetCurrentValue()
	{
		return m_curValue;
	}

	private void SetCurrentValue(float value)
	{
		m_curValue = value;
		m_txtPercent.Value = FormatExpText(Mathf.CeilToInt(value), m_actualNeedExp);
	}

	private float GetProgressRadius()
	{
		if (m_progressRect == null)
		{
			return 0f;
		}
		return (m_progressRect.sizeDelta.x - 4f) * 0.5f - 15f;
	}

	private Vector2 CalculatePointOnCircle(float angleDegrees, float radius)
	{
		float num = angleDegrees * (MathF.PI / 180f);
		float x = Mathf.Cos(num + MathF.PI / 2f + MathF.PI) * radius;
		float y = Mathf.Sin(num + MathF.PI / 2f + MathF.PI) * radius * -1f;
		return new Vector2(x, y);
	}

	private Quaternion CalculateTangentOnCircle(Vector2 circleCenter, Vector2 selfPos)
	{
		Vector2 normalized = (selfPos - circleCenter).normalized;
		float z = Mathf.Atan2(normalized.y, normalized.x) * 57.29578f;
		return Quaternion.Euler(0f, 0f, z);
	}

	private void SetMaxStarState()
	{
		m_starPos.Value = m_maxStarPos;
		m_starRot.Value = Quaternion.Euler(Vector3.zero);
	}

	private void StartCloseTimer(float delay)
	{
		RemoveCloseTimer();
		m_timer?.AddTimerOnce("playerExpUpClose", OnCloseTimer, delay);
	}

	private void OnCloseTimer(float _)
	{
		UIManager.Close(name);
	}

	private void RemoveCloseTimer()
	{
		m_timer?.RemoveTimer("playerExpUpClose");
	}

	private void KillTweens()
	{
		m_progressTween?.Kill();
		m_progressTween = null;
		m_valueTween?.Kill();
		m_valueTween = null;
	}

	private int ClampLevel(int level)
	{
		return Mathf.Clamp(level, 1, m_maxLv);
	}

	private int GetNeedExp(int level)
	{
		return Mathf.Max(1, TDBaseTable<TDPlayerLevelTable, TDPlayerLevel, int>.GetData(level).exp);
	}

	private float GetProgressRatio(int currentExp, int totalExp)
	{
		if (totalExp <= 0)
		{
			return 0f;
		}
		return Mathf.Clamp01((float)currentExp / (float)totalExp);
	}

	private string FormatExpText(int currentExp, int totalExp)
	{
		return $"{currentExp}/{Mathf.Max(1, totalExp)}";
	}
}
