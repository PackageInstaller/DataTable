using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoMatchSwitchMapItem : UIMonoBase
{
	public RawImage rawimgMap;

	public Transform transImgIcon;

	public UITextMeshPro txtName;

	public UITextMeshPro txtMode;

	public Image imgSelected;

	public Transform transLock;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgMap = GetUIObjectByIndex<RawImage>(0);
		transImgIcon = GetUIObjectByIndex<Transform>(1);
		txtName = GetUIObjectByIndex<UITextMeshPro>(2);
		txtMode = GetUIObjectByIndex<UITextMeshPro>(3);
		imgSelected = GetUIObjectByIndex<Image>(4);
		transLock = GetUIObjectByIndex<Transform>(5);
	}
}
