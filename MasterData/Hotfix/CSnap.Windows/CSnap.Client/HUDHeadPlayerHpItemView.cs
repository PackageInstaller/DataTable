using UnityEngine;

namespace CSnap.Client;

public class HUDHeadPlayerHpItemView : HUDHeadHpItemView
{
	[SerializeField]
	public UICircleBarController img_hpFill;

	[SerializeField]
	public SpriteProvider sp_hpFill;

	public override bool IsHudType(EHUDType eType)
	{
		return eType == EHUDType.PlayerHp;
	}

	public void SetIsAlly(bool isAlly)
	{
		img_hpFill.UIGlobalTextture = sp_hpFill.GetSprite((!isAlly) ? 1 : 0);
	}

	protected override void ApplyDamageLightState(bool active)
	{
		if ((bool)trans_fx_light)
		{
			trans_fx_light.alpha = (active ? 1 : 0);
		}
	}
}
