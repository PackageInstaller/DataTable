using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCommonToggleItem : UIMonoBase
{
	public GameObject gounselected;

	public Image imgiconunselected;

	public UITextMeshPro txtlabelunselected;

	public UITextMeshPro txtlabelunselecteden;

	public GameObject goselect;

	public Image imgiconselect;

	public UITextMeshPro txtlabelselect;

	public UITextMeshPro txtlabelselecten;

	public Image imgnew;

	public UITextMeshPro txtnew;

	public override void RegisterUI()
	{
		base.RegisterUI();
		gounselected = GetUIObjectByIndex<Transform>(0).gameObject;
		imgiconunselected = GetUIObjectByIndex<Image>(1);
		txtlabelunselected = GetUIObjectByIndex<UITextMeshPro>(2);
		txtlabelunselecteden = GetUIObjectByIndex<UITextMeshPro>(3);
		goselect = GetUIObjectByIndex<Transform>(4).gameObject;
		imgiconselect = GetUIObjectByIndex<Image>(5);
		txtlabelselect = GetUIObjectByIndex<UITextMeshPro>(6);
		txtlabelselecten = GetUIObjectByIndex<UITextMeshPro>(7);
		imgnew = GetUIObjectByIndex<Image>(8);
		txtnew = GetUIObjectByIndex<UITextMeshPro>(9);
	}
}
