using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityLeftTabBtnItem : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public Image imgIcon;

	public UITextMeshPro txtTitleH;

	public GameObject goRedDot;

	public GameObject goNew;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		txtTitleH = GetUIObjectByIndex<UITextMeshPro>(2);
		goRedDot = GetUIObjectByIndex<Transform>(3).gameObject;
		goNew = GetUIObjectByIndex<Transform>(4).gameObject;
	}
}
