using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLaunchActivityOPWindowController : UIMonoBase
{
	public ComTitleBar ComTitleBar;

	public UITextMeshPro txtTime;

	public GameObject goNormal02;

	public UIButton btnGet02;

	public UITextMeshPro txtEnter;

	public UIButton btnReceive02;

	public Transform PatLiziRootR;

	public UITextMeshPro txtHint02;

	public GameObject goReceive02;

	public Image imgQuality01;

	public Image imgQuality02;

	public UITextMeshPro txtDesc;

	public GameObject goReceive0201;

	public GameObject goReceive0202;

	public GameObject goNormal01;

	public UIButton btnGet01;

	public UIButton btnReceive021;

	public Transform PatLiziRootL;

	public UITextMeshPro txtHint01;

	public GameObject goReceive01;

	public GameObject goReceive0101;

	public UIList_New listTask;

	public override void RegisterUI()
	{
		base.RegisterUI();
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(0);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(11);
		goNormal02 = GetUIObjectByIndex<Transform>(12).gameObject;
		btnGet02 = GetUIObjectByIndex<UIButton>(13);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(14);
		btnReceive02 = GetUIObjectByIndex<UIButton>(15);
		PatLiziRootR = GetUIObjectByIndex<Transform>(16);
		txtHint02 = GetUIObjectByIndex<UITextMeshPro>(17);
		goReceive02 = GetUIObjectByIndex<Transform>(18).gameObject;
		imgQuality01 = GetUIObjectByIndex<Image>(19);
		imgQuality02 = GetUIObjectByIndex<Image>(20);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(21);
		goReceive0201 = GetUIObjectByIndex<Transform>(22).gameObject;
		goReceive0202 = GetUIObjectByIndex<Transform>(23).gameObject;
		goNormal01 = GetUIObjectByIndex<Transform>(24).gameObject;
		btnGet01 = GetUIObjectByIndex<UIButton>(25);
		btnReceive021 = GetUIObjectByIndex<UIButton>(26);
		PatLiziRootL = GetUIObjectByIndex<Transform>(27);
		txtHint01 = GetUIObjectByIndex<UITextMeshPro>(28);
		goReceive01 = GetUIObjectByIndex<Transform>(29).gameObject;
		goReceive0101 = GetUIObjectByIndex<Transform>(30).gameObject;
		listTask = GetUIObjectByIndex<UIList_New>(31);
	}
}
