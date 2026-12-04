using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoMiniMapShowPanelController : UIMonoBase
{
	public UITextMeshPro txtMapname;

	public Button btnClose;

	public Transform transView;

	public Transform transMask;

	public Transform transBg;

	public Transform transContent;

	public Transform transMap;

	public UITextMeshPro txtBoxNum;

	public UIButton btnZoomIn;

	public Image imgIcon;

	public UIButton btnZoomOut;

	public Slider sliderZoom;

	public UITextMeshPro txtEnter;

	public ScrollRect scrollTask;

	public UIList listTask;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtMapname = GetUIObjectByIndex<UITextMeshPro>(0);
		btnClose = GetUIObjectByIndex<Button>(1);
		transView = GetUIObjectByIndex<Transform>(2);
		transMask = GetUIObjectByIndex<Transform>(3);
		transBg = GetUIObjectByIndex<Transform>(4);
		transContent = GetUIObjectByIndex<Transform>(5);
		transMap = GetUIObjectByIndex<Transform>(6);
		txtBoxNum = GetUIObjectByIndex<UITextMeshPro>(7);
		btnZoomIn = GetUIObjectByIndex<UIButton>(8);
		imgIcon = GetUIObjectByIndex<Image>(9);
		btnZoomOut = GetUIObjectByIndex<UIButton>(10);
		sliderZoom = GetUIObjectByIndex<Slider>(11);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(12);
		scrollTask = GetUIObjectByIndex<ScrollRect>(13);
		listTask = GetUIObjectByIndex<UIList>(14);
	}
}
