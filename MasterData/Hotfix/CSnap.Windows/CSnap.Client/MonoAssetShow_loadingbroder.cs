using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoAssetShow_loadingbroder : UIMonoBase
{
	public RawImage rawimgRoleCard;

	public Transform ComUserLoadingBroderItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgRoleCard = GetUIObjectByIndex<RawImage>(0);
		ComUserLoadingBroderItem = GetUIObjectByIndex<Transform>(1);
	}
}
