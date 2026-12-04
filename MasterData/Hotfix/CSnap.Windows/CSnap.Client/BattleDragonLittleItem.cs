using System;
using System.Collections;
using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class BattleDragonLittleItem : HUDHeadHpItemViewBse
{
	[SerializeField]
	private Animation attackAnimation;

	[SerializeField]
	private string allyAttackAnim = "Ani_BattleDragonLittleItem_Attack_G";

	[SerializeField]
	private string enemyAttackAnim = "Ani_BattleDragonLittleItem_Attack_R";

	[SerializeField]
	private float damageAnimDuration = 3f;

	private Coroutine damageAnimCoroutine;

	private bool isEnemyAnimPlaying;

	[SerializeField]
	public Image imgSlider;

	public event Action OnDamage;

	public override void OnCreate(uint ownerEntityId)
	{
		base.OnCreate(ownerEntityId);
		RefreshUI();
		OwnerWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.Health);
		float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.MaxHealth);
		float fillAmount = ((finalPropertyValue2 == 0f) ? 1f : Mathf.Clamp01(finalPropertyValue / finalPropertyValue2));
		imgSlider.fillAmount = fillAmount;
		if (attackAnimation == null)
		{
			attackAnimation = GetComponent<Animation>();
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
			(OwnerWorld?.GetService<IMessageSystem>("MessageService"))?.AddListenerCB<uint>(7913u, OnSmallDragonTakeDamage);
		}
	}

	private void OnSmallDragonTakeDamage(uint casterEntityId)
	{
		OnDamage?.Invoke();
		bool isAlly = TeamUtils.IsLocalTeamMate(OwnerWorld, OwnerWorld.GetEntity(casterEntityId));
		PlayDamageAnim(isAlly);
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
		(OwnerWorld?.GetService<IMessageSystem>("MessageService"))?.RemoveListenerCB<uint>(7913u, OnSmallDragonTakeDamage);
	}

	protected override void ApplyDamageLightState(bool active)
	{
	}

	public override void Recycle()
	{
		base.Recycle();
		OnDamage = null;
		StopDamageAnim();
	}

	private void OnHealthChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		if (oldValue != newValue && OwnerEntity != null && !(this == null))
		{
			float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.Health);
			float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.MaxHealth);
			float fillAmount = ((finalPropertyValue2 == 0f) ? 1f : Mathf.Clamp01(finalPropertyValue / finalPropertyValue2));
			imgSlider.fillAmount = fillAmount;
			if (!(oldValue <= 0f) && !(newValue >= oldValue))
			{
				_ = bActive;
			}
		}
	}

	private void OnMaxHealthChange(PropertyChangeInfo propertyChangeInfo)
	{
		OnHealthChange(propertyChangeInfo);
	}

	private void RefreshUI()
	{
		if (OwnerEntity != null && !(this == null))
		{
			float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.Health);
			float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.MaxHealth);
			float fillAmount = ((finalPropertyValue2 == 0f) ? 1f : Mathf.Clamp01(finalPropertyValue / finalPropertyValue2));
			imgSlider.fillAmount = fillAmount;
		}
	}

	private void PlayDamageAnim(bool isAlly)
	{
		if (attackAnimation == null)
		{
			return;
		}
		string text = (isAlly ? allyAttackAnim : enemyAttackAnim);
		if (!string.IsNullOrEmpty(text))
		{
			if (!isAlly)
			{
				attackAnimation.Play(text);
				isEnemyAnimPlaying = true;
			}
			else if (!isEnemyAnimPlaying)
			{
				attackAnimation.Play(text);
			}
			RestartDamageAnimTimer(isAlly);
		}
	}

	private void RestartDamageAnimTimer(bool isAlly)
	{
		if (damageAnimCoroutine != null)
		{
			StopCoroutine(damageAnimCoroutine);
		}
		damageAnimCoroutine = StartCoroutine(DamageAnimTimer());
	}

	private IEnumerator DamageAnimTimer()
	{
		yield return new WaitForSeconds(damageAnimDuration);
		StopDamageAnim();
	}

	private void StopDamageAnim()
	{
		if (damageAnimCoroutine != null)
		{
			StopCoroutine(damageAnimCoroutine);
			damageAnimCoroutine = null;
		}
		if (attackAnimation != null)
		{
			attackAnimation.Play("Ani_BattleDragonLittleItem_Normal");
		}
		isEnemyAnimPlaying = false;
	}

	public void ResetDamageEffect()
	{
		StopDamageAnim();
	}
}
