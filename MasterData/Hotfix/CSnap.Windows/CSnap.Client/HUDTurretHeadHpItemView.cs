using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class HUDTurretHeadHpItemView : HUDHeadHpItemViewBse
{
	[SerializeField]
	public CanvasGroup m_InvincibleGroup;

	[SerializeField]
	public string m_PowerHitAniName;

	[SerializeField]
	public string m_NormalHitAniName;

	[SerializeField]
	public string m_StrongHitAniName;

	[SerializeField]
	public Color m_AllyRingColor;

	[SerializeField]
	public Color m_EnemyRingColor;

	[SerializeField]
	public Image img_ring;

	[SerializeField]
	public Image img_hpLastHit;

	[SerializeField]
	public UICircleBarController controller_hpBar;

	[SerializeField]
	public SpriteProvider sp_hpBar;

	[SerializeField]
	public UIImageSlider slider_hpBar;

	[SerializeField]
	public Animation anim;

	[SerializeField]
	public CanvasGroup trans_fx_light;

	[SerializeField]
	[Header("生命值单元对应血量")]
	private float HealthUnitValue = 150f;

	private float m_PowerAnimTime;

	private float m_LastPlayPowerAnimTime;

	private int m_NextWarningUnit;

	public override bool IsHudType(EHUDType eType)
	{
		return eType == EHUDType.TurretHp;
	}

	public override void OnCreate(uint ownerEntityId)
	{
		base.OnCreate(ownerEntityId);
		RefreshUI();
		OwnerWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.MaxHealth);
		if (finalPropertyValue != 0f)
		{
			int num = 0;
			if (OwnerEntity.GetComponent<TurretAvatarInfoComponent, Game>() != null)
			{
				HealthUnitValue = 4000f;
				int uniqueID = OwnerEntity.GetComponent<TurretAvatarInfoComponent, Game>().UniqueID;
				Turret turretConfig = GameConfigManager.GetIConfigData<TurretTableInterface>(OwnerWorld).GetTurretConfig(uniqueID);
				if (turretConfig != null)
				{
					HealthUnitValue = finalPropertyValue - (float)turretConfig.HealthThreshold.get_Item(0);
				}
			}
			else
			{
				HealthUnitValue = 1000f;
			}
			num = Mathf.FloorToInt(finalPropertyValue / HealthUnitValue);
			controller_hpBar.Density = num;
			m_NextWarningUnit = num - 1;
		}
		if ((bool)anim.get_Item(m_PowerHitAniName))
		{
			m_PowerAnimTime = anim.get_Item(m_PowerHitAniName).length;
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
				component.RegisterOnValueChangeEvent(EPropertyEnum.MaxHealth, OnHealthChange);
			}
			World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			StatusEffectComponent component2 = OwnerEntity.GetComponent<StatusEffectComponent, Game>();
			if (component2 != null)
			{
				component2.RegisterOnStatusChangeEvent(world, EStatusEffectType.TurretInvincible, OnTurretInvincibleChange);
				SetTurretInvincible(isInvincible: true);
			}
		}
	}

	private void SetTurretInvincible(bool isInvincible)
	{
		m_InvincibleGroup.alpha = (isInvincible ? 1 : 0);
	}

	private void OnTurretInvincibleChange(StatusEffectChangeInfo info)
	{
		if (info.ChangeType == EStatusEffectChangeType.Add)
		{
			SetTurretInvincible(isInvincible: true);
		}
		else if (info.ChangeType != EStatusEffectChangeType.Refresh && info.ChangeType == EStatusEffectChangeType.Remove)
		{
			SetTurretInvincible(isInvincible: false);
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
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.MaxHealth, OnHealthChange);
			}
			World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			OwnerEntity.GetComponent<StatusEffectComponent, Game>()?.UnRegisterOnStatusChangeEvent(world, EStatusEffectType.TurretInvincible, OnTurretInvincibleChange);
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

	public void SetIsAlly(bool isAlly)
	{
		controller_hpBar.UIGlobalTextture = sp_hpBar.GetSprite((!isAlly) ? 1 : 0);
		img_ring.color = (isAlly ? m_AllyRingColor : m_EnemyRingColor);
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
		float num = ((finalPropertyValue2 == 0f) ? 1f : Mathf.Clamp01(finalPropertyValue / finalPropertyValue2));
		controller_hpBar.ControlLerp = num;
		slider_hpBar.Value = num;
		if (oldValue <= 0f || newValue >= oldValue || !bActive)
		{
			return;
		}
		if (img_hpLastHit != null)
		{
			img_hpLastHit.fillAmount = oldValue / finalPropertyValue2;
		}
		if (!ParentActive || !anim)
		{
			return;
		}
		SetDamageLightState(isActive: true);
		int num2 = Mathf.FloorToInt(newValue / HealthUnitValue);
		if (num2 < m_NextWarningUnit)
		{
			m_LastPlayPowerAnimTime = Time.time;
			if ((bool)anim.get_Item(m_PowerHitAniName))
			{
				anim.get_Item(m_PowerHitAniName).time = 0f;
				anim.Play(m_PowerHitAniName);
			}
			m_NextWarningUnit = num2;
		}
		else if (!(Time.time - m_LastPlayPowerAnimTime < m_PowerAnimTime))
		{
			string animation = m_NormalHitAniName;
			CombatActor baseCombatActor = OwnerEntity.GetComponent<BaseCombatActorComponent>().BaseCombatActor;
			Entity entity = OwnerWorld.GetEntity(baseCombatActor?.LastAttacker ?? 0);
			if (entity != null && entity.HasTag(1002))
			{
				SetDamageLightState(isActive: true);
				animation = m_StrongHitAniName;
			}
			if ((bool)anim.get_Item(animation))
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
			float num = ((finalPropertyValue2 == 0f) ? 1f : Mathf.Clamp01(finalPropertyValue / finalPropertyValue2));
			controller_hpBar.ControlLerp = num;
			slider_hpBar.Value = num;
		}
	}

	protected override void ApplyDamageLightState(bool active)
	{
		if ((bool)trans_fx_light)
		{
			trans_fx_light.gameObject.SetActive(active);
		}
	}
}
