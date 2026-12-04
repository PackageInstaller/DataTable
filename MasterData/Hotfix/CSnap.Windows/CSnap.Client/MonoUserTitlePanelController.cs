using UnityEngine;

namespace CSnap.Client;

public class MonoUserTitlePanelController : UIMonoBase
{
	public UISelectScrollView scrollTitle;

	public Transform transTitleCont;

	public GameObject goComUserTitleItem;

	public Transform transAccountBtnItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		scrollTitle = GetUIObjectByIndex<UISelectScrollView>(0);
		transTitleCont = GetUIObjectByIndex<Transform>(1);
		goComUserTitleItem = GetUIObjectByIndex<Transform>(2).gameObject;
		transAccountBtnItem = GetUIObjectByIndex<Transform>(6);
	}
}
