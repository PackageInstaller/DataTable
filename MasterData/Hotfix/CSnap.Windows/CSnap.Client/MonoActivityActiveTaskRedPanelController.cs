using UnityEngine;

namespace CSnap.Client;

public class MonoActivityActiveTaskRedPanelController : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UIButton btnHint;

	public UITextMeshPro txtTime;

	public UIScrollView scrollList;

	public GameObject goEmpty;

	public UIList_New listTaskGroup;

	public GameObject goTask;

	public UIScrollView scrollTaskList;

	public GameObject goAllReceiveBtn;

	public UIButton btnAllReceive;

	public UITextMeshPro txtEnter;

	public Transform ComResourceGroupItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		btnHint = GetUIObjectByIndex<UIButton>(1);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(2);
		scrollList = GetUIObjectByIndex<UIScrollView>(3);
		goEmpty = GetUIObjectByIndex<Transform>(4).gameObject;
		listTaskGroup = GetUIObjectByIndex<UIList_New>(5);
		goTask = GetUIObjectByIndex<Transform>(9).gameObject;
		scrollTaskList = GetUIObjectByIndex<UIScrollView>(10);
		goAllReceiveBtn = GetUIObjectByIndex<Transform>(11).gameObject;
		btnAllReceive = GetUIObjectByIndex<UIButton>(12);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(13);
		ComResourceGroupItem = GetUIObjectByIndex<Transform>(14);
	}
}
