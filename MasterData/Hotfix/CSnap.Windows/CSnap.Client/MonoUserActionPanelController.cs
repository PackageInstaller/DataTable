using UnityEngine;

namespace CSnap.Client;

public class MonoUserActionPanelController : UIMonoBase
{
	public Transform Root;

	public UISelectScrollView scrollAction;

	public Transform transAccountBtnItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		scrollAction = GetUIObjectByIndex<UISelectScrollView>(1);
		transAccountBtnItem = GetUIObjectByIndex<Transform>(2);
	}
}
