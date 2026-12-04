using UnityEngine;

namespace CSnap.Client;

public class MonoLaunchActivityTaskItem : UIMonoBase
{
	public GameObject goGo;

	public UITextMeshPro txtProgressGo;

	public UIButton btnGoto;

	public UITextMeshPro txtEnter;

	public GameObject goClaim;

	public UITextMeshPro txtProgressClaim;

	public UIButton btnClaim;

	public GameObject goReceived;

	public UITextMeshPro txtProgressReceived;

	public UITextMeshPro txtDesc;

	public Transform uiListItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goGo = GetUIObjectByIndex<Transform>(0).gameObject;
		txtProgressGo = GetUIObjectByIndex<UITextMeshPro>(1);
		btnGoto = GetUIObjectByIndex<UIButton>(2);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(3);
		goClaim = GetUIObjectByIndex<Transform>(4).gameObject;
		txtProgressClaim = GetUIObjectByIndex<UITextMeshPro>(5);
		btnClaim = GetUIObjectByIndex<UIButton>(6);
		goReceived = GetUIObjectByIndex<Transform>(7).gameObject;
		txtProgressReceived = GetUIObjectByIndex<UITextMeshPro>(8);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(9);
		uiListItem = GetUIObjectByIndex<Transform>(10);
	}
}
