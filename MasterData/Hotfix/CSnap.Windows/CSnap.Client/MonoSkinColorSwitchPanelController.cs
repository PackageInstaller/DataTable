using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSkinColorSwitchPanelController : UIMonoBase
{
	public UIButton btnCheck;

	public Transform transTag;

	public GameObject goSkinColorLargeItem;

	public Transform transComItem;

	public Transform contentBtn;

	public UIButton btnOK;

	public UITextMeshPro txtEnter;

	public Image imgIcon;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnCheck = GetUIObjectByIndex<UIButton>(0);
		transTag = GetUIObjectByIndex<Transform>(1);
		goSkinColorLargeItem = GetUIObjectByIndex<Transform>(2).gameObject;
		transComItem = GetUIObjectByIndex<Transform>(9);
		contentBtn = GetUIObjectByIndex<Transform>(30);
		btnOK = GetUIObjectByIndex<UIButton>(31);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(32);
		imgIcon = GetUIObjectByIndex<Image>(33);
	}
}
