using TMPro;
using UnityEngine;

namespace CSnap.Client;

public class MonoReportPanelController : UIMonoBase
{
	public Transform Root;

	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public Transform contentLayoutGroup;

	public Transform grpToggle;

	public UIToggleEx toggleUseAPlugIn;

	public UIToggleEx toggleNicknameViolation;

	public UIToggleEx toggleNegativePlay;

	public UIToggleEx toggleChatViolation;

	public UIToggleEx toggleOther;

	public TMP_InputField inputContent;

	public Transform contentLayoutGroupBtn;

	public UIButton btnCancel;

	public UITextMeshPro txtEnter;

	public UIButton btnReport;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(3);
		contentLayoutGroup = GetUIObjectByIndex<Transform>(4);
		grpToggle = GetUIObjectByIndex<Transform>(5);
		toggleUseAPlugIn = GetUIObjectByIndex<UIToggleEx>(6);
		toggleNicknameViolation = GetUIObjectByIndex<UIToggleEx>(7);
		toggleNegativePlay = GetUIObjectByIndex<UIToggleEx>(8);
		toggleChatViolation = GetUIObjectByIndex<UIToggleEx>(9);
		toggleOther = GetUIObjectByIndex<UIToggleEx>(10);
		inputContent = GetUIObjectByIndex<TMP_InputField>(11);
		contentLayoutGroupBtn = GetUIObjectByIndex<Transform>(12);
		btnCancel = GetUIObjectByIndex<UIButton>(13);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(14);
		btnReport = GetUIObjectByIndex<UIButton>(15);
	}
}
