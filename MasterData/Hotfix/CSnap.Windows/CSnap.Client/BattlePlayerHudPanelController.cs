#define LOG_WARNING
using System;
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using DG.Tweening;
using Entitas;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class BattlePlayerHudPanelController : ABattlePanelController
{
	private class HudPiece
	{
		public GameObject go_bg;

		public Image img;
	}

	private const string FxAniName = "Ani_BattlePlayerHudPanelController_HP";

	private const string ArmorFxAniName = "Ani_BattlePlayerHudPanelController_Armor";

	private const string HealFxAniName = "Ani_BattlePlayerHudPanelController_Heal";

	private HudState _hudState = HudState.Count | HudState.GameResultHideUI | HudState.TimelineHideUI | HudState.FullScreenHideUI | HudState.Observing | HudState.ScanHideUI;

	private MonoBattlePlayerHudPanelController monoData;

	[SerializeField]
	private BattlePlayerHudConfig _hudConfig;

	[Header("治疗特效持续时间")]
	public float OnHealEffectDuration = 0.6f;

	private RectMask2D armorMask;

	private RectMask2D healthMask;

	private RectMask2D healthShadowMask;

	private float armorMaskWidth;

	private float healthMaskWidth;

	private float m_maxHealth;

	private float m_maxArmor;

	private float m_curHp;

	private float m_curArmor;

	[SerializeField]
	private short m_curHpStage;

	private uint m_colorTimerId;

	private List<HudPiece> m_armorPieceLst = new List<HudPiece>();

	private List<HudPiece> m_healthPieceLst = new List<HudPiece>();

	private List<Image> m_healthShadowPieceLst = new List<Image>();

	private int m_activeHealthPieceCount;

	private uint m_cacheEntityId;

	private Entity m_cacheEntity;

	private float m_stopHealAnimTime;

	private Tweener hpShadowTweener;

	private Color startColor;

	private Color endColor;

	public short _hpStage = 1;

	private Action<bool> _onConnectionSuccess;

	private Animation shieldHurtAni;

	private Animation hurtAni;

	private Animation ani_Error;

	private Animation healAni;

	protected override void OnInit()
	{
		base.OnInit();
	}

	protected override bool CheckCanOpen()
	{
		return true;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		Signals.Get<ReconnectBattleSignal>().AddListener(_onConnectionSuccess);
		Signals.Get<OnHealEntityList>().AddListener(OnHealEntityList);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		Signals.Get<ReconnectBattleSignal>().RemoveListener(_onConnectionSuccess);
		Signals.Get<OnHealEntityList>().RemoveListener(OnHealEntityList);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		if (hpShadowTweener != null)
		{
			hpShadowTweener.Kill();
			hpShadowTweener = null;
		}
	}

	protected override void OnShow()
	{
		AddCompListener();
		AddUpdate(4);
		RefreshUI(EPropertyEnum.None);
	}

	protected override void OnHide()
	{
		if ((bool)monoData.transFxLight)
		{
			UIUtils.SetActive(monoData.transFxLight.gameObject, flag: false);
		}
		RemoveCompListener();
		RemoveUpdate();
		if (m_colorTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(m_colorTimerId);
			m_colorTimerId = 0u;
		}
		m_stopHealAnimTime = 0f;
		healAni.gameObject.SetActive(value: false);
	}

	private void AddCompListener()
	{
		m_cacheEntityId = PawnUtil.GetLocalRoleEntityId(m_UIBattleWorld);
		m_cacheEntity = m_UIBattleWorld.GetEntity(m_cacheEntityId);
		if (m_cacheEntity != null)
		{
			m_cacheEntity.GetComponent<PropertyComponent, Game>().RegisterOnValueChangeEvent(EPropertyEnum.Health, OnCharacterHealthChange);
			m_cacheEntity.GetComponent<PropertyComponent, Game>().RegisterOnValueChangeEvent(EPropertyEnum.MaxHealth, OnCharacterMaxHealthChange);
			m_cacheEntity.GetComponent<PropertyComponent, Game>().RegisterOnValueChangeEvent(EPropertyEnum.Armor, OnCharacterArmorChange);
			m_cacheEntity.GetComponent<PropertyComponent, Game>().RegisterOnValueChangeEvent(EPropertyEnum.MaxArmor, OnCharacterMaxArmorChange);
		}
		else
		{
			Log.Warning($"[3DUI][PlayerHud] {GetType()}--{m_cacheEntityId} OwnerEntity is null.");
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

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	protected override void OnBattleUpdate()
	{
		base.OnBattleUpdate();
		if (m_stopHealAnimTime > 0f && Time.time >= m_stopHealAnimTime)
		{
			m_stopHealAnimTime = 0f;
			healAni.Stop();
			healAni.gameObject.SetActive(value: false);
		}
	}

	private void OnRectTransformDimensionsChange()
	{
	}

	private void RefreshUI(EPropertyEnum type)
	{
		if (m_cacheEntity == null)
		{
			InitHealth(1f);
			SetHealth(1f, immediately: true);
			InitArmor(1f);
			SetArmor(1f, immediately: true);
			return;
		}
		switch (type)
		{
		case EPropertyEnum.Health:
		{
			float finalPropertyValue10 = GamePlayStaticUtils.GetFinalPropertyValue(m_UIBattleWorld, m_cacheEntityId, EPropertyEnum.Health);
			SetHealth(finalPropertyValue10);
			break;
		}
		case EPropertyEnum.MaxHealth:
		{
			float finalPropertyValue8 = GamePlayStaticUtils.GetFinalPropertyValue(m_UIBattleWorld, m_cacheEntityId, EPropertyEnum.MaxHealth);
			float finalPropertyValue9 = GamePlayStaticUtils.GetFinalPropertyValue(m_UIBattleWorld, m_cacheEntityId, EPropertyEnum.Health);
			InitHealth(finalPropertyValue8);
			SetHealth(finalPropertyValue9);
			break;
		}
		case EPropertyEnum.Armor:
		{
			float finalPropertyValue7 = GamePlayStaticUtils.GetFinalPropertyValue(m_UIBattleWorld, m_cacheEntityId, EPropertyEnum.Armor);
			SetArmor(finalPropertyValue7);
			break;
		}
		case EPropertyEnum.MaxArmor:
		{
			float finalPropertyValue5 = GamePlayStaticUtils.GetFinalPropertyValue(m_UIBattleWorld, m_cacheEntityId, EPropertyEnum.MaxArmor);
			float finalPropertyValue6 = GamePlayStaticUtils.GetFinalPropertyValue(m_UIBattleWorld, m_cacheEntityId, EPropertyEnum.Armor);
			InitArmor(finalPropertyValue5);
			SetArmor(finalPropertyValue6);
			break;
		}
		default:
		{
			float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(m_UIBattleWorld, m_cacheEntityId, EPropertyEnum.MaxHealth);
			float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(m_UIBattleWorld, m_cacheEntityId, EPropertyEnum.Health);
			InitHealth(finalPropertyValue);
			SetHealth(finalPropertyValue2, immediately: true);
			float finalPropertyValue3 = GamePlayStaticUtils.GetFinalPropertyValue(m_UIBattleWorld, m_cacheEntityId, EPropertyEnum.MaxArmor);
			float finalPropertyValue4 = GamePlayStaticUtils.GetFinalPropertyValue(m_UIBattleWorld, m_cacheEntityId, EPropertyEnum.Armor);
			InitArmor(finalPropertyValue3);
			SetArmor(finalPropertyValue4, immediately: true);
			break;
		}
		}
	}

	private void InitHealth(float max)
	{
		m_maxHealth = max;
		int value = Mathf.CeilToInt(max / (float)_hudConfig.HealthUnitValue);
		value = Mathf.Clamp(value, _hudConfig.HealthMinUnitNum, _hudConfig.HealthMaxUnitNum) - 2;
		value = Mathf.Max(0, value);
		if (m_healthPieceLst.Count == 0)
		{
			m_healthPieceLst.Add(new HudPiece
			{
				go_bg = monoData.goBgM,
				img = monoData.imgHpM
			});
		}
		if (m_healthShadowPieceLst.Count == 0)
		{
			m_healthShadowPieceLst.Add(monoData.imgHpMS);
		}
		m_activeHealthPieceCount = value;
		InitUnitBar(value, m_healthPieceLst, monoData.transHpBg, monoData.transHp);
		InitUnitBar(value, m_healthShadowPieceLst, monoData.transHpShadow);
		float value2 = m_curHp / m_maxHealth;
		short hpStage = GetHpStage(value2);
		OnChangeColor(hpStage, immediately: true);
		RectTransform component = healthMask.GetComponent<RectTransform>();
		healthMaskWidth = component.rect.width;
	}

	private void SetHealth(float cur, bool immediately = false)
	{
		bool flag = m_curHp > cur;
		m_curHp = cur;
		float num = cur / m_maxHealth;
		short hpStage = GetHpStage(num);
		int num2 = GetHpPercent(num * 100f);
		if (num2 == 0 && cur > 0f)
		{
			num2 = 1;
		}
		monoData.txtHp.SetText(IntToStringCache.ToStringCached(num2));
		num = 1f - Mathf.Clamp(num, 0f, 1f);
		float num3 = healthMaskWidth * num;
		Vector4 padding = healthMask.padding;
		padding.z = num3;
		healthMask.padding = padding;
		if (immediately || hpStage != m_curHpStage)
		{
			OnChangeColor(hpStage, immediately);
		}
		if (flag)
		{
			AnimateMaskPadding(healthShadowMask, num3, immediately);
			if (monoData.transFxLight != null)
			{
				RectTransform rectTransform = monoData.transHp as RectTransform;
				Vector3 localPosition = monoData.transFxLight.localPosition;
				localPosition.x = rectTransform.rect.xMax - num3;
				monoData.transFxLight.localPosition = localPosition;
				UIUtils.SetActive(monoData.transFxLight.gameObject, flag: true);
				hurtAni.get_Item("Ani_BattlePlayerHudPanelController_HP").enabled = true;
				hurtAni.get_Item("Ani_BattlePlayerHudPanelController_HP").time = 0f;
				hurtAni.Play("Ani_BattlePlayerHudPanelController_HP");
			}
		}
		else
		{
			AnimateMaskPadding(healthShadowMask, num3, immediately: true);
			if (monoData.transFxLight != null && !hurtAni.isPlaying)
			{
				UIUtils.SetActive(monoData.transFxLight.gameObject, flag: false);
			}
		}
	}

	private int GetHpPercent(float value)
	{
		if (float.IsNaN(value))
		{
			return 0;
		}
		if (value < 0f)
		{
			value = 0f;
		}
		if (value > 100f)
		{
			value = 100f;
		}
		if (value > 99.9999f)
		{
			return 100;
		}
		if (value >= 99f && value <= 99.9999f)
		{
			return 99;
		}
		if (value < 1E-05f)
		{
			return 0;
		}
		if (value <= 1f)
		{
			return 1;
		}
		return Mathf.RoundToInt(value);
	}

	private void InitArmor(float max)
	{
		m_maxArmor = max;
		int value = Mathf.CeilToInt(max / (float)_hudConfig.ArmorUnitValue);
		value = Mathf.Clamp(value, _hudConfig.ArmorMinUnitNum, _hudConfig.ArmorMaxUnitNum) - 2;
		value = Mathf.Max(0, value);
		if (m_armorPieceLst.Count == 0)
		{
			m_armorPieceLst.Add(new HudPiece
			{
				go_bg = monoData.goShieldBgM,
				img = monoData.imgShieldM
			});
		}
		InitUnitBar(value, m_armorPieceLst, monoData.transShieldBg, monoData.transShield);
		RectTransform component = armorMask.GetComponent<RectTransform>();
		armorMaskWidth = component.rect.width;
	}

	private void SetArmor(float cur, bool immediately = false)
	{
		bool flag = m_curArmor > cur;
		m_curArmor = cur;
		float value = cur / m_maxArmor;
		value = 1f - Mathf.Clamp(value, 0f, 1f);
		float num = armorMaskWidth * value;
		Vector4 padding = armorMask.padding;
		padding.z = num;
		armorMask.padding = padding;
		if (flag)
		{
			if (monoData.transFxLight != null)
			{
				RectTransform rectTransform = monoData.transShield as RectTransform;
				Vector3 localPosition = monoData.transArmorLight.localPosition;
				localPosition.x = rectTransform.rect.xMax - num;
				monoData.transArmorLight.localPosition = localPosition;
				UIUtils.SetActive(monoData.transArmorLight.gameObject, flag: true);
				shieldHurtAni.get_Item("Ani_BattlePlayerHudPanelController_Armor").enabled = true;
				shieldHurtAni.get_Item("Ani_BattlePlayerHudPanelController_Armor").time = 0f;
				shieldHurtAni.Play("Ani_BattlePlayerHudPanelController_Armor");
			}
		}
		else if (monoData.transArmorLight != null && !shieldHurtAni.isPlaying)
		{
			UIUtils.SetActive(monoData.transArmorLight.gameObject, flag: false);
		}
	}

	private void InitUnitBar(int targetCount, List<HudPiece> itemLst, Transform bgParent, Transform imgParent)
	{
		int num = itemLst.Count;
		int num2 = targetCount - num;
		for (int i = 0; i < num; i++)
		{
			bool flag = i < targetCount;
			UIUtils.SetActive(itemLst.get_Item(i).go_bg, flag);
			UIUtils.SetActive(itemLst.get_Item(i).img.gameObject, flag);
		}
		if (num2 > 0)
		{
			for (int j = 0; j < num2; j++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(itemLst.get_Item(0).go_bg, bgParent);
				GameObject gameObject2 = UnityEngine.Object.Instantiate(itemLst.get_Item(0).img.gameObject, imgParent);
				gameObject.transform.SetSiblingIndex(++num);
				gameObject2.transform.SetSiblingIndex(num);
				itemLst.Add(new HudPiece
				{
					go_bg = gameObject,
					img = gameObject2.GetComponent<Image>()
				});
			}
		}
		bgParent.GetComponent<UILayoutGroup>().RefreshLayout();
		imgParent.GetComponent<UILayoutGroup>().RefreshLayout();
	}

	private void InitUnitBar(int targetCount, List<Image> imgLst, Transform imgParent)
	{
		int count = imgLst.Count;
		int num = targetCount - count;
		for (int i = 0; i < count; i++)
		{
			bool flag = i < targetCount;
			UIUtils.SetActive(imgLst.get_Item(i).gameObject, flag);
		}
		if (num > 0)
		{
			for (int j = 0; j < num; j++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(imgLst.get_Item(0).gameObject, imgParent);
				gameObject.transform.SetSiblingIndex(count);
				imgLst.Add(gameObject.GetComponent<Image>());
			}
		}
		imgParent.GetComponent<UILayoutGroup>().RefreshLayout();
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

	private void AnimateMaskPadding(RectMask2D mask, float targetValue, bool immediately = false)
	{
		Vector4 padding = mask.padding;
		if (hpShadowTweener != null && (hpShadowTweener.IsComplete() || !hpShadowTweener.IsActive()))
		{
			hpShadowTweener = null;
		}
		if (immediately)
		{
			if (hpShadowTweener != null)
			{
				hpShadowTweener.Kill();
				hpShadowTweener = null;
			}
			padding.z = targetValue;
			healthShadowMask.padding = padding;
		}
		else if (hpShadowTweener != null)
		{
			hpShadowTweener.ChangeEndValue(targetValue, _hudConfig.HurtHpDurationTime, snapStartValue: true);
		}
		else
		{
			hpShadowTweener = DOTween.To(() => padding.z, (float z) =>
			{
				padding.z = z;
				mask.padding = padding;
			}, targetValue, _hudConfig.HurtHpDurationTime).SetEase(Ease.OutQuad);
		}
	}

	private void OnChangeColor(short hpStage, bool immediately = false)
	{
		if (gameObject == null || !gameObject.activeInHierarchy)
		{
			return;
		}
		m_curHpStage = hpStage;
		bool flag = m_curHpStage == 2;
		UIUtils.SetActive(monoData.goRedBg, flag);
		if (flag)
		{
			ani_Error.Play();
		}
		Color32 color = hpStage switch
		{
			2 => _hudConfig.Color_Error, 
			1 => _hudConfig.Color_Warn, 
			_ => _hudConfig.Color_Normal, 
		};
		if (immediately)
		{
			ChangeColor(color);
			return;
		}
		if (m_colorTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(m_colorTimerId);
		}
		startColor = monoData.imgHpL.color;
		endColor = color;
		m_colorTimerId = MonoSingleton<TimerManager>.Instance.AddTimer(PlayColorLerp());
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

	private void ChangeColor(Color targetColor)
	{
		monoData.imgLineL.color = targetColor;
		monoData.imgLineR.color = targetColor;
		monoData.imgAdorn01.color = targetColor;
		monoData.imgAdorn02.color = targetColor;
		monoData.txtHp.color = targetColor;
		monoData.txtPercent.color = targetColor;
		monoData.imgHpL.color = targetColor;
		monoData.imgHpR.color = targetColor;
		for (int i = 0; i < m_activeHealthPieceCount; i++)
		{
			m_healthPieceLst.get_Item(i).img.color = targetColor;
		}
	}

	private void OnConnectionSuccess(bool isSuccess)
	{
		if (isSuccess && IsShow)
		{
			RemoveCompListener();
			AddCompListener();
			RefreshUI(EPropertyEnum.None);
		}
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

	private void OnHealEntityList(List<uint> entityList)
	{
		if (!IsShow)
		{
			return;
		}
		if (entityList == null)
		{
			Debug.LogError("[HUD2D] entityList isn ull");
		}
		else if (entityList.Contains(m_cacheEntityId))
		{
			if (m_stopHealAnimTime <= 0f)
			{
				healAni.gameObject.SetActive(value: true);
				healAni.get_Item("Ani_BattlePlayerHudPanelController_Heal").enabled = true;
				healAni.get_Item("Ani_BattlePlayerHudPanelController_Heal").time = 0f;
				healAni.Play("Ani_BattlePlayerHudPanelController_Heal");
			}
			m_stopHealAnimTime = Time.time + OnHealEffectDuration;
		}
	}

	[ContextMenu("OnChangeColor")]
	public void OnChangeColor()
	{
		OnChangeColor(_hpStage, immediately: true);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattlePlayerHudPanelController>();
			armorMask = monoData.transShield.GetComponent<RectMask2D>();
			healthMask = monoData.transHp.GetComponent<RectMask2D>();
			healthShadowMask = monoData.transHpShadow.GetComponent<RectMask2D>();
			if (monoData.transFxLight != null)
			{
				shieldHurtAni = monoData.transArmorLight.GetComponent<Animation>();
				hurtAni = monoData.transFxLight.GetComponent<Animation>();
				ani_Error = monoData.transRedAni.GetComponent<Animation>();
			}
			if (monoData.transHeal != null)
			{
				healAni = monoData.transHeal.GetComponent<Animation>();
			}
		}
		_onConnectionSuccess = OnConnectionSuccess;
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
