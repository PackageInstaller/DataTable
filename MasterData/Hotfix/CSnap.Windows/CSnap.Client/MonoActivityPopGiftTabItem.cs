using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityPopGiftTabItem : UIMonoBase
{
	public RawImage rawimgTab;

	public UITextMeshPro txtName;

	public Image imgSelect;

	public GameObject goTime;

	public UITextMeshPro txtTime;

	public GameObject goNew;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgTab = GetUIObjectByIndex<RawImage>(0);
		txtName = GetUIObjectByIndex<UITextMeshPro>(1);
		imgSelect = GetUIObjectByIndex<Image>(2);
		goTime = GetUIObjectByIndex<Transform>(3).gameObject;
		txtTime = GetUIObjectByIndex<UITextMeshPro>(4);
		goNew = GetUIObjectByIndex<Transform>(5).gameObject;
	}
}
