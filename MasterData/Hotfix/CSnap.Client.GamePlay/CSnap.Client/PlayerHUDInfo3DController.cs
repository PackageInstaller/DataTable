using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class PlayerHUDInfo3DController : UI3dScreenController
{
	[SerializeField]
	private BattlePlayerHudConfig _hudConfig;

	private const string Ani_HP_Normal = "Ani_PlayerHUDInfo3DController_Normal_In";

	private const string Ani_HP_Warn = "Ani_PlayerHUDInfo3DController_Warn_In";

	private const string Ani_HP_Error = "Ani_PlayerHUDInfo3DController_Error_In";

	public Animator ani_stateChange;

	public GameObject go_icon;

	public SpriteRenderer img_bg;

	public SpriteRenderer img_hpTrue;

	public UICircleBarController sliderHpShadow;

	public UICircleBarController sliderHpTrue;

	public UICircleBarController sliderArmorShadow;

	public UICircleBarController sliderArmorTrue;

	private Entity m_cacheEntity;

	private float m_maxHealth;

	private float m_maxArmor;

	private short m_curHpStage;

	private uint m_colorTimerId;

	public short _hpStage = 1;

	public Color startColor;

	public Color endColor;

	private bool alert;

	public override e3dUIScreenId GetType()
	{
		return e3dUIScreenId.PlayerHUDInfo3DController;
	}

	protected override void OnOpen()
	{
		Signals.Get<ReconnectBattleSignal>().AddListener(onConnectionSuccess);
	}

	protected override void OnClose()
	{
		Signals.Get<ReconnectBattleSignal>().RemoveListener(onConnectionSuccess);
	}

	protected override void OnShow()
	{
		base.OnShow();
		IMessageSystem service = OwnerWorld.GetService<IMessageSystem>("MessageService");
		service.AddListenerCB<string>(50001u, OnOpenAlertView);
		service.AddListenerCB<string>(50002u, OnCloseAlertView);
		AddCompListener();
		RefreshUI(EPropertyEnum.None);
	}

	protected override void OnHide()
	{
		base.OnHide();
		if (OwnerWorld == null)
		{
			return;
		}
		IMessageSystem service = OwnerWorld.GetService<IMessageSystem>("MessageService");
		if (service != null)
		{
			service.RemoveListenerCB<string>(50001u, OnOpenAlertView);
			service.RemoveListenerCB<string>(50002u, OnCloseAlertView);
			RemoveCompListener();
			if (m_colorTimerId != 0)
			{
				MonoSingleton<TimerManager>.Instance.RemoveTimer(m_colorTimerId);
			}
		}
	}

	private void AddCompListener()
	{
		m_cacheEntity = OwnerEntity;
		if (m_cacheEntity != null)
		{
			m_cacheEntity.GetComponent<PropertyComponent, Game>().RegisterOnValueChangeEvent(EPropertyEnum.Health, OnCharacterHealthChange);
			m_cacheEntity.GetComponent<PropertyComponent, Game>().RegisterOnValueChangeEvent(EPropertyEnum.MaxHealth, OnCharacterMaxHealthChange);
			m_cacheEntity.GetComponent<PropertyComponent, Game>().RegisterOnValueChangeEvent(EPropertyEnum.Armor, OnCharacterArmorChange);
			m_cacheEntity.GetComponent<PropertyComponent, Game>().RegisterOnValueChangeEvent(EPropertyEnum.MaxArmor, OnCharacterMaxArmorChange);
		}
	}

	private void RemoveCompListener()
	{
		if (m_cacheEntity != null)
		{
			PropertyComponent component = m_cacheEntity.GetComponent<PropertyComponent, Game>();
			if (component != null)
			{
				component?.UnRegisterOnValueChangeEvent(EPropertyEnum.Health, OnCharacterHealthChange);
				component?.UnRegisterOnValueChangeEvent(EPropertyEnum.MaxHealth, OnCharacterMaxHealthChange);
				component?.UnRegisterOnValueChangeEvent(EPropertyEnum.Armor, OnCharacterArmorChange);
				component?.UnRegisterOnValueChangeEvent(EPropertyEnum.MaxArmor, OnCharacterMaxArmorChange);
			}
		}
	}

	private void OnEnable()
	{
		RefreshUI(EPropertyEnum.None);
	}

	private void RefreshUI(EPropertyEnum type)
	{
		if (OwnerEntity == null)
		{
			InitHealth(1f);
			SetHealth(1f, immediately: true);
			InitArmor(1f);
			SetArmor(1f);
			return;
		}
		switch (type)
		{
		case EPropertyEnum.Health:
		{
			float finalPropertyValue10 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, _ownerEntityId, EPropertyEnum.Health, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
			SetHealth(finalPropertyValue10);
			break;
		}
		case EPropertyEnum.MaxHealth:
		{
			float finalPropertyValue8 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, _ownerEntityId, EPropertyEnum.MaxHealth, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
			float finalPropertyValue9 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, _ownerEntityId, EPropertyEnum.Health, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
			InitHealth(finalPropertyValue8);
			SetHealth(finalPropertyValue9);
			break;
		}
		case EPropertyEnum.Armor:
		{
			float finalPropertyValue7 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, _ownerEntityId, EPropertyEnum.Armor, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
			SetArmor(finalPropertyValue7);
			break;
		}
		case EPropertyEnum.MaxArmor:
		{
			float finalPropertyValue5 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, _ownerEntityId, EPropertyEnum.MaxArmor, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
			float finalPropertyValue6 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, _ownerEntityId, EPropertyEnum.Armor, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
			InitArmor(finalPropertyValue5);
			SetArmor(finalPropertyValue6);
			break;
		}
		default:
		{
			float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, _ownerEntityId, EPropertyEnum.MaxHealth, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
			float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, _ownerEntityId, EPropertyEnum.Health, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
			InitHealth(finalPropertyValue);
			SetHealth(finalPropertyValue2, immediately: true);
			float finalPropertyValue3 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, _ownerEntityId, EPropertyEnum.MaxArmor, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
			float finalPropertyValue4 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, _ownerEntityId, EPropertyEnum.Armor, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
			InitArmor(finalPropertyValue3);
			SetArmor(finalPropertyValue4);
			break;
		}
		}
	}

	private void InitHealth(float max)
	{
		m_maxHealth = max;
		int value = Mathf.CeilToInt(max / (float)_hudConfig.HealthUnitValue);
		value = Mathf.Clamp(value, _hudConfig.HealthMinUnitNum, _hudConfig.HealthMaxUnitNum);
		sliderHpTrue.Density = value;
		value += _hudConfig.HealthShadowOffset;
		value = Mathf.Clamp(value, _hudConfig.HealthMinUnitNum, _hudConfig.HealthMaxUnitNum);
		sliderHpShadow.Density = value;
	}

	private void InitArmor(float max)
	{
		m_maxArmor = max;
		bool flag = max > 0f;
		if (sliderArmorShadow.gameObject.activeSelf != flag)
		{
			sliderArmorTrue.gameObject.SetActive(flag);
			sliderArmorShadow.gameObject.SetActive(flag);
		}
		if (flag)
		{
			int value = Mathf.CeilToInt(max / (float)_hudConfig.ArmorUnitValue);
			value = Mathf.Clamp(value, _hudConfig.ArmorMinUnitNum, _hudConfig.ArmorMaxUnitNum);
			sliderArmorTrue.Density = value;
			value += _hudConfig.ArmorShadowOffset;
			value = Mathf.Clamp(value, _hudConfig.ArmorMinUnitNum, _hudConfig.ArmorMaxUnitNum);
			sliderArmorShadow.Density = value;
		}
	}

	private void SetHealth(float cur, bool immediately = false)
	{
		float value = cur / m_maxHealth;
		value = Mathf.Clamp(value, 0f, 1f);
		sliderHpTrue.ControlLerp = value;
		short hpStage = GetHpStage(value);
		if (immediately || hpStage != m_curHpStage)
		{
			OnChangeColor(hpStage, immediately);
		}
	}

	private void SetArmor(float cur)
	{
		float value = cur / m_maxArmor;
		value = Mathf.Clamp(value, 0f, 1f);
		sliderArmorTrue.ControlLerp = value;
	}

	private short GetHpStage(float value)
	{
		if (value > _hudConfig.WarnThreshold)
		{
			return 0;
		}
		if (value > _hudConfig.ErrorThreshold)
		{
			return 1;
		}
		return 2;
	}

	[ContextMenu("OnChangeColor")]
	public void OnChangeColor()
	{
		OnChangeColor(_hpStage, immediately: true);
	}

	private void OnChangeColor(short hpStage, bool immediately = false)
	{
		if (gameObject == null || !gameObject.activeInHierarchy)
		{
			return;
		}
		m_curHpStage = hpStage;
		go_icon.SetActive(m_curHpStage == 2);
		Color32 color;
		string stateName;
		switch (hpStage)
		{
		case 2:
			color = _hudConfig.Color_Error;
			stateName = "Ani_PlayerHUDInfo3DController_Error_In";
			break;
		case 1:
			color = _hudConfig.Color_Warn;
			stateName = "Ani_PlayerHUDInfo3DController_Warn_In";
			break;
		default:
			color = _hudConfig.Color_Normal;
			stateName = "Ani_PlayerHUDInfo3DController_Normal_In";
			break;
		}
		if (immediately)
		{
			if (ani_stateChange != null)
			{
				ani_stateChange.Play(stateName, 0, 1f);
				ani_stateChange.Update(0f);
			}
			ChangeColor(color);
			return;
		}
		if (ani_stateChange != null)
		{
			ani_stateChange.Play(stateName, 0, 0f);
		}
		if (m_colorTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(m_colorTimerId);
		}
		startColor = img_hpTrue.color;
		endColor = color;
		m_colorTimerId = MonoSingleton<TimerManager>.Instance.AddTimer(PlayColorLerp());
	}

	private void ChangeColor(Color targetColor)
	{
		img_hpTrue.color = targetColor;
	}

	private IEnumerator PlayColorLerp()
	{
		float elapsedTime = 0f;
		while (elapsedTime < _hudConfig.ColorDurationTime)
		{
			elapsedTime += Time.deltaTime;
			float t = Mathf.Clamp01(elapsedTime / _hudConfig.ColorDurationTime);
			Color targetColor = Color.Lerp(startColor, endColor, t);
			ChangeColor(targetColor);
			yield return null;
		}
		ChangeColor(endColor);
	}

	private void onConnectionSuccess(bool isSuccess)
	{
		if (isSuccess && IsShow)
		{
			RemoveCompListener();
			AddCompListener();
			RefreshUI(EPropertyEnum.None);
		}
	}

	[ContextMenu("ChangeAlertView")]
	private void OnChangeAlert()
	{
		alert = !alert;
		ani_stateChange.SetBool("alert", alert);
	}

	private void OnOpenAlertView(string screenId)
	{
		if (PawnUtil.IsAlive(OwnerEntity))
		{
			ani_stateChange.SetBool("alert", value: true);
		}
	}

	private void OnCloseAlertView(string screenId)
	{
		ani_stateChange.SetBool("alert", value: false);
	}

	private void OnCharacterChangeNotify(uint oldEntityID, uint newEntityID)
	{
	}

	private void OnCharacterMaxHealthChange(PropertyChangeInfo propertyChangeInfo)
	{
		RefreshUI(EPropertyEnum.MaxHealth);
	}

	private void OnCharacterHealthChange(PropertyChangeInfo propertyChangeInfo)
	{
		RefreshUI(EPropertyEnum.Health);
	}

	private void OnCharacterMaxArmorChange(PropertyChangeInfo propertyChangeInfo)
	{
		RefreshUI(EPropertyEnum.MaxArmor);
	}

	private void OnCharacterArmorChange(PropertyChangeInfo propertyChangeInfo)
	{
		RefreshUI(EPropertyEnum.Armor);
	}

	private IEnumerator FadeSprite(SpriteRenderer spr, float startAlpha, float endAlpha)
	{
		float elapsedTime = 0f;
		float fadeDuration = 1f;
		Color startColor = spr.color;
		while (elapsedTime < fadeDuration)
		{
			elapsedTime += Time.deltaTime;
			float a = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / fadeDuration);
			spr.color = new Color(startColor.r, startColor.g, startColor.b, a);
			yield return null;
		}
		spr.color = new Color(startColor.r, startColor.g, startColor.b, endAlpha);
	}
}
