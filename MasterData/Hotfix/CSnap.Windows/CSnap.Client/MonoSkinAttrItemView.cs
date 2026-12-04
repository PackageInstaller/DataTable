using UnityEngine;

namespace CSnap.Client;

public class MonoSkinAttrItemView : UIMonoBase
{
	public UIList_New listAttr;

	public GameObject goShowTog;

	public UITextMeshPro txtShowDeco;

	public UIToggleEx toggleShow;

	public GameObject goComingSoon;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listAttr = GetUIObjectByIndex<UIList_New>(0);
		goShowTog = GetUIObjectByIndex<Transform>(3).gameObject;
		txtShowDeco = GetUIObjectByIndex<UITextMeshPro>(4);
		toggleShow = GetUIObjectByIndex<UIToggleEx>(5);
		goComingSoon = GetUIObjectByIndex<Transform>(6).gameObject;
	}
}
