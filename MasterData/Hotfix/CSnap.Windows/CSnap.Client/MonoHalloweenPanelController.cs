using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoHalloweenPanelController : UIMonoBase
{
	public UIList_New listTaskGroup;

	public GameObject goTask;

	public UIScrollView scrollListCont;

	public GameObject goAllReceiveBtn;

	public UIButton btnAllReceive;

	public UITextMeshPro txtEnter;

	public UITextMeshPro txtTime;

	public UIButton btnHint;

	public UIButton btnGotoShow;

	public Image imgIcon;

	public UITextMeshPro txtName;

	public Image imgQuality;

	public UITextMeshPro txtTitle;

	public UITextMeshPro txtDetail;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listTaskGroup = GetUIObjectByIndex<UIList_New>(0);
		goTask = GetUIObjectByIndex<Transform>(4).gameObject;
		scrollListCont = GetUIObjectByIndex<UIScrollView>(5);
		goAllReceiveBtn = GetUIObjectByIndex<Transform>(6).gameObject;
		btnAllReceive = GetUIObjectByIndex<UIButton>(7);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(8);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(9);
		btnHint = GetUIObjectByIndex<UIButton>(10);
		btnGotoShow = GetUIObjectByIndex<UIButton>(11);
		imgIcon = GetUIObjectByIndex<Image>(12);
		txtName = GetUIObjectByIndex<UITextMeshPro>(13);
		imgQuality = GetUIObjectByIndex<Image>(14);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(15);
		txtDetail = GetUIObjectByIndex<UITextMeshPro>(16);
	}
}
