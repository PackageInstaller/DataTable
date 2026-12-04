using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoShowSafeAreaPanelController : UIMonoBase
{
	public UITextMeshPro txtScreenWidth;

	public UITextMeshPro txtScreenHeight;

	public Transform lineDisX1;

	public UITextMeshPro txtDisX1;

	public Transform lineDisY1;

	public UITextMeshPro txtDisY1;

	public Transform SafeAreaAdjuster;

	public UITextMeshPro txtAdjusterWidth;

	public UITextMeshPro txtAdjusterHeight;

	public Transform lineDisX2;

	public UITextMeshPro txtDisX2;

	public Transform lineDisY2;

	public UITextMeshPro txtDisY2;

	public Image imgSafeArea;

	public UITextMeshPro txtScreen;

	public UIButton btnClose;

	public UITextMeshPro txtSafeAreaWidth;

	public UITextMeshPro txtSafeAreaHeight;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtScreenWidth = GetUIObjectByIndex<UITextMeshPro>(0);
		txtScreenHeight = GetUIObjectByIndex<UITextMeshPro>(1);
		lineDisX1 = GetUIObjectByIndex<Transform>(2);
		txtDisX1 = GetUIObjectByIndex<UITextMeshPro>(3);
		lineDisY1 = GetUIObjectByIndex<Transform>(4);
		txtDisY1 = GetUIObjectByIndex<UITextMeshPro>(5);
		SafeAreaAdjuster = GetUIObjectByIndex<Transform>(6);
		txtAdjusterWidth = GetUIObjectByIndex<UITextMeshPro>(7);
		txtAdjusterHeight = GetUIObjectByIndex<UITextMeshPro>(8);
		lineDisX2 = GetUIObjectByIndex<Transform>(9);
		txtDisX2 = GetUIObjectByIndex<UITextMeshPro>(10);
		lineDisY2 = GetUIObjectByIndex<Transform>(11);
		txtDisY2 = GetUIObjectByIndex<UITextMeshPro>(12);
		imgSafeArea = GetUIObjectByIndex<Image>(13);
		txtScreen = GetUIObjectByIndex<UITextMeshPro>(14);
		btnClose = GetUIObjectByIndex<UIButton>(15);
		txtSafeAreaWidth = GetUIObjectByIndex<UITextMeshPro>(16);
		txtSafeAreaHeight = GetUIObjectByIndex<UITextMeshPro>(17);
	}
}
