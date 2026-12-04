using UnityEngine;

namespace CSnap.Client;

public class MonoActivityMouldTaskCellItem : UIMonoBase
{
	public GameObject goDoing;

	public GameObject goComplete;

	public GameObject goReceive;

	public UITextMeshPro txtTitle;

	public UITextMeshPro txtReceiveTitle;

	public UIScrollView scrollItem;

	public GameObject goDoingState;

	public UITextMeshPro txtProgress;

	public GameObject goGoto;

	public UITextMeshPro txtGotoProgress;

	public UIButton btnGoto;

	public UIButton btnReceive;

	public GameObject goReceived;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goDoing = GetUIObjectByIndex<Transform>(0).gameObject;
		goComplete = GetUIObjectByIndex<Transform>(1).gameObject;
		goReceive = GetUIObjectByIndex<Transform>(2).gameObject;
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(3);
		txtReceiveTitle = GetUIObjectByIndex<UITextMeshPro>(4);
		scrollItem = GetUIObjectByIndex<UIScrollView>(5);
		goDoingState = GetUIObjectByIndex<Transform>(6).gameObject;
		txtProgress = GetUIObjectByIndex<UITextMeshPro>(7);
		goGoto = GetUIObjectByIndex<Transform>(8).gameObject;
		txtGotoProgress = GetUIObjectByIndex<UITextMeshPro>(9);
		btnGoto = GetUIObjectByIndex<UIButton>(10);
		btnReceive = GetUIObjectByIndex<UIButton>(11);
		goReceived = GetUIObjectByIndex<Transform>(12).gameObject;
	}
}
