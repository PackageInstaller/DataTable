using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class HUDHeadHpItemView : HUDHeadHpItemViewBse
{
	[SerializeField]
	public string SimpleAnim;

	[SerializeField]
	public string StrongAnim;

	[SerializeField]
	public UICircleBarController slider_hpBar;

	[SerializeField]
	public UIImageSlider slider_Handle;

	[SerializeField]
	public Image img_hpLastHit;

	[SerializeField]
	public Animation anim;

	[SerializeField]
	public CanvasGroup trans_fx_light;

	[SerializeField]
	public Image fillImage;

	[SerializeField]
	public bool SplitEffect = true;

	public override bool IsHudType(EHUDType eType)
	{
		return eType == EHUDType.Hp;
	}

	public override void OnCreate(uint ownerEntityId)
	{
		base.OnCreate(ownerEntityId);
		RefreshUI();
		OwnerWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.Health);
		float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.MaxHealth);
		float num = (((double)finalPropertyValue2 < 0.001) ? 0f : Mathf.Clamp01(finalPropertyValue / finalPropertyValue2));
		slider_hpBar.ControlLerp = num;
		slider_Handle.Value = num;
		if (img_hpLastHit != null)
		{
			img_hpLastHit.fillAmount = 0f;
		}
		SetGrid();
	}

	private void SetGrid()
	{
		if (!SplitEffect || OwnerEntity == null)
		{
			return;
		}
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.MaxHealth);
		Entity ownerEntity = OwnerEntity;
		if (finalPropertyValue == 0f || !(slider_hpBar != null) || !slider_hpBar.gameObject.activeSelf)
		{
			return;
		}
		int num = 0;
		if (ownerEntity.HasTag(1003))
		{
			MonsterInfoComponent component = ownerEntity.GetComponent<MonsterInfoComponent>();
			if (component != null)
			{
				num = component.TypeInfo.HudDisplay;
			}
		}
		else if (ownerEntity.HasTag(1009))
		{
			InteractNetDataComponent component2 = ownerEntity.GetComponent<InteractNetDataComponent>();
			if (component2 != null)
			{
				num = (PbConfigManager.GetTables().TbInteractInstance.Get(component2.InstanceId)?.HudDisplay).Value;
			}
		}
		else if (ownerEntity.HasTag(1001))
		{
			num = 1400;
		}
		if (num != 0)
		{
			HudCommonConfig hudCommonConfig = MonoSingleton<UIViewManager>.Instance.GetPbConfigService().GetTables().TbHudCommonConfig.Get(num);
			if (hudCommonConfig != null && hudCommonConfig.SplitConfig != 0)
			{
				float density = finalPropertyValue / (float)hudCommonConfig.SplitConfig;
				slider_hpBar.Density = density;
			}
		}
	}

	public override void AddListeners()
	{
		base.AddListeners();
		if (OwnerEntity != null)
		{
			PropertyComponent component = OwnerEntity.GetComponent<PropertyComponent>();
			if (component != null)
			{
				component.RegisterOnValueChangeEvent(EPropertyEnum.Health, OnHealthChange);
				component.RegisterOnValueChangeEvent(EPropertyEnum.MaxHealth, OnMaxHealthChange);
			}
		}
	}

	public override void RemoveListeners()
	{
		base.RemoveListeners();
		if (OwnerEntity != null)
		{
			PropertyComponent component = OwnerEntity.GetComponent<PropertyComponent>();
			if (component != null)
			{
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.Health, OnHealthChange);
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.MaxHealth, OnMaxHealthChange);
			}
		}
	}

	public override void DoRefresh(float deltaTime)
	{
		if (bActive)
		{
			base.DoRefresh(deltaTime);
			TickDamageLight(deltaTime);
		}
	}

	public void SetHpColor(string color, float a = 1f)
	{
		if (fillImage != null)
		{
			UIUtils.SetImageColor(fillImage, color, a);
		}
	}

	public void SetHpColor(Color color)
	{
		if (fillImage != null)
		{
			fillImage.color = color;
		}
	}

	private void OnMaxHealthChange(PropertyChangeInfo propertyChangeInfo)
	{
		SetGrid();
		OnHealthChange(propertyChangeInfo);
	}

	private void OnHealthChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		if (oldValue == newValue || OwnerEntity == null || this == null)
		{
			return;
		}
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.Health);
		float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.MaxHealth);
		float num = (((double)finalPropertyValue2 < 0.001) ? 0f : Mathf.Clamp01(finalPropertyValue / finalPropertyValue2));
		slider_hpBar.ControlLerp = num;
		slider_Handle.Value = num;
		if (oldValue <= 0f || newValue >= oldValue || !bActive)
		{
			return;
		}
		if (img_hpLastHit != null)
		{
			img_hpLastHit.fillAmount = (ParentActive ? (oldValue / finalPropertyValue2) : 0f);
		}
		if (ParentActive)
		{
			string animation = SimpleAnim;
			CombatActor baseCombatActor = OwnerEntity.GetComponent<BaseCombatActorComponent>().BaseCombatActor;
			Entity entity = OwnerWorld.GetEntity(baseCombatActor?.LastAttacker ?? 0);
			if (entity != null && entity.HasTag(1002))
			{
				SetDamageLightState(isActive: true);
				animation = StrongAnim;
			}
			if (anim != null && anim.get_Item(animation) != null)
			{
				anim.get_Item(animation).time = 0f;
				anim.Play(animation);
			}
		}
	}

	private void RefreshUI()
	{
		if (OwnerEntity != null && !(this == null))
		{
			float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.Health);
			float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.MaxHealth);
			float num = (((double)finalPropertyValue2 < 0.001) ? 0f : Mathf.Clamp01(finalPropertyValue / finalPropertyValue2));
			slider_hpBar.ControlLerp = num;
			slider_Handle.Value = num;
		}
	}

	protected override void ApplyDamageLightState(bool active)
	{
		if ((bool)trans_fx_light)
		{
			trans_fx_light.alpha = (active ? 1 : 0);
		}
	}
}
