using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCommonConfirmBoxPanelController : UIMonoBase
{
	public Transform Root;

	public UIButton btnBg;

	public UITextMeshPro txtTitle;

	public UITextMeshPro txtDes;

	public Transform transConsumePanel;

	public UITextMeshPro txtConsume;

	public Image imgContentIcon;

	public UITextMeshPro txtNum;

	public Transform transTodayTip;

	public UIButton btnCancel;

	public UITextMeshPro txtEnter;

	public UIButton btnConfirm;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		btnBg = GetUIObjectByIndex<UIButton>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		txtDes = GetUIObjectByIndex<UITextMeshPro>(3);
		transConsumePanel = GetUIObjectByIndex<Transform>(4);
		txtConsume = GetUIObjectByIndex<UITextMeshPro>(5);
		imgContentIcon = GetUIObjectByIndex<Image>(6);
		txtNum = GetUIObjectByIndex<UITextMeshPro>(7);
		transTodayTip = GetUIObjectByIndex<Transform>(8);
		btnCancel = GetUIObjectByIndex<UIButton>(9);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(10);
		btnConfirm = GetUIObjectByIndex<UIButton>(12);
	}
}
