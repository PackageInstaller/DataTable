using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLaunchActivitySignSpecialItem : UIMonoBase
{
	public GameObject goCanRecive;

	public Image imgAdorn;

	public UITextMeshPro txtDay;

	public GameObject goCanRecive2;

	public Image imgItemIcon;

	public UITextMeshPro txtItemNum;

	public GameObject goRecived;

	public UIButton btnItemClick;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goCanRecive = GetUIObjectByIndex<Transform>(0).gameObject;
		imgAdorn = GetUIObjectByIndex<Image>(1);
		txtDay = GetUIObjectByIndex<UITextMeshPro>(2);
		goCanRecive2 = GetUIObjectByIndex<Transform>(3).gameObject;
		imgItemIcon = GetUIObjectByIndex<Image>(4);
		txtItemNum = GetUIObjectByIndex<UITextMeshPro>(5);
		goRecived = GetUIObjectByIndex<Transform>(6).gameObject;
		btnItemClick = GetUIObjectByIndex<UIButton>(7);
	}
}
