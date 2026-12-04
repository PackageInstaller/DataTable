using UnityEngine;

namespace CSnap.Client;

public class MonoUserHeadFramePanelController : UIMonoBase
{
	public Transform Root;

	public UISelectScrollView scrollViewHead;

	public Transform UserHeadItemView;

	public Transform transAccountBtnItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		scrollViewHead = GetUIObjectByIndex<UISelectScrollView>(1);
		UserHeadItemView = GetUIObjectByIndex<Transform>(2);
		transAccountBtnItem = GetUIObjectByIndex<Transform>(3);
	}
}
