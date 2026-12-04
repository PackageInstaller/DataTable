#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class HUDArmorItemView : HUDBaseItemView
{
	[SerializeField]
	public UIImageSlider slider_armoreffect;

	[SerializeField]
	public UICircleBarController densityController;

	[SerializeField]
	public UIEffectComponent effect;

	[SerializeField]
	public Image img_armorLastHit;

	[SerializeField]
	public Animation anim;

	public string NormalHitAnim;

	public string BrokenHitAnim;

	public override bool IsHudType(EHUDType eType)
	{
		return eType == EHUDType.Armor;
	}

	public override void OnCreate(uint ownerEntityId)
	{
		base.OnCreate(ownerEntityId);
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.Armor);
		float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.MaxArmor);
		float num = (((double)finalPropertyValue2 < 0.001) ? 0f : Mathf.Clamp01(finalPropertyValue / finalPropertyValue2));
		slider_armoreffect.Value = num;
		if ((bool)densityController)
		{
			densityController.ControlLerp = num;
		}
		if (!bInit)
		{
			effect?.Reset();
		}
		SetGrid();
	}

	private void SetGrid()
	{
		if (OwnerEntity == null)
		{
			return;
		}
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.MaxArmor);
		Entity ownerEntity = OwnerEntity;
		if (finalPropertyValue == 0f || !(densityController != null) || !densityController.gameObject.activeSelf)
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
			if (hudCommonConfig != null && hudCommonConfig.ShieldSplitConfig != 0)
			{
				float density = finalPropertyValue / (float)hudCommonConfig.ShieldSplitConfig;
				densityController.Density = density;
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
				component.RegisterOnValueChangeEvent(EPropertyEnum.Armor, OnArmorChange);
				component.RegisterOnValueChangeEvent(EPropertyEnum.MaxArmor, OnMaxArmorChange);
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
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.Armor, OnArmorChange);
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.MaxArmor, OnMaxArmorChange);
			}
		}
	}

	private void OnMaxArmorChange(PropertyChangeInfo propertyChangeInfo)
	{
		SetGrid();
		OnArmorChange(propertyChangeInfo);
	}

	private void OnArmorChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		if (OwnerEntity == null)
		{
			return;
		}
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.Armor);
		float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.MaxArmor);
		float num = (((double)finalPropertyValue2 < 0.001) ? 0f : Mathf.Clamp01(finalPropertyValue / finalPropertyValue2));
		slider_armoreffect.Value = num;
		if ((bool)densityController)
		{
			densityController.ControlLerp = num;
		}
		if (oldValue <= 0f || newValue >= oldValue)
		{
			return;
		}
		if (img_armorLastHit == null)
		{
			Log.Error("[Rick] ===========OnArmorChange===========" + transform.parent.gameObject.name);
		}
		img_armorLastHit.fillAmount = oldValue / finalPropertyValue2;
		slider_armoreffect.Value = num;
		if ((bool)densityController)
		{
			densityController.ControlLerp = num;
		}
		if (!(newValue < oldValue))
		{
			return;
		}
		CombatActor baseCombatActor = OwnerEntity.GetComponent<BaseCombatActorComponent>().BaseCombatActor;
		Entity entity = OwnerWorld.GetEntity(baseCombatActor?.LastAttacker ?? 0);
		if (entity != null && entity.HasTag(1002))
		{
			string animation = NormalHitAnim;
			if (newValue < 1f)
			{
				animation = BrokenHitAnim;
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
		if (OwnerEntity != null)
		{
			float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.Armor);
			float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.MaxArmor);
			float num = (((double)finalPropertyValue2 < 0.001) ? 0f : Mathf.Clamp01(finalPropertyValue / finalPropertyValue2));
			slider_armoreffect.Value = num;
			if ((bool)densityController)
			{
				densityController.ControlLerp = num;
			}
		}
	}
}
