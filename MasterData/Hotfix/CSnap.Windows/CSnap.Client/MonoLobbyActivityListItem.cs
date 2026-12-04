using UnityEngine;

namespace CSnap.Client;

public class MonoLobbyActivityListItem : UIMonoBase
{
	public UIToggleEx toggleExpand;

	public GameObject goToggleRedDot;

	public UIList_New listActivityItem;

	public UIList_New listEmpty;

	public override void RegisterUI()
	{
		base.RegisterUI();
		toggleExpand = GetUIObjectByIndex<UIToggleEx>(0);
		goToggleRedDot = UIMonoBase.FindUIObjectPath<Transform>(transform, "grp_layout/#toggle_Expand/img_Bg/#go_ToggleRedDot").gameObject;
		listActivityItem = GetUIObjectByIndex<UIList_New>(1);
		listEmpty = GetUIObjectByIndex<UIList_New>(12);
	}
}
