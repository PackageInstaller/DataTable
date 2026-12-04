using TMPro;
using UnityEngine;

namespace CSnap.Client;

public class MonoChangeNamePanelController : UIMonoBase
{
	public Transform Root;

	public UIButton btnBg;

	public UITextMeshPro txtTitle;

	public Transform ComResourceGroupItem;

	public UITMP_Input inputSignature;

	public TextMeshProUGUI txtName;

	public UIButton btnRandom;

	public UIButton btnForceConfirm;

	public UITextMeshPro txtEnter;

	public UIButton btnCancel;

	public GameObject goConfirmBtn;

	public Transform transItemConsume;

	public UIButton btnConfirm;

	public UIButton btnBuy;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		btnBg = GetUIObjectByIndex<UIButton>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		ComResourceGroupItem = GetUIObjectByIndex<Transform>(3);
		inputSignature = GetUIObjectByIndex<UITMP_Input>(7);
		txtName = GetUIObjectByIndex<TextMeshProUGUI>(8);
		btnRandom = GetUIObjectByIndex<UIButton>(9);
		btnForceConfirm = GetUIObjectByIndex<UIButton>(10);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(11);
		btnCancel = GetUIObjectByIndex<UIButton>(12);
		goConfirmBtn = GetUIObjectByIndex<Transform>(13).gameObject;
		transItemConsume = GetUIObjectByIndex<Transform>(14);
		btnConfirm = GetUIObjectByIndex<UIButton>(18);
		btnBuy = GetUIObjectByIndex<UIButton>(19);
	}
}
