using TMPro;
using UnityEngine;

namespace CSnap.Client;

public class MonoSharePanelController : UIMonoBase
{
	public GameObject goBg;

	public GameObject goRoot;

	public UIButton btnClose;

	public GameObject goCaptureArea;

	public GameObject goResultArea;

	public GameObject goScreenShot;

	public Transform UserHeadItemView;

	public TextMeshProUGUI txtPlayerName;

	public UITextMeshPro txtUIDNum;

	public Transform transQRCode;

	public UIButton btnSave;

	public UIButton btnFaceBook;

	public UIButton btnInstagram;

	public UIButton btnLine;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goBg = GetUIObjectByIndex<Transform>(0).gameObject;
		goRoot = GetUIObjectByIndex<Transform>(1).gameObject;
		btnClose = GetUIObjectByIndex<UIButton>(2);
		goCaptureArea = GetUIObjectByIndex<Transform>(3).gameObject;
		goResultArea = GetUIObjectByIndex<Transform>(4).gameObject;
		goScreenShot = GetUIObjectByIndex<Transform>(5).gameObject;
		UserHeadItemView = GetUIObjectByIndex<Transform>(6);
		txtPlayerName = GetUIObjectByIndex<TextMeshProUGUI>(7);
		txtUIDNum = GetUIObjectByIndex<UITextMeshPro>(8);
		transQRCode = GetUIObjectByIndex<Transform>(9);
		btnSave = GetUIObjectByIndex<UIButton>(10);
		btnFaceBook = GetUIObjectByIndex<UIButton>(11);
		btnInstagram = GetUIObjectByIndex<UIButton>(12);
		btnLine = GetUIObjectByIndex<UIButton>(13);
	}
}
