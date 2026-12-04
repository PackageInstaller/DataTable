using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoInGameGmPanelController : UIMonoBase
{
	public GameObject goBtnGrp;

	public UIButton btnGm;

	public TextMeshProUGUI txtGm;

	public UIButton btnQuit;

	public GameObject goMask;

	public GameObject goContent;

	public UIButton btnClose;

	public UIDropDown dropdownGm;

	public TMP_InputField inputGm;

	public UIButton btnConfirm;

	public Transform transDesc;

	public TextMeshProUGUI txtGmDesc;

	public ScrollRect scrollView;

	public Transform content;

	public Transform transItem;

	public Transform transPanel;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goBtnGrp = GetUIObjectByIndex<Transform>(0).gameObject;
		btnGm = GetUIObjectByIndex<UIButton>(1);
		txtGm = GetUIObjectByIndex<TextMeshProUGUI>(2);
		btnQuit = GetUIObjectByIndex<UIButton>(3);
		goMask = GetUIObjectByIndex<Transform>(4).gameObject;
		goContent = GetUIObjectByIndex<Transform>(5).gameObject;
		btnClose = GetUIObjectByIndex<UIButton>(6);
		dropdownGm = GetUIObjectByIndex<UIDropDown>(7);
		inputGm = GetUIObjectByIndex<TMP_InputField>(8);
		btnConfirm = GetUIObjectByIndex<UIButton>(9);
		transDesc = GetUIObjectByIndex<Transform>(10);
		txtGmDesc = GetUIObjectByIndex<TextMeshProUGUI>(11);
		scrollView = GetUIObjectByIndex<ScrollRect>(12);
		content = GetUIObjectByIndex<Transform>(13);
		transItem = GetUIObjectByIndex<Transform>(14);
		transPanel = GetUIObjectByIndex<Transform>(15);
	}
}
