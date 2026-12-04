using TMPro;
using UnityEngine;

namespace CSnap.Client;

public class MonoCDKWindowController : UIMonoBase
{
	public Transform Root;

	public UIButton btnBg;

	public UITextMeshPro txtTitle;

	public TMP_InputField inputCdk;

	public UIButton btnCancel;

	public UITextMeshPro txtEnter;

	public UIButton btnConfirm;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		btnBg = GetUIObjectByIndex<UIButton>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		inputCdk = GetUIObjectByIndex<TMP_InputField>(3);
		btnCancel = GetUIObjectByIndex<UIButton>(4);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(5);
		btnConfirm = GetUIObjectByIndex<UIButton>(6);
	}
}
