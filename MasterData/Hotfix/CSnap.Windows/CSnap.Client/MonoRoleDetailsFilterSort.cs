using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleDetailsFilterSort : UIMonoBase
{
	public UIButton btnExpand;

	public UITextMeshPro txtEnter;

	public Transform transFilter;

	public UITextMeshPro txtFilterName;

	public ScrollRect scrollFilterInfo;

	public UIToggleEx toggleFoldList;

	public UIToggleEx toggleExpandList;

	public UIList_New listGunType;

	public UIToggleEx toggleLockAll;

	public UIToggleEx toggleUnlock;

	public UIToggleEx toggleLock;

	public UIList_New listSortType;

	public UIToggleEx toggleDescending;

	public UIToggleEx toggleAscending;

	public UIButton btnFilterClear;

	public UIButton btnFilterConfirm;

	public UIButton btnClose;

	public Transform Root;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnExpand = GetUIObjectByIndex<UIButton>(0);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(1);
		transFilter = GetUIObjectByIndex<Transform>(2);
		txtFilterName = GetUIObjectByIndex<UITextMeshPro>(3);
		scrollFilterInfo = GetUIObjectByIndex<ScrollRect>(4);
		toggleFoldList = GetUIObjectByIndex<UIToggleEx>(5);
		toggleExpandList = GetUIObjectByIndex<UIToggleEx>(6);
		listGunType = GetUIObjectByIndex<UIList_New>(7);
		toggleLockAll = GetUIObjectByIndex<UIToggleEx>(8);
		toggleUnlock = GetUIObjectByIndex<UIToggleEx>(9);
		toggleLock = GetUIObjectByIndex<UIToggleEx>(10);
		listSortType = GetUIObjectByIndex<UIList_New>(11);
		toggleDescending = GetUIObjectByIndex<UIToggleEx>(13);
		toggleAscending = GetUIObjectByIndex<UIToggleEx>(14);
		btnFilterClear = GetUIObjectByIndex<UIButton>(15);
		btnFilterConfirm = GetUIObjectByIndex<UIButton>(16);
		btnClose = GetUIObjectByIndex<UIButton>(17);
		Root = GetUIObjectByIndex<Transform>(18);
	}
}
