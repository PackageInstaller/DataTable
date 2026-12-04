using UnityEngine;

namespace CSnap.Client;

public class MonoViolationNoticePopPanelController : UIMonoBase
{
	public Transform Root;

	public UIButton btnBg;

	public UITextMeshPro txtTitle;

	public UIScrollView scrollContent;

	public UIButton btnAppeal;

	public UITextMeshPro txtEnter;

	public UIButton btnDetails;

	public UIButton btnKnow;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		btnBg = GetUIObjectByIndex<UIButton>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		scrollContent = GetUIObjectByIndex<UIScrollView>(3);
		btnAppeal = GetUIObjectByIndex<UIButton>(4);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(5);
		btnDetails = GetUIObjectByIndex<UIButton>(6);
		btnKnow = GetUIObjectByIndex<UIButton>(7);
	}
}
