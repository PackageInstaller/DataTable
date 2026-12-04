using CSnap.Core;
using CSnap.Math;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public abstract class DerivativeInfoPanelControllerBase<T> : APanelController where T : ModelDerivativeInfoBase
{
	[SerializeField]
	[Header("单元对应血量")]
	private int UnitValue = 150;

	[SerializeField]
	[Header("最小单元数")]
	[Range(1f, 100f)]
	private int MinUnitNum = 4;

	[SerializeField]
	[Header("最大单元数")]
	[Range(1f, 100f)]
	private int MaxUnitNum = 30;

	[SerializeField]
	[Header("生命值单元阴影偏移")]
	private int HealthShadowOffset = 2;

	protected uint cachedFocuseEntityId;

	[SerializeField]
	private float m_curHealth;

	[SerializeField]
	private float m_maxHealth;

	[SerializeField]
	private float m_curArmor;

	[SerializeField]
	private float m_maxArmor;

	protected UICircleBarController sliderShadow;

	protected UICircleBarController sliderHpTrue;

	protected UICircleBarController sliderArmorTrue;

	private T _model;

	private HudState _hudState = HudState.GameResultHideUI | HudState.PlotHideUI;

	private float TotalMax => math.max(1f, m_maxHealth + m_maxArmor);

	protected abstract void SetIcon();

	protected abstract void OnOpenChild();

	protected abstract void OnCloseChild();

	protected override void OnOpen()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			CloseRequest(this);
			return;
		}
		_model = ModelFacade4Battle.GetModel<T>();
		cachedFocuseEntityId = _model.FocusEntityId;
		Entity entity = world.GetEntity(cachedFocuseEntityId);
		if (entity == null)
		{
			CloseRequest(this);
			return;
		}
		if (!PawnUtil.IsAlive(entity))
		{
			CloseRequest(this);
			return;
		}
		OnOpenChild();
		AddCompListener(entity);
		RefreshUI(EPropertyEnum.None);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		RemoveCompListener();
		cachedFocuseEntityId = 0u;
		OnCloseChild();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
	}

	protected override void OnShow()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			CloseRequest(this);
			return;
		}
		Entity entity = world.GetEntity(cachedFocuseEntityId);
		if (entity == null)
		{
			CloseRequest(this);
			return;
		}
		if (!PawnUtil.IsAlive(entity))
		{
			CloseRequest(this);
			return;
		}
		SetIcon();
		AddCompListener(entity);
		RefreshUI(EPropertyEnum.None);
	}

	protected override void OnHide()
	{
		RemoveCompListener();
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

	private void AddCompListener(Entity minionEntity)
	{
		if (minionEntity != null)
		{
			PropertyComponent component = minionEntity.GetComponent<PropertyComponent>();
			component.RegisterOnValueChangeEvent(EPropertyEnum.Health, OnHealChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.MaxHealth, OnMaxHealChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.Armor, OnArmorChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.MaxArmor, OnMaxArmorChange);
		}
	}

	private void RemoveCompListener()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (LevelUtils.ChecKWorldValid(world))
		{
			Entity entity = world.GetEntity(cachedFocuseEntityId);
			if (entity != null)
			{
				PropertyComponent component = entity.GetComponent<PropertyComponent>();
				component?.UnRegisterOnValueChangeEvent(EPropertyEnum.Health, OnHealChange);
				component?.UnRegisterOnValueChangeEvent(EPropertyEnum.MaxHealth, OnMaxHealChange);
				component?.UnRegisterOnValueChangeEvent(EPropertyEnum.Armor, OnArmorChange);
				component?.UnRegisterOnValueChangeEvent(EPropertyEnum.MaxArmor, OnMaxArmorChange);
			}
		}
	}

	private void OnHealChange(PropertyChangeInfo _)
	{
		RefreshUI(EPropertyEnum.Health);
	}

	private void OnMaxHealChange(PropertyChangeInfo _)
	{
		RefreshUI(EPropertyEnum.MaxHealth);
	}

	private void OnArmorChange(PropertyChangeInfo _)
	{
		RefreshUI(EPropertyEnum.Armor);
	}

	private void OnMaxArmorChange(PropertyChangeInfo _)
	{
		RefreshUI(EPropertyEnum.MaxArmor);
	}

	public void RefreshUI(EPropertyEnum type)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			CloseRequest(this);
			return;
		}
		Entity entity = world.GetEntity(cachedFocuseEntityId);
		if (entity == null)
		{
			CloseRequest(this);
			return;
		}
		if (!PawnUtil.IsAlive(entity))
		{
			CloseRequest(this);
			return;
		}
		switch (type)
		{
		case EPropertyEnum.Health:
		{
			float finalPropertyValue10 = GamePlayStaticUtils.GetFinalPropertyValue(world, cachedFocuseEntityId, EPropertyEnum.Health);
			SetHealth(finalPropertyValue10);
			break;
		}
		case EPropertyEnum.MaxHealth:
		{
			float finalPropertyValue8 = GamePlayStaticUtils.GetFinalPropertyValue(world, cachedFocuseEntityId, EPropertyEnum.MaxHealth);
			float finalPropertyValue9 = GamePlayStaticUtils.GetFinalPropertyValue(world, cachedFocuseEntityId, EPropertyEnum.Health);
			InitHealth(finalPropertyValue8);
			SetHealth(finalPropertyValue9);
			break;
		}
		case EPropertyEnum.Armor:
		{
			float finalPropertyValue7 = GamePlayStaticUtils.GetFinalPropertyValue(world, cachedFocuseEntityId, EPropertyEnum.Armor);
			SetArmor(finalPropertyValue7);
			break;
		}
		case EPropertyEnum.MaxArmor:
		{
			float finalPropertyValue5 = GamePlayStaticUtils.GetFinalPropertyValue(world, cachedFocuseEntityId, EPropertyEnum.MaxArmor);
			float finalPropertyValue6 = GamePlayStaticUtils.GetFinalPropertyValue(world, cachedFocuseEntityId, EPropertyEnum.Armor);
			InitArmor(finalPropertyValue5);
			SetArmor(finalPropertyValue6);
			break;
		}
		default:
		{
			float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, cachedFocuseEntityId, EPropertyEnum.MaxHealth);
			float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(world, cachedFocuseEntityId, EPropertyEnum.Health);
			InitHealth(finalPropertyValue);
			SetHealth(finalPropertyValue2, immediately: true);
			float finalPropertyValue3 = GamePlayStaticUtils.GetFinalPropertyValue(world, cachedFocuseEntityId, EPropertyEnum.MaxArmor);
			float finalPropertyValue4 = GamePlayStaticUtils.GetFinalPropertyValue(world, cachedFocuseEntityId, EPropertyEnum.Armor);
			InitArmor(finalPropertyValue3);
			SetArmor(finalPropertyValue4);
			break;
		}
		}
	}

	private void InitHealth(float max)
	{
		m_maxHealth = max;
		int value = Mathf.CeilToInt(TotalMax / (float)UnitValue);
		value = Mathf.Clamp(value, MinUnitNum, MaxUnitNum);
		sliderHpTrue.Density = value;
		sliderArmorTrue.Density = value;
		value += HealthShadowOffset;
		value = Mathf.Clamp(value, MinUnitNum, MaxUnitNum);
		sliderShadow.Density = value;
	}

	private void InitArmor(float max)
	{
		m_maxArmor = max;
		int value = Mathf.CeilToInt(TotalMax / (float)UnitValue);
		value = Mathf.Clamp(value, MinUnitNum, MaxUnitNum);
		sliderHpTrue.Density = value;
		sliderArmorTrue.Density = value;
		value += HealthShadowOffset;
		value = Mathf.Clamp(value, MinUnitNum, MaxUnitNum);
		sliderShadow.Density = value;
	}

	private void SetHealth(float cur, bool immediately = false)
	{
		m_curHealth = cur;
		float value = cur / TotalMax;
		value = Mathf.Clamp(value, 0f, 1f);
		sliderHpTrue.ControlLerp = value;
	}

	private void SetArmor(float cur)
	{
		m_curArmor = cur;
		float value = (m_curArmor + m_curHealth) / TotalMax;
		value = Mathf.Clamp(value, 0f, 1f);
		sliderArmorTrue.ControlLerp = value;
	}

	protected void OnFocusChange()
	{
		cachedFocuseEntityId = _model.FocusEntityId;
		if (cachedFocuseEntityId == 0)
		{
			CloseRequest(this);
			return;
		}
		SetIcon();
		RefreshUI(EPropertyEnum.None);
	}

	[ContextMenu("ForceRefresh")]
	public void ForceRefresh()
	{
		RefreshUI(EPropertyEnum.None);
	}
}
