using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCreateRoomPanelController : UIMonoBase
{
	public Transform Root;

	public ComTitleBar ComTitleBar;

	public ScrollRect scrollContent;

	public Transform transContent;

	public TMP_InputField inputRoomName;

	public TextMeshProUGUI txtPlaceholder;

	public Transform transToggleGroup;

	public UIToggleEx toggleShowRoom;

	public UITextMeshPro txtNormal;

	public UITextMeshPro txtOn;

	public UIToggleEx toggleShowRoomOnlyFans;

	public UIToggleEx toggleHideRoom;

	public Transform grpRoomWatch;

	public UIToggleEx toggleWatchEveryone;

	public UIToggleEx toggleWatchOnlyFans;

	public UIToggleEx toggleShowRoomId;

	public UIToggleEx toggleHideRoomId;

	public UIDropDown dropdownMode;

	public UIList_New listMapList;

	public UIButton btnCreate;

	public UITextMeshPro txtEnter;

	public UIButton btnShowgm;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(1);
		scrollContent = GetUIObjectByIndex<ScrollRect>(12);
		transContent = GetUIObjectByIndex<Transform>(13);
		inputRoomName = GetUIObjectByIndex<TMP_InputField>(14);
		txtPlaceholder = GetUIObjectByIndex<TextMeshProUGUI>(15);
		transToggleGroup = GetUIObjectByIndex<Transform>(16);
		toggleShowRoom = GetUIObjectByIndex<UIToggleEx>(17);
		txtNormal = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "#Root/#scroll_Content/viewport/#trans_Content/grp_RoomShow/#trans_ToggleGroup/#toggle_ShowRoom/#Root/group_Normal/#txt_Normal");
		txtOn = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "#Root/#scroll_Content/viewport/#trans_Content/grp_RoomShow/#trans_ToggleGroup/#toggle_ShowRoom/#Root/group_On/#txt_On");
		toggleShowRoomOnlyFans = GetUIObjectByIndex<UIToggleEx>(18);
		toggleHideRoom = GetUIObjectByIndex<UIToggleEx>(19);
		grpRoomWatch = GetUIObjectByIndex<Transform>(20);
		toggleWatchEveryone = GetUIObjectByIndex<UIToggleEx>(21);
		toggleWatchOnlyFans = GetUIObjectByIndex<UIToggleEx>(22);
		toggleShowRoomId = GetUIObjectByIndex<UIToggleEx>(23);
		toggleHideRoomId = GetUIObjectByIndex<UIToggleEx>(24);
		dropdownMode = GetUIObjectByIndex<UIDropDown>(25);
		listMapList = GetUIObjectByIndex<UIList_New>(26);
		btnCreate = GetUIObjectByIndex<UIButton>(38);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(39);
		btnShowgm = GetUIObjectByIndex<UIButton>(40);
	}
}
