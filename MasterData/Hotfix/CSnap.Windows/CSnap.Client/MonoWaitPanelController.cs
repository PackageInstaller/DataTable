using UnityEngine;

namespace CSnap.Client;

public class MonoWaitPanelController : UIMonoBase
{
	public Transform content;

	public Transform groupGmServermsg;

	public UITextMeshPro txtServerkey;

	public UITextMeshPro txtServervalue;

	public UIButton btnServermsg;

	public override void RegisterUI()
	{
		base.RegisterUI();
		content = GetUIObjectByIndex<Transform>(0);
		groupGmServermsg = GetUIObjectByIndex<Transform>(1);
		txtServerkey = GetUIObjectByIndex<UITextMeshPro>(2);
		txtServervalue = GetUIObjectByIndex<UITextMeshPro>(3);
		btnServermsg = GetUIObjectByIndex<UIButton>(4);
	}
}
