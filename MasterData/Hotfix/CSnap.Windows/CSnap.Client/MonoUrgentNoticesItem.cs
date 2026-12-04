using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoUrgentNoticesItem : UIMonoBase
{
	public GameObject goHide;

	public GameObject goNotice;

	public Transform transUIPopMaskBlocker;

	public UIButton btnShow;

	public Image imgIcon;

	public Transform transNoticesList;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goHide = GetUIObjectByIndex<Transform>(0).gameObject;
		goNotice = GetUIObjectByIndex<Transform>(1).gameObject;
		transUIPopMaskBlocker = GetUIObjectByIndex<Transform>(4);
		btnShow = GetUIObjectByIndex<UIButton>(5);
		imgIcon = GetUIObjectByIndex<Image>(6);
		transNoticesList = GetUIObjectByIndex<Transform>(7);
	}
}
