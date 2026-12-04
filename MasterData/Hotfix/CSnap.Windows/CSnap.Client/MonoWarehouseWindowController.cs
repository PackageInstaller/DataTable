using UnityEngine;

namespace CSnap.Client;

public class MonoWarehouseWindowController : UIMonoBase
{
	public GameObject goEmpty;

	public UITextMeshPro txtEmpty;

	public UIScrollView scrollDetails;

	public Transform scrollbarBlue;

	public GameObject goBtn;

	public Transform transFilter;

	public Transform transSort;

	public UIToggleEx toggleSort;

	public ComTitleBar ComTitleBar;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goEmpty = GetUIObjectByIndex<Transform>(0).gameObject;
		txtEmpty = GetUIObjectByIndex<UITextMeshPro>(1);
		scrollDetails = GetUIObjectByIndex<UIScrollView>(2);
		scrollbarBlue = GetUIObjectByIndex<Transform>(3);
		goBtn = GetUIObjectByIndex<Transform>(4).gameObject;
		transFilter = GetUIObjectByIndex<Transform>(5);
		transSort = GetUIObjectByIndex<Transform>(11);
		toggleSort = GetUIObjectByIndex<UIToggleEx>(12);
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(13);
	}
}
