using TMPro;
using UnityEngine;

namespace CSnap.Client;

public class MonoFriendMainWindowController : UIMonoBase
{
	public ComTitleBar ComTitleBar;

	public GameObject goInput;

	public TMP_InputField inputText;

	public UIButton btnDelete;

	public UIButton btnSearch;

	public UIScrollView scrollList;

	public GameObject goEmpty;

	public UITextMeshPro txtEmpty;

	public GameObject goFriendNum;

	public UITextMeshPro txtFriendNum;

	public GameObject goBlacklistInfo;

	public GameObject goApplicationBtnGrp;

	public UIButton btnRefuseAll;

	public UITextMeshPro txtEnter;

	public UIButton btnAgreeAll;

	public GameObject goControlBtn;

	public UIButton btnControlOut;

	public UIButton btnControl;

	public UIButton btnRefresh;

	public UITextMeshPro txtRefresh;

	public override void RegisterUI()
	{
		base.RegisterUI();
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(0);
		goInput = GetUIObjectByIndex<Transform>(11).gameObject;
		inputText = GetUIObjectByIndex<TMP_InputField>(12);
		btnDelete = GetUIObjectByIndex<UIButton>(13);
		btnSearch = GetUIObjectByIndex<UIButton>(14);
		scrollList = GetUIObjectByIndex<UIScrollView>(15);
		goEmpty = GetUIObjectByIndex<Transform>(16).gameObject;
		txtEmpty = GetUIObjectByIndex<UITextMeshPro>(17);
		goFriendNum = GetUIObjectByIndex<Transform>(18).gameObject;
		txtFriendNum = GetUIObjectByIndex<UITextMeshPro>(19);
		goBlacklistInfo = GetUIObjectByIndex<Transform>(20).gameObject;
		goApplicationBtnGrp = GetUIObjectByIndex<Transform>(21).gameObject;
		btnRefuseAll = GetUIObjectByIndex<UIButton>(22);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(23);
		btnAgreeAll = GetUIObjectByIndex<UIButton>(24);
		goControlBtn = GetUIObjectByIndex<Transform>(25).gameObject;
		btnControlOut = GetUIObjectByIndex<UIButton>(26);
		btnControl = GetUIObjectByIndex<UIButton>(27);
		btnRefresh = GetUIObjectByIndex<UIButton>(28);
		txtRefresh = GetUIObjectByIndex<UITextMeshPro>(29);
	}
}
