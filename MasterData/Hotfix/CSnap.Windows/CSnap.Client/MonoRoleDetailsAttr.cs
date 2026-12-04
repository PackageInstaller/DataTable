using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleDetailsAttr : UIMonoBase
{
	public Image imgAttriIcon;

	public UITextMeshPro txtAttributeName;

	public UITextMeshPro txtAttribute;

	public Slider sliderAttr;

	public Transform transImgFill;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgAttriIcon = GetUIObjectByIndex<Image>(0);
		txtAttributeName = GetUIObjectByIndex<UITextMeshPro>(1);
		txtAttribute = GetUIObjectByIndex<UITextMeshPro>(2);
		sliderAttr = GetUIObjectByIndex<Slider>(3);
		transImgFill = GetUIObjectByIndex<Transform>(4);
	}
}
