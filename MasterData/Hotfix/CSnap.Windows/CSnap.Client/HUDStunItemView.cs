using CSnap.Core;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class HUDStunItemView : HUDBaseItemView
{
	[SerializeField]
	public Image img_stunprogressbar;

	public override bool IsHudType(EHUDType eType)
	{
		return eType == EHUDType.Stun;
	}

	public override void DoRefresh(float deltaTime)
	{
		if (!bActive || OwnerEntity == null)
		{
			return;
		}
		base.DoRefresh(deltaTime);
		EnergyProgressComponent component = OwnerEntity.GetComponent<EnergyProgressComponent>();
		if (component != null)
		{
			if (component.EnergyProgressInstanceList.Count > 0)
			{
				EnergyProgressBase energyProgressBase = component.EnergyProgressInstanceList.get_Item(0);
				img_stunprogressbar.fillAmount = energyProgressBase.Percent;
			}
			else
			{
				img_stunprogressbar.fillAmount = 0f;
			}
		}
	}
}
