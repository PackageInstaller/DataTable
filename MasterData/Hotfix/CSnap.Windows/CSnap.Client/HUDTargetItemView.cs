using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class HUDTargetItemView : HUDBaseItemView
{
	[SerializeField]
	public Image img_target;

	public override bool IsHudType(EHUDType eType)
	{
		return eType == EHUDType.Target;
	}

	public override void OnCreate(uint ownerEntityId)
	{
		base.OnCreate(ownerEntityId);
		SetActive(bValue: false);
	}
}
