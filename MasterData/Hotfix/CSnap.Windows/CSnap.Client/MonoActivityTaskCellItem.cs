using UnityEngine;

namespace CSnap.Client;

public class MonoActivityTaskCellItem : UIMonoBase
{
	public GameObject goDoing;

	public GameObject goComplete;

	public GameObject goReceive;

	public UITextMeshPro txtTitle;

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
		scrollItem = GetUIObjectByIndex<UIScrollView>(4);
		goDoingState = GetUIObjectByIndex<Transform>(5).gameObject;
		txtProgress = GetUIObjectByIndex<UITextMeshPro>(6);
		goGoto = GetUIObjectByIndex<Transform>(7).gameObject;
		txtGotoProgress = GetUIObjectByIndex<UITextMeshPro>(8);
		btnGoto = GetUIObjectByIndex<UIButton>(9);
		btnReceive = GetUIObjectByIndex<UIButton>(10);
		goReceived = GetUIObjectByIndex<Transform>(11).gameObject;
	}
}
