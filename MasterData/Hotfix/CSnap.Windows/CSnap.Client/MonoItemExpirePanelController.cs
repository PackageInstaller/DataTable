using UnityEngine;

namespace CSnap.Client;

public class MonoItemExpirePanelController : UIMonoBase
{
	public Transform Root;

	public UIButton btnBg;

	public UITextMeshPro txtTitle;

	public UITextMeshPro txtDesc;

	public UIScrollView scrollItem;

	public UIButton btnConfirm;

	public UITextMeshPro txtEnter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		btnBg = GetUIObjectByIndex<UIButton>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(3);
		scrollItem = GetUIObjectByIndex<UIScrollView>(4);
		btnConfirm = GetUIObjectByIndex<UIButton>(5);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(6);
	}
}
