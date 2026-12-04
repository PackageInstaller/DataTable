using UnityEngine;

namespace CSnap.Client;

public class MonoServerLaunchInviteAchievePanelController : UIMonoBase
{
	public Transform Root;

	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public UIScrollView scrollInviteAchieve;

	public GameObject goNone;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(3);
		scrollInviteAchieve = GetUIObjectByIndex<UIScrollView>(4);
		goNone = GetUIObjectByIndex<Transform>(5).gameObject;
	}
}
