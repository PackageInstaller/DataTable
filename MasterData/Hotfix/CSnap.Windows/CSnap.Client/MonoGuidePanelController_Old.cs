using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoGuidePanelController_Old : UIMonoBase
{
	public UIButton btnBgLeft;

	public UIButton btnBgRight;

	public Transform transLobbyBg;

	public Image imgLobbyGaussianBlur;

	public Transform transBattleBg;

	public Image imgBattleGaussianBlur;

	public RawImage rawimgIcon;

	public UITextMeshPro txtTitle;

	public UITextMeshPro txtDes;

	public UIButton btnClose;

	public UIButton btnRight;

	public UIButton btnLeft;

	public Image imgLineLeft;

	public UIList_New listDot;

	public Image imgLineRight;

	public Image imgBg2;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnBgLeft = GetUIObjectByIndex<UIButton>(0);
		btnBgRight = GetUIObjectByIndex<UIButton>(1);
		transLobbyBg = GetUIObjectByIndex<Transform>(2);
		imgLobbyGaussianBlur = GetUIObjectByIndex<Image>(3);
		transBattleBg = GetUIObjectByIndex<Transform>(4);
		imgBattleGaussianBlur = GetUIObjectByIndex<Image>(5);
		rawimgIcon = GetUIObjectByIndex<RawImage>(6);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(7);
		txtDes = GetUIObjectByIndex<UITextMeshPro>(8);
		btnClose = GetUIObjectByIndex<UIButton>(9);
		btnRight = GetUIObjectByIndex<UIButton>(10);
		btnLeft = GetUIObjectByIndex<UIButton>(11);
		imgLineLeft = GetUIObjectByIndex<Image>(12);
		listDot = GetUIObjectByIndex<UIList_New>(13);
		imgLineRight = GetUIObjectByIndex<Image>(15);
		imgBg2 = GetUIObjectByIndex<Image>(16);
	}
}
