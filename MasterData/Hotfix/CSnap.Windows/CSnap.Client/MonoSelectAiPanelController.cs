using UnityEngine;

namespace CSnap.Client;

public class MonoSelectAiPanelController : UIMonoBase
{
	public Transform Root;

	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public UIScrollView scrollAi;

	public Transform contentSlidingArea1;

	public Transform grpInfo;

	public Transform ComHeroHeadFrameItem;

	public UITextMeshPro txtExplian;

	public UIButton btnConfirm;

	public UITextMeshPro txtEnter;

	public Transform grpGray;

	public UITextMeshPro txtGray;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(3);
		scrollAi = GetUIObjectByIndex<UIScrollView>(4);
		contentSlidingArea1 = GetUIObjectByIndex<Transform>(5);
		grpInfo = GetUIObjectByIndex<Transform>(6);
		ComHeroHeadFrameItem = GetUIObjectByIndex<Transform>(7);
		txtExplian = GetUIObjectByIndex<UITextMeshPro>(15);
		btnConfirm = GetUIObjectByIndex<UIButton>(16);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(17);
		grpGray = GetUIObjectByIndex<Transform>(18);
		txtGray = GetUIObjectByIndex<UITextMeshPro>(19);
	}
}
