using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleHeadCircleItem : UIMonoBase
{
	public GameObject goRole;

	public Image imgBg;

	public Image imgRoleIcon;

	public GameObject goEmpty;

	public Image imgEmpty;

	public Image imgLvBg;

	public UITextMeshPro txtUserlv;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goRole = GetUIObjectByIndex<Transform>(0).gameObject;
		imgBg = GetUIObjectByIndex<Image>(1);
		imgRoleIcon = GetUIObjectByIndex<Image>(2);
		goEmpty = GetUIObjectByIndex<Transform>(3).gameObject;
		imgEmpty = GetUIObjectByIndex<Image>(4);
		imgLvBg = GetUIObjectByIndex<Image>(5);
		txtUserlv = GetUIObjectByIndex<UITextMeshPro>(6);
	}
}
