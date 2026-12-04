using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoIconTipItem : UIMonoBase
{
	public UIButton btnShow;

	public Image imgIcon;

	public Transform transUIPopMaskBlocker;

	public GameObject goUserBuffDescItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnShow = GetUIObjectByIndex<UIButton>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		transUIPopMaskBlocker = GetUIObjectByIndex<Transform>(2);
		goUserBuffDescItem = GetUIObjectByIndex<Transform>(3).gameObject;
	}
}
