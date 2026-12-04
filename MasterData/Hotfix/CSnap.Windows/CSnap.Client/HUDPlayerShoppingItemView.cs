using CSnap.Core;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class HUDPlayerShoppingItemView : HUDBaseItemView
{
	private uint m_OwnerPlayerEntityId;

	public Image img_Icon;

	public UITextMeshPro txt_State;

	public GameObject go_Fill;

	public Image img_Fill;

	public override void OnCreate(uint ownerEntityId)
	{
		base.OnCreate(ownerEntityId);
		RoleAvatarInfoComponent component = OwnerWorld.GetEntity(ownerEntityId).GetComponent<RoleAvatarInfoComponent>();
		if (component != null)
		{
			m_OwnerPlayerEntityId = component.PlayerEntityId;
		}
		StaticLayoutGroup component2 = gameObject.GetComponent<StaticLayoutGroup>();
		if (component2 != null)
		{
			component2.RefreshLayout();
		}
		Fresh();
	}

	public override bool IsHudType(EHUDType eType)
	{
		return eType == EHUDType.Shopping;
	}

	public void Fresh()
	{
		PlayerStoreComponent component = OwnerWorld.GetEntity(m_OwnerPlayerEntityId).GetComponent<PlayerStoreComponent>();
		if (component != null)
		{
			SetActive(component.isStoreOpen);
		}
	}

	public void RefreshBar()
	{
		StatusEffectHandler.IsInStatusState(OwnerWorld, OwnerEntity.ID, EStatusEffectType.Invincible);
		StatusEffectHandler.IsInStatusState(OwnerWorld, OwnerEntity.ID, EStatusEffectType.Stun);
	}

	public override void SetActive(bool bValue)
	{
		base.SetActive(bValue);
	}
}
