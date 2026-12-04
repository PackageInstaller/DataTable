using TMPro;
using UnityEngine;

namespace CSnap.Client;

public class MonoRoomListWindowController : UIMonoBase
{
	public Transform transRoomList;

	public UISelectScrollView scrollRoomlist;

	public Transform transScrollMask;

	public GameObject goEmpty;

	public UITextMeshPro txtEmpty;

	public UIButton btnRefresh;

	public Transform Root;

	public UIToggle toggleOnlyWaiting;

	public UITextMeshPro txtOnlyWaiting;

	public UIButton btnCreate;

	public UITextMeshPro txtEnter;

	public UIButton btnEnter;

	public UIButton btnDisabled;

	public UIDropDown dropdownMode;

	public UIDropDown dropdownMap;

	public TMP_InputField inputText;

	public UIButton btnDelete;

	public UIButton btnSearch;

	public ComTitleBar ComTitleBar;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transRoomList = GetUIObjectByIndex<Transform>(0);
		scrollRoomlist = GetUIObjectByIndex<UISelectScrollView>(1);
		transScrollMask = GetUIObjectByIndex<Transform>(2);
		goEmpty = GetUIObjectByIndex<Transform>(3).gameObject;
		txtEmpty = GetUIObjectByIndex<UITextMeshPro>(4);
		btnRefresh = GetUIObjectByIndex<UIButton>(5);
		Root = GetUIObjectByIndex<Transform>(6);
		toggleOnlyWaiting = GetUIObjectByIndex<UIToggle>(7);
		txtOnlyWaiting = GetUIObjectByIndex<UITextMeshPro>(8);
		btnCreate = GetUIObjectByIndex<UIButton>(9);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(10);
		btnEnter = GetUIObjectByIndex<UIButton>(11);
		btnDisabled = GetUIObjectByIndex<UIButton>(12);
		dropdownMode = GetUIObjectByIndex<UIDropDown>(13);
		dropdownMap = GetUIObjectByIndex<UIDropDown>(14);
		inputText = GetUIObjectByIndex<TMP_InputField>(15);
		btnDelete = GetUIObjectByIndex<UIButton>(16);
		btnSearch = GetUIObjectByIndex<UIButton>(17);
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(18);
	}
}
