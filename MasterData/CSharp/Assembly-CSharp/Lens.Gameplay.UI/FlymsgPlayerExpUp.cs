using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class FlymsgPlayerExpUp : FlymsgModule
{
	private const string PROGRESS_RECT = "progressRect";

	private const string EXP_UP_ANIMATOR = "expUpAnim";

	private const string EXP_UP_TWEEN_CURVE = "playerExpUpTweenCurve";

	private const string CURRENT_LEVEL_TEXT = "txt_lv";

	private const string NEW_LEVEL_TEXT = "txt_newLv";

	private const string EXP_PROGRESS_TEXT = "txt_percent";

	private const string CONNECT_FORCE_NUM_TEXT = "txt_currencyNum";

	private const string CONNECT_FORCE_NUM_ACTIVE = "go_currency";

	private const string TECH_POINT_ACTIVE = "go_techPoint";

	private const string MODULE_TECH_POINT_GET = "moduleTechPointGet";

	private const string EXP_ICON_PROGRESS_PERCENTAGE = "progress";

	private const string STAR_POSITION = "starPos";

	private const string STAR_ROTATION = "starRot";

	private const string ANIMATION_ON_EVENT = "animEvent_onExpUp";

	private LTextMeshProUGUIBinderWrap<string> m_currentLevelText;

	private LTextMeshProUGUIBinderWrap<string> m_newLevelText;

	private LTextMeshProUGUIBinderWrap<string> m_progressText;

	private LTextMeshProUGUIBinderWrap<string> m_connectForceText;

	private GameObjectBinderWrapBool m_connectForceActive;

	private GameObjectBinderWrapBool m_techPointActive;

	private UIBindingBinderWrap<ModuleTechPointGetTop> m_moduleTechPointGet;

	private LImageBinderWrapFloat m_expIconProgress;

	private RectTransformBinderWrapVector2 m_starPos;

	private RectTransformBinderWrapQuaternion m_starRot;

	private LAnimationBinderWrap<UnityAction<string>> m_animEventHandler;

	private RectTransform m_progressRect;

	private Animator m_expUpAnim;

	private LAnimationCurveHolder m_expUpAnimCurve;

	private static readonly int LevelUp = Animator.StringToHash("LevelUp");

	private static readonly int Start = Animator.StringToHash("Start");

	private int m_lastLevel;

	private int m_currentLevel;

	private int m_maxLevel;

	private int m_lastExp;

	private int m_currentExp;

	private bool m_isLevelUp;

	private int m_maxExpForLastLevel;

	private int m_maxExpForCurrentLevel;

	private int m_maxExpForNow;

	private int m_offsetRadius = 15;

	private Vector2 m_maxStarPos = new Vector2(0f, 67f);

	private float m_interpolatedExp;

	private TweenerCore<float, float, FloatOptions> m_graphicTween;

	private TweenerCore<float, float, FloatOptions> m_textTween;

	private int m_timerHandle = -1;

	private PlayerExpUpOptions m_options;

	private bool m_LifecycleHandled;

	public override void BindComponent()
	{
		base.BindComponent();
		m_currentLevelText = new LTextMeshProUGUIBinderWrap<string>("txt_lv", bind);
		m_newLevelText = new LTextMeshProUGUIBinderWrap<string>("txt_newLv", bind);
		m_progressText = new LTextMeshProUGUIBinderWrap<string>("txt_percent", bind);
		m_connectForceText = new LTextMeshProUGUIBinderWrap<string>("txt_currencyNum", bind);
		m_connectForceActive = new GameObjectBinderWrapBool("go_currency", bind);
		m_techPointActive = new GameObjectBinderWrapBool("go_techPoint", bind);
		m_moduleTechPointGet = new UIBindingBinderWrap<ModuleTechPointGetTop>("moduleTechPointGet", bind, this);
		m_expIconProgress = new LImageBinderWrapFloat("progress", bind);
		m_starPos = new RectTransformBinderWrapVector2("starPos", bind);
		m_starRot = new RectTransformBinderWrapQuaternion("starRot", bind);
		m_animEventHandler = new LAnimationBinderWrap<UnityAction<string>>("animEvent_onExpUp", bind);
		m_progressRect = bind.GetComponent<RectTransform>("progressRect");
		m_expUpAnim = bind.GetComponent<Animator>("expUpAnim");
		m_expUpAnimCurve = bind.GetComponent<LAnimationCurveHolder>("playerExpUpTweenCurve");
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleTechPointGet.Dispose();
	}

	protected override void SetData(object data)
	{
		m_options = ((data is LuaTable table) ? new PlayerExpUpOptions(table) : null);
	}

	private bool TryInitOptions()
	{
		LuaTable luaTable = LuaShitManager.L_PlayerStore.DoFunc<LuaTable>("getExpUpParam");
		if (luaTable == null)
		{
			return false;
		}
		PlayerExpUpOptions playerExpUpOptions = new PlayerExpUpOptions(luaTable);
		m_lastLevel = playerExpUpOptions.lastLevel;
		m_currentLevel = playerExpUpOptions.currentLevel;
		m_maxLevel = TDBaseTable<TDPlayerLevelTable, TDPlayerLevel, int>.GetInstance().count;
		m_lastExp = playerExpUpOptions.lastExp;
		m_currentExp = playerExpUpOptions.currentExp;
		m_isLevelUp = playerExpUpOptions.isLevelUp;
		if (TDBaseTable<TDPlayerLevelTable, TDPlayerLevel, int>.GetData(m_lastLevel) == null || TDBaseTable<TDPlayerLevelTable, TDPlayerLevel, int>.GetData(m_currentLevel) == null)
		{
			return false;
		}
		m_maxExpForLastLevel = TDBaseTable<TDPlayerLevelTable, TDPlayerLevel, int>.GetData(m_lastLevel).exp;
		m_maxExpForCurrentLevel = TDBaseTable<TDPlayerLevelTable, TDPlayerLevel, int>.GetData(m_currentLevel).exp;
		m_maxExpForNow = m_maxExpForLastLevel;
		m_expUpAnim.enabled = true;
		m_expUpAnim.SetBool(LevelUp, m_isLevelUp);
		m_animEventHandler.Add = HandleAnimEvent;
		m_newLevelText.Value = m_currentLevel.ToString();
		int num = 0;
		for (int i = m_lastLevel + 1; i <= m_currentLevel; i++)
		{
			List<RewardData> rewardDataList = RewardUtil.GetRewardDataList(TDBaseTable<TDPlayerLevelTable, TDPlayerLevel, int>.GetData(i).reward);
			if (rewardDataList.Count >= 1)
			{
				num += rewardDataList.get_Item(0).itemNum;
			}
		}
		m_connectForceActive.Value = num > 0;
		if (num > 0)
		{
			m_connectForceText.Value = $"+{num}";
			AudioManager.Play("Play_SFX_System_UI_General_LvUp_Lianjie");
		}
		TechnologyStore store = TechnologyStore.GetStore();
		m_techPointActive.Value = StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(702) && store.TechnologyPoint > 0 && m_isLevelUp;
		if (m_techPointActive.Value)
		{
			m_moduleTechPointGet.Value.Refresh();
			m_moduleTechPointGet.Value.RegisterHotKey();
		}
		return true;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_LifecycleHandled = false;
		ClearTween();
		if (!TryInitOptions())
		{
			m_LifecycleHandled = true;
			AzurWorld.FlymsgManager.CancelFlymsg(uuid, "InvalidExpOptions");
		}
		else
		{
			LuaShitManager.L_PlayerStore.DoAction("onExpUpMsgStart", uuid);
			m_expUpAnim.SetBool(Start, value: true);
		}
	}

	public override bool OnPause()
	{
		ClearTween();
		m_animEventHandler.Remove = HandleAnimEvent;
		if (m_timerHandle != -1)
		{
			TimerMgr.instance.Stop(m_timerHandle);
			m_timerHandle = -1;
		}
		if (m_expUpAnim != null)
		{
			m_expUpAnim.SetBool(Start, value: false);
			m_expUpAnim.enabled = false;
		}
		m_LifecycleHandled = true;
		bool flag = base.OnPause();
		LuaShitManager.L_PlayerStore.DoAction("onExpUpMsgEnd", flag, uuid);
		return flag;
	}

	private void HandleAnimEvent(string eventName)
	{
		switch (eventName)
		{
		case "Dotween1":
		{
			m_currentLevelText.Value = m_lastLevel.ToString();
			m_progressText.Value = ((m_lastLevel == m_maxLevel) ? "MAX" : $"{m_lastExp}/{m_maxExpForLastLevel}");
			m_expIconProgress.Value = (float)m_lastExp / (float)m_maxExpForLastLevel;
			if (m_lastLevel == m_maxLevel && m_lastExp > m_maxExpForLastLevel)
			{
				m_starPos.Value = m_maxStarPos;
				m_starRot.Value = Quaternion.Euler(Vector3.zero);
				m_expIconProgress.Value = 1f;
				break;
			}
			m_interpolatedExp = m_lastExp;
			AnimationCurve animCurve2 = m_expUpAnimCurve.curves.get_Item(0);
			if (m_isLevelUp)
			{
				AudioManager.Play("Play_SFX_System_HUD_StarLevel_Upgrade_FX");
				AudioManager.Play("Play_SFX_System_HUD_StarLevel_Upgrade");
				if (EntityManager.ControllingEntity != null && EntityManager.ControllingEntity.IsValid())
				{
					MediaPackUtility.MediaPackPlay("pre_playerlevel_up", EntityManager.ControllingEntity, 1f, EEffectBindType.Local);
				}
				m_graphicTween = DOTween.To(GetterGraphic2, SetterGraphic2, 1f, 1f).SetEase(animCurve2);
				m_textTween = DOTween.To((DOGetter<float>)GetterText2, (DOSetter<float>)SetterText2, (float)m_maxExpForLastLevel, 1f).SetEase(animCurve2);
			}
			else
			{
				AudioManager.Play("Play_SFX_System_HUD_StarLevel_Increase");
				m_graphicTween = DOTween.To(GetterGraphic2, SetterGraphic2, (float)m_currentExp / (float)m_maxExpForLastLevel, 1.15f).SetEase(animCurve2);
				m_textTween = DOTween.To((DOGetter<float>)GetterText2, (DOSetter<float>)SetterText2, (float)m_currentExp, 1.15f).SetEase(animCurve2);
			}
			break;
		}
		case "Fresh":
			m_currentLevelText.Value = m_currentLevel.ToString();
			m_maxExpForNow = m_maxExpForCurrentLevel;
			break;
		case "Dotween2":
		{
			if (m_currentLevel == m_maxLevel)
			{
				m_progressText.Value = "MAX";
				m_starPos.Value = m_maxStarPos;
				m_starRot.Value = Quaternion.Euler(Vector3.zero);
				break;
			}
			m_expIconProgress.Value = 0f;
			m_interpolatedExp = 0f;
			AnimationCurve animCurve = m_expUpAnimCurve.curves.get_Item(1);
			if (m_currentExp > 0)
			{
				AudioManager.Play("Play_SFX_System_HUD_StarLevel_Increase");
			}
			m_graphicTween = DOTween.To(GetterGraphic, SetterGraphic, (float)m_currentExp / (float)m_maxExpForCurrentLevel, 1.3f).SetEase(animCurve);
			m_textTween = DOTween.To((DOGetter<float>)GetterText, (DOSetter<float>)SetterText, (float)m_currentExp, 1.3f).SetEase(animCurve);
			break;
		}
		case "Out":
			m_timerHandle = TimerMgr.instance.Once(OnTimeout, 2f);
			break;
		}
		float GetterGraphic()
		{
			return m_expIconProgress.Value;
		}
		float GetterGraphic2()
		{
			return m_expIconProgress.Value;
		}
		float GetterText()
		{
			return m_interpolatedExp;
		}
		float GetterText2()
		{
			return m_interpolatedExp;
		}
		void SetterGraphic(float newProgress)
		{
			if (!(m_progressRect == null))
			{
				m_expIconProgress.Value = newProgress;
				m_starPos.Value = CalculatePointOnCircle(newProgress * 360f, (m_progressRect.sizeDelta.x - 4f) / 2f - (float)m_offsetRadius);
				Vector2 circleCenter = CalculatePointOnCircle(newProgress * 360f * 1.01f, (m_progressRect.sizeDelta.x - 4f) / 2f - (float)m_offsetRadius);
				m_starRot.Value = CalculateTangentOnCircle(circleCenter, m_starPos.Value);
			}
		}
		void SetterGraphic2(float newProgress)
		{
			if (!(m_progressRect == null))
			{
				m_expIconProgress.Value = newProgress;
				m_starPos.Value = CalculatePointOnCircle(newProgress * 360f, (m_progressRect.sizeDelta.x - 4f) / 2f - (float)m_offsetRadius);
				Vector2 circleCenter = CalculatePointOnCircle(newProgress * 360f * 1.01f, (m_progressRect.sizeDelta.x - 4f) / 2f - (float)m_offsetRadius);
				m_starRot.Value = CalculateTangentOnCircle(circleCenter, m_starPos.Value);
			}
		}
		void SetterText(float newProgress)
		{
			m_interpolatedExp = newProgress;
			m_progressText.Value = $"{Mathf.CeilToInt(newProgress)}/{m_maxExpForNow}";
		}
		void SetterText2(float newProgress)
		{
			m_interpolatedExp = newProgress;
			m_progressText.Value = $"{Mathf.CeilToInt(newProgress)}/{m_maxExpForNow}";
		}
	}

	private void OnTimeout(float t)
	{
		m_LifecycleHandled = true;
		LuaShitManager.L_PlayerStore.DoAction("onExpUpMsgEnd", t1: false, uuid);
		CloseFlymsg();
	}

	public override void OnClose()
	{
		if (!m_LifecycleHandled)
		{
			m_LifecycleHandled = true;
			AzurWorld.FlymsgManager.CancelFlymsg(uuid, "ExpModuleClosed", closeModule: false);
		}
		ClearTween();
		m_animEventHandler.Remove = HandleAnimEvent;
		if (m_timerHandle != -1)
		{
			TimerMgr.instance.Stop(m_timerHandle);
			m_timerHandle = -1;
		}
		base.OnClose();
	}

	private void ClearTween()
	{
		if (m_graphicTween != null)
		{
			m_graphicTween.Kill();
			m_graphicTween = null;
		}
		if (m_textTween != null)
		{
			m_textTween.Kill();
			m_textTween = null;
		}
	}

	private Vector2 CalculatePointOnCircle(float inAngleDegrees, float inRadius)
	{
		float f = (inAngleDegrees + 270f) * (MathF.PI / 180f);
		return new Vector2(inRadius * Mathf.Cos(f), (0f - inRadius) * Mathf.Sin(f));
	}

	private Quaternion CalculateTangentOnCircle(Vector2 circleCenter, Vector2 posOnCircle)
	{
		Vector2 normalized = (posOnCircle - circleCenter).normalized;
		float z = Mathf.Atan2(normalized.y, normalized.x) * 57.29578f;
		return Quaternion.Euler(0f, 0f, z);
	}
}
