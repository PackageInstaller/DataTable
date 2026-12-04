using UnityEngine;

namespace CSnap.Client;

public class MonoActivityBattleTaskPanelController : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UITextMeshPro txtDesc;

	public UIButton btnHint;

	public GameObject goTask;

	public UIScrollView scrollTaskList;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(1);
		btnHint = GetUIObjectByIndex<UIButton>(2);
		goTask = GetUIObjectByIndex<Transform>(3).gameObject;
		scrollTaskList = GetUIObjectByIndex<UIScrollView>(4);
	}
}
