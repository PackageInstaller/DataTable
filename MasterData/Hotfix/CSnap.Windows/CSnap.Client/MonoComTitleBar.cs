using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoComTitleBar : UIMonoBase
{
	public Image imgBg;

	public GameObject goTitle;

	public Image imgTilteIcon;

	public UITextMeshPro txtTitle;

	public Transform transTab;

	public Transform transResource;

	public GameObject goHint;

	public UIButton btnHint;

	public Transform SimpleReturnBtnItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgBg = GetUIObjectByIndex<Image>(0);
		goTitle = GetUIObjectByIndex<Transform>(1).gameObject;
		imgTilteIcon = GetUIObjectByIndex<Image>(2);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(3);
		transTab = GetUIObjectByIndex<Transform>(4);
		transResource = GetUIObjectByIndex<Transform>(5);
		goHint = GetUIObjectByIndex<Transform>(6).gameObject;
		btnHint = GetUIObjectByIndex<UIButton>(7);
		SimpleReturnBtnItem = GetUIObjectByIndex<Transform>(8);
	}
}
