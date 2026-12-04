using CSnap.Core;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class HUDProtectItemView : HUDBaseItemView
{
	[SerializeField]
	public Image image_progress;

	[SerializeField]
	public UITextMeshPro text_progress;

	public override bool IsHudType(EHUDType eType)
	{
		return eType == EHUDType.Protect;
	}

	public override void AddListeners()
	{
		if (OwnerEntity != null)
		{
			PropertyComponent component = OwnerEntity.GetComponent<PropertyComponent>();
			if (component != null)
			{
				component.RegisterOnValueChangeEvent(EPropertyEnum.Armor, OnHealthChange);
				component.RegisterOnValueChangeEvent(EPropertyEnum.MaxArmor, OnHealthChange);
			}
		}
	}

	public override void RemoveListeners()
	{
		if (OwnerEntity != null)
		{
			PropertyComponent component = OwnerEntity.GetComponent<PropertyComponent>();
			if (component != null)
			{
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.Armor, OnHealthChange);
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.MaxArmor, OnHealthChange);
			}
		}
	}

	public override void OnCreate(uint ownerEntityId)
	{
		base.OnCreate(ownerEntityId);
		SetAlpha(1f);
	}

	public override void DoRefresh(float deltaTime)
	{
		OnHealthChange(default);
	}

	private void OnHealthChange(PropertyChangeInfo propertyChangeInfo)
	{
		if (OwnerEntity != null)
		{
			float fillAmount = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.Health) / GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, CacheOwnerEntityId, EPropertyEnum.MaxHealth);
			image_progress.fillAmount = fillAmount;
			text_progress.SetText($"{Mathf.RoundToInt(image_progress.fillAmount * 100f)}%");
		}
	}
}
