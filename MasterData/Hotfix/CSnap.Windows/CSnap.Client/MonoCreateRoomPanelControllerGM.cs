using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCreateRoomPanelControllerGM : UIMonoBase
{
	public Transform Root;

	public ComTitleBar ComTitleBar;

	public ScrollRect scrollContent;

	public Transform transContent;

	public TMP_InputField inputRoomName;

	public TextMeshProUGUI txtPlaceholder;

	public Transform transToggleGroup;

	public UIToggleEx toggleShowRoom;

	public UIToggleEx toggleShowRoomOnlyFans;

	public UIToggleEx toggleHideRoom;

	public UIToggleEx toggleWatchEveryone;

	public UIToggleEx toggleWatchOnlyFans;

	public UIDropDown dropdownModeType;

	public UIToggleEx toggleShowRoomId;

	public UIToggleEx toggleHideRoomId;

	public UIDropDown dropdownMode;

	public UIDropDown dropdownStageID;

	public TMP_InputField inputParam;

	public UIList_New listMapList;

	public UIButton btnCreate;

	public UITextMeshPro txtEnter;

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
		toggleShowRoomOnlyFans = GetUIObjectByIndex<UIToggleEx>(18);
		toggleHideRoom = GetUIObjectByIndex<UIToggleEx>(19);
		toggleWatchEveryone = GetUIObjectByIndex<UIToggleEx>(20);
		toggleWatchOnlyFans = GetUIObjectByIndex<UIToggleEx>(21);
		dropdownModeType = GetUIObjectByIndex<UIDropDown>(22);
		toggleShowRoomId = GetUIObjectByIndex<UIToggleEx>(23);
		toggleHideRoomId = GetUIObjectByIndex<UIToggleEx>(24);
		dropdownMode = GetUIObjectByIndex<UIDropDown>(25);
		dropdownStageID = GetUIObjectByIndex<UIDropDown>(26);
		inputParam = GetUIObjectByIndex<TMP_InputField>(27);
		listMapList = GetUIObjectByIndex<UIList_New>(28);
		btnCreate = GetUIObjectByIndex<UIButton>(33);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(34);
	}
}
