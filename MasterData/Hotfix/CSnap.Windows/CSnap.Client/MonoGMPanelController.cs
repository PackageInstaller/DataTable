using TMPro;
using UnityEngine;

namespace CSnap.Client;

public class MonoGMPanelController : UIMonoBase
{
	public UIButton btnGm;

	public Transform transGmPanel;

	public TMP_InputField inputGm;

	public UIButton btnSend;

	public UIScrollView scrollView;

	public Transform tranGmBox;

	public TMP_InputField inputArg1;

	public TMP_InputField inputArg2;

	public TMP_InputField inputArg3;

	public UIButton btnFunc;

	public TextMeshProUGUI txtFunc;

	public UITextMeshPro txtGMERoomId;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnGm = GetUIObjectByIndex<UIButton>(0);
		transGmPanel = GetUIObjectByIndex<Transform>(1);
		inputGm = GetUIObjectByIndex<TMP_InputField>(2);
		btnSend = GetUIObjectByIndex<UIButton>(3);
		scrollView = GetUIObjectByIndex<UIScrollView>(4);
		tranGmBox = GetUIObjectByIndex<Transform>(5);
		inputArg1 = GetUIObjectByIndex<TMP_InputField>(6);
		inputArg2 = GetUIObjectByIndex<TMP_InputField>(7);
		inputArg3 = GetUIObjectByIndex<TMP_InputField>(8);
		btnFunc = GetUIObjectByIndex<UIButton>(9);
		txtFunc = GetUIObjectByIndex<TextMeshProUGUI>(10);
		txtGMERoomId = GetUIObjectByIndex<UITextMeshPro>(11);
	}
}
