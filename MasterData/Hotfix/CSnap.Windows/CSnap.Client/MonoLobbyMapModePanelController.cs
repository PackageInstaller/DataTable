using UnityEngine;

namespace CSnap.Client;

public class MonoLobbyMapModePanelController : UIMonoBase
{
	public Transform Root;

	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public UISelectScrollView scrollList;

	public UIScrollView scrollMap;

	public UITextMeshPro txtDes;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(3);
		scrollList = GetUIObjectByIndex<UISelectScrollView>(4);
		scrollMap = GetUIObjectByIndex<UIScrollView>(5);
		txtDes = GetUIObjectByIndex<UITextMeshPro>(6);
	}
}
