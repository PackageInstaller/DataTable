using TMPro;
using UnityEngine;

namespace CSnap.Client;

public class MonoChangeSignaturePanelController : UIMonoBase
{
	public Transform Root;

	public UIButton btnBg;

	public UITextMeshPro txtTitle;

	public UITMP_Input inputSignature;

	public TextMeshProUGUI txtName;

	public UITextMeshPro txtNumber;

	public UIButton btnCancel;

	public UITextMeshPro txtEnter;

	public UIButton btnOk;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		btnBg = GetUIObjectByIndex<UIButton>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		inputSignature = GetUIObjectByIndex<UITMP_Input>(3);
		txtName = GetUIObjectByIndex<TextMeshProUGUI>(4);
		txtNumber = GetUIObjectByIndex<UITextMeshPro>(5);
		btnCancel = GetUIObjectByIndex<UIButton>(6);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(7);
		btnOk = GetUIObjectByIndex<UIButton>(8);
	}
}
