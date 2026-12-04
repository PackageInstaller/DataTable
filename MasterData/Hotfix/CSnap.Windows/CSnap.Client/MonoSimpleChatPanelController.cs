using UnityEngine;

namespace CSnap.Client;

public class MonoSimpleChatPanelController : UIMonoBase
{
	public Transform Root;

	public UIList_New listTips;

	public Transform transPool;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		listTips = GetUIObjectByIndex<UIList_New>(1);
		transPool = GetUIObjectByIndex<Transform>(2);
	}
}
