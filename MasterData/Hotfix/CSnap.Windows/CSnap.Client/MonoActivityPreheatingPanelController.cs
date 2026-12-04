using UnityEngine;

namespace CSnap.Client;

public class MonoActivityPreheatingPanelController : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UITextMeshPro txtTime;

	public UIButton btnHint;

	public UITextMeshPro txtSubtitle;

	public GameObject goEmpty;

	public GameObject goTask;

	public UIScrollView scrollTaskList;

	public GameObject goAllReceiveBtn;

	public UIButton btnAllReceive;

	public UITextMeshPro txtEnter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(1);
		btnHint = GetUIObjectByIndex<UIButton>(2);
		txtSubtitle = GetUIObjectByIndex<UITextMeshPro>(3);
		goEmpty = GetUIObjectByIndex<Transform>(4).gameObject;
		goTask = GetUIObjectByIndex<Transform>(5).gameObject;
		scrollTaskList = GetUIObjectByIndex<UIScrollView>(6);
		goAllReceiveBtn = GetUIObjectByIndex<Transform>(7).gameObject;
		btnAllReceive = GetUIObjectByIndex<UIButton>(8);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(9);
	}
}
