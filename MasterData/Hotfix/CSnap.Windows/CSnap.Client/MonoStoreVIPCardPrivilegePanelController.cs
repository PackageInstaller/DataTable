using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStoreVIPCardPrivilegePanelController : UIMonoBase
{
	public Transform Root;

	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public UISelectScrollView scrollTop;

	public RawImage rawimgDesc;

	public Image imgIcon;

	public UITextMeshPro txtPrivilegeTitle;

	public Transform transScrollDesc;

	public UITextMeshPro txtDesc;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(3);
		scrollTop = GetUIObjectByIndex<UISelectScrollView>(4);
		rawimgDesc = GetUIObjectByIndex<RawImage>(5);
		imgIcon = GetUIObjectByIndex<Image>(6);
		txtPrivilegeTitle = GetUIObjectByIndex<UITextMeshPro>(7);
		transScrollDesc = GetUIObjectByIndex<Transform>(8);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(9);
	}
}
