using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoUserLoadingBroderPanelController : UIMonoBase
{
	public Transform Root;

	public UISelectScrollView scrollDecoration;

	public RawImage rawimgRoleCard;

	public Transform ComUserLoadingBroderItem;

	public Transform transAccountBtnItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		scrollDecoration = GetUIObjectByIndex<UISelectScrollView>(1);
		rawimgRoleCard = GetUIObjectByIndex<RawImage>(2);
		ComUserLoadingBroderItem = GetUIObjectByIndex<Transform>(3);
		transAccountBtnItem = GetUIObjectByIndex<Transform>(5);
	}
}
