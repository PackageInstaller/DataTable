using CSnap.Core;
using CustomGamePlay;

namespace CSnap.Client;

public class HUDNameTurretItemView : HUDNameItemView
{
	public override bool IsHudType(EHUDType eType)
	{
		return eType == EHUDType.Name;
	}

	public override void AddListeners()
	{
		base.AddListeners();
		if (OwnerEntity != null)
		{
			World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			StatusEffectComponent component = OwnerEntity.GetComponent<StatusEffectComponent, Game>();
			if (component != null)
			{
				component.RegisterOnStatusChangeEvent(world, EStatusEffectType.TurretInvincible, OnTurretInvincibleChange);
				SetTurretInvincible(isInvincible: true);
			}
		}
	}

	private void SetTurretInvincible(bool isInvincible)
	{
		txt_Name.gameObject.SetActive(!isInvincible);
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
			World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			OwnerEntity.GetComponent<StatusEffectComponent, Game>()?.UnRegisterOnStatusChangeEvent(world, EStatusEffectType.TurretInvincible, OnTurretInvincibleChange);
		}
	}
}
