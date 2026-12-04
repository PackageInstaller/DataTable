using UnityEngine;

namespace CSnap.Client;

public class MonoLimitedBPTaskCellItem : UIMonoBase
{
	public GameObject goNormal;

	public GameObject goReceive;

	public GameObject goMain;

	public UITextMeshPro txtProgress;

	public UIButton btnClaim;

	public UITextMeshPro txtClaim;

	public UIButton btnGo;

	public UITextMeshPro txtGo;

	public UITextMeshPro txtTitle;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goNormal = GetUIObjectByIndex<Transform>(0).gameObject;
		goReceive = GetUIObjectByIndex<Transform>(1).gameObject;
		goMain = GetUIObjectByIndex<Transform>(2).gameObject;
		txtProgress = GetUIObjectByIndex<UITextMeshPro>(3);
		btnClaim = GetUIObjectByIndex<UIButton>(4);
		txtClaim = GetUIObjectByIndex<UITextMeshPro>(5);
		btnGo = GetUIObjectByIndex<UIButton>(6);
		txtGo = GetUIObjectByIndex<UITextMeshPro>(7);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(8);
	}
}
